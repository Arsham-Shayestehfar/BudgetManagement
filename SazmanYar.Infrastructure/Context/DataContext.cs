using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SazmanYar.Domain.Entities.AccessGroup.CreateGroup;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using SazmanYar.Domain.Entities.AccessGroup.User;
using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using SazmanYar.Domain.Entities.Payment;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using SazmanYar.Domain.Entities.Setting.Credits;
using SazmanYar.Domain.Entities.Setting.Departments;
using SazmanYar.Domain.Entities.Setting.Payments;
using SazmanYar.Domain.Entities.Setting.Requests;
using SazmanYar.Domain.Entities.User;
using SazmanYar.Infrastructure.Configuration.AccessGroup;
using SazmanYar.Infrastructure.Configuration.Assignment.BudgetAssignment;
using SazmanYar.Infrastructure.Configuration.Payment;
using SazmanYar.Infrastructure.Configuration.Request.BudgetAction;
using SazmanYar.Infrastructure.Configuration.Request.BudgetRequest;
using SazmanYar.Infrastructure.Configuration.Setting.Credits;
using SazmanYar.Infrastructure.Configuration.Setting.Department;
using SazmanYar.Infrastructure.Configuration.Setting.Payment;
using SazmanYar.Infrastructure.Configuration.Setting.Request;
using SazmanYar.Infrastructure.Configuration.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using RequestType = SazmanYar.Domain.Entities.Setting.Requests.RequestType;

namespace SazmanYar.Infrastructure.Context
{
    public class DataContext : DbContext
    {
        #region Setting DbSets 
        public DbSet<CreditPlace> CreditPlaces { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<PaymentMethod> PaymentsMethod { get; set; }
        public DbSet<RequestType> RequestsType { get; set; }
        #endregion


        #region Request DbSets 

        public DbSet<BudgetAction> BudgetActions { get; set; }

        public DbSet<BudgetRequest> BudgetRequests { get; set; }

        #endregion

        #region Assignment DbSets 
        public DbSet<BudgetAssignment> BudgetAssignments { get; set; }
        public DbSet<BudgetActionAssignment> BudgetActionAssignments { get; set; }
        #endregion

        #region Payment DbSets 
        public DbSet<Payment> Payments { get; set; }
        #endregion


        #region AccessGroup DbSets 
        public DbSet<AccessGroup> AccessGroups { get; set; }
        public DbSet<DepartmentAccessGroup> departmentAccessGroups { get; set; }
        public DbSet<RequestTypeAccessGroup> RequestTypeAccessGroups { get; set; }
        public DbSet<UserAccessGroup> UserAccessGroups { get; set; }
        public DbSet<CreditPlaceAccessGroup> CreditPlaceAccessGroups { get; set; }



        #endregion

        #region user DbSets

        public DbSet<User> Users { get; set; }
        #endregion
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Setting config
            modelBuilder.ApplyConfiguration(new CreditPlaceConfiguration());
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentMEthodConfiguration());
            modelBuilder.ApplyConfiguration(new RequestTypeConfiguraion());
            #endregion

            #region Requests config
            modelBuilder.ApplyConfiguration(new BudgetRequestConfiguration());
            modelBuilder.ApplyConfiguration(new BudgetActionConfiguration());

            #endregion

            #region Assignment config
            modelBuilder.ApplyConfiguration(new BudgetAssignmentConfiguration());
            #endregion


            #region Payment config
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            #endregion


            #region AccessGroup config
            modelBuilder.ApplyConfiguration(new AccessGroupConfiguration());
            modelBuilder.ApplyConfiguration(new DepartmentAccessGroupConfiguration());
            modelBuilder.ApplyConfiguration(new CreditPlaceAccessGroupConfiguration());
            modelBuilder.ApplyConfiguration(new RequestTypeAccessGroupConfiguration());
            modelBuilder.ApplyConfiguration(new UserGroupAccessConfiguration());

            #endregion

            #region user config  
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            #endregion


        }
    }
}
