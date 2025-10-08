using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Repository.Request.BudgetAction;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Request.BudgetAction
{
    public class BudgetActionRepository : IBudgetActionRepository
    {
        private readonly DataContext _context;

        public BudgetActionRepository(DataContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Domain.Entities.Request.BudgetAction.BudgetAction entity)
        {

                //if (!string.IsNullOrEmpty(entity.YearMonthAndCost))
                //{
                //    var list = entity.YearMonthAndCost
                //                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                //                     .Select(x => x.Trim())
                //                     .ToList();

                //    entity.YearMonthAndCost = JsonSerializer.Serialize(list);
                //}
            



            await _context.Set<Domain.Entities.Request.BudgetAction.BudgetAction>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long actionId)
        {
            var entity = await _context.BudgetActions.FindAsync(actionId);
            if (entity != null)
            {
                _context.BudgetActions.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Domain.Entities.Request.BudgetAction.BudgetAction> GetByIdAsync(long id)
        {
            var entity = await _context.BudgetActions
                   .SingleOrDefaultAsync(c => c.Id == id);

       

            return entity;
        }
    }
}
