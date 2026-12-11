---
name: phone-ide
description: Act as the user's "IDE in chat" on a phone (cloud) session, so they can write code without seeing the files. Shows files on request, saves code exactly as typed, reviews the logic, and pushes so the laptop gets it. Use when the user is on their phone and wants to code, says "phone mode", "show me <file>", or asks to edit a file from the phone. Use alongside the teach skill.
---

# Phone IDE

The user is on a phone. They can't see the repo. You are their editor.
Teaching rules still come from the `teach` skill. This skill covers the editing workflow.

## Start

1. `git fetch origin main` and merge it, so you have the laptop's latest work.
2. Read `curriculum_progress.txt`, latest `.docs/sessions/*.md`, `.docs/current-step.md`.
3. Say in 2–3 lines: the current step, and the file it's in.
4. Show the step's **goal** in short bullets (from `current-step.md`). Don't give the answer.

## Commands the user can type

- **"show <file>"**: print the file in a code block, with line numbers if it's over 15 lines.
  For big files, show only the part that matters (e.g. one `case`) and say which lines.
- **"files"**: list the files in the current project folder.
- **"where am I"**: the step, the file, and what's left.
- **Typed code**: they'll often say where it goes ("in Points.cs", "case 9").
  If it's unclear where it goes, ask in one line.

## Phone code editor (preferred)

A private claude.ai page the user types code into. No GitHub sign-in needed.
- Link: https://claude.ai/artifact/8jCiFHQHq8JNarLNfTP4a6 (slug `3e946d1b-f478-4518-89b4-2039408e997b`)
- Page source: `editor.html` in this folder. Republish it with publish_files if you change it.
- Data lives in the page's db (artifact db tools: `db_list`, `db_get`, `db_write`):
  - `files/<id>`: `{path, content, order, by}`. id = path with non-word chars as `_`,
    e.g. `PocketBudget/Points.cs` → `PocketBudget_Points_cs`. `order` 0 shows first.
    `by` is `"claude"` when you write it, `"you"` when the user saved it.
  - `meta/step`: `{text}`, the current task, shown under "Task". Keep it short.
- **Start of session:** write each file the step needs, from the repo, to `files/`.
  Writes to an existing doc need `ifVersion` (from `db_list`). Add any new file empty.
  Update `meta/step` with the step's goal and hints, then give the user the link.
- **"check it":** `db_list files`, and for each doc with `by: "you"`, write its `content`
  to the repo file at `path` **exactly** (keep the user's mistakes). Then review it per
  the teach skill, then commit and push as below.

## When the user edits on GitHub instead

The user may edit in a browser editor (github.dev or the GitHub site) and commit to `main`.
When they say "check <file>" or "I pushed": `git fetch origin main`, merge it, then
review that file's latest change (`git diff` against the previous commit) per the teach skill.

## When the user types code

1. Put it into the file **exactly as typed**, mistakes included. Phone typos count too.
   Don't fix anything yet.
2. Show the changed part of the file (a few lines around the edit), so they can "see" it.
3. If .NET is available, build it and show the error or output. If not, say "not built".
4. Review the logic, per the teach skill: point at what's wrong and why.
   Let them type the fix. Fix it yourself only if they ask.

## Saving to the laptop

- After each finished step: commit with a short message (e.g. `Item 25 Step A: Points.cs`).
- Push the session branch. Then merge it into `main` and push `main`
  (see "Syncing between PC and phone" in `CLAUDE.md`).
- Say in one line: "Pushed. `git pull` on the laptop to get it."

## Keep it phone-sized

- Max ~8 short lines per reply. No tables.
- Show small bits of code, never whole long files unless asked.
- At wrap-up, follow the teach skill, and note in the session file that this was a phone session.
