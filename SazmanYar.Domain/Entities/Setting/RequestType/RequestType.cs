using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Setting.Requests
{
    public class RequestType:BaseEntity<long>
    {
        public string Title { get; set; }
        public ICollection<BudgetRequest> BudgetRequests { get; set; }


    

        public ICollection<RequestTypeAccessGroup> RequestTypeAccessGroups { get; set; } = new List<RequestTypeAccessGroup>();
    }
}
