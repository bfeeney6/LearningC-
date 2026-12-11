# Project 2 "Workout Log", Part A

Full brief: `.docs/build-projects.md`, Project 2.
Tests lessons 52–80. You write the code; Claude reviews.

## Step 1: create the project (on the PC)

**Goal:** a new minimal-API Web API project, `WorkoutLog`, at the repo root (**not** inside `Api/`).

**Use:**
- Visual Studio, or `dotnet new webapi` **(52)**
- Minimal APIs, not controllers

**Check:** it runs, and the template's sample endpoint answers in the browser or Swagger.

## Step 2: throwaway `GET /ping`

**Goal:** `/ping/{name}?times=3` returns a JSON object built from both values.

**Use:** a route parameter **(53)**, a query parameter **(54)**, an object returned as JSON **(55)**.

**Check:** `/ping/Ben?times=3` shows JSON containing both. Then delete the endpoint.
