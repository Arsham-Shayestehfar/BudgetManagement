using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.Assignment.BudgetAssignment
{
    public interface IBudgetAssignemtRepository
    {
        Task<IEnumerable<SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment>> GetAllAsync();
        Task<SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment> GetAssignmentByIdAsync(long id);
        Task CreateAsync(SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment entity);
        Task<IEnumerable<SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment>> GetAllByUserIdAsync(Guid userID);
        Task DeleteAsync(long id);
        //Task<SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment> GetByIdActionAsync(long id);
    }
}
