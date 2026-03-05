using System;

namespace USON.Domain.Entities
{
    /// <summary>
    /// Domain representation of alumni/user profile data.
    /// Maps to ApplicationUser in Infrastructure.
    /// </summary>
    public class AlumniProfile : IEntity<string>
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string PhotoPath { get; set; }
        public string UniversityName { get; set; }
        public string Session { get; set; }
        public string DepartmentName { get; set; }
        public string SchoolName { get; set; }
        public string SSCPassingYear { get; set; }
        public string CollegeName { get; set; }
        public string HSCPassingYear { get; set; }
        public string UnionName { get; set; }
        public int? WordNo { get; set; }
        public string VillageName { get; set; }
        public string Address { get; set; }
        public string Occupation { get; set; }
        public string CurrentLocation { get; set; }
        public string Role { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
