using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Entities.Setting.Requests;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using SazmanYar.Infrastructure.Context;
using System;
using System.Data;
using static Dapper.SqlMapper;

namespace SazmanYar.Infrastructure.Repository.Request.BudgetRequest
{
    public class BudgetRequestRepository : IBudgetRequestRepository
    {
        private readonly DataContext _context;
        private readonly string _connectionString;
        private readonly ILogger<BudgetRequestRepository> _logger;

        public BudgetRequestRepository(DataContext context, IConfiguration configuration, ILogger<BudgetRequestRepository> logger)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("Local");
            _logger = logger;

        }

        public async Task CreateAsync(Domain.Entities.Request.BudgetRequest.BudgetRequest entity)
        {


            await _context.Set<Domain.Entities.Request.BudgetRequest.BudgetRequest>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task CreateByUserAccess(Guid userId, Domain.Entities.Request.BudgetRequest.BudgetRequest entity)
        {
            try
            {

                //var get = await _context.AccessGroups
                // .AnyAsync(x =>
                // x.UserAccesGroup.Any(u => u.UserId == userId) &&
                // x.RequestTypeAccessGroups.Any(r => r.Register && r.RequestTypeId == r.RequestType.Id) &&
                // x.CreditPlaceAccessGroups.Any(c => c.Register));

                //if (get)
                //{
                //    await _context.Set<Domain.Entities.Request.BudgetRequest.BudgetRequest>().AddAsync(entity);
                //    await _context.SaveChangesAsync();
                //}
                //else
                //{
                //    throw new ArgumentException("not accessable");
                //}

                var hasAccess = await _context.AccessGroups
         .AnyAsync(x =>

             x.UserAccesGroup.Any(u => u.UserId == userId) &&


             x.RequestTypeAccessGroups.Any(r =>
                 r.RequestTypeId == entity.RequestTypeId && r.Register) &&


             x.CreditPlaceAccessGroups.Any(c =>
                 c.CreditPlaceId == entity.CreditPlaceId && c.Register) &&

                 x.DepartmentAccessGroups.Any(d=>d.DepartmentId == entity.DepartmentId && d.Register 
                /* && d.BudgetRequestLook*/)
             
         );

                if (!hasAccess)
                    throw new ArgumentException("شما دسترسی به ثبت با این فیلد ها را ندارید");

                await _context.Set<Domain.Entities.Request.BudgetRequest.BudgetRequest>().AddAsync(entity);
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                "CreateByAccess failed. userId={UserId}", userId);
                throw;
            }
        }
       
        
        public async Task<bool> DeleteAsync(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest budgetRequest)
        {
            var budget = await _context.BudgetRequests.FindAsync(budgetRequest.Id);
            if (budget == null) return false;
            _context.BudgetRequests.Remove(budget);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteByUserAccessAsync(SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest budgetRequest, Guid userId)
        {
            try
            {

               var hasAccess = await _context.AccessGroups
              .AnyAsync(x =>

             x.UserAccesGroup.Any(u => u.UserId == userId) &&   


             x.RequestTypeAccessGroups.Any(r =>
                 r.RequestTypeId == budgetRequest.RequestTypeId && r.Delete) &&


             x.CreditPlaceAccessGroups.Any(c =>
                 c.CreditPlaceId == budgetRequest.CreditPlaceId && c.Delete) &&

                 x.DepartmentAccessGroups.Any(d=>d.DepartmentId == budgetRequest.DepartmentId && d.Delete 
                /* && d.BudgetRequestDelete*/)
         );

                if (!hasAccess)
                    throw new ArgumentException("شما دسترسی به حذف این فیلد ها را ندارید");

                var budget = await _context.BudgetRequests.FindAsync(budgetRequest.Id);
                if (budget == null) return false;
                _context.BudgetRequests.Remove(budget);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                "DeleteByAccess failed. userId={UserId}", userId);
                throw;
            }
        }
        public void RemoveRange(List<Domain.Entities.Request.BudgetAction.BudgetAction> budgetAction)
        {
            _context.BudgetActions.RemoveRange(budgetAction);
        }


