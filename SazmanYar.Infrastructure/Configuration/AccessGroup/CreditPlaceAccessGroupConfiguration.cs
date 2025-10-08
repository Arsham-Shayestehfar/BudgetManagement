using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.AccessGroup.CreditPlace;
using SazmanYar.Infrastructure.Configuration.Setting.Credits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.AccessGroup
{
    public class CreditPlaceAccessGroupConfiguration : IEntityTypeConfiguration<CreditPlaceAccessGroup>
    {
        public void Configure(EntityTypeBuilder<CreditPlaceAccessGroup> builder)
        {
            
            builder.ToTable("CreditPlaceAccessGroup");
            builder.HasKey(x => x.Id);

            builder.HasOne(x=>x.AccessGroup).WithMany(a => a.CreditPlaceAccessGroups)
                .HasForeignKey(x=>x.AccessGroupId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.CreditPlace)
    .WithMany(c => c.CreditPlaceAccessGroups)
    .HasForeignKey(x => x.CreditPlaceId)
    .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
