# AGENTS.md — Lab2CSV
## Build / Test / Run
```
dotnet build Lab2CSV.sln
dotnet test Lab2CSV.sln
dotnet run --project Lab2CSV.csproj
```
## Base de datos
PostgreSQL vía Npgsql 10.x (no SQL Server). Cadena: variable `LAB2CSV_DB_CONNECTION` > `appsettings.json` (`Database:ConnectionString`) > error claro. `appsettings.json` ignorado por Git; plantilla en `appsettings.Example.json`.
## Contrato CSV (crítico)
27 columnas fijas, Windows-1252 sin BOM, CRLF, cabeceras entre comillas, `#NULL#` sin comillas. No cambiar formato sin tests de paridad (`CsvParityTests`).
## Logging
No implementado. Errores se muestran vía `MessageBox`.
## Estructura
`Services/` (lógica), `Models/` (columnas del reporte), `tests/Lab2CSV.Tests` (xUnit, 16 tests), raíz = WinForms UI.
