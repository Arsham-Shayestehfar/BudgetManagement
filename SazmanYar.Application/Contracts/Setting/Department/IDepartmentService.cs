using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Setting.Department
{
    public interface IDepartmentService
    {
        Task AddAsync(CreateDepartmentDto departmentDto);
        Task UpdateAsync(UpdateDepartmentDto departmentDto ,long id );
        Task<IsDeleteDepartmentDto> DeleteAsync(long id);
        Task<IEnumerable<DepartmentDto>> GetAllAsync();
        Task<DepartmentDto> GetByIdAsync(long id);
    }
}
