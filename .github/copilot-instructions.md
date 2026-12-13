# HisMed repository instructions

Follow the repository-wide rules in [`../AGENTS.md`](../AGENTS.md) and the mandatory engineering standard in [`../docs/hismed-engineering-standard-ar.md`](../docs/hismed-engineering-standard-ar.md).

HisMed is a .NET Modular Monolith: `src/Hosts/HIS.Api`, `src/BuildingBlocks`, and `src/Modules/{Module}`. Put code in the module that owns it and preserve existing API compatibility. The transitional decisions (shared `HISDbContext`, remaining MVC controllers, allowed Domain references) are listed in [`../docs/architecture.md`](../docs/architecture.md). New modules must own their Domain, Application, Contracts, Infrastructure, DbContext, schema, migrations, dependency registration, and endpoint mapping. Cross-module access is Contracts-only; never query another module's DbContext or tables directly.

Never place protected health information, credentials, tokens, or personal identifiers in source code, test snapshots, logs, comments, or generated documentation.

