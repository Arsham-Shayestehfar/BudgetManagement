using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Domain.Entities.Setting.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetReuest
{
    public class BudgetRequestWithDepartmentDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public long DepartmentId { get; set; }
        public long CreditPlaceId { get; set; }
        public long RequestTypeId { get; set; }
        public string Year { get; set; }
        public DateTime DateTime { get; set; }
        public DepartmentDto Department { get; set; }
    }
}
