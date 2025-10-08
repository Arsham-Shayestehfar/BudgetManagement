using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.Setting.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.Setting.Department
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<SazmanYar.Domain.Entities.Setting.Departments.Department>
    {
      

        public void Configure(EntityTypeBuilder<SazmanYar.Domain.Entities.Setting.Departments.Department> builder)
        {
            builder.ToTable("Department");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Title).IsRequired();

            builder.HasMany(x => x.DepartmentAccessGroups).WithOne()
                .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.NoAction);



        }
    }
}
