using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class RefreshTokenDataModelConfiguration : IEntityTypeConfiguration<RefreshTokenDataModel>
{
    public void Configure(EntityTypeBuilder<RefreshTokenDataModel> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(rk => rk.Id);

        builder.HasOne<UserDataModel>().WithMany().HasForeignKey(rk => rk.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(rk => rk.UserId);

        builder.Property(rk => rk.TokenHash).HasMaxLength(64).IsRequired();
        builder.HasIndex(rk => rk.TokenHash).IsUnique();
    }
}