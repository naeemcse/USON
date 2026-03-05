using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using USON.Domain.Repositories;
using USON.Infrastructure.Repositories;

namespace USON.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IAlumniProfileRepository? _alumniProfiles;
        private INoticeRepository? _notices;
        private IDonationRepository? _donations;
        private ICommitteeMemberRepository? _committeeMembers;
        private IProgramPhotoRepository? _programPhotos;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IAlumniProfileRepository AlumniProfiles =>
            _alumniProfiles ??= new AlumniProfileRepository(_context);

        public INoticeRepository Notices =>
            _notices ??= new NoticeRepository(_context);

        public IDonationRepository Donations =>
            _donations ??= new DonationRepository(_context);

        public ICommitteeMemberRepository CommitteeMembers =>
            _committeeMembers ??= new CommitteeMemberRepository(_context);

        public IProgramPhotoRepository ProgramPhotos =>
            _programPhotos ??= new ProgramPhotoRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
