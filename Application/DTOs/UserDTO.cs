using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record UserDTO(string UserName = null!, string UserEmail = null!, bool isActive = true!);

    public record PasswordUsernameDTO(string? UserName = null!, string? UserPassword = null!);

    public record UserInformationDTO(Guid? FkIdUser = null, string? Address = null, string? Phone = null, string? ProfilePicture = null);

    public record ProfileUserDTO(UserDTO UserDTO = null!, UserInformationDTO UserInformationDTO  = null!, RoleDTO RoleDTO = null!);

    public class UpdateUserProfileDTO
    {
        public PasswordUsernameDTO? PasswordUsername { get; set; } = null!;
        public UserInformationDTO? UserInformation { get; set; } = null!;
    }

    public class RecoverPasswordDTO
    {
        [EmailAddress, Required, MaxLength(155)]
        public string UserEmail { get; set; }

        [Required, MinLength(10)]
        public string NewUserPassword { get; set; } 

    }

 
}
