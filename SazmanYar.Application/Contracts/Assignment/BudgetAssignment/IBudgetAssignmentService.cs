using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Application.Dto.Assignment.BudgetAssignment;
using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Assignment.BudgetAssignment
{
    public interface IBudgetAssignmentService
    {
        Task<BudgetAssignmentView> AddAsync(CreateBudgetAssignmentDto budgetDto, CancellationToken ct = default);
        Task UpdateAsync(CreateBudgetAssignmentDto budgetDto, long id);
        Task DeleteAsync(long id);
        Task<IEnumerable<BudgetAssignmentDto>> GetAllAsync();
        Task<BudgetAssignmentDto> GetAssignmentByIdAsync(long id);
        //Task<BudgetAssignmetnTitlesDto> GetByIdActionAsync(long id);

        Task<IEnumerable<BudgetAssignmentDto>> GetAllByUserId (Guid userId);
        Task<GetByRequestActionsIdDto> GetByRequestActionsId (long budgetRequestId );
    }
}
