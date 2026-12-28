using Core.Abstracts.Bases;
using Core.Concretes.Enums;

namespace Core.Concretes.Entities
{
    public class Lead : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public LeadSource Source { get; set; } = LeadSource.Unknown;
        public LeadStatus Status { get; set; } = LeadStatus.New;
        public string? Notes { get; set; }

        public string? AssignedUserId { get; set; }
        public virtual User? AssignedUser { get; set; }

        public DateTime? ConvertedAt { get; set; }
        public string? ConvertedCustomerId { get; set; }

        public virtual ICollection<LeadAction> Actions { get; set; } = [];
    }
}
