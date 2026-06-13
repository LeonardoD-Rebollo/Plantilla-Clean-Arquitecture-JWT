using Domain.Entities;
using Application.DTOs;

namespace Application.Contracts
{
    public interface IUserRepository
    {
        Task<Users?> FindUserByEmailOrUser(string Identifier);

        Task<Users> FindUserById(Guid IdUser);
        Task<ProfileUserDTO?> FindUserProfileByToken(string IdUser);

        Task<UserInformation?> FindUserInformationById(Guid FkIdUser);
        Task<bool?> RegisterUserInformation(UserInformationDTO userInformationDTO);

        Task<bool?> UpdateUserProfile( UpdateUserProfileDTO updateUserProfileDTO, Guid FkIdUser);

        Task<bool?> UpdateUserPassword(Users users, string NewUserPassword);

        Task<bool?> UpdateUserMainData(PasswordUsernameDTO passwordUsernameDTO, Guid dUser);

        Task<bool?> MarkUserASDelete(Users users);

        Task<bool> UpdateUserActive(Users users, bool status);

    }
}
