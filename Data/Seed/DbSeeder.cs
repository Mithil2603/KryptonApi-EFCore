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

    public static void SeedWorkouts(ApplicationDbContext context)
    {
        FixLegacyOrderIndexes(context);

        var now = DateTime.UtcNow;

        var exercisesByName = context.Exercises.ToDictionary(e => e.Name);
        var existingWorkoutNames = context.Workouts.Select(w => w.Name).ToHashSet();

        void AddWorkoutIfMissing(
            string name,
            string location,
            int estimatedMinutes,
            params (string ExerciseName, int Sets, int? Reps, int? DurationSeconds, int RestSeconds)[] exercises)
        {
            if (existingWorkoutNames.Contains(name))
            {
                return;
            }

            var workout = new WorkoutDataModel
            {
                Name = name,
                OwnerUserId = null,
                Location = location,
                EstimatedMinutes = estimatedMinutes,
                CreatedAt = now
            };

            context.Workouts.Add(workout);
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

        // Home · beginner · no equipment. Warm-up + the six fundamental bodyweight
        // patterns, in line with common 3-session-a-week beginner templates
        // (2-3 sets, 8-15 reps or 20-45s holds).
        AddWorkoutIfMissing("Full Body Beginner", "Home", 25,
            ("Jumping Jacks", 3, null, 30, 15),
            ("Push-up", 3, 10, null, 60),
            ("Bodyweight Squat", 3, 12, null, 60),
            ("Plank", 3, null, 30, 45),
            ("Glute Bridge", 3, 15, null, 45));

        // Home · beginner · no equipment. Pure strength fundamentals, no cardio -
        // a shorter companion to Full Body Beginner for new lifters.
        AddWorkoutIfMissing("Bodyweight Basics", "Home", 25,
            ("Push-up", 3, 10, null, 60),
            ("Bodyweight Squat", 3, 12, null, 60),
            ("Glute Bridge", 3, 15, null, 45),
            ("Plank", 3, null, 30, 45));

        // Home · no equipment. Classic 40s-work / 20s-rest interval structure used
        // by most beginner HIIT circuits, cycling four full-body cardio moves.
        AddWorkoutIfMissing("Fat Burn HIIT", "Home", 20,
            ("Jumping Jacks", 3, null, 40, 20),
            ("Mountain Climbers", 3, null, 40, 20),
            ("Burpee", 3, null, 40, 20),
            ("High Knees", 3, null, 40, 20));

        // Home or gym · dumbbells only. Compound-first full-body strength session,
        // 3-4 sets of 6-12 reps with 75-90s rest between sets.
        AddWorkoutIfMissing("Dumbbell Strength", "Home", 40,
            ("Goblet Squat", 4, 8, null, 90),
            ("Dumbbell Romanian Deadlift", 3, 10, null, 90),
            ("Dumbbell Bench Press", 3, 8, null, 90),
            ("Dumbbell Row", 3, 10, null, 75),
            ("Dumbbell Shoulder Press", 3, 10, null, 75),
            ("Dumbbell Bicep Curl", 3, 12, null, 60));

        // Gym · push/pull/legs split, push day. 5x5 compound press plus
        // chest and triceps accessory work, 90-120s rest.
        AddWorkoutIfMissing("Push Day", "Gym", 35,
            ("Barbell Overhead Press", 5, 5, null, 120),
            ("Dumbbell Bench Press", 3, 8, null, 90),
            ("Triceps Dip", 3, 8, null, 75));

        // Gym · push/pull/legs split, pull day. 5x5 vertical pull plus
        // horizontal row and biceps accessory work.
        AddWorkoutIfMissing("Pull Day", "Gym", 35,
            ("Pull-up", 5, 5, null, 120),
            ("Bent-Over Barbell Row", 3, 8, null, 90),
            ("Lat Pulldown", 3, 10, null, 75),
            ("Dumbbell Bicep Curl", 3, 12, null, 60));

        // Gym · push/pull/legs split, leg day. 5x5 squat, 3x5 deadlift,
        // 3x12 leg press - matching standard beginner PPL leg-day volume.
        AddWorkoutIfMissing("Leg Day", "Gym", 40,
            ("Barbell Back Squat", 5, 5, null, 120),
            ("Deadlift", 3, 5, null, 120),
            ("Leg Press", 3, 12, null, 90));

        // Gym · beginner · machines and light barbell work, 3x10-12 reps -
        // an easier on-ramp than the full PPL split.
        AddWorkoutIfMissing("Gym Starter", "Gym", 35,
            ("Leg Press", 3, 12, null, 90),
            ("Lat Pulldown", 3, 10, null, 75),
            ("Barbell Bench Press", 3, 10, null, 90),
            ("Dumbbell Shoulder Press", 3, 10, null, 75),
            ("Plank", 3, null, 30, 45));

        // Gym · accessory/finisher day built around the cable and dumbbell
        // isolation work in the wider library - shoulders, arms and rear delts.
        AddWorkoutIfMissing("Arms & Shoulders Finisher", "Gym", 30,
            ("Arnold Press", 3, 10, null, 75),
            ("Face Pull", 3, 15, null, 60),
            ("Dumbbell Rear Delt Raise", 3, 12, null, 60),
            ("Triceps Pushdown", 3, 12, null, 60),
            ("Hammer Curls", 3, 12, null, 60));

        // Home · recovery day. Light cardio, a core hold and a short stretch
        // sequence for the hips, hamstrings and shoulders.
        AddWorkoutIfMissing("Mobility & Core", "Home", 20,
            ("Jumping Jacks", 2, null, 30, 15),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 45, 30),
            ("Downward Dog Stretch", 2, null, 60, 15),
            ("Standing Hip Flexor Stretch", 2, null, 30, 10),
            ("Shoulder Stretch", 2, null, 30, 10));
    }
}
