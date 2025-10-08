using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.AccessGroup
{
    public class AccessGroupConfiguration : IEntityTypeConfiguration<Domain.Entities.AccessGroup.CreateGroup.AccessGroup>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.AccessGroup.CreateGroup.AccessGroup> builder)
        {
            builder.ToTable("AccessGroup");
            builder.HasKey(x => x.Id);

            builder.Property(x=>x.Title).IsRequired();
            builder.Property(x=> x.Description).IsRequired();




            builder.HasMany(x => x.DepartmentAccessGroups)
                 .WithOne(d => d.AccessGroup)
                 .HasForeignKey(x => x.AccessGroupId)
                 .OnDelete(DeleteBehavior.NoAction);


            builder.HasMany(x => x.RequestTypeAccessGroups)
                 .WithOne(d => d.AccessGroup)
                 .HasForeignKey(x => x.AccessGroupId)
                 .OnDelete(DeleteBehavior.NoAction);


            builder.HasMany(x => x.CreditPlaceAccessGroups)
                 .WithOne(d => d.AccessGroup)
                 .HasForeignKey(x => x.AccessGroupId)
            .OnDelete(DeleteBehavior.NoAction);



            builder.HasMany(x => x.UserAccesGroup)
                .WithOne(ua => ua.AccessGroup)
                .HasForeignKey(x => x.AccessGroupId)
                .OnDelete(DeleteBehavior.NoAction);





        }
    }
}
