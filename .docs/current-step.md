# Project 2 Part F: item 19, tests

**Done:** 19A to 19E (7 tests pass). Integration tests so far: 5 of 6.

## Step 19F: 201 test and a seeded delete test

**File:** `WorkoutLogTests/IntegrationTests.cs`. Add both inside the same class.

### 1. The 201 test

- **Goal:** log in, post a valid workout, and check the status is 201.
- **Use:** `CreateWorkoutDto`, `PostAsJsonAsync`, `HttpStatusCode.Created`
- **Hint:** the login lines are the same as in `DeleteWorkoutAsGuest`.
- **Hint:** the date can't be in the future.

**Check:** 8 passed.

### 2. The seeded delete test

- **Goal:** put a workout in the test database, delete it as ben, and check the status is 204.
- **Use:** `factory.Services.CreateScope()`, `GetRequiredService<WorkoutLogDbContext>()`, `HttpStatusCode.NoContent`
- **Hint:** you did this before in `Api.Tests/IntegrationTests.cs` (search for `CreateScope`).
- **Hint:** use the saved workout's `Id` in the URL.

**Check:** 9 passed.

## Next: item 20

- Turn on the SQL log and read the SQL for the filtered, paged GET.
