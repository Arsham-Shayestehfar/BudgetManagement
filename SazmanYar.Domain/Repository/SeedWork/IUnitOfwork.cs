
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Domain.Repository.Assignment.BudgetActionAssignment;
using SazmanYar.Domain.Repository.Assignment.BudgetAssignment;
using SazmanYar.Domain.Repository.Payment;
using SazmanYar.Domain.Repository.Request.BudgetAction;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using SazmanYar.Domain.Repository.Setting.Credits;
using SazmanYar.Domain.Repository.Setting.Departments;
using SazmanYar.Domain.Repository.Setting.Payments;
using SazmanYar.Domain.Repository.Setting.Requests;
using SazmanYar.Domain.Repository.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.SeedWork
{
    public interface IUnitOfwork : IDisposable
    {
        ICreditPlaceRepository CreditPlaceRepository { get; }
        IDepartmentRepository DepartmentRepository { get; }
        IPaymentMethodRepository PaymentMethodRepository { get; } 
        IBudgetRequestRepository BudgetRequestRepository { get; }
        IBudgetActionRepository BudgetActionRepository { get; }
        IRequestTypeRepository RequestRepository { get; }
        IBudgetAssignemtRepository  BudAssignemtRepository { get; }

        IBudgetActionAssignmentRepository BudgetActionAssignmentRepository { get; }

        IAccessGroupRepository AccessGroupRepository { get; }
       
        IPaymentRepository PaymentRepository { get; }
        ICreditPlaceAccessGroupRepository CreditPlaceAccessGroupRepository { get; }
        IDepartmentAccessGroupRepository DepartmentAccessGroupRepository { get; }
        IRequestTypeAccessGroupRepository RequestTypeAccessGroupRepository { get; }
        IAccessControlRepository AccessControlRepository { get; }

        IUserRepository UserRepository { get; }
        Task<int> SaveAsync();

    }
}
