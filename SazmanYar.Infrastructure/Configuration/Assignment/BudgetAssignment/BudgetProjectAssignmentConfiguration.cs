using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Assignment.ActionAssignment;
using SazmanYar.Domain.Entities.Assignment.BudgetAssignmnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Assignment.BudgetAssignment
{
    public class BudgetProjectAssignmentConfiguration : IEntityTypeConfiguration<BudgetActionAssignment>
    {
        public void Configure(EntityTypeBuilder<BudgetActionAssignment> builder)
        {

            builder.ToTable("BudgetActionAssignment");
            builder.HasKey(x => x.Id);


            builder.HasOne(p=>p.BudgetAction)
                .WithMany()
                .HasForeignKey(p=>p.BudgetActionId)
                 .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
