using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Repository.Setting.Credits;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Setting.Credit
{
    public class CreditPlaceRepository : ICreditPlaceRepository
    {
        private readonly DataContext _context;

        public CreditPlaceRepository(DataContext context) 
        {
            _context = context;
        }

        public async Task CreateAsync(CreditPlace entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(CreditPlace entity)
        {
           
            var credit =await _context.CreditPlaces.FindAsync(entity.Id);
            if (credit == null) return false;
            _context.CreditPlaces.Remove(credit);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CreditPlace>> GetAllAsync()
        {
            return await _context.CreditPlaces.ToListAsync();
        }

        public async Task<CreditPlace> GetByIdAsync(long id)
        {
            return await _context.CreditPlaces.Include(c=>c.BudgetRequests).SingleOrDefaultAsync(c=>c.Id == id);
        }

   
    }
}
