using EFile.Domain.Common;
using EFile.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFile.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries<AuditableEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = DateTime.UtcNow;
                    entry.Entity.CreatedBy = "System";
                    entry.Entity.IsDeleted = false;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedOn = DateTime.UtcNow;
                    entry.Entity.ModifiedBy = "System";
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

       public DbSet<User> Users { get; set; }
       public DbSet<Role> Roles   { get; set; }
       public DbSet<Team> Teams { get; set; }
       public DbSet<Customer> Customers { get; set; }
       public DbSet<Audit> Audits { get; set; }
    }
}
