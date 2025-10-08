using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Repository.Payment;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Repository.Payment
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly DataContext _context;

        public PaymentRepository(DataContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Domain.Entities.Payment.Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var entity = await _context.Payments.FindAsync(id);
            if (entity != null)
            {
                _context.Payments.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Domain.Entities.Payment.Payment>> GetAllAsync()
        {
             return await _context.Payments.Include(x=>x.BudgetAssignment).Include(x=>x.PaymentMethod)
                .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Payment.Payment>> GetAllByUserAsync(Guid userId)
        {
            return await _context.Payments.Include(x => x.BudgetAssignment).Include(x => x.PaymentMethod)
                .Where(x=>x.SazmanUserId == userId)
              .ToListAsync();
        }

        public async Task<Domain.Entities.Payment.Payment> GetByIdAsync(long id)
        {
            return await _context.Payments.Include(x => x.BudgetAssignment).Include(x => x.PaymentMethod)
               .SingleOrDefaultAsync(x=>x.Id == id);
        }

        public Task<long> GetTotalPaymentPrice(long budgetAsssignmentId)
        {
            return _context.Payments.Where(x=>x.BudgetAssignmentId == budgetAsssignmentId )
                .SumAsync(x=>x.Price);
        }
    }
}
