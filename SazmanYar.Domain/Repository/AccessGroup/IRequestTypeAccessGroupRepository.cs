using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface IRequestTypeAccessGroupRepository
    {
        Task DeleteByAccessGroupIdAsync(long accessGroupId);
        Task AddRangeAsync(IEnumerable<RequestTypeAccessGroup> items);


        IQueryable<RequestTypeAccessGroup> QueryByAccessGroupIds(IEnumerable<long> groupIds);
    }
}
