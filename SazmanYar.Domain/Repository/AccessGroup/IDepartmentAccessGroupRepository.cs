using SazmanYar.Domain.Entities.AccessGroup.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface IDepartmentAccessGroupRepository
    {
        Task DeleteByAccessGroupIdAsync(long accessGroupId);
        Task AddRangeAsync(IEnumerable<DepartmentAccessGroup> items);
    }
}
