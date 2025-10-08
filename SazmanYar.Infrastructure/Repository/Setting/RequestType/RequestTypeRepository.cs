
using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.Setting.Departments;
using SazmanYar.Domain.Repository.Setting.Requests;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Setting.Request
{
    public class RequestTypeRepository :  IRequestTypeRepository
    {
        private readonly DataContext _context; 
        public RequestTypeRepository(DataContext context) 
        {
            _context = context;
        }

        public async Task CreateAsync(Domain.Entities.Setting.Requests.RequestType entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Domain.Entities.Setting.Requests.RequestType entity)
        {
            var request = _context.RequestsType.Find(entity.Id);
            if (request == null) return false;
            _context.RequestsType.Remove(request);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Domain.Entities.Setting.Requests.RequestType>> GetAllAsync()
        {
            return await _context.RequestsType.ToListAsync();
        }

        public async Task<Domain.Entities.Setting.Requests.RequestType> GetByIdAsync(long id)
        {
            return await _context.RequestsType.Include(r=>r.BudgetRequests).SingleOrDefaultAsync(c => c.Id == id);
        }

      
    }
}
