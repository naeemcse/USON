using System;

namespace USON.Domain.Entities
{
    public class CommitteeMember : IEntity<Guid>
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string Role { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
