# Agent UI

Phase 5 first-party module `dev.murchalka.agent-ui`.

The repository is independently buildable and released as a signed immutable Module Bundle. Its public wire contract is `agent-ui.document@1`; stateful operations use the bound `storage.records` provider.

## Build

```bash
dotnet restore Murchalka.AgentUi.slnx --configfile NuGet.Config
dotnet build Murchalka.AgentUi.slnx --configuration Release --no-restore
dotnet test --solution Murchalka.AgentUi.slnx --configuration Release --no-build --no-restore
```

Tags in canonical `vX.Y.Z` form run validation and publish immutable release artifacts.

