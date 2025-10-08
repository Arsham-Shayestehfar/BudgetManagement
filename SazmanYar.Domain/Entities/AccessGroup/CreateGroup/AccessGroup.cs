using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.AccessGroup.User;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.AccessGroup.CreateGroup
{
    public class AccessGroup :BaseEntity<long>
    {
        public string  Title { get; set; }
        public string  Description { get; set; }


        public ICollection<UserAccessGroup> UserAccesGroup { get; set; } = new List<UserAccessGroup>();

        public ICollection<DepartmentAccessGroup> DepartmentAccessGroups { get; set; } = new List<DepartmentAccessGroup>();
      
        public ICollection<RequestTypeAccessGroup> RequestTypeAccessGroups { get; set; } = new List<RequestTypeAccessGroup>();
      
        public ICollection<CreditPlaceAccessGroup> CreditPlaceAccessGroups { get; set; } = new List<CreditPlaceAccessGroup>();

    }
}
