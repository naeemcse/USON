using System.Collections.Generic;
using System.Threading.Tasks;
using USON.Application.DTOs;

namespace USON.Application.Interfaces
{
    public interface ICommitteeService
    {
        Task<IEnumerable<CommitteeMemberDto>> GetActiveCommitteeAsync();
        Task<IEnumerable<CommitteeMemberDto>> GetAllAsync();
        Task<CommitteeMemberDto?> AddAsync(string userId, string role, int displayOrder);
        Task<bool> RemoveAsync(Guid id);
    }
}
