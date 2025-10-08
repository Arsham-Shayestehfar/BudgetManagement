using SazmanYar.Application.Contracts.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Exception.Setting.Department;
using SazmanYar.Application.Exception.Setting.Payment;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.Setting.Payment
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IUnitOfwork  _unitOfwork;

        public PaymentMethodService(IUnitOfwork unitOfwork)
        {
            _unitOfwork = unitOfwork;
        }

        public async Task AddAsync(CretaePaymentMethodDto paymentDto)
        {
            var payment = DtoMapper.ToEntity(paymentDto);
            await _unitOfwork.PaymentMethodRepository.CreateAsync(payment);
        }

        public async Task DeleteAsync(long id)
        {
            var payment = await _unitOfwork.PaymentMethodRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new PaymentMethodNullException();
            }
            await _unitOfwork.PaymentMethodRepository.DeleteAsync(payment);
        }

        public async Task<IEnumerable<PaymentMethodDto>> GetAllAsync()
        {
            var payments = await _unitOfwork.PaymentMethodRepository.GetAllAsync();
            return DtoMapper.ToDtoList(payments);
        }

        public async Task<PaymentMethodDto> GetByIdAsync(long id)
        {
            var payment = await _unitOfwork.PaymentMethodRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new PaymentMethodNullException();
            }
            return DtoMapper.ToDto(payment);
        }

        public async Task UpdateAsync(UpdatePaymentMethodDto paymentDto,long id )
        {

            var payment = await _unitOfwork.PaymentMethodRepository.GetByIdAsync(id);
            if (payment == null)
            {
                throw new PaymentMethodNullException();
            }
            payment.Title = paymentDto.Title;
            await _unitOfwork.SaveAsync();
        }
    }
}
