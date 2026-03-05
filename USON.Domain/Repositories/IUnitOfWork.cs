using System.Threading.Tasks;

namespace USON.Domain.Repositories
{
    public interface IUnitOfWork
    {
        IAlumniProfileRepository AlumniProfiles { get; }
        INoticeRepository Notices { get; }
        IDonationRepository Donations { get; }
        ICommitteeMemberRepository CommitteeMembers { get; }
        IProgramPhotoRepository ProgramPhotos { get; }

        Task<int> SaveChangesAsync();
    }
}
