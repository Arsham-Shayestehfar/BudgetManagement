using SazmanYar.Application.Dto.Setting.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Setting.Credit
{
    public interface ICreditPlaceService
    {
        Task AddAsync(CreateCreditPlaceDto creditDto);
        Task UpdateAsync(UpdateCreditPlaceDto creditdto, long id);
        Task<IsDeleteCreditPlaceDto> DeleteAsync(long id);
        Task<IEnumerable<CreditPlaceDto>> GetAllAsync();
        Task <CreditPlaceDto> GetByIdAsync (long id );
    }
}
