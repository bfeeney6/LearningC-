# Project 2 Part F: item 20, the SQL log

**Done:** item 19 (9 tests pass).

## Step 20A: read the SQL for a filtered, paged GET

**Goal:** see the SQL that EF Core writes from your LINQ, and check it uses parameters.

1. In `WorkoutLog/appsettings.Development.json`, add this inside `LogLevel`:
   ```json
   "Microsoft.EntityFrameworkCore.Database.Command": "Information"
   ```
   - This is the log category for SQL commands.
   - Put a comma after the line above it.
2. Start the API.
3. Send the last request in `WorkoutLog.http` (`Item 20`).
4. In the API's console, find `Executed DbCommand`.

**Check:** you can see a `SELECT` with `WHERE`, `ORDER BY` and `OFFSET ... FETCH`.

**Then answer:**
- Which line of your C# made each of those three parts?
- Is the text `pu` inside the SQL itself? If not, what is there instead?
- Why is that safer?

## Next: item 21

- A read-only endpoint using `FromSql` with a parameter.
