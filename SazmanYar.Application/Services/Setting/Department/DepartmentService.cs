using SazmanYar.Application.Contracts.Setting.Department;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Exception.Setting.Department;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Credits;
using SazmanYar.Domain.Repository.Setting.Departments;
using SazmanYar.Infrastructure.UnitofWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.Setting.Department
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfwork _unitOfwork;

        public DepartmentService(IUnitOfwork unitOfwork)
        {
            _unitOfwork = unitOfwork;
        }
        public async Task AddAsync(CreateDepartmentDto departmentDto)
        {
            var department = DtoMapper.ToEntity(departmentDto);
            await _unitOfwork.DepartmentRepository.CreateAsync(department);
        }

        public async Task<IsDeleteDepartmentDto> DeleteAsync(long id)
        {


            var response = new IsDeleteDepartmentDto();
            var department = await _unitOfwork.DepartmentRepository.GetByIdAsync(id);
            try
            {
                bool isDeleted = await _unitOfwork.DepartmentRepository.DeleteAsync(department);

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
                var titles = department.BudgetRequests.Select(b => b.Title).ToList();
                response.IsDeleteSuccess = false;
                response.Message = $"امکان حذف وجود ندارد چون این  سازمان در درخواست‌های بودجه زیر استفاده شده است: "
                +string.Join("، ", titles);
            }

            return response;



            //var response = new IsDeleteCreditPlaceDto();

            //var creditPlace = await _unitOfwork.DepartmentRepository.GetByIdAsync(id);

            //if (creditPlace == null)
            //{
            //    response.IsDeleteSuccess = false;
            //    response.Message = "رکورد مورد نظر پیدا نشد.";
            //    return response;
            //}

            //if (creditPlace.BudgetRequests != null && creditPlace.BudgetRequests.Any())
            //{
            //    var titles = creditPlace.BudgetRequests.Select(b => b.Title).ToList();

            //    response.IsDeleteSuccess = false;
            //    response.Message = "امکان حذف وجود ندارد چون این CreditPlace در درخواست‌های بودجه زیر استفاده شده است: "
            //                       + string.Join("، ", titles);

            //    return response;
            //}

            //try
            //{
            //    _unitOfWork.CreditPlaceRepository.Delete(creditPlace);
            //    await _unitOfWork.SaveChangesAsync();

            //    response.IsDeleteSuccess = true;
            //    response.Message = "حذف با موفقیت انجام شد.";
            //}
            //catch (Exception ex)
            //{
            //    response.IsDeleteSuccess = false;
            //    response.Message = $"خطا در حذف: {ex.Message}";
            //}

            //return response;


        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var department = await _unitOfwork.DepartmentRepository.GetAllAsync();
            return DtoMapper.ToDtoList(department);
        }

        public async Task<DepartmentDto> GetByIdAsync(long id)
        {
            var department = await _unitOfwork.DepartmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                throw new DepartmentNullException();
            }

            return DtoMapper.ToDto(department);
        }

        public async Task UpdateAsync(UpdateDepartmentDto departmentDto,long id )
        {

            var department = await _unitOfwork.DepartmentRepository.GetByIdAsync(id);
            if (department == null)
            { 
                throw new DepartmentNullException();
            }
            department.Id = id;
            department.Title = departmentDto.Title;
            await _unitOfwork.SaveAsync();
        }
    }
}
