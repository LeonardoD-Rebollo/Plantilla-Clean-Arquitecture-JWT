using Domain.Entities;

namespace Application.DTOs.Responses
{
    public record RoleResponse(bool Flag, string Message = null!, RoleRegisterDTO RoleRegisterDTO = null! );
}
