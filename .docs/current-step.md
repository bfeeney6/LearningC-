# Project 2 Part C: item 8, Exercise endpoints

## Step 8B: POST /workouts/{workoutId}/exercises

- **Goal:** add an exercise to a workout; 201, or 404 if the workout doesn't exist.
- **Use:**
  - `int workoutId` from the route, plus `CreateExerciseDto dto` from the body.
  - The parent check, like 8A.
  - Build an `Exercise`, with `WorkoutId = workoutId` (from the route, not the dto).
  - `Add` + `SaveChangesAsync`, then map to `ExerciseDto`.
  - `TypedResults.Created(<url>, <dto>)`.
- **Hints:**
  - `Exercise` has no constructor: use an object initializer `{ ... }`.
  - URL: `$"/workouts/{workoutId}/exercises/{<newId>}"`.
  - Return type: `Task<Results<Created<ExerciseDto>, NotFound>>`.

**Check:** I'll add the tests to `WorkoutLog.http`.

## Step 8C (next): DELETE /workouts/{workoutId}/exercises/{id}

- 404 if the exercise is missing *or* belongs to a different workout.
