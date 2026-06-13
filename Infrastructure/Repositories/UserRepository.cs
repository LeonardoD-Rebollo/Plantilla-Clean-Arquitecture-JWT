using Application.Contracts;
using Application.DTOs;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Users?> FindUserByEmailOrUser(string Identifier) =>
            await _context.Users
                .Include(x => x.Roles)
                .Where(x => x.UserEmail == Identifier || x.UserName == Identifier)
                .FirstOrDefaultAsync();

        public async Task<Users> FindUserById(Guid IdUser) =>
            await _context.Users.Include(x=> x.Roles).FirstOrDefaultAsync(u => u.IdUser == IdUser);



        

        public async Task<ProfileUserDTO?> FindUserProfileByToken(string IdUser)
        {
            var query = @"
        SELECT u.*, ui.*, r.* 
        FROM Users u
        LEFT JOIN UserInformation ui ON ui.FkIdUser = u.IdUser
        INNER JOIN Roles r ON r.IdRole = u.FkIdRole
        WHERE u.IdUser = {0}";

            var result = await _context.Users
                .FromSqlRaw(query, IdUser)
                .Include(u => u.UserInformation)
                .Include(u => u.Roles)
                .FirstOrDefaultAsync();

            // Si no encuentra nada con la consulta SQL, intenta obtener el usuario sin SQL
            if (result == null)
            {
                result = await _context.Users
                    .Include(u => u.UserInformation)
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.IdUser == Guid.Parse(IdUser));
            }

            if (result == null)
                return null; // Retorna null si el usuario no existe

            return new ProfileUserDTO
            {
                UserDTO = new UserDTO
                {
                    UserName = result.UserName,
                    UserEmail = result.UserEmail,
                    isActive = result.IsActive
                },
                UserInformationDTO = result.UserInformation != null ? new UserInformationDTO
                {
                    FkIdUser = result.IdUser,
                    Address = result.UserInformation.Address,
                    Phone = result.UserInformation.Phone,
                    ProfilePicture = result.UserInformation.ProfilePicture
                } : null, // Si UserInformation es null, asigna null
                RoleDTO = new RoleDTO
                {
                    RoleName = result.Roles.RoleName
                }
            };
        }
        public async Task<UserInformation?> FindUserInformationById(Guid FkIdUser) =>
             await _context.UserInformation
                .FirstOrDefaultAsync(u => u.FkIdUser == FkIdUser);



        public async Task<bool?> RegisterUserInformation(UserInformationDTO userInformationDTO)
        {
            if (!userInformationDTO.FkIdUser.HasValue || userInformationDTO.FkIdUser == Guid.Empty)
            {
                return false; // Evita errores si `FkIdUser` no se envía
            }

            _context.UserInformation.Add(new UserInformation
            {
                FkIdUser = userInformationDTO.FkIdUser.Value,
                Address = userInformationDTO.Address,
                Phone = userInformationDTO.Phone,
                ProfilePicture = userInformationDTO.ProfilePicture,
            });

            var result = await _context.SaveChangesAsync();
            return result > 0;
        }


        public async Task<bool?> UpdateUserProfile(UpdateUserProfileDTO updateUserProfileDTO, Guid FkIdUser)
        {
            var existingUser = await _context.UserInformation.FindAsync(FkIdUser);
            if (existingUser == null)
            {
                return false; // Usuario no encontrado
            }

            // Verificamos si UserInformation es null antes de acceder a sus propiedades
            if (updateUserProfileDTO.UserInformation == null)
            {
                return true; // No hay datos que actualizar, pero no es un error
            }

            // Actualizar solo los valores que no sean nulos o vacíos
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.Address))
                existingUser.Address = updateUserProfileDTO.UserInformation.Address;
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.Phone))
                existingUser.Phone = updateUserProfileDTO.UserInformation.Phone;
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.ProfilePicture))
                existingUser.ProfilePicture = updateUserProfileDTO.UserInformation.ProfilePicture;

            existingUser.Users.UserUpdatedAt = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.Phone) && updateUserProfileDTO.UserInformation.Phone.Length > 10)
                return false;

            // Adjuntamos la entidad y marcamos solo las propiedades modificadas
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.Address))
                _context.Entry(existingUser).Property(x => x.Address).IsModified = true;
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.Phone))
                _context.Entry(existingUser).Property(x => x.Phone).IsModified = true;
            if (!string.IsNullOrWhiteSpace(updateUserProfileDTO.UserInformation.ProfilePicture))
                _context.Entry(existingUser).Property(x => x.ProfilePicture).IsModified = true;

            _context.Entry(existingUser).Property(x => x.Users.UserUpdatedAt).IsModified = true;

            var result = await _context.SaveChangesAsync();
            return result > 0;
        }



        public async Task<bool?> UpdateUserMainData(PasswordUsernameDTO passwordUsernameDTO, Guid dUser)
        {
            var user = new Users { IdUser = dUser };

            bool updated = false;

            if (!string.IsNullOrWhiteSpace(passwordUsernameDTO.UserName))
            {
                user.UserName = passwordUsernameDTO.UserName;
                _context.Entry(user).Property(u => u.UserName).IsModified = true;
                updated = true;
            }

            if (!string.IsNullOrWhiteSpace(passwordUsernameDTO.UserPassword))
            {
                user.UserPassword =  BCrypt.Net.BCrypt.HashPassword(passwordUsernameDTO.UserPassword);
                _context.Entry(user).Property(u => u.UserPassword).IsModified = true;
                updated = true;
            }

            user.UserUpdatedAt = DateTime.Now;
            _context.Entry(user).Property(u => u.UserUpdatedAt).IsModified = true;

            if (updated)
                await _context.SaveChangesAsync();

            return updated;
        }

        public async Task<bool?> UpdateUserPassword(Users users, string newPassword)
        {
            users.UserPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.Entry(users).Property(u => u.UserPassword).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }

        public async Task<bool?> MarkUserASDelete(Users users)
        {
            users.UserDeletedAt = DateTime.Now;
            _context.Entry(users).Property(u => u.UserDeletedAt).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }


        public async Task<bool> UpdateUserActive(Users users, bool status)
        {
            users.IsActive = status;
            _context.Entry(users).Property(u => u.IsActive).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }















    }
}
