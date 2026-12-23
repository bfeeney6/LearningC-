# Project 2 Part D: item 15, CORS

**CORS in one line:** a browser blocks a page from reading another origin's API, unless the API allows it.

## Step 15A: allow the Angular address (started)

The app won't start until job 2 is done: `UseCors` needs `AddCors`.

**Part 1: fix the config**
- **File:** `WorkoutLog/appsettings.Development.json`
- `AllowedOrigins` must be a list, with no space before `http`:

```json
"AllowedOrigins": [ "http://localhost:4200" ]
```

**Part 2: read the list, make the rule**
- **File:** `WorkoutLog/Program.cs`, just above `var app = builder.Build();`
- Replace everything in `< >` with your own values.

Job 1, read the list (`:` means "inside"):
```csharp
var origins = builder.Configuration.GetSection("<Section>:<Key>").Get<string[]>() ?? [];
```

Job 2, make a named rule:
```csharp
builder.Services.AddCors(options =>
    options.AddPolicy("<PolicyName>", policy =>
        policy.WithOrigins(<yourList>)
              .AllowAnyHeader()
              .AllowAnyMethod()));
```
- `WithOrigins`: **who** can call.
- `AllowAnyHeader`, `AllowAnyMethod`: **what** they can send.

**Part 3: move `UseCors`**
- Put it just after `app.UseHttpsRedirection();`.
- Its name must match the one in `AddPolicy`.

**Check:** restart, then run the two CORS requests at the bottom of `WorkoutLog.http`.
1. Origin `http://localhost:4200`: the response has an `Access-Control-Allow-Origin` header.
2. Origin `http://evil.com`: still 200, but **without** that header.

## Next: item 16, JWT login

- `POST /auth/login` with two hard-coded users.
- The Swagger Bearer button from item 14 gets added here.
