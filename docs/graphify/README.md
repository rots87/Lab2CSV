# Graphify

Grafo de conocimiento del proyecto (dependencias entre archivos, símbolos y
comunidades), generado con **graphify 0.9.105**.

## Estado actual

El grafo **sí está generado** y vive en `docs/graphify-out/` (por convención el
grafo nunca se deja suelto en la raíz del repositorio).

| Dato | Valor |
| --- | --- |
| Nodos | **357** |
| Aristas | **707** |
| Comunidades | **19** (16 mostradas, 3 delgadas omitidas) |
| Extracción | 89 % EXTRACTED · 11 % INFERRED · 0 % AMBIGUOUS |
| Corpus | 40 archivos clasificados · ~13 629 palabras |
| Commit base | `3195f40b` |
| Versión graphify | 0.9.105 |

### Archivos en `docs/graphify-out/`

- `graph.json` — grafo (nodos, aristas, comunidades).
- `graph.html` — visualización interactiva (D3).
- `GRAPH_REPORT.md` — reporte legible (hubs, comunidades, estado del corpus).
- `manifest.json` — inventario de archivos extraídos.

Lo que **no** se versiona (reglas en `.gitignore`): `cache/` (AST, ~628 KB,
renovable) y los dotfiles `.graphify_build_state.json`, `.graphify_labels*`,
`.graphify_root`, porque `scan_root` guarda la ruta absoluta de la máquina local.
El patrón raíz de `.gitignore` está anclado a `/graphify-out/` para ignorar solo
la salida transitoria y permitir el grafo versionado bajo `docs/`.
- `cache/` — caché AST de la extracción.
- `.graphify_build_state.json`, `.graphify_labels.json(.sig)`,
  `.graphify_labels.pending.json`, `.graphify_root` — estado interno.

> Los 8 archivos omitidos en la extracción no tienen extensión soportada para
> análisis de código (`.gitignore`, `LICENSE`, `*.resx`, `*.pubxml`, `*.user`).
> Es comportamiento esperado, no un error.

## Cómo regenerarlo

`graphify update` **no acepta `--out`/`--output`**: escribe siempre en
`<ruta>/graphify-out/`. Por eso el flujo oficial es generar en la raíz y mover
el resultado dentro de `docs/`:

```bash
# 1. Desde la raíz del repositorio (sin coste de API / sin LLM)
graphify update .

# 2. Mover el grafo a docs/ (sobrescribe la copia anterior)
rm -rf docs/graphify-out && mv graphify-out docs/graphify-out
```

Después de un refactor que borre código, forzar la limpieza de nodos obsoletos:

```bash
GRAPHIFY_FORCE=1 graphify update .
```

## Consultar el grafo

Las rutas por defecto de `graph.json` son relativas a la raíz, así que hay que
apuntar explícitamente a `docs/`:

```bash
graphify path  "FechasForm" "CsvReportWriter" --graph docs/graphify-out/graph.json
graphify explain "DatabaseService"             --graph docs/graphify-out/graph.json
graphify query "qué archivos tocan el CSV"     --graph docs/graphify-out/graph.json
```

Comandos disponibles: `path`, `explain`, `query`, `diagnose`, `tree`, `export`,
`merge-graphs`, `watch`. **No existe `graphify analyze`** (mención obsoleta que
estaba documentada aquí).

Ver `docs/architecture.md` para la descripción manual de la arquitectura.
