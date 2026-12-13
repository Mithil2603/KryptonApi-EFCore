using System.Text.Json;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.Data.Seed;

public static class DbSeeder
{
    private sealed class MuscleSeedEntry
    {
        public string Muscle { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    private sealed class ExerciseSeedEntry
    {
        public string ExternalId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string MuscleGroup { get; set; } = string.Empty;
        public string Equipment { get; set; } = string.Empty;
        public string TrackingType { get; set; } = string.Empty;
        public string? Level { get; set; }
        public string? Force { get; set; }
        public string? Mechanic { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Instructions { get; set; } = [];
        public List<string> Images { get; set; } = [];
        public List<MuscleSeedEntry> Muscles { get; set; } = [];
    }

    private static TEnum? ParseNullable<TEnum>(string? value) where TEnum : struct, Enum =>
        string.IsNullOrEmpty(value) ? null : Enum.Parse<TEnum>(value);

    private const string FreeExerciseDbImageBaseUrl =
        "https://raw.githubusercontent.com/yuhonas/free-exercise-db/main/exercises/";

    // The full 876-exercise free-exercise-db open dataset (github.com/yuhonas/
    // free-exercise-db, public domain / unlicensed) - names, muscles (primary +
    // secondary), step-by-step instructions, demo images, level/force/mechanic
    // and equipment/category - generated into Data/Seed/exercises.seed.json.
    // A handful of common cardio/mobility moves not present in that dataset
    // (Jumping Jacks, Burpee, High Knees, Downward Dog Stretch, Glute Bridge,
    // Dumbbell Romanian Deadlift) are hand-written in the same file, flagged
    // with a "manual-" external id.
    //
    // Seeding upserts by Name: a brand-new exercise is inserted in full; one
    // that already exists (e.g. from an earlier, thinner seed pass) has its
    // ExternalId/Level/Force/Mechanic and child rows (muscles/instructions/
    // images) filled in rather than being duplicated or skipped outright, so
    // re-running this after the schema grew backfills existing data instead
    // of requiring a destructive wipe of the dev database.
    public static void SeedExercises(ApplicationDbContext context, string contentRootPath)
    {
        var seedPath = Path.Combine(contentRootPath, "Data", "Seed", "exercises.seed.json");
        if (!File.Exists(seedPath))
        {
            return;
        }

        var entries = JsonSerializer.Deserialize<List<ExerciseSeedEntry>>(
            File.ReadAllText(seedPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];

        var now = DateTime.UtcNow;
        var existingByName = context.Exercises.ToDictionary(e => e.Name);
        var toEnrich = new List<(ExerciseDataModel Exercise, ExerciseSeedEntry Entry)>();
        var changed = false;

        foreach (var entry in entries)
        {
            if (existingByName.TryGetValue(entry.Name, out var existing))
            {
                if (existing.ExternalId is not null)
                {
                    continue; // already fully enriched in an earlier run
                }

                existing.ExternalId = entry.ExternalId;
                existing.Level = ParseNullable<ExerciseLevelEnum>(entry.Level);
                existing.Force = ParseNullable<ForceEnum>(entry.Force);
                existing.Mechanic = ParseNullable<MechanicEnum>(entry.Mechanic);
                existing.UpdatedAt = now;
                toEnrich.Add((existing, entry));
                changed = true;
                continue;
            }

            var exercise = new ExerciseDataModel
            {
                Name = entry.Name,
                Category = Enum.Parse<CategoryEnum>(entry.Category),
                MuscleGroup = Enum.Parse<MuscleGroupEnum>(entry.MuscleGroup),
                Equipment = Enum.Parse<EquipmentEnum>(entry.Equipment),
                TrackingType = Enum.Parse<TrackingTypeEnum>(entry.TrackingType),
                ExternalId = entry.ExternalId,
                Level = ParseNullable<ExerciseLevelEnum>(entry.Level),
                Force = ParseNullable<ForceEnum>(entry.Force),
                Mechanic = ParseNullable<MechanicEnum>(entry.Mechanic),
                Description = entry.Description,
                CreatedAt = now
            };

            context.Exercises.Add(exercise);
            toEnrich.Add((exercise, entry));
            changed = true;
        }

        if (!changed)
        {
            return;
        }

        // Flush first so newly-added exercises get a real Id to hang child rows off.
        context.SaveChanges();

        foreach (var (exercise, entry) in toEnrich)
        {
            for (var i = 0; i < entry.Images.Count; i++)
            {
                context.ExerciseMedia.Add(new ExerciseMediaDataModel
                {
                    ExerciseId = exercise.Id,
                    Type = MediaTypeEnum.Image,
                    Url = FreeExerciseDbImageBaseUrl + entry.Images[i],
                    SortOrder = i,
                    SourceName = "free-exercise-db",
                    License = "Unlicense (public domain)"
                });
            }

            for (var i = 0; i < entry.Instructions.Count; i++)
            {
                context.ExerciseInstructions.Add(new ExerciseInstructionDataModel
                {
                    ExerciseId = exercise.Id,
                    StepNumber = i + 1,
                    Text = entry.Instructions[i]
                });
            }

            foreach (var muscle in entry.Muscles)
            {
                context.ExerciseMuscles.Add(new ExerciseMuscleDataModel
                {
                    ExerciseId = exercise.Id,
                    Muscle = Enum.Parse<MuscleEnum>(muscle.Muscle),
                    IsPrimary = muscle.IsPrimary
                });
            }
        }

        context.SaveChanges();
    }

    // One-time, idempotent fix for workouts seeded before the orderIndex bug
    // (exercises numbered from 1 instead of 0, showing as "2.", "3." ... in the
    // UI) was fixed below. Only touches a workout whose exercises still start
    // at 1, so it is a no-op once applied.
    private static void FixLegacyOrderIndexes(ApplicationDbContext context)
    {
        var byWorkout = context.WorkoutExercises
            .ToList()
            .GroupBy(we => we.WorkoutId);

        var changed = false;

        foreach (var group in byWorkout)
        {
            if (group.Min(we => we.OrderIndex) != 1)
            {
                continue;
            }

            foreach (var we in group.OrderBy(we => we.OrderIndex))
            {
                we.OrderIndex -= 1;
                changed = true;
            }
        }

        if (changed)
        {
            context.SaveChanges();
        }
    }

    // Workout programs are synced (not just inserted) by Name every run: a new
    // workout is created, an existing one has its Location/EstimatedMinutes and
    // full WorkoutExercises list replaced to match the definition below. This is
    // safe to re-run - WorkoutExercises has no dependents (SetLogs references
    // Exercise/Session directly, not WorkoutExercise), so replacing it never
    // touches logged history.
    public static void SeedWorkouts(ApplicationDbContext context)
    {
        FixLegacyOrderIndexes(context);

        var now = DateTime.UtcNow;

        var exercisesByName = context.Exercises.ToDictionary(e => e.Name);
        var existingWorkouts = context.Workouts.ToDictionary(w => w.Name);

        void SyncWorkout(
            string name,
            string location,
            int estimatedMinutes,
            params (string ExerciseName, int Sets, int? Reps, int? DurationSeconds, int RestSeconds)[] exercises)
        {
            WorkoutDataModel workout;

            if (existingWorkouts.TryGetValue(name, out var existing))
            {
                workout = existing;
                workout.Location = location;
                workout.EstimatedMinutes = estimatedMinutes;

                var oldExercises = context.WorkoutExercises.Where(we => we.WorkoutId == workout.Id);
                context.WorkoutExercises.RemoveRange(oldExercises);
            }
            else
            {
                workout = new WorkoutDataModel
                {
                    Name = name,
                    OwnerUserId = null,
                    Location = location,
                    EstimatedMinutes = estimatedMinutes,
                    CreatedAt = now
                };

                context.Workouts.Add(workout);
            }

            context.SaveChanges();

            var orderIndex = 0;

            foreach (var exercise in exercises)
            {
                context.WorkoutExercises.Add(new WorkoutExerciseDataModel
                {
                    WorkoutId = workout.Id,
                    ExerciseId = exercisesByName[exercise.ExerciseName].Id,
                    OrderIndex = orderIndex++,
                    Sets = exercise.Sets,
                    Reps = exercise.Reps,
                    DurationSeconds = exercise.DurationSeconds,
                    RestSeconds = exercise.RestSeconds,
                    CreatedAt = now
                });
            }

            context.SaveChanges();
        }

        // Home · beginner · no equipment. Warm-up, the fundamental bodyweight
        // patterns (push/squat/hinge/core) plus a back-extension finisher -
        // 6 moves, 2-3 sets of 10-15 reps or 30-45s holds, ~28 min including
        // transitions between sets.
        SyncWorkout("Full Body Beginner", "Home", 28,
            ("Jumping Jacks", 2, null, 30, 15),
            ("Push-up", 3, 10, null, 60),
            ("Bodyweight Squat", 3, 12, null, 60),
            ("Glute Bridge", 3, 15, null, 45),
            ("Plank", 3, null, 30, 45),
            ("Superman", 3, 12, null, 45));

        // Home · beginner · no equipment. A longer, strength-focused companion to
        // Full Body Beginner - 7 moves covering push/squat/lunge/hinge/pull/core,
        // no cardio, 3 sets each, ~32 min.
        SyncWorkout("Bodyweight Basics", "Home", 32,
            ("Push-up", 3, 10, null, 60),
            ("Bodyweight Squat", 3, 12, null, 60),
            ("Walking Lunge", 3, 12, null, 60),
            ("Glute Bridge", 3, 15, null, 45),
            ("Triceps Dip", 3, 10, null, 60),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 30, 45));

        // Home · no equipment. 6-move circuit, 3 rounds of 40s work / 20s rest -
        // the classic beginner HIIT structure, ~22 min of work plus transitions.
        SyncWorkout("Fat Burn HIIT", "Home", 22,
            ("Jumping Jacks", 3, null, 40, 20),
            ("Mountain Climbers", 3, null, 40, 20),
            ("Burpee", 3, null, 40, 20),
            ("High Knees", 3, null, 40, 20),
            ("Jump Squat", 3, null, 40, 20),
            ("Push-up", 3, null, 40, 20));

        // Home or gym · dumbbells only. Compound-first full-body strength
        // session - squat, hinge, press and pull patterns plus a core finisher,
        // 3-4 sets of 8-12 reps with 75-90s rest, ~45 min.
        SyncWorkout("Dumbbell Strength", "Home", 45,
            ("Goblet Squat", 4, 8, null, 90),
            ("Dumbbell Romanian Deadlift", 3, 10, null, 90),
            ("Dumbbell Bench Press", 3, 8, null, 90),
            ("Dumbbell Row", 3, 10, null, 75),
            ("Dumbbell Shoulder Press", 3, 10, null, 75),
            ("Renegade Row", 3, 10, null, 75),
            ("Dumbbell Bicep Curl", 3, 12, null, 60));

        // Gym · push/pull/legs split, push day. 5x5 compound press, then chest,
        // shoulder and triceps accessory work - 6 moves, ~42 min.
        SyncWorkout("Push Day", "Gym", 42,
            ("Barbell Overhead Press", 5, 5, null, 120),
            ("Barbell Bench Press", 4, 8, null, 90),
            ("Incline Dumbbell Bench Press", 3, 10, null, 90),
            ("Side Lateral Raise", 3, 12, null, 60),
            ("Triceps Dip", 3, 10, null, 75),
            ("Triceps Pushdown", 3, 12, null, 60));

        // Gym · push/pull/legs split, pull day. 5x5 vertical pull, then
        // horizontal row, lat and rear-delt isolation, and biceps - 6 moves,
        // ~42 min.
        SyncWorkout("Pull Day", "Gym", 42,
            ("Pull-up", 5, 5, null, 120),
            ("Bent-Over Barbell Row", 4, 8, null, 90),
            ("Lat Pulldown", 3, 10, null, 75),
            ("Seated Cable Row", 3, 10, null, 75),
            ("Face Pull", 3, 15, null, 60),
            ("Dumbbell Bicep Curl", 3, 12, null, 60));

        // Gym · push/pull/legs split, leg day. 5x5 squat, 3x5 deadlift, then
        // leg press, extension, curl and calf accessory work - 6 moves, ~42 min.
        SyncWorkout("Leg Day", "Gym", 42,
            ("Barbell Back Squat", 5, 5, null, 120),
            ("Deadlift", 3, 5, null, 120),
            ("Leg Press", 3, 12, null, 90),
            ("Leg Extension", 3, 12, null, 75),
            ("Leg Curl", 3, 12, null, 75),
            ("Standing Calf Raise", 3, 15, null, 60));

        // Gym · beginner · machines and light barbell work, 3x10-12 reps - an
        // easier on-ramp than the full PPL split, covering legs, back, chest,
        // shoulders and core - 6 moves, ~35 min.
        SyncWorkout("Gym Starter", "Gym", 35,
            ("Leg Press", 3, 12, null, 90),
            ("Lat Pulldown", 3, 10, null, 75),
            ("Barbell Bench Press", 3, 10, null, 90),
            ("Dumbbell Shoulder Press", 3, 10, null, 75),
            ("Seated Cable Row", 3, 10, null, 75),
            ("Plank", 3, null, 30, 45));

        // Gym · accessory/finisher day built around cable, dumbbell and barbell
        // isolation work - shoulders, rear delts, triceps and biceps - 6 moves,
        // ~30 min.
        SyncWorkout("Arms & Shoulders Finisher", "Gym", 30,
            ("Arnold Press", 3, 10, null, 75),
            ("Face Pull", 3, 15, null, 60),
            ("Dumbbell Rear Delt Raise", 3, 12, null, 60),
            ("Triceps Pushdown", 3, 12, null, 60),
            ("Barbell Curl", 3, 12, null, 60),
            ("Hammer Curls", 3, 12, null, 60));

        // Home · no equipment. Dedicated core session - flexion, rotation and
        // anti-extension work - 6 moves, 3 sets, ~22 min.
        SyncWorkout("Core Crusher", "Home", 22,
            ("Plank", 3, null, 45, 30),
            ("Sit-Up", 3, 15, null, 45),
            ("Russian Twist", 3, 20, null, 45),
            ("Crunches", 3, 15, null, 40),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Flutter Kicks", 3, null, 30, 40));

        // Home · recovery day. Light cardio, a core hold and a stretch sequence
        // for the hips, hamstrings, back and shoulders - 7 moves, ~24 min.
        SyncWorkout("Mobility & Core", "Home", 24,
            ("Jumping Jacks", 2, null, 30, 15),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 45, 30),
            ("Downward Dog Stretch", 2, null, 60, 15),
            ("Child's Pose", 2, null, 45, 10),
            ("Standing Hip Flexor Stretch", 2, null, 30, 10),
            ("Shoulder Stretch", 2, null, 30, 10));
    }
}
