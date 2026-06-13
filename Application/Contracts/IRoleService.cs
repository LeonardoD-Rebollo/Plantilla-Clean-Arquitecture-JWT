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
    public interface IRoleService
    {
        Task<List<RoleRegisterDTO>> GetAllRolesAsync();
        Task<RoleResponse> RegisterRoleAsync(RoleRegisterDTO roleRegisterDTO);
        Task<RoleResponse> RoleUpdateAsync(RoleUpdate roleUpdate);
        Task<RoleResponse> MarkRoleAsDelete(Guid IdRole);
    }
}
