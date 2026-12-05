using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class ExerciseInstructionDataModelConfiguration : IEntityTypeConfiguration<ExerciseInstructionDataModel>
{
    public void Configure(EntityTypeBuilder<ExerciseInstructionDataModel> builder)
    {
        builder.ToTable("ExerciseInstructions");
        builder.HasKey(ei => ei.Id);

        builder.Property(ei => ei.Text).IsRequired().HasMaxLength(1000);

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(ei => ei.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ei => ei.ExerciseId);
    }
}
