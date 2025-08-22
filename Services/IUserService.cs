using UserBackendDotNet.DTOs;
using UserBackendDotNet.Models;

namespace UserBackendDotNet.Services
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(CreateUserDto createUserDto);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<List<User>> GetAllUsersAsync();
        Task UpdateRefreshTokenAsync(Guid userId, string? refreshToken);
    }
}