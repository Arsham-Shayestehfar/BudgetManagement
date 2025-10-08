using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.AccessGroup
{
    public class AccessGrouprepository : IAccessGroupRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<AccessGrouprepository> _logger;
        public AccessGrouprepository(DataContext context, ILogger<AccessGrouprepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task CreateAsync(Domain.Entities.AccessGroup.CreateGroup.AccessGroup entity)
        {
           await _context.AddAsync(entity);
            await _context.SaveChangesAsync(); 
        }

        public async Task DeleteAsync(long id)
        {
            _context.Remove(id);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Domain.Entities.AccessGroup.CreateGroup.AccessGroup>> GetAllAsync()
        {
            return await _context.AccessGroups.Include(x=>x.CreditPlaceAccessGroups)
                .Include(x=>x.DepartmentAccessGroups).Include(x=>x.RequestTypeAccessGroups)
                .Include(x=>x.UserAccesGroup).ToListAsync();
        }

        public async Task<Domain.Entities.AccessGroup.CreateGroup.AccessGroup> GetByIdAsync(long id)
        {
            try
            {
                var result = await _context.AccessGroups.
                    Include(x => x.CreditPlaceAccessGroups)
                   .Include(x => x.DepartmentAccessGroups)
                    .Include(x => x.RequestTypeAccessGroups)
                    .Include(x => x.UserAccesGroup)
                    .SingleOrDefaultAsync(x => x.Id == id);
                

                var dept = await _context.departmentAccessGroups.CountAsync(x => x.AccessGroupId == id);
                var req = await _context.RequestTypeAccessGroups.CountAsync(x => x.AccessGroupId == id);
                var cred = await _context.CreditPlaceAccessGroups.CountAsync(x => x.AccessGroupId == id);
                return result;
            }
            catch (Exception ex)
            {
                string s = ex.InnerException == null ? "" : ex.InnerException.Message == null ? "" : ex.InnerException.Message;
                System.IO.File.WriteAllLines(@"C:\Sazmanyar\TMS\Errors\Kire_khar.txt", new string[] { ex.Message, s });
                return new Domain.Entities.AccessGroup.CreateGroup.AccessGroup();
            }
          
        }
    }
}
