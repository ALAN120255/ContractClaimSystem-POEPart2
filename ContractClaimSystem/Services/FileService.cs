using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ContractClaimSystem.Services
{
    /// <summary>
    /// Implementation of file upload service with validation
    /// </summary>
    public class FileService : IFileService
    {
        // Allowed file extensions
        private readonly string[] _allowedExtensions = { ".pdf", ".docx", ".xlsx", ".jpg", ".png" };

        // Maximum file size: 5 MB
        private const long MaxFileSize = 5 * 1024 * 1024;

        /// <summary>
        /// Validates file size and type
        /// </summary>
        public bool ValidateFile(IFormFile file, out string errorMessage)
        {
            errorMessage = null;

            // Check if file exists
            if (file == null || file.Length == 0)
            {
                errorMessage = "No file selected or file is empty";
                return false;
            }

            // Check file size
            if (file.Length > MaxFileSize)
            {
                errorMessage = $"File size exceeds maximum limit of {MaxFileSize / (1024 * 1024)} MB. Your file is {file.Length / (1024 * 1024)} MB.";
                return false;
            }

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extension))
            {
                errorMessage = "File has no extension";
                return false;
            }

            if (!_allowedExtensions.Contains(extension))
            {
                errorMessage = $"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Uploads file to server and returns file information
        /// </summary>
        public async Task<(bool Success, string FilePath, string FileName, long FileSize, string ErrorMessage)>
            UploadFileAsync(IFormFile file, int claimId)
        {
            try
            {
                // Validate the file first
                if (!ValidateFile(file, out string validationError))
                {
                    return (false, null, null, 0, validationError);
                }

                // Create uploads directory if it doesn't exist
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename to prevent overwriting
                var fileExtension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"claim_{claimId}_{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save the file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // Return relative path for web access
                var relativePath = $"/uploads/{uniqueFileName}";

                return (true, relativePath, file.FileName, file.Length, null);
            }
            catch (IOException ioEx)
            {
                return (false, null, null, 0, $"File system error: {ioEx.Message}");
            }
            catch (UnauthorizedAccessException authEx)
            {
                return (false, null, null, 0, $"Access denied: {authEx.Message}");
            }
            catch (Exception ex)
            {
                return (false, null, null, 0, $"File upload failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a file from the server
        /// </summary>
        public bool DeleteFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return false;

                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the file size in a human-readable format
        /// </summary>
        public string GetFileSizeFormatted(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
    }
}