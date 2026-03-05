using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Repositories
{
    public class ProgramPhotoRepository : Repository<ProgramPhoto, Guid>, IProgramPhotoRepository
    {
        public ProgramPhotoRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
