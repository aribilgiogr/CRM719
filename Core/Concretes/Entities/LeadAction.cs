using Core.Abstracts.Bases;
using Core.Concretes.Enums;

namespace Core.Concretes.Entities
{
    public class LeadAction : BaseAction
    {
        public string LeadId { get; set; } = null!;
        public virtual Lead Lead { get; set; } = null!;
    }
}
