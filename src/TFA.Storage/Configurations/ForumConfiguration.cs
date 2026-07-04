using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TFA.Storage.Entities;

namespace TFA.Storage.Configurations;

public class ForumConfiguration : IEntityTypeConfiguration<Forum>
{
    public void Configure(EntityTypeBuilder<Forum> builder)
    {
        builder.HasKey(f => f.ForumId);

        builder.Property(f => f.Title)
            .IsRequired();

        builder.HasMany(f => f.Topics)
            .WithOne(t => t.Forum)
            .HasForeignKey("ForumId");
    }
}
