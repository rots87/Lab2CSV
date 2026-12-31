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

### v1.0.1 (patch)
- [x] UI: par `Generar Reporte` + `Cancelar` centrado en `FechasForm` con recentrado en resize
- [x] UI: `PreviewForm` 1,5× (`1200×675`) con tamaño fijo (`FixedSingle`, sin maximizar) y centrado en pantalla
- [x] CLI `Lab2CSV.exe --set-db-password` con cifrado DPAPI (CurrentUser) en `Database:PasswordEncrypted`
- [x] `ConnectionStringProvider.ApplyPassword` + error accionable si el placeholder no está cifrado
- [x] Tests: 8 nuevos (`AppSettingsFileTests` 3 + `ConnectionStringProviderTests` 5) — suite **29/29**
- [x] Artifact `dist/v1.0.1/win-x64` (exe ~2,82 MB + `README.txt` + plantilla); `dist/v1.0.0*` intactos
- [x] Docs: README.md, AGENTS.md, docs/changelog.md y grafo graphify actualizados a v1.0.1
- [x] Gate auditor: **PASS — 2026-12-30** (v1.0.1). Commit `chore(release): v1.0.1`, tag anotado `v1.0.1` (local, sin push)

### v1.0.2 (patch)
- [x] CLI `--set-db-password` con consola propia (`AllocConsole`), fallback a `ReadLine` si stdin redirigido, pausa antes de cerrar y errores visibles
- [x] `appsettings.json` deja de copiarse/publicarse en build/publish; el artifact solo incluye `appsettings.Example.json`
- [x] `AppSettingsFile` tolera comentarios y coma final; error claro ante claves duplicadas o `Database` no-objeto sin sobrescribir el archivo
- [x] Tests: 3 nuevos (`AppSettingsFileTests`) — suite **32/32**
- [x] Artifact `dist/v1.0.2/win-x64` (exe 2.820.275 B + `README.txt` + plantilla); `dist/v1.0.1`/`v1.0.0`/`preview.1` intactos
- [x] Docs: README.md, AGENTS.md, docs/changelog.md y grafo graphify actualizados a v1.0.2
- [x] Gate auditor: **PASS — 2026-12-30** (v1.0.2). Commit `chore(release): v1.0.2`, tag anotado `v1.0.2` (local, sin push)

### v1.0.3 (patch)
- [x] CLI `--set-db-password` en la misma consola del shell: `OutputType=Exe` (con `WinExe` no se adjuntaba consola y `IsInputRedirected` era `true`, omitiendo el prompt)
- [x] Contraseña leída **sin eco** (Backspace corrige, Enter confirma, Esc cancela); fallback `Console.ReadLine` si stdin redirigido (pipe)
- [x] Nuevos `Services/CliArgs.cs` (`IsSetDbPassword`, evaluado en `Program.cs` antes de WinForms) y `Services/ConsoleWindow.cs` (oculta la consola exclusiva de la GUI vía `user32!ShowWindow`)
- [x] Tests: 2 nuevos (`CliArgsTests`) — suite **34/34**
- [x] Artifact `dist/v1.0.3/win-x64` (exe 2.820.275 B + `README.txt` + plantilla); `dist/v1.0.2`/`v1.0.1`/`v1.0.0`/`preview.1` intactos
- [x] Docs: README.md, AGENTS.md, docs/changelog.md y grafo graphify actualizados a v1.0.3
- [x] Gate auditor: **PASS — 2026-12-30** (v1.0.3). Commit `chore(release): v1.0.3`, tag anotado `v1.0.3` (local, sin push)

### v1.0.4 (patch)
- [x] Cierre limpio al exportar: `PreviewForm` fija `DialogResult.OK` + `Close()` en éxito (error no cierra); `FechasForm` cierra la app en `finally` sin re-mostrarse; `Atrás`/Cancelar intactos; sin `Application.Exit()`
- [x] Paridad CSV verificada interfaz anterior vs nueva: 4719 filas, 27 columnas, cp1252/CRLF sin BOM, `Boleta` única; solo difieren orden de filas y `Update` (`#NULL#`→`X`); única diferencia de campo `Edad` boleta `2634237` (2→0) por cambio de dato en BD, no de código
- [x] Tests: suite sin cambios — **34/34**; build 0 err/0 warn
- [x] `Lab2CSV.csproj` → 1.0.4 / FileVersion 1.0.4.0 / AssemblyVersion 1.0.0.0
- [x] Artifact `dist/v1.0.4/win-x64` (exe 2.820.275 B + `README.txt` + plantilla); `dist/v1.0.3` y anteriores intactos
- [x] `.gitignore`: `docs/test/` ignorado (datos de laboratorio locales); docs: README.md, AGENTS.md, docs/architecture.md, docs/changelog.md y grafo graphify actualizados a v1.0.4
- [x] Gate auditor: **PASS — 2026-12-30** (v1.0.4). Commit `chore(release): v1.0.4`, tag anotado `v1.0.4` (local, sin push)

