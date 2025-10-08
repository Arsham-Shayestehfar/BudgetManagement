using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment
{
    public class GetByActionsAssignmentDto
    {
        public string Title { get; set; }
        public long BudgetActionId { get; set; }
        public long TotalActionCost { get; set; }
        public long AssignPriceTillNow { get; set; }
    }
}
