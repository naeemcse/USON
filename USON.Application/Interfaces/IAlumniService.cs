using System.Threading.Tasks;
using USON.Application.DTOs;

namespace USON.Application.Interfaces
{
    public interface IAlumniService
    {
        Task<PagedResultDto<AlumniDto>> GetPagedAsync(AlumniFilterDto filter);
        Task<AlumniDto?> GetByIdAsync(string id);
        Task<AlumniDto?> CreateAsync(AlumniCreateDto dto);
        Task<bool> UpdateAsync(string id, AlumniUpdateDto dto);
        Task<bool> DeleteAsync(string id);
    }
}
