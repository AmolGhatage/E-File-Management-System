using EFile.Application.Exceptions;
using EFile.Application.Features.Auth.DTOs;
using EFile.Application.Features.Auth.Interfaces;
using EFile.Application.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EFile.Application.Features.Auth.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;


        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var users = await _unitOfWork.Users
        .FindAsync(x => x.Email == dto.Email && !x.IsDeleted);

            var user = users.FirstOrDefault();

            if (user == null)
                throw new NotFoundException("Invalid email or password");

            if (!user.IsActive)
                throw new ConflictException("User is inactive");

            var passwordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!passwordValid)
                throw new NotFoundException("Invalid email or password");

            var role = await _unitOfWork.Roles
                .GetByIdAsync(user.RoleId);

            if (role == null || role.IsDeleted)
                throw new NotFoundException("Role not found");

            var claims = new[]
            {
        new Claim(
            JwtRegisteredClaimNames.Sub,
            user.Id.ToString()),

        new Claim(
            JwtRegisteredClaimNames.Email,
            user.Email),

        new Claim(
            ClaimTypes.Name,
            user.FirstName + " " + user.LastName),

        new Claim(
            ClaimTypes.Role,
            role.Name)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(
                        _configuration["Jwt:ExpiryMinutes"]!)),
                signingCredentials: credentials);

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return new LoginResponseDto
            {
                UserId = user.Id,
                FullName = user.FirstName + " " + user.LastName,
                Email = user.Email,
                Token = jwtToken
            };

        }
    }
}