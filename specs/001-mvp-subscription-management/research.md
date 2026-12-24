# Phase 0 Research: MVP Subscription Management

## Decision: ASP.NET Core Web API and Blazor WebAssembly

**Decision**: Use ASP.NET Core Web API for add/list operations and Blazor WebAssembly for the
subscription UI.

**Rationale**: This is the approved architecture in TechStack.md and supports later persistence
and feed fetching without requiring a rewrite.

**Alternatives considered**:
- A single Blazor server application: rejected because the stakeholder architecture separates the
  frontend and API.
- A purely static frontend: rejected because the MVP requires backend-managed subscriptions.

## Decision: In-memory subscription storage

**Decision**: Store subscription entries in a process-local collection behind a store interface.

**Rationale**: ProjectGoals.md and AppFeatures.md permit memory-only storage and explicitly defer
persistence.

**Alternatives considered**:
- SQLite or another database: rejected as unnecessary MVP complexity.
- Browser-only storage: rejected because the backend is responsible for subscription data.

## Decision: Two REST operations

**Decision**: Expose `POST /api/subscriptions` and `GET /api/subscriptions`.

**Rationale**: These operations directly cover the two MVP requirements and keep the contract
small.

**Alternatives considered**:
- A combined read/write endpoint: rejected because separate operations are clearer and easier to
  test.
- Feed-specific endpoints: rejected because feed operations are outside MVP scope.

## Decision: Whitespace-only validation

**Decision**: Reject null, empty, or whitespace-only values. Do not validate URL syntax or make a
feed request.

**Rationale**: The constitution and stakeholder documents allow URL validation to be deferred.

**Alternatives considered**:
- URI syntax and scheme validation: rejected for MVP because the required behavior does not fetch
  or validate feeds.

## Resolved Clarifications

No unresolved technical clarifications remain. Duplicate entries, lost-on-restart state, and
acceptance of non-empty strings are the documented MVP assumptions.
