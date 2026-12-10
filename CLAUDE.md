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

There is no test project yet.

## Structure

- `Practice/Program.cs` — the single file where all learning exercises currently live, using
  top-level statement style (no `Main` method or class wrapper).
- `prompt1.txt` — the user's original instruction describing how they want to be taught.

`Practice/bin` and `Practice/obj` are build output and can be ignored/regenerated with `dotnet build`.

## Session docs

At the end of each session, write a summary file to `.docs/sessions/YYYY-MM-DD.md` covering what
was taught/practiced that session (concepts introduced, exercises done, bugs hit and fixed). Also
copy the current `curriculum_progress.txt` into `.docs/curriculum_progress.md` as a high-level
snapshot of overall progress (this is a copy for reference, not the source of truth —
`curriculum_progress.txt` at the repo root remains that).