        public async Task<IEnumerable<Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllAsync()
        {
            return await _context.BudgetRequests.Include(br => br.BudgetActions).ToListAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllByUserAsync(Guid userId)
        {
            return await _context.BudgetRequests.Include(x => x.BudgetActions)
              .Where(x => x.SazmanUserId == userId)
            .ToListAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Request.BudgetRequest.BudgetRequest>> GetAllByUserAccess(Guid userId)
        {
            try
            {
                //var accessGroup = _context.AccessGroups
                //      .Where(ag => ag.UserAccesGroup.Any(x => x.UserId == userId));

                //var check = await accessGroup.AnyAsync(x => x.RequestTypeAccessGroups.Any(f => f.Look));


                //if (check)
                //{
                //    return await _context.BudgetRequests.Include(br => br.BudgetActions).ToListAsync();
                //}
                //return Enumerable.Empty<Domain.Entities.Request.BudgetRequest.BudgetRequest>();

                return await _context.BudgetRequests
               .Where(x =>
                x.RequestType.RequestTypeAccessGroups.Any(z =>
                z.Look 
                &&
                z.AccessGroup.UserAccesGroup.Any(ua => ua.UserId == userId))
                && 
                x.CreditPlace.CreditPlaceAccessGroups.Any(cr =>
                cr.Look 
                &&
                cr.AccessGroup.UserAccesGroup.Any(ua =>ua.UserId == userId))
                &&
                x.Department.DepartmentAccessGroups.Any(d=>
                d.Look
                && 
                d.AccessGroup.UserAccesGroup.Any(ua=>ua.UserId == userId))
                )
               .OrderBy(x => x.Id).Include(x=>x.BudgetActions)
               .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
           "GetAllByUserAccess failed. userId={UserId}", userId);
                throw;

            }
        }
        public async Task<IEnumerable<CreditPlace>> GetAllCreditPlaceByUserAccess(Guid userId)
        {
            try
            {
                return await _context.CreditPlaces
                 .Where(x =>
                  x.CreditPlaceAccessGroups.Any(z =>
                  z.Look &&
                  z.AccessGroup.UserAccesGroup.Any(ua => ua.UserId == userId)))
                 .OrderBy(x => x.Id)
                 .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                "getCreditPlace failed. userId={UserId}", userId);
                throw;
            }
        }
        public async Task<IEnumerable<Domain.Entities.Setting.Departments.Department>> GetAllDepartmentByUserAccess(Guid userId)
        {

            try
            {
                return await _context.Departments
                 .Where(x =>
                  x.DepartmentAccessGroups.Any(z =>
                  z.Look &&
                  z.BudgetRequestLook
                  &&
                  z.AccessGroup.UserAccesGroup.Any(ua => ua.UserId == userId)))
                 .OrderBy(x => x.Id)
                 .ToListAsync(); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                "getRequesttype failed. userId={UserId}", userId);
                throw;
            }
        }
        public async Task<IEnumerable<Domain.Entities.Setting.Requests.RequestType>> GetAllRequestTypeByUserAccess(Guid userId)
        {

            try
            {
                return await _context.RequestsType
                 .Where(x =>
                  x.RequestTypeAccessGroups.Any(z =>
                  z.Look &&
                  z.AccessGroup.UserAccesGroup.Any(ua => ua.UserId == userId)))
                 .OrderBy(x => x.Id)
                 .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                "getRequesttype failed. userId={UserId}", userId);
                throw;
            }
        }
        public async Task<Domain.Entities.Request.BudgetRequest.BudgetRequest> GetByIdAsync(long id)
        {
            var entity = await _context.BudgetRequests
                .Include(br => br.BudgetActions)
                .ThenInclude(x => x.BudgetActionAssignments)
                .SingleOrDefaultAsync(c => c.Id == id);



            return entity;

        }



        public async Task<IEnumerable<TotalBudgetRequest>> GetTotalBudgetRequest()
        {
            using IDbConnection db = new SqlConnection(_connectionString);


            var Cost = await db.QueryAsync<TotalBudgetRequest>(
                "GetTotalCostP3",
                 commandType: CommandType.StoredProcedure
                );
            return Cost;



        }

        public async Task<bool> CheckUserAccess(Guid userId, Domain.Entities.Request.BudgetRequest.BudgetRequest entity)
        {
            var hasAccess = await _context.AccessGroups
           .AnyAsync(x =>

            x.UserAccesGroup.Any(u => u.UserId == userId) &&


            x.RequestTypeAccessGroups.Any(r =>
             r.RequestTypeId == entity.RequestTypeId && r.Register) &&


           x.CreditPlaceAccessGroups.Any(c =>
           c.CreditPlaceId == entity.CreditPlaceId && c.Register)
           );
            return hasAccess;
        }

      
        public void RemoveActions(IEnumerable<Domain.Entities.Request.BudgetAction.BudgetAction > actions)
      => _context.RemoveRange(actions);
     
        public void AddAction(Domain.Entities.Request.BudgetRequest.BudgetRequest budgetRequest
            , Domain.Entities.Request.BudgetAction.BudgetAction action)
        => budgetRequest.BudgetActions.Add(action);

        public  async Task<bool> IsDeletable(long requestId , Guid userId)
        {

            var getBudgetRequest =await _context.BudgetRequests.FirstOrDefaultAsync(x => x.Id == requestId);

            //var access = await _context.AccessGroups.Where(x=>x.UserAccesGroup.Where(c=>c.UserId == userId).Any()).ToListAsync();

            var hasAccess =  await _context.AccessGroups
        .AnyAsync(x =>

          x.UserAccesGroup.Any(c => c.UserId == userId) &&


       x.RequestTypeAccessGroups.Any(r =>
           r.RequestTypeId == getBudgetRequest.RequestTypeId && r.Delete) &&


       x.CreditPlaceAccessGroups.Any(c =>
           c.CreditPlaceId == getBudgetRequest.CreditPlaceId && c.Delete) &&

           x.DepartmentAccessGroups.Any(d => d.DepartmentId == getBudgetRequest.DepartmentId && d.Delete
          /* && d.BudgetRequestDelete*/)
           ); 
           
           return hasAccess;
          
        }

        public async Task<bool> IsEditable(long requestId, Guid userId)
        {
            var getBudgetRequest = await _context.BudgetRequests.FirstOrDefaultAsync(x => x.Id == requestId);

            var access = await _context.AccessGroups.Where(x => x.UserAccesGroup.Where(c => c.UserId == userId).Any()).ToListAsync();

            var hasAccess = await _context.AccessGroups
        .AnyAsync(x =>

          x.UserAccesGroup.Any(c => c.UserId == userId) &&


       x.RequestTypeAccessGroups.Any(r =>
           r.RequestTypeId == getBudgetRequest.RequestTypeId && r.Edit) &&


       x.CreditPlaceAccessGroups.Any(c =>
           c.CreditPlaceId == getBudgetRequest.CreditPlaceId && c.Edit) &&

           x.DepartmentAccessGroups.Any(d => d.DepartmentId == getBudgetRequest.DepartmentId && d.Edit
          /* && d.BudgetRequestDelete*/)
           );

            return hasAccess;
        }






        //public async Task<IEnumerable<Domain.Entities.Setting.Requests.RequestType>> GetAllRequestTypeByUserAccess(Guid userId)
        //{
        //    try
        //    {
        //        var accessGroup = _context.AccessGroups
        //              .Where(ag => ag.UserAccesGroup.Any(x => x.UserId == userId));

        //        var check = await accessGroup.AnyAsync(x => x.RequestTypeAccessGroups.Any(f => f.Look));


        //        if (check)
        //        {
        //            return await _context.RequestsType
        //                .Where(x => x.RequestTypeAccessGroups.Any(f => f.RequestTypeId == x.Id))
        //                .ToListAsync();
        //        }
        //        return Enumerable.Empty<Domain.Entities.Setting.Requests.RequestType>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex,
        //   "GetAllByUserAccess failed. userId={UserId}", userId);
        //        throw;

        //    }
        //}





    }
}
