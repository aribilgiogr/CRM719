using Core.Abstracts.Bases;
using Core.Concretes.Enums;

namespace Core.Concretes.Entities
{
    public class Opportunity : BaseEntity
    {
        public string Title { get; set; } = null!;
        public decimal Value { get; set; }
        public CurrencyCode CurrencyCode { get; set; } = CurrencyCode.TRY;
        public string? Detail { get; set; }

        public Guid CustomerId { get; set; }
        public virtual Customer Customer { get; set; } = null!;

        public Guid AssignedUserId { get; set; }
        public virtual User AssignedUser { get; set; } = null!;

        public virtual ICollection<OpportunityAction> Actions { get; set; } = [];

        public OpportunityStage Stage { get; set; } = OpportunityStage.New;
    }
}
