using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Infrastructure.Context;

namespace SazmanYar.Infrastructure.Repository.AccessGroup
{
    public class DepartmentAccessGroupRepository : IDepartmentAccessGroupRepository
    {
        public readonly DataContext _context;

        public DepartmentAccessGroupRepository(DataContext context)
        {
            _context = context;
        }

        public Task AddRangeAsync(IEnumerable<DepartmentAccessGroup> items)
         => _context.Set<DepartmentAccessGroup>().AddRangeAsync(items);



        public Task DeleteByAccessGroupIdAsync(long accessGroupId)
       => _context.Set<DepartmentAccessGroup>()
             .Where(j => j.AccessGroupId == accessGroupId)
             .ExecuteDeleteAsync();
    }
}
