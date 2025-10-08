using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.AccessGroup.SercchForAccess
{
    public class UserPermissions
    {
        public Guid UserId { get; set; }
        public List<PermissionItemDto> CreditPlaces { get; set; } = new();
        public List<PermissionItemDto> RequestTypes { get; set; } = new();
    }
}
