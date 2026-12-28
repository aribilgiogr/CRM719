using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class OpportunityAction : BaseAction
    {
        public string OpportunityId { get; set; } = null!;
        public virtual Opportunity Opportunity { get; set; } = null!;
    }
}
