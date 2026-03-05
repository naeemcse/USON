using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Services
{
    public class CommitteeService : ICommitteeService
    {
        private readonly ApplicationDbContext _context;

        public CommitteeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CommitteeMemberDto>> GetAllAsync()
        {
            return await (from cm in _context.CommitteeMembers
                         join u in _context.Users on cm.UserId equals u.Id into userJoin
                         from u in userJoin.DefaultIfEmpty()
                         orderby cm.DisplayOrder, cm.StartDate descending
                         select new CommitteeMemberDto
                         {
                             Id = cm.Id,
                             UserId = cm.UserId,
                             UserName = u != null ? u.Name : null,
                             Role = cm.Role,
                             StartDate = cm.StartDate,
                             EndDate = cm.EndDate,
                             IsActive = cm.IsActive,
                             DisplayOrder = cm.DisplayOrder
                         }).ToListAsync();
        }

        public async Task<CommitteeMemberDto?> AddAsync(string userId, string role, int displayOrder)
        {
            var member = new Domain.Entities.CommitteeMember
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Role = role,
                StartDate = DateTime.UtcNow,
                IsActive = true,
                DisplayOrder = displayOrder,
                CreatedAt = DateTime.UtcNow
            };
            await _context.CommitteeMembers.AddAsync(member);
            await _context.SaveChangesAsync();
            var user = await _context.Users.FindAsync(userId);
            return new CommitteeMemberDto
            {
                Id = member.Id,
                UserId = member.UserId,
                UserName = user?.Name,
                Role = member.Role,
                StartDate = member.StartDate,
                EndDate = member.EndDate,
                IsActive = member.IsActive,
                DisplayOrder = member.DisplayOrder
            };
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var member = await _context.CommitteeMembers.FindAsync(id);
            if (member == null) return false;
            _context.CommitteeMembers.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CommitteeMemberDto>> GetActiveCommitteeAsync()
        {
            return await (from cm in _context.CommitteeMembers
                         join u in _context.Users on cm.UserId equals u.Id into userJoin
                         from u in userJoin.DefaultIfEmpty()
                         where cm.IsActive
                         orderby cm.DisplayOrder, cm.StartDate
                         select new CommitteeMemberDto
                         {
                             Id = cm.Id,
                             UserId = cm.UserId,
                             UserName = u != null ? u.Name : null,
                             Role = cm.Role,
                             StartDate = cm.StartDate,
                             EndDate = cm.EndDate,
                             IsActive = cm.IsActive,
                             DisplayOrder = cm.DisplayOrder
                         }).ToListAsync();
        }
    }
}
