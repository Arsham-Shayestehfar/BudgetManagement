using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Setting.Credits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Setting.Credits
{
    internal class CreditPlaceConfiguration : IEntityTypeConfiguration<CreditPlace>
    {
        public void Configure(EntityTypeBuilder<CreditPlace> builder)
        {
            builder.ToTable("CreditPlace");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).IsRequired();

            builder.HasMany(b=>b.BudgetRequests)
                .WithOne(c => c.CreditPlace)
                .HasForeignKey(c => c.CreditPlaceId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(x => x.CreditPlaceAccessGroups)
                .WithOne()
                .HasForeignKey(x => x.CreditPlaceId);


            builder.HasMany(x => x.CreditPlaceAccessGroups)
            .WithOne(cpag => cpag.CreditPlace)
            .HasForeignKey(cpag => cpag.CreditPlaceId)
            .OnDelete(DeleteBehavior.NoAction); 


        }
    }
}
