# Project 2 Part D: item 14, Swagger

Step 14A done: the Swagger page works at `https://localhost:7014/swagger`.
(Use `https`, not `http://localhost:5132`.)

## Step 14B: make the page more useful

**Part 1: tags**
- **File:** `WorkoutLog/WorkoutEndpoints.cs`
- **Goal:** all six workout endpoints appear under "Workouts".
- **Hint:** `WithTags("Workouts")` is only on the first GET.
  - Compare it with the `MapGroup` line in `ExerciseEndpoints.cs`.

**Check:** restart, refresh Swagger: six endpoints under "Workouts".

**Part 2: summaries**
- **Files:** `WorkoutEndpoints.cs` and `ExerciseEndpoints.cs`
- **Goal:** each of the 9 endpoints has a short description.
- **Use:** `.WithSummary("...")` after the endpoint's closing `)`.

**Check:** the text shows next to each endpoint in Swagger.

**Part 3: missing 400s**
- **Goal:** Swagger lists 400 for endpoints that return your own 400 Problem.
- **Use:** `.ProducesProblem(400)`.
- **Hint:** look for `TypedResults.Problem(statusCode:400...)`. There are two.

**Check:** open those two endpoints in Swagger: 400 is listed.

## Next: item 15, CORS

- A named policy that allows `http://localhost:4200`, read from config.

The Bearer button waits for item 16 (login), as there are no tokens yet.
