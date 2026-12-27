using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TFA.Identity.Entities;

namespace TFA.Identity.Database.Configurations;

public sealed class IdentityAccountConfiguration : IEntityTypeConfiguration<IdentityAccount>
{
    public void Configure(EntityTypeBuilder<IdentityAccount> builder)
    {
        builder.HasKey(account => account.AccountId);

        builder.Property(account => account.Email)
            .IsRequired()
            .HasMaxLength(320);

        builder.Property(account => account.NormalizedEmail)
            .IsRequired()
            .HasMaxLength(320);

        builder.Property(account => account.PasswordHash)
            .IsRequired();

        builder.HasIndex(account => account.NormalizedEmail)
            .IsUnique();
    }
}
