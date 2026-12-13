# Project 2 Part A: the WorkoutLog project

## Step 1: create the project

- **Goal:** a new minimal-API project called `WorkoutLog` at the repo root.
- **Use:** `dotnet new webapi` (lesson 52), or Visual Studio.
- **Hints:**
  - Run it from the repo root, not inside `PocketBudget/`.
  - Minimal APIs, not controllers.
  - Then run it with `dotnet run --project WorkoutLog`.

**Check:** the terminal shows `Now listening on: http://localhost:<port>`.
`<port>` is a placeholder, so your number will differ.
The template's sample endpoint answers in the browser.

## Step 2 (next): a throwaway `GET /ping`

- **Goal:** `/ping/{name}?times=3` returns a JSON object.
- **Use:** a route parameter, a query parameter, and return an anonymous object (lessons 53–55).
- Delete it once it works.
