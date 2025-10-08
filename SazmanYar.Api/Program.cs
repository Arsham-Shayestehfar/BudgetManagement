using ApiProjs.Utilities;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SazmanYar.Api.Controllers;
using SazmanYar.Application.Contracts.Assignment.BudgetAssignment;
using SazmanYar.Application.Contracts.GroupAccess;
using SazmanYar.Application.Contracts.Payment;
using SazmanYar.Application.Contracts.Request.BudgetRequest;
using SazmanYar.Application.Contracts.Setting.Credit;
using SazmanYar.Application.Contracts.Setting.Department;
using SazmanYar.Application.Contracts.Setting.Payment;
using SazmanYar.Application.Contracts.Setting.Request;
using SazmanYar.Application.Contracts.Users;
using SazmanYar.Application.Services.Assignment;
using SazmanYar.Application.Services.GroupAccess;
using SazmanYar.Application.Services.Payment;
using SazmanYar.Application.Services.Request.BudgetRequest;
using SazmanYar.Application.Services.Setting.Credits;
using SazmanYar.Application.Services.Setting.Department;
using SazmanYar.Application.Services.Setting.Payment;
using SazmanYar.Application.Services.Setting.Request;
using SazmanYar.Application.Services.User;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Repository;
using SazmanYar.Domain.Repository.AccessGroup;
using SazmanYar.Domain.Repository.Assignment.BudgetActionAssignment;
using SazmanYar.Domain.Repository.Assignment.BudgetAssignment;
using SazmanYar.Domain.Repository.Payment;
using SazmanYar.Domain.Repository.Request.BudgetAction;
using SazmanYar.Domain.Repository.Request.BudgetRequest;
using SazmanYar.Domain.Repository.SeedWork;
using SazmanYar.Domain.Repository.Setting.Credits;
using SazmanYar.Domain.Repository.Setting.Departments;
using SazmanYar.Domain.Repository.Setting.Payments;
using SazmanYar.Domain.Repository.Setting.Requests;
using SazmanYar.Domain.Repository.User;
using SazmanYar.Infrastructure.Context;
using SazmanYar.Infrastructure.Repository;
using SazmanYar.Infrastructure.Repository.AccessGroup;
using SazmanYar.Infrastructure.Repository.Assignment;
using SazmanYar.Infrastructure.Repository.Payment;
using SazmanYar.Infrastructure.Repository.Request.BudgetAction;
using SazmanYar.Infrastructure.Repository.Request.BudgetRequest;
using SazmanYar.Infrastructure.Repository.Setting.Credit;
using SazmanYar.Infrastructure.Repository.Setting.Department;
using SazmanYar.Infrastructure.Repository.Setting.Payment;
using SazmanYar.Infrastructure.Repository.Setting.Request;
using SazmanYar.Infrastructure.Repository.User;
using SazmanYar.Infrastructure.UnitofWork;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region context 
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Local")));
#endregion




#region swagger 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments("SwaggerComment.xml");
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#endregion


#region dependency
//builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddTransient<ICreditPlaceService, CreditPlaceService>();
builder.Services.AddTransient<IDepartmentService, DepartmentService>();
builder.Services.AddTransient<IPaymentMethodService, PaymentMethodService>();
builder.Services.AddTransient<IRequestTypeService, RequestTypeService>();
builder.Services.AddTransient<ICreditPlaceRepository, CreditPlaceRepository>();
builder.Services.AddTransient<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddTransient<IPaymentMethodRepository, PaymentMethodRepository>();
builder.Services.AddTransient<IRequestTypeRepository, RequestTypeRepository>();
builder.Services.AddTransient<IUnitOfwork, UnitOfWork>();

builder.Services.AddTransient<IBudgetRequestRepository, BudgetRequestRepository>();
builder.Services.AddTransient<IBudgetRequestService, BudgetRequetService>();


builder.Services.AddTransient<IBudgetActionRepository, BudgetActionRepository>();

builder.Services.AddTransient<IBudgetAssignemtRepository, BudgetAssignemtRepository>();
builder.Services.AddTransient<IBudgetAssignmentService, BudgetAssignmentService>();
builder.Services.AddTransient<IBudgetActionAssignmentRepository, BudgetActionAssignmentRepository>();

builder.Services.AddTransient<IPaymentRepository, PaymentRepository>();
builder.Services.AddTransient<IPaymentService, PaymentService>();


builder.Services.AddTransient<IAccessGroupRepository, AccessGrouprepository>();
builder.Services.AddTransient<IAccessGroupService,GroupAccessService>();

builder.Services.AddTransient<ICreditPlaceAccessGroupRepository, CreditPlaceAccessGroupRepository>();
builder.Services.AddTransient<IDepartmentAccessGroupRepository, DepartmentAccessGroupRepository>();
builder.Services.AddTransient<IRequestTypeAccessGroupRepository, RequestTypeAccessGroupRepository>();

builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserService, UserService>();

builder.Services.AddTransient<IAccessControlRepository, ControlAccessGroupRepository>();








#endregion
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var cs = cfg.GetConnectionString("Local");
    return new SqlConnection(cs);
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(x =>
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            c.RoutePrefix = string.Empty; 
        });
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
