using Core.Concretes.Enums;

namespace Core.Abstracts.Bases
{
    public abstract class BaseAction : BaseEntity
    {
        public string Subject { get; set; } = null!;
        public string? Note { get; set; }
        public ActionType Type { get; set; }
    }
}
