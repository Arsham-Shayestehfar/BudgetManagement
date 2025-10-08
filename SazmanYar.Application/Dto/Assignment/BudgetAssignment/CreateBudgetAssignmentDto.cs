using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;

using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetAssignment
{
    public class CreateBudgetAssignmentDto
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }

        public Guid UserId { get; set; }
        public long BudgetRequestId { get; set; }
        public List<BudgetActionAssignmentDto> BudgetActionAssignmentDto{ get; set; }
        
    }
}
