using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using USON.Application.DTOs;
using USON.Application.Interfaces;
using USON.Domain.Entities;
using USON.Domain.Repositories;
using USON.Infrastructure.Entities;

namespace USON.Infrastructure.Services
{
    public class AlumniService : IAlumniService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public AlumniService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<PagedResultDto<AlumniDto>> GetPagedAsync(AlumniFilterDto filter)
        {
            var (items, totalCount) = await _unitOfWork.AlumniProfiles.GetPagedAsync(
                filter.Name ?? string.Empty,
                filter.UniversityName ?? string.Empty,
                filter.SchoolName ?? string.Empty,
                filter.CollegeName ?? string.Empty,
                filter.Session ?? string.Empty,
                filter.UnionName ?? string.Empty,
                filter.VillageName ?? string.Empty,
                filter.Page,
                filter.PageSize);

            return new PagedResultDto<AlumniDto>
            {
                Items = items.Select(MapToDto),
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<AlumniDto?> GetByIdAsync(string id)
        {
            var profile = await _unitOfWork.AlumniProfiles.GetByIdAsync(id);
            return profile == null ? null : MapToDto(profile);
        }

        public async Task<AlumniDto?> CreateAsync(AlumniCreateDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                Name = dto.Name,
                Mobile = dto.Mobile,
                UniversityName = dto.UniversityName,
                Session = dto.Session,
                DepartmentName = dto.DepartmentName,
                SchoolName = dto.SchoolName,
                SSCPassingYear = dto.SSCPassingYear,
                CollegeName = dto.CollegeName,
                HSCPassingYear = dto.HSCPassingYear,
                UnionName = dto.UnionName,
                WordNo = dto.WordNo,
                VillageName = dto.VillageName,
                Address = dto.Address,
                Occupation = dto.Occupation,
                CurrentLocation = dto.CurrentLocation,
                Role = dto.Role ?? "Alumni",
                CreatedAt = System.DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return null;

            await _unitOfWork.SaveChangesAsync();
            return MapToDto(new AlumniProfile
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                Mobile = user.Mobile ?? string.Empty,
                UniversityName = user.UniversityName ?? string.Empty,
                Session = user.Session,
                DepartmentName = user.DepartmentName,
                SchoolName = user.SchoolName,
                SSCPassingYear = user.SSCPassingYear,
                CollegeName = user.CollegeName,
                HSCPassingYear = user.HSCPassingYear,
                UnionName = user.UnionName,
                WordNo = user.WordNo,
                VillageName = user.VillageName,
                Address = user.Address,
                Occupation = user.Occupation,
                CurrentLocation = user.CurrentLocation,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            });
        }

        public async Task<bool> UpdateAsync(string id, AlumniUpdateDto dto)
        {
            var profile = await _unitOfWork.AlumniProfiles.GetByIdAsync(id);
            if (profile == null)
                return false;

            profile.Name = dto.Name;
            profile.Email = dto.Email;
            profile.Mobile = dto.Mobile;
            profile.UniversityName = dto.UniversityName;
            profile.Session = dto.Session;
            profile.DepartmentName = dto.DepartmentName;
            profile.SchoolName = dto.SchoolName;
            profile.SSCPassingYear = dto.SSCPassingYear;
            profile.CollegeName = dto.CollegeName;
            profile.HSCPassingYear = dto.HSCPassingYear;
            profile.UnionName = dto.UnionName;
            profile.WordNo = dto.WordNo;
            profile.VillageName = dto.VillageName;
            profile.Address = dto.Address;
            profile.Occupation = dto.Occupation;
            profile.CurrentLocation = dto.CurrentLocation;
            profile.Role = dto.Role;
            profile.UpdatedAt = System.DateTime.UtcNow;

            _unitOfWork.AlumniProfiles.Edit(profile);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return false;
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        private static AlumniDto MapToDto(AlumniProfile p) => new()
        {
            Id = p.Id ?? string.Empty,
            Name = p.Name ?? string.Empty,
            Email = p.Email ?? string.Empty,
            Mobile = p.Mobile ?? string.Empty,
            PhotoPath = p.PhotoPath,
            UniversityName = p.UniversityName ?? string.Empty,
            Session = p.Session,
            DepartmentName = p.DepartmentName,
            SchoolName = p.SchoolName,
            SSCPassingYear = p.SSCPassingYear,
            CollegeName = p.CollegeName,
            HSCPassingYear = p.HSCPassingYear,
            UnionName = p.UnionName,
            WordNo = p.WordNo,
            VillageName = p.VillageName,
            Address = p.Address,
            Occupation = p.Occupation,
            CurrentLocation = p.CurrentLocation,
            Role = p.Role,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}
