# 🩸 Lab2CSV — Exportador de Resultados Bloom

Aplicación de escritorio WinForms (C# .NET 10) que extrae resultados de tamizaje neonatal desde PostgreSQL, los estructura en un reporte de 27 columnas y los exporta a CSV con encoding Windows-1252 para integración con sistemas de laboratorio.

---

## Estado actual

Versión **1.0.0** (estable), promocionada desde `1.0.0-preview.1`. Refactor estructural completado (v0.2.0), migración a .NET 10, migración de UI a patrón async/cancelación (Fase 1) y validación de rango de fechas inline. Cerrar la ventana durante una consulta la cancela y espera a que termine antes de cerrar. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado respecto a v0.2.0.

**Build**: 0 errores, 0 warnings
**Tests**: 21/21 pasando (xUnit)

---

## Estructura del proyecto

```
Lab2CSV/
├── FechasForm.cs              # Formulario de fechas con GenerateReportAsync + CancellationToken
├── PreviewForm.cs             # DataGridView + exportación CSV
├── Program.cs                 # Punto de entrada
├── Services/
│   ├── DatabaseService.cs     # Query PostgreSQL + agrupación (GenerateReportAsync)
│   ├── DateRangeValidator.cs  # Validación inline desde <= hasta
│   ├── CsvReportWriter.cs     # Generación CSV (Windows-1252, sin BOM)
│   ├── PruebaCatalog.cs       # Catálogo de 11 IDs de prueba
│   ├── BoletaRules.cs         # Reglas post-query
│   ├── ReportValueFormatter.cs # Formateo de valores
│   ├── ConnectionStringProvider.cs # Resolución de configuración
│   └── EncodingConfig.cs      # Registro de code pages
├── Models/
│   ├── ReportColumn.cs        # Modelo de columna
│   └── ReportColumns.cs       # Definición de 27 columnas
├── tests/Lab2CSV.Tests/       # 21 tests xUnit
├── docs/                      # architecture.md, changelog.md, tasklist.md, graphify-out/ (grafo)
├── appsettings.Example.json   # Plantilla de configuración
├── appsettings.json           # (ignorado por Git)
├── dist/v1.0.0/win-x64/       # Artifact de publicación (exe framework-dependent; dist/ ignorado por Git)
└── Lab2CSV.sln
```

---

## Configuración

### Opción 1: Variable de entorno (recomendada)

```bash
set LAB2CSV_DB_CONNECTION=Host=TU_SERVIDOR;Port=5432;Username=TU_USUARIO;Password=TU_CLAVE;Database=TU_BASE
```

### Opción 2: Archivo `appsettings.json`

Copiar `appsettings.Example.json` a `appsettings.json` y editar:

```json
{
  "Database": {
    "ConnectionString": "Host=TU_SERVIDOR;Port=5432;Username=TU_USUARIO;Password=TU_CLAVE;Database=TU_BASE"
  }
}
```

`appsettings.json` está ignorado por Git. **No subir credenciales al repositorio.**

---

## Build y ejecución

### Notas de entorno

- **Apuntar el build a Windows desde Linux/macOS** requiere `EnableWindowsTargeting`, porque el TFM es `net10.0-windows`:

  ```bash
  dotnet build Lab2CSV.sln -p:EnableWindowsTargeting=true
  ```

- **`dotnet test` solo corre en Windows**: el testhost hereda `net10.0-windows` y no puede iniciarse en Linux. Desde Linux el build valida compilación, pero la suite de 21 tests debe ejecutarse en Windows.
- **`dist/` está ignorado por Git** (regla `dist/` en `.gitignore`). El artifact no se versiona: se regenera y se distribuye aparte.

```bash
# Restaurar dependencias
dotnet restore Lab2CSV.sln

# Compilar
dotnet build Lab2CSV.sln

# Ejecutar
dotnet run --project Lab2CSV.csproj
```

---

## Tests

```bash
# Ejecutar todos los tests
dotnet test Lab2CSV.sln
```

La suite incluye:
- **Pruebas unitarias** de catálogo, reglas, formateo.
- **Tests de paridad CSV**: comparan byte a byte el CSV generado contra el comportamiento legacy de `PreviewForm`.
- **Fuzz determinista**: 200 iteraciones × 50 filas con valores aleatorios (semilla fija) que verifican paridad completa.
- **Tests de `DateRangeValidator`**: validación de rango de fechas (desde ≤ hasta, inversión, `GetExclusiveEnd`, mensaje de error).

---

## Contrato CSV

El CSV generado tiene las siguientes características (no modificar sin actualizar tests de paridad):

- **27 columnas** en orden fijo (ver `Models/ReportColumns.cs`)
- **Encoding**: Windows-1252 sin BOM
- **Separador**: coma
- **Terminador de línea**: CRLF
- **Cabeceras**: entre comillas dobles
- **Valores**:
  - `#NULL#` → sin comillas
  - Fechas: `#yyyy-MM-dd#` o `#yyyy-MM-dd HH:mm:ss#`
  - Vacío: `""`
  - Texto: entre comillas, comillas internas duplicadas

---

## Seguridad

⚠️ **Importante**: las credenciales de base de datos estuvieron en el historial Git en versiones anteriores. Se eliminó el dump `repomix-output.xml` que contenía la credencial en texto plano, pero el historial Git aún la conserva y debe rotarse. Se recomienda:

1. **Rotar las credenciales de PostgreSQL** antes de usar esta versión en producción.
2. Usar variable de entorno o `appsettings.json` (ignorado por Git) para configuración.
3. Nunca commitear `appsettings.json` con credenciales reales.

---

## Release

### Publicar el artifact

```bash
dotnet publish Lab2CSV.csproj -c Release -r win-x64 \
  -p:SelfContained=false \
  -p:PublishSingleFile=true \
  -p:EnableWindowsTargeting=true \
  -o dist/v1.0.0/win-x64
```

Los valores de `SelfContained=false`, `PublishSingleFile=true` y `RuntimeIdentifier=win-x64` son los de `Properties/PublishProfiles/FolderProfile.pubxml`. No se incluye `appsettings.json` ni PDB.

```
dist/v1.0.0/win-x64/
├── Lab2CSV.exe                # ~2,8 MB, single-file framework-dependent
├── README.txt
└── appsettings.Example.json
```

Executable framework-dependent para Windows x64. Requiere **.NET 10 Desktop Runtime** instalado en la máquina destino. No incluye `appsettings.json` (configurar vía variable de entorno o copiar el archivo manualmente). No incluye PDB.

---

## Tecnologías

- **Framework**: .NET 10 (`net10.0-windows`)
- **UI**: Windows Forms
- **Base de datos**: PostgreSQL vía Npgsql 11.0.0
- **Tests**: xUnit 2.9.3, xunit.runner 4.0.1, Test SDK 18.12.0, coverlet 10.1.1
- **Encoding**: `System.Text.Encoding.CodePages` 11.0.0

---

## Licencia

Apache License 2.0. Ver `LICENSE` para detalles.

---

Desarrollado por **Rots87**
