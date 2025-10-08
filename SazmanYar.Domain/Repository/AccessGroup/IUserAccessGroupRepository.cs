using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface IUserAccessGroupRepository
    {
        Task<List<long>> GetAccessGroupIdForUserAsync(Guid userId);
    }
}
