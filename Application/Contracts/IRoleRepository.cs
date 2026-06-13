using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts
{
    public interface IRoleRepository 
    {
        Task<List<RoleRegisterDTO>> GetAllRolesAsync();

        Task<Roles> FindRoleByName(string RoleName);
        Task<Roles> RegisterNewRole(RoleRegisterDTO roleRegisterDTO);
        Task<Roles> FindRoleById(Guid IdRole);

        Task<bool?> RoleDataUpdate(Roles rol, RoleDTO roleUpdate);

        Task<bool?> MarkRolAsDelete(Roles rol);
    }
}
