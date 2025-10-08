using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment
{
    public  class GetByRequestActionsIdDto
    {
        public long RequestId { get; set; }
        public List<GetByActionsAssignmentDto> BudgetActionAssignments { get; set; }
    }
}
