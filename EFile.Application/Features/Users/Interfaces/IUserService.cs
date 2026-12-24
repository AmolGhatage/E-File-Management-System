using EFile.Application.Features.Users.DTOs;

namespace EFile.Application.Features.Users.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task CreateUserAsync(CreateUserDto dto);
        Task UpdateUserAsync(Guid id, UpdateUserDto dto);
        Task DeleteUserAsync(Guid id);
    }
}
