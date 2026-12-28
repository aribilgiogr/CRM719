using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.Contexts
{
    public class AppDb(DbContextOptions<AppDb> options) : IdentityDbContext<User, UserRole, string>(options)
    {
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<CustomerAction> CustomerActions { get; set; }

        public virtual DbSet<Lead> Leads { get; set; }
        public virtual DbSet<LeadAction> LeadActions { get; set; }

        public virtual DbSet<Opportunity> Opportunities { get; set; }
        public virtual DbSet<OpportunityAction> OpportunityActions { get; set; }
    }
}
