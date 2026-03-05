using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Data;
using USON.Infrastructure.Entities;

namespace USON.Infrastructure.Repositories
{
    public class AlumniProfileRepository : IAlumniProfileRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<ApplicationUser> _dbSet;

        public AlumniProfileRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Users;
        }

        public void Add(AlumniProfile entity)
        {
            var user = MapToApplicationUser(entity);
            _dbSet.Add(user);
        }

        public async Task AddAsync(AlumniProfile entity)
        {
            var user = MapToApplicationUser(entity);
            await _dbSet.AddAsync(user);
        }

        public void Edit(AlumniProfile entity)
        {
            var user = _dbSet.Find(entity.Id);
            if (user != null)
            {
                MapToApplicationUser(entity, user);
                _dbSet.Update(user);
            }
        }

        public void Delete(string id)
        {
            var user = _dbSet.Find(id);
            if (user != null)
                _dbSet.Remove(user);
        }

        public async Task DeleteAsync(string id)
        {
            var user = await _dbSet.FindAsync(id);
            if (user != null)
                _dbSet.Remove(user);
        }

        public IList<AlumniProfile> GetAll()
        {
            return _dbSet.Select(ToAlumniProfileProjection).ToList();
        }

        public async Task<IList<AlumniProfile>> GetAllAsync()
        {
            return await _dbSet.Select(ToAlumniProfileProjection).ToListAsync();
        }

        public AlumniProfile? GetById(string id)
        {
            var user = _dbSet.Find(id);
            return user == null ? null : MapToAlumniProfile(user);
        }

        public async Task<AlumniProfile?> GetByIdAsync(string id)
        {
            var user = await _dbSet.FindAsync(id);
            return user == null ? null : MapToAlumniProfile(user);
        }

        public IQueryable<AlumniProfile> GetQueryable()
        {
            return _dbSet.Select(ToAlumniProfileProjection);
        }

        private static readonly System.Linq.Expressions.Expression<Func<ApplicationUser, AlumniProfile>> ToAlumniProfileProjection = u => new AlumniProfile
        {
            Id = u.Id,
            Name = u.Name ?? string.Empty,
            Email = u.Email ?? string.Empty,
            Mobile = u.Mobile ?? string.Empty,
            PhotoPath = u.PhotoPath,
            UniversityName = u.UniversityName ?? string.Empty,
            Session = u.Session,
            DepartmentName = u.DepartmentName,
            SchoolName = u.SchoolName,
            SSCPassingYear = u.SSCPassingYear,
            CollegeName = u.CollegeName,
            HSCPassingYear = u.HSCPassingYear,
            UnionName = u.UnionName,
            WordNo = u.WordNo,
            VillageName = u.VillageName,
            Address = u.Address,
            Occupation = u.Occupation,
            CurrentLocation = u.CurrentLocation,
            Role = u.Role,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        };

        public async Task<(IEnumerable<AlumniProfile> Items, int TotalCount)> GetPagedAsync(
            string name,
            string universityName,
            string schoolName,
            string collegeName,
            string session,
            string unionName,
            string villageName,
            int page,
            int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(u => u.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(universityName))
                query = query.Where(u => u.UniversityName != null && u.UniversityName.Contains(universityName));
            if (!string.IsNullOrWhiteSpace(schoolName))
                query = query.Where(u => u.SchoolName != null && u.SchoolName.Contains(schoolName));
            if (!string.IsNullOrWhiteSpace(collegeName))
                query = query.Where(u => u.CollegeName != null && u.CollegeName.Contains(collegeName));
            if (!string.IsNullOrWhiteSpace(session))
                query = query.Where(u => u.Session != null && u.Session.Contains(session));
            if (!string.IsNullOrWhiteSpace(unionName))
                query = query.Where(u => u.UnionName != null && u.UnionName.Contains(unionName));
            if (!string.IsNullOrWhiteSpace(villageName))
                query = query.Where(u => u.VillageName != null && u.VillageName.Contains(villageName));

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(u => u.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new AlumniProfile
                {
                    Id = u.Id,
                    Name = u.Name ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Mobile = u.Mobile ?? string.Empty,
                    PhotoPath = u.PhotoPath,
                    UniversityName = u.UniversityName ?? string.Empty,
                    Session = u.Session,
                    DepartmentName = u.DepartmentName,
                    SchoolName = u.SchoolName,
                    SSCPassingYear = u.SSCPassingYear,
                    CollegeName = u.CollegeName,
                    HSCPassingYear = u.HSCPassingYear,
                    UnionName = u.UnionName,
                    WordNo = u.WordNo,
                    VillageName = u.VillageName,
                    Address = u.Address,
                    Occupation = u.Occupation,
                    CurrentLocation = u.CurrentLocation,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync();

            return (items, totalCount);
        }

        private static AlumniProfile MapToAlumniProfile(ApplicationUser u) => new()
        {
            Id = u.Id,
            Name = u.Name ?? string.Empty,
            Email = u.Email ?? string.Empty,
            Mobile = u.Mobile ?? string.Empty,
            PhotoPath = u.PhotoPath,
            UniversityName = u.UniversityName ?? string.Empty,
            Session = u.Session,
            DepartmentName = u.DepartmentName,
            SchoolName = u.SchoolName,
            SSCPassingYear = u.SSCPassingYear,
            CollegeName = u.CollegeName,
            HSCPassingYear = u.HSCPassingYear,
            UnionName = u.UnionName,
            WordNo = u.WordNo,
            VillageName = u.VillageName,
            Address = u.Address,
            Occupation = u.Occupation,
            CurrentLocation = u.CurrentLocation,
            Role = u.Role,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        };

        private static ApplicationUser MapToApplicationUser(AlumniProfile entity, ApplicationUser? existing = null)
        {
            var user = existing ?? new ApplicationUser { Id = entity.Id ?? Guid.NewGuid().ToString(), UserName = entity.Email };
            user.Name = entity.Name;
            user.Email = entity.Email;
            user.UserName = entity.Email;
            user.NormalizedUserName = entity.Email?.ToUpperInvariant();
            user.NormalizedEmail = entity.Email?.ToUpperInvariant();
            user.Mobile = entity.Mobile;
            user.PhotoPath = entity.PhotoPath;
            user.UniversityName = entity.UniversityName;
            user.Session = entity.Session;
            user.DepartmentName = entity.DepartmentName;
            user.SchoolName = entity.SchoolName;
            user.SSCPassingYear = entity.SSCPassingYear;
            user.CollegeName = entity.CollegeName;
            user.HSCPassingYear = entity.HSCPassingYear;
            user.UnionName = entity.UnionName;
            user.WordNo = entity.WordNo;
            user.VillageName = entity.VillageName;
            user.Address = entity.Address;
            user.Occupation = entity.Occupation;
            user.CurrentLocation = entity.CurrentLocation;
            user.Role = entity.Role;
            user.CreatedAt = entity.CreatedAt;
            user.UpdatedAt = entity.UpdatedAt;
            return user;
        }
    }
}
