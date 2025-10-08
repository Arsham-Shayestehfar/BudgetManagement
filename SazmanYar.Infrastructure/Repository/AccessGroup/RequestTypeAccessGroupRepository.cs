using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.AccessGroup
{
    public class RequestTypeAccessGroupRepository : IRequestTypeAccessGroupRepository
    {
        public readonly DataContext _context;

        public RequestTypeAccessGroupRepository(DataContext context)
        {
            _context = context;
        }
        public Task AddRangeAsync(IEnumerable<RequestTypeAccessGroup> items)
       => _context.Set<RequestTypeAccessGroup>().AddRangeAsync(items);

        public Task DeleteByAccessGroupIdAsync(long accessGroupId)
  => _context.Set<RequestTypeAccessGroup>()
        .Where(j => j.AccessGroupId == accessGroupId)
        .ExecuteDeleteAsync();

        public IQueryable<RequestTypeAccessGroup> QueryByAccessGroupIds(IEnumerable<long> groupIds)
        {
            return _context.RequestTypeAccessGroups
                 .Where(x => groupIds.Contains(x.AccessGroupId))
                 .Select(s => new RequestTypeAccessGroup
                 {
                     RequestTypeId = s.RequestTypeId,
                     Register = s.Register,
                     Look = s.Look,
                     Edit = s.Edit,
                     Delete = s.Delete,
                     AccessGroupId = s.AccessGroupId
                 });
        }
    }
}
