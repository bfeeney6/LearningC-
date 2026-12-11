# Build projects (before Angular)

Two projects built **from scratch** to make all 80 lessons stick. Between them they cover every lesson:
- **Project 1** (console app) covers the C# language, lessons 1–51, including the ones an API never needs.
- **Project 2** (new API) covers ASP.NET Core and SQL Server, lessons 52–80, and becomes the Angular backend.

How it works:
- You build each project from the brief below. Claude doesn't write the code.
- When stuck, ask for a hint. You get the "what and why", not the answer.
- Claude reviews at the end of each part (like the practical). Lesson numbers in brackets, e.g. **(24)**,
  tell you which lesson to look back at in `curriculum_progress.txt` if you've forgotten something.
- Build in the order of the parts below. Make each part run before starting the next.

---

## Project 1: "Pocket Budget" console app (lessons 1–51)

**Where:** a brand-new console project, **not** `Practice/`. Create it yourself:
`dotnet new console -n PocketBudget` at the repo root (or via Visual Studio).
Expected size: 1–2 sittings.

A program for recording money coming in and going out, with a menu.

### Part A: the model (separate files, one namespace)
1. Put each type in its own file, all in a file-scoped namespace `PocketBudget` **(47)**.
2. An `enum Category` with values such as Food, Rent, Travel, Salary, Other **(28)**.
3. An **abstract** class `Transaction` **(24)** with:
   - a constructor taking description, amount, category and date **(20)**
   - properties **(21)**: `Id` (int), `Description` (string), `Amount` (double **(14)**), `Category`, `Date` (DateTime)
   - **validation in the `Amount` setter**: if the value is 0 or less, throw an `ArgumentException` with a message **(21, 27)**
   - an **abstract** method `double SignedAmount()` (positive for income, negative for expenses)
   - a **virtual** method `string Describe()` that returns one line of text built with `$"..."` and `:F2` **(2, 23)**
4. Two classes that inherit from it, `Income` and `Expense`, both calling `: base(...)` **(22)**.
   These are the classes you create objects from with `new` **(19)**.
   Each overrides `SignedAmount()`. `Expense` also overrides `Describe()` to add a `-` sign **(23)**.
5. An **interface** `ISummary` with one method `string Summarise()` **(25)**. `Transaction` implements it.
6. A **record** `CategoryTotal(Category Category, double Total)` **(32)**.

### Part B: storage and helpers
7. A **generic** class `Store<T>` **(34)** that wraps a private `List<T>` **(16)** with `Add`, `Remove`,
   `GetAll()` and a `Count` property. Use it as `Store<Transaction>`.
8. A **static** class `Ids` with a static counter and a static `Next()` method that hands out ids 1, 2, 3… **(26)**.
9. A **static** class with an **extension method** `string ToMoney(this double value)` that returns e.g. `"£12.50"` **(36)**.
10. A **static method** **(13)** `bool TryReadAmount(string? input, out double amount)` **(44)** that returns false for bad input
    instead of crashing. Inside, use `double.TryParse`, and also reject 0 or less.
11. A method `void Bump(ref int counter)` **(44)** that adds 1 to the caller's variable. Use it to count how many
    invalid entries were typed during the session, and print that count when the program exits.

### Part C: the menu loop
12. Show the menu text using a **raw string literal** `"""..."""` **(46)**.
13. Run the menu in a **`do-while`** loop **(43)** until the user chooses Quit. Read the choice with
    `Console.ReadLine()` **(3)** and handle it with a **`switch` statement** (`case`, `break`, `default`) **(17)**.
14. Menu options:
    1. **Add income**
    2. **Add expense**
    3. **List all**
    4. **Summary**
    5. **Filter**
    6. **Save**
    7. **Load**
    8. **Demo data**
    9. **Value vs reference demo**
    0. **Quit**
15. **Add (options 1 and 2):** ask for the description, amount and category.
    - Keep asking for the amount in a **`while`** loop **(9)** until `TryReadAmount` succeeds.
    - Turn the category text into the enum with a **`switch` expression** **(18)**, using `_ => Category.Other` for anything else.
    - Store each answer in a variable with an explicit type such as `string description` **(1)**, and use **`var`** where the type is obvious **(50)**, and `.Trim()` / `.ToUpper()` on the input **(51)**.
    - Wrap the creation in **`try/catch/finally`** **(27)**: catch the `ArgumentException` from the setter and print
      its `.Message`. The `finally` prints "Entry finished".
