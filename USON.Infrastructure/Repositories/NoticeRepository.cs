using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Repositories
{
    public class NoticeRepository : Repository<Notice, Guid>, INoticeRepository
    {
        public NoticeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
