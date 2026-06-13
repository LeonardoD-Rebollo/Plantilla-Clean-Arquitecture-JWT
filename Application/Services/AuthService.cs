using Application.Contracts;
using Application.DTOs.Responses;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IAuthRepository _authRepository;
        private readonly TokenService _tokenService;
        private readonly string _googleClientId; // Cambié el nombre para seguir la convención

        public AuthService(IUserRepository userRepository,
                           IAuthRepository authRepository,
                           IRoleRepository roleRepository,
                           TokenService tokenService,
                           IConfiguration configuration)
        {
            _userRepository = userRepository;
            _authRepository = authRepository;
            _roleRepository = roleRepository;
            _tokenService = tokenService;
            _configuration = configuration;

            // Aquí es donde asignas el valor de la configuración a la propiedad
            _googleClientId = _configuration["Google:ClientId"];
        }
        public async Task<LoginResponse> LoginUserAsync(LoginUserDTO loginUserDTO)
        {
            var getUser = await _userRepository.FindUserByEmailOrUser(loginUserDTO.Identifier);
            if (getUser == null) return new LoginResponse(false, "User not found");
            if(getUser.IsActive == false) return new LoginResponse(false, "User account has been deactivate, contact whit an user administrator if you think this is an error");
            bool checkPassword = BCrypt.Net.BCrypt.Verify(loginUserDTO.UserPassword, getUser.UserPassword);
            if (!checkPassword)
                return new LoginResponse(false, "Invalid Credentials");

            var token = _tokenService.GenerateJWTToken(getUser, getUser.Roles.RoleName);
            string refreshToken = _tokenService.GenerateRefreshToken(getUser.IdUser);
            var saveRefreshToken = await _authRepository.UpdateRefreshToken(getUser, refreshToken);
            if (saveRefreshToken == false) return new LoginResponse(false, "Something went wrong, please try again later");
            return new LoginResponse(true, "Login successfully", token, refreshToken);
        }

        public async Task<RegistrationResponse> RegisterUserAsync(RegisterUserDTO registerUserDTO)
        {
            string Identifier = null;
            if (registerUserDTO.UserEmail == null || registerUserDTO.UserEmail == "")
            {
                Identifier = registerUserDTO.UserName;
            }
            else
            {
                Identifier = registerUserDTO.UserEmail;
            }
            // Verificar si el usuario ya existe
            var existingUser = await _userRepository.FindUserByEmailOrUser(Identifier);
            if (existingUser != null)
                return new RegistrationResponse(false, "User Already Exists");

            // Si el rol es NULL o un GUID vacío, asignar uno válido
            if (registerUserDTO.FkIdRole == null || registerUserDTO.FkIdRole == Guid.Empty)
            {
                var defaultRole = await GetDefultRole("User");

                if (defaultRole == default || defaultRole == Guid.Empty) return new RegistrationResponse(false, "Failed to create default role.");

                registerUserDTO.FkIdRole = defaultRole;
                
            }
            // Validar nuevamente que el FkIdRole es válido antes de insertar el usuario
            if (registerUserDTO.FkIdRole == null || registerUserDTO.FkIdRole == Guid.Empty)
                return new RegistrationResponse(false, "Invalid role assignment.");

            // Registrar el usuario
            var user = await _authRepository.RegisterNewUser(registerUserDTO);
            return new RegistrationResponse(true, "Registration Completed", new UserDTO(
                user.UserName, user.UserName
            ));
        }

        public async Task<LoginResponse> RefreshUserSession(string RefreshToken)
        {
            var IdUser = _tokenService.GetUserIdFromToken(RefreshToken);
            if (IdUser == null) return new LoginResponse(false, "RefreshToken is invalid");
            var user = await _userRepository.FindUserById(Guid.Parse(IdUser));
            if (user == null) return new LoginResponse(false, "Not user found");
            if (user.RefreshToken == RefreshToken)
            {
                var newToken = _tokenService.GenerateJWTToken(user, user.Roles.RoleName);
                var newRefreshToken = _tokenService.GenerateRefreshToken(user.IdUser);
                var upRefreshToken = _authRepository.UpdateRefreshToken(user, newRefreshToken);
                if (newToken != null && newRefreshToken != null)
                    return new LoginResponse(true, "Session Update Succefully", newToken, newRefreshToken);
            }
            return new LoginResponse(false, "RefreshToken is invalid");


        }


        public async Task<Guid> GetDefultRole(string roleName)
        {
            var defaultRole = await _roleRepository.FindRoleByName("User");

            if (defaultRole == null)
            {
                var result = await _roleRepository.RegisterNewRole(new RoleRegisterDTO { RoleName = "User" });

                // Asegurar que el rol se haya creado correctamente antes de asignarlo
                if (result == null || result.IdRole == Guid.Empty)
                    return default;

                return result.IdRole;
            }
            else
            {
                return defaultRole.IdRole;
            }
        }



        //AUTH-GOOGLE

        public async Task<LoginResponse> LoginWithGoogleAsync(string idToken)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string> { _googleClientId }
            };

            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
                var user = await _userRepository.FindUserByEmailOrUser(payload.Email);
               
                if (user == null)
                {
                        var defaultRole = await GetDefultRole("User");

                        if (defaultRole == default || defaultRole == Guid.Empty) return new LoginResponse(false, "Failed to create default role.");

                    
                    var newuser = new RegisterUserDTO
                    {
                        UserEmail = payload.Email,
                        UserName = payload.Name,
                        UserPassword = null,
                        FkIdRole = defaultRole,
                        UserCreatedAt = DateTime.Now
                    };

                    await _authRepository.RegisterNewUser(newuser);
                    return new LoginResponse(true, "Google sign-up successfully");
                }
                if (user.IsActive == false) return new LoginResponse(false, "User account has been deactivate, contact whit an user administrator if you think this is an error");
                // ✅ Genera el JWT para el usuario autenticado
                var token = _tokenService.GenerateJWTToken(user, user.Roles.RoleName);
                var refreshToken = _tokenService.GenerateRefreshToken(user.IdUser);
                var upRefreshToken = await _authRepository.UpdateRefreshToken(user, refreshToken);
                if(token != null && refreshToken != null && upRefreshToken != false)
                    return new LoginResponse(true, "Google Authentication successfully", token, refreshToken);
                else
                    return new LoginResponse(false, "Failed to create tokens, please try again later.");
            }
            catch (Exception)
            {
                return null;
            }
        }


    }
}
