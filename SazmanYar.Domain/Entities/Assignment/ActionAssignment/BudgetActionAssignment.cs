using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Assignment.ActionAssignment
{
    public class BudgetActionAssignment:BaseEntity<long>
    {
        public long AssignPrice { get; set; }
        public long PriceTillNow  { get; set; }



        public long BudgetActionId { get; set; }
        public BudgetAction BudgetAction { get; set; }


        public long BudgetAssignmentId { get; set; }
        public BudgetAssignment BudgetAssignment { get; set; }
    }
}
