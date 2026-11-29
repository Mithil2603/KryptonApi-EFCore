using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KryptonApi_EFCore.Data.Configurations;

public class SessionExerciseSwapDataModelConfiguration : IEntityTypeConfiguration<SessionExerciseSwapDataModel>
{
    public void Configure(EntityTypeBuilder<SessionExerciseSwapDataModel> builder)
    {
        builder.ToTable("SessionExerciseSwaps");
        builder.HasKey(s => s.Id);

        builder.HasOne<WorkoutSessionDataModel>()
            .WithMany()
            .HasForeignKey(s => s.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(s => s.OriginalExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ExerciseDataModel>()
            .WithMany()
            .HasForeignKey(s => s.NewExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.SessionId);
    }
}
