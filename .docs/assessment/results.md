# Checkpoint results (end of Stage B)

Quiz page: https://claude.ai/artifact/CjcPWVUiaoiRMfw8HzjajV (source: `.docs/assessment/checkpoint.html`)
Practical brief: `.docs/assessment/practical.md`

## Part 1: multiple-choice quiz (DONE 2026-11-16)
**53 / 62 (85%) in 39 min.** Stage A 20/28 (71%), Stage B 33/34 (97%).

Stage B (the API) is solid. The gaps are in **Stage A C# fundamentals**, which was learnt back in
August, so it's natural for some of it to have faded.

### Missed questions → topic to revisit
| Q | Topic (curriculum #) | What the question tested |
|---|---|---|
| A09 | String methods (51) | `Trim()` only trims the two ends of the whole string, so `Split(',')` leaves `"b "` with its space |
| A10 | `var` (50) | `var` is still static typing: `var count = 5; count = "five";` is a compile error |
| A14 | Abstract classes (24) | `new Shape()` on an abstract class doesn't compile (it can still be a variable type) |
| A17 | Struct vs class (42) | `b = a` copies a struct, so changing `b.X` leaves `a.X` as 1 |
| A18 | Pattern matching (37) | `item is string s` checks the type **and** gives a typed variable |
| A20 | try/catch/finally (27) | `throw` skips the rest of `try`, then `catch`, then `finally` always → `ACD` |
| A27 | Extension methods (36) | static class + static method + `this` on the first parameter |
| A28 | Dictionary (41) | indexer set adds or updates; reading a missing key throws `KeyNotFoundException` |
| B15 | EF change tracking (66) | `FindAsync` returns a tracked entity, so changing a property + `SaveChangesAsync` sends an UPDATE (no `Update()` call needed) |

## Part 2: practical (DONE 2026-11-22)
- **P1** console task (Library fines) in `Practice/Program.cs`: DONE Nov 18
- **P2** API feature (Book reviews) in `Api` + `Api.Tests`: DONE Nov 22

It can be done over several sittings. Claude reviews every file against the checklist at the end.

## Recap progress
- [x] A09 Trim/Split (2026-11-17): saw `[ banana ]` keep its spaces, fixed it by trimming each piece after `Split`.
- [x] A10 var (2026-11-17): saw CS0029 for `count = "five"`; hovered `var` and got int / double / string / List<string>.
- [x] A14 abstract (2026-11-17): Shape/Circle/Square, saw new Shape() fail, List<Shape> printed both areas.
- [x] A17 struct copy (2026-11-17): predicted struct a=1/b=99 and class both 99 correctly.
- [x] A18 is pattern (2026-11-17): `s is Circle c` in the shapes loop; saw s.Radius fail (Shape) but c.Radius work.
- [x] A20 try/catch/finally (2026-11-17): predicted ACD (throw) and ABD (no throw) correctly.
- [x] A27 extension methods (2026-11-17): Shout + own IntExtensions.IsEven(this int) -> True; broke each rule.
- [x] A28 Dictionary (2026-11-17): predicted count 2 / ben 31, saw KeyNotFoundException, used TryGetValue.
- [x] B15 EF change tracking (2026-11-17): PUT changing only title -> UPDATE SET only Title; identical PUT -> no UPDATE (no changes vs snapshot).

**All 9 recaps done 2026-11-17.** Next: practical P1.

## Plan before Stage C (Angular)
1. **Recap the 9 missed topics**, one at a time, each with a short practice in `Practice/Program.cs`
   (the order in the table above is fine).
2. **Do the practical** (P1, then P2) and get it reviewed.
3. Then start Stage C.

## Practical help log (go back over these after the practical)
- **P1 item 2 (Nov 17):** tried to fill `List<Loan>` with `{"ana","Dune",10}` braces. Hint given: each
  item must be a `Loan` object created with `new Loan(...)` (positional record constructor); bare
  `{a, b, c}` only works if the collection has an `Add(a, b, c)` method. Revisit: collection
  initializers vs creating record instances.
- **P1 item 2, second hint (Nov 17):** wrote `new Loan{"ana","Dune",10}` (braces) and closed the list
  with `)` instead of `}`. Hint: braces after `new Loan` = object initializer (needs `Name = value`);
  a positional record's constructor takes arguments in **parentheses**. List initializer opens with
  `{` so must close with `}`. Revisit: `new X(...)` vs `new X { Prop = ... }`.
- **P1 item 3 (Nov 17):** wrote a switch **statement** with `case(cond):` / `case: cond:` instead of a
  switch **expression**; `public static` on a local function (CS0106); `loans.DaysOut` typo for
  `loan.DaysOut`; ranges off (`<1` instead of `<=14`, `>15` misses 15); negative check last.
  Hint: shown the switch-expression shape with an unrelated temperature example
  (`x switch { < 0 => ..., <= 20 => ..., _ => ... }`, first match wins, `throw` allowed in an arm),
  drop `public` (local function) or put it in a static class. Revisit: switch statement vs switch
  expression, relational patterns, arm order, local functions vs class methods.
- **P1 item 4 (Nov 17):** used `await ... .ToListAsync()` on an in-memory List (CS0411). Hint:
  `ToListAsync` is EF Core's database version; in-memory LINQ uses `ToList()`, no `await`. Also
  pointed out: `.Select(l => l)` does nothing; output has Member/BookTitle swapped; needs 2 decimals
  (hint: format specifier in the interpolation hole). Switch has `< 14 => 0` (14 days only works by
  luck, 0.5*0). Revisit: IEnumerable vs EF async LINQ, format strings like `:F2`.
- **P1 item 4, follow-up (Nov 17):** removed `ToListAsync` entirely -> CS0266 (IOrderedEnumerable<Loan>
  can't go into List<Loan>). Hint: LINQ returns a lazy query, not a List; either call `.ToList()` at
  the end or declare the variable as `var`/`IEnumerable<Loan>`. Revisit: LINQ return types / deferred execution.
- **P1 review (Nov 18):** all 7 items now match the brief. Fixes needed during review:
  item 5 `dict[key] = fine` replaced the value instead of adding to it (raj 3 instead of 23), and looped only the
  overdue loans (wrong order). Fixed with ContainsKey + `+=` over all loans. Merging the item 4 print loop
  into the dictionary loop broke item 4. Then item 4 printed the member total `dict[r.Member]` instead of
  `Fine(r)`. Item 6 used try/catch on KeyNotFoundException, then ContainsKey (fine; TryGetValue is the
  single-lookup version); `:F2` was put on the string `member` instead of the number. Item 7 printed the whole
  exception `e` instead of `e.Message`. Optional leftovers: unused `using Practice.Models;`, commented-out
  block, `new ArgumentException()` without a message. Revisit: one job per loop, the item total vs the per-loan
  value, format specifiers only affect numbers/dates.
  **P1 DONE 2026-11-18.**
- **P2 item 4 GET, hint (Nov 19):** first attempt had the Map method as `async Task` with an `int bookId`
  param (it belongs in the lambda); unbalanced `>` in `Task<Results<...>>`; 404 check was
  `booksDbContext.Reviews == null` (never null) instead of checking the book exists; no Where on BookId;
  `r.BookTitle` instead of `r.Book.Title`; `OrderByDescending(r.Rating)` without a lambda; `ToListAsync`
  without `await`; returned the query `reviews` instead of the list; brief text pasted into the code.
  Hint: the 10 points in current-step.md (what's wrong and why, no fixed code). Revisit: the Map method
  vs the endpoint lambda (registration time vs request time), counting generic brackets, null vs an empty table.
  Follow-up (Nov 19): fixed the Map method signature, bookId moved into the lambda, Book!.Title, lambda in
  OrderByDescending, await ToListAsync, and Program.cs call. Still open: stray comma and a missing `>` in the return
  type; `booksDbContext.Reviews.FindAsync(bookId)` looks up a *review* by id (wrong table, and it returns a
  Review, not an IQueryable); no Where on BookId; returns `reviews`; brief text still pasted at lines 23-25.
  Follow-up 2 (Nov 19): GET now correct and builds. Last two fixes: returned `result` instead of `reviews`, and
  added the missing `using Microsoft.EntityFrameworkCore;` (ToListAsync is an extension method, so CS1061 without it;
  user asked what was wrong with line 20). Still to do: WithSummary, Swagger check.
  Follow-up 3 (Nov 20): Swagger GET /books/2/reviews -> 500. User found the log: InvalidOperationException
  "could not be translated", because OrderByDescending came after Select(new ReviewDto(...)). EF can't see
  inside a record constructor to turn `.Rating` back into a column. Hint: sort before projecting.
- **Hint, item 5 POST (Nov 20):** first attempt had: plain `ILogger` (needs ILogger<Program>), `ReviewDto` as the body
  instead of CreateReviewDto, `Results<NotFound>` only, `Rating >= 5` (rejects 5), invented
  `ProblemDetails.Equals(HttpStatusCode, ...)` instead of TypedResults.Problem(..., statusCode: 400), `await Reviews.Add(dto)`
  (adding a DTO, awaiting a sync method), sync SaveChanges, `{dto.Rating}` placeholder, `Created()` with no location or body,
  no ProducesProblem(400). Given as a 10-point hint list in current-step.md, no code written for them.
  Follow-up 1 (Nov 20): fixed ILogger<Program>, CreateReviewDto, Add without await, SaveChangesAsync, log placeholders,
  ProducesProblem. Still wrong: `ProblemDetails` in Results<> (needs ProblemHttpResult), `>= 5`, Problem(HttpStatusCode, ...)
  (passing a type as the message), `new Review(0, ...)` constructor call (Review has none: use an object initializer,
  and BookId wasn't set), ReviewDto built before SaveChanges (Id still 0), `book.BookTitle` (it's Title), Location missing the id.
  Follow-up 2 (Nov 20): BookId added to the Review constructor; one missing `>` in Results<...> (same as the GET).
  Swagger 401 invalid_token = token pasted with quotes (same as topic 78). Then 201/400/404/401 all passed -> item 5 DONE.
- **Hint, item 6 DELETE (Nov 21):** first attempt: good shape (MapDelete("/{id}"), Results<NoContent, NotFound>, FindAsync,
  null -> NotFound, SaveChangesAsync, NoContent). Wrong: lambda has no `int bookId, int id` parameters (id not in scope);
  `Reviews.Delete(id)` doesn't exist (it's `Remove(review)`, the entity, not the id); no check that review.BookId == bookId;
  `RequireAuthorization("Admin")` names a *policy* that was never registered (runtime 500), the books DELETE used
  `policy => policy.RequireRole("Admin")`; no WithSummary. Given as a 5-point hint list, no code written for them.
  Follow-up 1 (Nov 21): all 5 fixed (params, Remove(review), `|| review.BookId != bookId`, RequireRole("Admin"), WithSummary). Builds.
  Swagger checks (Nov 22): guest 403, ben 204, wrong book 404, missing 404 -> item 6 DONE.
- **Items 1-3 review (Nov 22):** all meet the brief. Questions answered right: `[Required]` on `int BookId` is redundant
  (an int can't be null, so the column is NOT NULL already); Cascade means deleting a book deletes its reviews.
- **Tests 8-11 (Nov 21-22):** first attempt didn't compile (`using TestApiFactory` instead of the namespace, no class wrapper,
  `async async`, `statusCode`, `PostAsync` with an object, `ReviewEndpoints.CreateReviewDto` with 3 args, `new Book` never saved,
  every assert Unauthorized). Fixed in groups A-D. Remaining slips: forgot `using` on one factory, forgot to swap the hard-coded
  URL for bookId, then wrote `"/books/{bookId}/..."` without `$` (would have made test 9 pass for the wrong reason).
  Running all 15 showed the old GetBooks empty-list test failing: every factory shared `UseInMemoryDatabase("TestDb")`.
  Fix: `private readonly string _dbName = Guid.NewGuid().ToString();` in TestApiFactory (a field so the seeding scope and the
  request share one db). User first added the field but left "TestDb" in the lambda. 15/15 pass.
- **Item 12 manual check (Nov 22):** all matched. **P2 DONE.**

## Overall
Everything in the practical works. Patterns that came up more than once (worth watching in Angular/TypeScript too):
counting `<>` brackets in long generic types, hard-coded values left in after adding a variable, a missing `$` in an
interpolated string, and pasting the token with its quotes. Most fixes needed one hint round, not code from Claude.
