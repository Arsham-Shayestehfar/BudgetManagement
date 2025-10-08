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
    public class UpdateBudgetRequestDto
    {
        public CreateBudgetRequestDto CreateBudgetRequestDto { get; set; }
        //public List<CreateBudgetActionDto> BudgetActions { get; set; }
    }
}
