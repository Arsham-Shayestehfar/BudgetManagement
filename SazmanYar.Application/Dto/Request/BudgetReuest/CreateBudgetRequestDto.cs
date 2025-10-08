using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Entities.Setting.Departments;
using SazmanYar.Domain.Entities.Setting.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetReuest
{
    public class CreateBudgetRequestDto
    {
        public string Title { get; set; }
        public long DepartmentId { get; set; }
        public long CreditPlaceId { get; set; }
        public long RequestTypeId { get; set; }
        public Guid UserId  { get; set; }
        public string Year { get; set; }
        public DateTime DateTime { get; set; }
        public List<CreateBudgetActionDto> BudgetActions { get; set; } = new();
    }
}
