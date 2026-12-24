using EFile.Domain.Entities;

namespace EFile.Application.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<Role> Roles { get; }
        IGenericRepository<Team> Teams { get; }
        IGenericRepository<Customer> Customers { get; }
        IGenericRepository<Audit> Audits { get; }

        Task<int> SaveChangesAsync();
    }
}
