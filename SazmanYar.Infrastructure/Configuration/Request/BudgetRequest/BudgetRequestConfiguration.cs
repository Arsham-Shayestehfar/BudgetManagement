using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Request.BudgetRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Request.BudgetRequest
{
    public class BudgetRequestConfiguration : IEntityTypeConfiguration<SazmanYar.Domain.Entities.Request.BudgetRequest.BudgetRequest>
    {

        public void Configure(EntityTypeBuilder<Domain.Entities.Request.BudgetRequest.BudgetRequest> builder)
        {
            builder.ToTable("BudgetRequest");
            builder.HasKey(r=> r.Id);   
            builder.Property(r=> r.Title).IsRequired();
            builder.Property(r => r.Year).IsRequired();
            builder.Property(r => r.DateTime).IsRequired();

            builder.HasOne(r => r.CreditPlace)
                .WithMany(c =>c.BudgetRequests)
                .HasForeignKey(r => r.CreditPlaceId).
                OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Department)
               .WithMany(c => c.BudgetRequests)
               .HasForeignKey(r => r.DepartmentId).
               OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.RequestType)
               .WithMany(c => c.BudgetRequests)
               .HasForeignKey(r => r.RequestTypeId).
               OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(x => x.BudgetActions)
                .WithOne()
                .HasForeignKey(x=>x.BudgetRequestId)
                .OnDelete(DeleteBehavior.Restrict);


            //builder.Property(x => x.UserId).HasColumnType("uniqueidentifier").IsRequired(false);


            //builder.HasOne(x => x.User)
            //    .WithMany(x => x.BudgetRequests)
            //    .HasForeignKey(x => x.UserId);

        }
    }
}
