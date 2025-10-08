using Microsoft.Identity.Client;
using SazmanYar.Application.Contracts.Payment;
using SazmanYar.Application.Dto.Payment;
using SazmanYar.Application.Exception.Payment;
using SazmanYar.Application.Exception.Request.BudgetRequest;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Payment;
using SazmanYar.Domain.Repository.Payment;
using SazmanYar.Domain.Repository.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.Payment
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfwork _unitOfWork;


        public PaymentService(IUnitOfwork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(AddPaymentDto paymentDto)
        {
            var budgetAssIgnmentId = paymentDto.BudgetAssignmentId;
            var sumPayment = await _unitOfWork.PaymentRepository.GetTotalPaymentPrice(budgetAssIgnmentId);
            var sumPriceTillNow = await _unitOfWork.BudgetActionAssignmentRepository.GetTotlaTillNow(budgetAssIgnmentId);
            var newTotal = sumPayment + paymentDto.Price;

            if(newTotal  >  sumPriceTillNow)
            {
                throw new PaymentassignPriceException();
                                                          
            }

            var newPayment = DtoMapper.ToEntity(paymentDto);

            await _unitOfWork.PaymentRepository.CreateAsync(newPayment);

        }

        public async Task DeleteAsync(long id)
        {
           await _unitOfWork.PaymentRepository.Delete(id);
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payment = await _unitOfWork.PaymentRepository.GetAllAsync();
            if (payment == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(payment);
        }

        public async Task<IEnumerable< PaymentDto>> GetAllByUserAsync(Guid userId)
        {
            var payment = await _unitOfWork.PaymentRepository.GetAllByUserAsync(userId);
            if (payment == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(payment);
        }

        public async Task<PaymentDto> GetByIdAsync(long id)
        {
            var payment= await _unitOfWork.PaymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new BudgetRequestNullException();
            }  
            return DtoMapper.ToDto(payment);
        }

        public async Task UpdateAsync(AddPaymentDto paymentDto, long id)
        {
            var payment = await _unitOfWork.PaymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new BudgetRequestNullException();
            } 

            payment.Title = paymentDto.Title;
            payment.Price = paymentDto.Price;
            payment.DateTime = paymentDto.DateTime;
            payment.PaymentMethodId = paymentDto.PaymentMethodId;   
            payment.BudgetAssignmentId = paymentDto.BudgetAssignmentId;
        }
    }
}
