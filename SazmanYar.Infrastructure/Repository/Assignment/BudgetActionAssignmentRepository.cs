using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Repository.Assignment.BudgetActionAssignment;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Assignment
{
    public class BudgetActionAssignmentRepository : IBudgetActionAssignmentRepository
    {
        private readonly DataContext _context;

        public BudgetActionAssignmentRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<BudgetActionAssignment> AddOrIncreaseAsync(long budgetAssignmentId, long budgetActionId, long assignPrice)
        {
            if (assignPrice <= 0) throw new ArgumentOutOfRangeException(nameof(assignPrice));

         
         

            var previousSum = await _context.BudgetActionAssignments
                .Where(x => x.BudgetActionId == budgetActionId)
                .SumAsync(x => (long?)x.AssignPrice) ?? 0L;

            var existing = await _context.BudgetActionAssignments
                .FirstOrDefaultAsync(x => x.BudgetAssignmentId == budgetAssignmentId
                                       && x.BudgetActionId == budgetActionId);

            BudgetActionAssignment entity;
            if (existing == null)
            {
                entity = new BudgetActionAssignment
                {
                    BudgetAssignmentId = budgetAssignmentId,
                    BudgetActionId = budgetActionId,
                    AssignPrice = assignPrice,
                    PriceTillNow = previousSum + assignPrice 
                };
                _context.BudgetActionAssignments.Add(entity);
            }
            else
            {
                existing.AssignPrice += assignPrice;
              
                existing.PriceTillNow = previousSum + assignPrice;
                entity = existing;
            }

            await _context.SaveChangesAsync();
      
            return entity;

        }

        public Task<long> GetTotlaTillNow(long budgetAssignmentId)
        {
           return _context.BudgetActionAssignments.Where(x => x.BudgetAssignmentId == budgetAssignmentId)
               .SumAsync(x => x.PriceTillNow);
        }
    }
}
