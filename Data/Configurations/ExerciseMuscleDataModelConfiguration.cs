using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class ExerciseMuscleDataModelConfiguration : IEntityTypeConfiguration<ExerciseMuscleDataModel>
{
    public void Configure(EntityTypeBuilder<ExerciseMuscleDataModel> builder)
    {
        builder.ToTable("ExerciseMuscles");
        builder.HasKey(em => em.Id);

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(em => em.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(em => new { em.ExerciseId, em.Muscle }).IsUnique();
    }
}
