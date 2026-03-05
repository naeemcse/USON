using System;

namespace USON.Application.DTOs
{
    public class ProgramPhotoDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
