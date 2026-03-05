using System;

namespace USON.Application.DTOs
{
    public class DonationDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonatedAt { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
