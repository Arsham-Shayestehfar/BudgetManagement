
using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Repository.Setting.Payments;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Setting.Payment
{
    public class PaymentMethodRepository :  IPaymentMethodRepository
    {
        private readonly DataContext _context;
        public PaymentMethodRepository(DataContext context) 
        {
            _context = context;
        }

        public async Task CreateAsync(Domain.Entities.Setting.Payments.PaymentMethod entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Domain.Entities.Setting.Payments.PaymentMethod entity)
        {
            var payment = _context.BudgetRequests.Find(entity.Id);
            if (payment == null) return false;
            _context.BudgetRequests.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Domain.Entities.Setting.Payments.PaymentMethod>> GetAllAsync()
        {
            return await _context.PaymentsMethod.ToListAsync();
        }

        public async Task<Domain.Entities.Setting.Payments.PaymentMethod> GetByIdAsync(long id)
        {
            return await _context.PaymentsMethod.SingleOrDefaultAsync(c => c.Id == id);
        }

      
    }
}
