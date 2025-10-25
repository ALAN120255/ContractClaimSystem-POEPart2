using ContractClaimSystem.Models;
using System.Collections.Generics;
using System.Threading.Tasks;

namespace ContractClaimSystem.Services
{
    /// <summary>
    /// Interface for claim management operations
    /// </summary>
    public interface IClaimService
    {
        /// <summary>
        /// Submits a new claim to the system
        /// </summary>
        Task<int> SubmitClaimAsync(Claim claim);

        /// <summary>
        /// Retrieves a claim by its ID
        /// </summary>
        Task<Claim> GetClaimByIdAsync(int id);

        /// <summary>
        /// Gets all claims in the system
        /// </summary>
        Task<List<Claim>> GetAllClaimsAsync();

        /// <summary>
        /// Gets all claims for a specific lecturer
        /// </summary>
        Task<List<Claim>> GetClaimsByLecturerAsync(string lecturerId);

        /// <summary>
        /// Gets all pending claims awaiting approval
        /// </summary>
        Task<List<Claim>> GetPendingClaimsAsync();

        /// <summary>
        /// Approves a claim
        /// </summary>
        Task<bool> ApproveClaimAsync(int claimId, string approverName);

        /// <summary>
        /// Rejects a claim with a reason
        /// </summary>
        Task<bool> RejectClaimAsync(int claimId, string approverName, string reason);

        /// <summary>
        /// Deletes a claim from the system
        /// </summary>
        Task<bool> DeleteClaimAsync(int id);

    }
}