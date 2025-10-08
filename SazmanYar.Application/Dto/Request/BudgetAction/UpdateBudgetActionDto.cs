
using SazmanYar.Domain.Entities.Request.BudgetAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetAction
{
    public class UpdateBudgetActionDto
    {
        public string Title { get; set; }
        //public string YearMonth { get; set; }
        //public string CostRequest { get; set; }

        public string YearMonthAndCost { get; set; }
        public long BudgetRequestId { get; set; }
    }
}
