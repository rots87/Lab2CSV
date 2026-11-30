# AGENTS.md — Lab2CSV
## Build / Test / Run
```
dotnet build Lab2CSV.sln
dotnet test Lab2CSV.sln
dotnet run --project Lab2CSV.csproj
```
## Target
.NET 10 (`net10.0-windows`).
## Base de datos
PostgreSQL vía Npgsql 11.0.0 (no SQL Server). Cadena: variable `LAB2CSV_DB_CONNECTION` > `appsettings.json` (`Database:ConnectionString`) > error claro. `appsettings.json` ignorado por Git; plantilla en `appsettings.Example.json`.
## Contrato CSV (crítico)
27 columnas fijas, Windows-1252 sin BOM, CRLF, cabeceras entre comillas, `#NULL#` sin comillas. No cambiar formato sin tests de paridad (`CsvParityTests`).
## Tests
20/20 xUnit. Logging no implementado; errores vía `MessageBox`.
## Estructura
`Services/` (lógica), `Models/` (columnas del reporte), `tests/Lab2CSV.Tests` (20 tests), raíz = WinForms UI.
## Release
`dist/v1.0.0-preview.1/win-x64` — exe framework-dependent, requiere .NET 10 Desktop Runtime.
