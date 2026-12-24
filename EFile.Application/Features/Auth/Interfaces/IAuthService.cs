using EFile.Application.Features.Auth.DTOs;

namespace EFile.Application.Features.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}