using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ContractClaimSystem.Servies
{
    /// <summary>
    /// Interface for file upload and validation operations
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Uploads a file and returns the result with file information
        /// </summary>
        Task<(bool Success, string FilePath, string FileName, long FileSize, string ErrorMessage)>
            UploadFileAsync(IFormFile file, int claimId);

        /// <summary>
        /// Validates a file based on size and type restrictions
        /// </summary>
        bool ValidateFile(IFormFile file, out string errorMessage);
    }
}