using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Services
{
    public class ProgramPhotoService : IProgramPhotoService
    {
        private readonly ApplicationDbContext _context;

        public ProgramPhotoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProgramPhotoDto>> GetAllAsync()
        {
            return await _context.ProgramPhotos
                .OrderBy(p => p.DisplayOrder)
                .Select(p => new ProgramPhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    ImagePath = p.ImagePath,
                    UploadedAt = p.UploadedAt,
                    DisplayOrder = p.DisplayOrder,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }

        public async Task<ProgramPhotoDto?> AddAsync(string imagePath, string title, int displayOrder)
        {
            var photo = new Domain.Entities.ProgramPhoto
            {
                Id = Guid.NewGuid(),
                Title = title,
                ImagePath = imagePath,
                UploadedAt = DateTime.UtcNow,
                DisplayOrder = displayOrder,
                IsActive = true
            };
            await _context.ProgramPhotos.AddAsync(photo);
            await _context.SaveChangesAsync();
            return new ProgramPhotoDto
            {
                Id = photo.Id,
                Title = photo.Title,
                ImagePath = photo.ImagePath,
                UploadedAt = photo.UploadedAt,
                DisplayOrder = photo.DisplayOrder,
                IsActive = photo.IsActive
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var photo = await _context.ProgramPhotos.FindAsync(id);
            if (photo == null) return false;
            _context.ProgramPhotos.Remove(photo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProgramPhotoDto>> GetActivePhotosAsync()
        {
            return await _context.ProgramPhotos
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .Select(p => new ProgramPhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    ImagePath = p.ImagePath,
                    UploadedAt = p.UploadedAt,
                    DisplayOrder = p.DisplayOrder,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }
    }
}
