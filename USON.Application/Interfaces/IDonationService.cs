using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using USON.Application.DTOs;

namespace USON.Application.Interfaces
{
    public interface IDonationService
    {
        Task<PagedResultDto<DonationDto>> GetPagedAsync(int page, int pageSize);
        Task<IEnumerable<DonationDto>> GetByUserIdAsync(string userId);
        Task<DonationDto?> CreateAsync(DonationCreateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
