using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SazmanYar.Domain.Entities.AccessGroup.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SazmanYar.Infrastructure.Configuration.AccessGroup
{
    public class UserGroupAccessConfiguration : IEntityTypeConfiguration<UserAccessGroup>
    {
        public void Configure(EntityTypeBuilder<UserAccessGroup> builder)
        {
            builder.ToTable("UserAccessGroup");
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.User)
             .WithMany(u => u.UserAccessGroups)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.AccessGroup)
             .WithMany(g => g.UserAccesGroup )
             .HasForeignKey(x => x.AccessGroupId)
             .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
