# ADO.NET Data Access Layer

A repository built on **raw ADO.NET** (`Microsoft.Data.SqlClient`) — no ORM — showing exactly
what EF Core does under the hood.

## Highlights
- **Parameterized commands** everywhere (SQL-injection safe).
- Async `SqlConnection` / `SqlCommand` / `SqlDataReader` with `await using` for deterministic disposal.
- Manual reader-to-object mapping, `SCOPE_IDENTITY()` for new keys.

## Run it
Point the connection string at the `SalesDemo` DB (from the `sqlserver-tsql-scripts` repo), then:
```bash
dotnet run
```

## What this demonstrates
Low-level data access, the cost/benefit of ORMs vs. raw SQL, and safe parameterization — useful
when you need maximum control or performance.
