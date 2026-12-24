using EFile.Application.Interfaces.Repositories;
using EFile.Domain.Entities;
using EFile.Persistence.Context;

namespace EFile.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Users = new GenericRepository<User>(_context);
            Roles = new GenericRepository<Role>(_context);
            Teams = new GenericRepository<Team>(_context);
            Customers = new GenericRepository<Customer>(_context);
            Audits = new GenericRepository<Audit>(_context);
        }

        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Role> Roles { get; }
        public IGenericRepository<Team> Teams { get; }
        public IGenericRepository<Customer> Customers { get; }
        public IGenericRepository<Audit> Audits { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
