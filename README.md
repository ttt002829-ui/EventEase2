# EventEase

A small .NET 8 Blazor Web App for discovering local events, registering a demo profile, and tracking attendance.

## Run locally

Install the .NET 8 SDK, then run:

```sh
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run`. No external database is required.

## Included

- Reusable `EventCard` with typed event data and two-way attendance binding.
- Routes for the home page, event listing, event details, registration, and profile; unknown event IDs show a not-found state.
- Data-annotation validation for name, email, password length, and password confirmation.
- Scoped in-memory session and attendance state.
- Responsive layout and reduced-motion support.

## Demo limitations

Registration and session state are intentionally in-memory and scoped to a Blazor Server circuit. Passwords are validated but never saved or used for authentication. This sample is not production identity, durable storage, or payment infrastructure.

## GitHub

After authenticating with GitHub CLI, create and push a public repository from this folder:

```sh
gh auth login
gh repo create EventEase --public --source=. --remote=origin --push
```

See [COPILOT_SUMMARY.md](COPILOT_SUMMARY.md) for the requested development reflection.