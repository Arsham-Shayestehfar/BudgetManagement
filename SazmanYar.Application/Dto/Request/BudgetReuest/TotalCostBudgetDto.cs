using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetReuest
{
    public class TotalCostBudgetDto
    {
        public  long  BudgetRequestId { get; set; }
        public long TotalCost {  get; set; }
        public long DepartmentId { get; set; }
        public string Title { get; set; }

    }
}
