using Application.Contracts;
using Application.DTOs;
using Domain.Entities;
using Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            this._context = context;
        }





        public async Task<Users> RegisterNewUser(RegisterUserDTO registerUserDTO)
        {
            var user = new Users()
            {
                UserName = registerUserDTO.UserName,
                UserEmail = registerUserDTO.UserEmail,
                UserPassword = registerUserDTO.UserPassword != null ? BCrypt.Net.BCrypt.HashPassword(registerUserDTO.UserPassword) : null,
                FkIdRole = registerUserDTO.FkIdRole,
                UserCreatedAt = DateTime.Now
               
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }


        public async Task<bool?> UpdateRefreshToken(Users users, string Token)
        {
            users.RefreshToken = Token;
            _context.Entry(users).Property(u => u.RefreshToken).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

    }
}
