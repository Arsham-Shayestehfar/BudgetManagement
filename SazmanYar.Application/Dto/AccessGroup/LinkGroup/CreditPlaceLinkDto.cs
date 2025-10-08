using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.AccessGroup.LinkGroup
{
   public class CreditPlaceLinkDto
    {
        //public long AccessGroupId { get; set; }
        public long CreditPlaceId { get; set; }
        public bool Register { get; set; }
        public bool Look { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
    }
}
