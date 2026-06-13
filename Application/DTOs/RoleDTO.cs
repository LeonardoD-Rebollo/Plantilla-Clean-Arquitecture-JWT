using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record RoleDTO(string RoleName = null!);

    public record RoleUpdate(Guid IdRole , string RoleName = null!);
}
