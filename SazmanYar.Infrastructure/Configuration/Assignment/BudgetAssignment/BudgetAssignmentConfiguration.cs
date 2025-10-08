using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Assignment.BudgetAssignment
{
    public class BudgetAssignmentConfiguration : IEntityTypeConfiguration<SazmanYar.Domain.Entities
        .Assignment.BudgetAssignmnet.BudgetAssignment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Assignment.BudgetAssignmnet.BudgetAssignment> builder)
        {
            builder.ToTable("BudgetAssignment");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).IsRequired();
            builder.Property(x=>x.Date).IsRequired();

            builder.HasOne(x => x.BudgetRequest).
                WithMany(br => br.budgetAssignments)
                .HasForeignKey(x => x.BudgetRequestId)
                .OnDelete(DeleteBehavior.Cascade);



            builder.HasMany(x=>x.BudgetActionAssignments)
                .WithOne(pa => pa.BudgetAssignment)
                .HasForeignKey(x=>x.BudgetAssignmentId)
                .OnDelete(DeleteBehavior.NoAction);

            //builder.Property(x => x.UserId).HasColumnType("uniqueidentifier").IsRequired(false);

            //builder.HasOne(x => x.User)
            //    .WithMany(x => x.BudgetAssignments)
            //    .HasForeignKey(x => x.UserId);

           
           
  
    

        }
    }
}
