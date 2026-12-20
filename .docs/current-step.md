# Project 2 Part C: item 10, validation

Two steps: 10A attribute validation, 10B a manual check.

## Step 10A: attributes on the create DTOs

- **Goal:** bad POST/PUT bodies get an automatic 400, before your code runs.
- **Rules:**
  - `CreateWorkoutDto`: Name required, max 50. DurationMinutes 1 to 600. Notes max 500.
  - `CreateExerciseDto`: Name required, max 50. Sets 1-20, Reps 1-100, WeightKg 0-500.
- **Use:**
  - `[Required]`, `[MaxLength(...)]`, `[Range(min, max)]` on the record parameters.
  - `builder.Services.AddValidation();` in `WorkoutLog/Program.cs`.
- **Hints:**
  - Attributes go right before each parameter, inside the `( )`.
  - They need `using System.ComponentModel.DataAnnotations;`.

**Check:** tests are in `WorkoutLog.http` (expect 400 with an `errors` list).

## Step 10B (next): a manual check

- POST a workout with a `Date` in the future -> 400 ProblemDetails.
