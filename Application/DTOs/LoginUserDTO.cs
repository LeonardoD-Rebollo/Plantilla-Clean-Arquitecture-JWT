using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class LoginUserDTO
    {
        [MaxLength(155)]
        public string? Identifier { get; set; } = string.Empty;

        [Required, MaxLength(75)]
        public string UserPassword { get; set; } = string.Empty;
    }
}
