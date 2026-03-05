using System.ComponentModel.DataAnnotations;

namespace USON.Application.DTOs
{
    public class NoticeCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
