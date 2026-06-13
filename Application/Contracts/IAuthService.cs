using Application.DTOs.Responses;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IAuthService
    {
        Task<RegistrationResponse> RegisterUserAsync(RegisterUserDTO registerUserDTO);
        Task<LoginResponse> LoginUserAsync(LoginUserDTO loginUserDTO);

        Task<LoginResponse> LoginWithGoogleAsync(string idToken);

        Task<LoginResponse> RefreshUserSession(string RefreshToken);

    }
}
