# AGENTS.md — Lab2CSV
## Build / Test / Run
```
dotnet build Lab2CSV.sln
dotnet test Lab2CSV.sln
dotnet run --project Lab2CSV.csproj
```
En Linux/macOS el build requiere `-p:EnableWindowsTargeting=true` (TFM `net10.0-windows`).
`dotnet test` solo corre en Windows: el testhost hereda `net10.0-windows` y no arranca en Linux.
Publicación: `dotnet publish Lab2CSV.csproj -c Release -r win-x64 -p:SelfContained=false -p:PublishSingleFile=true -p:EnableWindowsTargeting=true -o dist/v1.0.5/win-x64`
## Target
.NET 10 (`net10.0-windows`).
## Base de datos
PostgreSQL vía Npgsql 11.0.0 (no SQL Server). Cadena: variable `LAB2CSV_DB_CONNECTION` > `appsettings.json` (`Database:ConnectionString`) > error claro. `appsettings.json` ignorado por Git; plantilla en `appsettings.Example.json`. La contraseña se registra cifrada con DPAPI (CurrentUser, solo Windows) en `Database:PasswordEncrypted` mediante `Lab2CSV.exe --set-db-password`; la variable `LAB2CSV_DB_CONNECTION` sigue teniendo prioridad si está definida. `appsettings.json` no se copia ni se publica en build/publish (el artifact solo lleva `appsettings.Example.json`); `Lab2CSV.exe --set-db-password` corre en la misma consola del shell (`OutputType=Exe`) con pausa y errores visibles; la contraseña se lee sin eco (fallback `ReadLine` si stdin redirigido); al abrir la GUI se oculta la consola exclusiva (`user32!ShowWindow`). Salida determinista (v1.0.5): `ReportQuery` ordena por `OTDE.fecha_recepcion, OT.id, PO.id, PR.id, RN.id, RA.id` y la precedencia entre pruebas de una misma orden se resuelve en `Services/PruebaSelection.cs` (`Resolver`): una prueba válida gana (`StdoBoleta=A`, `FechaRechazo=#NULL#`); si todas son rechazadas gana `R` con el nombre de la prueba de menor `PO.id` (empate: menor `PR.id`).
## Contrato CSV (crítico)
27 columnas fijas, Windows-1252 sin BOM, CRLF, cabeceras entre comillas, `#NULL#` sin comillas. No cambiar formato sin tests de paridad (`CsvParityTests`).
## Tests
38/38 xUnit. Logging no implementado; errores vía `MessageBox`.
## Estructura
`Services/` (lógica), `Models/` (columnas del reporte), `tests/Lab2CSV.Tests` (38 tests), raíz = WinForms UI.
## Release
`dist/v1.0.5/win-x64` — exe framework-dependent single-file (~2,82 MB), requiere .NET 10 Desktop Runtime. `dist/` está ignorado por Git: el artifact no se versiona.
## Cierre al exportar (v1.0.4)
Exportación exitosa: `PreviewForm` fija `DialogResult = OK` y se `Close()`; `FechasForm` detecta el OK y cierra la app en su `finally` sin re-mostrarse. Errores de exportación y `Atrás`/Cancelar no cierran (flujo anterior). No se usa `Application.Exit()`.
## Grafo
El grafo de Graphify vive en `docs/graphify-out/` (graph.json, graph.html, GRAPH_REPORT.md). Se regenera desde la raíz con `graphify update .` y luego se mueve `graphify-out` a `docs/` (el comando no acepta `--out`). Ver `docs/graphify/README.md`.
