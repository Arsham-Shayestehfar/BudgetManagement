using SazmanYar.Domain.Entities.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Domain.Repository.Payment
{
    public interface IPaymentRepository
    {
        Task CreateAsync (SazmanYar.Domain.Entities.Payment.Payment payment);
        Task Delete (long id ); 
        Task<SazmanYar.Domain.Entities.Payment.Payment> GetByIdAsync (long id);
        Task<IEnumerable<SazmanYar.Domain.Entities.Payment.Payment>> GetAllAsync ();
        Task<IEnumerable<SazmanYar.Domain.Entities.Payment.Payment>> GetAllByUserAsync(Guid userId);
        Task<long> GetTotalPaymentPrice(long budgetAsssignmentId);
    }
}
