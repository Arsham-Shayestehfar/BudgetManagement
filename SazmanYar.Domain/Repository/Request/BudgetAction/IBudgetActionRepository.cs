using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.Request.BudgetAction
{
    public interface IBudgetActionRepository
    {
        Task<SazmanYar.Domain.Entities.Request.BudgetAction.BudgetAction> GetByIdAsync(long id);
        Task CreateAsync(SazmanYar.Domain.Entities.Request.BudgetAction.BudgetAction entity);

        Task DeleteAsync(long id);
    }
}
