# Assessment 2: Gear Hire

**Full brief:** `.docs/assessment/assessment-2.md`
**Your hints:** `.docs/assessment/results-2.md`

## Part A review (Dec 31)

**Working:**
- 3 lines load and 3 are skipped.
- The `-5` line throws, gets caught, and the load carries on.
- `GearItem` can't be created on its own.

## Now: items 1 and 2

**Ids**
- Goal: every new item gets the next number: 1, 2, 3...
- Look at: `PocketBudget/Ids.cs`. Why is `_counter` `static`?
- Hint: `Bike` and `Tent` both need an id. Which class do they share?
- Hint: what runs once each time an object is made?

**Deposit**
- Goal: bike is always 50. Tent is 2 x its daily rate.
- Your `set` only runs when something assigns a deposit. Nothing does.
- Hint: a deposit is worked out, not stored. Can a `get` do that alone?
- Hint: `GearItem` should force every kind to have one, like `Describe()`.
- Look at: `SignedAmount()` in `PocketBudget/Transaction.cs`.

**Daily rate**
- A rate of `0` is still accepted. Reread the brief's wording.

**Check:** in `Program.cs`, make a bike at 25, then a tent at 18. Print them:
- Ids 1 and 2.
- Deposits 50 and 36.
- A rate of `0` throws.

## Next: items 3 to 7 (not passing yet)

- **3:** the finished item doesn't come back to the caller.
- **4:** the interface method doesn't give back the gear.
- **4:** `gear.csv` is missing from the `GearHire` folder.
- **5:** there's no `25.0.ToMoney()`.
- **6:** `abc` closes the app. `99` shows no message.
- **7:** option 1 prints no gear.
