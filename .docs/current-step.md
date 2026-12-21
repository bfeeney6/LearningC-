# Project 2 Part D: item 12, global error handling

12A done: crashes return ProblemDetails.

**First:** delete the temporary `/crash` endpoint in `Program.cs`.
- Optional: comment out `UseExceptionHandler()` and run `/crash` to see the "before".

## Step 12B: catch `DbUpdateException` once

- **Goal:** if `SaveChangesAsync` fails in POST `/workouts`, return a Problem (409).
  - Not the generic 500 from the global handler.
- **Use (topic 73):**
  - `try { ... } catch (DbUpdateException) { ... }` around `SaveChangesAsync`.
  - `TypedResults.Problem(statusCode: 409, detail: "...")` in the `catch`.
- **Hints:**
  - `DbUpdateException` needs `using Microsoft.EntityFrameworkCore;`.
  - The return type already allows `ProblemHttpResult`.
  - **To test it**, the database won't fail on its own here, so fake it:
    - Inside the `try`, before `SaveChangesAsync`, add a temporary line:
      `throw new DbUpdateException("test");`
    - Delete that line once you've seen the 409.

**Check:** send a valid POST `/workouts` from `WorkoutLog.http`.
- With the fake throw: 409, body has your `detail`.
- Without it: 201 as before.

## Next: item 13, logging

- `ILogger<T>`: Information on create/delete, Warning on 404, Error in that `catch`.
