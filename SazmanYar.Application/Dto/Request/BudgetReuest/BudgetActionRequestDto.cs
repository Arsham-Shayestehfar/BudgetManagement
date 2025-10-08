using SazmanYar.Domain.Entities.Request.BudgetAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetReuest
{
    public class BudgetActionRequestDto
    {
        public List<SazmanYar.Application.Dto.Request.BudgetAction.BudgetActionDto> BudgetActions { get; set; }
    }
}
