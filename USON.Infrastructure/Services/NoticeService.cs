using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Services
{
    public class NoticeService : INoticeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public NoticeService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<IEnumerable<NoticeDto>> GetAllNoticesAsync()
        {
            return await _context.Notices
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NoticeDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    PublishedAt = n.PublishedAt,
                    CreatedById = n.CreatedById,
                    IsActive = n.IsActive,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<NoticeDto>> GetActiveNoticesAsync()
        {
            var notices = await _context.Notices
                .Where(n => n.IsActive && n.PublishedAt != null)
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => new NoticeDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    PublishedAt = n.PublishedAt,
                    CreatedById = n.CreatedById,
                    IsActive = n.IsActive,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt
                })
                .ToListAsync();
            return notices;
        }

        public async Task<NoticeDto?> GetByIdAsync(Guid id)
        {
            var notice = await _unitOfWork.Notices.GetByIdAsync(id);
            return notice == null ? null : MapToDto(notice);
        }

        public async Task<NoticeDto> CreateAsync(NoticeCreateDto dto, string createdById)
        {
            var notice = new Notice
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Content = dto.Content,
                IsActive = dto.IsActive,
                PublishedAt = dto.IsActive ? DateTime.UtcNow : null,
                CreatedById = createdById,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Notices.AddAsync(notice);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(notice);
        }

        public async Task<bool> UpdateAsync(Guid id, NoticeCreateDto dto)
        {
            var notice = await _unitOfWork.Notices.GetByIdAsync(id);
            if (notice == null)
                return false;

            notice.Title = dto.Title;
            notice.Content = dto.Content;
            notice.IsActive = dto.IsActive;
            notice.UpdatedAt = DateTime.UtcNow;
            if (dto.IsActive && notice.PublishedAt == null)
                notice.PublishedAt = DateTime.UtcNow;

            _unitOfWork.Notices.Edit(notice);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            await _unitOfWork.Notices.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static NoticeDto MapToDto(Notice n) => new()
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            PublishedAt = n.PublishedAt,
            CreatedById = n.CreatedById,
            IsActive = n.IsActive,
            CreatedAt = n.CreatedAt,
            UpdatedAt = n.UpdatedAt
        };
    }
}
