using System.Collections.Generic;
using System.Threading.Tasks;
using USON.Domain.Entities;

namespace USON.Domain.Repositories
{
    public interface IAlumniProfileRepository : IRepository<AlumniProfile, string>
    {
        Task<(IEnumerable<AlumniProfile> Items, int TotalCount)> GetPagedAsync(
            string name,
            string universityName,
            string schoolName,
            string collegeName,
            string session,
            string unionName,
            string villageName,
            int page,
            int pageSize);
    }
}
