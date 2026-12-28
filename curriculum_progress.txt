C# Learning Curriculum — Topics Covered (in order taught)
============================================================

 1. Variable declarations (int, string)                       - Aug 24
 2. String interpolation ($"...")                              - Aug 24
 3. Console input (Console.ReadLine())                         - Aug 24
 4. Converting string input to numbers (int.Parse/Convert.ToInt32) - Aug 24
 5. Arithmetic operators (+ - * / %, integer division)         - Aug 24
 6. if/else statements and comparison operators                - Aug 24
 7. else if chains                                              - Aug 24
 8. Logical operators (&& || !)                                 - Aug 24
 9. while loops                                                 - Aug 24
10. for loops and increment/decrement operators (++ --)        - Aug 24
11. Arrays (int[], indexing, .Length)                           - Aug 24
12. foreach loops                                               - Aug 24
13. Methods (return types, parameters, return, static)          - Aug 24
14. double (decimal division)                                   - Aug 24
15. bool                                                        - Aug 24
16. List<int> (.Add, .Remove, .Count, indexing)                 - Aug 24
17. switch statements (case, break, default)                    - Aug 24
18. switch expressions                                          - Aug 24
19. Classes and objects                                         - Aug 24
20. Constructors                                                - Aug 24
21. Properties (get/set, backing fields, validation)             - Aug 24
22. Inheritance (: base(...) constructor chaining)               - Aug 24
23. Virtual/override methods (polymorphism)                      - Aug 25
24. Abstract classes                                             - Aug 25
25. Interfaces                                                   - Aug 25 (revisited Aug 31)
26. Static members                                               - Aug 25
27. Exception handling (try/catch/finally)                       - Aug 25
28. Enums                                                        - Aug 25
29. Nullable types (basic)                                       - Aug 26 (revisited Aug 31 w/ ?. and ??)
30. LINQ filtering                                                - Aug 26
31. Tuples                                                       - Aug 26
32. Records (value equality)                                     - Aug 26
33. async/await                                                  - Aug 26
34. Generics                                                     - Aug 26
35. Delegates / Func / Action                                     - Aug 26
36. Extension methods                                             - Aug 26
37. Pattern matching (switch expressions, type patterns, when guards) - Aug 31
38. Nullable reference types, null-conditional (?.) and null-coalescing (??) - Aug 31

39. LINQ projection/ordering/aggregation (Select, OrderBy/OrderByDescending, Sum/Average/Max/Min/Count) - Aug 31

40. File I/O (File.WriteAllText, File.ReadAllText, File.AppendAllText, File.ReadAllLines) - Aug 31

41. Dictionary<TKey, TValue> (indexer add/update, ContainsKey, KeyValuePair foreach) - Aug 31

42. Reference vs value type semantics (struct vs class under assignment / method passing) - Sep 1

43. do-while loops                                               - Sep 9
44. out / ref parameters                                         - Sep 9
45. Random values (System.Random)                                - Sep 9
46. Raw string literals ("""...""")                               - Sep 9

Total: 46 topics covered, 0 remaining from the original generic tracked list.

