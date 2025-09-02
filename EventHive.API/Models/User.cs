using System.ComponentModel.DataAnnotations;

namespace EventHive.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress, MaxLength(190)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(300)]
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Attendee;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}