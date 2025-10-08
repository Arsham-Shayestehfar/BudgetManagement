using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.AccessGroup.SercchForAccess
{
     public class PermissionItemDto
    {
        public long Id { get; set; }
        public List<string> Permissions { get; set; } = new();
    }
}
