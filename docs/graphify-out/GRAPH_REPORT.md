# Graph Report - Lab2CSV  (2026-12-30)

## Corpus Check
- 35 files · ~11,331 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 2, .resx 2, .user 2)

## Summary
- 311 nodes · 602 edges · 17 communities (15 shown, 2 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 59 edges (avg confidence: 0.94)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `81f53262`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- FechasForm
- Lab2CSV.Services
- Dictionary
- DatabaseService
- Fact
- Changelog
- ReportColumn
- 🩸 Lab2CSV — Exportador de Resultados Bloom
- DateRangeValidator
- SetDbPasswordCli
- ReportValueFormatterTests
- PruebaCatalog.CreateEmptyResults
- AGENTS.md — Lab2CSV
- Arquitectura — Lab2CSV
- Lab2CSV.Tests.csproj
- Graphify
- Lab2CSV.csproj

## God Nodes (most connected - your core abstractions)
1. `FechasForm` - 35 edges
2. `PreviewForm` - 22 edges
3. `Lab2CSV.Services` - 21 edges
4. `CsvParityTests` - 16 edges
5. `DatabaseService` - 15 edges
6. `AppSettingsFileTests` - 12 edges
7. `🩸 Lab2CSV — Exportador de Resultados Bloom` - 12 edges
8. `CsvReportWriter` - 9 edges
9. `AGENTS.md — Lab2CSV` - 9 edges
10. `ReportColumn` - 8 edges

## Surprising Connections (you probably didn't know these)
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Base v0.2.0 (refactor estructural)` --references--> `FechasForm`  [INFERRED]
  docs/tasklist.md → FechasForm.Designer.cs
- `Fixed` --references--> `PreviewForm`  [INFERRED]
  docs/changelog.md → PreviewForm.Designer.cs
- `Added` --references--> `AppSettingsFileTests`  [INFERRED]
  docs/changelog.md → tests/Lab2CSV.Tests/AppSettingsFileTests.cs

## Import Cycles
- None detected.

## Communities (17 total, 2 thin omitted)

### Community 0 - "FechasForm"
Cohesion: 0.08
Nodes (6): Lab2CSV, Pendiente, Tasklist — Lab2CSV, FechasForm, PreviewForm, Program

### Community 1 - "Lab2CSV.Services"
Cohesion: 0.12
Nodes (3): Lab2CSV.Models, Lab2CSV.Services, Lab2CSV.Tests

### Community 2 - "Dictionary"
Cohesion: 0.13
Nodes (8): CsvReportWriter, OutputEncoding, EncodingConfig, CsvParityTests, LegacyColumn, Header, IdPrueba, KeyFija

### Community 3 - "DatabaseService"
Cohesion: 0.13
Nodes (8): Componentes, Modelos (`Models/`), Servicios (`Services/`), UI (raíz), Base v1.0.0-preview.1, BoletaRules, ConnectionStringProvider, DatabaseService

### Community 4 - "Fact"
Cohesion: 0.16
Nodes (8): Added, Base v0.2.0 (refactor estructural), Completado, v1.0.1 (patch), v1.0.2 (patch), AppSettingsFile, AppSettingsFileTests, ConnectionStringProviderTests

### Community 5 - "Changelog"
Cohesion: 0.11
Nodes (18): Added, Added, Changed, Changed, Changed, Changed, Changelog, Fixed (+10 more)

### Community 6 - "ReportColumn"
Cohesion: 0.12
Nodes (11): ReportColumn, FixedKey, Header, TestId, ReportColumns, All, PruebaCatalog, AlphaIds (+3 more)

### Community 7 - "🩸 Lab2CSV — Exportador de Resultados Bloom"
Cohesion: 0.12
Nodes (15): Build y ejecución, Configuración, Contrato CSV, Cómo registrar o cambiar la contraseña de la base de datos, Estado actual, Estructura del proyecto, 🩸 Lab2CSV — Exportador de Resultados Bloom, Licencia (+7 more)

### Community 8 - "DateRangeValidator"
Cohesion: 0.20
Nodes (8): Added, Changed, Fixed, Security, v1.0.0-preview.1 — 2026-11-30, Tests, DateRangeValidator, DateRangeValidatorTests

### Community 11 - "PruebaCatalog.CreateEmptyResults"
Cohesion: 0.33
Nodes (3): Added, BoletaRulesTests, PruebaCatalogTests

### Community 12 - "AGENTS.md — Lab2CSV"
Cohesion: 0.20
Nodes (9): AGENTS.md — Lab2CSV, Base de datos, Build / Test / Run, Contrato CSV (crítico), Estructura, Grafo, Release, Target (+1 more)

### Community 13 - "Arquitectura — Lab2CSV"
Cohesion: 0.20
Nodes (9): Arquitectura — Lab2CSV, Catálogo de pruebas, Configuración, Contrato CSV exacto, Flujo async / cancelación (Fase 1 UI), Flujo de datos, Rareza legacy documentada, Reglas de negocio preservadas (+1 more)

### Community 14 - "Lab2CSV.Tests.csproj"
Cohesion: 0.20
Nodes (6): coverlet.collector (10.1.1), Microsoft.NET.Test.Sdk (18.12.0), xunit (2.9.3), xunit.runner.visualstudio (4.0.1), net10.0-windows, Microsoft.NET.Sdk

### Community 15 - "Graphify"
Cohesion: 0.33
Nodes (5): Archivos en `docs/graphify-out/`, Consultar el grafo, Cómo regenerarlo, Estado actual, Graphify

### Community 16 - "Lab2CSV.csproj"
Cohesion: 0.33
Nodes (5): net10.0-windows, Microsoft.NET.Sdk, Npgsql (11.0.0), System.Security.Cryptography.ProtectedData (10.0.16), System.Text.Encoding.CodePages (11.0.0)

## Knowledge Gaps
- **23 isolated node(s):** `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)`, `System.Text.Encoding.CodePages (11.0.0)`, `Microsoft.NET.Sdk` (+18 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 98 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **2 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `FechasForm` connect `FechasForm` to `Lab2CSV.Services`, `DatabaseService`, `Fact`, `Changelog`, `🩸 Lab2CSV — Exportador de Resultados Bloom`, `DateRangeValidator`, `Arquitectura — Lab2CSV`?**
  _High betweenness centrality (0.191) - this node is a cross-community bridge._
- **Are the 14 inferred relationships involving `FechasForm` (e.g. with `Flujo async / cancelación (Fase 1 UI)` and `Servicios (`Services/`)`) actually correct?**
  _`FechasForm` has 14 INFERRED edges - model-reasoned connections that need verification._
- **What connects `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)` to the rest of the system?**
  _23 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `FechasForm` be split into smaller, more focused modules?**
  _Cohesion score 0.07564102564102564 - nodes in this community are weakly interconnected._
- **Why does `PreviewForm` connect `FechasForm` to `Lab2CSV.Services`, `Dictionary`, `DatabaseService`, `Fact`, `Changelog`, `🩸 Lab2CSV — Exportador de Resultados Bloom`, `DateRangeValidator`, `PruebaCatalog.CreateEmptyResults`?**
  _High betweenness centrality (0.162) - this node is a cross-community bridge._
- **Are the 7 inferred relationships involving `PreviewForm` (e.g. with `Added` and `Fixed`) actually correct?**
  _`PreviewForm` has 7 INFERRED edges - model-reasoned connections that need verification._
- **Should `Lab2CSV.Services` be split into smaller, more focused modules?**
  _Cohesion score 0.11794871794871795 - nodes in this community are weakly interconnected._