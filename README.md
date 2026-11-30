# 🩸 Lab2CSV — Exportador de Resultados Bloom

Aplicación de escritorio WinForms (C# .NET 9) que extrae resultados de tamizaje neonatal desde PostgreSQL, los estructura en un reporte de 27 columnas y los exporta a CSV con encoding Windows-1252 para integración con sistemas de laboratorio.

---

## Estado actual

Refactor estructural completado (v0.2.0). Código reorganizado en módulos especializados, configuración externalizada, suite de tests con paridad byte-a-byte contra el comportamiento legacy.

**Build**: 0 errores, 0 warnings
**Tests**: 16/16 pasando (xUnit)

---

## Estructura del proyecto

```
Lab2CSV/
├── FechasForm.cs              # Formulario de selección de fechas
├── PreviewForm.cs             # DataGridView + exportación CSV
├── Program.cs                 # Punto de entrada
├── Services/
│   ├── DatabaseService.cs     # Query PostgreSQL + agrupación
│   ├── CsvReportWriter.cs     # Generación CSV (Windows-1252, sin BOM)
│   ├── PruebaCatalog.cs       # Catálogo de 11 IDs de prueba
│   ├── BoletaRules.cs         # Reglas post-query
│   ├── ReportValueFormatter.cs # Formateo de valores
│   ├── ConnectionStringProvider.cs # Resolución de configuración
│   └── EncodingConfig.cs      # Registro de code pages
├── Models/
│   ├── ReportColumn.cs        # Modelo de columna
│   └── ReportColumns.cs       # Definición de 27 columnas
├── tests/Lab2CSV.Tests/       # 16 tests xUnit
├── appsettings.Example.json   # Plantilla de configuración
├── appsettings.json           # (ignorado por Git)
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

## Tecnologías

- **Framework**: .NET 9 (`net9.0-windows`)
- **UI**: Windows Forms
- **Base de datos**: PostgreSQL vía Npgsql 10.x
- **Tests**: xUnit 2.9.2
- **Encoding**: `System.Text.Encoding.CodePages` para Windows-1252

---

## Licencia

Apache License 2.0. Ver `LICENSE` para detalles.

---

Desarrollado por **Rots87**
