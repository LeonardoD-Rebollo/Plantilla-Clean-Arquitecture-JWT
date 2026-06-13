using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class RegisterUserDTO
    {
        [Required, MaxLength(45)]
        public string UserName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(155)]
        public string UserEmail { get; set; } = string.Empty;

        [Required, MaxLength(75)]
        public string? UserPassword { get; set; } = string.Empty;

        [Required]
        public Guid FkIdRole { get; set; } = Guid.Empty;

        public DateTime UserCreatedAt { get; set; } = DateTime.Now;
    }
}
