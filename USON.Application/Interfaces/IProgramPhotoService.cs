using System.Collections.Generic;
using System.Threading.Tasks;
using USON.Application.DTOs;

namespace USON.Application.Interfaces
{
    public interface IProgramPhotoService
    {
        Task<IEnumerable<ProgramPhotoDto>> GetActivePhotosAsync();
        Task<IEnumerable<ProgramPhotoDto>> GetAllAsync();
        Task<ProgramPhotoDto?> AddAsync(string imagePath, string title, int displayOrder);
        Task<bool> DeleteAsync(Guid id);
    }
}
