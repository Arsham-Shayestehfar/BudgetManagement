using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.Base;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Entities.Setting.Departments
{
    public class Department : BaseEntity<long>
    {
        public string Title { get; set; }
        public ICollection<BudgetRequest> BudgetRequests { get; set; }




        public ICollection<DepartmentAccessGroup> DepartmentAccessGroups { get; set; } = new List<DepartmentAccessGroup>();
    }
}
