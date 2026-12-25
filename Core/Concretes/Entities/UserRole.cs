using Microsoft.AspNetCore.Identity;

namespace Core.Concretes.Entities
{
    public class UserRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