### v1.0.5 (patch)
- [x] Exportación determinista: `ReportQuery` con `ORDER BY OTDE.fecha_recepcion, OT.id, PO.id, PR.id, RN.id, RA.id` + `PO.id AS po_id`; precedencia explícita en nuevo `Services/PruebaSelection.cs` (`Resolver`: válida gana → `A`/`FechaRechazo=#NULL#`; todas rechazadas → `R` con nombre de menor `PO.id`, empate menor `PR.id`); aplicado en `GenerateReport`/`GenerateReportAsync` vía `AplicarDecisiones`
- [x] Evidencia: boleta `2652287` dejaba de alternar `"Rechazada Mx Insuficiente"`/`"Rechazada Mx Sobresaturada"` entre `docs/test/resultados2.csv` y `resultados3.csv`
- [x] Tests: 4 nuevos (`PruebaSelectionTests`) — suite **38/38**
- [x] `Lab2CSV.csproj` → 1.0.5 / FileVersion 1.0.5.0 / AssemblyVersion 1.0.0.0
- [x] Artifact `dist/v1.0.5/win-x64` (exe 2.828.467 B + `README.txt` 2.121 B + plantilla); `dist/` ignorado por Git
- [x] Docs: README.md, AGENTS.md, docs/architecture.md, docs/changelog.md y grafo graphify actualizados a v1.0.5
- [x] Gate auditor: **PASS — 2026-12-30** (v1.0.5). Commit `chore(release): v1.0.5`, tag anotado `v1.0.5` (local, sin push)

## Pendiente

_(Todo lo listado quedó cerrado el 2026-12-30 con la promoción a v1.0.0; se conserva el detalle como registro.)_

- [x] Gate auditor (QA + Security + dependency-audit) para v1.0.0-preview.1: **PASS — 2026-11-30**. Evidencia: build 0 err/0 warn; tests 20/20; CsvParityTests 5/5 (oráculo legacy hardcodeado independiente de `ReportColumns.All` + fuzz 200×50 + bytes sin BOM, cp1252); `ReportQuery`/`MarkProcessedSql` idénticos a base `d3b0437` (extracción a constantes), `ProcessRow` idéntico, `GenerateReport` sync conservado; `FechasForm` solo `GenerateReportAsync` con validación `desde <= hasta`, `GetExclusiveEnd` +1 día, marquee, Cancelar y guard `FormClosing`; artefacto `dist/v1.0.0-preview.1/win-x64` con exactamente 3 archivos, FileVersion 1.0.0.0, SHA-256 `F67E6176…FB880E`, 0 credenciales (solo símbolos Npgsql y placeholders `TU_*`); `dist/v0.2.0` eliminado; pubxml → `net10.0-windows`; 0 paquetes vulnerables; sin secretos en tracked, `appsettings.json` ignorado; `bin/obj/.vs` sin tracking.
- [x] Commit final de v1.0.0-preview.1: `e11de5b` (local, sin push)
- [x] Tag `v1.0.0-preview.1`: **NO creado**. Verificado con `git tag -l` (vacío): el repositorio no tiene ningún tag, por lo que esta línea era incorrecta. La referencia real de la versión preview es el commit `e11de5b` (message `chore(release): v1.0.0-preview.1`), con `85c5703` como cierre documental. No se recrea retroactivamente para no falsear la historia; el primer tag existente es `v1.0.0`.
- [x] Docs finales: `README.md` actualizado a v1.0.0 (21/21 tests, notas de entorno Linux/Windows, `dist/` ignorado), `docs/changelog.md` con entrada `v1.0.0 — 2026-12-30`, `docs/architecture.md` vigente y `docs/graphify/README.md` reescrito. **No se crearon `manual-usuario.md` / `manual-tecnico.md` / `summary.md`**: se consideró que README.md + architecture.md cubren el contenido y duplicar documentación genera deriva. Cerrado 2026-12-30.
- [x] Grafo graphify generado: `graphify update .` (graphify 0.9.105) → **252 nodos, 456 aristas, 16 comunidades**, bajo `docs/graphify-out/` (`graph.json`, `graph.html`, `GRAPH_REPORT.md`, `manifest.json`). Procedimiento documentado en `docs/graphify/README.md`. Cerrado 2026-12-30.
- [x] **v1.0.0 estable**: promoción desde `1.0.0-preview.1` (bump SemVer por fin de fase de preview, sin cambios de API del contrato CSV). Commit `chore(release): v1.0.0`, tag anotado `v1.0.0`, artifact `dist/v1.0.0/win-x64`. Tasklist al 100 %. Cerrado 2026-12-30.
