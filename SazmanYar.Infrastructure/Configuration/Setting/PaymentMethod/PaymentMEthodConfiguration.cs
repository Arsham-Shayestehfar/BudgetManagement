using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Setting.Payment
{
    internal class PaymentMEthodConfiguration : IEntityTypeConfiguration<Domain.Entities.Setting.Payments.PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Setting.Payments.PaymentMethod> builder)
        {
            builder.ToTable("PaymentMethod");
            builder.HasKey(p => p.Id);

            builder.Property(d => d.Title).IsRequired();
        }
    }
}
