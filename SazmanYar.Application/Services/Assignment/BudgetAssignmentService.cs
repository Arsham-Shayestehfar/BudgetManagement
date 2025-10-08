using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SazmanYar.Application.Contracts.Assignment.BudgetAssignment;
using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Application.Dto.Assignment.BudgetAssignment;
using SazmanYar.Application.Dto.Request;
using SazmanYar.Application.Exception.Request.BudgetRequest;
using SazmanYar.Application.Exception.Setting.Credit;
using SazmanYar.Application.Exception.Setting.Payment;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Infrastructure.Context;
using System.Data;


namespace SazmanYar.Application.Services.Assignment
{
    public class BudgetAssignmentService : IBudgetAssignmentService
    {
        private readonly IUnitOfwork _unitOfWork;
        private readonly DataContext _context;

        public BudgetAssignmentService(IUnitOfwork unitOfWork, DataContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<BudgetAssignmentView> AddAsync(CreateBudgetAssignmentDto budgetDto, CancellationToken ct = default)
        {


            //var budgetAssignment = DtoMapper.ToEntity(budgetDto);
            //await _unitOfWork.BudAssignemtRepository.CreateAsync(budgetAssignment);
            var requestExists = await _context.BudgetRequests
            .AsNoTracking()
            .AnyAsync(x => x.Id == budgetDto.BudgetRequestId, ct);
            if (!requestExists)
                throw new InvalidOperationException($"BudgetRequest با Id={budgetDto.BudgetRequestId} یافت نشد.");


            var items = (budgetDto.BudgetActionAssignmentDto ?? new List<BudgetActionAssignmentDto>())
                .Where(i => i.BudgetActionId > 0 && i.AssignPrice > 0)
                .GroupBy(i => i.BudgetActionId)
                .Select(g => new { BudgetActionId = g.Key, AssignPrice = g.Sum(x => x.AssignPrice) })
                .ToList();

            if (items.Count == 0)
                throw new ArgumentException("هیچ آیتم معتبر برای ثبت وجود ندارد.");


            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            var assignment = new BudgetAssignment
            {
                Title = budgetDto.Title,
                Date = budgetDto.Date,
                BudgetRequestId = budgetDto.BudgetRequestId,
                //UserId = budgetDto.UserId
                SazmanUserId = budgetDto.UserId,

            };

            _context.BudgetAssignments.Add(assignment);
            await _context.SaveChangesAsync(ct);


            foreach (var it in items)
            {

                await _context.Database.ExecuteSqlInterpolatedAsync($@"
DECLARE @prev BIGINT;

SELECT @prev = ISNULL(SUM(AssignPrice), 0)
FROM dbo.BudgetActionAssignments WITH (UPDLOCK, HOLDLOCK)
WHERE BudgetActionId = {it.BudgetActionId};

IF EXISTS (SELECT 1 FROM dbo.BudgetActionAssignments
           WHERE BudgetAssignmentId = {assignment.Id}
             AND BudgetActionId     = {it.BudgetActionId})
BEGIN
    UPDATE dbo.BudgetActionAssignments
    SET AssignPrice  = AssignPrice + {it.AssignPrice},
        PriceTillNow = @prev + {it.AssignPrice}
    WHERE BudgetAssignmentId = {assignment.Id}
      AND BudgetActionId     = {it.BudgetActionId};
END
ELSE
BEGIN
    INSERT INTO dbo.BudgetActionAssignments
        (AssignPrice, PriceTillNow, BudgetActionId, BudgetAssignmentId)
    VALUES
        ({it.AssignPrice}, @prev + {it.AssignPrice}, {it.BudgetActionId}, {assignment.Id});
END
", ct);
            }

            await tx.CommitAsync(ct);


            return new BudgetAssignmentView
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Date = assignment.Date,
                BudgetRequestId = assignment.BudgetRequestId
            };


        }





        public async Task DeleteAsync(long id)
        {
            var budget = await _unitOfWork.BudAssignemtRepository.GetAssignmentByIdAsync(id);
            if (budget == null)
            {
                throw new PaymentMethodNullException();
            }
            await _unitOfWork.BudAssignemtRepository.DeleteAsync(budget.Id);
        }

        public async Task<IEnumerable<BudgetAssignmentDto>> GetAllAsync()
        {
            var budgets = await _unitOfWork.BudAssignemtRepository.GetAllAsync();
            if (budgets == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(budgets);
        }

        public async Task<IEnumerable<BudgetAssignmentDto>> GetAllByUserId(Guid userId)
        {




            var entity = await _unitOfWork.BudAssignemtRepository.GetAllByUserIdAsync(userId);
            if (entity == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(entity);


        }

        public async Task<BudgetAssignmentDto> GetAssignmentByIdAsync(long id)
        {
            var budget = await _unitOfWork.BudAssignemtRepository.GetAssignmentByIdAsync(id);
            if (budget == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDto(budget);
        }






        public async Task<GetByRequestActionsIdDto> GetByRequestActionsId(long budgetRequestId)
        {

            var budgetRequest = await _unitOfWork.BudgetRequestRepository.GetByIdAsync(budgetRequestId);


            long GetSumActionPrices(string json)
            {
                if (string.IsNullOrWhiteSpace(json)) return 0;

                var items = JsonConvert.DeserializeObject<List<YearMonthAndCostDto>>(json) ?? new List<YearMonthAndCostDto>();

                return items.Sum(x => long.TryParse(x.Cost, out var v) ? v : 0L);
            }




            var budgetAction = budgetRequest.BudgetActions
                    .Select(a => new GetByActionsAssignmentDto
                    {
                        BudgetActionId = a.Id,
                        Title = a.Title,
                        TotalActionCost = GetSumActionPrices(a.YearMonthAndCost),
                        AssignPriceTillNow = (a.BudgetActionAssignments != null && a.BudgetActionAssignments.Count > 0)
                             ? a.BudgetActionAssignments.Max(s => s.PriceTillNow)
                             : 0L

                    })
                    .ToList();

            return new GetByRequestActionsIdDto
            {
                RequestId = budgetRequest.Id,
                BudgetActionAssignments = budgetAction

            };
        }




        public async Task UpdateAsync(CreateBudgetAssignmentDto budgetDto, long id)
        {
            var budget = await _unitOfWork.BudAssignemtRepository.GetAssignmentByIdAsync(id);
            if (budget == null)
            {
                throw new CreditPlaceNullException();
            }

            budget.Title = budgetDto.Title;
            budget.Date = budgetDto.Date;
            budget.BudgetRequestId = budgetDto.BudgetRequestId;

            await _unitOfWork.SaveAsync();
        }







        //public async Task<BudgetAssignmetnTitlesDto> GetByIdActionAsync(long id)
        //{
        //    var budget = await _unitOfWork.BudAssignemtRepository.GetByIdActionAsync(id);

        //    var dto = new BudgetAssignmetnTitlesDto()
        //    {
        //        Titles = budget.ActionTitle,
        //        TotalCost = budget.TotalCost,

        //    };
        //    return dto;

        //}
    }
}
