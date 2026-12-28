using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Address { get; set; }
        public string? Notes { get; set; }

        public string? AssignedUserId { get; set; }
        public virtual User? AssignedUser { get; set; }

        public string LeadId { get; set; } = null!;

        public virtual ICollection<CustomerAction> Actions { get; set; } = [];
        public virtual ICollection<Opportunity> Opportunities { get; set; } = [];
    }
}
