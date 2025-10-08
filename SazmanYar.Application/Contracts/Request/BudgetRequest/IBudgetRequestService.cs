using SazmanYar.Application.Dto.Payment;
using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Request;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Request.BudgetRequest
{
    public interface IBudgetRequestService
    {
        Task AddAsync(CreateBudgetRequestDto budgetRequestDto);
        Task AddByUserAccessAsync (CreateBudgetRequestDto createBudgetRequestDto,Guid userId);
        Task UpdateAsync(CreateBudgetRequestDto budgetRequestDto, long id, List<CreateBudgetActionDto> newBudgetAction);
        Task UpdateByUserAccess(CreateBudgetRequestDto budgetRequestDto, long id, List<CreateBudgetActionDto> newBudgetAction, Guid userId);
        Task<IsDeleteBudgetRequest>  DeleteAsync(long id);
        Task<IsDeleteBudgetRequest> DeleteByUserAccessAsync(Guid userId, long id );
        Task<bool> IsDeletable(Guid userId, long id);
        Task<IEnumerable<BudgetRequestDto>> GetAllAsync();
        Task<BudgetRequestDto> GetByIdAsync(long id);
        Task<IEnumerable<BudgetRequestDto>> GetAllByUserAsync(Guid userId);
        Task<IEnumerable<TotalCostBudgetDto>> GetTotalCost();
        Task<IEnumerable<BudgetRequestDto>> GetAllByUserAccess(Guid userId);
        //Task CreateByUserAccess(Guid userId, CreateBudgetRequestDto budgetRequestDto);
        Task<IEnumerable<RequestTypeDto>> GetAllRequestTypeByUserAccess(Guid userId);
        Task<IEnumerable<CreditPlaceDto>> GetAllCreditPlacesByUserAccess(Guid userId);
    }
}
