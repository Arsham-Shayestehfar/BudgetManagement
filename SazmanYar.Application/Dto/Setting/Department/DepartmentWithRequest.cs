using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Setting.Department
{
    public  class DepartmentWithRequest
    {
public long Id { get; set; }
        public string Title { get; set; }
        public ICollection<BudgetRequest> Budgets { get; set; }
    }
}
