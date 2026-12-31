# Roadmap: C# + .NET + SQL Server + Angular

**Goal:** have enough knowledge to build a reasonably professional web app: an ASP.NET Core Web API
backend in C#, a SQL Server database through EF Core, and an Angular frontend.

✅ = done   🟡 = in progress   ⬜ = still to do

Detailed notes for each finished topic are in `curriculum_progress.txt` (the source of truth).
This file is the high-level view. *Last updated: 2026-12-31 (Stage B and the checkpoint are complete. Project 1 'Pocket Budget' console app is done (lessons 1–51). Project 2, the Workout Log API, is done too (lessons 52–80, 9 tests passing). Now Assessment 2, Gear Hire (Part A in progress), then Stage C Angular).*

---

## Stage A: C# language ✅ (topics 1–51, Aug 24 – Sep 9)

| | Area | What you covered |
|---|---|---|
| ✅ | Basics | variables, `int`/`double`/`bool`/`string`, string interpolation, console input, parsing, arithmetic |
| ✅ | Control flow | `if`/`else if`, logical operators, `switch` statements and expressions, `while`, `do-while`, `for`, `foreach` |
| ✅ | Methods | parameters, return types, `static`, `out` / `ref` |
| ✅ | Collections | arrays, `List<T>`, `Dictionary<TKey,TValue>`, tuples |
| ✅ | OOP | classes, constructors, properties, inheritance, `virtual`/`override`, abstract classes, interfaces, static members |
| ✅ | Type system | enums, records, structs vs classes (value vs reference), generics, `var`, `required`, nullable types, `?.` and `??` |
| ✅ | Functional bits | delegates, `Func`/`Action`, lambdas, extension methods, pattern matching |
| ✅ | LINQ | `Where`, `Select`, `OrderBy`, `Sum`/`Average`/`Max`/`Min`/`Count` |
| ✅ | Other | exceptions (`try`/`catch`/`finally`), `async`/`await`, file I/O, `Random`, raw string literals, string methods |
| ✅ | Organising code | namespaces, multiple files, object initializers, attributes |

**Small gaps to pick up as they come up** (no dedicated lessons needed): ternary `? :`, `const` vs
`readonly`, custom exception classes, `IEnumerable<T>` vs `IQueryable<T>` (this one matters once
EF Core is in).

---

## Stage B: ASP.NET Core Web API + SQL Server ✅ (topics 52+, from Oct 13)

### Done
| | Topic | |
|---|---|---|
| ✅ | 52 | First Web API project (minimal APIs), app lifecycle: `CreateBuilder` → `Build` → `Map…` → `Run` |
| ✅ | 53 | Route parameters (`/books/{id}`) |
| ✅ | 54 | Query string parameters, optional params, automatic 400 on bad input |
| ✅ | 55 | Returning objects/arrays as JSON (camelCase serialization) |
| ✅ | 56 | Status codes with `Results.Ok` / `NotFound` |
| ✅ | 57 | `TypedResults` and `Results<Ok<T>, NotFound>` |
| ✅ | 58 | Dependency injection basics (`AddSingleton`, injecting into endpoints) |
| ✅ | 59 | Service lifetimes: Singleton / Scoped / Transient |
| ✅ | 60 | `MapPost` and binding a JSON body, sending requests with `Api.http` |
| ✅ | 61 | Storing POSTed data, `201 Created` with a Location header |
| ✅ | 62 | Manual validation (`BadRequest<string>`) |
| ✅ | 63 | Attribute validation (`[Required]`, `[Range]`, `AddValidation()`) |
| ✅ | 64 | EF Core + SQL Server: `DbContext`, `AddDbContext`, first migration (`dotnet ef`), `ToList`/`Find`/`Add`+`SaveChanges` |
| ✅ | 65 | Async EF Core: `ToListAsync`, `FindAsync`, `SaveChangesAsync`, `Task<Results<...>>` |
| ✅ | 66 | `MapPut` + EF change tracking (tracked entity, `NoContent`) |
| ✅ | 67 | `MapDelete`: `Remove` + `SaveChangesAsync` |
| ✅ | 68 | Second migration: `[MaxLength(200)]`, `AlterColumn`, Up/Down, snapshot, `__EFMigrationsHistory` |
| ✅ | 69 | Relationships: one-to-many Author → Books, FK vs navigation properties, `Include`, FK violation → 500, JSON object cycle |
| ✅ | 70 | DTOs vs entities: input and output records, `Select` projection, explicit loading |
| ✅ | 71 | Configuration: `appsettings.json`, fail-fast on missing settings, environment overrides, user secrets |
| ✅ | 72 | Organising endpoints: `MapGroup`, `BookEndpoints.cs` / `AuthorEndpoints.cs` extension methods on `IEndpointRouteBuilder` |

