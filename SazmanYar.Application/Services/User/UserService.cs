using SazmanYar.Application.Contracts.Users;
using SazmanYar.Application.Dto.Payment;
using SazmanYar.Application.Dto.User;
using SazmanYar.Application.Exception.Request.BudgetRequest;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Repository.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUnitOfwork _unitOfWork;


        public UserService(IUnitOfwork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(AddUserDto dto)
        {
            var entity = DtoMapper.MapToEntity(dto);
            await _unitOfWork.UserRepository.CreateAsync(entity);
        }

        public async Task DeleteAsync(long id)
        {
            await _unitOfWork.UserRepository.Delete(id);
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var user = await _unitOfWork.UserRepository.GetAllAsync();
            if (user == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.ToDtoList(user);
        }

        public async Task<UserDto> GetByIdAsync(Guid id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new BudgetRequestNullException();
            }
            return DtoMapper.MapToDto(user);
        }

        public async Task UpdateAsync(AddUserDto dto, Guid id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new BudgetRequestNullException();
            }

            user.UserName = dto.Name;
            user.Password = dto.Password;
        }
    }
}
