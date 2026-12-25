using Core.Concretes.Enums;
using Microsoft.AspNetCore.Identity;

namespace Core.Concretes.Entities
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public UserRoleType Role { get; set; }

        public virtual ICollection<Lead> Leads { get; set; } = [];
        public virtual ICollection<Customer> Customers { get; set; } = [];
        public virtual ICollection<Opportunity> Opportunities { get; set; } = [];
    }
}
