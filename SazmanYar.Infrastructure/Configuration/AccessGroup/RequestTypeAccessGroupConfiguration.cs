using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.AccessGroup.RequestType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.AccessGroup
{
    public class RequestTypeAccessGroupConfiguration : IEntityTypeConfiguration<RequestTypeAccessGroup>
    {
        public void Configure(EntityTypeBuilder<RequestTypeAccessGroup> builder)
        {
            builder.ToTable("RequestTypeAccessGroup");
            builder.HasKey(t => t.Id);


            builder.HasOne(x => x.AccessGroup).WithMany(a => a.RequestTypeAccessGroups)
             .HasForeignKey(x => x.AccessGroupId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.RequestType)
.WithMany(r => r.RequestTypeAccessGroups)
.HasForeignKey(x => x.RequestTypeId)
.OnDelete(DeleteBehavior.NoAction);
        }
    }
}
