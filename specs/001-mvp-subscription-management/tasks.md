# Tasks: MVP Subscription Management

**Input**: Design documents under [specs/001-mvp-subscription-management](./)

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [data-model.md](./data-model.md),
[contracts/openapi.yaml](./contracts/openapi.yaml), [research.md](./research.md)

**Tests**: The constitution requires xUnit coverage for backend add, list, and empty-input behavior.
Tests are written first within the affected user-story phases.

## Phase 1: Setup (Shared Infrastructure)

- [X] T001 Create the backend and frontend directories from the implementation plan at backend/ and frontend/
- [X] T002 Create the ASP.NET Core Web API project at backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
- [X] T003 [P] Create the Blazor WebAssembly project at frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
- [X] T004 [P] Create the xUnit backend test project at backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj
- [X] T005 Remove Blazor template demo pages Home.razor, Counter.razor, and Weather.razor from frontend/RSSFeedReader.UI/Pages/
- [X] T006 Remove demo navigation links and keep one root subscription page route in frontend/RSSFeedReader.UI/Layout/NavMenu.razor

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Shared API, storage, configuration, and template cleanup that block every user story

- [X] T007 Enable nullable reference types and treat warnings consistently in backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj and frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
- [X] T008 Define the Subscription model with `Id` and `Url` fields in backend/RSSFeedReader.Api/Models/Subscription.cs
- [X] T009 Define the in-memory store abstraction and process-local implementation for Subscription.List Entries from data-model.md in backend/RSSFeedReader.Api/Services/ISubscriptionStore.cs and backend/RSSFeedReader.Api/Services/InMemorySubscriptionStore.cs
- [X] T010 Register the store and configure JSON and CORS for only the local frontend origin in backend/RSSFeedReader.Api/Program.cs
- [X] T011 Configure the API base URL at frontend/RSSFeedReader.UI/wwwroot/appsettings.json and use it in frontend/RSSFeedReader.UI/Program.cs
- [X] T012 Configure backend and frontend local ports in backend/RSSFeedReader.Api/Properties/launchSettings.json and frontend/RSSFeedReader.UI/Properties/launchSettings.json
- [X] T013 [P] Add service and API test references to backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj

**Checkpoint**: Foundation ready; both user stories can begin

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: A local user can submit a feed URL and have it added to the session subscription list

**Independent Test**: Start with an empty list, submit a non-empty URL, and verify that the URL is
stored and returned as a created subscription while whitespace-only input returns 400

### Tests for User Story 1

- [X] T014 [P] [US1] Add store tests for the required Subscription.URL and session lifecycle in backend/RSSFeedReader.Api.Tests/InMemorySubscriptionStoreTests.cs, cited to data-model.md `Subscription.URL`
- [X] T015 [P] [US1] Add API contract tests for POST and whitespace-only 400 behavior in backend/RSSFeedReader.Api.Tests/SubscriptionsApiTests.cs, cited to data-model.md `Subscription.URL` and contracts/openapi.yaml

### Implementation for User Story 1

- [X] T016 [US1] Implement whitespace rejection and trimmed storage for Subscription.URL in backend/RSSFeedReader.Api/Services/InMemorySubscriptionStore.cs, cited to data-model.md `Subscription.URL`
- [X] T017 [US1] Implement POST /api/subscriptions with 201 and 400 responses in backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs
- [X] T018 [P] [US1] Add the subscription input service that calls POST and preserves a clear API failure in frontend/RSSFeedReader.UI/Services/SubscriptionService.cs
- [X] T019 [US1] Add the subscription form and validation message to frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: User Story 1 is independently functional and the add flow can be demonstrated

---

## Phase 4: User Story 2 - View Subscriptions (Priority: P1)

**Goal**: A local user can see the empty state or all subscriptions added during the running session

**Independent Test**: With no entries, verify the empty state; add entries through the API or UI,
then verify GET and the page show all session entries and update immediately after an add

### Tests for User Story 2

- [X] T020 [P] [US2] Add API contract tests for GET /api/subscriptions and the empty array response in backend/RSSFeedReader.Api.Tests/SubscriptionsControllerTests.cs
- [X] T021 [P] [US2] Add integration coverage for list retention and immediate UI-visible refresh in backend/RSSFeedReader.Api.Tests/SubscriptionsControllerTests.cs

### Implementation for User Story 2

- [X] T022 [US2] Implement GET /api/subscriptions in backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs
- [X] T023 [P] [US2] Add list loading and error state to frontend/RSSFeedReader.UI/Services/SubscriptionService.cs
- [X] T024 [US2] Implement the subscription list and empty state in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [X] T025 [US2] Wire a successful add to immediately reload the list in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: Both user stories now work independently and together

---

## Phase 5: Polish & Cross-Cutting Concerns

- [X] T026 [P] Verify cleanup leaves only MVP pages and exactly one @page "/" route in frontend/RSSFeedReader.UI/Pages/
- [X] T027 [P] Verify CORS, launch ports, and API base URL match across the backend and frontend configuration files
- [X] T028 Run the complete xUnit test project from backend/RSSFeedReader.Api.Tests/
- [X] T029 Run dotnet clean and dotnet build for the backend and frontend projects
- [X] T030 Run all manual scenarios in specs/001-mvp-subscription-management/quickstart.md
- [X] T031 Review the implementation against the security and scope gates in .specify/memory/constitution.md

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup (Phase 1) has no dependencies and can start immediately
- Foundational (Phase 2) depends on Setup and blocks all user stories
- User Story 1 (Phase 3) depends on Foundational
- User Story 2 (Phase 4) depends on Foundational and integrates with the US1 UI and store
- Polish (Phase 5) depends on both user stories

### User Story Dependencies

- US1: independent after Foundational
- US2: uses the Subscription store and API foundations but should remain independently testable

### Within Each User Story

- Tests are written before implementation and must fail before their implementation task
- Store/model work precedes endpoints
- Backend implementation precedes frontend integration
- The story checkpoint is validated before advancing

---

## Parallel Opportunities

- T003 and T004 can run in parallel with T002
- T013 can run parallel with the foundational source tasks after project creation
- T014 and T015 can run in parallel
- T018 can run in parallel with T017 after the API contract is known
- T020 and T021 can run in parallel
- T023 can run in parallel with T022
- T026 and T027 can run in parallel

## Parallel Example: User Story 1

```text
T014: Add InMemorySubscriptionStore tests
T015: Add POST /api/subscriptions contract tests
T018: Implement frontend SubscriptionService
```

## Implementation Strategy

### MVP First (User Story 1)

1. Complete Setup
2. Complete Foundational
3. Complete US1 add flow
4. Stop and validate the add flow independently
5. Use US1 as the deployable MVP increment

### Incremental Delivery

1. Complete Setup and Foundational
2. Complete US1 and validate it
3. Complete US2 and validate list behavior
4. Run polish and quickstart validation

## Notes

- Tasks marked [P] affect different files or have no dependency on incomplete tasks
- [US1] and [US2] map work to the specification's independently testable stories
- Every task includes an exact file path or repository path
