# Graph Report - Lab2CSV  (2026-12-30)

## Corpus Check
- 38 files · ~12,473 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 2, .resx 2, .user 2)

## Summary
- 334 nodes · 647 edges · 16 communities (15 shown, 1 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 67 edges (avg confidence: 0.94)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `d1658eba`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- FechasForm
- Lab2CSV.Services
- Fact
- Dictionary
- DatabaseService
- AppSettingsFileTests
- Changelog
- ConnectionStringProvider.ApplyPassword
- ReportColumn
- 🩸 Lab2CSV — Exportador de Resultados Bloom
- Lab2CSV.Tests.csproj
- Arquitectura — Lab2CSV
- ConsoleWindow
- Graphify
- CliArgs.IsSetDbPassword
- Lab2CSV.csproj

## God Nodes (most connected - your core abstractions)
1. `FechasForm` - 38 edges
2. `PreviewForm` - 24 edges
3. `Lab2CSV.Services` - 24 edges
4. `CsvParityTests` - 16 edges
5. `DatabaseService` - 15 edges
6. `AppSettingsFileTests` - 12 edges
7. `🩸 Lab2CSV — Exportador de Resultados Bloom` - 12 edges
8. `AGENTS.md — Lab2CSV` - 10 edges
9. `CsvReportWriter` - 9 edges
10. `ReportColumn` - 8 edges

## Surprising Connections (you probably didn't know these)
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `PreviewForm`  [INFERRED]
  docs/changelog.md → PreviewForm.Designer.cs
- `Added` --references--> `AppSettingsFileTests`  [INFERRED]
  docs/changelog.md → tests/Lab2CSV.Tests/AppSettingsFileTests.cs
- `Contrato CSV (crítico)` --references--> `CsvParityTests`  [INFERRED]
  AGENTS.md → tests/Lab2CSV.Tests/CsvParityTests.cs
- `Flujo async / cancelación (Fase 1 UI)` --references--> `FechasForm`  [INFERRED]
  docs/architecture.md → FechasForm.Designer.cs

## Import Cycles
- None detected.

## Communities (16 total, 1 thin omitted)

### Community 0 - "FechasForm"
Cohesion: 0.05
Nodes (27): AGENTS.md — Lab2CSV, Base de datos, Build / Test / Run, Cierre al exportar (v1.0.4), Contrato CSV (crítico), Estructura, Grafo, Release (+19 more)

### Community 1 - "Lab2CSV.Services"
Cohesion: 0.10
Nodes (4): Lab2CSV.Models, Lab2CSV.Services, Lab2CSV.Tests, Lab2CSV

### Community 2 - "Fact"
Cohesion: 0.12
Nodes (7): Flujo async / cancelación (Fase 1 UI), Added, ReportValueFormatter, BoletaRulesTests, DateRangeValidatorTests, PruebaCatalogTests, ReportValueFormatterTests

### Community 3 - "Dictionary"
Cohesion: 0.13
Nodes (8): CsvReportWriter, OutputEncoding, EncodingConfig, CsvParityTests, LegacyColumn, Header, IdPrueba, KeyFija

### Community 4 - "DatabaseService"
Cohesion: 0.15
Nodes (6): Componentes, Modelos (`Models/`), Servicios (`Services/`), UI (raíz), BoletaRules, DatabaseService

### Community 5 - "AppSettingsFileTests"
Cohesion: 0.16
Nodes (5): v1.0.2 (patch), AppSettingsFile, DpapiPasswordProtector, SetDbPasswordCli, AppSettingsFileTests

### Community 6 - "Changelog"
Cohesion: 0.09
Nodes (22): Added, Added, Added, Changed, Changed, Changed, Changed, Changed (+14 more)

### Community 7 - "ConnectionStringProvider.ApplyPassword"
Cohesion: 0.18
Nodes (7): Added, Changed, Fixed, Security, v1.0.1 — 2026-12-30, ConnectionStringProvider, ConnectionStringProviderTests

### Community 8 - "ReportColumn"
Cohesion: 0.12
Nodes (11): ReportColumn, FixedKey, Header, TestId, ReportColumns, All, PruebaCatalog, AlphaIds (+3 more)

### Community 9 - "🩸 Lab2CSV — Exportador de Resultados Bloom"
Cohesion: 0.12
Nodes (15): Build y ejecución, Configuración, Contrato CSV, Cómo registrar o cambiar la contraseña de la base de datos, Estado actual, Estructura del proyecto, 🩸 Lab2CSV — Exportador de Resultados Bloom, Licencia (+7 more)

### Community 10 - "Lab2CSV.Tests.csproj"
Cohesion: 0.20
Nodes (6): coverlet.collector (10.1.1), Microsoft.NET.Test.Sdk (18.12.0), xunit (2.9.3), xunit.runner.visualstudio (4.0.1), net10.0-windows, Microsoft.NET.Sdk

### Community 11 - "Arquitectura — Lab2CSV"
Cohesion: 0.22
Nodes (8): Arquitectura — Lab2CSV, Catálogo de pruebas, Configuración, Contrato CSV exacto, Flujo de datos, Rareza legacy documentada, Reglas de negocio preservadas, Visión general

### Community 13 - "Graphify"
Cohesion: 0.33
Nodes (5): Archivos en `docs/graphify-out/`, Consultar el grafo, Cómo regenerarlo, Estado actual, Graphify

### Community 14 - "CliArgs.IsSetDbPassword"
Cohesion: 0.40
Nodes (3): v1.0.3 (patch), CliArgs, CliArgsTests

### Community 15 - "Lab2CSV.csproj"
Cohesion: 0.33
Nodes (5): net10.0-windows, Microsoft.NET.Sdk, Npgsql (11.0.0), System.Security.Cryptography.ProtectedData (10.0.16), System.Text.Encoding.CodePages (11.0.0)

## Knowledge Gaps
- **23 isolated node(s):** `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)`, `System.Text.Encoding.CodePages (11.0.0)`, `Microsoft.NET.Sdk` (+18 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 103 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **1 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `FechasForm` connect `FechasForm` to `Lab2CSV.Services`, `Fact`, `DatabaseService`, `Changelog`, `ConnectionStringProvider.ApplyPassword`, `🩸 Lab2CSV — Exportador de Resultados Bloom`?**
  _High betweenness centrality (0.220) - this node is a cross-community bridge._
- **Are the 17 inferred relationships involving `FechasForm` (e.g. with `Cierre al exportar (v1.0.4)` and `Flujo async / cancelación (Fase 1 UI)`) actually correct?**
  _`FechasForm` has 17 INFERRED edges - model-reasoned connections that need verification._
- **What connects `net10.0-windows`, `Npgsql (11.0.0)`, `System.Security.Cryptography.ProtectedData (10.0.16)` to the rest of the system?**
  _23 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `FechasForm` be split into smaller, more focused modules?**
  _Cohesion score 0.052600818234950324 - nodes in this community are weakly interconnected._
- **Why does `PreviewForm` connect `FechasForm` to `Lab2CSV.Services`, `Fact`, `Dictionary`, `DatabaseService`, `Changelog`, `ConnectionStringProvider.ApplyPassword`, `🩸 Lab2CSV — Exportador de Resultados Bloom`?**
  _High betweenness centrality (0.163) - this node is a cross-community bridge._
- **Are the 9 inferred relationships involving `PreviewForm` (e.g. with `Cierre al exportar (v1.0.4)` and `Added`) actually correct?**
  _`PreviewForm` has 9 INFERRED edges - model-reasoned connections that need verification._
- **Should `Lab2CSV.Services` be split into smaller, more focused modules?**
  _Cohesion score 0.09805735430157261 - nodes in this community are weakly interconnected._