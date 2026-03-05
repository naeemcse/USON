using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Repositories
{
    public class CommitteeMemberRepository : Repository<CommitteeMember, Guid>, ICommitteeMemberRepository
    {
        public CommitteeMemberRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
