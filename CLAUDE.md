# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Purpose of this repo

This is a personal C# learning sandbox, not a product codebase. The user is learning C# from
scratch (per `prompt1.txt`) and wants to progress **one new concept at a time**:

- This is a comprehensive, ordered fundamentals course — progress sequentially through topics.
- `Practice/Program.cs` is scratch space for practicing worked examples only. It is **not** a
  record of curriculum progress and must not be read to infer what's already been taught — its
  contents get overwritten/reused across exercises. Curriculum progress is tracked in
  claude-mem/auto-memory instead.
- When introducing a new concept, don't bundle it with other unexplained new concepts.
- After explaining a concept, give the user something small to practice in `Program.cs` rather
  than writing large amounts of code for them.
- Prefer explaining *why* a line of code works over silently rewriting it.

## Commands

The project is `Practice/Practice.csproj` (.NET 10, console app, top-level statements in
`Program.cs`).

```
dotnet run --project Practice      # build and run
dotnet build Practice              # build only
```

The current API is `WorkoutLog/` (.NET 10, minimal APIs, https://localhost:7014):

```
dotnet run --project WorkoutLog --launch-profile https
dotnet test WorkoutLogTests
```

The user normally runs the API and tests from Visual Studio (`WorkoutLog/WorkoutLog.slnx`).

## Structure

- `Practice/Program.cs` — scratch file for small C# exercises, using top-level statement style
  (no `Main` method or class wrapper).
- `Api/`, `Api.Tests/` — the Stage B learning API (books and authors) and its tests.
- `PocketBudget/` — Project 1, console app (finished).
- `WorkoutLog/`, `WorkoutLogTests/` — Project 2, the Workout Log API and its tests (finished). It is
  the backend for Stage C (Angular).
- `workout-web/` — the Angular app, created in the first Stage C lesson.
- The local folder must not have `#` in its name: it breaks Angular's dev server.
- `prompt1.txt` — the user's original instruction describing how they want to be taught.

`Practice/bin` and `Practice/obj` are build output and can be ignored/regenerated with `dotnet build`.

## Syncing between PC and phone

The repo lives on GitHub (`origin`, branch `main`). Work happens on both the PC and the phone.

- **Start of every session:** `git pull` so you're on the latest work.
- **End of every session (wrap-up):** commit and push to `main`. If pushing to `main` is blocked,
  push the session branch, then merge it into `main` and push that.
- Commit messages: short, e.g. `Item 25 Step A: Points.cs`.

## Phone sessions (Claude app / cloud)

Detect: env var `CLAUDE_CODE_REMOTE=true`. The user is on a phone, often for 5–15 minutes.
There is **no auto-memory** here; the repo is the only memory. Where we are lives in
`curriculum_progress.txt` and `.docs/current-step.md`.

- **Replies must fit a phone screen:** max ~8 short lines. No tables. Small code blocks only.
- **The user types code in chat.** Put it into the file *exactly as typed*, even with mistakes,
  then build/run and show the output or error. Then explain, per the teach skill. Don't fix it for them.
- **Small steps.** One step of `.docs/current-step.md` per session is fine. Split big steps.
- **Phone-friendly extras** if the user wants a break from typing code:
  - "Quiz me": 3 quick questions on already-taught topics (one at a time).
  - "Predict the output": show 5–10 lines of code, the user guesses, then run it.
- `.NET 10` is installed by `.claude/hooks/setup-dotnet.sh`. If `dotnet` isn't found, say so in one
  line and switch to quiz/predict mode instead.
- **Wrap-up:** also add a line to the session file saying it was a phone session,
  and put the "where we are / what's next" line there instead of auto-memory. Then commit and push.

## Session docs

At the end of each session, write a summary file to `.docs/sessions/YYYY-MM-DD.md` covering what
was taught/practiced that session (concepts introduced, exercises done, bugs hit and fixed). Also
copy the current `curriculum_progress.txt` into `.docs/curriculum_progress.md` as a high-level
snapshot of overall progress (this is a copy for reference, not the source of truth —
`curriculum_progress.txt` at the repo root remains that).
