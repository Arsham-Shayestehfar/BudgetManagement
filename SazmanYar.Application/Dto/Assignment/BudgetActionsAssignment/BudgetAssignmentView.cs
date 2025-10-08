using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment
{
    public class BudgetAssignmentView
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public long BudgetRequestId { get; set; }
    }
}
