using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Request;
using SazmanYar.Application.Dto.Setting.RequestType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Setting.Request
{
    public interface IRequestTypeService
    {
        Task AddAsync(CreateRequestTypeDto requestDto);
        Task UpdateAsync(UpdateRequestTypeDto requestDto ,long id  );
        Task<IsDeleteRequestTypeDto> DeleteAsync(long id);
        Task<IEnumerable<RequestTypeDto>> GetAllAsync();
        Task<RequestTypeDto> GetByIdAsync(long id);
    }
}
