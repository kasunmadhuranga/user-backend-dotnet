using System.ComponentModel.DataAnnotations;

namespace UserBackendDotNet.DTOs
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}