16. **List all (option 3):** use a **`for`** loop with `i++` **(10)** to print a numbered list (`1. ...`), calling `Describe()`.

### Part D: reports
17. **Summary (option 4):**
    - A method that returns a **tuple** `(double income, double spent)` **(31)**. Print both, plus the balance.
      Use **LINQ** `Where` + `Sum` **(30, 39)**.
    - Totals per category in a **`Dictionary<Category, double>`** **(41)**. Loop over it with `foreach` **(12)**
      (`KeyValuePair`) and print each one with `ToMoney()`.
    - The same totals as `List<CategoryTotal>` using `GroupBy`/`Select` + `OrderByDescending` **(39)**.
    - The biggest expense (`Max`), the average expense (`Average`) and the number of expenses (`Count`) **(39)**.
    - "Days covered", from the earliest date to the latest: print it as `X weeks and Y days` using integer
      division `/` and remainder `%` **(5)**.
    - A label for each transaction using a **switch expression with type patterns and `when` guards** **(37)**:
      `Expense e when e.Amount > 100 => "Big spend"`, `Expense => "Spend"`, `Income => "Money in"`.
    - Use **`is`** somewhere to check a type and get a typed variable **(37)**.
    - Use **`if / else if / else`** with **`&&`, `||` or `!`** and a **`bool`** variable **(6, 7, 8, 15)**, e.g. warn if
      `spent > income && income > 0`.
18. **Filter (option 5):** a method `List<Transaction> Filter(Func<Transaction, bool> rule)` **(35)**. Call it with
    different lambdas (e.g. "only Food", "over £50"), and print the results with an **`Action<Transaction>`** **(35)**.
19. **Budget limits:** a `Dictionary<Category, double>` of limits where not every category has one. A lookup
    returns **`double?`** **(29)**. Print the limit using **`??`** (`"no limit"`) and **`?.`** somewhere **(38)**.

### Part E: files, async, extras
20. **Save (option 6):** write one line per transaction, e.g. `Expense|Lunch|8.50|Food|2026-11-22`, using
    **`string.Join`** **(51)** and **`await File.WriteAllLinesAsync`** **(33, 40)**. The save method is `async Task`.
21. **Load (option 7):** `await File.ReadAllLinesAsync`, then `.Split('|')` each line into a **`string[]`** **(11, 51)**,
    and use `int.Parse`/`double.Parse` **(4)**. Rebuild `Income`/`Expense` objects. Handle a missing file with
    `File.Exists` or a `catch`.
22. **Demo data (option 8):** use **`Random`** **(45)** to add 10 transactions with random amounts and categories.
23. **Object initializers** **(48)**: create a small `ReportOptions` class (e.g. `ShowLabels`, `Top`) and build it with
    `new ReportOptions { ShowLabels = true, Top = 3 }`.
24. **Attributes** **(49)**: mark an old helper method with `[Obsolete("Use ToMoney instead")]`, call it once, and look
    at the warning it causes in the Error List. Then stop calling it.
25. **Value vs reference demo (option 9)** **(42)**:
    - Make a small **`struct`** `Point { X, Y }` and a small **class** with the same shape.
    - Copy each one into a second variable, change the copy, and print both originals.
    - Pass each one to a method that changes it, and print the originals again.
    - Write a one-line comment explaining each result.

### Done when
Everything on the menu works, bad input never crashes the program, and Save → restart → Load brings your data back.

---

## Project 2: a new API from scratch (lessons 52–80)

**Where:** a brand-new Web API project plus a test project, at the repo root (**not** inside `Api/`).
**Idea (picked Dec 11): "Workout Log".** A `Workout` (date, name, duration, notes) has many `Exercise`s
(name, sets, reps, weight in kg). Project name: `WorkoutLog`. Tests: `WorkoutLog.Tests`.
Below, **`<Parent>`** means `Workout` and **`<Child>`** means `Exercise`.
The Part D service is a `StatsService` (e.g. total kg lifted, or your workout streak in days).
Expected size: a few sittings. This API is the backend for the Angular app in Stage C.

