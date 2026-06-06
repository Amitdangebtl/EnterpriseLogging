# Enterprise.Logging

Centralised configurable logging API for .NET applications.

## Supported Providers

- Console
- KQL / Fabric Eventhouse / Azure Data Explorer
- MongoDB
- SQL Server
- ClickHouse

## Key Concept

Consumer applications only call:

```csharp
await logger.WriteAsync(logEvent);
```

The consumer does not need to know whether logs are written to SQL Server, MongoDB, KQL, or ClickHouse.

## Configure Provider

Edit `Config/logging.json`:

```json
"Provider": "KQL"
```

Allowed values:

- `Console`
- `KQL`
- `MongoDB`
- `SQLServer`
- `ClickHouse`

## Enable / Disable Log Levels

```json
"EnabledLevels": [
  "Information",
  "Warning",
  "Event",
  "Error",
  "Critical"
]
```

Remove `Warning`, `Event`, or `Error` from the list to disable that log type.

## Create Storage Objects

Run scripts from the `Scripts` folder:

- SQL Server: `sqlserver_application_logs.sql`
- KQL: `kql_application_logs.kql`
- ClickHouse: `clickhouse_application_logs.sql`
- MongoDB indexes: `mongodb_indexes.js`

## Sample App

Run:

```bash
cd SampleApp
dotnet run
```
