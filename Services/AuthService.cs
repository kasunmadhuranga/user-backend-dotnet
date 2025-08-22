using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserBackendDotNet.DTOs;

namespace UserBackendDotNet.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public AuthService(IUserService userService, IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        public async Task<object> LoginAsync(LoginDto loginDto)
        {
            var user = await _userService.GetUserByEmailAsync(loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var accessToken = GenerateJwtToken(user.Id, user.Email, TimeSpan.FromMinutes(15));
            var refreshToken = GenerateJwtToken(user.Id, user.Email, TimeSpan.FromDays(7));

            await _userService.UpdateRefreshTokenAsync(user.Id, refreshToken);

            return new
            {
                access_token = accessToken,
                refresh_token = refreshToken,
                user = new
                {
                    id = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    status = user.Status,
                    role = user.Role
                }
            };
        }

        public async Task<object> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var principal = GetPrincipalFromToken(refreshToken);
                var userId = Guid.Parse(principal.FindFirst("sub")?.Value ?? "");
                var user = await _userService.GetUserByIdAsync(userId);

                if (user == null || user.RefreshToken != refreshToken)
                {
                    throw new UnauthorizedAccessException("Invalid refresh token");
                }

                var newAccessToken = GenerateJwtToken(user.Id, user.Email, TimeSpan.FromMinutes(15));

                return new { access_token = newAccessToken };
            }
            catch
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }
        }

        public async Task LogoutAsync(Guid userId)
        {
            await _userService.UpdateRefreshTokenAsync(userId, null);
        }

        private string GenerateJwtToken(Guid userId, string email, TimeSpan expiry)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"] ?? "your-secret-key"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("sub", userId.ToString()),
                new Claim("email", email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.Add(expiry),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private ClaimsPrincipal GetPrincipalFromToken(string token)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"] ?? "your-secret-key"));

            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
    }
}