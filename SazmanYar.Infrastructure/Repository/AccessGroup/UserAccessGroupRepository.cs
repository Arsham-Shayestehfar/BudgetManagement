using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.AccessGroup
{
    public class UserAccessGroupRepository : IUserAccessGroupRepository
    {
        private readonly DataContext _context;

        public UserAccessGroupRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<long>> GetAccessGroupIdForUserAsync(Guid userId)
        {
            
            return await _context
                .UserAccessGroups
                .Where(x=>x.UserId == userId)
                .Select(x=>x.AccessGroupId)
                .ToListAsync();
        }
    }
}
