using UserBackendDotNet.DTOs;

namespace UserBackendDotNet.Services
{
    public interface IAuthService
    {
        Task<object> LoginAsync(LoginDto loginDto);
        Task<object> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(Guid userId);
    }
}