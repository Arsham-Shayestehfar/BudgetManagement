using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Assignment.BudgetAssignment
{
    public class BudgetAssignmetnTitlesDto
    {
        public List<string> Titles { get; set; } 
        public long TotalCost { get; set; }
        public long AssignedTillNow { get; set; }
    }
}
