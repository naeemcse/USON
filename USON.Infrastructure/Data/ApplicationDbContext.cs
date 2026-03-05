using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using USON.Domain.Entities;
using USON.Infrastructure.Entities;

namespace USON.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Notice> Notices { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<CommitteeMember> CommitteeMembers { get; set; }
        public DbSet<ProgramPhoto> ProgramPhotos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Donation>(entity =>
            {
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CommitteeMember>(entity =>
            {
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
