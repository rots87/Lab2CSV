# Tasklist — Refactor Lab2CSV

## Completado

- [x] Extracción de catálogo de pruebas a `PruebaCatalog.cs`
- [x] Extracción de reglas de negocio a `BoletaRules.cs`
- [x] Extracción de formateo de valores a `ReportValueFormatter.cs`
- [x] Extracción de escritura CSV a `CsvReportWriter.cs` (con paridad byte-a-byte)
- [x] Extracción de modelo de columnas a `ReportColumn.cs` / `ReportColumns.cs`
- [x] Configuración externa: `ConnectionStringProvider.cs` con variable de entorno + `appsettings.json`
- [x] Encoding explícito: `EncodingConfig.cs` + `CodePagesEncodingProvider`
- [x] `appsettings.json` ignorado por Git; `appsettings.Example.json` como plantilla
- [x] Restauración de UI en `finally` de `FechasForm` (cursor, botón, visibilidad)
- [x] Build: 0 errores, 0 warnings
- [x] Tests xUnit: 16/16 pasando (oráculo legacy + fuzz determinista 200×50)
- [x] Documentación base creada (AGENTS.md, docs/architecture.md, docs/changelog.md)
- [x] Eliminación de `repomix-output.xml` (contenía credencial histórica) y regla agregada a `.gitignore`

## Pendiente

- [x] Gate auditor (QA + Security + dependency-audit): **PASS — 2026-11-30**. Evidencia: build 0 err/0 warn; tests 16/16; CsvParityTests 5/5 (oráculo legacy independiente + fuzz 200×50 + bytes sin BOM, cp1252); SQL `GenerateReport`/`MarcarOrdenesComoProcesadas` idéntico a HEAD; delegación pura en PruebaCatalog/ReportValueFormatter/BoletaRules/ConnectionStringProvider; sin secretos en tracked (`git grep` limpio, `appsettings.json` ignorado raíz y `bin/`); `appsettings.Example.json` solo placeholders; sin paquetes vulnerables (Npgsql 10.0.1, CodePages 10.0.2, xunit 2.9.2); `repomix-output.xml` eliminado e ignorado. Riesgos residuales documentados: credencial en historial Git (rotar, changelog.md:41), CSV injection y `#` sin comillas aceptados por paridad.
- [x] Commit inicial del refactor: `5e43cd5` (local, sin push)
- [ ] Docs finales (manual-usuario.md, manual-tecnico.md, summary.md): **EN CURSO**
- [ ] Generar grafo graphify: **PENDIENTE**
- [ ] Tag de versión en el repositorio: **PENDIENTE**
