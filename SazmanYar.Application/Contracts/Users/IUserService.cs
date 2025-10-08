using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Users
{
    public interface IUserService
    {
        Task AddAsync(AddUserDto dto);
        Task UpdateAsync(AddUserDto dto, Guid id);
        Task DeleteAsync(long id);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(Guid id);
    }
}
