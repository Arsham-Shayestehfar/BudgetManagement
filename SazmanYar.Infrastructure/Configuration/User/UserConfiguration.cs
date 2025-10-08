using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.User
{
    public class UserConfiguration : IEntityTypeConfiguration<Domain.Entities.User.User>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.User.User> builder)
        {
            builder.ToTable("User");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
           .ValueGeneratedNever();


            builder.HasMany(x => x.UserAccessGroups).WithOne(x=>x.User)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);

            // builder.HasMany(x => x.BudgetRequests).WithOne(x => x.User)
            // .HasForeignKey(x => x.UserId);

            // builder.HasMany(x => x.BudgetAssignments).WithOne(x => x.User)
            //.HasForeignKey(x => x.UserId);

            // builder.HasMany(x => x.Payments).WithOne(x => x.User)
            //.HasForeignKey(x => x.UserId);


        }
    }
}
