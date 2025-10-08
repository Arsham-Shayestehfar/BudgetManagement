using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Request;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Entities.Setting.Departments;
using SazmanYar.Domain.Entities.Setting.Payments;
using SazmanYar.Domain.Entities.Setting.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SazmanYar.Application.Dto.Request.BudgetAction;

using SazmanYar.Application.Mapper;
using System.Threading.Tasks.Dataflow;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using System.Text.Json;
using Newtonsoft.Json.Linq;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SazmanYar.Application.Dto.Request;
using SazmanYar.Application.Dto.Assignment.BudgetAssignment;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SazmanYar.Domain.Entities.Payment;
using SazmanYar.Application.Dto.Payment;
using SazmanYar.Domain.Entities.AccessGroup.CreateGroup;
using SazmanYar.Application.Dto.AccessGroup.CreateGroup;
using System.Security.AccessControl;
using SazmanYar.Application.Dto.AccessGroup.LinkGroup;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using static Dapper.SqlMapper;
using SazmanYar.Domain.Entities.User;
using SazmanYar.Application.Dto.User;
using SazmanYar.Domain.Entities.AccessGroup.User;



namespace SazmanYar.Application.Mapper
{
   public static class DtoMapper
    {

        

        #region CreditPlace 
        public static CreditPlaceDto ToDto( this CreditPlace creditPlace)
        {
            return new CreditPlaceDto
            {
                Id = creditPlace.Id,
                Title = creditPlace.Title,
            };
        }
        public static CreditPlace ToEntity(CreateCreditPlaceDto dto) =>
           new CreditPlace
           {
               Title = dto.Title,
             
           };
        public static CreditPlace ToEntity(UpdateCreditPlaceDto dto) =>
         new CreditPlace
         {
           Title = dto.Title
            
         };
        #endregion



        #region department
        public static DepartmentDto ToDto(this Department creditPlace)
        {
            return new DepartmentDto
            {
                Id = creditPlace.Id,
                Title = creditPlace.Title,
            };
        }
        public static Department ToEntity(CreateDepartmentDto dto) =>
         new Department
         {
             Title = dto.Title,

         };
        public static Department ToEntity(UpdateDepartmentDto dto) =>
       new Department
       {
           Title = dto.Title,

       };
        #endregion




        #region paymentMethod
        public static PaymentMethodDto ToDto(this PaymentMethod payment)
        {
            return new PaymentMethodDto
            {
                Id = payment.Id,
                Title = payment.Title,
            };
        }
        public static PaymentMethod ToEntity(CretaePaymentMethodDto dto) =>
       new PaymentMethod
       {
           Title = dto.Title,

       };

        public static PaymentMethod ToEntity(UpdatePaymentMethodDto dto) =>
       new PaymentMethod
       {
           Title = dto.Title,

       };

        #endregion



        #region RequestType
        public static RequestTypeDto ToDto(this RequestType request)
        {
            return new RequestTypeDto
            {
                Id = request.Id,
                Title = request.Title,
            };
        }

        public static RequestType ToEntity(CreateRequestTypeDto dto) =>
       new RequestType
       {
           Title = dto.Title,

       };

        public static RequestType ToEntity(UpdateRequestTypeDto dto) =>
       new RequestType
       {
           Title = dto.Title,

       };

        #endregion





        #region BudgetRequest
        public static BudgetRequestDto ToDto(this BudgetRequest entity)
        {
            return new BudgetRequestDto
            {
                Id = entity.Id,
                Title = entity.Title,
                DepartmentId = entity.DepartmentId,
                CreditPlaceId = entity.CreditPlaceId,
                RequestTypeId = entity.RequestTypeId,
                Year = entity.Year,
                DateTime = entity.DateTime,
                BudgetActions = entity.BudgetActions.Select(s => new BudgetActionDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    YearMonthAndCost = JsonConvert.DeserializeObject<List<YearMonthAndCostDto>>(s.YearMonthAndCost),
                    BudgetRequestId = s.BudgetRequestId,

                }).ToList(),
            };
        }
      




