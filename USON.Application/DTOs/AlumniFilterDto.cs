namespace USON.Application.DTOs
{
    public class AlumniFilterDto
    {
        public string? Name { get; set; }
        public string? UniversityName { get; set; }
        public string? SchoolName { get; set; }
        public string? CollegeName { get; set; }
        public string? Session { get; set; }
        public string? UnionName { get; set; }
        public string? VillageName { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
