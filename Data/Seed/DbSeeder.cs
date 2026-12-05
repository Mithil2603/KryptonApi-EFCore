using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.Data.Seed;

public static class DbSeeder
{
    public static void SeedExercises(ApplicationDbContext context)
    {
        var now = DateTime.UtcNow;
        var existingNames = context.Exercises.Select(e => e.Name).ToHashSet();
        var added = false;

        void AddIfMissing(
            string name,
            CategoryEnum category,
            MuscleGroupEnum muscleGroup,
            EquipmentEnum equipment,
            TrackingTypeEnum trackingType,
            string description)
        {
            if (existingNames.Contains(name))
            {
                return;
            }

            context.Exercises.Add(new ExerciseDataModel
            {
                Name = name,
                Category = category,
                MuscleGroup = muscleGroup,
                Equipment = equipment,
                TrackingType = trackingType,
                Description = description,
                CreatedAt = now
            });

            added = true;
        }

        // Strength - bodyweight
        AddIfMissing("Push-up", CategoryEnum.Strength, MuscleGroupEnum.Chest, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Bodyweight chest press performed on the floor.");
        AddIfMissing("Pull-up", CategoryEnum.Strength, MuscleGroupEnum.Back, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Bodyweight back exercise performed on a bar.");
        AddIfMissing("Bodyweight Squat", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Bodyweight squat targeting the legs.");
        AddIfMissing("Walking Lunge", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Alternating forward lunge performed over distance or in place.");
        AddIfMissing("Glute Bridge", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Hip raise targeting the glutes and hamstrings, performed lying on the back.");
        AddIfMissing("Triceps Dip", CategoryEnum.Strength, MuscleGroupEnum.Arms, EquipmentEnum.Bodyweight, TrackingTypeEnum.Reps, "Bodyweight triceps press performed on a bench or bars.");
        AddIfMissing("Plank", CategoryEnum.Strength, MuscleGroupEnum.Core, EquipmentEnum.Bodyweight, TrackingTypeEnum.Time, "Isometric core hold in a straight-body position.");

        // Strength - barbell
        AddIfMissing("Barbell Bench Press", CategoryEnum.Strength, MuscleGroupEnum.Chest, EquipmentEnum.Barbell, TrackingTypeEnum.RepsAndWeight, "Barbell press performed lying on a bench.");
        AddIfMissing("Barbell Back Squat", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Barbell, TrackingTypeEnum.RepsAndWeight, "Barbell squat with the bar racked on the upper back.");
        AddIfMissing("Deadlift", CategoryEnum.Strength, MuscleGroupEnum.Back, EquipmentEnum.Barbell, TrackingTypeEnum.RepsAndWeight, "Barbell hip-hinge lift from the floor.");
        AddIfMissing("Barbell Overhead Press", CategoryEnum.Strength, MuscleGroupEnum.Shoulders, EquipmentEnum.Barbell, TrackingTypeEnum.RepsAndWeight, "Standing barbell press from the shoulders to overhead.");
        AddIfMissing("Bent-Over Barbell Row", CategoryEnum.Strength, MuscleGroupEnum.Back, EquipmentEnum.Barbell, TrackingTypeEnum.RepsAndWeight, "Hinged-over barbell row targeting the mid back.");

        // Strength - dumbbell
        AddIfMissing("Dumbbell Shoulder Press", CategoryEnum.Strength, MuscleGroupEnum.Shoulders, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Overhead press performed with dumbbells.");
        AddIfMissing("Dumbbell Bicep Curl", CategoryEnum.Strength, MuscleGroupEnum.Arms, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Curl targeting the biceps using dumbbells.");
        AddIfMissing("Dumbbell Bench Press", CategoryEnum.Strength, MuscleGroupEnum.Chest, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Chest press performed lying on a bench with dumbbells.");
        AddIfMissing("Dumbbell Row", CategoryEnum.Strength, MuscleGroupEnum.Back, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Single-arm dumbbell row targeting the back.");
        AddIfMissing("Goblet Squat", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Squat holding a single dumbbell at chest height.");
        AddIfMissing("Dumbbell Romanian Deadlift", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Dumbbell, TrackingTypeEnum.RepsAndWeight, "Hip-hinge movement targeting the hamstrings and glutes with dumbbells.");

        // Strength - machine
        AddIfMissing("Lat Pulldown", CategoryEnum.Strength, MuscleGroupEnum.Back, EquipmentEnum.Machine, TrackingTypeEnum.RepsAndWeight, "Cable machine pulldown targeting the lats.");
        AddIfMissing("Leg Press", CategoryEnum.Strength, MuscleGroupEnum.Legs, EquipmentEnum.Machine, TrackingTypeEnum.RepsAndWeight, "Machine press targeting the legs.");

        // Cardio
        AddIfMissing("Jumping Jacks", CategoryEnum.Cardio, MuscleGroupEnum.FullBody, EquipmentEnum.None, TrackingTypeEnum.Time, "Full-body cardio warm-up movement.");
        AddIfMissing("Mountain Climbers", CategoryEnum.Cardio, MuscleGroupEnum.Core, EquipmentEnum.Bodyweight, TrackingTypeEnum.Time, "Fast-paced cardio movement in a plank position.");
        AddIfMissing("Burpee", CategoryEnum.Cardio, MuscleGroupEnum.FullBody, EquipmentEnum.Bodyweight, TrackingTypeEnum.Time, "Full-body cardio movement combining a squat, plank and jump.");
        AddIfMissing("High Knees", CategoryEnum.Cardio, MuscleGroupEnum.FullBody, EquipmentEnum.None, TrackingTypeEnum.Time, "Running in place with high knee drive, used as a cardio interval.");

        // Flexibility
        AddIfMissing("Downward Dog Stretch", CategoryEnum.Flexibility, MuscleGroupEnum.FullBody, EquipmentEnum.None, TrackingTypeEnum.Time, "Full-body stretch targeting the shoulders, hamstrings and calves.");

        if (added)
        {
            context.SaveChanges();
        }
    }

    public static void SeedWorkouts(ApplicationDbContext context)
    {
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

            var orderIndex = 1;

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

        // Home · recovery day. Light cardio, a core hold and a full-body stretch.
        AddWorkoutIfMissing("Mobility & Core", "Home", 20,
            ("Jumping Jacks", 2, null, 30, 15),
            ("Mountain Climbers", 3, null, 30, 20),
            ("Plank", 3, null, 45, 30),
            ("Downward Dog Stretch", 2, null, 60, 15));
    }
}
