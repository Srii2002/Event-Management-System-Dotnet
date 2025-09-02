using System.ComponentModel.DataAnnotations;

namespace EventHive.Api.Dtos
{
    public record RegisterRequest([Required, MaxLength(120)] string FullName,
                                  [Required, EmailAddress] string Email,
                                  [Required, MinLength(6)] string Password);
    public record LoginRequest([Required, EmailAddress] string Email,
                               [Required] string Password);
    public record AuthResponse(string Token, string FullName, string Email, string Role);
}