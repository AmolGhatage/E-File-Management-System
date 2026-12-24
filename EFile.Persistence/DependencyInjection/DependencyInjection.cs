using EFile.Application.Features.Audits.Interfaces;
using EFile.Application.Features.Audits.Services;
using EFile.Application.Features.Auth.Interfaces;
using EFile.Application.Features.Auth.Services;
using EFile.Application.Features.Customer.Interfaces;
using EFile.Application.Features.Customer.Services;
using EFile.Application.Features.Roles.Interfaces;
using EFile.Application.Features.Roles.Services;
using EFile.Application.Features.Teams.Interfaces;
using EFile.Application.Features.Teams.Services;
using EFile.Application.Features.Users.Interfaces;
using EFile.Application.Features.Users.Services;
using EFile.Application.Interfaces.Repositories;
using EFile.Persistence.Context;
using EFile.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EFile.Persistence.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(Options =>
                Options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ITeamService, TeamService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}

