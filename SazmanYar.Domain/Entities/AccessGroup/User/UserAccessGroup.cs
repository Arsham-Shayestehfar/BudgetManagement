using SazmanYar.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.AccessGroup.User
{
    public class UserAccessGroup : BaseEntity<long>
    {
        public Guid? UserId { get; set; }
        public Domain.Entities.User.User User { get; set; }

        public long AccessGroupId { get; set; }
        public Domain.Entities.AccessGroup.CreateGroup.AccessGroup AccessGroup { get; set; }
    }
}
