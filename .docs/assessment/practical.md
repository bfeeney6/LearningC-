# Checkpoint practical (Stages A + B): about 70 minutes

Rules: no copying from your old code or notes. Docs, IntelliSense and compiler errors are fine.
Do what you can; a partial attempt tells us more than skipping. Tell Claude when you're done
and it will review every file against the checklist.

---

## P1: C# console task (about 20 min)
**File:** `Practice/Program.cs` (overwrite what's there).

A library tracks loans. Build this step by step:

1. A **record** `Loan` with `string Member`, `string BookTitle`, `int DaysOut`.
2. A `List<Loan>` with exactly this data:

   | Member | BookTitle | DaysOut |
   |---|---|---|
   | ana | Dune | 10 |
   | raj | Emma | 20 |
   | ana | Ulysses | 35 |
   | cal | Beloved | 15 |
   | raj | Ivanhoe | 40 |
   | cal | Matilda | 3 |

3. A **static method** `double Fine(Loan loan)` that uses a **switch expression**:
   - 14 days or fewer: `0`
   - 15 to 30 days: `0.5` for every day **over 14**
   - more than 30 days: a flat `20`
   - If `DaysOut` is negative, **throw** an `ArgumentException`.
4. Use **LINQ** to print the overdue loans (DaysOut > 14), **most days first**, like this:
   ```
   Ivanhoe (raj) 40 days: 20.00
   Ulysses (ana) 35 days: 20.00
   Emma (raj) 20 days: 3.00
   Beloved (cal) 15 days: 0.50
   ```
5. Build a **`Dictionary<string, double>`** of total fine per member using a loop, then print it:
   ```
   ana: 20.00
   raj: 23.00
   cal: 0.50
   ```
6. Ask the user for a member name with `Console.ReadLine()` and print their total.
   If the name isn't in the dictionary, print `No fines for <name>` (no crash).
7. Add one loan with `DaysOut = -1`, call `Fine` on it inside a **try/catch**, and print the
   exception message instead of crashing.

---

## P2: API feature: book reviews (about 50 min)
**Project:** `Api` (and `Api.Tests` for the tests). Readers can review a book.

### Database
1. A new entity `Review`: `Id`, `Rating` (int), `Comment` (string, max length 500),
   `BookId` (required foreign key to Book) and a `Book` navigation property.
2. Add a `DbSet<Review>` to `BooksDbContext`, create a migration called **`AddReviews`**, apply it,
   and check the table and its FK index in SSMS.

### DTOs
3. `CreateReviewDto(int Rating, string Comment)` and
   `ReviewDto(int Id, int Rating, string Comment, string BookTitle)`.

### Endpoints
Put them in a new file **`ReviewEndpoints.cs`** as an extension method `MapReviewEndpoints`,
called from `Program.cs`. Use **one `MapGroup`** for `/books/{bookId}/reviews`, tagged `"Reviews"`.

4. **GET `/books/{bookId}/reviews`**
   - 404 if the book doesn't exist.
   - Optional query parameter `minRating`. If you get it, only return reviews with at least that rating.
   - Highest rating first.
   - Returns `ReviewDto`s built with a `Select` projection (so `BookTitle` comes from a join, not a second query).
5. **POST `/books/{bookId}/reviews`**
   - Any **logged-in** user (ben or guest). No token → 401.
   - Rating must be 1–5, otherwise **400 ProblemDetails**.
   - Book doesn't exist → 404.
   - Success → **201 Created** with Location `/books/{bookId}/reviews/{id}` and the `ReviewDto`.
   - Log an **Information** message with a **message template** (not `$"..."`) including the
     book id and the rating.
6. **DELETE `/books/{bookId}/reviews/{id}`**
   - **Admin only** (guest → 403).
   - 204 on success, 404 if the review doesn't exist **or belongs to a different book**.
7. Every endpoint has `WithSummary(...)`. Add `ProducesProblem(400)` where a 400 is possible.
   Use typed return types (`Task<Results<...>>`).

### Tests (`Api.Tests`, new file `ReviewTests.cs`, using `TestApiFactory`)
8. POST a review with **no token** → 401.
9. POST as **guest** with rating **9** → 400 (seed a book first).
10. POST as **guest** with a valid review → 201.
11. GET reviews for a book that **doesn't exist** → 404.

### Manual check
12. In Swagger: log in as guest, add two reviews to a real book, GET them with and without
    `minRating`, and try a DELETE as guest (403), then as ben (204).

---

## How it's marked
For each numbered item, Claude checks: does it work, is it the idiomatic way you were taught,
and are there any bugs (wrong status code, missing `await`, missing `return`, etc.).
