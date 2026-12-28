# Stage C: Angular, setup

**Done:** Project 2 (Workout Log API).

## First: rename the folder

1. Close Visual Studio, VS Code and Claude.
2. In File Explorer, rename `LearningC#` to `LearningCSharp`.
3. Open Claude in the new folder and type `/teach`.

**Why:** the `#` breaks Angular's dev server.

## Step A: create and run an Angular app

**Goal:** see Angular's start page in your browser.

In a terminal, in the `LearningCSharp` folder:

```
ng new workout-web --defaults
cd workout-web
ng serve
```

- `ng` is the Angular command-line tool, like `dotnet` for .NET.
- `ng new` creates the project. It takes a minute or so.
- `ng serve` builds and runs it, like `dotnet run`.
- `workout-web` is the app's name.

**Check:** http://localhost:4200 shows "Hello, workout-web".

Press Ctrl+C in the terminal to stop it.

## Next: Step B

- A short look at which files matter.
