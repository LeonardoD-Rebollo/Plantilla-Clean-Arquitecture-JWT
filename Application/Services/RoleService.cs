using Application.Contracts;
using Application.DTOs;
using Application.DTOs.Responses;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class RoleService: IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            this._roleRepository = roleRepository;
        }

         
        public async Task<List<RoleRegisterDTO>> GetAllRolesAsync()
        {
            var Roles = await _roleRepository.GetAllRolesAsync();
            return Roles;
        }

        public async Task<RoleResponse> RegisterRoleAsync(RoleRegisterDTO roleRegisterDTO)
        {
            var Role = await _roleRepository.RegisterNewRole(roleRegisterDTO);
            if (Role == null) return new RoleResponse(false, "Error while registering new role");
            return new RoleResponse(true, "Role Register completed");
        }

        public async Task<RoleResponse> RoleUpdateAsync(RoleUpdate roleUpdate)
        {
            var rol = await _roleRepository.FindRoleById(roleUpdate.IdRole);
            if (rol == null) return new RoleResponse(true, "Role not found");
            var rolUpdate = await _roleRepository.RoleDataUpdate(rol, new RoleDTO
            {
                RoleName = roleUpdate.RoleName
            });
            if(rolUpdate == false) return new RoleResponse(true, "Something went wrong, while trying to update the role");
            return new RoleResponse(true, "Role update successfully", new RoleRegisterDTO
            {
                RoleName = roleUpdate.RoleName
            });
        }

        public async Task<RoleResponse> MarkRoleAsDelete(Guid IdRole)
        {
            var rol = await _roleRepository.FindRoleById(IdRole);
            if(rol.Users.Count > 0) return new RoleResponse(true, "We cannot delete a Role thats is related to an active user");
            if (rol == null) return new RoleResponse(true, "Role not found");
            var result = await _roleRepository.MarkRolAsDelete(rol);
            if (result == false) return new RoleResponse(true, "Something went wrong, while trying to update the role");
            return new RoleResponse(true, "Role mark as delted");
        }
    }
}
