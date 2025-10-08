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
    public class ControlAccessGroupRepository : IAccessControlRepository
    {
        private readonly DataContext _context;

        public ControlAccessGroupRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<bool> HaveAccessAsync(Guid userId, long requestTypeId, long creditPlaceId , long departmentId)
        {
            return await _context.AccessGroups.AnyAsync(x =>
           x.UserAccesGroup.Any(u => u.UserId == userId) &&
           x.RequestTypeAccessGroups.Any(r => r.RequestTypeId == requestTypeId && r.Edit) &&
           x.CreditPlaceAccessGroups.Any(c => c.CreditPlaceId == creditPlaceId && c.Edit) &&
           x.DepartmentAccessGroups.Any(d => d.DepartmentId == departmentId && d.Edit /*&& d.BudgetRequestEdit*/)
           );


         
        }

        public async Task<string> IsDeletable(Guid userId, long requestTypeId, long creditPlaceId, long departmentId)
        {
            var check =  await _context.AccessGroups.AnyAsync(x =>
             x.UserAccesGroup.Any(u => u.UserId == userId) &&
             x.RequestTypeAccessGroups.Any(r => r.RequestTypeId == requestTypeId && r.Edit) &&
             x.CreditPlaceAccessGroups.Any(c => c.CreditPlaceId == creditPlaceId && c.Edit) &&
             x.DepartmentAccessGroups.Any(d => d.DepartmentId == departmentId && d.Edit /*&& d.BudgetRequestEdit*/)
             );

            if ( check )
            {
                var message = "مجاز به حذف";
                return message; 
            }

            var ErrorMessage = "مجاز به حذف نمی باشد"; 
            return ErrorMessage;
        }
    }
}
