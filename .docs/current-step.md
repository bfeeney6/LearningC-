# Project 2 Part C: item 8, Exercise endpoints

## Step 8C: DELETE /workouts/{workoutId}/exercises/{id}

- **Goal:** delete one exercise. 204 if deleted, otherwise 404.
- **404 when:**
  - the exercise doesn't exist, **or**
  - it belongs to a different workout (`WorkoutId != workoutId`).
- **Use:**
  - `int workoutId` and `int id` from the route.
  - `FindAsync` on `Exercises`, then `Remove` + `SaveChangesAsync`, like 7E.
- **Hints:**
  - Route: `"/{id}"` (the group already has `/workouts/{workoutId}/exercises`).
  - One `if` with `||` can cover both 404 cases.
  - Return type: same as your Workout DELETE.

**Check:** I'll add the tests to `WorkoutLog.http`.
