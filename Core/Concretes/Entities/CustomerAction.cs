using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class CustomerAction : BaseAction
    {
        public Guid CustomerId { get; set; }
        public virtual Customer Customer { get; set; } = null!;
    }
}
