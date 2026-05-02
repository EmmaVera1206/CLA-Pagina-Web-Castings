using Microsoft.AspNetCore.Http;

namespace CLA_CastingWeb.Services
{
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _environment;

        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private readonly string[] _allowedPdfExtensions = { ".pdf" };

        private const long MaxImageSize = 5 * 1024 * 1024; // 5 MB
        private const long MaxPdfSize = 10 * 1024 * 1024;  // 10 MB

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> SaveImageAsync(IFormFile? file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedImageExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Solo se permiten imágenes JPG, JPEG, PNG o WEBP.");
            }

            if (file.Length > MaxImageSize)
            {
                throw new InvalidOperationException("La imagen no puede pesar más de 5 MB.");
            }

            return await SaveFileAsync(file, folder, extension);
        }

        public async Task<string?> SavePdfAsync(IFormFile? file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedPdfExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Solo se permite CV en formato PDF.");
            }

            if (file.Length > MaxPdfSize)
            {
                throw new InvalidOperationException("El archivo PDF no puede pesar más de 10 MB.");
            }

            return await SaveFileAsync(file, folder, extension);
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder, string extension)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, folder);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var safeFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/" + folder.Replace("\\", "/") + "/" + safeFileName;
        }

        public void DeleteFileIfExists(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            var cleanPath = relativePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(_environment.WebRootPath, cleanPath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}