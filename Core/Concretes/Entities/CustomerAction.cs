using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class CustomerAction : BaseAction
    {
        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
    }
}
