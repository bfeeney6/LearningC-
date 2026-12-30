# Assessment 2: Gear Hire

Build a small hire shop: a console app, then an API with tests.
It covers lessons 1-80. Do one part at a time, over as many sittings as you like.

## Rules
- **Not allowed:** your old code (except the list below), session notes, or AI-written code.
- **Allowed:** Microsoft docs, IntelliSense, compiler errors, the debugger.
- **Stuck for 15 minutes?** Ask Claude for a hint. It gets logged, not punished.
- **Finished a part?** Tell Claude. It gets reviewed before you start the next one.

## Setup code you can copy (no marks lost)
Nobody learns these by heart. Copy them from Project 2, then change the names to fit.

| What | Copy from |
|---|---|
| Swagger Authorize button (the whole `AddOpenApi(...)` block) | `WorkoutLog/Program.cs` |
| JWT checking (from `var key =` to the end of `AddJwtBearer`) | `WorkoutLog/Program.cs` |
| Making the token (from `var key =` to `CreateToken`) | `WorkoutLog/AuthEndpoints.cs` |
| Fake database for tests (the whole file) | `WorkoutLogTests/TestApiFactory.cs` |

You should still be able to say roughly what each one does.
Copy only these pieces. Write everything around them yourself.

## Marking (each numbered item)
- **2** = works, and you did it alone
- **1** = works after a hint or a review fix
- **0** = missing or not working

| Score | Meaning |
|---|---|
| 85%+ | Solid. Start Angular. |
| 65-84% | Recap the weak topics, then Angular. |
| Under 65% | More C# practice first. |

---

# Part A: console app: the shop's gear (items 1-7)

**Project:** new console app, `GearHire/`. One type per file, all in a namespace.

**Data:** make a file `gear.csv`. The columns are type, name, daily rate, stock.
The shop only has bikes and tents, so any other type is a bad line.
Copy it exactly, including the spaces and the bad lines:

```
bike, Road Bike ,25,3
tent,Family Tent,18,4
bike,Kids Bike,12.5,1
drone,Mini Drone,40,1
tent,Solo Tent,abc,2
tent,Old Tent,-5,1
```

1. **`GearItem`**: nobody can create a plain `GearItem`, only a specific kind.
   - Has an id, name, daily rate and stock.
   - Ids count up automatically: 1, 2, 3...
   - A daily rate of 0 or less throws an `ArgumentException`.
2. **`Bike` and `Tent`** are kinds of `GearItem`.
   - Every kind must work out its own deposit. Bike: 50. Tent: 2 x daily rate.
   - Every kind can describe itself. Tent adds ` [dry before return]` to the normal text.
3. **One line to one item:** a method that takes a line and returns `true` or `false`.
   - The finished item comes back through a second route, not the return value.
   - Bad lines return `false`. They never crash the app.
4. **Loading:** an interface `IGearSource` with one async method that gives back all the gear.
   - `CsvGearSource` implements it by reading the file.
   - Print how many lines loaded and how many were skipped.
   - If the file is missing, show a friendly message. Don't crash.
5. **Money:** `25.0.ToMoney()` gives `"25.00"`. Use it everywhere you print money.
6. **Menu:** shows at least once, and repeats until the user picks 0.
   - Typing `abc` or `99` shows a message and the menu again.
7. **Menu option 1** lists the gear, numbered.

**Check:**
```
Loaded 3, skipped 3
1. Road Bike 25.00/day, stock 3, deposit 50.00
2. Family Tent 18.00/day, stock 4, deposit 36.00 [dry before return]
3. Kids Bike 12.50/day, stock 1, deposit 50.00
```

---

# Part B: console app: hiring and reports (items 8-14)

8. **`Hire`**: holds the customer, the item, the number of days and a status.
   - Two hires with the same values count as equal.
   - The status can only be `Out` or `Returned`.
9. **Price:** a method using a switch expression.
   - 1-2 days: full price. 3-6 days: 10% off. 7 or more: 20% off.
   - 0 days or fewer throws.
10. **Menu option 2, hire:** ask for customer, item number and days.
    - Stock goes down by 1.
    - Bad item number, bad days, or no stock: a clear message, and nothing changes.
11. **Receipt:** each hire is added to the end of `receipts.txt`.
    - Several lines of text, written as one raw string literal.
    - Includes a random 4-digit reference number.
12. **Menu option 3, report:**
    - Total per customer, highest first.
    - The number of hires and the total income, both returned by **one** method.
    - The longest hire. With no hires yet, print `No hires yet`.
