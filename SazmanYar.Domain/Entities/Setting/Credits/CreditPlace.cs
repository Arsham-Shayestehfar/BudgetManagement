using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Setting.Credits
{
    public class CreditPlace :BaseEntity<long>
    {
        public string Title { get; set; }
        public ICollection<BudgetRequest> BudgetRequests { get; set; }


 
        public ICollection<CreditPlaceAccessGroup> CreditPlaceAccessGroups { get; set; } = new List<CreditPlaceAccessGroup>();


    }
}
