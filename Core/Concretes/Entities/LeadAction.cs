using Core.Abstracts.Bases;
using Core.Concretes.Enums;

namespace Core.Concretes.Entities
{
    public class LeadAction : BaseAction
    {
        public Guid LeadId { get; set; }
        public virtual Lead Lead { get; set; } = null!;
    }
}
