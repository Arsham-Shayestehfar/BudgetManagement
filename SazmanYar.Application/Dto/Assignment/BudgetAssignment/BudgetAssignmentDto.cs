
using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetAssignment
{
    public class BudgetAssignmentDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        //public decimal PriceTillNow { get; set; }
        //public decimal Assign { get; set; }
        //public long BudgetRequestId { get; set; }
        //public long BudgetActionId { get; set; }
        public List<BudgetActionAssignmentDto> BudgetActionAssignments { get; set; }
       
    }
}
