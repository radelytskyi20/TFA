using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TFA.Storage.Entities;

namespace TFA.Storage.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.HasKey(t => t.TopicId);

        builder.HasOne(t => t.Author)
            .WithMany(u => u.Topics)
            .HasForeignKey("UserId");

        builder.HasMany(t => t.Comments)
            .WithOne(c => c.Topic)
            .HasForeignKey("TopicId");
    }
}
