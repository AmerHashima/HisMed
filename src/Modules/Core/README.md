# HIS Core module

The module mirrors the ERP modular structure while remaining owned by HIS.

- `HIS.Core.Domain`: core master-data entities.
- `HIS.Core.Application`: use cases and `ICoreDbContext`.
- `HIS.Core.Contracts`: public DTOs and reference contracts.
- `HIS.Core.Infrastructure`: SQL Server persistence and Minimal API composition.

`AppLookup` belongs to the ReferenceData module, which the host registers separately. Core-owned tables use the `core` schema and a separate migration history.
