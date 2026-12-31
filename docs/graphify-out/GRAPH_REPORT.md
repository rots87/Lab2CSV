# Graph Report - Lab2CSV  (2026-12-30)

## Corpus Check
- 40 files · ~13,629 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 2, .resx 2, .user 2)

## Summary
- 357 nodes · 707 edges · 19 communities (16 shown, 3 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 80 edges (avg confidence: 0.93)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `3195f40b`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- FechasForm
- Lab2CSV.Services
- Fact
- Dictionary
- DatabaseService
- Tests
- Changelog
- ReportColumn
- 🩸 Lab2CSV — Exportador de Resultados Bloom
- PruebaCatalog.CreateEmptyResults
- PruebaSelection.Resolver
- ReportValueFormatterTests
- AGENTS.md — Lab2CSV
- Arquitectura — Lab2CSV
- Lab2CSV.Tests.csproj
- SetDbPasswordCli.RegisterPassword
- ConsoleWindow
- Graphify
- Lab2CSV.csproj

## God Nodes (most connected - your core abstractions)
1. `FechasForm` - 38 edges
2. `Lab2CSV.Services` - 26 edges
3. `PreviewForm` - 24 edges
4. `DatabaseService` - 16 edges
5. `CsvParityTests` - 16 edges
6. `AppSettingsFileTests` - 12 edges
7. `🩸 Lab2CSV — Exportador de Resultados Bloom` - 12 edges
8. `PruebaRowDecision` - 11 edges
9. `AGENTS.md — Lab2CSV` - 10 edges
10. `CsvReportWriter` - 9 edges

## Surprising Connections (you probably didn't know these)
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `PreviewForm`  [INFERRED]
  docs/changelog.md → PreviewForm.Designer.cs
- `Fixed` --references--> `PruebaRowDecision`  [INFERRED]
  docs/changelog.md → Services/PruebaSelection.cs
- `Added` --references--> `AppSettingsFileTests`  [INFERRED]
  docs/changelog.md → tests/Lab2CSV.Tests/AppSettingsFileTests.cs

## Import Cycles
- None detected.

## Communities (19 total, 3 thin omitted)

### Community 0 - "FechasForm"
Cohesion: 0.06
Nodes (15): Lab2CSV, Changed, Fixed, v1.0.4 — 2026-12-30, Verified, Base v0.2.0 (refactor estructural), Completado, Pendiente (+7 more)

### Community 1 - "Lab2CSV.Services"
Cohesion: 0.11
Nodes (3): Lab2CSV.Models, Lab2CSV.Services, Lab2CSV.Tests

### Community 2 - "Fact"
Cohesion: 0.13
Nodes (10): Added, Changed, Fixed, Security, v1.0.1 — 2026-12-30, v1.0.2 (patch), AppSettingsFile, ConnectionStringProvider (+2 more)

### Community 3 - "Dictionary"
Cohesion: 0.13
Nodes (8): CsvReportWriter, OutputEncoding, EncodingConfig, CsvParityTests, LegacyColumn, Header, IdPrueba, KeyFija

### Community 4 - "DatabaseService"
Cohesion: 0.15
Nodes (7): Componentes, Modelos (`Models/`), Servicios (`Services/`), UI (raíz), Base v1.0.0-preview.1, BoletaRules, DatabaseService

### Community 5 - "Tests"
Cohesion: 0.12
Nodes (11): Added, Changed, Fixed, Security, v1.0.0-preview.1 — 2026-11-30, v1.0.3 (patch), Tests, CliArgs (+3 more)

### Community 6 - "Changelog"
Cohesion: 0.11
Nodes (18): Added, Added, Added, Added, Changed, Changed, Changed, Changed (+10 more)

### Community 7 - "ReportColumn"
Cohesion: 0.12
Nodes (11): ReportColumn, FixedKey, Header, TestId, ReportColumns, All, PruebaCatalog, AlphaIds (+3 more)

### Community 8 - "🩸 Lab2CSV — Exportador de Resultados Bloom"
Cohesion: 0.12
Nodes (15): Build y ejecución, Configuración, Contrato CSV, Cómo registrar o cambiar la contraseña de la base de datos, Estado actual, Estructura del proyecto, 🩸 Lab2CSV — Exportador de Resultados Bloom, Licencia (+7 more)

### Community 9 - "PruebaCatalog.CreateEmptyResults"
Cohesion: 0.21
Nodes (7): Added, Changed, Fixed, Security, v0.2.0 — 2026-11-30, BoletaRulesTests, PruebaCatalogTests

### Community 10 - "PruebaSelection.Resolver"
Cohesion: 0.29
Nodes (6): BoletaStatusDecision, PacienteOverride, StdoBoleta, PruebaRowDecision, PruebaSelection, PruebaSelectionTests

### Community 12 - "AGENTS.md — Lab2CSV"
Cohesion: 0.18
Nodes (10): AGENTS.md — Lab2CSV, Base de datos, Build / Test / Run, Cierre al exportar (v1.0.4), Contrato CSV (crítico), Estructura, Grafo, Release (+2 more)

### Community 13 - "Arquitectura — Lab2CSV"
Cohesion: 0.20
Nodes (9): Arquitectura — Lab2CSV, Catálogo de pruebas, Configuración, Contrato CSV exacto, Flujo async / cancelación (Fase 1 UI), Flujo de datos, Rareza legacy documentada, Reglas de negocio preservadas (+1 more)

### Community 14 - "Lab2CSV.Tests.csproj"
Cohesion: 0.20
Nodes (6): coverlet.collector (10.1.1), Microsoft.NET.Test.Sdk (18.12.0), xunit (2.9.3), xunit.runner.visualstudio (4.0.1), net10.0-windows, Microsoft.NET.Sdk

### Community 17 - "Graphify"
Cohesion: 0.33
Nodes (5): Archivos en `docs/graphify-out/`, Consultar el grafo, Cómo regenerarlo, Estado actual, Graphify

### Community 18 - "Lab2CSV.csproj"
Cohesion: 0.33
Nodes (5): net10.0-windows, Microsoft.NET.Sdk, Npgsql (11.0.0), System.Security.Cryptography.ProtectedData (10.0.16), System.Text.Encoding.CodePages (11.0.0)

## Knowledge Gaps
- **25 isolated node(s):** `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)`, `System.Text.Encoding.CodePages (11.0.0)`, `Microsoft.NET.Sdk` (+20 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 107 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **3 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `FechasForm` connect `FechasForm` to `Lab2CSV.Services`, `Fact`, `DatabaseService`, `Tests`, `🩸 Lab2CSV — Exportador de Resultados Bloom`, `PruebaCatalog.CreateEmptyResults`, `AGENTS.md — Lab2CSV`, `Arquitectura — Lab2CSV`?**
  _High betweenness centrality (0.204) - this node is a cross-community bridge._
- **Are the 17 inferred relationships involving `FechasForm` (e.g. with `Cierre al exportar (v1.0.4)` and `Flujo async / cancelación (Fase 1 UI)`) actually correct?**
  _`FechasForm` has 17 INFERRED edges - model-reasoned connections that need verification._
- **What connects `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)` to the rest of the system?**
  _25 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `FechasForm` be split into smaller, more focused modules?**
  _Cohesion score 0.06382978723404255 - nodes in this community are weakly interconnected._
- **Why does `PreviewForm` connect `FechasForm` to `Lab2CSV.Services`, `Fact`, `Dictionary`, `DatabaseService`, `Tests`, `Changelog`, `🩸 Lab2CSV — Exportador de Resultados Bloom`, `PruebaCatalog.CreateEmptyResults`, `AGENTS.md — Lab2CSV`?**
  _High betweenness centrality (0.149) - this node is a cross-community bridge._
- **Are the 9 inferred relationships involving `PreviewForm` (e.g. with `Cierre al exportar (v1.0.4)` and `Added`) actually correct?**
  _`PreviewForm` has 9 INFERRED edges - model-reasoned connections that need verification._
- **Should `Lab2CSV.Services` be split into smaller, more focused modules?**
  _Cohesion score 0.10887949260042283 - nodes in this community are weakly interconnected._