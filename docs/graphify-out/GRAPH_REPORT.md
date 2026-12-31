# Graph Report - Lab2CSV  (2026-12-30)

## Corpus Check
- 30 files · ~8,757 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 2, .resx 2, .user 2)

## Summary
- 252 nodes · 456 edges · 16 communities (13 shown, 3 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 42 edges (avg confidence: 0.93)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `85c57038`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- FechasForm
- Dictionary
- Lab2CSV.Services
- CsvReportWriter
- Fact
- ReportColumn
- DateRangeValidator
- 🩸 Lab2CSV — Exportador de Resultados Bloom
- Added
- ReportValueFormatterTests
- AGENTS.md — Lab2CSV
- Lab2CSV.Tests.csproj
- Graphify
- Lab2CSV.csproj
- LegacyColumn
- ConnectionStringProvider

## God Nodes (most connected - your core abstractions)
1. `FechasForm` - 30 edges
2. `PreviewForm` - 19 edges
3. `Lab2CSV.Services` - 16 edges
4. `CsvParityTests` - 16 edges
5. `DatabaseService` - 15 edges
6. `🩸 Lab2CSV — Exportador de Resultados Bloom` - 11 edges
7. `CsvReportWriter` - 9 edges
8. `AGENTS.md — Lab2CSV` - 9 edges
9. `ReportColumn` - 8 edges
10. `DateRangeValidator` - 8 edges

## Surprising Connections (you probably didn't know these)
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `FechasForm`  [INFERRED]
  docs/changelog.md → FechasForm.Designer.cs
- `Fixed` --references--> `PreviewForm`  [INFERRED]
  docs/changelog.md → PreviewForm.Designer.cs
- `Contrato CSV (crítico)` --references--> `CsvParityTests`  [INFERRED]
  AGENTS.md → tests/Lab2CSV.Tests/CsvParityTests.cs
- `Flujo async / cancelación (Fase 1 UI)` --references--> `FechasForm`  [INFERRED]
  docs/architecture.md → FechasForm.Designer.cs

## Import Cycles
- None detected.

## Communities (16 total, 3 thin omitted)

### Community 0 - "FechasForm"
Cohesion: 0.08
Nodes (8): Lab2CSV, Base v0.2.0 (refactor estructural), Completado, Pendiente, Tasklist — Lab2CSV, FechasForm, PreviewForm, Program

### Community 1 - "Dictionary"
Cohesion: 0.15
Nodes (5): Servicios (`Services/`), Base v1.0.0-preview.1, BoletaRules, DatabaseService, BoletaRulesTests

### Community 2 - "Lab2CSV.Services"
Cohesion: 0.14
Nodes (3): Lab2CSV.Models, Lab2CSV.Services, Lab2CSV.Tests

### Community 3 - "CsvReportWriter"
Cohesion: 0.11
Nodes (15): Arquitectura — Lab2CSV, Catálogo de pruebas, Componentes, Configuración, Contrato CSV exacto, Flujo async / cancelación (Fase 1 UI), Flujo de datos, Modelos (`Models/`) (+7 more)

### Community 5 - "ReportColumn"
Cohesion: 0.12
Nodes (11): ReportColumn, FixedKey, Header, TestId, ReportColumns, All, PruebaCatalog, AlphaIds (+3 more)

### Community 6 - "DateRangeValidator"
Cohesion: 0.18
Nodes (8): Added, Changed, Fixed, Security, v1.0.0-preview.1 — 2026-11-30, Tests, DateRangeValidator, DateRangeValidatorTests

### Community 7 - "🩸 Lab2CSV — Exportador de Resultados Bloom"
Cohesion: 0.13
Nodes (14): Build y ejecución, Configuración, Contrato CSV, Estado actual, Estructura del proyecto, 🩸 Lab2CSV — Exportador de Resultados Bloom, Licencia, Notas de entorno (+6 more)

### Community 8 - "Added"
Cohesion: 0.17
Nodes (11): Added, Added, Changed, Changed, Changelog, Fixed, Fixed, Security (+3 more)

### Community 10 - "AGENTS.md — Lab2CSV"
Cohesion: 0.20
Nodes (9): AGENTS.md — Lab2CSV, Base de datos, Build / Test / Run, Contrato CSV (crítico), Estructura, Grafo, Release, Target (+1 more)

### Community 11 - "Lab2CSV.Tests.csproj"
Cohesion: 0.20
Nodes (6): coverlet.collector (10.1.1), Microsoft.NET.Test.Sdk (18.12.0), xunit (2.9.3), xunit.runner.visualstudio (4.0.1), net10.0-windows, Microsoft.NET.Sdk

### Community 12 - "Graphify"
Cohesion: 0.33
Nodes (5): Archivos en `docs/graphify-out/`, Consultar el grafo, Cómo regenerarlo, Estado actual, Graphify

### Community 13 - "Lab2CSV.csproj"
Cohesion: 0.40
Nodes (4): net10.0-windows, Microsoft.NET.Sdk, Npgsql (11.0.0), System.Text.Encoding.CodePages (11.0.0)

### Community 14 - "LegacyColumn"
Cohesion: 0.40
Nodes (4): LegacyColumn, Header, IdPrueba, KeyFija

## Knowledge Gaps
- **22 isolated node(s):** `net10.0-windows`, `Npgsql (11.0.0)`, `System.Text.Encoding.CodePages (11.0.0)`, `Microsoft.NET.Sdk`, `Header` (+17 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 90 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **3 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PreviewForm` connect `FechasForm` to `Added`, `Dictionary`, `Lab2CSV.Services`, `DateRangeValidator`?**
  _High betweenness centrality (0.197) - this node is a cross-community bridge._
- **Are the 11 inferred relationships involving `FechasForm` (e.g. with `Flujo async / cancelación (Fase 1 UI)` and `Servicios (`Services/`)`) actually correct?**
  _`FechasForm` has 11 INFERRED edges - model-reasoned connections that need verification._
- **What connects `net10.0-windows`, `Npgsql (11.0.0)`, `System.Text.Encoding.CodePages (11.0.0)` to the rest of the system?**
  _22 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `FechasForm` be split into smaller, more focused modules?**
  _Cohesion score 0.07539118065433854 - nodes in this community are weakly interconnected._
- **Why does `FechasForm` connect `FechasForm` to `Dictionary`, `Lab2CSV.Services`, `CsvReportWriter`, `DateRangeValidator`, `Added`?**
  _High betweenness centrality (0.174) - this node is a cross-community bridge._
- **Are the 4 inferred relationships involving `PreviewForm` (e.g. with `Added` and `Fixed`) actually correct?**
  _`PreviewForm` has 4 INFERRED edges - model-reasoned connections that need verification._
- **Should `Dictionary` be split into smaller, more focused modules?**
  _Cohesion score 0.14717741935483872 - nodes in this community are weakly interconnected._