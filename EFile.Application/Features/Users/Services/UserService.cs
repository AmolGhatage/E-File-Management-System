using EFile.Application.Features.Users.DTOs;
using EFile.Application.Features.Users.Interfaces;
using EFile.Application.Interfaces.Repositories;
using EFile.Domain.Entities;
using EFile.Application.Exceptions;

namespace EFile.Application.Features.Users.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateUserAsync(CreateUserDto dto)
        {
            var existingUser = await _unitOfWork.Users
        .FindAsync(x => x.Email == dto.Email && !x.IsDeleted);

            if (existingUser.Any())
                throw new ConflictException("Email already exists");

            var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);

            System.Diagnostics.Debug.WriteLine($"RoleId = {dto.RoleId}");
            System.Diagnostics.Debug.WriteLine($"Role Found = {role != null}");

            if (role == null)
                throw new NotFoundException("Role NOT FOUND");

            var team = await _unitOfWork.Teams.GetByIdAsync(dto.TeamId);

            System.Diagnostics.Debug.WriteLine($"TeamId = {dto.TeamId}");
            System.Diagnostics.Debug.WriteLine($"Team Found = {team != null}");

            if (team == null)
                throw new NotFoundException("Team NOT FOUND");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true,
                RoleId = dto.RoleId,
                TeamId = dto.TeamId
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users
        .FindAsync(x => !x.IsDeleted);

            return users.Select(x => new UserDto
            {
                Id = x.Id,
                FullName = x.FirstName + " " + x.LastName,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                IsActive = x.IsActive,

                RoleId = x.RoleId,
                TeamId = x.TeamId
            }).ToList();
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);

            if (user == null || user.IsDeleted)
                return null;

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FirstName + " " + user.LastName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                IsActive = user.IsActive
            };
        }

        public async Task UpdateUserAsync(Guid id, UpdateUserDto dto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("User not found");

            var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);

            if (role == null)
                throw new NotFoundException("Role not found");

            var Team = await _unitOfWork.Teams.GetByIdAsync(dto.TeamId);

            if (Team == null)
                throw new NotFoundException("Team not found");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.RoleId = dto.RoleId;
            user.TeamId = dto.TeamId;
            user.IsActive = dto.IsActive;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("User not found");

            user.IsDeleted = true;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}