### Part A: the project
1. Create the project yourself (Visual Studio or `dotnet new webapi`) with minimal APIs **(52)**.
2. A throwaway `GET /ping` that takes a **route parameter** and a **query parameter** and returns a JSON object **(53, 54, 55)**.
   Delete it once it works.

### Part B: the database
3. EF Core + SQL Server, a **new** database, a `DbContext`, and the connection string in **user secrets**, never in
   appsettings **(64, 71)**. Use the `?? throw` pattern if the setting is missing.
4. Entities `<Parent>` and `<Child>` with a required foreign key and navigation properties **(69)**.
   Validation attributes such as `[MaxLength]` **(63)**.
5. An **initial migration**, then later a **second migration** that changes something (e.g. adds an index with
   `[Index(...)]`) **(68, 80)**. Check both in SSMS.

### Part C: the endpoints (one file per entity, extension methods + `MapGroup` + `WithTags`) (72)
6. **DTOs** for everything going in and out. Never return an entity **(70)**.
7. `<Parent>`: GET all, GET by id, POST, PUT, DELETE **(56, 57, 60, 61, 65, 66, 67)**.
   - Every endpoint is `async`, with typed returns `Task<Results<...>>` **(57, 65)**.
   - POST returns **201 Created** with a Location header **(60)**.
   - PUT uses **change tracking**: `FindAsync`, change the properties, `SaveChangesAsync`, no `Update()` call **(66)**.
8. `<Child>`: nested routes `/<parents>/{parentId}/<children>` with GET, POST and DELETE, plus a 404 when the
   parent doesn't exist or the child belongs to a different parent **(69)**.
9. GET all `<Parent>` supports **filtering, sorting and paging** with validation (400 for a bad page size) **(75)**.
   Build the query with `Select` into DTOs, sorting *before* projecting.
10. **Validation:** attribute validation on the DTOs **(63)**, plus at least one **manual** check that returns a 400
    ProblemDetails **(62, 73)**.

### Part D: the plumbing
11. **A service of your own**, registered with DI **(58)**, e.g. a `StatsService` that works something out
    (totals or a streak). Choose its lifetime and write a comment saying **why** you picked Singleton, Scoped or
    Transient **(59)**.
12. **Global error handling** with ProblemDetails, and a `try/catch` on `DbUpdateException` in one place **(73)**.
13. **Logging** with `ILogger<T>` and message templates: Information on create/delete, Warning on a 404 you expect,
    Error in the catch **(74)**.
14. **Swagger:** `WithSummary` on every endpoint, `ProducesProblem` where needed, and the Bearer button **(76)**.
15. **CORS:** a named policy allowing `http://localhost:4200`, read from config, ready for Angular **(77)**.

### Part E: security
16. **JWT login** **(78)**: `POST /auth/login` with two hard-coded users, one admin and one normal. The key goes in
    user secrets, and the issuer/audience in appsettings.
17. GETs are public. POST/PUT need any logged-in user (401 otherwise). DELETE needs the **Admin** role (403 for the
    normal user).
18. `GET /auth/me` returns the name and role from the token.

### Part F: tests and SQL **(79, 80)**
19. A new xUnit project with:
    - at least **2 unit tests** on your service from Part D
    - a `TestApiFactory` with an in-memory database **and a unique database name per factory** (today's lesson)
    - at least **6 integration tests**: 200, 201, 400, 401, 403 and 404 cases, seeding data with `CreateScope`
20. Turn on the SQL log, look at the SQL for the filtered + paged GET, and check that it uses parameters.
21. One read-only endpoint using **`FromSql`** with a parameter (then explain why it's injection-safe).

### Done when
Every endpoint has been tried in Swagger, all tests pass, and nothing secret is in appsettings.

---

## Lesson coverage check

| Lessons | Where |
|---|---|
| 1–51 | Project 1: every lesson is named in brackets in Parts A–E |
| 52–80 | Project 2: every lesson is named in brackets in Parts A–F |
