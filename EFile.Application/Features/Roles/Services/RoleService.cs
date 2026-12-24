using EFile.Application.Features.Roles.DTOs;
using EFile.Application.Features.Roles.Interfaces;
using EFile.Application.Interfaces.Repositories;
using EFile.Domain.Entities;
using EFile.Application.Exceptions;

namespace EFile.Application.Features.Roles.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateRoleAsync(CreateRoleDto dto)
        {
            var existingRole = await _unitOfWork.Roles
                .FindAsync(x => x.Name == dto.Name && !x.IsDeleted);

            if (existingRole.Any())
                throw new ConflictException("Role already exists");

            var role = new Role
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _unitOfWork.Roles.AddAsync(role);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Roles
                .FindAsync(x => !x.IsDeleted);

            return roles.Select(x => new RoleDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            }).ToList();
        }

        public async Task<RoleDto?> GetRoleByIdAsync(Guid id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);

            if (role == null || role.IsDeleted)
                return null;

            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };
        }

        public async Task UpdateRoleAsync(Guid id, UpdateRoleDto dto)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);

            if (role == null || role.IsDeleted)
                throw new NotFoundException("Role not found");

            role.Name = dto.Name;
            role.Description = dto.Description;

            _unitOfWork.Roles.Update(role);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRoleAsync(Guid id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);

            if (role == null || role.IsDeleted)
                throw new NotFoundException("Role not found");

            role.IsDeleted = true;

            _unitOfWork.Roles.Update(role);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}