        public static BudgetRequest ToEntity(CreateBudgetRequestDto dto) =>
             new BudgetRequest
{
    Title = dto.Title,
    DepartmentId = dto.DepartmentId,
    CreditPlaceId = dto.CreditPlaceId,
    RequestTypeId = dto.RequestTypeId,
    Year = dto.Year,
    DateTime = dto.DateTime,
   SazmanUserId = dto.UserId,
    BudgetActions = dto.BudgetActions.Select(a=>new BudgetAction
    {
        Title = a.Title,
        BudgetRequestId = a.BudgetRequestId,
        YearMonthAndCost = JsonConvert.SerializeObject(a.YearMonthAndCost),
 
       
    }).ToList(),

};






        #endregion




        #region BudgetAssignment
        public static BudgetAssignmentDto ToDto(this BudgetAssignment entity)
        {
            return new BudgetAssignmentDto
            {
                Id = entity.Id,
                //PriceTillNow = entity.PriceTillNow,
                //Assign = entity.Assign,
                
                Title = entity.Title,
                Date = entity.Date,
                //BudgetRequestId = entity.BudgetRequestId,
                BudgetActionAssignments = entity.BudgetActionAssignments.Select(a => new BudgetActionAssignmentDto
                {
                    AssignPrice = a.AssignPrice,
                    BudgetActionId = a.BudgetActionId,
                }).ToList(),


            };
        }

     


        public static BudgetAssignment ToEntity(CreateBudgetAssignmentDto dto) =>
     new BudgetAssignment
     {
         Title = dto.Title,
         Date = dto.Date,
         BudgetRequestId = dto.BudgetRequestId,
         SazmanUserId = dto.UserId, 
         BudgetActionAssignments = dto.BudgetActionAssignmentDto.Select(a => new BudgetActionAssignment
         {
             AssignPrice = a.AssignPrice,
             BudgetActionId = a.BudgetActionId,
             
         }).ToList(),
     };
        #endregion


        #region Payment 
        public static Payment ToEntity(AddPaymentDto dto)
         =>
             new Payment
             {
                 Title = dto.Title,
                 Price = dto.Price,
                 DateTime = dto.DateTime,
                 BudgetAssignmentId = dto.BudgetAssignmentId,
                 PaymentMethodId = dto.PaymentMethodId,
                
                 SazmanUserId = dto.UserId,
             };



        public static PaymentDto ToDto(this Payment entity)
        {
            return new PaymentDto
            {

                Id = entity.Id,
                Title = entity.Title,
                Price = entity.Price,
                DateTime = entity.DateTime,
                BudgetAssignmentId = entity.BudgetAssignmentId,
                PaymentMethodId = entity.PaymentMethodId,
                

            };
        }

        #endregion




        #region AccessGroup 

        public static AccessGroup ToEntity(AddGroupAccessDto dto)
        =>
            new AccessGroup
            {
                Title = dto.Title,
                Description = dto.Description,
                UserAccesGroup = dto.UserAccessGroups.
                Select(x=>new UserAccessGroup
                {
                    UserId = x.UserId,

                }).ToList(),
                CreditPlaceAccessGroups = dto.CreditPlaceAccessGroups
                .Select(x=> new CreditPlaceAccessGroup
                {
                    //AccessGroupId = x.AccessGroupId,
                    CreditPlaceId = x.CreditPlaceId,
                    Register = x.Register,
                    Look = x.Look,
                    Edit = x.Edit,
                    Delete = x.Delete
                }).ToList(),
                DepartmentAccessGroups = dto.DepartmentAccessGroups
                   .Select( x=> new DepartmentAccessGroup
                   {
                       //AccessGroupId = x.AccessGroupId,
                       DepartmentId = x.DepartmentId,
                       Register = x.Register,
                       Look = x.Look,
                       Edit = x.Edit,
                       Delete = x.Delete,
                       
                       
                   }).ToList(),
                RequestTypeAccessGroups = dto.RequestTypeAccessGroups
                .Select(x => new RequestTypeAccessGroup
                {
                    //AccessGroupId= x.AccessGroupId,
                    RequestTypeId = x.RequestTypeId,
                    Register = x.Register,
                    Look = x.Look,
                    Edit = x.Edit,
                    Delete = x.Delete
                }).ToList(),
            };


