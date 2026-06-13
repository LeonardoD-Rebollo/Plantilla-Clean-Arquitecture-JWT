using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Roles
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid IdRole { get; set; }

        [Required]
        [MaxLength(75)]
        public string RoleName { get; set; }

        [Required]
        public DateTime RoleCreatedAt { get; set; } = DateTime.Now;

        public DateTime? RoleUpdatedAt { get; set; }

        public DateTime? RoleDeletedAt { get; set; }

        public ICollection<Users> Users { get; set; } = new List<Users>();
    }
}
