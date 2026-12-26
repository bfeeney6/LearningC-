# Project 2 Part F: item 19, tests

**Step 19B is done:** 2 unit tests pass.

## Step 19C: `TestApiFactory` and your first integration test

**Goal:** start the whole API in a test, with a fake database.

You've done this before. Look back at `Api.Tests/TestApiFactory.cs` whenever you need to.

### 1. Install the package

From the repo root:

```
dotnet add WorkoutLogTests package Microsoft.AspNetCore.Mvc.Testing --version 10.0.16
```

### 2. The factory

- **New file:** `WorkoutLogTests/TestApiFactory.cs`
- Same idea as your old one, but for `WorkoutLogDbContext`.
- **Hint:** keep the `Guid` name in a field, not inside the lambda.

### 3. One test

- **New file:** `WorkoutLogTests/IntegrationTests.cs`
- Send `GET /workouts` and check the status is 200.
- **Use:** `TestApiFactory`, `CreateClient()`, `GetAsync`, `HttpStatusCode.OK`

**Check:** `dotnet test WorkoutLogTests` shows 3 passed.

## Next: Step 19D

- Tests for 404 and 401.
