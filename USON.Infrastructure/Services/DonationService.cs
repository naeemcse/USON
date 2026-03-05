using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Domain.Entities;
using USON.Infrastructure.Data;

namespace USON.Infrastructure.Services
{
    public class DonationService : IDonationService
    {
        private readonly ApplicationDbContext _context;

        public DonationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<DonationDto>> GetPagedAsync(int page, int pageSize)
        {
            var query = from d in _context.Donations
                        join u in _context.Users on d.UserId equals u.Id into userJoin
                        from u in userJoin.DefaultIfEmpty()
                        orderby d.DonatedAt descending
                        select new DonationDto
                        {
                            Id = d.Id,
                            UserId = d.UserId,
                            UserName = u != null ? u.Name : null,
                            Amount = d.Amount,
                            DonatedAt = d.DonatedAt,
                            Note = d.Note,
                            CreatedAt = d.CreatedAt
                        };

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<DonationDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<DonationDto>> GetByUserIdAsync(string userId)
        {
            return await _context.Donations
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonatedAt)
                .Select(d => new DonationDto
                {
                    Id = d.Id,
                    UserId = d.UserId,
                    Amount = d.Amount,
                    DonatedAt = d.DonatedAt,
                    Note = d.Note,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<DonationDto?> CreateAsync(DonationCreateDto dto)
        {
            var donation = new Donation
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                Amount = dto.Amount,
                DonatedAt = dto.DonatedAt,
                Note = dto.Note,
                CreatedAt = DateTime.UtcNow
            };
            await _context.Donations.AddAsync(donation);
            await _context.SaveChangesAsync();
            return new DonationDto
            {
                Id = donation.Id,
                UserId = donation.UserId,
                Amount = donation.Amount,
                DonatedAt = donation.DonatedAt,
                Note = donation.Note,
                CreatedAt = donation.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null)
                return false;
            _context.Donations.Remove(donation);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
