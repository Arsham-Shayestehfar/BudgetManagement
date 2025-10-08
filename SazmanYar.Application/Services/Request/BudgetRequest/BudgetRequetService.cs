using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SazmanYar.Application.Contracts.Request.BudgetRequest;
using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Request;
using SazmanYar.Application.Exception.Request.BudgetRequest;
using SazmanYar.Application.Exception.Setting.Credit;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Infrastructure.Context;
using SazmanYar.Infrastructure.UnitofWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace SazmanYar.Application.Services.Request.BudgetRequest
{
    public class BudgetRequetService : IBudgetRequestService
    {
        private readonly IUnitOfwork _unitOfWork;
        private readonly DataContext _context;

        public BudgetRequetService(IUnitOfwork unitOfWork, DataContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task AddAsync(CreateBudgetRequestDto budgetRequestDto)
        {
            var budget = DtoMapper.ToEntity(budgetRequestDto);
            await _unitOfWork.BudgetRequestRepository.CreateAsync(budget);

        }
        public async Task<IsDeleteBudgetRequest> DeleteAsync(long id)
        {
            var response = new IsDeleteBudgetRequest();
            var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);
            try
            {
                bool isDeleted = await _unitOfWork.BudgetRequestRepository.DeleteAsync(budget);

                if (isDeleted)
                {
                    response.IsDeleteSuccess = true;
                    response.Message = "حذف با موفقیت انجام شد.";
                }
                else
                {
                    response.IsDeleteSuccess = false;
                    response.Message = "عملیات حذف انجام نشد. ممکن است اعتبار مورد نظر وجود نداشته باشد.";
                }
            }
            catch (System.Exception ex)
            {
                var titles = budget.BudgetActions.Select(b => b.Title).ToList();
                response.IsDeleteSuccess = false;
                response.Message = $"امکان حذف وجود ندارد چون این  درخواست بودجه  در ‌ اقدام های زیر استفاده شده است: "
                + string.Join("، ", titles);
            }

            return response;



        }

        public async Task<IEnumerable<BudgetRequestDto>> GetAllAsync()
        {
            var budgets = await _unitOfWork.BudgetRequestRepository.GetAllAsync();
            if (budgets == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(budgets);
        }

        public async Task<BudgetRequestDto> GetByIdAsync(long id)
        {
            var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);
            if (budget == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDto(budget);

        }

        public async Task UpdateAsync(CreateBudgetRequestDto budgetRequestDto, long id, List<CreateBudgetActionDto> newBudgetAction)
        {
            var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);

            if (budget == null)
            {
                throw new BudgetRequestNullException();
            }

            _unitOfWork.BudgetRequestRepository.RemoveRange(budget.BudgetActions);

            foreach (var actionDto in newBudgetAction)
            {
                var action = new Domain.Entities.Request.BudgetAction.BudgetAction
                {
                    Title = actionDto.Title,
                    BudgetRequestId = actionDto.BudgetRequestId,
                    YearMonthAndCost = JsonConvert.SerializeObject(actionDto.YearMonthAndCost),
                };

                budget.BudgetActions.Add(action);
            }

            budget.Title = budgetRequestDto.Title;
            budget.Year = budgetRequestDto.Year;
            budget.DepartmentId = budgetRequestDto.DepartmentId;
            budget.CreditPlaceId = budgetRequestDto.CreditPlaceId;
            budget.RequestTypeId = budgetRequestDto.RequestTypeId;


            await _unitOfWork.SaveAsync();



        }

        public async Task<IEnumerable<TotalCostBudgetDto>> GetTotalCost()
        {

            var budget = await _unitOfWork.BudgetRequestRepository.GetTotalBudgetRequest();
            var dto = budget.Select(m => new TotalCostBudgetDto
            {


                BudgetRequestId = m.BudgetRequestId,
                Title = m.Title,
                DepartmentId = m.DepartmentId,
                TotalCost = m.TotalCost,
            });
            return dto;


        }

        public async Task<IEnumerable<BudgetRequestDto>> GetAllByUserAsync(Guid userId)
        {
            var budgets = await _unitOfWork.BudgetRequestRepository.GetAllByUserAsync(userId);
            if (budgets == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(budgets);
        }

        public async Task<IEnumerable<BudgetRequestDto>> GetAllByUserAccess(Guid userId)
        {
            var budgets = await _unitOfWork.BudgetRequestRepository.GetAllByUserAccess(userId);
            if (budgets == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(budgets);
        }

        public async Task CreateByUserAccess(Guid userId, CreateBudgetRequestDto budgetRequestDto)
        {
            var budget = DtoMapper.ToEntity(budgetRequestDto);
            await _unitOfWork.BudgetRequestRepository.CreateByUserAccess(userId, budget);
        }

        public async Task<IEnumerable<RequestTypeDto>> GetAllRequestTypeByUserAccess(Guid userId)
        {
            var request = await _unitOfWork.BudgetRequestRepository.GetAllRequestTypeByUserAccess(userId); 
                
            if (request == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(request);
        }
        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentByUserAccess(Guid userId)
        {
            var request = await _unitOfWork.BudgetRequestRepository.GetAllDepartmentByUserAccess(userId);

            if (request == null)
            {
                throw new BudgetRequestNullException();
            }
            return (IEnumerable<DepartmentDto>)DtoMapper.ToDtoList(request);
        }
        public async Task<IEnumerable<CreditPlaceDto>> GetAllCreditPlacesByUserAccess(Guid userId)
        {
            var request = await _unitOfWork.BudgetRequestRepository.GetAllCreditPlaceByUserAccess(userId);

            if (request == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(request);
        }

        public async Task AddByUserAccessAsync(CreateBudgetRequestDto createBudgetRequestDto , Guid userId)
        {
            var budget = DtoMapper.ToEntity(createBudgetRequestDto);
            await _unitOfWork.BudgetRequestRepository.CreateByUserAccess( userId,budget);
        }

        public async Task<IsDeleteBudgetRequest> DeleteByUserAccessAsync(Guid userId, long id)
        {
            var response = new IsDeleteBudgetRequest();
            var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);
            try
            {
                bool isDeleted = await _unitOfWork.BudgetRequestRepository.DeleteByUserAccessAsync(budget , userId);

                if (isDeleted)
                {
                    response.IsDeleteSuccess = true;
                    response.Message = "حذف با موفقیت انجام شد.";
                }
                else
                {
                    response.IsDeleteSuccess = false;
                    response.Message = "عملیات حذف انجام نشد. ممکن است اعتبار مورد نظر وجود نداشته باشد.";
                }
            }
            catch (System.Exception ex)
            {
                var titles = budget.BudgetActions.Select(b => b.Title).ToList();
                response.IsDeleteSuccess = false;
                response.Message = $"امکان حذف وجود ندارد چون این  درخواست بودجه  در اقدام های زیر استفاده شده است: "
                + string.Join("، ", titles);
            }

            return response;
        }

        public async Task UpdateByUserAccess(CreateBudgetRequestDto budgetRequestDto, long id, List<CreateBudgetActionDto> newBudgetAction, Guid userId)
        {
            //     var hasAccess = await _context.AccessGroups
            //.AnyAsync(x =>

            // x.UserAccesGroup.Any(u => u.UserId == userId) &&


            // x.RequestTypeAccessGroups.Any(r =>
            //  r.RequestTypeId == budgetRequestDto.RequestTypeId && r.Register) &&


            //x.CreditPlaceAccessGroups.Any(c =>
            //c.CreditPlaceId == budgetRequestDto.CreditPlaceId && c.Register));

            //         if (!hasAccess)
            //             throw new ArgumentException("شما دسترسی به ویرایش با این فیلد ها را ندارید");

            //         var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);

            //         if (budget == null)
            //         {
            //             throw new BudgetRequestNullException();
            //         }

            //         _unitOfWork.BudgetRequestRepository.RemoveRange(budget.BudgetActions);

            //         foreach (var actionDto in newBudgetAction)
            //         {
            //             var action = new Domain.Entities.Request.BudgetAction.BudgetAction
            //             {
            //                 Title = actionDto.Title,
            //                 BudgetRequestId = actionDto.BudgetRequestId,
            //                 YearMonthAndCost = JsonConvert.SerializeObject(actionDto.YearMonthAndCost),
            //             };

            //             budget.BudgetActions.Add(action);
            //         }

            //         budget.Title = budgetRequestDto.Title;
            //         budget.Year = budgetRequestDto.Year;
            //         budget.DepartmentId = budgetRequestDto.DepartmentId;
            //         budget.CreditPlaceId = budgetRequestDto.CreditPlaceId;
            //         budget.RequestTypeId = budgetRequestDto.RequestTypeId;


            //         await _unitOfWork.SaveAsync();

            var hasAccess = await _unitOfWork.AccessControlRepository.HaveAccessAsync(
                userId, budgetRequestDto.RequestTypeId
                , budgetRequestDto.CreditPlaceId 
                , budgetRequestDto.DepartmentId);
            if (!hasAccess)
                throw new ArgumentException("شما دسترسی به ویرایش با این فیلدها را ندارید");

          
            var budget = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(id);
            if (budget == null)
                throw new BudgetRequestNullException();

         
            _unitOfWork.BudgetRequestRepository.RemoveActions(budget.BudgetActions.ToList());
            foreach (var a in newBudgetAction)
            {
                var action = new BudgetAction
                {
                    Title = a.Title,
                   
                    YearMonthAndCost = JsonConvert.SerializeObject(a.YearMonthAndCost),
                };
                _unitOfWork.BudgetRequestRepository.AddAction(budget, action);
            }

            budget.Title = budgetRequestDto.Title;
            budget.Year = budgetRequestDto.Year;
            budget.DepartmentId = budgetRequestDto.DepartmentId;
            budget.CreditPlaceId = budgetRequestDto.CreditPlaceId;
            budget.RequestTypeId = budgetRequestDto.RequestTypeId;

            
            await _unitOfWork.SaveAsync();




        }

        public async Task<bool> IsDeletable(Guid userId, long requestId)
        {
            return await _unitOfWork.BudgetRequestRepository
                 .IsDeletable(requestId, userId);
        }
    }
}
