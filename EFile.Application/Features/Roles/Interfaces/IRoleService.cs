using EFile.Application.Features.Roles.DTOs;

namespace EFile.Application.Features.Roles.Interfaces
{
    public interface IRoleService
    {
        Task CreateRoleAsync(CreateRoleDto dto);

        Task<List<RoleDto>> GetAllRolesAsync();

        Task<RoleDto?> GetRoleByIdAsync(Guid id);

        Task UpdateRoleAsync(Guid id, UpdateRoleDto dto);

        Task DeleteRoleAsync(Guid id);
    }
}
