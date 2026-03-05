using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Repositories
{
    public class DonationRepository : Repository<Donation, Guid>, IDonationRepository
    {
        public DonationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