### Still to do (rough order)
| | Topic | Why it matters |
|---|---|---|
| ✅ | **Error handling**: global exception handler, `ProblemDetails`, 400s from endpoints (done Nov 7) | Consistent error responses instead of stack traces |
| ✅ | **Logging**: `ILogger<T>`, message templates, levels, `LogError(ex, ...)` (done Nov 8) | Seeing what your app is doing in production |
| ✅ | **Paging, filtering, sorting** on GET endpoints (done Nov 9) | Lists get too big to return all at once |
| ✅ | **OpenAPI docs**: `AddOpenApi`, Swagger UI, `ProducesProblem`, `WithSummary`/`WithTags` (done Nov 10) | Browse and test your API, and generate Angular clients |
| ✅ | **CORS**: named policy, `UseCors`, allowed origins from config (done Nov 10) | Required before the Angular app (a different origin) can call the API |
| ✅ | **Authentication & authorization**: JWT bearer, `/auth/login` issuing signed tokens, claims, roles + 403, Swagger Authorize (done Nov 12) | Logins and protecting endpoints |
| ✅ | **Testing**: xUnit unit tests, integration tests with `WebApplicationFactory`, in-memory test DB, seeding, shared `TestApiFactory` (done Nov 15) | Professional code is tested |
| ✅ | **EF + SQL Server look**: generated SQL, indexes, raw SQL with `FromSql` (done Nov 16) | Knowing what EF does to your database |

**SQL Server side:** you use SQL Server daily, so this is about how EF maps onto it, not SQL itself:
looking at the tables and SQL that EF generates, indexes, and when to drop down to raw SQL.

---

## Checkpoint before Stage C ✅ (Nov 16 – Nov 22)
| | Item | Notes |
|---|---|---|
| ✅ | Multiple-choice quiz (62 questions, topics 1–80) | 53/62 (85%): Stage A 20/28, Stage B 33/34 |
| ✅ | Recap the 9 missed topics | Done Nov 17; list in `.docs/assessment/results.md` |
| ✅ | Practical P1: Library fines (console) | Done Nov 18 |
| ✅ | Practical P2: Book reviews (API + tests) | Done Nov 22; review notes in `.docs/assessment/results.md` |

---

## Assessment 2 before Stage C 🟡 (started Dec 28, on Part A)

Build project covering lessons 1-80: `.docs/assessment/assessment-2.md`, scores in `results-2.md`.

---

## Stage C: Angular frontend ⬜

A separate stack (TypeScript, Node), so expect a short setup lesson first.

| | Topic | Why it matters |
|---|---|---|
| ⬜ | **Setup**: Node, npm, Angular CLI, `ng new`, `ng serve`, project structure | Getting a running app |
| ⬜ | **TypeScript basics**: types, interfaces, classes, `let`/`const`, arrow functions, modules | Mostly familiar from C#; this lesson covers the differences |
| ⬜ | **Components & templates**: standalone components, interpolation, property/event binding | The building blocks of every screen |
| ⬜ | **Template control flow**: `@if`, `@for`, pipes | Showing lists and conditional UI |
| ⬜ | **Signals**: `signal`, `computed`, `input()`, `output()` | Modern Angular state and parent/child communication |
| ⬜ | **Services & DI** | The same idea you learned in .NET, Angular's version |
| ⬜ | **HttpClient + Observables** (enough RxJS to get by) | Calling your ASP.NET Core API |
| ⬜ | **Routing**: routes, route params, navigation, lazy loading | Multi-page apps |
| ⬜ | **Reactive forms + validation** | Create/edit screens that POST/PUT to the API |
| ⬜ | **Error handling & loading states** | Showing 400s and 404s from the API nicely |
| ⬜ | **Auth on the client**: login, storing the token, HTTP interceptor, route guards | Hooks up to the API auth from Stage B |
| ⬜ | **UI library** (e.g. Angular Material) and environment config | Looks professional without hand-writing all the CSS |

---

## Stage D: Putting it together professionally ⬜

| | Topic | Why it matters |
|---|---|---|
| ⬜ | **Git**: commits, branches, GitHub/Azure DevOps (this repo is already on GitHub) | Non-negotiable for any real project |
| ⬜ | **Full-stack capstone**: one app (e.g. Books + Authors) built end to end with auth | Shows all three stages working together |
| ⬜ | **Project structure**: solution with Api + test projects, maybe a separate data project | How real solutions are laid out |
| ⬜ | **Deployment**: API to Azure App Service, Azure SQL, Angular build hosting | Getting it off your machine |
| ⬜ | **CI/CD**: build and test on every push | Standard in professional teams |
