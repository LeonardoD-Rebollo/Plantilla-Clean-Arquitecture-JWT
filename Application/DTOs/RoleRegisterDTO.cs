using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RoleRegisterDTO
    {
        public Guid IdRole { get; set; } 
        
        [Required]
        public string RoleName { get; set; }

    }
}
