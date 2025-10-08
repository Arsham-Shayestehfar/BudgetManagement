using SazmanYar.Application.Dto.AccessGroup.LinkGroup;
using SazmanYar.Application.Dto.User;
using SazmanYar.Domain.Entities.AccessGroup.User;
using SazmanYar.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.AccessGroup.CreateGroup
{
    public class UpdateAccessGroupDto
    {
        public string Title { get; set; }
        public string Description { get; set; }


        public ICollection<UserLinkDto> UserAccessGroups { get; set; }



        public List<DepartmentLinkDto> DepartmentAccessGroups { get; set; }



        public List<RequestTypeLinkDto> RequestTypeAccessGroups { get; set; }



        public List<CreditPlaceLinkDto> CreditPlaceAccessGroups { get; set; }
    }
}
