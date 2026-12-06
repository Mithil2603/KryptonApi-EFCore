using KryptonApi_EFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace KryptonApi_EFCore.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    public DbSet<RefreshTokenDataModel> RefreshTokens => Set<RefreshTokenDataModel>();

    public DbSet<UserDataModel> Users => Set<UserDataModel>();

    public DbSet<ExerciseDataModel> Exercises => Set<ExerciseDataModel>();

    public DbSet<ExerciseMuscleDataModel> ExerciseMuscles => Set<ExerciseMuscleDataModel>();

    public DbSet<ExerciseInstructionDataModel> ExerciseInstructions => Set<ExerciseInstructionDataModel>();

    public DbSet<ExerciseMediaDataModel> ExerciseMedia => Set<ExerciseMediaDataModel>();

    public DbSet<WorkoutDataModel> Workouts => Set<WorkoutDataModel>();

    public DbSet<WorkoutExerciseDataModel> WorkoutExercises => Set<WorkoutExerciseDataModel>();

    public DbSet<WorkoutSessionDataModel> WorkoutSessions => Set<WorkoutSessionDataModel>();

    public DbSet<SetLogDataModel> SetLogs => Set<SetLogDataModel>();

    public DbSet<SessionExerciseSwapDataModel> SessionExerciseSwaps => Set<SessionExerciseSwapDataModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}