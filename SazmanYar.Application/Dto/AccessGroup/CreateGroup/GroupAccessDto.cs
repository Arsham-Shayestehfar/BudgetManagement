using SazmanYar.Application.Dto.AccessGroup.LinkGroup;
using SazmanYar.Application.Dto.User;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.AccessGroup.CreateGroup
{
    public class GroupAccessDto
    {
        public long Id { get; set; }    
        public string Title { get; set; }
        public string Description { get; set; }


        public List<UserLinkDto> UserAccessGroup { get; set; }



        public List<DepartmentLinkDto> DepartmentAccessGroups { get; set; }



        public List<RequestTypeLinkDto> RequestTypeAccessGroups { get; set; }



        public List<CreditPlaceLinkDto> CreditPlaceAccessGroups { get; set; }
    }
}