13. **Menu option 4, search:** write one `Filter` method that works on a list of **any** type.
    - The caller passes in the rule.
    - Use it twice: gear under a price the user types, and hires of 3 or more days.
14. **Menu option 5, tents only:** loop over all the gear and print only the tents.
    - Decide by the object's type, not its name.

**Check:** hire these: ana, Road Bike, 3 days. raj, Family Tent, 7 days. ana, Kids Bike, 2 days.
```
raj: 100.80
ana: 92.50
Hires: 3, income: 193.30
Longest: raj, Family Tent, 7 days
```
Then hire Kids Bike again: it's out of stock.

---

# Part C: API: gear (items 15-23)

**Project:** new Web API, `GearHireApi/`, with its own database `GearHireDb`.
Use a fresh, plain `GearItem` entity here. No bikes and tents, no inheritance.

15. **Database:** `GearItem` has an id, name (max 100), daily rate and stock.
    - First migration applied. No connection string in any committed file.
16. **GET `/gear`**: optional `search` on the name, `sortBy` (name or rate), and paging.
    - A page below 1, or a page size outside 1-50, gives 400.
17. **GET `/gear/{id}`**: 200 or 404.
18. **POST `/gear`**: 201 with a Location header.
    - Name required and max 100, rate 1-500, stock 0-100. Otherwise 400.
19. **PUT `/gear/{id}`**: 204 or 404.
20. **GET `/gear/cheap?max=20`**: written in raw SQL, and safe from SQL injection.
21. **Login:** `POST /auth/login` returns a JWT. Users: `ben` (Admin) and `guest` (User).
    - The signing key is not in any committed file.
    - Only an admin can POST or PUT gear. No token: 401. Guest: 403.
    - Token code can be copied. Marked on: the login check, roles, locks and where the key lives.
22. **Setup:** endpoints in their own files and grouped, entities never returned directly.
    - Unhandled errors return ProblemDetails.
    - CORS allows `http://localhost:4200`, read from config.
23. **Docs:** Swagger shows a summary and the possible error codes for each endpoint,
    and has an Authorize button (copy the button code).

---

# Part D: API: hires (items 24-30)

24. **Database:** a `Hire` has an id, customer name, start date, days, and returned (yes/no).
    - Each hire belongs to one gear item.
    - Second migration: `AddHires`.
25. **POST `/gear/{id}/hires`**: any logged-in user.
    - The customer name comes from the token, not the body.
    - The most days allowed is `Hire:MaxDays` in config, set to 30. The app won't start without it.
    - Gear missing: 404. Bad days: 400. No stock: 409. Success: 201, and stock goes down by 1.
26. **GET `/hires/{id}`**: shows the gear's name and the total price. Same price rules as Part B.
27. **POST `/hires/{id}/return`**: 204, and stock goes up by 1.
    - Not found: 404. Already returned: 409.
28. **DELETE `/gear/{id}`**: admin only. 204 or 404.
    - If it has any hires: 409, and nothing is deleted.
29. **GET `/stats`**: number of hires, total income, and the most-hired item's name.
    - The work happens in its own service, not in the endpoint.
    - With no hires it still returns 200.
30. **Logging:** Information when something is hired, Warning when there's no stock.
    - Both include the gear id as a named value.

---

# Part E: tests (items 31-34)

**Project:** `GearHireApi.Tests/`. The tests must never touch your real database.

31. **Unit tests, price:** 2, 3, 6 and 7 days, plus 0 days throws.
32. **Unit tests, stats service:** one with hires, one with none.
33. **Integration tests, gear:** POST with no token (401), as guest (403), as admin with a
    bad rate (400), as admin with good data (201).
34. **Integration tests, hires:** a good hire lowers the stock. No stock gives 409.

---

# Part F: explain it (items 35-42)

Answer in your own words, 1-3 lines each, in chat. No looking anything up.

35. You copy a struct and change the copy. What happens to the original? And with a class?
36. `var x = 5; x = "five";` What happens, and why?
37. A `try` throws halfway through. What runs, and in what order?
38. What's the difference between `out` and `ref`?
39. Singleton, scoped, transient: what's the difference? Which one is a DbContext, and why?
40. In your PUT you never told EF Core to update the row. How did it know?
41. When does a LINQ query on the database actually run?
42. What does `await` do for a web server that's waiting on SQL Server?

---

**Total: 42 items, 84 marks.** Results go in `.docs/assessment/results-2.md`.
