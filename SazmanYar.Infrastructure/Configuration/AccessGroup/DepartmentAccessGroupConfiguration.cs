using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.AccessGroup.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.AccessGroup
{
    public class DepartmentAccessGroupConfiguration : IEntityTypeConfiguration<DepartmentAccessGroup>
    {
        public void Configure(EntityTypeBuilder<DepartmentAccessGroup> builder)
        {
            builder.ToTable("DepartmentAccessGroup");
            builder.HasKey(x => x.Id);


            builder.HasOne(x => x.AccessGroup).WithMany(a => a.DepartmentAccessGroups)
                .HasForeignKey(x => x.AccessGroupId).OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(x => x.Department)
 .WithMany(d => d.DepartmentAccessGroups)
 .HasForeignKey(x => x.DepartmentId)
 .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
