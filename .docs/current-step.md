# Project 2 Part D: item 14, Swagger

Item 13 done: info, warning and error logs all work.

## Step 14A: turn on the Swagger page

- **Files:** `WorkoutLog/WorkoutLog.csproj` (by command), `WorkoutLog/Program.cs`
- **Goal:** `/swagger` shows a page listing all your endpoints.
- **Use (topic 76):**
  - Package `Swashbuckle.AspNetCore.SwaggerUI`, version 10.3.1.
  - `app.UseSwaggerUI(...)` with `SwaggerEndpoint(url, name)`.
- **Hints:**
  - Install: `dotnet add WorkoutLog package <PackageName> --version <Version>`
  - `MapOpenApi()` already makes the JSON at `/openapi/v1.json`. Swagger reads that.
  - Development only, so which `if` does it go in?
  - Stuck? You did the same in `Api/Program.cs`.

**Check:** restart, then open `http://localhost:5132/swagger`.
- You see your workout and exercise endpoints.

## Next: Step 14B

- `WithSummary` on all 9 workout and exercise endpoints.
- `ProducesProblem(400)` where a 400 is possible but not shown.
- Move `WithTags("Workouts")` from the first GET to the group.

The Bearer button waits for item 16 (login), as there are no tokens yet.
