using SazmanYar.Domain.Entities.AccessGroup.CreateGroup;
using SazmanYar.Domain.Entities.AccessGroup.User;
using SazmanYar.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.User
{
    public class User : BaseEntity<Guid>
    {
        public string UserName { get; set; }
        public string Password { get; set; }




        public ICollection<UserAccessGroup> UserAccessGroups { get; set; } = new List<UserAccessGroup>();

  
    }
}
