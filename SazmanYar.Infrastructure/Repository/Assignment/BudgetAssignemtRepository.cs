using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using SazmanYar.Domain.Repository.Assignment.BudgetAssignment;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace SazmanYar.Infrastructure.Repository.Assignment
{
    public class BudgetAssignemtRepository : IBudgetAssignemtRepository
    {
        private readonly DataContext _context;
        private readonly IDbConnection _connection;
        public BudgetAssignemtRepository(DataContext context, IDbConnection connection)
        {
            _context = context;
            _connection = connection;
        }

        public async Task CreateAsync(BudgetAssignment entity)
        {

            await _context.BudgetAssignments.AddAsync(entity);
            await _context.SaveChangesAsync();

        }
        

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.BudgetAssignments.FindAsync(id);
            if (entity != null)
            {
                _context.BudgetAssignments.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BudgetAssignment>> GetAllAsync()
        {
            return await _context.BudgetAssignments.Include(x=>x.BudgetActionAssignments).ToListAsync();
        }

        public async Task<IEnumerable<BudgetAssignment>> GetAllByUserIdAsync(Guid userID)
        {
            return await _context.BudgetAssignments.Include(x=>x.BudgetActionAssignments)
                .Where(x=>x.SazmanUserId == userID).ToListAsync();
        }

        public async Task<BudgetAssignment> GetAssignmentByIdAsync(long id)
        {
            var entity = await _context.BudgetAssignments.Include(x=>x.BudgetActionAssignments)
                .SingleOrDefaultAsync(c => c.Id == id);

            return entity;
        }




        //public async Task<BudgetAssignment> GetByIdActionAsync(long id)
        //{
        //    using var grid = await _connection.QueryMultipleAsync(
        //    "dbo.GetBudgetRequestSummary",
        //    new { BudgetRequestId = id },
        //    commandType: CommandType.StoredProcedure
        //);

        //    var titles = (await grid.ReadAsync<string>()).ToList();
        //    var total = await grid.ReadFirstOrDefaultAsync<long>();
        //    var price = await _context.BudgetAssignments.SingleOrDefaultAsync(x => x.Id == id);
        //    return new BudgetAssignment
        //    {

        //        ActionTitle = titles,
        //        TotalCost = total,

        //    };


        //}




    }
}
