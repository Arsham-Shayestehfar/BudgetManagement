using SazmanYar.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.AccessGroup.CreditPlace
{
    public class CreditPlaceAccessGroup:BaseEntity<long>
    {
        public long CreditPlaceId { get; set; }
        public Domain.Entities.Setting.Credits.CreditPlace CreditPlace { get; set; }


        public long AccessGroupId { get; set; }
        public Domain.Entities.AccessGroup.CreateGroup.AccessGroup AccessGroup{ get; set; }

        public bool Register { get; set; }
        public bool Look { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
    }
}
