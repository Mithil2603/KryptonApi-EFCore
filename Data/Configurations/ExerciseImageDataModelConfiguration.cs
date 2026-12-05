using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class ExerciseImageDataModelConfiguration : IEntityTypeConfiguration<ExerciseImageDataModel>
{
    public void Configure(EntityTypeBuilder<ExerciseImageDataModel> builder)
    {
        builder.ToTable("ExerciseImages");
        builder.HasKey(ei => ei.Id);

        builder.Property(ei => ei.RelativePath).IsRequired().HasMaxLength(300);

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(ei => ei.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ei => ei.ExerciseId);
    }
}
