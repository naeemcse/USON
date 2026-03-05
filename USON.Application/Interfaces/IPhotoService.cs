using System.IO;
using System.Threading.Tasks;

namespace USON.Application.Interfaces
{
    public interface IPhotoService
    {
        Task<string?> UploadProfilePhotoAsync(string userId, Stream fileStream, string fileName);
        Task<string?> UploadProgramPhotoAsync(Stream fileStream, string fileName, string title);
        Task<bool> DeletePhotoAsync(string relativePath);
    }
}
