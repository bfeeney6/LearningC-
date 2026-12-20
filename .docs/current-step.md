# Project 2 Part D: item 12, global error handling

Item 11 done. Two steps: 12A the global handler, 12B one `try/catch`.

## Step 12A: crashes return ProblemDetails

- **Goal:** any unhandled exception -> 500 with a ProblemDetails JSON body.
  - Not an HTML error page, not a stack trace.
- **Use (topic 73):**
  - `AddProblemDetails()` on `builder.Services`.
  - `UseExceptionHandler()` on `app`.
  - A **temporary** `app.MapGet("/crash", ...)` in `Program.cs` that throws.
- **Hints:**
  - `UseExceptionHandler` goes early, before the `Map...` lines.
  - Run `/crash` **before** adding the handler first: see the difference.
  - Delete `/crash` once it works.

**Check:** the `12A` test in `WorkoutLog.http`.
- 500, body has `"title"` and `"status": 500`.

## Step 12B (next): catch `DbUpdateException` once

- Wrap one `SaveChangesAsync` in `try/catch`, return a Problem instead of crashing.
