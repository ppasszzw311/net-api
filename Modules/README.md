# Modules

This folder contains feature modules that are built into the single `NET-API` host.

## Current Module Pattern

Each module owns the files for one business feature:

```text
Modules/<Feature>/
  Controllers/
  Data/
  Dtos/
  Models/
  Services/
  <Feature>Module.cs
  Modules.<Feature>.csproj
```

The host project references the module project and calls its registration method in `Program.cs`.

## Shared Database Access

Modules should not inject `ApplicationDbContext` directly. Instead, each data-driven module defines a small context interface in its own `Data` folder:

- `Modules.Stock.Data.IStockDbContext`
- `Modules.Nug.Data.INugDbContext`
- `Modules.TaiPower.Data.ITaiPowerDbContext`

`ApplicationDbContext` implements those interfaces in the host project. This keeps one physical database connection while letting each module only see the tables it owns.

## Infrastructure

`Infrastructure` is for cross-cutting technical capabilities that multiple modules may use but should not own, such as SignalR, file storage, external messaging, background jobs, or common integrations.

Current shared services:

- `Infrastructure.SignalR.ChatHub`
- `Infrastructure.SignalR.NotificationService`

The host calls `builder.Services.AddInfrastructure()` and maps the hub with `app.MapHub<ChatHub>("/chathub")`.

## Current Modules

- `Modules/Common`: temporary home for APIs and models that do not yet have a clearer domain boundary.
- `Modules/Stock`: stock data API.
- `Modules/LineBot`: LINE webhook and reply/push API integration.
- `Modules/Notification`: API entry point for SignalR notifications.
- `Modules/Nug`: Nug auth, user, store, and product APIs.
- `Modules/TaiPower`: TaiPower data, export, and chart APIs.

## LineBot Expansion

`Modules/LineBot` is the integration boundary for LINE webhook and reply/push APIs.

For new bot behaviors, prefer adding one of these:

- A new `IMessageStrategy` when the bot responds to a simple text trigger.
- A new `IBotMessageHandler` implementation when the bot needs a separate workflow.
- A new module when the bot belongs to a separate product/domain and should not share LineBot internals directly.

Keep controllers thin. They should receive requests, delegate work to module services, and return the response.
