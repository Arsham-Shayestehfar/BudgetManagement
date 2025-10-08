using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.Assignment.BudgetActionAssignment
{
    public interface IBudgetActionAssignmentRepository
    {
        Task<SazmanYar.Domain.Entities.Assignment.ActionAssignment.BudgetActionAssignment>
   
       AddOrIncreaseAsync(long budgetAssignmentId, long budgetActionId, long assignPrice/*, CancellationToken ct = default*/);

        Task<long > GetTotlaTillNow(long budgetAssignmentId);
    }
}
