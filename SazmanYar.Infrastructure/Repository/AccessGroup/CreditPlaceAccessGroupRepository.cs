using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.AccessGroup
{
    public class CreditPlaceAccessGroupRepository : ICreditPlaceAccessGroupRepository
    {
        public readonly DataContext _context;

        public CreditPlaceAccessGroupRepository(DataContext context)
        {
            _context = context;
        }
        public  Task AddRangeAsync(IEnumerable<CreditPlaceAccessGroup> items)
        {
          return  _context.Set<CreditPlaceAccessGroup>().AddRangeAsync(items);
             
        } 


        public Task DeleteByAccessGroupIdAsync(long accessGroupId)
      => _context.Set<CreditPlaceAccessGroup>()
            .Where(j => j.AccessGroupId == accessGroupId)
            .ExecuteDeleteAsync();

        

        IQueryable<CreditPlaceAccessGroup> ICreditPlaceAccessGroupRepository.QueryByAccessGroupIds(IEnumerable<long> groupIds)
        {
            return _context.CreditPlaceAccessGroups
           .Where(x => groupIds.Contains(x.AccessGroupId))
           .Select(s => new CreditPlaceAccessGroup
           {
               CreditPlaceId = s.CreditPlaceId,
               Register = s.Register,
               Look = s.Look,
               Edit = s.Edit,
               Delete = s.Delete,
               AccessGroupId = s.AccessGroupId,

           });
        }
    }
}
