using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class ExerciseMediaDataModelConfiguration : IEntityTypeConfiguration<ExerciseMediaDataModel>
{
    public void Configure(EntityTypeBuilder<ExerciseMediaDataModel> builder)
    {
        builder.ToTable("ExerciseMedia");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Url).IsRequired().HasMaxLength(500);
        builder.Property(m => m.PosterUrl).HasMaxLength(500);
        builder.Property(m => m.SourceName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.SourceUrl).HasMaxLength(500);
        builder.Property(m => m.License).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Creator).HasMaxLength(150);
        builder.Property(m => m.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(m => m.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.ExerciseId, m.Type });
    }
}
