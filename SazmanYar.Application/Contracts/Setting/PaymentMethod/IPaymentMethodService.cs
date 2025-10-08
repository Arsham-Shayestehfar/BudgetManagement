using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Setting.Payment
{
    public interface IPaymentMethodService
    {
        Task AddAsync(CretaePaymentMethodDto paymentDto);
        Task UpdateAsync(UpdatePaymentMethodDto paymentDto , long id );
        Task DeleteAsync(long id);
        Task<IEnumerable<PaymentMethodDto>> GetAllAsync();
        Task<PaymentMethodDto> GetByIdAsync(long id);
    }
}
