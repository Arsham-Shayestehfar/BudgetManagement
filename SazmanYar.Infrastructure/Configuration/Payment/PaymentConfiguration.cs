using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Payment
{
    public class PaymentConfiguration : IEntityTypeConfiguration<SazmanYar.Domain.Entities.Payment.Payment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Payment.Payment> builder)
        {
            builder.ToTable("BudgetPayment2222");
            builder.HasKey(x => x.Id);  
            

            builder.Property(x=>x.Title).IsRequired();
            builder.Property(x => x.DateTime).IsRequired();
            builder.Property(x => x.Price);



            builder.HasOne(x => x.BudgetAssignment)
                .WithMany(x=>x.Payments)
                .HasForeignKey(x => x.BudgetAssignmentId);


            builder.HasOne(x=>x.PaymentMethod)
                .WithMany(x=>x.Payments)
                .HasForeignKey(x=>x.PaymentMethodId);

            //builder.Property(x => x.UserId).HasColumnType("uniqueidentifier").IsRequired(false);

            //builder.HasOne(x=>x.User)
            //    .WithMany(x=>x.Payments)
            //    .HasForeignKey(x=>x.UserId);

        }
    }
}
