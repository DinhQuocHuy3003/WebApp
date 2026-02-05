using ChatAppServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatAppServer.Infrastructure.Configurations
{
    public class UserConservationConfig : IEntityTypeConfiguration<UserConversation>
    {
        public void Configure(EntityTypeBuilder<UserConversation> builder)
        {
            builder.HasKey(x => x.UserConversationId);
            builder.HasOne(x => x.User).WithMany(x => x.UserConversations).HasForeignKey(x => x.UserId);
            builder.HasOne(x => x.Conversation).WithMany(x => x.UserConversations).HasForeignKey(x => x.ConversationId);
        }
    }
}
