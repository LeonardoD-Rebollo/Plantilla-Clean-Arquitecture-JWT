using Application.Contracts;
using Application.DTOs;
using Domain.Entities;
using Infrastructure.Context;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext appDbContext)
        {
            this._context = appDbContext;
        }
        public async Task<List<RoleRegisterDTO>> GetAllRolesAsync()
        {
            return await _context.Roles
                .Where(x => !x.RoleDeletedAt.HasValue)
                .Select(role => new RoleRegisterDTO
                {
                    IdRole = role.IdRole,
                    RoleName = role.RoleName
                })
                .ToListAsync();
        }


        public async Task<Roles> FindRoleByName(string RoleName)
        {
            var Role = await _context.Roles.Where(x=> x.RoleName == RoleName).FirstOrDefaultAsync();
            return Role;
        }
        public async Task<Roles> RegisterNewRole(RoleRegisterDTO roleRegisterDTO)
        {
            var Role = new Roles()
            {
                RoleName = roleRegisterDTO.RoleName
            };
            await _context.Roles.AddAsync(Role);
            await _context.SaveChangesAsync();
            return Role;
        }

        public async Task<Roles> FindRoleById(Guid IdRole) =>
          await _context.Roles
              .Include(x => x.Users) 
              .FirstOrDefaultAsync(x => x.IdRole == IdRole);



        public async Task<bool?> RoleDataUpdate(Roles rol, RoleDTO roleUpdate)
        {        
            rol.RoleName = roleUpdate.RoleName;
            rol.RoleUpdatedAt = DateTime.Now;
            _context.Entry(rol).Property(u => u.RoleName).IsModified = true;
            _context.Entry(rol).Property(u => u.RoleUpdatedAt).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }


        public async Task<bool?> MarkRolAsDelete(Roles rol)
        {
            rol.RoleDeletedAt = DateTime.Now;
            _context.Entry(rol).Property(u => u.RoleDeletedAt).IsModified = true;
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }
    }
}
