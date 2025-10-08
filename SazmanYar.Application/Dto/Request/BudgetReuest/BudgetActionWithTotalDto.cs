using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetReuest
{
    public class BudgetActionWithTotalDto
    {
        public string ActionTitle { get; set; }
        public long TotalActionCost { get; set; }
        public long Assign {  get; set; }
        public long AssignedTillNow { get; set; }
    }
}