        public static GroupAccessDto ToDto(this AccessGroup entity)
        {
  


            if (entity is null) return null; 

            return new GroupAccessDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,

                UserAccessGroup = (entity.UserAccesGroup ?? Enumerable.Empty<UserAccessGroup>())
                        .Select(u => new UserLinkDto {
                            UserId = (Guid)u.UserId,


                        })
                        .ToList(),

                DepartmentAccessGroups = (entity.DepartmentAccessGroups ?? Enumerable.Empty<DepartmentAccessGroup>())
                        .Select(d => new DepartmentLinkDto
                        {
                            DepartmentId = d.DepartmentId,
                            Register = d.Register,
                            Look = d.Look,
                            Edit = d.Edit,
                            Delete = d.Delete
                        }).ToList(),

                RequestTypeAccessGroups = (entity.RequestTypeAccessGroups ?? Enumerable.Empty<RequestTypeAccessGroup>())
                        .Select(r => new RequestTypeLinkDto
                        {
                            RequestTypeId = r.RequestTypeId,
                            Register = r.Register,
                            Look = r.Look,
                            Edit = r.Edit,
                            Delete = r.Delete
                        }).ToList(),

                CreditPlaceAccessGroups = (entity.CreditPlaceAccessGroups ?? Enumerable.Empty<CreditPlaceAccessGroup>())
                        .Select(c => new CreditPlaceLinkDto
                        {
                            CreditPlaceId = c.CreditPlaceId,
                            Register = c.Register,
                            Look = c.Look,
                            Edit = c.Edit,
                            Delete = c.Delete
                        }).ToList(),
            };
        }

        public static void MapToEntity(UpdateAccessGroupDto dto, AccessGroup entity)
        {
            entity.Title = dto.Title;
            entity.Description = dto.Description;
        }

        public static UpdateAccessGroupDto MapToDto(AccessGroup entity)
        {
            return new UpdateAccessGroupDto
            {
                Title = entity.Title,
                Description = entity.Description,
                DepartmentAccessGroups = entity.DepartmentAccessGroups?
                    .Select(MapToDto).ToList() ?? new(),
                RequestTypeAccessGroups = entity.RequestTypeAccessGroups?
                    .Select(MapToDto).ToList() ?? new(),
                CreditPlaceAccessGroups = entity.CreditPlaceAccessGroups?
                    .Select(MapToDto).ToList() ?? new()
            };
        }



        #region UserAccessGroup 
        public static UserAccessGroup MapToEntity(long accessGroupId, UserLinkDto dto)
        {
            return new UserAccessGroup
            {
                AccessGroupId = accessGroupId,
                UserId = dto.UserId,
            };
        }

        public static UserLinkDto MapToDto(UserAccessGroup entity)
        {
            return new UserLinkDto
            {
                UserId = (Guid)entity.UserId,
            };
        }

        #endregion

        #region DepartmentAccessGroup
        public static DepartmentAccessGroup MapToEntity(long accessGroupId, DepartmentLinkDto dto)
        {
            return new DepartmentAccessGroup
            {
                AccessGroupId = accessGroupId,
                DepartmentId = dto.DepartmentId,
                Register = dto.Register,
                Look = dto.Look,
                Edit = dto.Edit,
                Delete = dto.Delete
            };
        }
        public static DepartmentLinkDto MapToDto(DepartmentAccessGroup entity)
        {
            return new DepartmentLinkDto
            {
                DepartmentId = entity.DepartmentId,
                Register = entity.Register,
                Look = entity.Look,
                Edit = entity.Edit,
                Delete = entity.Delete
            };
        }
        #endregion


        #region RequestTypeAccessGroup
        public static RequestTypeAccessGroup MapToEntity(long accessGroupId, RequestTypeLinkDto dto)
        {
            return new RequestTypeAccessGroup
            {
                AccessGroupId = accessGroupId,
                RequestTypeId = dto.RequestTypeId,
                Register = dto.Register,
                Look = dto.Look,
                Edit = dto.Edit,
                Delete = dto.Delete
            };
        }

        public static RequestTypeLinkDto MapToDto(RequestTypeAccessGroup entity)
        {
            return new RequestTypeLinkDto
            {
                RequestTypeId = entity.RequestTypeId,
                Register = entity.Register,
                Look = entity.Look,
                Edit = entity.Edit,
                Delete = entity.Delete
            };
        }

        #endregion


        #region CreditPlaceAccessGroup

      
        public static CreditPlaceAccessGroup MapToEntity(long accessGroupId, CreditPlaceLinkDto dto)
        {
            return new CreditPlaceAccessGroup
            {
                AccessGroupId = accessGroupId,
                CreditPlaceId = dto.CreditPlaceId,
                Register = dto.Register,
                Look = dto.Look,
                Edit = dto.Edit,
                Delete = dto.Delete
            };
        }


        public static CreditPlaceLinkDto MapToDto(CreditPlaceAccessGroup entity)
        {
            return new CreditPlaceLinkDto
            {
                CreditPlaceId = entity.CreditPlaceId,
                Register = entity.Register,
                Look = entity.Look,
                Edit = entity.Edit,
                Delete = entity.Delete
            };
        }
        #endregion

        #endregion


        #region user 
        public static User MapToEntity(AddUserDto dto)
        {
            return new User
            {
                Id = dto.Id,
                UserName = dto.Name,
                Password = dto.Password,
            };
        }

        public static UserDto MapToDto(User entity)
        {
            return new UserDto
            {
                UserId = entity.Id,
                Password = entity.Password,
                Name = entity.UserName,
            };
        }

        #endregion


        #region ListMappers
        public static IEnumerable<CreditPlaceDto> ToDtoList(IEnumerable<CreditPlace> credit) =>
       credit.Select(p => ToDto(p));

        public static IEnumerable<DepartmentDto> ToDtoList(IEnumerable<Department> department) =>
        department.Select(p => ToDto(p));

        public static IEnumerable<PaymentMethodDto> ToDtoList(IEnumerable<PaymentMethod> payments) =>
       payments.Select(p => ToDto(p));

        public static IEnumerable<RequestTypeDto> ToDtoList(IEnumerable<RequestType> request) =>
      request.Select(p => ToDto(p));

        public static IEnumerable<BudgetRequestDto> ToDtoList(IEnumerable<BudgetRequest> budgets) =>
 budgets.Select(p => ToDto(p));

        public static IEnumerable<BudgetAssignmentDto> ToDtoList(IEnumerable<BudgetAssignment> budgets) =>
budgets.Select(p => ToDto(p));
        public static List<BudgetRequestDto> ToDtoList(List<BudgetRequest> entities)
        {
            return entities.Select(ToDto).ToList();
        }


        public static IEnumerable<PaymentDto> ToDtoList(IEnumerable<Payment> payments) =>
payments.Select(p => ToDto(p));

        public static IEnumerable<GroupAccessDto> ToDtoList(IEnumerable<AccessGroup> accessGroups) =>
accessGroups.Select(p => ToDto(p));

        public static IEnumerable<UserDto> ToDtoList(IEnumerable<User> accessGroups) =>
accessGroups.Select(p => MapToDto(p));



        #endregion
    }
}
