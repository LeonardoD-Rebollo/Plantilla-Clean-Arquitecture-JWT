using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class UserInformation
    {
        [Key, ForeignKey("Users")]
        public Guid FkIdUser { get; set; } 

        [MaxLength(155)]
        public string? Address { get; set; }

        [MaxLength(10)]
        public string? Phone { get; set; }

        public string? ProfilePicture { get; set; }

        public Users Users { get; set; }


    }
}
