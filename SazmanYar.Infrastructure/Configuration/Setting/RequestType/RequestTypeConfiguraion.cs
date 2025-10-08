using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Setting.Request
{
    internal class RequestTypeConfiguraion : IEntityTypeConfiguration<Domain.Entities.Setting.Requests.RequestType>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Setting.Requests.RequestType> builder)
        {
            builder.ToTable("Request");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Title).IsRequired();

            builder.HasMany(b => b.BudgetRequests)
              .WithOne(c => c.RequestType)
              .HasForeignKey(c => c.RequestTypeId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.RequestTypeAccessGroups).WithOne()
           .HasForeignKey(x => x.RequestTypeId).OnDelete(DeleteBehavior.NoAction);


   
        }
    }
}
