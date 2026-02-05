using ChatAppServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace ChatAppServer.Infrastructure.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.UserId);

            builder.HasData(
                new User
                {
                    UserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Password = "1",
                    UserName = "Dinh Quoc Huy",
                },
                new User
                {
                    UserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Password = "1",
                    UserName = "Vo Hoang Minh"
                },
                new User
                {
                    UserId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    Password = "1",
                    UserName = "Huynh Minh Khang"
                },
                new User
                {
                    UserId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                    Password = "1",
                    UserName = "Ta Minh Hoang"
                },
                new User
                {
                    UserId = Guid.Parse("dddddddd-dddd-eeee-dddd-dddddddddddd"),
                    Password = "1",
                    UserName = "Nam Dang"
                }
            );
        }
    }
}
