using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Request.BudgetAction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Request.BudgetAction
{
    public class BudgetActionConfiguration : IEntityTypeConfiguration<SazmanYar.Domain.Entities.Request.BudgetAction.BudgetAction>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Request.BudgetAction.BudgetAction> builder)
        {
            builder.ToTable("BudgetActions");
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.Title).IsRequired();
          


            builder.HasOne(ba => ba.BudgetRequest)
                .WithMany(br => br.BudgetActions)
                .HasForeignKey(ba => ba.BudgetRequestId)
                .OnDelete(DeleteBehavior.Restrict); 

            


        }
    }
}
