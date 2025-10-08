using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Request.BudgetRequest
{
    public class TotalBudgetRequest 
    {
        public long DepartmentId {  get; set; }
        public string Title { get; set; }
        public long   BudgetRequestId { get; set; }
        public long TotalCost { get; set; }
    
    }
}
