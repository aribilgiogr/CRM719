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

        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;

        public string AssignedUserId { get; set; } = null!;
        public virtual User AssignedUser { get; set; } = null!;

        public virtual ICollection<OpportunityAction> Actions { get; set; } = [];

        public OpportunityStage Stage { get; set; } = OpportunityStage.New;
    }
}
