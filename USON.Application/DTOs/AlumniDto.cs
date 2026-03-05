using System;

namespace USON.Application.DTOs
{
    public class AlumniDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public string UniversityName { get; set; } = string.Empty;
        public string? Session { get; set; }
        public string? DepartmentName { get; set; }
        public string? SchoolName { get; set; }
        public string? SSCPassingYear { get; set; }
        public string? CollegeName { get; set; }
        public string? HSCPassingYear { get; set; }
        public string? UnionName { get; set; }
        public int? WordNo { get; set; }
        public string? VillageName { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public string? CurrentLocation { get; set; }
        public string? Role { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
