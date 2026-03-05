using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using USON.Application.Interfaces;

namespace USON.Infrastructure.Services
{
    public class PhotoService : IPhotoService
    {
        private readonly IHostEnvironment _env;
        private const long MaxFileSize = 2 * 1024 * 1024; // 2MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        public PhotoService(IHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadProfilePhotoAsync(string userId, Stream fileStream, string fileName)
        {
            if (!IsAllowedFile(fileName))
                return null;

            var webRoot = Path.Combine(_env.ContentRootPath ?? ".", "wwwroot");
            var uploadPath = Path.Combine(webRoot, "uploads", "profiles");
            Directory.CreateDirectory(uploadPath);

            var ext = Path.GetExtension(fileName);
            var newFileName = $"{userId}{ext}";
            var fullPath = Path.Combine(uploadPath, newFileName);

            await using var fs = new FileStream(fullPath, FileMode.Create);
            await fileStream.CopyToAsync(fs);

            return $"/uploads/profiles/{newFileName}";
        }

        public async Task<string?> UploadProgramPhotoAsync(Stream fileStream, string fileName, string title)
        {
            if (!IsAllowedFile(fileName))
                return null;

            var webRoot = Path.Combine(_env.ContentRootPath ?? ".", "wwwroot");
            var uploadPath = Path.Combine(webRoot, "uploads", "program-photos");
            Directory.CreateDirectory(uploadPath);

            var ext = Path.GetExtension(fileName);
            var newFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadPath, newFileName);

            await using var fs = new FileStream(fullPath, FileMode.Create);
            await fileStream.CopyToAsync(fs);

            return $"/uploads/program-photos/{newFileName}";
        }

        public Task<bool> DeletePhotoAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || relativePath.Contains(".."))
                return Task.FromResult(false);

            var webRoot = Path.Combine(_env.ContentRootPath ?? ".", "wwwroot");
            var fullPath = Path.Combine(webRoot, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        private static bool IsAllowedFile(string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            return !string.IsNullOrEmpty(ext) && Array.Exists(AllowedExtensions, e => e == ext);
        }
    }
}