============================================================
GOAL: build web applications — ASP.NET Core (C#) backend + Angular frontend
============================================================
Curriculum re-scoped on Sep 9 to target this goal directly rather than exhausting every C#
language feature. Track below supersedes the old "pick anything from the backlog" approach.

--- Stage A: Remaining C# fundamentals needed before ASP.NET Core (in order) ---
47. [DONE Sep 9] Namespaces & organizing code across multiple files (file-scoped namespace,
    Practice/Models/Person.cs used from Program.cs via `using Practice.Models;`)
48. [DONE Sep 9] Object initializers (new Person { Name = "x", Age = 12 }) — standard way to build DTOs
49. [DONE Sep 9] Attributes ([Something] syntax, metadata-only, read by compiler/framework;
    practiced [Obsolete] -> CS0618 warning at call site)
50. [DONE Sep 9] var vs explicit typing (still static typing; use when RHS makes type obvious).
    Also introduced `required` modifier on properties (pairs with object initializers, fixes CS8618).
51. [DONE Sep 9] String methods (.Split, .Trim, .ToUpper, .Contains, .Replace, string.Join;
    strings immutable -> must assign the result). STAGE A COMPLETE.

--- Stage B: ASP.NET Core Web API (framework layer, not core language) ---
52. [DONE Oct 14] First Web API project. Api/ created via Visual Studio (ASP.NET Core Web API,
    .NET 10, minimal APIs, no controllers). Ran it, hit https://localhost:7230/weatherforecast and saw
    JSON. App shape: CreateBuilder -> Build -> MapGet(url, lambda) -> Run (blocks until shutdown, so
    routes must be mapped above it). Added own /hello endpoint.
53. [DONE Oct 14] Route parameters: app.MapGet("/hello/{name}", (string name) => ...). {name} in the
    template binds to the lambda parameter of the same name (with type conversion). Bugs hit: missing
    ; after MapGet(...), lambda missing the (string name) parameter, route missing "/" ("/hello{name}").
    /hello and /hello/{name} coexist (different segment counts).
54. [DONE Oct 14] Query string parameters: lambda params NOT in {} in the route bind from ?a=1&b=2.
    /repeat?word=hi&times=3. Missing required param or bad conversion ("abc" -> int) = 400 Bad
    Request before the lambda runs. Default value (int times = 1) makes a param optional.
    Bugs hit: put "?word=..&times=.." in the route pattern; foreach over an int (use a for loop).
    Minimal APIs vs Controllers explained briefly Oct 14 (sticking with minimal APIs).
55. [DONE Oct 14] Returning objects as JSON. record Book(Title, Author, Pages); /book returns
    one Book, /books returns Book[] (auto-serialized, camelCase keys, array -> [ ]). Bug hit:
    new Book{{...},{...}} instead of new Book[] { new Book(...), ... }. Verified in browser.
56. [DONE Oct 14] Status codes with Results.Ok / Results.NotFound (IResult). /books/{id}
    returns 200 + book or 404. Both branches return IResult so the lambda has one return type.
    Verified 200/404 in F12 Network tab; correctly predicted /books/abc -> 400 (binding fails
    before the lambda runs, same as topic 54).
57. [DONE Oct 14] TypedResults. TypedResults.Ok(x) -> Ok<Book>, TypedResults.NotFound() -> NotFound
    (exact types vs IResult). Mixed branch types can't be inferred, so you declare the lambda's
    return type explicitly: Results<Ok<Book>, NotFound> (int id) => ... (needs
    using Microsoft.AspNetCore.Http.HttpResults). The list must include every type returned
    (adding BadRequest means adding it to Results<...>). Bugs hit: misleading CS1678 "should be
    HttpContext" error (compiler fell back to the RequestDelegate overload); typed the placeholder
    "ReturnType" literally.
58. [DONE Oct 14] Dependency injection basics. Moved books into BookService.cs (private array +
    GetAll()). Register: builder.Services.AddSingleton<BookService>() before builder.Build().
    Inject: lambda parameter (BookService bookService), bound by type from the container, alongside
    route params (binding is by name/type, not position). Bug hit: left the old var books in place,
    shadowed by the lambda's local. Wrongly predicted that a missing registration would fail to
    compile; it builds, then the request fails with a 500 "Body was inferred but the method does
    not allow inferred body parameters" error (runtime, not compile time).
59. [DONE Oct 14] Service lifetimes. CounterService + /count. Singleton = one object for the app
    (1,2,3,4), Scoped = one per request, Transient = new each time asked (1,1,1,1). Injecting it
    twice in one request: Singleton a:1 b:2 (keeps rising), Scoped a:1 b:2 every request,
    Transient a:1 b:1. Mispredicted Scoped as a:1 b:1, then checked it by running. EF DbContext is Scoped.
60. [DONE Oct 20] POST + model binding from a JSON body. app.MapPost("/books", (Book book) => book).
    Complex type not in route + not a DI service -> inferred from body, JSON deserialized into Book
    (case-insensitive). Sent via Api.http (VS "Send request"; ### separates requests, blank line
    before body, Content-Type: application/json). Browser address bar = GET only. Missing field ->
    200 with default (null / 0) even though Author is non-nullable string (binding checks
    convertibility, not sense -> motivates validation). Wrong type ({"title": 5}) -> 400, lambda
    never runs. Predicted both correctly. Bug hit: missing ### between GET and POST in Api.http.
61. [DONE Oct 22] Storing POSTed books. BookService: Book[] -> List<Book> (new List<Book>
    { ... }), GetAll() returns List<Book>, added void AddBook(Book book) => books.Add(book).
    MapPost injects (BookService bookService, Book book) and calls AddBook. Verified: POSTed
    "the man" appears in GET /books. Works across requests only because BookService is a
    Singleton; predicted correctly that Scoped would lose it (a new instance rebuilds just the 3
    hard-coded books). Bugs hit: .Length -> .Count on the List in /books/{id} (indexing [id] still
    works); leftover {"title": 5} in Api.http gave 400 so AddBook never ran.
    Oct 22: POST now returns TypedResults.Created($"/books/{index}", book) -> 201 + Location
    header + book in body. Added BookService.GetIndex() => books.Count - 1 (own idea). GET
    /books/3 in Api.http follows the Location. Predicted 2nd POST -> /books/4 (Singleton list).
    Mistakes along the way: made a second MapPost with route "/books/{-1}" (route = address
    client sends to, doesn't change; only the return value changes); Location "/books" (the
    collection, not the item); "/books/{index}" without $ (compiles, sends literal braces).
62. [DONE Oct 22] Manual validation in the POST. if checks before AddBook:
    string.IsNullOrWhiteSpace(book.Title/Author), book.Pages <= 0 -> return
    TypedResults.BadRequest("message"). Return type Results<Created<Book>, BadRequest<string>>.
    BadRequest vs BadRequest<string>: <T> = body type (like NotFound vs Ok<Book>). Without the
    declared type: confusing CS1593 "RequestDelegate does not take 2 arguments" (falls back to
    another MapPost overload). Two kinds of 400: binding (invalid JSON / wrong type, lambda never
    runs, framework body) vs ours (our message). Bug: trailing comma in test JSON -> binding 400.
    Predicted correctly: missing "pages" -> 0 -> our 400.
63. [DONE Oct 22] Validation with attributes. public record Book([Required] string Title,
    [Required] string Author, [Range(1,1000)] int Pages) + builder.Services.AddValidation().
    [Required] also rejects "" and whitespace. Book MUST be public: the .NET 10 validation source
    generator skips internal types, so with internal Book the attributes are silently ignored
    (every bad POST still 201; found by testing first). Runs BEFORE the lambda (tested with the
    if checks commented out). 400 body: {"title":"One or more validation errors occurred.",
    "errors":{"Title":[...],"Author":[...],"Pages":[...]}}, reporting ALL errors at once, unlike
    the if version that stops at the first. Predicted both correctly.
 POST tidy-up DONE Oct 22 (no Results<>, infers Created<Book>).
64. [DONE Oct 24] EF Core with SQL Server (new DB BooksApi on local default instance).
    Step 1 DONE: Microsoft.EntityFrameworkCore.SqlServer 10.0.13 via VS NuGet -> PackageReference
    in Api.csproj (predicted correctly).
    Step 2 DONE: index-as-id breaks after a delete (later items shift down, so a different book's
    id changes). Added Id. EF convention: Id = PK, int = IDENTITY. CS7036 from positional args.
    Step 3a DONE: Book record -> public class with { get; set; } (EF mutates + tracks by identity),
    user kept a constructor (param names match properties). Bugs: class members default to
    private -> GET /books gave [{},{},{}]; private Id -> 500 "constructor parameter must bind".
    Step 3b DONE: BooksDbContext : DbContext, ctor(DbContextOptions<BooksDbContext> options)
    : base(options), public DbSet<Book> Books. Bugs: missing : base(options) (compiles, fails at
    runtime), private lowercase books. No CS8618 on DbSet (EF suppressor).
    Step 4 DONE: AddDbContext<BooksDbContext>(o => o.UseSqlServer("Data Source=localhost;Initial
    Catalog=BooksApi;Integrated Security=True;...;TrustServerCertificate=True")) = Scoped.
    Removed Pooling=False and Command Timeout=0.
    Step 5a DONE: Microsoft.EntityFrameworkCore.Tools 10.0.13 (EF packages must match versions;
    PrivateAssets=all = dev-time). User added System.Security.Cryptography.Pkcs 10.0.13 to fix
    NU1902/NU1903. Build 0 errors 0 warnings.
    Recurring issue: unsaved files in VS (Ctrl+S before "check").
    Step 5b DONE Oct 24: used CLI instead of PMC: dotnet ef migrations add InitialCreate
    (global dotnet-ef 10.0.2 -> "older than runtime" warning, harmless; update failed on private
    Treaty feed -> needs --ignore-failed-sources). Migrations/: <timestamp>_InitialCreate.cs
    (Up/Down), .Designer.cs, BooksDbContextModelSnapshot.cs. Id int IDENTITY(1,1) PK_Books,
    Title/Author nvarchar(max) NOT NULL. Corrected: Down runs on rolling back the DB
    (database update <earlier>), NOT on migrations remove (which deletes files). DB BooksApi
    already existed (empty) - migrations add doesn't touch the DB. [MaxLength(200)] ->
    nvarchar(200) (not applied yet).
    dotnet ef database update -> Books + __EFMigrationsHistory (predicted both; predicted no
    data because seed books were in-memory only).
    Step 6 DONE: GET /books -> db.Books.ToList() (first returned bare DbSet: works via deferred
    enumeration by serializer, but ToList runs the query in our code). POST: Books.Add +
    SaveChanges (Add only tracks), Created($"/books/{book.Id}") - EF back-fills IDENTITY Id
    (0 before, 1 after). GET /books/{id} -> Books.Find(id), null -> NotFound (first attempt
    loaded ToList and indexed by position). Data survives restart (predicted). Removed
    BookService + its registration (predicted CS0246 if registration left).
    Recurring: unsaved files + VS running a stale build (Hot Reload) -> full stop/restart.
65. [DONE Oct 24] Async EF Core. Thread blocked while waiting on SQL vs freed by await. async
    returns Task<T> (promise), await unwraps; forgetting await = holding the Task (CS1061/CS4014/
    CS1998). GET /books: async ... => await Books.ToListAsync(). GET /books/{id}: declared type
    must become async Task<Results<Ok<Book>, NotFound>> (CS1983 when only async added);
    await FindAsync(id). POST: Add (not AddAsync - Add doesn't hit the DB) + await
    SaveChangesAsync. Bug: unawaited AddAsync/SaveChangesAsync -> nothing saved. Book Id 2
    "the lion" saved via async POST.
66. [DONE Oct 25] PUT /books/{id} + EF change tracking. FindAsync returns a TRACKED entity
    (EF keeps an original-values snapshot); change its properties, SaveChangesAsync ->
    DetectChanges -> UPDATE of only the changed columns (no Update() call needed). Route id
    picks the book, body carries new values; 204 NoContent / 404 NotFound.
    Bugs hit: copied DB values onto the (untracked) body object instead of the reverse;
    no SaveChanges; `await SaveChanges()` (sync returns int - not awaitable; hover shows
    return type, Async suffix = Task); CS1983 again (async Results<...> -> Task<Results<...>>);
    unquoted JSON string in Api.http. Learned Task<int> from SaveChangesAsync = rows affected.
67. [DONE Oct 26] DELETE /books/{id}. FindAsync (tracked) -> NotFound if null -> Remove
    (in-memory, marks Deleted, not awaitable) -> await SaveChangesAsync (runs the DELETE SQL)
    -> 204 NoContent. Second DELETE of same id -> 404 (FindAsync returns null). No Book param:
    DELETE has no body. Bug: used sync Find instead of FindAsync (compiles, blocks thread).
    Note: test deleted book Id 1 "the man(revisited)" rather than a throwaway.
 68. [DONE Oct 26] Second migration. ModelSnapshot = EF's record of the current model;
    `migrations add` diffs classes vs snapshot -> Up()/Down() file (no DB change);
    `database update` runs pending Up()s, tracked in __EFMigrationsHistory.
    [MaxLength(200)] on Title -> AlterColumn nvarchar(max) -> nvarchar(200); data kept
    (ALTER, not drop/recreate). Shrinking fails if existing data is too long. Same attribute
    also drives AddValidation(): 201-char title -> 400 before the lambda runs (user
    predicted correctly). Without validation it would reach SaveChangesAsync ->
    DbUpdateException (truncation) -> 500.
69. [DONE Oct 26-27] Relationships: one-to-many Author -> Books.
    Step 1 DONE: FK property (int? AuthorId) vs reference navigation (Author? Author) vs
    collection navigation (List<Book> Books { get; set; } = new List<Book>(); initialised so
    .Add never NREs). EF infers the FK by naming convention. Replaced string Book.Author
    (name clash); AuthorId nullable so the existing row could be NULL (non-null -> 0 -> FK
    violation). DbSet<Author> Authors. Migration AddAuthors APPLIED: DropColumn Author (data-
    loss warning; "JK R" lost), AddColumn AuthorId int NULL, CreateTable Authors (Name
    nvarchar(200)), IX_Books_AuthorId, FK_Books_Authors_AuthorId. Down() restores column
    structure (defaultValue "") but NOT data. Real-world fix: hand-edit migration with
    migrationBuilder.Sql to copy data before dropping.
    Bugs hit: fields instead of properties (EF + JSON only see properties; Author had no
    key so migrations add failed); stray ; in `string Name;{get;set;}`; PUT copied the
    navigation (Author, null from JSON) instead of AuthorId (fix: bookPrev.AuthorId =
    book.AuthorId); MSB3027 - Api still running locked bin/ so `dotnet ef` build failed.
 Step 2 DONE Oct 27: Navigation properties are C#-only - SSMS shows only the AuthorId
    (FK) column; both navigations are built from it. POST /authors (Author from body, Add,
    await SaveChangesAsync, Created($"/authors/{author.Id}", author)) -> author Id 1 "cs
    lewis"; books came back [] (property initializer, not null - user predicted null).
    Linked book 2 via existing PUT with authorId 1. authorId 99 -> FK violation in SQL ->
    DbUpdateException -> 500 (should really be a 400 via validation). GET /books/2 without
    Include: authorId 1, author null (EF doesn't load navigations by default). Include only
    works on queries, not FindAsync: Books.Include(b=>b.Author).FirstOrDefaultAsync(b=>b.Id
    ==id). Result: 500 "object cycle detected" - relationship fixup sets author.Books to
    contain the same book object, serializer loops book->author->books->book...
    ReferenceHandler.IgnoreCycles mentioned as a band-aid only.
    Bugs hit on POST /authors first attempt: string name param (binds from query, not body);
    Find(name) (Find is PK-only, string vs int key -> ArgumentException); Add(null) inside
    if(author==null); SaveChangesAsync not awaited; bare Created(); then missing $ on the
    location string. Test mix-up: PUT /books/99 (book id) instead of authorId 99 -> 404.
70. [DONE Oct 28 - Nov 1] DTOs (Data Transfer Objects): separate API shape from EF entity.
    Why: breaks the JSON cycle (DTO holds AuthorName, not the Author object) and controls
    what the API exposes. Record chosen because a DTO is immutable data.
    Output DTOs DONE Oct 31: BookDto (string? AuthorName) used by GET /books/{id}, GET /books
    and POST /books. GET /books/2 -> no cycle, because the serializer only walks the DTO.
    GET /books: Select(b => new BookDto(..., b.Author!.Name)).ToListAsync(). Select on a DbSet
    is translated to SQL, not run as C#: ?. is not allowed there (CS8072), a null author
    becomes a LEFT JOIN NULL (no crash, verified), ! only silences CS8602. No Include needed
    (Include = load whole entity; Select = fetch only the named columns).
    Input DTOs DONE Oct 31: public CreateBookDto / UpdateBookDto (Title, Pages, AuthorId, with
    the validation attributes). Before: POST with "id": 2 -> DbUpdateException -> 500
    (IDENTITY_INSERT OFF). After: 201, unknown JSON field ignored, SQL Server assigned Id 4,
    the lion untouched. POST builds new Book(0, ...) { AuthorId = dto.AuthorId }; PUT needs no
    new Book (FindAsync returns the tracked entity; user predicted correctly).
    Explicit loading DONE Oct 31: a Book you built yourself has Author null after
    SaveChangesAsync, so POST returned authorName null though the DB was right. Fix:
    await db.Entry(newBook).Reference(b => b.Author).LoadAsync() BEFORE building the DTO (a
    DTO copies values when created). No authorId -> LoadAsync does nothing -> null, no crash.
    IDENTITY never reuses Ids: deleting 3-5 -> next Id 6. Gaps are normal.
    Bugs hit: missing ) on Select (.ToListAsync landed on the BookDto); b.Author?.AuthorName
    (DTO name, not Author.Name); book.Id on the DTO (CS1061); var newBook = Books.Add(...)
    stored EntityEntry<Book>, not Book; {AuthorId=null} hardcoded; record not public (validation
    skipped, caught in review); LoadAsync placed after the DTO was built.
    Reading stack traces: top line -> inner exception after ---> -> first line in your file.
    POST /authors DONE Nov 1 (solo): public CreateAuthorDto(Name) + AuthorDto(Id, Name). Build the
    Author with an object initializer (no constructor), save, then build the DTO from the entity
    because only the entity gets the generated Id. Tested: {"id": 1, "name": "test author"} ->
    201, new Id 2, cs lewis untouched; "" -> 400; 201-char name -> 400, no row saved.
    Bugs hit: Id left in the input DTO (client could still send it); returned the input DTO, so
    Id stayed 0 in the body and Location; Reference() on the Books list (needs Collection(), and
    a new author has nothing to load anyway); List<Book> inside AuthorDto (entity in a DTO; use
    List<BookDto> if an endpoint ever returns books).
    Test books 6, 7, 8 deleted; `b` renamed to bookDto. Authors now: 1 cs lewis, 2 test author.
    `required` added to Author.Name to clear CS8618. [Required] = runtime check on incoming data
    (400); required = compile-time check that `new Author{...}` sets Name. Both stay.
71. [DONE Nov 1] Configuration.
    Step 1 DONE: connection string moved from Program.cs to appsettings.json ConnectionStrings:BooksDb,
    read with builder.Configuration.GetConnectionString("BooksDb"). Predicted correctly that a
    wrong name compiles and starts, then fails on the first query (null -> "The ConnectionString
    property has not been initialized"). Bugs: UseSqlServer("connectionString") in quotes passed
    the literal word; "ConnectionString" section missing the s.
    Step 2 DONE: fail fast with ?? throw new InvalidOperationException(...): missing setting now
    stops the app at startup (predicted). Also makes the variable string, not string?.
    Step 3 DONE: environments. appsettings.{Environment}.json overrides matching keys, picked by
    ASPNETCORE_ENVIRONMENT (launchSettings.json = Development). Temporary NoSuchDb override,
    removed afterwards; the "BookDb" typo invalidated the first run, re-run after fixing it.
    Step 4 DONE: user secrets. dotnet user-secrets init + set "ConnectionStrings:BooksDb" (: =
    nested key). Stored in secrets.json under the user profile, not encrypted, loaded only in
    Development, read after the appsettings files. Connection string removed from
    appsettings.json; GET /books still works. Predicted Production would fail at startup;
    confirmed with --environment Production: "connection string booksdb missing" at line 17.
72. [DONE Nov 3, introduced Nov 1] Organising endpoints.
    Step 1 DONE Nov 2: var bookRoutes = app.MapGroup("/books"); the five book endpoints now map on
    bookRoutes with shortened routes ("/", "/{id}"). Predicted correctly: bookRoutes.MapGet("/books")
    -> /books/books, so GET /books -> 404. Group prefix + route = full URL; trailing slash is ignored
    by routing (/books and /books/ both 200). Tested all five: GET list 200, GET 2 200, GET 999 404,
    POST 201 Location /books/9, PUT 204, DELETE 204 then 404 (test book 9 deleted).
    Bugs hit: prefix "/book" not "/books"; moved the old Narnia /book sample into the group instead
    of GET all; shortened the routes but left them on app. (landed at the site root: GET /2, PUT /{id});
    then two bookRoutes.MapGet("/") in one group -> would compile and start but throw
    AmbiguousMatchException (500) on request. Shortening the route and switching app. -> bookRoutes.
    must happen together.
 Step 2 DONE Nov 3: Api/BookEndpoints.cs, public static class BookEndpoints with extension method
    MapBookEndpoints(this IEndpointRouteBuilder app) holding MapGroup + five endpoints; Program.cs
    calls app.MapBookEndpoints(). Predicted correctly that using directives are per-file; needed
    only Microsoft.AspNetCore.Http.HttpResults + Microsoft.EntityFrameworkCore (implicit usings
    cover the rest). Bugs hit: file created without .cs extension (compiler ignores it -> CS1061 on
    app.MapBookEndpoints); IEndPointRouteBuilder capital P -> CS0246 (misleading "missing using?");
    Program.cs unsaved; leftover var bookRoutes in Program.cs. Tested GET /books 200, /books/2 200,
    /books/999 404.
 Step 3 DONE Nov 3 (solo): Api/AuthorEndpoints.cs, MapAuthorEndpoints + MapGroup("/authors"),
    POST on "/"; no using directives needed (TypedResults + DbContext methods covered by implicit
    usings / own types). Program.cs now only calls app.MapBookEndpoints(); app.MapAuthorEndpoints();
    Bugs hit: same as step 1 twice - first left app.MapPost("/authors") (group unused), then
    shortened to "/" but still on app -> POST / 400, POST /authors 404. Also stale VS build
    answered a test with the old code. Verified: POST /authors {} -> 400, POST / -> 404.
    Note: author Id 3 "claude check author" was created by Claude's test POST against the stale build.
73. [DONE Nov 7, introduced Nov 4] Error handling.
 Step 1 DONE Nov 4: POST /books authorId 99 -> 500. Development: Developer Exception Page, full
    stack trace as text/plain (leaks DB name BooksApi, FK name, table, file path + username;
    DbUpdateException wraps inner SqlException 547; HEADERS section = request headers echoed).
    Production (Claude ran a copy on :5999 with --environment Production): 500, empty body.
    User predicted both correctly.
 Step 2 DONE Nov 4: builder.Services.AddProblemDetails(); app.UseExceptionHandler(); in Program.cs
    -> 500 application/problem+json {type,title,status,traceId}. User predicted the dev exception
    page would win; wrong - UseExceptionHandler sits inside it in the pipeline (onion), catches
    first. Each request gets its own traceId. Full exception is logged by ExceptionHandlerMiddleware
    (VS View > Output > Debug); traceId not printed there (logging scope, simple loggers hide scopes).
 Step 3 IN PROGRESS: expected errors handled in the endpoint, global handler = safety net.
    POST /books now checks AnyAsync(a => a.Id == dto.AuthorId) and returns
    TypedResults.Problem(..., statusCode: 400); lambda typed
    async Task<Results<ProblemHttpResult, Created<BookDto>>>. Builds. Bugs hit/fixed: async after
    the return type (CS1003 cascade); `Problem` is not a type (ProblemHttpResult); Created vs
    Created<BookDto> (CS0029 + knock-on CS4010); inverted check (ans == true).
 Step 3 (POST) DONE Nov 7: null AuthorId fixed. First version was `ans == false && dto.AuthorId != null`
    (correct, but AnyAsync still ran when null). The user then restructured it to
    `if (dto.AuthorId != null) { var ans = await ...AnyAsync(...); if (ans == false) return Problem }`,
    so the database is only queried when there's an id (point taught: && short-circuits only within
    the expression, not a statement on an earlier line; declare variables in the smallest scope).
    Message spacing fixed; a trailing space remains ("...does not exist ") - optional tidy.
    Tested, all predicted correctly: 99 -> 400 problem+json, message in `detail`, title "Bad Request"
    (filled in from the status); 1 -> 201 book 17 authorName "cs lewis"; no authorId -> 201 book 18
    authorName null.
    Test books 17 and 18 confirmed deleted (Nov 7).
 Step 4 DONE Nov 7: same check on PUT /books/{id}. User answered both design questions correctly:
    add ProblemHttpResult to Results<ProblemHttpResult, NoContent, NotFound>; check the book exists
    first (the URL names the resource; 404 matters more, and it saves a query). Fixes after review:
    missing statusCode -> Problem defaults to 500 (user predicted it); AnyAsync moved inside the null
    check; bookPrev.Title assignment moved after validation. Hit a stale VS build again (process
    started 17:27, file saved 17:43 -> still 500) - fixed by a full stop/restart.
    Tested, all predicted: PUT /books/2 authorId 99 -> 400 "Author 99 is not found"; authorId 1 -> 204
    (GET /books/2 now authorName "cs lewis"); PUT /books/999 authorId 99 -> 404.
    Bonus question miss: user expected GET to show authorId 1, but BookDto exposes authorName only.

74. [DONE Nov 8, introduced Nov 7] Logging (ILogger).
 Step 1 DONE Nov 7: the 400 path leaves no trace in the logs (user checked VS Output > Debug; a
    returned Problem is not a thrown exception, so UseExceptionHandler never sees it). Read EF Core's
    own entries: format "Category: Level: message" (Microsoft.EntityFrameworkCore.Database.Command:
    Information: Executed DbCommand ... SELECT TOP(1) = FindAsync, SELECT CASE WHEN EXISTS = AnyAsync;
    parameter values shown as '?'). "Exception thrown: BadHttpRequestException" lines are debugger
    first-chance noise, not log entries. appsettings LogLevel: user correctly explained that Default
    Information lets EF Core through, and Microsoft.AspNetCore: Warning hides ASP.NET Core's request
    lines. Level order Trace < Debug < Information < Warning < Error < Critical; a setting = that
    level and above. (User found View > Output with a screenshot; it's Ctrl+Alt+O.)
 Step 2 DONE Nov 7-8: PUT endpoint takes `ILogger<Program> logger` (DI; Program because static
    classes can't be type arguments). Message templates (Nov 8): no $, named placeholders filled by
    position, structured logging keeps values as searchable fields. PUT LogWarning("author {AuthorId}
    doesnt exist for book {BookId}", ...) verified in Output. User answered why Warning correctly
    (handled, app fine, but worth flagging; Error = something actually broke).
 Step 3 DONE Nov 8: POST /books got ILogger + LogWarning with {AuthorId} {Title}. PUT logs
    LogInformation("Book {BookId} was updated") - first placed BEFORE SaveChangesAsync, moved after
    (log only after it actually happened). User asked why successful POST logged nothing: no log call
    on that path; the SQL lines are EF Core's own logging.
 Step 4 DONE Nov 8: exception logging. LogError(ex, template, args) - exception first, keeps type,
    stack trace, inner exception. UseExceptionHandler already logs unhandled exceptions; log only
    where you catch/handle, once. PUT wraps SaveChangesAsync in try/catch(DbUpdateException ex) ->
    LogError + return Problem 500. Bug hit: forgot `return` on TypedResults.Problem (compiles, value
    discarded -> fell through to "updated" log + 204). Testing: long title gave 400 because
    UpdateBookDto [MaxLength(200)] + AddValidation reject first; temporarily removed it to get the
    real SqlException 2628 "String or binary data would be truncated" -> 500. [MaxLength] restored.

75. [DONE Nov 9] Paging, filtering, sorting on GET /books.
 Step 1 DONE Nov 9: filtering. Optional `string? Title` query param. Composable queries:
    `IQueryable<Book> query = booksDbContext.Books;` is a query description, nothing runs until
    ToListAsync. `if (Title != null) query = query.Where(b => b.Title.Contains(Title));` then
    `var result = await query.Select(...BookDto...).ToListAsync(); return TypedResults.Ok(result);`
    Return type `Task<Ok<List<BookDto>>>`: Results<> needs 2+ types (CS0305), plain Ok = no body.
    Took several rounds. Bugs hit: return inside the if (CS1643, not all paths return); checked the
    caller's text for a hardcoded "the" instead of b.Title against the search text; passed a bool
    to Where instead of a lambda; result discarded + NoContent returned; no ToListAsync / awaiting
    an IQueryable; Where chained after Select instead of `query = query.Where(...)`; `res` declared
    inside the if (scope, CS0103); `await` on the Where line; return type left as Results<Ok>
    over several saves. Observed: ?title=THE matched "the lion" because Contains is translated to
    SQL LIKE and SQL Server's default collation is case-insensitive (C# "the lion".Contains("THE")
    is false). SQL log: WHERE [b].[Title] LIKE @Title_contains ESCAPE N'\', parameterised (SQL
    injection protection), value shown as '?'.
 Step 2 DONE Nov 9: sorting. Optional `string? sortBy`; if / else if / else after the filter, each
    branch `query = query.OrderBy(b => b.Title / b.Pages / b.Id)`. Default Id order so paging has a
    stable order. User asked whether the if/else goes inside OrderBy (no: the if picks which sort,
    the lambda only picks the property). ?sortBy=Title fell through to Id order: the if runs as
    plain C#, == is case-sensitive. Fixed with string.Equals(sortBy, "title",
    StringComparison.OrdinalIgnoreCase) (static, null-safe). Bugs: called sortBy.Equals("title",
    "Title", ...) (instance method, wrong arg count, also NRE on null); copy-paste "Title" in the
    pages branch.
 Step 3 DONE Nov 9: paging. `int page=1, int pageSize=10` default lambda params;
    `query = query.Skip((page-1)*pageSize).Take(pageSize)` after sorting, before Select. SQL shows
    OFFSET @p ROWS FETCH NEXT @p0 ROWS ONLY (paging done in the DB, parameterised). page=99 -> 200 [].
    Hit a 500 from a typo'd URL `page=2.` (int binding failure throws in Development, global handler
    turns it into 500). page=0 -> negative OFFSET -> SqlException -> 500; VS Output showed a
    first-chance ObjectDisposedException (noise; read the app's fail: log instead).
 Step 4 DONE Nov 9: validation guard clause at top of lambda: page<1 || pageSize<1 || pageSize>50 ->
    TypedResults.Problem("...", statusCode: 400); return type Task<Results<Ok<List<BookDto>>,
    ProblemHttpResult>> (got the Task<> right first time). All tests passed; no fail: log for 400s
    (handled responses, not exceptions). Suggested (optional): separate messages per check.
76. [DONE Nov 10] OpenAPI docs.
 Step 1 DONE Nov 9: what OpenAPI is (machine-readable API description: docs, UI tools, client
    codegen for Angular later). AddOpenApi (services) + MapOpenApi (endpoint, Development only)
    already in Program.cs from the template. Read /openapi/v1.json: params from lambda signature
    (page not required because of the default value), schemas from DTOs, responses from return types.
    Only 200 listed for GET /books: Ok<T> self-describes, ProblemHttpResult can be any status so it
    can't. Fixed with chained `.ProducesProblem(StatusCodes.Status400BadRequest)` after MapGet(...).
 Step 2 DONE Nov 9: UI. User chose Swagger (uses it at work) over Scalar. Explained Swashbuckle does
    generate + UI; .NET 9+ templates dropped it for built-in AddOpenApi, so only the UI package:
    Swashbuckle.AspNetCore.SwaggerUI 10.3.1, `app.UseSwaggerUI(o => o.SwaggerEndpoint(
    "/openapi/v1.json", "v1"))` in IsDevelopment; browse /swagger. `dotnet add package` hit 401 from
    the machine-wide work Azure DevOps feed -> user added Api/nuget.config with <clear/> + nuget.org
    only. Lambda param named `Options` (PascalCase) - told camelCase convention.
 Step 3 DONE Nov 9: audited all book endpoints. GET/{id} + DELETE complete (Ok/NotFound/NoContent
    self-describe). Added ProducesProblem(400) to POST and PUT; first missed PUT's catch-block 500,
    then added ProducesProblem(500). User explained why: Problem's status isn't in the type.
 Step 4 DONE Nov 10: endpoint metadata. MapGet etc. return a RouteHandlerBuilder; chained methods
    attach metadata (doesn't change request handling, read by OpenAPI generator). .WithSummary(...) on
    all 5 book endpoints -> "summary" field in v1.json. Default tag is the project name ("Api");
    .WithTags("Books"/"Authors") put on the MapGroup applies to every endpoint in the group ->
    separate Swagger sections. Hit: Api wasn't running (curl exit 7) when checking. Cleaned up stray
    `;;` (empty statements).
77. [DONE Nov 10] CORS (so the Angular dev server on another origin can call the API).
 Step 1: origin = scheme+host+port; same-origin policy; CORS = server opts in via
    Access-Control-Allow-Origin header. Experiment: fetch /books from https://example.com console ->
    blocked, but the request DID reach the API (browser hides the response; CORS protects users,
    not the server; curl/Swagger unaffected). Preflight only mentioned, not taught.
 Step 2: builder.Services.AddCors(o => o.AddPolicy("AllowFrontend", p => p.WithOrigins(...)
    .AllowAnyHeader().AllowAnyMethod())) + app.UseCors("AllowFrontend") before Map... calls (user put
    it before UseHttpsRedirection - fine). Verified example.com allowed, other origins get no header.
 Step 3: origins moved to appsettings.Development.json "Cors":{"AllowedOrigins":["http://localhost:4200"]},
    read via GetSection("Cors:AllowedOrigins").Get<string[]>() ?? []. Bug: key typo "allowedOrigin"
    (missing s) -> empty array -> everything blocked; user's negative test passed for the wrong reason.
    Lesson: also run a positive test; `?? []` hides missing config, `?? throw` fails loudly. Also hit
    the stale-build issue again (process started before save).
78. [DONE Nov 12, introduced Nov 10] Authentication & authorization (JWT bearer).
 Step 1: authentication (who) vs authorization (what allowed); 401 = not authenticated, 403 = forbidden.
    AddAuthorization() + .RequireAuthorization() on DELETE /books/{id} with no auth scheme -> 500
    "Unable to find IAuthenticationService" (authorization tries to ChallengeAsync). Handler never ran.
 Step 2: JWT = header.payload.signature; Base64Url JSON readable by anyone; signature = HMAC with the
    server secret. Decoded by hand in Practice (Split, Convert.FromBase64String, UTF8.GetString, re-add
    '=' padding with a while loop; exp via DateTimeOffset.FromUnixTimeSeconds). Bug: the code was first
    put after app.Run() in Api/Program.cs (never runs).
 Step 3: package Microsoft.AspNetCore.Authentication.JwtBearer 10.0.12 (11.0.0 = net11 -> NU1202).
    AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(); UseAuthentication +
    UseAuthorization after UseCors. No token -> 401. Hand-made token -> 401 WWW-Authenticate
    invalid_token "The signature key was not found".
 Step 4 (Nov 11): 4a Jwt:Key in user secrets (33 chars; HS256 needs >= 32). 4b Jwt:Issuer "BooksApi" +
    Jwt:Audience "BooksApiClients" in appsettings.json (not secret). Read with
    builder.Configuration["Jwt:Key"] ?? throw (single value) vs GetSection().Get<T>() (group/list).
    Bugs: Get<string[]>() on a single value -> silent empty; GetSection(...) ?? throw never fires
    (sections are never null); missing $ in interpolated string. 4c AddJwtBearer(options =>
    TokenValidationParameters {ValidateIssuer/ValidIssuer, ValidateAudience/ValidAudience,
    ValidateLifetime, ValidateIssuerSigningKey, IssuerSigningKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey))}) placed AFTER the jwt variables. Old token still 401 with the
    same "signature key was not found" text; turned on "Microsoft.AspNetCore.Authentication":
    "Information" in appsettings.Development.json -> IDX10517 "Signature validation failed. The
    token's kid is missing. Keys tried: SymmetricSecurityKey" = key now present but signature doesn't
    match (token signed with a different key). Bug: changes unsaved first time (file on disk unchanged).
    4d (part 1) AuthEndpoints.cs: static class, MapAuthEndpoints(this IEndpointRouteBuilder app),
    MapGroup("/auth"), POST /login with LoginDto(Username, Password), hard-coded ben/password123 ->
    Ok("login ok - token goes here") else Unauthorized(); app.MapAuthEndpoints() in Program.cs.
    Bugs: class not static + no `this` (CS1061); type is UnauthorizedHttpResult not Unauthorized;
    Task<> without async (CS1662). Tested: 200 / 401. Bug: PowerShell 7 sends \" literally -> invalid
    JSON -> BadHttpRequestException -> global handler 500; also pasted commands split after -d.
    4d (part 2, Nov 11 evening) real token: login injects IConfiguration config (DI, same object as
    builder.Configuration), SymmetricSecurityKey + SigningCredentials(key, SecurityAlgorithms.HmacSha256),
    SecurityTokenDescriptor {Subject = ClaimsIdentity([new Claim(ClaimTypes.Name, dto.Username)]),
    Issuer, Audience, Expires = UtcNow.AddMinutes(30), SigningCredentials}, new JsonWebTokenHandler()
    .CreateToken(descriptor) -> Ok(token). Decoded payload: aud, iss, exp, name (long ClaimTypes URL),
    iat/nbf auto-added. $token = curl ... | ConvertFrom-Json; DELETE /books/23 with
    Authorization: Bearer $token -> 204. STEP 4 DONE.
    Step 5 DONE: GET /auth/me (ClaimsPrincipal user, user.Identity?.Name, RequireAuthorization) -> 200 "you are signed in as ben".
    Tamper question answered right (edited payload -> signature mismatch -> 401).
 Step 6 DONE Nov 12: Role claim (new Claim(ClaimTypes.Role, role)) added to the token; /auth/me shows
    user.IsInRole("Admin"). DELETE uses .RequireAuthorization(policy => policy.RequireRole("Admin")).
    Login refactored: string? role = null; if ben/password123 -> "Admin", else if guest/guest123 ->
    "User"; first wrapped in `if (role == "User" || role == "Admin")` (role names repeated), changed
    to `if (role is not null)` (a guard clause `if (role is null) return Unauthorized` was suggested as optional).
    ben -> 204, guest -> 403. Old token has no role because claims are fixed when it is signed (answered right).
    401 vs 403 answered right (401 = unknown/invalid token, 403 = known but not allowed).
    curl bug: user tried GET /delete/21; fixed to -X DELETE /books/21.
 Step 7 DONE Nov 12: Swagger Authorize button. AddOpenApi(options => options.AddDocumentTransformer(...))
    adds a "Bearer" OpenApiSecurityScheme (Type Http, Scheme bearer, BearerFormat JWT) + a global
    OpenApiSecurityRequirement (using Microsoft.OpenApi). Bugs: Swagger UI said "Required field is
    not provided" for id because .NET 10 emits OpenAPI 3.1 "integer | string" -> fixed with
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0. Then 401 invalid_token: token pasted
    WITH its JSON quote marks. Fixed: ben 204, guest 403 from Swagger. ??= and the
    Authorization: Bearer header questions answered right. TOPIC 78 DONE.
79. [DONE Nov 15, started Nov 12] Testing (xUnit). Steps 1-3 DONE Nov 12: what an automated test
    is; `dotnet new xunit -n Api.Tests` at the repo root, added to Api/Api.slnx in VS, run with
    `dotnet test Api.Tests` or Test Explorer. [Fact] = attribute xUnit reads to find tests; an empty
    test passes because a test only fails when it throws. Assert.Equal(expected, actual), deliberate
    failure (Expected 6 / Actual 5 + line number). Test naming Method_Situation_Expected. Project
    reference Api.Tests -> Api (VS Add > Project Reference). CS0122: class without a modifier is
    internal (own project only) -> made CounterService public. Tests: Add_TwoNumbers_ReturnsSum,
    Next_FirstCall_ReturnsOne (2 passed).
    Steps 4-7A DONE Nov 13: Arrange/Act/Assert (Next_CalledTwice_ReturnsTwo); integration tests with
    WebApplicationFactory<Program> (Microsoft.AspNetCore.Mvc.Testing 10.0.x, IntegrationTests.cs):
    GET /count body "1"; DELETE /books/9999 no token -> HttpStatusCode.Unauthorized (proved by
    commenting out RequireAuthorization -> NotFound); PostAsJsonAsync login as ben -> OK. 6 passed.
    Steps 7B-10 DONE Nov 13 (later): wrong password -> 401; ReadFromJsonAsync<string>() reads the
    token (strips JSON quotes) + client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token): guest DELETE -> 403, ben DELETE /books/9999 -> 404
    (endpoint ran against the REAL db). Why tests need their own db (repeatable, no damage to real
    data). EF Core InMemory 10.0.13 in Api.Tests; WithWebHostBuilder + ConfigureTestServices,
    RemoveAll<DbContextOptions<BooksDbContext>> + RemoveAll<IDbContextOptionsConfiguration<...>>,
    AddDbContext(UseInMemoryDatabase("TestDb")); GET /books -> "[]" proves the swap. 10 passed.
    Steps 11-12 DONE Nov 15: seeding test data: factory.Services.CreateScope() +
    scope.ServiceProvider.GetRequiredService<BooksDbContext>() (scoped service needs a scope outside a
    request), Add + SaveChangesAsync fills book.Id, `int bookId` declared outside the using block;
    ben DELETE /books/{bookId} -> 204, passes on repeated runs. Shared TestApiFactory.cs:
    class inherits WebApplicationFactory<Program> + protected override ConfigureWebHost(IWebHostBuilder)
    holding the ConfigureTestServices swap. User first pasted the whole WithWebHostBuilder statement
    inside the override (created a second factory) and was missing the TestHost/EF usings. All 8
    integration tests switched to TestApiFactory so none touch the real database. 11 passed.
80. [DONE Nov 16, started Nov 15] EF Core + SQL Server look. Step 1 DONE Nov 15: generated SQL via
    log category Microsoft.EntityFrameworkCore.Database.Command (appsettings.Development.json);
    read GET /books SQL: Where/Contains -> WHERE LIKE @Title_contains ESCAPE, OrderBy -> ORDER BY,
    Skip/Take -> OFFSET/FETCH, Select(BookDto with Author!.Name) -> outer SELECT of 4 columns +
    LEFT JOIN Authors; one query only, runs at ToListAsync (IQueryable builds it up). Parameters
    prevent SQL injection (user answered right); values show as '?' in logs (sensitive data hidden).
    Step 2 DONE Nov 15: indexes (sorted copy of a column, avoids table scan; faster reads, slower
    writes). EF auto-indexes FKs (IX_Books_AuthorId) and PK. [Index(nameof(Title))] on Book ->
    migration AddTitleIndex (CreateIndex / DropIndex), applied, IX_Books_Title in SSMS. LIKE '%x%'
    can't use the index (phone book analogy); it helps =, StartsWith (LIKE 'x%') and ORDER BY Title.
    Step 3 DONE Nov 16: raw SQL with FromSql($"SELECT * FROM Books WHERE Title = {title}") on a
    learning-only GET /books/raw endpoint; SQL shows WHERE Title = @p0. Injection string
    x' OR 1=1 -- returned 200 [] (treated as plain text, user answered right). FromSql only takes a
    FormattableString: moving $"..." into a var string first won't compile, because a plain string
    can't tell which part was user input (user answered right). FromSqlRaw takes a string (dangerous
    if you concatenate input). ** STAGE B COMPLETE Nov 16. ** Next: Stage C Angular, setup lesson.

--- Checkpoint (end of Stage B), Nov 16 ---
 Quiz DONE Nov 16: 53/62 (85%) in 39 min. Stage A 20/28, Stage B 33/34.
   Missed -> recap before Angular: string Trim/Split (51), var static typing (50), abstract can't
   new (24), struct copy (42), `is` type pattern (37), try/catch/finally order (27), extension
   method rules (36), Dictionary missing key throws (41), EF change tracking after FindAsync (66).
 Recap of all 9 missed topics DONE Nov 17 (each with a short practice in Practice/Program.cs;
   B15 checked in the Api via the SQL log: UPDATE sets only changed columns, no changes -> no UPDATE).
 Practical: P1 console Library fines DONE Nov 18. P2 API Book reviews IN PROGRESS (.docs/assessment/practical.md):
   Nov 18 Review entity + DbSet + AddReviews migration (not yet reviewed). Nov 19 GET /books/{bookId}/reviews
   written with hints (book 404 check, BookId + minRating filters, Select projection with Book.Title,
   OrderByDescending, await ToListAsync); builds. Nov 20 GET checked in Swagger (fixed 500: sort before Select) and
   POST /books/{bookId}/reviews done with hints (CreateReviewDto, rating 1-5 -> 400 Problem, 404, Review entity,
   SaveChangesAsync, log template, 201 Created + Location + ReviewDto, RequireAuthorization); 201/400/404/401 pass.
   Nov 21 DELETE /books/{bookId}/reviews/{id} written + fixed after one hint round (route params, Remove(entity),
   null || BookId != bookId -> 404, RequireRole("Admin"), WithSummary); builds, Swagger checks not run yet.
   Nov 22 tests 8-11 in Api.Tests/ReviewTests.cs fixed (namespace + class wrapper, async Task, StatusCode,
   PostAsJsonAsync, DTO args, CreateScope seeding, $"" interpolation, 9999 for 404); shared "TestDb" broke the
   empty-list test -> TestApiFactory now uses a per-factory Guid database name (field, not inside the lambda).
   15/15 pass. DELETE Swagger 403/204/404/404 pass. Items 1-3 reviewed OK ([Required] on int redundant; Cascade).
   Manual check 12 passed. ** P2 DONE Nov 22. PRACTICAL COMPLETE. **
 Next (user's choice, Nov 22): a SHORT extra review/testing round of C# + .NET before Angular, so it
   sticks long-term (user doesn't want to spend ages on it). Refined the same day: do it by BUILDING
   from scratch, not more quizzes: (1) small console app, (2) a new API from a blank `dotnet new` project
   with the full Stage B stack + tests, which (3) becomes the Angular backend. Then Stage C setup lesson.
   Briefs written: .docs/build-projects.md (Project 1 'Pocket Budget' console = lessons 1-51, every lesson
   tagged; Project 2 new API = lessons 52-80). Start: Project 1 Part A.
   Details .docs/assessment/results.md.
 Project 1 'Pocket Budget' STARTED Nov 22 (PocketBudget/ at repo root): Part A step A (dotnet new console,
   ran in VS: exit code 0) and step B (Category.cs, file-scoped namespace + enum, prints Food) DONE.
   Steps C (ISummary.cs: namespace, I-prefix, returns string) and D (abstract Transaction : ISummary,
   public properties, private _amount backing field with value <= 0 -> ArgumentException, abstract
   SignedAmount, virtual Describe, Summarise returns Describe) DONE Nov 22 afternoon; `new Transaction(...)`
   -> CS0144 explained correctly.
   Steps E (Income.cs/Expense.cs: inherit Transaction, public ctor passing values via : base(...),
   override SignedAmount, Expense overrides Describe with a literal '-' in the template) and F
   (CategoryTotal.cs positional record, PascalCase params) DONE Nov 22 evening. Output: Wages (Salary)
   1500.00 / Tesco (Food) -42.50 / 1457.5; Expense(-5) -> ArgumentException. ** PART A DONE Nov 22 **
   (13 lessons exercised: 2, 14, 19, 20, 21, 22, 23, 24, 25, 27 [throw only], 28, 32, 47).
   Part B Nov 23: steps G (Store<T>: private List<T>, Add/Remove pass-through, GetAll, Count => list.Count),
   H (static Ids class, static counter, Next() -> 1,2,3; pay/food ids 1 2), I (MoneyExtensions.ToMoney(this
   double) -> £1500.00, Console.OutputEncoding UTF8) and J (Helper.TryReadAmount(string?, out double):
   double.TryParse(input, out amount) + <= 0 check; 12.5 True, abc/-3/null False) DONE.
   Nov 29: step K (Helper.Bump(ref int counter) -> 2; without ref -> 0 "only changed a copy"; hit CS0103
   calling Bump without Helper., and CS1620 removing ref from calls but not the parameter) DONE.
   ** PART B DONE Nov 29 ** (lessons exercised: 13, 16, 21, 26, 34, 36, 44). Next: Part C.
   Part C Nov 29: step L (menu in a raw string literal """ stored in string menu, printed) DONE.
   Slip: copied backticks/punctuation from the instructions into the string again.
   Step M (do-while until "0", Console.ReadLine, switch statement cases 0-9 + default, each with break) DONE.
   Errors on the way: bare string as a case body (CS0201), missing break (CS0163/CS8070), loop condition
   checked "quit" and case "10" instead of "0" (program couldn't exit); IDE-added stray usings again.
   Step N started: N0 (var store = new Store<Transaction>() above the do) and N1 (case "1": { ... } block,
   string description = (Console.ReadLine() ?? "").Trim(); prints [Wages]) DONE. First attempt at N1 built a
   second do/switch after the menu loop instead of putting the lines inside case "1".
   N2 (double amount; while (!Helper.TryReadAmount(Console.ReadLine(), out amount)) re-asks) and N3 (category
   via a switch expression on .Trim().ToUpper(), _ => Category.Other) DONE. Slip: N2 was first written after
   the do-while (runs only after quitting) instead of inside case "1". Builds with 0 warnings.
   N4 (try/catch/finally creating Income, Ids.Next(), store.Add) DONE. O (case "2" with new Expense) DONE.
   P (case "3": store.GetAll() into List<Transaction>, for loop i < items.Count, items[i], i + 1, :F2) DONE.
   ** PART C DONE Nov 29 ** (lessons exercised: 1, 9, 10, 13, 17, 18, 27, 43, 46, 50, 51).
   Part D Nov 29: Q1 (Reports.cs static class; Totals returns tuple (double income, double spent) via
   Where(i => i is Income).Sum(i => i.Amount); var (income, spent) unpacking in case "4") DONE. Hit CS0119 from
   i.GetType==Income, fixed with `is`. Q2 (ByCategory -> Dictionary<Category,double> with ContainsKey running
   totals; foreach KeyValuePair printing ToMoney) DONE. First attempt started new keys at 0 (lost first amount).
   Q3 (GroupBy taught as new; ByCategoryLinq: GroupBy -> Select new CategoryTotal(g.Key, g.Sum) ->
   OrderByDescending(Total) -> ToList) DONE Nov 29. Q4 (expenses = Where(is Expense).ToList(); Count, Max(e=>e.Amount), Average(e=>e.Amount) behind
   an if Count()>0 guard, else "No expenses yet") DONE Dec 6. First attempt called Max()/Average() with no lambda.
   Q5 (Days covered: Min/Max on Date behind if store.Count>0, (max-min).Days -> TimeSpan taught as new, weeks = days/7,
   leftover = days%7) DONE Dec 6. Slips: first put in case "5" not case "4"; new DateTime(11/8/2026) = integer division
   -> DateTime(0); swapped / and %. Q6 (Reports.Label: t switch { Expense x when x.Amount>100 => "Big spend", Expense => "Spend", Income => "Money in", _ => "Unknown" }; shown as [label] in case "3") DONE Dec 6. Q6c: explained why the when arm must come before plain Expense (CS8510). Q7 (case "4": foreach + `if (t is Expense e && e.Amount > 100)` counter, prints Big expenses) DONE Dec 6. First attempt used `t is Expense && t.Amount` (no typed variable). Q8 (bool overspent = spent > income; if (overspent && income > 0) warning / else if (income == 0) / else within budget) DONE Dec 6. First version set the bool via an if and compared == true; tidied. ** ITEM 17 DONE **. Item 18 (Reports.Filter(List<Transaction>, Func<Transaction,bool> rule) with foreach + if (rule(t)); case "5": Action<Transaction> print, Food and Over 50 lambdas) DONE Dec 6. Slips: passed print as the rule; declared Func inside the call args (CS1003); IDE auto-added using System.Transactions (CS0104 ambiguous Transaction); looped the wrong list. Item 19 Step A (limits Dictionary in Program.cs with Food 50 + Rent 213.47; Reports.GetLimit returns double?: ContainsKey -> value else null; first tried return type double -> CS0037) DONE Dec 6. Item 19 Step B (case "4": loop ByCategory, string result = res?.ToString("F2") ?? "no limit") DONE Dec 7. First attempt kept hard-coded "Food:", no F2, no ?./??; second attempt not saved/half done. ** ITEM 19 DONE, PART D DONE ** Dec 7. Item 20 Step A (Reports.ToLine via string.Join; case "6" loop collects lines) DONE Dec 7. Step B (Reports.SaveAsync(List<string>) with await File.WriteAllLinesAsync("budget.txt"); case "6" awaits it, prints Saved N transactions) DONE Dec 7. File lands in the working directory (repo root under dotnet run), not bin. ** ITEM 20 DONE ** Dec 7. Item 21 Steps A-C (case "7": await File.ReadAllLinesAsync, Split("|"), if trans[0]=="Income" -> new Income else new Expense with double.Parse / Enum.Parse<Category> / DateTime.Parse, store.Add) DONE Dec 7; verified save -> restart -> load -> list. Slips: tried new Transaction (abstract, CS0144); passed raw strings to constructor (CS1503); called ToLine and discarded result. Item 21 Step D (if File.Exists(...) else "No saved file found") DONE Dec 8. ** ITEM 21 DONE ** Dec 8. Item 22 (case "8": one Random before a for loop, new Expense($"Demo{i}", rnd.Next(1,200), (Category)rnd.Next(1,6), DateTime.Now)) DONE Dec 8; got the exclusive max of Next right first time. ** ITEM 22 DONE ** Dec 8. Item 23 (ReportOptions.cs with ShowLabels/Top; case "3" builds new ReportOptions{ShowLabels=..., Top=...}, loops i < Math.Min(options.Top, items.Count), adds " [label]" only if ShowLabels) DONE Dec 8. First attempt crashed on an empty store (looped to Top only) and lost the label brackets. ** ITEM 23 DONE ** Dec 8. Item 24 ([Obsolete("Use ToMoney instead")] on MoneyExtensions.OldMoney; called in case "4" -> CS0618 warning seen; swapped to pair.Value.ToMoney() -> warning gone) DONE Dec 8. Slips: forgot to call it at first; "£ + {value}" with + inside the quotes, then missing $ (still has + inside). ** ITEM 24 DONE ** Dec 8. Item 25 Step A (Points.cs: struct PointS + class PointC, X/Y auto-properties) DONE Dec 11. Step B (case "9": copy struct a -> t, change a, print t.X = 7; copy class c -> d, change c, print d.X = 12) DONE Dec 11 (phone, not run). Slips: PointT typo (CS0246), console.writeline lowercase, case 9 without { } so t/c clashed with other cases (CS0136). ** ITEM 25 DONE, PROJECT 1 DONE ** Dec 11. Item 25 extras Dec 11 (phone, not run): Helper.ChangeS(PointS p)/ChangeC(PointC g) set X=100; case "9" calls them and prints a.X (stays 7, copy passed) and c.X (100, same object). Predicted right. void return type added Dec 13 (PC, ran: 7 then 100). Still skipped: copy demo (t = a, d = c) was deleted; comments skipped. PROJECT 2 STARTED Dec 11: domain picked = 'Workout Log' API (Workout -> Exercises), brief in .docs/build-projects.md. Part A item 1 (VS ASP.NET Core Web API, minimal APIs, WorkoutLog/ at repo root) DONE Dec 13. Item 2 (GET /ping/{name} with int? times query param -> TypedResults.Ok(new { Name = name, Times = times })) DONE Dec 13. Slips: first tried controller style ([HttpGet], OkObjectResult) after app.Run() (CS8803); route "/ping/name" without braces + hard-coded values. ** PART A DONE ** Dec 13. Part B item 3 (EF Core SqlServer+Design 10.0.15, WorkoutLogDbContext with DbContextOptions ctor -> base(options), AddDbContext<WorkoutLogDbContext> + UseSqlServer, user secret ConnectionStrings:WorkoutLogs read via GetConnectionString ?? throw) DONE Dec 13; app starts. Slips: wrote code before installing packages; EntityFramWorkCore casing; base(Options) capital O (IDE auto-added Extensions.Options using); AddDbContext without <T>; missing using for UseSqlServer extension (CS1061); secrets JSON split into pieces / not nested / ConnectionsStrings typo. Part B item 4 (Workout.cs: Id, Date, [Required][MaxLength(50)] Name = "", DurationMinutes, string? Notes, List<Exercise> Exercises; Exercise.cs: Id, Name, Sets, Reps, double WeightKg, int WorkoutId FK, Workout Workout = null!; DbSet<Workout> in context) DONE Dec 13, builds with no warnings. Slips: fields instead of properties (EF ignores fields -> no key/FK); [Required] on value types (does nothing); no Exercise.Id; List<Workout> on Exercise (would be many-to-many); CS8618 on non-nullable strings/navigation (fixed with = "" and = null!). Part B item 5 (migrations InitialCreate + UpdatedWorkoutDateIndex with [Index("Date")] on the Workout class; dotnet ef database update; both applied) DONE Dec 18. Slips: `dotnet ef add migration` (verb/noun swapped); [Index(Date)] on the property with no quotes and no Microsoft.EntityFrameworkCore using. ** PART B DONE ** Dec 18. Part C item 6 Step 6A (Dtos/WorkoutDto + CreateWorkoutDto positional records) DONE Dec 19. Slips: class with { } instead of record ( ); DurationMinutes double not int; Notes not string?; then class( ) = primary ctor, no properties (CS9113). Step 6B (ExerciseDto with Id..WorkoutId, CreateExerciseDto without Id/WorkoutId) DONE Dec 19. Slips: put the Workout entity in the DTOs; copied Workout fields instead of Exercise fields; left out Id. ** ITEM 6 DONE ** Dec 19. Item 7 Step 7A (static class WorkoutEndpoints, MapWorkoutEndpoints extension, MapGroup("/workouts"), GET / with Select into WorkoutDto + ToListAsync, Task<Ok<List<WorkoutDto>>>) and 7B (GET /{id}: FindAsync, null -> NotFound, map to WorkoutDto, Task<Results<Ok<WorkoutDto>, NotFound>>) written + build Dec 19; runtime verified Dec 19 ([] and 404). Slips: non-static class + no return type; no return/await; awaited Ok(...) not ToListAsync; returned entity; workout! to silence null; Task<A, B> without Results<>; stray CodeDom using. Step 7C (POST /: new Workout via a constructor the user added to Workout.cs, Add + SaveChangesAsync, map to WorkoutDto, TypedResults.Created($"/workouts/{workout.Id}", dto)) DONE Dec 19, 201 via WorkoutLog.http. Slips: called a constructor that did not exist (CS1729); ?. on non-null objects; Location string without $ and with undefined {id}. Step 7D (PUT /{id}: FindAsync, null -> NotFound, set properties from CreateWorkoutDto, SaveChangesAsync with no Update(), Task<Results<NoContent, NotFound>>) DONE Dec 19, 204/GET/404 verified via WorkoutLog.http. First used Ok() instead of NoContent(). Step 7E (DELETE /{id}: FindAsync, Remove, SaveChangesAsync, 204/404) DONE Dec 19, verified via WorkoutLog.http. Slip: dbContext.FindAsync(id) without .Workouts (CS1503 int -> Type). ** ITEM 7 DONE ** Dec 19. Item 8 Step 8A (ExerciseEndpoints.cs, MapGroup("/workouts/{workoutId}/exercises"), FindAsync parent -> 404, Where then Select into ExerciseDto) DONE Dec 19: 200 [] and 404. Added DbSet<Exercise> Exercises -> table was "Exercise" (named from class, no DbSet at first migration) -> 500 until migration ExerciseDbSetAdded (rename to Exercises) applied. Select before Where -> "could not be translated" 500; fixed by Where first. Step 8B (POST exercise: parent check -> 404, new Exercise via a constructor the user added, Add + SaveChangesAsync, map to ExerciseDto, Created with nested Location) DONE Dec 20, 201 + 404 verified first try. Added it twice (workout.Exercises.Add and dbContext.Exercises.Add); harmless, one is enough. Step 8C (DELETE /{id}: FindAsync exercise, null || WorkoutId != workoutId -> 404, Remove + SaveChangesAsync -> 204) DONE Dec 20; 404/404/204/404 verified. Slip: route "/" without {id}. ** ITEM 8 DONE ** Dec 20. Item 9 Step 9A (GET / with string? name: AsQueryable, if !IsNullOrWhiteSpace -> Where Name.Contains, then Select) DONE Dec 20; leg/zzz/none verified. Slips: route "/{name}" (clashed with /{id}, ASP0022) and == instead of Contains. Step 9B (string? sortBy, if/else if/else OrderBy Date/DurationMinutes/Id with string.Equals OrdinalIgnoreCase) DONE Dec 20; verified with Push/Pull seeded (ids 3, 4). Slips: "durationminutes" instead of "duration"; no else (no default Id order). Step 9C (int page=1, int pageSize=10 defaults, guard clause -> TypedResults.Problem(statusCode: 400), Skip((page-1)*pageSize).Take(pageSize) after OrderBy, Results<ProblemHttpResult, Ok<List<WorkoutDto>>>) DONE Dec 20; 1,3 / 4 / [] / 400 / 400 verified. Slips: Problem("statusCode":"400") (named argument written as strings, CS1003); ProblemDetails as the result type instead of ProblemHttpResult. ** ITEM 9 DONE ** Dec 20. Item 10 Step 10A ([Required]/[MaxLength]/[Range] on CreateWorkoutDto + CreateExerciseDto params, AddValidation already in Program.cs) DONE Dec 20; all 400s + 201s verified via WorkoutLog.http. Slip: [Range(1,60)] instead of 1-600 on DurationMinutes (tests only sent 0, so a 90-min test was added to catch it); stray CompilerServices using. Step 10B (POST /workouts guard clause: dto.Date > DateTime.Today -> TypedResults.Problem(statusCode: 400, detail: "..."), Results<Created<WorkoutDto>, ProblemHttpResult>) DONE Dec 20; 400 then 201 verified. Slip: detail: with no value. ** ITEM 10 DONE ** Dec 20. Item 11 Step 11A (StatsService.cs: public class, private readonly WorkoutLogDbContext _dbContext via ctor, async Task<int> ReturnTotal with await SumAsync; builder.Services.AddScoped<StatsService>() with why-comment) DONE Dec 20; re-explained Singleton/Scoped/Transient (coffee shop analogy), what a request is, and why AddDbContext is Scoped. Slips: static class with a ctor; public settable property; pasted the brief into the .cs file again; Services.Add<T>() (CS7036, matched a config Add); async with sync Sum. Step 11B (GET /workouts/stats: StatsService injected into the lambda, await ReturnTotal, TypedResults.Ok<object>(new { TotalMinutes = tot }), Task<Ok<object>>) DONE Dec 20; 200 with totalMinutes verified. Slips: returned a bare int first; wrote JSON syntax new Object{"totalMinutes" : tot} (CS1003); my Ok<object> hint without the explicit <object> type argument was wrong (CS0029: Ok<anon> is not Ok<object>, generics do not convert). Unused StatusDto record (in Dtos/StatusDto.cs). ** ITEM 11 DONE ** Dec 20. Item 12 Step 12A (builder.Services.AddProblemDetails() + app.UseExceptionHandler() before the Map lines; temporary GET /crash throws -> 500 ProblemDetails with type/title/status/traceId) DONE Dec 21. Added the handler before running the "before" test, so the no-handler output was not seen. Extra .ProducesProblem(500) on /crash (OpenAPI metadata only). Step 12B (/crash deleted; POST /workouts: try/catch (DbUpdateException) around SaveChangesAsync -> TypedResults.Problem(statusCode: 409, detail: own message)) DONE Dec 23; 409 with a fake throw, 201 after removing it. Slips: fake throw placed after the save (row saved but 409 returned); ex.Message sent to the caller. ** ITEM 12 DONE ** Dec 23. Item 13 Step 13A (ILogger<Program> lambda parameter in POST and DELETE; LogInformation with {WorkoutId} after SaveChangesAsync) DONE Dec 23; same id seen in both info lines. Slip: passed workout.Name for {WorkoutId}. Step 13B (LogWarning with id in the GET/PUT/DELETE 404 paths; LogError(ex, "{WorkoutName} ...", workout.Name) in the POST catch) DONE Dec 23; 201 after removing the fake throw. Slip: logged workout.Id in the catch (0, the save never ran). ** ITEM 13 DONE ** Dec 23. Item 14 Step 14A (Swashbuckle.AspNetCore.SwaggerUI, UseSwaggerUI with SwaggerEndpoint in the IsDevelopment block) DONE Dec 23; loads at https://localhost:7014/swagger. On http the JSON request is redirected to https = other origin, blocked by CORS. Slips: UseSwaggerUI() with no lambda, outside the if, plus a duplicate MapOpenApi(). Step 14B (WithTags on the MapGroup, WithSummary on all 9 endpoints, ProducesProblem(400) on GET and POST /workouts) DONE Dec 23. ** ITEM 14 DONE ** Dec 23 (Bearer button moved to item 16). Item 15 Step 15A (Cors:AllowedOrigins list in appsettings.Development.json; GetSection("Cors:AllowedOrigins").Get<string[]>() ?? []; AddCors + AddPolicy "AllowFrontend"; UseCors after UseHttpsRedirection) DONE Dec 24; allowed origin gets the Access-Control-Allow-Origin header, an unlisted origin does not, preflight 204. Slips: result not stored in a variable (CS0201); path "AllowedOrigins:" instead of "Cors:AllowedOrigins". ** ITEM 15 DONE ** Dec 24. Item 16 Step 16A (AuthEndpoints.cs: POST /auth/login with LoginDto, string? role + if/else if, null -> Unauthorized, else Ok(role)) DONE Dec 24; user reported 200 Admin / 200 User / 401 via WorkoutLog.http. Asked why LoginDto has no role (the caller must not choose it). Step 16B (Jwt:Key in user secrets, Jwt:Issuer/Audience in appsettings.json, IConfiguration injected, three config["Jwt:..."] ?? throw reads) DONE Dec 24; 200/200/401 verified. Slip: config["Key"] without the Jwt: section. Step 16C (JwtBearer 10.0.16; SymmetricSecurityKey, SigningCredentials, ClaimsIdentity with Name + Role, SecurityTokenDescriptor, JsonWebTokenHandler.CreateToken) DONE Dec 25; token for ben (Admin) and guest (User), 401 for wrong password verified. Slips: no var/new on the key and credentials; empty GetBytes(); DateTime(DateTime.Now,30) instead of DateTime.UtcNow.AddMinutes(30). ** ITEM 16 DONE ** Dec 25. Item 17 Step 17A (AddAuthentication + AddJwtBearer with TokenValidationParameters, AddAuthorization, RequireAuthorization on POST /workouts) DONE Dec 25, user reported it works. Slips: new Configuration() instead of builder.Configuration; unquoted config path; string key given to IssuerSigningKey. Step 17B (RequireAuthorization on PUT workout + POST exercise; policy=>policy.RequireRole("Admin") on both DELETEs) DONE Dec 25; 401 no token, 403 guest, 404 ben, GET open all verified. Slip: RequireAuthorization("Admin") = policy name, not role -> 500 policy not found. Step 17C (Swagger Authorize button via AddDocumentTransformer) DONE Dec 25; user got 403 as guest, 404 as ben in Swagger. ** ITEM 17 DONE ** Dec 25. Item 18 (GET /auth/me: ClaimsPrincipal user parameter, user.Identity?.Name + FindFirstValue(ClaimTypes.Role), RequireAuthorization) DONE Dec 26; 401 / guest User / ben Admin verified. Slips: forgot RequireAuthorization at first; string instead of string? role (CS8600). ** ITEM 18 DONE, PART E DONE ** Dec 26. Item 19 Step 19A (WorkoutLogTests xUnit project, project reference, EF InMemory 10.0.16; both projects opened via WorkoutLog.slnx) DONE Dec 26. Step 19B (2 unit tests on StatsService: DbContextOptionsBuilder + UseInMemoryDatabase(Guid) in the test class constructor, private readonly fields, Add + SaveChangesAsync, await ReturnTotal) DONE Dec 26, 2 passed. Slips: tried Mock<StatsService> (mocked the class under test); var locals in the constructor instead of fields; void test with await (CS4033); Add(four values) instead of Add(new Workout(...)) (CS1501); no SaveChangesAsync. Asked why not TestApiFactory: unit vs integration test. Step 19C PART-DONE Dec 27: TestApiFactory body written, not building yet. Slips: rebuilt the unit test setup (_db, _service) in the factory; IWebApplicationConfiguration instead of WebApplicationFactory; public override instead of protected. Step 19C (Mvc.Testing package, using lines, file renamed, GET /workouts -> 200 test) DONE Dec 27. Slips: Task<List<WorkoutDto>> return type instead of Task; no await on GetAsync; compared the status code with the whole response. Step 19D (404 on GET /workouts/999999; 401 on DELETE /workouts/1 with no token) DONE Dec 27. Slips: curly brackets in the called URL (/workouts/{999999}); /workouts/delete/{1}; GetAsync for a delete; tried to post a workout the 401 test did not need. Step 19E (400 on GET /workouts/?page=0; 403 deleting as guest: PostAsJsonAsync login, ReadFromJsonAsync<string>, AuthenticationHeaderValue Bearer, DeleteAsync) DONE Dec 27, 7 passed. Slips: /workouts/1/page=0?; asserted NotFound for the 400 test; PostAsync with a DTO; token passed inside the request call; GetAsync for a delete again. Step 19F (201 test posting as guest; seeded delete test with CreateScope, delete as ben -> 204) DONE Dec 27, 9 passed. Slips: compared the status code with the whole response again; AuthenticationHeaderValue without "Bearer"; DateTime.Now is later than DateTime.Today (400); no [Fact], so the test never ran; no id in the delete URL. ** ITEM 19 DONE ** Dec 27. Item 20 (Database.Command log level; read the SQL for the filtered, sorted, paged GET: WHERE/ORDER BY/OFFSET FETCH, parameters @name_contains, @p, @p2) DONE Dec 28. Matched each clause to its C# line and explained the injection safety. ** ITEM 20 DONE ** Dec 28. Item 21 (GET /workouts/raw?name=: FromSql with {name} -> @p0, Select into WorkoutDto, Task<Ok<List<WorkoutDto>>>) DONE Dec 28; push -> workout 3, injection attempt -> []. Slips: non-generic IQueryable (CS0411); == in SQL; ; inside the SQL; nothing returned; Like{name} with no space; Like and = together. Explained why the parameter is safe. ** ITEM 21 DONE, PART F DONE ** Dec 28. "Done when" checks Dec 28: 9 tests passed, no secrets in appsettings, some endpoints tried in Swagger (user chose not to repeat them all). ** PROJECT 2 DONE ** Dec 28.
 ASSESSMENT 2 (Gear Hire, builds lessons 1-80; brief .docs/assessment/assessment-2.md) STARTED Dec 28: Part A in progress, GearItem/Bike/Tent drafted, not reviewed. NEXT: finish Part A (items 1-7). After the assessment: Stage C (Angular).

 Not done (optional aside): real apps use a users table + hashed passwords (ASP.NET Core Identity).
 After 78: topic 79 Testing (xUnit unit tests, integration tests with WebApplicationFactory), then
    a short EF/SQL Server look (generated SQL, indexes, raw SQL). That completes Stage B.
 - Minimal APIs vs Controllers, routing
 - Dependency injection (built-in DI container)
 - Model binding & validation
 - JSON serialization (System.Text.Json)
 - Entity Framework Core basics (talking to a database)
 - Returning proper HTTP responses (IActionResult / TypedResults, status codes)

--- Stage C: Angular frontend (separate stack — TypeScript, not C#) ---
 - TypeScript basics (typed JS, differs from C# but concepts overlap)
 - Components, templates, data binding
 - Services & HTTP client (calling the ASP.NET Core API)
 - Routing, modules/standalone components
 - Forms (reactive forms)

Deferred indefinitely (not needed for the web app goal, skip unless it comes up naturally):
 - Nested/multi-dimensional arrays, const vs readonly, checked/unchecked overflow, sealed
   classes, operator overloading, custom indexers, HashSet/Queue/Stack, custom exception
   classes, Span<T>, command-line args, ternary operator (pick up incidentally if seen in
   example code rather than as a dedicated lesson).
