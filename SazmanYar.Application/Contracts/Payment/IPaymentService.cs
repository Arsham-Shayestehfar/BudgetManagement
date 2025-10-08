using SazmanYar.Application.Dto.Payment;
using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Contracts.Payment
{
    public interface IPaymentService
    {
        Task AddAsync(AddPaymentDto paymentDto);
        Task UpdateAsync(AddPaymentDto paymentDto, long id );
        Task DeleteAsync(long id);
        Task<IEnumerable<PaymentDto>> GetAllAsync();
        Task<PaymentDto> GetByIdAsync(long id);
        Task<IEnumerable<PaymentDto>> GetAllByUserAsync(Guid userId);
    }
}
