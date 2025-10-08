using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface ICreditPlaceAccessGroupRepository
    {
        Task DeleteByAccessGroupIdAsync(long accessGroupId);
        Task AddRangeAsync(IEnumerable<CreditPlaceAccessGroup> items);

        IQueryable<CreditPlaceAccessGroup> QueryByAccessGroupIds(IEnumerable<long> groupIds);
    }
}
