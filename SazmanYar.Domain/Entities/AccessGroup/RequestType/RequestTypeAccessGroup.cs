using SazmanYar.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.AccessGroup.RequestType
{
    public class RequestTypeAccessGroup : BaseEntity<long>
    {
        public long RequestTypeId { get; set; }
        public  Domain.Entities.Setting.Requests.RequestType RequestType { get; set; }


        public long AccessGroupId { get; set; }
        public  Domain.Entities.AccessGroup.CreateGroup.AccessGroup AccessGroup { get; set; }



        public bool Register { get; set; }
        public bool Look { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
    }
}
