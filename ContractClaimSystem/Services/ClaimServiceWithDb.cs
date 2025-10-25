using ContractClaimSystem.Data;
using ContractClaimSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContractClaimSystem.Services
{
    public class ClaimServiceWithDb : IClaimService
    {
        private readonly ApplicationDbContext _context;

        public ClaimServiceWithDb(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<int> SubmitClaimAsync(Claim claim)
        {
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

            claim.Status = ClaimStatus.Pending;
            claim.SubmittedDate = DateTime.Now;

            try
            {
                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();
                return claim.Id;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to submit claim to database", ex);
            }
        }

        public async Task<Claim> GetClaimByIdAsync(int id)
        {
            try
            {
                return await _context.Claims
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve claim with ID {id}", ex);
            }
        }

        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            try
            {
                return await _context.Claims
                    .AsNoTracking()
                    .OrderByDescending(c => c.SubmittedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all claims", ex);
            }
        }

        public async Task<List<Claim>> GetClaimsByLecturerAsync(string lecturerId)
        {
            if (string.IsNullOrEmpty(lecturerId))
                throw new ArgumentNullException(nameof(lecturerId), "Lecturer ID cannot be null or empty");

            try
            {
                return await _context.Claims
                    .AsNoTracking()
                    .Where(c => c.LecturerId == lecturerId)
                    .OrderByDescending(c => c.SubmittedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve claims for lecturer {lecturerId}", ex);
            }
        }

        public async Task<List<Claim>> GetPendingClaimsAsync()
        {
            try
            {
                return await _context.Claims
                    .AsNoTracking()
                    .Where(c => c.Status == ClaimStatus.Pending)
                    .OrderByDescending(c => c.SubmittedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve pending claims", ex);
            }
        }

        public async Task<bool> ApproveClaimAsync(int claimId, string approverName)
        {
            if (string.IsNullOrEmpty(approverName))
                throw new ArgumentNullException(nameof(approverName), "Approver name is required");

            try
            {
                var claim = await _context.Claims.FindAsync(claimId);

                if (claim == null)
                    return false;

                if (claim.Status != ClaimStatus.Pending)
                    throw new InvalidOperationException($"Cannot approve claim with status: {claim.Status}. Only pending claims can be approved.");

                claim.Status = ClaimStatus.Approved;
                claim.ProcessedDate = DateTime.Now;
                claim.ProcessedBy = approverName;
                claim.RejectionReason = null;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Failed to approve claim {claimId}", ex);
            }
        }

        public async Task<bool> RejectClaimAsync(int claimId, string approverName, string reason)
        {
            if (string.IsNullOrEmpty(approverName))
                throw new ArgumentNullException(nameof(approverName), "Approver name is required");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Rejection reason is required", nameof(reason));

            try
            {
                var claim = await _context.Claims.FindAsync(claimId);

                if (claim == null)
                    return false;

                if (claim.Status != ClaimStatus.Pending)
                    throw new InvalidOperationException($"Cannot reject claim with status: {claim.Status}. Only pending claims can be rejected.");

                claim.Status = ClaimStatus.Rejected;
                claim.ProcessedDate = DateTime.Now;
                claim.ProcessedBy = approverName;
                claim.RejectionReason = reason;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Failed to reject claim {claimId}", ex);
            }
        }

        public async Task<bool> DeleteClaimAsync(int id)
        {
            try
            {
                var claim = await _context.Claims.FindAsync(id);

                if (claim == null)
                    return false;

                _context.Claims.Remove(claim);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Failed to delete claim {id}", ex);
            }
        }

        // Additional helpful methods for database operations
        public async Task<int> GetTotalClaimsCountAsync()
        {
            return await _context.Claims.CountAsync();
        }

        public async Task<decimal> GetTotalApprovedAmountAsync()
        {
            return await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .SumAsync(c => c.HoursWorked * c.HourlyRate);
        }

        public async Task<Dictionary<ClaimStatus, int>> GetClaimsStatisticsAsync()
        {
            return await _context.Claims
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }
    }
}
