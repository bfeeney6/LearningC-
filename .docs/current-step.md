# Item 25: Value vs reference demo (option 9)

Last item of Project 1!

## Step A: two types, same shape

New file: `PocketBudget/Points.cs`

**Goal:** one `struct` and one `class`, both holding X and Y.

**Use:**
- `namespace PocketBudget;`
- `public struct PointS` with `int X` and `int Y` properties
- `public class PointC` with the same two properties

**Check:** it builds.

## Step B: copy and change (case "9")

**Goal:** show that copying a struct copies the data,
but copying a class copies only the reference.

**Steps:**
- Make `a` as a `PointS` with X = 1 (use an object initializer).
- `b = a;` then set `b.X = 99;`
- Print `a.X`.
- Do the same with `PointC` (`c`, then `d = c`).

**Before running, guess:** what will each `X` print?

**Check:**
```
struct a.X = 1
class  c.X = 99
```
