# Changelog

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
