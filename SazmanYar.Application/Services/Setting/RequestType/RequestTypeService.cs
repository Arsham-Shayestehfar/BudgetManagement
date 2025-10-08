using SazmanYar.Application.Contracts.Setting.Request;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Request;
using SazmanYar.Application.Dto.Setting.RequestType;
using SazmanYar.Application.Exception.Setting.Request;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.Setting.Request
{
    public class RequestTypeService : IRequestTypeService
    {
        private readonly IUnitOfwork _unitOfwork;

        public RequestTypeService(IUnitOfwork unitOfwork)
        {
            _unitOfwork = unitOfwork;
        }

        public async Task AddAsync(CreateRequestTypeDto requestDto)
        {
            var request = DtoMapper.ToEntity(requestDto);
            await _unitOfwork.RequestRepository.CreateAsync(request);
        }

        public async Task<IsDeleteRequestTypeDto> DeleteAsync(long id)
        {
            //var request = await _unitOfwork.RequestRepository.GetByIdAsync(id);
            //if (request == null)
            //{
            //    throw new RequestTypeNullException();
            //}
            //await _unitOfwork.RequestRepository.DeleteAsync(request);

            var response = new IsDeleteRequestTypeDto();
            var request = await _unitOfwork.RequestRepository.GetByIdAsync(id);
            try
            {
                bool isDeleted = await _unitOfwork.RequestRepository.DeleteAsync(request);

                if (isDeleted)
                {
                    response.IsDeleteSuccess = true;
                    response.Message = "حذف با موفقیت انجام شد.";
                }
                else
                {
                    response.IsDeleteSuccess = false;
                    response.Message = "عملیات حذف انجام نشد. ممکن است درخواست مورد نظر وجود نداشته باشد.";
                }
            }
            catch (System.Exception ex)
            {
                var titles = request.BudgetRequests.Select(b => b.Title).ToList();
                response.IsDeleteSuccess = false;
                response.Message = $"امکان حذف وجود ندارد چون این نوع درخواست در درخواست‌های بودجه زیر استفاده شده است: "
                                   + string.Join("، ", titles);
            }

            return response;

        }

        public async Task<IEnumerable<RequestTypeDto>> GetAllAsync()
        {
            var requests = await _unitOfwork.RequestRepository.GetAllAsync();
            return DtoMapper.ToDtoList(requests);
        }

        public async Task<RequestTypeDto> GetByIdAsync(long id)
        {
            var request = await _unitOfwork.RequestRepository.GetByIdAsync(id);
            if (request == null)
            {
                throw new RequestTypeNullException();
            }
            return DtoMapper.ToDto(request);
        }

        public async Task UpdateAsync(UpdateRequestTypeDto requestDto, long id )
        {
            var request = await _unitOfwork.RequestRepository.GetByIdAsync(id);
            if (request == null)
            { 
                throw new RequestTypeNullException(); 
            }
            request.Title = requestDto.Title;
            request.Id = id;
            await _unitOfwork.SaveAsync();
        }
    }
}
