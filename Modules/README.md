# Modules

This folder contains feature modules that are built into the single NET-API host.

## Current module pattern

Each module should own its controllers, DTOs, services, and module registration:

```text
Modules/<Feature>
├─ Controllers
├─ Dtos
├─ Services
├─ Models
└─ <Feature>Module.cs
```

The host project should reference the module project and call its registration method in `Program.cs`.

## LineBot expansion

`Modules/LineBot` is the integration boundary for LINE webhook and reply/push APIs.

For new bot behaviors, prefer adding one of these:

- A new `IMessageStrategy` when the bot responds to a simple text trigger.
- A new `IBotMessageHandler` implementation when the bot needs a separate workflow.
- A new module when the bot belongs to a separate product/domain and should not share LineBot internals directly.

Keep the controller thin. It should receive webhook events, delegate message handling, and send the response back to LINE.
