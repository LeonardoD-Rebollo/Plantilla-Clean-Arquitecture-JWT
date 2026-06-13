using Application.DTOs;
using Application.DTOs.Responses;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IUserService
    {
        Task<GetUserProfilerResponse> FindProfileUserByToken(string Token);
        Task<UpdateUserResponse> UpdateUserInformationAsync(UpdateUserProfileDTO updateUserProfileDTO, string Token);

        Task<RecoverPasswordResponse> RecoverUserPassword(RecoverPasswordDTO recoverPasswordDTO);

        Task<UserResponse> MarkUserAsDelete(Guid IdUser);
        Task<UserResponse> UpdateUserStatus(Guid IdUser);
    }
}
