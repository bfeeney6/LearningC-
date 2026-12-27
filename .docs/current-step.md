# Project 2 Part F: item 19, tests

## Step 19C: finish `TestApiFactory` and your first integration test

**Done:** the code inside `TestApiFactory` is written.

### 1. Install the package

From the repo root:

```
dotnet add WorkoutLogTests package Microsoft.AspNetCore.Mvc.Testing --version 10.0.16
```

### 2. Tidy the factory

- Add the missing `using` lines: click a red name, press Ctrl and the full-stop key.
- The full list is at the top of `Api.Tests/TestApiFactory.cs`.
- Rename the file from `TestApiFActory.cs` to `TestApiFactory.cs`.

**Check:** no red lines in the factory.

### 3. One test

- **File:** `WorkoutLogTests/IntegrationTests.cs`. Clear out the test method and start again.
- **Goal:** send `GET /workouts` and check the status is 200.
- **Use:** `TestApiFactory`, `CreateClient()`, `GetAsync`, `HttpStatusCode.OK`
- **Hint:** no `Workout`, `_db` or `_service`. The test only sends a request.
- **Hint:** the test returns `Task`, not `Task<List<WorkoutDto>>`.

**Check:** `dotnet test WorkoutLogTests` shows 3 passed.

## Next: Step 19D

- Tests for 404 and 401.
