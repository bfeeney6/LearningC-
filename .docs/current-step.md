# Project 2 Part E: item 18, who am I?

**Item 17 is done:** the API checks tokens, and Swagger can log in.

## Step 18: `GET /auth/me`

**Goal:** return the name and role written on the caller's token.

- **File:** `WorkoutLog/AuthEndpoints.cs`, under your login endpoint.
- Only logged-in users can call it.
- **Use:**
  - `ClaimsPrincipal user` as a lambda parameter: .NET fills it in from the token
  - `user.Identity?.Name` for the name
  - `user.FindFirstValue(ClaimTypes.Role)` for the role
- Return both in one new object, as you did in `/ping`.

**Hint:** no database and no password check. The token already holds the answer.

**Stuck?** Try first, then peek at `Api/AuthEndpoints.cs`.

**Check:** restart, then try it in Swagger.
1. Not logged in: 401
2. As guest: 200 with `guest` and `User`
3. As ben: 200 with `ben` and `Admin`

## Next: Part F, item 19

- A new xUnit project to test this API.
