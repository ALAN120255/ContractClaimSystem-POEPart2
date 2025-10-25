using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ContractClaimSystem.Models;
using ContractClaimSystem.Services;
using Xunit;

namespace ClaimSystemTest
{ 
    public class ClaimServiceTest
    {
        private readonly IClaimService _claimService;

        public ClaimServiceTests()
        {
            _claimService = new ClaimService();
        }

        [Fact]
        public async Task SubmitClaimAsync_ValidClaim_ReturnsClaimId()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = 500
            };

            // Act
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Assert
            Assert.True(claimId > 0);
            Assert.Equal(ClaimStatus.Pending, claim.Status);
            Assert.NotEqual(DateTime.MinValue, claim.SubmittedDate);
        }

        [Fact]
        public async Task SubmitClaimAsync_NullClaim_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _claimService.SubmitClaimAsync(null));
        }

        [Fact]
        public async Task SubmitClaimAsync_ZeroHours_ThrowsArgumentException()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 0,
                HourlyRate = 500
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                _claimService.SubmitClaimAsync(claim));
            Assert.Contains("Hours worked must be greater than zero", exception.Message);
        }

        [Fact]
        public async Task SubmitClaimAsync_NegativeHours_ThrowsArgumentException()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = -5,
                HourlyRate = 500
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _claimService.SubmitClaimAsync(claim));
        }

        [Fact]
        public async Task SubmitClaimAsync_ZeroRate_ThrowsArgumentException()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = 0
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                _claimService.SubmitClaimAsync(claim));
            Assert.Contains("Hourly rate must be greater than zero", exception.Message);
        }

        [Fact]
        public async Task SubmitClaimAsync_NegativeRate_ThrowsArgumentException()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = -500
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _claimService.SubmitClaimAsync(claim));
        }

        [Fact]
        public async Task GetClaimByIdAsync_ExistingClaim_ReturnsClaim()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = 500
            };
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Act
            var retrievedClaim = await _claimService.GetClaimByIdAsync(claimId);

            // Assert
            Assert.NotNull(retrievedClaim);
            Assert.Equal(claimId, retrievedClaim.Id);
            Assert.Equal("LEC001", retrievedClaim.LecturerId);
            Assert.Equal("Test Lecturer", retrievedClaim.LecturerName);
            Assert.Equal(10, retrievedClaim.HoursWorked);
            Assert.Equal(500, retrievedClaim.HourlyRate);
        }

        [Fact]
        public async Task GetClaimByIdAsync_NonExistingClaim_ReturnsNull()
        {
            // Act
            var retrievedClaim = await _claimService.GetClaimByIdAsync(99999);

            // Assert
            Assert.Null(retrievedClaim);
        }

        [Fact]
        public async Task GetAllClaimsAsync_MultipleClaims_ReturnsAllClaims()
        {
            // Arrange
            var claim1 = new Claim { LecturerId = "LEC001", LecturerName = "Lecturer 1", HoursWorked = 10, HourlyRate = 500 };
            var claim2 = new Claim { LecturerId = "LEC002", LecturerName = "Lecturer 2", HoursWorked = 20, HourlyRate = 600 };

            await _claimService.SubmitClaimAsync(claim1);
            await _claimService.SubmitClaimAsync(claim2);

            // Act
            var allClaims = await _claimService.GetAllClaimsAsync();

            // Assert
            Assert.NotNull(allClaims);
            Assert.True(allClaims.Count >= 2);
        }

        [Fact]
        public async Task GetClaimsByLecturerAsync_ValidLecturerId_ReturnsLecturerClaims()
        {
            // Arrange
            var lecturerId = "LEC123";
            var claim1 = new Claim { LecturerId = lecturerId, LecturerName = "Test Lecturer", HoursWorked = 10, HourlyRate = 500 };
            var claim2 = new Claim { LecturerId = lecturerId, LecturerName = "Test Lecturer", HoursWorked = 15, HourlyRate = 550 };
            var claim3 = new Claim { LecturerId = "OTHER", LecturerName = "Other Lecturer", HoursWorked = 20, HourlyRate = 600 };

            await _claimService.SubmitClaimAsync(claim1);
            await _claimService.SubmitClaimAsync(claim2);
            await _claimService.SubmitClaimAsync(claim3);

            // Act
            var lecturerClaims = await _claimService.GetClaimsByLecturerAsync(lecturerId);

            // Assert
            Assert.NotNull(lecturerClaims);
            Assert.True(lecturerClaims.Count >= 2);
            Assert.All(lecturerClaims, claim => Assert.Equal(lecturerId, claim.LecturerId));
        }

        [Fact]
        public async Task GetClaimsByLecturerAsync_NullLecturerId_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _claimService.GetClaimsByLecturerAsync(null));
        }

        [Fact]
        public async Task GetPendingClaimsAsync_ReturnsOnlyPendingClaims()
        {
            // Arrange
            var claim1 = new Claim { LecturerId = "LEC001", LecturerName = "Lecturer 1", HoursWorked = 10, HourlyRate = 500 };
            var claim2 = new Claim { LecturerId = "LEC002", LecturerName = "Lecturer 2", HoursWorked = 20, HourlyRate = 600 };

            var claimId1 = await _claimService.SubmitClaimAsync(claim1);
            await _claimService.SubmitClaimAsync(claim2);

            await _claimService.ApproveClaimAsync(claimId1, "Manager");

            // Act
            var pendingClaims = await _claimService.GetPendingClaimsAsync();

            // Assert
            Assert.NotNull(pendingClaims);
            Assert.All(pendingClaims, claim => Assert.Equal(ClaimStatus.Pending, claim.Status));
        }

        [Fact]
        public async Task ApproveClaimAsync_PendingClaim_ApprovesSuccessfully()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = 500
            };
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Act
            var result = await _claimService.ApproveClaimAsync(claimId, "Manager Smith");

            // Assert
            Assert.True(result);
            var approvedClaim = await _claimService.GetClaimByIdAsync(claimId);
            Assert.Equal(ClaimStatus.Approved, approvedClaim.Status);
            Assert.Equal("Manager Smith", approvedClaim.ProcessedBy);
            Assert.NotNull(approvedClaim.ProcessedDate);
        }

        [Fact]
        public async Task ApproveClaimAsync_NonExistingClaim_ReturnsFalse()
        {
            // Act
            var result = await _claimService.ApproveClaimAsync(99999, "Manager");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ApproveClaimAsync_NullApproverName_ThrowsArgumentNullException()
        {
            // Arrange
            var claim = new Claim { LecturerId = "LEC001", LecturerName = "Test", HoursWorked = 10, HourlyRate = 500 };
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _claimService.ApproveClaimAsync(claimId, null));
        }

        [Fact]
        public async Task ApproveClaimAsync_AlreadyApprovedClaim_ThrowsInvalidOperationException()
        {
            // Arrange
            var claim = new Claim { LecturerId = "LEC001", LecturerName = "Test", HoursWorked = 10, HourlyRate = 500 };
            var claimId = await _claimService.SubmitClaimAsync(claim);
            await _claimService.ApproveClaimAsync(claimId, "Manager 1");

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _claimService.ApproveClaimAsync(claimId, "Manager 2"));
        }

        [Fact]
        public async Task RejectClaimAsync_PendingClaim_RejectsSuccessfully()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10,
                HourlyRate = 500
            };
            var claimId = await _claimService.SubmitClaimAsync(claim);
            var rejectionReason = "Insufficient documentation";

            // Act
            var result = await _claimService.RejectClaimAsync(claimId, "Manager Jones", rejectionReason);

            // Assert
            Assert.True(result);
            var rejectedClaim = await _claimService.GetClaimByIdAsync(claimId);
            Assert.Equal(ClaimStatus.Rejected, rejectedClaim.Status);
            Assert.Equal("Manager Jones", rejectedClaim.ProcessedBy);
            Assert.Equal(rejectionReason, rejectedClaim.RejectionReason);
            Assert.NotNull(rejectedClaim.ProcessedDate);
        }

        [Fact]
        public async Task RejectClaimAsync_NonExistingClaim_ReturnsFalse()
        {
            // Act
            var result = await _claimService.RejectClaimAsync(99999, "Manager", "Reason");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task RejectClaimAsync_NullApproverName_ThrowsArgumentNullException()
        {
            // Arrange
            var claim = new Claim { LecturerId = "LEC001", LecturerName = "Test", HoursWorked = 10, HourlyRate = 500 };
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _claimService.RejectClaimAsync(claimId, null, "Reason"));
        }

        [Fact]
        public async Task RejectClaimAsync_AlreadyRejectedClaim_ThrowsInvalidOperationException()
        {
            // Arrange
            var claim = new Claim { LecturerId = "LEC001", LecturerName = "Test", HoursWorked = 10, HourlyRate = 500 };
            var claimId = await _claimService.SubmitClaimAsync(claim);
            await _claimService.RejectClaimAsync(claimId, "Manager 1", "First Reason");

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _claimService.RejectClaimAsync(claimId, "Manager 2", "Second Reason"));
        }

        [Fact]
        public async Task DeleteClaimAsync_ExistingClaim_DeletesSuccessfully()
        {
            // Arrange
            var claim = new Claim { LecturerId = "LEC001", LecturerName = "Test", HoursWorked = 10, HourlyRate = 500 };
            var claimId = await _claimService.SubmitClaimAsync(claim);

            // Act
            var result = await _claimService.DeleteClaimAsync(claimId);

            // Assert
            Assert.True(result);
            var deletedClaim = await _claimService.GetClaimByIdAsync(claimId);
            Assert.Null(deletedClaim);
        }

        [Fact]
        public async Task DeleteClaimAsync_NonExistingClaim_ReturnsFalse()
        {
            // Act
            var result = await _claimService.DeleteClaimAsync(99999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task Claim_TotalAmount_CalculatesCorrectly()
        {
            // Arrange
            var claim = new Claim
            {
                LecturerId = "LEC001",
                LecturerName = "Test Lecturer",
                HoursWorked = 10.5m,
                HourlyRate = 500m
            };

            // Act
            var totalAmount = claim.TotalAmount;

            // Assert
            Assert.Equal(5250m, totalAmount);
        }
    }
}
