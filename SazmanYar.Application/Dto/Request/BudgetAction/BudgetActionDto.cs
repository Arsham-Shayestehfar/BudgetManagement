using Azure.Core.Pipeline;

using SazmanYar.Domain.Entities.Request.BudgetAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Dto.Request.BudgetAction
{
    public class BudgetActionDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public long BudgetRequestId { get; set; }
        public List<YearMonthAndCostDto> YearMonthAndCost { get; set; }
    }
}
