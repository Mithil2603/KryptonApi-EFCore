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
    //
    // Every exercise below carries an explicit per-set DurationSeconds - even
    // rep-based lifts get a realistic work-time estimate, not just time-based
    // moves like planks or HIIT intervals - so a guided session can run the
    // whole workout as a single auto-advancing timer (work -> rest -> next
    // exercise -> ...) the same way a follow-along video would, with nothing
    // left for the client to estimate. EstimatedMinutes is derived from that
    // same data (sum of sets * (work + rest)) instead of being hand-typed, so
    // the number shown before starting always matches how long the guided
    // timer actually runs.
    public static void SeedWorkouts(ApplicationDbContext context)
    {
        FixLegacyOrderIndexes(context);

        var now = DateTime.UtcNow;

        var exercisesByName = context.Exercises.ToDictionary(e => e.Name);
        var existingWorkouts = context.Workouts.ToDictionary(w => w.Name);

        void SyncWorkout(
            string name,
            string location,
            params (string ExerciseName, int Sets, int? Reps, int DurationSeconds, int RestSeconds)[] exercises)
        {
            var totalSeconds = exercises.Sum(e => (double)e.Sets * (e.DurationSeconds + e.RestSeconds));
            var estimatedMinutes = (int)Math.Round(totalSeconds / 60.0, MidpointRounding.AwayFromZero);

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
        // patterns (push/squat/hinge/core) plus a back-extension finisher.
        SyncWorkout("Full Body Beginner", "Home",
            ("Jumping Jacks", 2, null, 30, 15),
            ("Push-up", 3, 10, 30, 60),
            ("Bodyweight Squat", 3, 12, 40, 60),
            ("Glute Bridge", 3, 15, 35, 45),
            ("Plank", 3, null, 30, 45),
            ("Superman", 3, 12, 35, 45));

        // Home · beginner · no equipment. A longer, strength-focused companion
        // to Full Body Beginner - push/squat/lunge/hinge/triceps/core, no
        // cardio, so it reads as a distinct session rather than a rehash.
        SyncWorkout("Bodyweight Basics", "Home",
            ("Push-up", 3, 10, 30, 60),
            ("Bodyweight Squat", 3, 12, 40, 60),
            ("Walking Lunge", 3, 12, 45, 60),
            ("Glute Bridge", 3, 15, 35, 45),
            ("Triceps Dip", 3, 10, 30, 60),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 30, 45));

        // Home · no equipment. 6-move circuit, 4 rounds of 40s work / 20s rest -
        // the classic HIIT interval structure, timed down to the second.
        SyncWorkout("Fat Burn HIIT", "Home",
            ("Jumping Jacks", 4, null, 40, 20),
            ("Mountain Climbers", 4, null, 40, 20),
            ("Burpee", 4, null, 40, 20),
            ("High Knees", 4, null, 40, 20),
            ("Jump Squat", 4, null, 40, 20),
            ("Push-up", 4, null, 40, 20));

        // Home or gym · dumbbells only. Compound-first full-body strength
        // session - squat, hinge, press and pull patterns plus a core-stable
        // row and a biceps finisher.
        SyncWorkout("Dumbbell Strength", "Home",
            ("Goblet Squat", 4, 8, 40, 90),
            ("Dumbbell Romanian Deadlift", 3, 10, 45, 90),
            ("Dumbbell Bench Press", 3, 8, 35, 90),
            ("Dumbbell Row", 3, 10, 40, 75),
            ("Dumbbell Shoulder Press", 3, 10, 40, 75),
            ("Renegade Row", 3, 10, 45, 75),
            ("Dumbbell Bicep Curl", 3, 12, 40, 60));

        // Gym · push/pull/legs split, push day. Light cardio warm-up, then the
        // 5x5 compound press before chest, shoulder and triceps accessory work -
        // heaviest, most technical lift first while fresh.
        SyncWorkout("Push Day", "Gym",
            ("Jumping Jacks", 1, null, 45, 15),
            ("Barbell Overhead Press", 5, 5, 30, 120),
            ("Barbell Bench Press", 4, 8, 35, 90),
            ("Incline Dumbbell Bench Press", 3, 10, 40, 90),
            ("Side Lateral Raise", 3, 12, 35, 60),
            ("Triceps Dip", 3, 10, 30, 75),
            ("Triceps Pushdown", 3, 12, 35, 60));

        // Gym · push/pull/legs split, pull day. Warm-up, then 5x5 vertical pull
        // before horizontal row, lat/rear-delt isolation and biceps.
        SyncWorkout("Pull Day", "Gym",
            ("Jumping Jacks", 1, null, 45, 15),
            ("Pull-up", 5, 5, 25, 120),
            ("Bent-Over Barbell Row", 4, 8, 35, 90),
            ("Lat Pulldown", 3, 10, 40, 75),
            ("Seated Cable Row", 3, 10, 40, 75),
            ("Face Pull", 3, 15, 35, 60),
            ("Dumbbell Bicep Curl", 3, 12, 40, 60));

        // Gym · push/pull/legs split, leg day. Warm-up, then 5x5 squat and 3x5
        // deadlift before leg press, extension, curl and calf accessory work.
        SyncWorkout("Leg Day", "Gym",
            ("Jumping Jacks", 1, null, 45, 15),
            ("Barbell Back Squat", 5, 5, 30, 120),
            ("Deadlift", 3, 5, 35, 120),
            ("Leg Press", 3, 12, 40, 90),
            ("Leg Extension", 3, 12, 35, 75),
            ("Leg Curl", 3, 12, 35, 75),
            ("Standing Calf Raise", 3, 15, 35, 60));

        // Gym · beginner · machines and light barbell work - an easier on-ramp
        // than the full PPL split, covering legs, back, chest, shoulders and
        // a core finisher.
        SyncWorkout("Gym Starter", "Gym",
            ("Leg Press", 3, 12, 40, 90),
            ("Lat Pulldown", 3, 10, 40, 75),
            ("Barbell Bench Press", 3, 10, 35, 90),
            ("Dumbbell Shoulder Press", 3, 10, 40, 75),
            ("Seated Cable Row", 3, 10, 40, 75),
            ("Plank", 3, null, 30, 45));

        // Gym · accessory/finisher day built around cable, dumbbell and barbell
        // isolation work - shoulders, rear delts, triceps and biceps.
        SyncWorkout("Arms & Shoulders Finisher", "Gym",
            ("Arnold Press", 3, 10, 40, 75),
            ("Face Pull", 3, 15, 35, 60),
            ("Dumbbell Rear Delt Raise", 3, 12, 35, 60),
            ("Triceps Pushdown", 3, 12, 35, 60),
            ("Barbell Curl", 3, 12, 40, 60),
            ("Hammer Curls", 3, 12, 40, 60));

        // Home · no equipment. Dedicated core session - flexion, rotation and
        // anti-extension work.
        SyncWorkout("Core Crusher", "Home",
            ("Plank", 3, null, 45, 30),
            ("Sit-Up", 3, 15, 40, 45),
            ("Russian Twist", 3, 20, 40, 45),
            ("Crunches", 3, 15, 35, 40),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Flutter Kicks", 3, null, 30, 40));

        // Home · recovery day. Light cardio, a core hold and a stretch sequence
        // for the hips, hamstrings, back and shoulders.
        SyncWorkout("Mobility & Core", "Home",
            ("Jumping Jacks", 2, null, 30, 15),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 45, 30),
            ("Downward Dog Stretch", 3, null, 60, 15),
            ("Child's Pose", 3, null, 45, 10),
            ("Standing Hip Flexor Stretch", 2, null, 30, 10),
            ("Shoulder Stretch", 2, null, 30, 10));
    }
}
