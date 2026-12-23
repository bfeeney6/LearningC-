# Project 2 Part D: item 13, logging

Item 12 done: failed saves return your own 409.

## Step 13A: log create and delete

- **File:** `WorkoutLog/WorkoutEndpoints.cs`
- **Goal:** the console shows a line when a workout is created or deleted.
  - Each line includes the workout's id.
- **Use (topic 74):**
  - `ILogger<Program>` as an extra lambda parameter, in POST and DELETE.
  - `LogInformation` with a message template.
- **Hints:**
  - Template = `{WorkoutId}` in the text, value passed after it. No `$`.
  - Log only **after** the save has worked.
  - In POST, the id is 0 until the save is done.

**Check:** send the two 13A requests at the end of `WorkoutLog.http`.
- POST: 201, and an `info:` line with the new id.
- DELETE (put that id in the URL): 204, and an `info:` line with the same id.

## Next: Step 13B

- `LogWarning` when a workout isn't found (404).
- `LogError` in the `DbUpdateException` catch, passing the exception.
