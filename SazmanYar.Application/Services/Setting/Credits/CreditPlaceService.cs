using SazmanYar.Application.Contracts.Setting.Credit;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Exception.Setting.Credit;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Credits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.Setting.Credits
{
    public class CreditPlaceService : ICreditPlaceService
    {
        private readonly IUnitOfwork _unitOfwork;

        public CreditPlaceService(IUnitOfwork unitOfwork)
        {
            _unitOfwork = unitOfwork;
        }

        public async Task AddAsync(CreateCreditPlaceDto creditDto)
        {
            var credit = DtoMapper.ToEntity(creditDto);
            await _unitOfwork.CreditPlaceRepository.CreateAsync(credit);
        }

        public async Task<IsDeleteCreditPlaceDto> DeleteAsync(long id)
        {
            //var credit = await _unitOfwork.CreditPlaceRepository.GetByIdAsync(id);
            //if (credit == null)
            //{
            //    throw new CreditPlaceNullException();
            //}
            //    await _unitOfwork.CreditPlaceRepository.DeleteAsync(credit);


            //if (credit.BudgetRequests != null && credit.BudgetRequests.Any())
            //{
            //    var titles = credit.BudgetRequests.Select(b => b.Title).ToList();

            //    response.IsDeleteSuccess = false;
            //    response.Message = "امکان حذف وجود ندارد چون این CreditPlace در درخواست‌های بودجه زیر استفاده شده است: "
            //                       + string.Join("، ", titles);

            //    return response;
            //}
            var response = new IsDeleteCreditPlaceDto();
            var credit = await _unitOfwork.CreditPlaceRepository.GetByIdAsync(id);
            try
            {
                bool isDeleted =await _unitOfwork.CreditPlaceRepository.DeleteAsync(credit);

                if (isDeleted)
                {
                    response.IsDeleteSuccess = true;
                    response.Message = "حذف با موفقیت انجام شد.";
                }
                else
                {
                    response.IsDeleteSuccess = false;
                    response.Message = "عملیات حذف انجام نشد. ممکن است اعتبار مورد نظر وجود نداشته باشد.";
                }
            }
            catch (System.Exception ex)
            {
                var titles = credit.BudgetRequests.Select(b => b.Title).ToList();
                response.IsDeleteSuccess = false;
                response.Message = $"امکان حذف وجود ندارد چون این محل تامین اعتبار در درخواست‌های بودجه زیر استفاده شده است: {titles} "
                +string.Join("، ", titles);
            }

            return response;


        }

        public async Task<IEnumerable<CreditPlaceDto>> GetAllAsync()
        {
            var credit = await _unitOfwork.CreditPlaceRepository.GetAllAsync();
            if (credit == null)
            {
                throw new CreditPlaceNullException();
            }
            return  DtoMapper.ToDtoList(credit);
        }

        public async Task<CreditPlaceDto> GetByIdAsync(long id)
        {
            var credit = await _unitOfwork.CreditPlaceRepository.GetByIdAsync(id);
            if (credit == null)
            {
                throw new CreditPlaceNullException();
            }
            return DtoMapper.ToDto(credit);
        }

        public async Task UpdateAsync(UpdateCreditPlaceDto creditdto, long id)
        {
            var credit = await _unitOfwork.CreditPlaceRepository.GetByIdAsync(id);
            if (credit == null)
            {
                throw new CreditPlaceNullException();
            }

            credit.Title = creditdto.Title;
            credit.Id = id;

            await _unitOfwork.SaveAsync();
        }
    }
}
