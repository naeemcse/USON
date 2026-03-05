using System;

namespace USON.Domain.Entities
{
    public class Donation : IEntity<Guid>
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonatedAt { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
