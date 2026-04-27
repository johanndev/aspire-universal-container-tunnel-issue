# Aspire + Scalar universal container tunnel repro

This repo reproduces a startup hang when using Aspire AppHost with Scalar and universal container networking enabled.

## Repro

1. Set environment variable in PowerShell:

```powershell
$env:ASPIRE_ENABLE_CONTAINER_TUNNEL=$true
```

2. Run:

```powershell
aspire run
```

3. Observe startup hangs indefinitely on:

```text
Starting dashboard...
```

## Notes

- AppHost uses `AddScalarApiReference()` with a project reference to `webapi`.
- When Scalar integration is removed (for example, by commenting out `AddScalarApiReference()`), the app starts and runs normally.
- If the container tunnel env var is not enabled, startup does not hang in this repro.
