using Microsoft.AspNetCore.Http;
using Prominno.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Prominno.Application.Exceptions;

namespace Prominno.Application.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadBrandImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Image is required.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new BadRequestException("Only JPG, JPEG and PNG images are allowed.");

            if (file.Length > 2 * 1024 * 1024)
                throw new BadRequestException("Maximum image size is 2 MB.");

            var uploadFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "brands");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(uploadFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);

            await file.CopyToAsync(stream);

            return $"uploads/brands/{fileName}";
        }
    }
}
