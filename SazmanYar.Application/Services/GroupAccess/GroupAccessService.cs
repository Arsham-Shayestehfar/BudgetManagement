using SazmanYar.Application.Contracts.GroupAccess;
using SazmanYar.Application.Dto.AccessGroup.CreateGroup;
using SazmanYar.Application.Dto.AccessGroup.LinkGroup;
using SazmanYar.Application.Mapper;
using SazmanYar.Domain.Entities.AccessGroup.CreateGroup;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.AccessGroup.User;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Application.Services.GroupAccess
{
    public class GroupAccessService : IAccessGroupService
    {
        private readonly IUnitOfwork _unitOfWork;
        private readonly DataContext _db;
        public GroupAccessService(IUnitOfwork unitOfWork, DataContext db)
        {
            _unitOfWork = unitOfWork;
            _db = db;
        }

        public async Task AddAsync(AddGroupAccessDto dto)
        {
            //var GroupMapped = DtoMapper.ToEntity(addGroupAccessDto);
            //await _unitOfWork.AccessGroupRepository.CreateAsync(GroupMapped);

            //using var tx = await _db.Database.BeginTransactionAsync();

            var group = new AccessGroup { 
                Title = dto.Title,
                Description = dto.Description };

            _db.AccessGroups.Add(group);
            await _db.SaveChangesAsync();



            foreach (var x in dto.RequestTypeAccessGroups ?? Enumerable.Empty<RequestTypeLinkDto>())
            {
                _db.RequestTypeAccessGroups.Add(new RequestTypeAccessGroup
                {
                    AccessGroupId = group.Id,
                   RequestTypeId = x.RequestTypeId,
                    Register = x.Register,
                    Look = x.Look,
                    Edit = x.Edit,
                    Delete = x.Delete
                });
            }


            foreach (var x in dto.CreditPlaceAccessGroups ?? Enumerable.Empty<CreditPlaceLinkDto>())
            {
                _db.CreditPlaceAccessGroups.Add(new CreditPlaceAccessGroup
                {
                    AccessGroupId = group.Id,
                    CreditPlaceId = x.CreditPlaceId,
                    Register = x.Register,
                    Look = x.Look,
                    Edit = x.Edit,
                    Delete = x.Delete
                });
            }


            foreach (var x in dto.DepartmentAccessGroups ?? Enumerable.Empty<DepartmentLinkDto>())
            {
                _db.departmentAccessGroups.Add(new DepartmentAccessGroup
                {
                    AccessGroupId = group.Id,
                    DepartmentId = x.DepartmentId,
                    Register = x.Register,
                    Look = x.Look,
                    Edit = x.Edit,
                    Delete = x.Delete
                });
            }

            foreach (var x in dto.UserAccessGroups ?? Enumerable.Empty<UserLinkDto>())
            {
                _db.UserAccessGroups.Add(new UserAccessGroup
                {
                    AccessGroupId = group.Id,
                    UserId = x.UserId,
                });
            }



            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {

           await  _unitOfWork.AccessGroupRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<GroupAccessDto>> GetAllAsync()
        {
           var entity =   await _unitOfWork.AccessGroupRepository.GetAllAsync();
            var GroupMapped = DtoMapper.ToDtoList(entity);
            return GroupMapped;
        }

        public async Task<GroupAccessDto> GetByIdAsync(long id)
        {
            var entity = await _unitOfWork.AccessGroupRepository.GetByIdAsync(id);
            return DtoMapper.ToDto(entity);
        }

        public async Task UpdateAsync(UpdateAccessGroupDto UpdateGroupAccessDto, long id)
        {
            var entity = await _unitOfWork.AccessGroupRepository.GetByIdAsync(id);

            entity.Title = UpdateGroupAccessDto.Title;
            entity.Description = UpdateGroupAccessDto.Description;

            await _unitOfWork.DepartmentAccessGroupRepository.DeleteByAccessGroupIdAsync(id);
            await _unitOfWork.CreditPlaceAccessGroupRepository.DeleteByAccessGroupIdAsync(id);
            await _unitOfWork.RequestTypeAccessGroupRepository.DeleteByAccessGroupIdAsync(id);



           
            var departmentLink = UpdateGroupAccessDto.DepartmentAccessGroups.Select(x => DtoMapper.MapToEntity(id, x));
            await _unitOfWork.DepartmentAccessGroupRepository.AddRangeAsync(departmentLink);
            


            var RequestTypeLink = UpdateGroupAccessDto.RequestTypeAccessGroups.Select(x =>DtoMapper.MapToEntity(id, x));
            await _unitOfWork.RequestTypeAccessGroupRepository.AddRangeAsync(RequestTypeLink);
          

            var CreditLink = UpdateGroupAccessDto.CreditPlaceAccessGroups.Select(x => DtoMapper.MapToEntity(id, x));
            await _unitOfWork.CreditPlaceAccessGroupRepository.AddRangeAsync(CreditLink);

            await _unitOfWork.SaveAsync();

        }
    }
}
