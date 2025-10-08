
using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Repository.Setting.Departments;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Setting.Department
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly DataContext _context;
        public DepartmentRepository(DataContext context) 
        {
            _context = context;
        }

        public async Task CreateAsync(Domain.Entities.Setting.Departments.Department entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Domain.Entities.Setting.Departments.Department entity  )
        {
            var department =await  _context.Departments.FindAsync(entity.Id );
            if (department == null) 
                return false;
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Domain.Entities.Setting.Departments.Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public async Task<Domain.Entities.Setting.Departments.Department> GetByIdAsync(long id)
        {
            return await _context.Departments.Include(d=>d.BudgetRequests).SingleOrDefaultAsync(c => c.Id == id);
        }

     
    }
}
