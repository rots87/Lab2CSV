# Tasklist — Lab2CSV

## Completado

### Base v0.2.0 (refactor estructural)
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
- [x] Gate auditor (QA + Security + dependency-audit): **PASS — 2026-11-30** (v0.2.0)
- [x] Commit inicial del refactor: `5e43cd5` (local, sin push)

### Base v1.0.0-preview.1
- [x] Migración de target framework: `net9.0-windows` → `net10.0-windows`
- [x] Actualización de dependencias: Npgsql 11.0.0, CodePages 11.0.0, xUnit 2.9.3, runner 4.0.1, Test SDK 18.12.0, coverlet 10.1.1
- [x] Limpieza de artefactos: `bin/`, `obj/`, `.vs/` destrackeados (ya estaban en `.gitignore`, se removieron del tracking)
- [x] Eliminación de `dist/v0.2.0` del repositorio
- [x] Fase 0 backend: `GenerateReportAsync` con `CancellationToken` en `DatabaseService`
- [x] Fase 0 backend: `DateRangeValidator` con 4 tests nuevos (total 20/20)
- [x] Fase 1 UI: `FechasForm` con `GenerateReportAsync`, barra marquee, botón Cancelar, validación inline `desde <= hasta`, sin MessageBox de advertencia
- [x] Artifact de publicación: `dist/v1.0.0-preview.1/win-x64` (exe framework-dependent win-x64, sin `appsettings.json` ni PDB)
- [x] Guard de cierre durante consulta: `FormClosing` cancela y bloquea hasta terminar
- [x] Documentación actualizada: README.md, AGENTS.md, docs/architecture.md, docs/changelog.md, docs/tasklist.md

## Pendiente

- [x] Gate auditor (QA + Security + dependency-audit) para v1.0.0-preview.1: **PASS — 2026-11-30**. Evidencia: build 0 err/0 warn; tests 20/20; CsvParityTests 5/5 (oráculo legacy hardcodeado independiente de `ReportColumns.All` + fuzz 200×50 + bytes sin BOM, cp1252); `ReportQuery`/`MarkProcessedSql` idénticos a base `d3b0437` (extracción a constantes), `ProcessRow` idéntico, `GenerateReport` sync conservado; `FechasForm` solo `GenerateReportAsync` con validación `desde <= hasta`, `GetExclusiveEnd` +1 día, marquee, Cancelar y guard `FormClosing`; artefacto `dist/v1.0.0-preview.1/win-x64` con exactamente 3 archivos, FileVersion 1.0.0.0, SHA-256 `F67E6176…FB880E`, 0 credenciales (solo símbolos Npgsql y placeholders `TU_*`); `dist/v0.2.0` eliminado; pubxml → `net10.0-windows`; 0 paquetes vulnerables; sin secretos en tracked, `appsettings.json` ignorado; `bin/obj/.vs` sin tracking.
- [x] Commit final de v1.0.0-preview.1: `e11de5b` (local, sin push)
- [x] Tag `v1.0.0-preview.1`: local, creado al cerrar esta versión
- [ ] Docs finales (manual-usuario.md, manual-tecnico.md, summary.md): **PENDIENTE**
- [ ] Generar grafo graphify: **PENDIENTE**
- [ ] v1.0.0 estable (requiere 100% tasklist completado): **PENDIENTE**
