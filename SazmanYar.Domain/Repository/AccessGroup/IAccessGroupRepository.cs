using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.AccessGroup
{
    public interface IAccessGroupRepository
    {
        Task<IEnumerable<SazmanYar.Domain.Entities.AccessGroup.CreateGroup.AccessGroup>> GetAllAsync();
        Task<SazmanYar.Domain.Entities.AccessGroup.CreateGroup.AccessGroup> GetByIdAsync(long id);
        Task CreateAsync(SazmanYar.Domain.Entities.AccessGroup.CreateGroup.AccessGroup entity);
        //Task UpdateAsync( entity, CancellationToken ct = default);
        Task DeleteAsync(long id);
    }
}
