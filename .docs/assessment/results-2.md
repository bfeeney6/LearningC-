# Assessment 2 results (Gear Hire, set 2026-12-28)

Brief: `assessment-2.md`. Marks: 2 = alone, 1 = after a hint or review fix, 0 = missing.

| Part | Items | Score | Status |
|---|---|---|---|
| A Console: gear | 1-7 | /14 | in progress (first review Dec 31: load counts and `-5` pass, items 1-7 not finished) |
| B Console: hires | 8-14 | /14 | not started |
| C API: gear | 15-23 | /18 | not started |
| D API: hires | 24-30 | /14 | not started |
| E Tests | 31-34 | /8 | not started |
| F Explain it | 35-42 | /16 | not started |
| **Total** | 42 | **/84** | |

## Hint log

- Dec 28: asked if reading a CSV was new. Clarified the brief, **not counted as a hint**.
- Dec 29: asked why there's no `Drone` type. Clarified the brief, **not counted as a hint**.
- Dec 30: asked what "comes back through a second route" means (item 3). Clarified the brief, **not counted as a hint**.
- Dec 30: asked which class the item 3 method goes in, and where gear is stored. Clarified the brief, **not counted as hints**.
- Dec 30: got help fixing the menu `switch` (item 6): a missing `break`. Self-reported, source of help not stated. **Counted as a hint** unless it was the compiler error or docs.
- Dec 31: asked if throwing `ArgumentException` stops the program. Clarified the brief, **not counted as a hint**.
- Dec 31: the `-5` line stops the load (items 1 and 3). Pointed at where the `throw` is and the "return false" rule. **Counted as a hint.**
- Dec 31: `StackOverflowException` in the `DailyRate` setter (item 1): the setter assigns to itself. Explained why, pointed to `_amount` in Pocket Budget. **Counted as a hint.**
- Dec 31: asked how to do incremental ids (item 1). Pointed to `Ids.cs` in Pocket Budget, `static`, and the shared class. **Counted as a hint.**
- Dec 31: asked how to set the deposit for bike and tent (item 2). Said it is worked out, not stored, and every kind must have one. Pointed to `SignedAmount()`. **Counted as a hint.**
- Dec 31: first review of Part A. Told `0` is still accepted (item 1), and which checks fail in items 3-7, without causes. **Review feedback: items fixed after it score 1.**

## Looked up (allowed, no marks lost if from docs)

- Dec 29: `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` (item 3)
- Dec 29: `File.ReadAllLines("file.txt")` (item 4)

## Topics to revisit

- `switch` statements: each `case` needs a `break` (Dec 30, item 6)
- Property setters that assign to themselves: need a backing field (Dec 31, item 1; also happened in Pocket Budget)
