# Changelog

## v1.0.0-preview.1 — 2026-11-30

Primer preview sobre la base v0.2.0. Migración de framework a .NET 10, actualización de dependencias, migración de la consulta a patrón async con cancelación cooperativa, validación de rango de fechas inline y limpieza de artefactos binarios del repositorio.

### Added

- `DateRangeValidator.cs`: clase estática de validación de rango de fechas. Expone `bool IsValid(DateTime inicio, DateTime fin)`, `DateTime GetExclusiveEnd(DateTime fin)` y `const string InvalidRangeMessage`.
- 4 tests nuevos para `DateRangeValidator` en `tests/Lab2CSV.Tests` (mismo día válido, rango invertido inválido, `GetExclusiveEnd` suma un día y descarta hora, mensaje no vacío).
- Total suite: **20 tests** (16 previos + 4 nuevos), todos pasando.
- Barra de progreso marquee y botón "Cancelar" en `FechasForm` durante la consulta.
- Artifact de publicación: `dist/v1.0.0-preview.1/win-x64` (exe framework-dependent win-x64, sin `appsettings.json` ni PDB).

### Changed

- Target framework: `net9.0-windows` → `net10.0-windows`.
- Npgsql: 10.0.1 → 11.0.0.
- `System.Text.Encoding.CodePages`: 10.0.2 → 11.0.0.
- xUnit: 2.9.2 → 2.9.3; xunit.runner.visualstudio: 2.8.2 → 4.0.1; Microsoft.NET.Test.Sdk: 17.12.0 → 18.12.0; coverlet.collector: 6.0.2 → 10.1.1.
- `DatabaseService.GenerateReport` → `GenerateReportAsync` con `CancellationToken`. Consulta async vía Npgsql; cancelación cooperativa al presionar Cancelar.
- `FechasForm` usa `GenerateReportAsync` con validación inline (`DateRangeValidator`) antes de tocar la base de datos. Sin MessageBox de advertencia en el flujo normal.
- Binarios y artefactos de build (`bin/`, `obj/`, `.vs/`) destrackeados (ya estaban en `.gitignore`, se removieron del tracking).
- `dist/v0.2.0` eliminado del repositorio.

### Fixed

- Validación de rango de fechas: `FechasForm` ahora valida `desde <= hasta` inline antes de ejecutar la consulta, evitando errores de base de datos por rango invertido.
- Cierre de ventana durante una consulta: se cancela la consulta y se bloquea el cierre hasta que termine (`FormClosing`), evitando tocar controles liberados.

### Security

- Sin cambios en el manejo de credenciales. La cadena de conexión sigue resuelta por variable de entorno o `appsettings.json` (ignorado por Git).
- **Nota**: las credenciales originales siguen en el historial Git. Rotar credenciales de PostgreSQL antes de producción.

---

## v0.2.0 — 2026-11-30

Refactor estructural del proyecto. Se extrajeron responsabilidades monolíticas en clases especializadas, se movió la configuración fuera del código fuente, se corrigió encoding y se agregó suite de tests con paridad byte-a-byte contra el comportamiento legacy.

### Added

- Suite de tests xUnit con 16 tests en `tests/Lab2CSV.Tests`:
  - `CsvParityTests`: oráculo legacy + fuzz determinista (200 iteraciones × 50 filas) que compara el CSV nuevo contra el comportamiento original de `PreviewForm`.
  - `BoletaRulesTests`: reordenamiento de hemoglobinas y transición de estado.
  - `PruebaCatalogTests`: verificación del catálogo de IDs.
  - `ReportValueFormatterTests`: formato numérico, fechas y timestamps.
- `PruebaCatalog.cs`: catálogo estático de los 11 IDs de prueba válidos.
- `BoletaRules.cs`: reglas post-query (estado final, reordenamiento de hemoglobinas).
- `ReportValueFormatter.cs`: formateo de valores de Npgsql (números, fechas, timestamps).
- `CsvReportWriter.cs`: generación de CSV con paridad byte-a-byte respecto al formato histórico.
- `ReportColumn.cs` / `ReportColumns.cs`: modelo de columnas del reporte.
- `EncodingConfig.cs`: registro thread-safe de code pages para Windows-1252.
- `ConnectionStringProvider.cs`: resolución de cadena de conexión desde variable de entorno o `appsettings.json`.
- `appsettings.Example.json`: plantilla sanitizada de configuración.
- Documentación: `AGENTS.md`, `docs/architecture.md`, `docs/changelog.md`, `docs/tasklist.md`.

### Changed

- `DatabaseService.cs` reducido: delega formateo, catálogo, reglas y CSV a sus módulos.
- Configuración movida de código hardcodeado a `appsettings.json` + variable de entorno `LAB2CSV_DB_CONNECTION`.
- `FechasForm.cs`: restauración de cursor, botón y visibilidad en bloque `finally`.
- CSV generado con encoding Windows-1252 sin BOM y terminador CRLF (verificado en tests).
- Estructura de proyecto simplificada de 3 proyectos a 1 proyecto + 1 proyecto de tests.

### Fixed

- Encoding de `FechasForm.cs`: corregido de ANSI a UTF-8 (el archivo original tenía caracteres mal codificados).
- Encoding del CSV de salida: garantizado Windows-1252 sin BOM mediante `CodePagesEncodingProvider`.
- Restauración de UI en `FechasForm`: el cursor, botón y formulario ahora se restauran incluso si la consulta falla.

### Security

- Credenciales de base de datos eliminadas del código fuente y movidas a `appsettings.json` (ignorado por Git) o variable de entorno.
- Se eliminó `repomix-output.xml` (artefacto generado) por contener la cadena de conexión histórica en texto plano; se agregó a `.gitignore` para prevenir recurrencia.
- **Nota**: las credenciales originales siguen en el historial Git. Se recomienda rotar las credenciales de PostgreSQL antes de usar esta versión en producción.
