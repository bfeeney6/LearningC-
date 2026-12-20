# Project 2 Part C: item 10, validation

10A done. Now 10B, a manual check.

## Step 10B: no workouts in the future

- **Goal:** POST `/workouts` with a future `Date` -> 400 ProblemDetails.
  - A date of today or earlier still works (201).
- **Why manual:** no attribute says "not in the future".
- **Use:**
  - A guard clause at the top of the POST lambda (like 9C).
  - `DateTime.Today` = today's date at midnight.
  - `TypedResults.Problem(...)` with `statusCode:` and `detail:`.
- **Hints:**
  - Compare dates with `>`, just like numbers.
  - The return type needs `ProblemHttpResult` added inside `Results<...>`.

**Check:** tests are in `WorkoutLog.http` under `10B`.
- Future date -> 400, body shows your `detail` message.
- Today's date -> 201.

## Next: item 11, a service of your own

- A `StatsService` registered with DI, e.g. total minutes.
