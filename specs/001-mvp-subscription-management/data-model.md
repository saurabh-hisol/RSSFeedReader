# Data Model: MVP Subscription Management

## Subscription

Represents one feed address supplied by the user.

| Field | Type | Required | Validation |
| --- | --- | --- | --- |
| URL | text | Yes | Must not be null, empty, or whitespace-only |

The MVP does not parse or normalize the URL. Leading and trailing whitespace may be trimmed for
storage, but the submitted non-empty text is otherwise retained.

## Subscription List

Represents the in-memory collection of subscriptions in the running backend process.

| Attribute | Type | Behavior |
| --- | --- | --- |
| Entries | ordered or unordered collection | Contains zero or more subscriptions |
| Lifetime | process lifetime | Empty when the backend starts; lost when the backend stops |
| Duplicates | permitted | The MVP does not define duplicate prevention |

## State Transitions

1. Initial state: the subscription list is empty.
2. Add: a valid non-whitespace entry creates a subscription.
3. List: all current entries are returned without removing or modifying them.
4. Restart: the collection returns to the initial empty state.
