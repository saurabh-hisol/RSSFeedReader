# Implementation Plan: MVP Subscription Management

**Branch**: `001-mvp-subscription-management` | **Date**: 2026-12-24 | **Spec**: [spec.md](./spec.md)

## Summary

Build a local, single-user MVP with a Blazor WebAssembly UI and an ASP.NET Core Web API. The
backend exposes add and list operations backed by an in-memory store, and the frontend provides
the input, validation feedback, empty state, and updated subscription list. No feed is fetched or
parsed.

## Technical Context

**Language/Version**: C# on the current stable .NET SDK.

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, HttpClient, and xUnit.

**Storage**: In-memory process collection; lost when the backend stops.

**Testing**: xUnit unit and integration tests for subscription behavior and API contracts.

**Target Platform**: Local ASP.NET Core backend and browser-hosted Blazor WebAssembly frontend on
Windows, macOS, or Linux.

**Project Type**: Web application with separate frontend and backend projects.

**Performance Goals**: Add and list operations complete quickly enough for the user to see each
result within the stated 30-second first-attempt criterion.

**Constraints**: No feed network operations, persistence, authentication, feed parsing, or
production-scale infrastructure. Backend port 5151 and frontend port 5213 are the local defaults.

**Scale/Scope**: One local user and a small in-memory subscription collection.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- MVP scope is limited to add and list subscriptions: PASS.
- The backend does not fetch or validate feed content: PASS.
- Backend and frontend responsibilities are separated: PASS.
- The in-memory store is behind an interface for future replacement: PASS.
- Local ports and CORS configuration are explicit and coordinated: PASS.
- Template demo pages are removed before UI feature work: PASS.
- Builds and tests run from a clean state: PASS.
- No external package is required beyond project and test templates: PASS.

## Project Structure

### Documentation (this feature)

```text
specs/001-mvp-subscription-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
```

### Source Code (repository root)

```text
backend/
├── RSSFeedReader.Api/
│   ├── Models/
│   ├── Services/
│   ├── Properties/
│   └── Program.cs
└── RSSFeedReader.Api.Tests/

frontend/
└── RSSFeedReader.UI/
    ├── Pages/
    ├── Layout/
    ├── Services/
    └── wwwroot/

specs/001-mvp-subscription-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
```

**Structure Decision**: Use a web application split into `backend/` and `frontend/`, matching the
stakeholder architecture and the separate API/UI responsibilities.

## Complexity Tracking

No constitution violations require justification.
