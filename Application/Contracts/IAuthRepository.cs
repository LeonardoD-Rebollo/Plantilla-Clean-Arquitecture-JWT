using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IAuthRepository
    {
        Task<Users> RegisterNewUser(RegisterUserDTO registerUserDTO);

        Task<bool?> UpdateRefreshToken(Users users, string Token);
    }
}
