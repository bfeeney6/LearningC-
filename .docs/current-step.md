# Project 2 Part E: item 16, JWT login

**Steps 16A and 16B are done:** login checks the user and reads the three `Jwt` settings.

## Step 16C: make the token

**Goal:** a correct login returns a signed token instead of the role.

Think of a wristband: write on it, stamp it, hand it over.

**Part 1: install the package**
- Stop the app first.
- In Visual Studio: right-click `WorkoutLog`, then **Manage NuGet Packages**.
- Install `Microsoft.AspNetCore.Authentication.JwtBearer`, version **10.0.x** (not 11).

**Part 2: the stamp**
- **File:** `WorkoutLog/AuthEndpoints.cs`, after your three settings.
- Make a `SymmetricSecurityKey` from your key.
  It needs bytes, not text: `Encoding.UTF8.GetBytes(...)`.
- Make a `SigningCredentials` from that key and `SecurityAlgorithms.HmacSha256`.

**Part 3: what's written on it**
- Make a `SecurityTokenDescriptor` and set these properties in `{ }`:
  - `Subject`: a `ClaimsIdentity` holding two claims, the username and the role
  - `Issuer` and `Audience`: your two variables
  - `Expires`: 30 minutes from now, using `DateTime.UtcNow`
  - `SigningCredentials`: your stamp from part 2
- One claim looks like this: `new Claim(ClaimTypes.Name, dto.Username)`.
- The role claim uses `ClaimTypes.Role`.

**Part 4: hand it over**
- Make a `JsonWebTokenHandler` and call `CreateToken(...)` with your descriptor.
- Return the result instead of `role`.

**Stuck?** You wrote this once in `Api/AuthEndpoints.cs`. Try first, then peek.

**Check:** restart, then run the three login requests.
1. ben and guest: 200 and a long string starting with `eyJ`, with two dots in it.
2. Wrong password: still 401.

## Next: item 17, use the token

- Teach the API to check tokens: `AddAuthentication`, `UseAuthentication`, `UseAuthorization`.
- Lock POST, PUT and DELETE, and add the Swagger Bearer button.
