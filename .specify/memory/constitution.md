<!--
SYNC IMPACT REPORT (temporary scratch for review; remove before committing)
Version change: (unversioned scaffold) -> 1.0.0 (initial ratification)
Modified principles: none (initial population of template placeholders)
Added sections: Core Principles (I-V), Technology & Security Constraints, Development Workflow & Quality Gates, Governance
Removed sections: none
Sources: StakeholderDocuments/ProjectGoals.md, AppFeatures.md, TechStack.md; user input (security, maintainability, code quality)
Deferred TODOs: none
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Default
- The backend MUST treat every subscription URL as untrusted input and MUST reject empty or whitespace-only values.
- In the MVP, the backend MUST NOT fetch any URL. Feed URLs are stored without feed validation, as permitted by ProjectGoals.md.
- From Extended-MVP onward, the backend MUST accept only absolute `http` or `https` URIs before any outbound request.
- Outbound feed requests MUST use `HttpClient` with an explicit timeout and MUST NOT follow redirects to non-`http(s)` schemes.
- Feed content MUST be rendered as plain text (title and link). Code MUST NOT pass feed content to `MarkupString` or any raw-HTML API until an HTML sanitizer is adopted.
- The app MUST bind to `localhost` by default. CORS MUST allow only the configured frontend origins and MUST NOT use wildcard origins.
- Error responses and UI messages MUST NOT expose stack traces, file paths, or internal exception text.
- Secrets, API keys, and credentials MUST NOT be committed or hardcoded. Configuration values (API base URL, ports) MUST come from configuration files.
- Rationale: the app talks to arbitrary URLs and will render third-party content, so the default posture must be restrictive.

### II. Maintainability Through Scope Discipline
- Features outside the documented MVP and Extended-MVP scope MUST NOT be implemented until AppFeatures.md and ProjectGoals.md are updated to include them.
- Backend and frontend responsibilities MUST stay separated: the backend owns subscription and feed data and exposes it through the API; the frontend owns UI state and communicates only through `HttpClient`.
- Subscription storage MUST sit behind an interface (for example, `ISubscriptionStore`) so the in-memory store can be replaced by EF Core + SQLite without changing API endpoints or UI components.
- Pages and components MUST each have a single clear responsibility. Template demo code (`Home.razor`, `Counter.razor`, `Weather.razor`) MUST be removed, as TechStack.md requires.
- Rationale: the stakeholders expect incremental growth from a proof-of-concept, so simple code with clear seams is the cheapest path to later persistence and background work.

### III. Code Quality
- Nullable reference types MUST be enabled in every project. Changed code MUST introduce zero new compiler or analyzer warnings.
- Naming MUST follow .NET conventions: PascalCase for public members and types, camelCase for locals and parameters, and an `Async` suffix on asynchronous methods.
- API endpoints MUST return accurate HTTP status codes: `400` for invalid input, and success codes for add and list operations.
- Dead code, commented-out code, and unused `using` directives MUST NOT be committed.
- Comments MUST be used only to clarify code that is not self-explanatory.
- Logic that parses feeds (Extended-MVP) MUST have automated tests using sample RSS and Atom documents stored in the repository.
- Backend subscription logic (add, list, empty-input rejection) MUST have xUnit tests once the backend project exists.
- Rationale: a small codebase stays maintainable only if the warnings, naming, and error contracts are consistent from the start.

### IV. Cross-Platform Local Operation
- Code MUST run unchanged on Windows, macOS, and Linux. File paths MUST be built with `Path.Combine`, and OS-specific APIs MUST NOT be used.
- The default ports are backend `5151` and frontend `5213`. Changing either port MUST update all four locations listed in TechStack.md (both `launchSettings.json` files, `wwwroot/appsettings.json`, and the CORS policy) in the same change.
- Backend and frontend MUST NOT depend on a specific IDE or on machine-specific paths.
- Rationale: the stakeholders explicitly target all three operating systems and a single local user.

### V. Verified Delivery
- A change is complete only when the affected build succeeds from a clean state (`dotnet clean` followed by `dotnet build`).
- The MVP acceptance criteria in ProjectGoals.md MUST be verified manually for every change that touches subscriptions or the UI.
- The local development checklist in ProjectGoals.md MUST pass before a change is reported as working.
- Rationale: the goal is a working proof-of-concept, so "it compiles" is not enough evidence of working behavior.


## Technology & Security Constraints

- The backend MUST be ASP.NET Core Web API and the frontend MUST be Blazor WebAssembly, both in C#, as defined in TechStack.md.
- Approved packages for the stated phases are: `System.ServiceModel.Syndication` (Extended-MVP parsing), EF Core with SQLite (persistence), `BackgroundService` (polling), `HtmlSanitizer` (before any HTML rendering), `HtmlAgilityPack` (feed discovery), and xUnit (tests). Any other package MUST be justified in the change description and recorded in TechStack.md.
- A package MUST NOT be added to the MVP unless a requirement in AppFeatures.md needs it.
- Dependency manifests MUST NOT pin known-vulnerable versions. Dependencies SHOULD be updated when security advisories affect them.
- No database, cloud service, or external account is part of the MVP. Introducing one MUST be treated as a scope change under Principle II.

## Development Workflow & Quality Gates

- **Before any UI feature work**: the Blazor template cleanup in TechStack.md MUST be complete and verified. Only one page may use `@page "/"`, and no template demo page may remain.
- **Before each change is committed**: the solution MUST build from a clean state with zero new warnings, all tests MUST pass, and no secrets or machine-specific settings may be staged.
- **Before each change is reported as complete**: the MVP acceptance criteria and the local development checklist in ProjectGoals.md MUST be verified, and browser DevTools MUST show no connection or CORS errors.
- **Scope gate**: every feature change MUST reference the AppFeatures.md entry it implements. Work without such an entry MUST be deferred.
- **Configuration gate**: any port or URL change MUST update all locations listed in Principle IV in the same change.
- **Review gate**: reviewers MUST check each change against Principles I through V. Any deviation MUST be explicitly justified in the change description and approved by the project owner.

## Governance

This constitution supersedes other practices in this repository. The stakeholder documents in `StakeholderDocuments/` define what the app does; this constitution defines how it is built and secured. If the two conflict, the conflict MUST be resolved by amending the affected document in the same change that introduces the conflict.

**Amendment procedure**: amendments MUST be proposed as a change to this file that includes the rationale and an updated Sync Impact Report. Amendments MUST be approved by the project owner. Any code made non-compliant by an amendment MUST be migrated in the same change or tracked as a named follow-up TODO.

**Versioning policy** (semantic versioning):
- MAJOR: removing or redefining a principle in a backward-incompatible way.
- MINOR: adding a principle or section, or materially expanding existing guidance.
- PATCH: clarifications, wording, typo fixes, and non-semantic refinements.

**Compliance review**: every pull request or self-review MUST confirm compliance with all principles and gates above. Complexity beyond the MVP MUST be justified against Principle II.

**Version**: 1.0.0 | **Ratified**: 2026-12-24 | **Last Amended**: 2026-12-24
