using Application.Contracts;
using Application.DTOs;
using Application.DTOs.Responses;
using Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly TokenService _tokenService;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository, TokenService tokenService)
        {
            this._userRepository = userRepository;
            this._roleRepository = roleRepository;
            _tokenService = tokenService;
        }

     
        

        //ENCONTRAR UN USUARIO POR EL TOKEN

        public async Task<GetUserProfilerResponse> FindProfileUserByToken(string Token)
        {
            if(Token == null || Token == "") return new GetUserProfilerResponse(false, "Not Token found", null);
            var userId = _tokenService.GetUserIdFromToken(Token);
            if (userId == null)
            {
                return new GetUserProfilerResponse(false, "Invalid Token", null);
            }

            var userProfile = await _userRepository.FindUserProfileByToken(userId);
            return new GetUserProfilerResponse(true, "Profile Retrieved Correctly", userProfile);
        }



        //ACTUALIZAR INFORMACION DE UN USUARIO

        public async Task<UpdateUserResponse> UpdateUserInformationAsync(UpdateUserProfileDTO updateUserProfileDTO, string Token)
        {

            var userId = _tokenService.GetUserIdFromToken(Token);
            if (!Guid.TryParse(userId, out Guid parsedUserId))
            {
                return new UpdateUserResponse(false, "Invalid Token");
            }

            if (updateUserProfileDTO.PasswordUsername != null &&
               (updateUserProfileDTO.PasswordUsername.UserPassword != null || updateUserProfileDTO.PasswordUsername.UserName != null))
            {
                var updateMainData = await _userRepository.UpdateUserMainData(updateUserProfileDTO.PasswordUsername, parsedUserId);
                if (updateMainData == false) return new UpdateUserResponse(false, "Error while updating user data, check the data provided");
            }



            var existingUserInfo = await _userRepository.FindUserInformationById(parsedUserId);
            if (existingUserInfo == null)
            {
                // Registramos el usuario con el ID extraído del token
                var user = await _userRepository.RegisterUserInformation(new UserInformationDTO(
                    FkIdUser: parsedUserId,
                    Address:  updateUserProfileDTO.UserInformation.Address,
                    Phone: updateUserProfileDTO.UserInformation.Phone,
                    ProfilePicture: updateUserProfileDTO.UserInformation.ProfilePicture
                ));

                return new UpdateUserResponse(true, "Data registered successfully");
            }

            // Pasamos el ID de usuario junto con el DTO
            var response = await _userRepository.UpdateUserProfile(updateUserProfileDTO, parsedUserId);
            if(response == false) return new UpdateUserResponse(false, "Error while updating user data, check the data provide");

            return new UpdateUserResponse(true, "Data updated successfully");
        }


        //RECUPERAR LA CONTRASEÑA DEL USUARIO

        public async Task<RecoverPasswordResponse> RecoverUserPassword(RecoverPasswordDTO recoverPasswordDTO)
        {
            if (recoverPasswordDTO.NewUserPassword.Length <= 8) return new RecoverPasswordResponse(false, "New password must be more than 8 characters lengh");
            var user = await _userRepository.FindUserByEmailOrUser(recoverPasswordDTO.UserEmail);
            if(user == null) return new RecoverPasswordResponse(false, "Not user found");

            var updatedUser = await _userRepository.UpdateUserPassword(user, recoverPasswordDTO.NewUserPassword);
            if(updatedUser == false) return new RecoverPasswordResponse(false, "Error while updating user password, try again later");
            return new RecoverPasswordResponse(true, "User password updated successfully, try login now");
        }

        //MACAR AL USUARIO COMO ELIMINADO (BORRADO LOGICO)

        public async Task<UserResponse> MarkUserAsDelete(Guid IdUser)
        {
            var user = await _userRepository.FindUserById(IdUser);
            if (user == null) return new UserResponse(false, "User not found");
            var deleteUser = await _userRepository.MarkUserASDelete(user);
            if (deleteUser == false) return new UserResponse(false, "Something went wrong while trying delete user");
            return new UserResponse(true, "User delete succesfully");
        }

        //ACTUALIZAR EL ESTADO DEL USUARIO, ACTIVO O INACTIVO

        public async Task<UserResponse> UpdateUserStatus(Guid IdUser)
        {
            var updateuser = false;
            bool isActive = false;
            var user = await _userRepository.FindUserById(IdUser);
            if (user == null) return new UserResponse(false, "User not found");
            if (user.IsActive)
            {
                updateuser = await _userRepository.UpdateUserActive(user, isActive);
            }
            else
            {
                updateuser = await _userRepository.UpdateUserActive(user, isActive);
            }
            if(updateuser == false) return new UserResponse(false, "Something went wrong while trying delete user");
            return new UserResponse(true, "User status update successfully");
        }



    }
}
