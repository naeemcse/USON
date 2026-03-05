using System;

namespace USON.Domain.Entities
{
    public class ProgramPhoto : IEntity<Guid>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public DateTime UploadedAt { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
