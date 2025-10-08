using SazmanYar.Application.Dto.AccessGroup.CreateGroup;
using SazmanYar.Application.Dto.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.GroupAccess
{
    public interface IAccessGroupService
    {
        Task AddAsync(AddGroupAccessDto addGroupAccessDto);
        Task UpdateAsync(UpdateAccessGroupDto addGroupAccessDto, long id);
        Task DeleteAsync(long id);
        Task<IEnumerable<GroupAccessDto>> GetAllAsync();
        Task<GroupAccessDto> GetByIdAsync(long id);
    }
}
