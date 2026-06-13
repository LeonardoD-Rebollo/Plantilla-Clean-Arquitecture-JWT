using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid IdUser { get; set; }

        [Required, MaxLength(45)]
        public string UserName { get; set; }

        [Required, MaxLength(155), EmailAddress]
        public string UserEmail { get; set; }

        public string? UserPassword { get; set; }

        [Required, ForeignKey("Roles")]
        public Guid FkIdRole { get; set; }

        [JsonIgnore]
        public string? RefreshToken { get; set; }

        public bool IsActive { get; set; } = true;

        public UserInformation UserInformation { get; set; }

        [Required]
        public DateTime UserCreatedAt { get; set; }

        public DateTime? UserUpdatedAt { get; set; }

        public DateTime? UserDeletedAt { get; set; }

        [JsonIgnore]
        public Roles Roles { get; set; }
    }
}
