using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.Request.BudgetRequest
{
    public interface IBudgetRequestRepository 
    {
        Task<IEnumerable<SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllAsync();
        Task<SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest> GetByIdAsync(long id);
        Task CreateAsync(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest entity);

        Task<bool> DeleteAsync(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest budgetRequest);
        Task<bool> IsDeletable(long requestId, Guid userId);
        Task<bool> IsEditable(long requestId, Guid userId);
        Task<bool> DeleteByUserAccessAsync(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest budgetRequest , Guid userId);
        void RemoveRange(List< SazmanYar.Domain.Entities.Request.BudgetAction.BudgetAction> budgetAction);
        Task<IEnumerable<SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllByUserAsync(Guid userId);
        Task<IEnumerable<TotalBudgetRequest>> GetTotalBudgetRequest();

        Task<IEnumerable<SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllByUserAccess(Guid userId);

        Task<IEnumerable<SazmanYar.Domain.Entities.Setting.Requests.RequestType>> GetAllRequestTypeByUserAccess(Guid userId);
        Task<IEnumerable<SazmanYar.Domain.Entities.Setting.Departments.Department>> GetAllDepartmentByUserAccess(Guid userId);
        Task<IEnumerable<SazmanYar.Domain.Entities.Setting.Credits.CreditPlace>> GetAllCreditPlaceByUserAccess(Guid userId);
        Task CreateByUserAccess(Guid userId, SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest entity);
        Task<bool> CheckUserAccess(Guid userId, Domain.Entities.Request.BudgetRequest.BudgetRequest entity);
        void RemoveActions(IEnumerable<Domain.Entities.Request.BudgetAction.BudgetAction> actions);
        void AddAction(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest aggregate
            , Domain.Entities.Request.BudgetAction.BudgetAction action);
        //Task<BudgetActionWithTotalDto>


       

    }
}
