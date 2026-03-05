using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using USON.Application.DTOs;

namespace USON.Application.Interfaces
{
    public interface INoticeService
    {
        Task<IEnumerable<NoticeDto>> GetActiveNoticesAsync();
        Task<IEnumerable<NoticeDto>> GetAllNoticesAsync();
        Task<NoticeDto?> GetByIdAsync(Guid id);
        Task<NoticeDto> CreateAsync(NoticeCreateDto dto, string createdById);
        Task<bool> UpdateAsync(Guid id, NoticeCreateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
