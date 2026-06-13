using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Responses
{
    public record UserResponse(bool Flag, string Message = null!);
    public record LoginResponse(bool Flag, string Message = null!, string Token = null!, string RefreshToken = null!);
    public record RegistrationResponse(bool Flag, string Message = null!, UserDTO UserDTO = null!);
    public record GetUserProfilerResponse(bool Flag, string Message = null!, ProfileUserDTO ProfileUserDTO = null!);
    public record UpdateUserResponse(bool Flag, string Message = null!);
    public record RecoverPasswordResponse(bool Flag, string Message = null!);
}
