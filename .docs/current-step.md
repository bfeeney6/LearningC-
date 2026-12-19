# Project 2 Part C: item 7, Workout endpoints

## Step 7B check: run it

- Start the app in VS.
- Browse to `https://localhost:7014/workouts/1`.

**Check:** `404` (no workouts yet). Then `/workouts` still shows `[]`.

## Step 7C: POST /workouts

- **Goal:** create a workout from a `CreateWorkoutDto` and return 201.
- **Use:**
  - `CreateWorkoutDto dto` as a lambda parameter (lesson 58).
  - `new Workout { ... }` from the dto's values.
  - `Add` + `await SaveChangesAsync()` (65).
  - `TypedResults.Created($"/workouts/{id}", <aWorkoutDto>)` (60).
- **Hints:**
  - The `Id` only exists *after* `SaveChangesAsync`.
  - Return type: `Task<Created<WorkoutDto>>`.

**Check:** POST via `WorkoutLog.http`, then expect 201 + a Location header.
Then GET `/workouts` lists it.
