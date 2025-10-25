using System;
using System.Collections.Generics;
using Linq;
using System.Threading.Tasks;

namespace ContractClaimSystem.Services
{
    /// <summary>
    /// Implementation of claim management service
    /// Uses in-memory storage (replace with database in production)
    /// </summary>
    public class ClaimService : IClaimService
    {
        // In-memory storage for claims (simulates a database)
        private static List<Claim> _claims = new List<Claim>();
        private static int _nextId = 1;
        private static readonly object _lock = new object();

        /// <summary>
        /// Submits a new claim and returns the generated claim ID
        /// </summary>
        public Task<int> SubmitClaimAsync(Claim claim)
        {
            // Validation
            if (claim == null)
                throw new ArgumentNullException(nameof(claim), "Claim cannot be null");

            if (claim.HoursWorked <= 0)
                throw new ArgumentException("Hours worked must be greater than zero", nameof(claim.HoursWorked));

            if (claim.HourlyRate <= 0)
                throw new ArgumentException("Hourly rate must be greater than zero", nameof(claim.HourlyRate));

            if (string.IsNullOrWhiteSpace(claim.LecturerId))
                throw new ArgumentException("Lecturer ID is required", nameof(claim.LecturerId));

            if (string.IsNullOrWhiteSpace(claim.LecturerName))
                throw new ArgumentException("Lecturer name is required", nameof(claim.LecturerName));

            // Thread-safe claim submission
            lock (_lock)
            {
                claim.Id = _nextId++;
                claim.Status = ClaimStatus.Pending;
                claim.SubmittedDate = DateTime.Now;
                _claims.Add(claim);

                return Task.FromResult(claim.Id);
            }
        }

        /// <summary>
        /// Retrieves a specific claim by ID
        /// </summary>
        public Task<Claim> GetClaimByIdAsync(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(claim);
        }

        /// <summary>
        /// Gets all claims sorted by submission date (newest first)
        /// </summary>
        public Task<List<Claim>> GetAllClaimsAsync()
        {
            var allClaims = _claims
                .OrderByDescending(c => c.SubmittedDate)
                .ToList();

            return Task.FromResult(allClaims);
        }

        /// <summary>
        /// Gets all claims for a specific lecturer
        /// </summary>
        public Task<List<Claim>> GetClaimsByLecturerAsync(string lecturerId)
        {
            if (string.IsNullOrEmpty(lecturerId))
                throw new ArgumentNullException(nameof(lecturerId), "Lecturer ID cannot be null or empty");

            var lecturerClaims = _claims
                .Where(c => c.LecturerId == lecturerId)
                .OrderByDescending(c => c.SubmittedDate)
                .ToList();

            return Task.FromResult(lecturerClaims);
        }

        /// <summary>
        /// Gets all claims with Pending status
        /// </summary>
        public Task<List<Claim>> GetPendingClaimsAsync()
        {
            var pendingClaims = _claims
                .Where(c => c.Status == ClaimStatus.Pending)
                .OrderByDescending(c => c.SubmittedDate)
                .ToList();

            return Task.FromResult(pendingClaims);
        }

        /// <summary>
        /// Approves a pending claim
        /// </summary>
        public Task<bool> ApproveClaimAsync(int claimId, string approverName)
        {
            if (string.IsNullOrEmpty(approverName))
                throw new ArgumentNullException(nameof(approverName), "Approver name is required");

            var claim = _claims.FirstOrDefault(c => c.Id == claimId);

            if (claim == null)
                return Task.FromResult(false);

            if (claim.Status != ClaimStatus.Pending)
                throw new InvalidOperationException($"Cannot approve claim with status: {claim.Status}. Only pending claims can be approved.");

            lock (_lock)
            {
                claim.Status = ClaimStatus.Approved;
                claim.ProcessedDate = DateTime.Now;
                claim.ProcessedBy = approverName;
                claim.RejectionReason = null; // Clear any previous rejection reason
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Rejects a pending claim with a reason
        /// </summary>
        public Task<bool> RejectClaimAsync(int claimId, string approverName, string reason)
        {
            if (string.IsNullOrEmpty(approverName))
                throw new ArgumentNullException(nameof(approverName), "Approver name is required");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Rejection reason is required", nameof(reason));

            var claim = _claims.FirstOrDefault(c => c.Id == claimId);

            if (claim == null)
                return Task.FromResult(false);

            if (claim.Status != ClaimStatus.Pending)
                throw new InvalidOperationException($"Cannot reject claim with status: {claim.Status}. Only pending claims can be rejected.");

            lock (_lock)
            {
                claim.Status = ClaimStatus.Rejected;
                claim.ProcessedDate = DateTime.Now;
                claim.ProcessedBy = approverName;
                claim.RejectionReason = reason;
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Deletes a claim from the system
        /// </summary>
        public Task<bool> DeleteClaimAsync(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);

            if (claim == null)
                return Task.FromResult(false);

            lock (_lock)
            {
                _claims.Remove(claim);
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// Utility method to clear all claims (useful for testing)
        /// </summary>
        public void ClearAllClaims()
        {
            lock (_lock)
            {
                _claims.Clear();
                _nextId = 1;
            }
        }

        /// <summary>
        /// Gets total count of claims
        /// </summary>
        public int GetTotalClaimsCount()
        {
            return _claims.Count;
        }
    }
}
