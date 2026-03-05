using System.ComponentModel.DataAnnotations;

namespace USON.Application.DTOs
{
    public class AlumniCreateDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Mobile { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string UniversityName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Session { get; set; }

        [StringLength(200)]
        public string? DepartmentName { get; set; }

        [StringLength(200)]
        public string? SchoolName { get; set; }

        [StringLength(20)]
        public string? SSCPassingYear { get; set; }

        [StringLength(200)]
        public string? CollegeName { get; set; }

        [StringLength(20)]
        public string? HSCPassingYear { get; set; }

        [StringLength(100)]
        public string? UnionName { get; set; }

        public int? WordNo { get; set; }

        [StringLength(100)]
        public string? VillageName { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(200)]
        public string? Occupation { get; set; }

        [StringLength(200)]
        public string? CurrentLocation { get; set; }

        [StringLength(50)]
        public string? Role { get; set; }
    }
}
