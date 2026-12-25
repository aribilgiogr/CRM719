using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class OpportunityAction : BaseAction
    {
        public Guid OpportunityId { get; set; }
        public virtual Opportunity Opportunity { get; set; } = null!;
    }
}
