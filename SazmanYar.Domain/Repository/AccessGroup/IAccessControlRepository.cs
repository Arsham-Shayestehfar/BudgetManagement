using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface IAccessControlRepository
    {
        Task<string> IsDeletable(Guid userId, long requestTypeId, long creditPlaceId, long departmentId);

        Task<bool> HaveAccessAsync(Guid userId, long requestTypeId, long creditPlaceId, long departmentId);
    }
}
