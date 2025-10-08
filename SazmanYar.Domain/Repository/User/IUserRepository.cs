using SazmanYar.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.User
{
    public interface IUserRepository
    {
        Task CreateAsync(Domain.Entities.User.User user);
        Task Delete(long id);
        Task<Domain.Entities.User.User> GetByIdAsync(Guid id);
        Task<IEnumerable<Domain.Entities.User.User>> GetAllAsync();

    }
}
