# Project 2 Part C: endpoints

## Step 6A: DTOs for Workout

- **Goal:** classes the API sends and receives instead of entities.
- **Use:** records (lesson 70). Put them in a `Dtos/` folder.
  - `WorkoutDto`: what GET returns (Id, Date, Name, DurationMinutes, Notes).
  - `CreateWorkoutDto`: what POST receives (no Id, as the database makes it).
- **Hints:**
  - A positional record fits on one line.
  - Leave out `Exercises` for now.

**Check:** builds with no errors.

## Step 6B (next): DTOs for Exercise

- Same idea: `ExerciseDto` and `CreateExerciseDto`.
- Think: does the create DTO need `WorkoutId`? (It'll come from the URL.)
