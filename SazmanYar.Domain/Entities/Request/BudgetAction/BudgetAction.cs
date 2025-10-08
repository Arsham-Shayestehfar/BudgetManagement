using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Request.BudgetAction
{
    public class BudgetAction :BaseEntity<long>
    {
        public string Title { get; set; }
        public string YearMonthAndCost { get; set; } 

        public SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest BudgetRequest { get; set; }
        public long BudgetRequestId { get; set; }

   

        public List<BudgetActionAssignment> BudgetActionAssignments { get; set; } = new();
    }
}
