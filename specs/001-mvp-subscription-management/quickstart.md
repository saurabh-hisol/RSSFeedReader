# Quickstart: Validate MVP Subscription Management

## Prerequisites

- A supported .NET SDK
- A browser
- PowerShell

## Defaults

- Backend URL: `http://localhost:5151`
- Frontend URL: `http://localhost:5213`
- API base URL: `http://localhost:5151/api/`

## Build and Run

1. Build the solution cleanly.
2. Start the backend project.
3. Configure the frontend API base URL to the backend URL.
4. Allow the frontend origin in the backend CORS policy.
5. Start the frontend project.
6. Open the frontend URL in a browser.

## Validation Scenarios

### Add and view one subscription

1. Open the app with no subscriptions.
2. Enter `https://devblogs.microsoft.com/dotnet/feed/`.
3. Submit the form.
4. Confirm the URL appears in the list without a page refresh.

### Add a second subscription

1. Enter another non-empty URL.
2. Submit the form.
3. Confirm both subscriptions are visible.

### Reject whitespace

1. Enter spaces only.
2. Submit the form.
3. Confirm no subscription is added and a validation message is visible.

### Verify session-only storage

1. Add a subscription.
2. Stop and restart the backend.
3. Confirm the list is empty again.

### Verify no feed requests

1. Add a subscription.
2. Observe network activity.
3. Confirm the app does not request the submitted feed URL.

See [openapi.yaml](./contracts/openapi.yaml) and [data-model.md](./data-model.md) for the contract
and data details.
