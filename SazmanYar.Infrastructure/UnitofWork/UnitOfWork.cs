
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Domain.Repository.Assignment.BudgetActionAssignment;
using SazmanYar.Domain.Repository.Assignment.BudgetAssignment;
using SazmanYar.Domain.Repository.Payment;
using SazmanYar.Domain.Repository.Request.BudgetAction;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Credits;
using SazmanYar.Domain.Repository.Setting.Departments;
using SazmanYar.Domain.Repository.Setting.Payments;
using SazmanYar.Domain.Repository.Setting.Requests;
using SazmanYar.Domain.Repository.User;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.UnitofWork
{
    public class UnitOfWork : IUnitOfwork
    {
        private readonly DataContext _context;
        public ICreditPlaceRepository CreditPlaceRepository { get; }

        public IDepartmentRepository DepartmentRepository { get; }

        public IPaymentMethodRepository PaymentMethodRepository { get; }

        public IRequestTypeRepository RequestRepository { get; }

        public IBudgetRequestRepository BudgetRequestRepository {  get; }

        public IBudgetActionRepository BudgetActionRepository {  get; }

        public IBudgetAssignemtRepository BudAssignemtRepository {  get; }

        public IBudgetActionAssignmentRepository BudgetActionAssignmentRepository {  get; }

        public IPaymentRepository PaymentRepository {  get; }

        public IAccessGroupRepository AccessGroupRepository {get; }

        public ICreditPlaceAccessGroupRepository CreditPlaceAccessGroupRepository {  get; }

        public IDepartmentAccessGroupRepository DepartmentAccessGroupRepository { get; }

        public IRequestTypeAccessGroupRepository RequestTypeAccessGroupRepository { get; }

        public IUserRepository UserRepository { get; }

        public IAccessControlRepository AccessControlRepository {  get; }

        public UnitOfWork(DataContext dataContext, ICreditPlaceRepository creditPlaceRepository, IDepartmentRepository departmentRepository,
            IPaymentMethodRepository paymentMethosRepository, IRequestTypeRepository requestRepository, IBudgetRequestRepository budgetRequestRepository
           , IBudgetActionRepository budgetActionRepository, IBudgetAssignemtRepository budgetAssignemtRepository
           , IBudgetActionAssignmentRepository budgetActionAssignmentRepository, IPaymentRepository paymentRepository, IAccessGroupRepository accessGroupRepository, ICreditPlaceAccessGroupRepository creditPlaceAccessGroupRepository, IDepartmentAccessGroupRepository departmentAccessGroupRepository, IRequestTypeAccessGroupRepository requestTypeAccessGroupRepository, IUserRepository userRepository, IAccessControlRepository accessAccessControlRepository)
        {
            _context = dataContext;
            CreditPlaceRepository = creditPlaceRepository;
            DepartmentRepository = departmentRepository;
            PaymentMethodRepository = paymentMethosRepository;
            RequestRepository = requestRepository;
            BudgetRequestRepository = budgetRequestRepository;
            BudgetActionRepository = budgetActionRepository;
            BudAssignemtRepository = budgetAssignemtRepository;
            BudgetActionAssignmentRepository = budgetActionAssignmentRepository;
            PaymentRepository = paymentRepository;
            AccessGroupRepository = accessGroupRepository;
            CreditPlaceAccessGroupRepository = creditPlaceAccessGroupRepository;
            DepartmentAccessGroupRepository = departmentAccessGroupRepository;
            RequestTypeAccessGroupRepository = requestTypeAccessGroupRepository;
            UserRepository = userRepository;
            AccessControlRepository = accessAccessControlRepository;
        }
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveAsync()
           => await _context.SaveChangesAsync();
    }
}
