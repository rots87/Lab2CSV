# Arquitectura — Lab2CSV

## Visión general

Aplicación WinForms (.NET 9, `net9.0-windows`, salida `WinExe`) que extrae resultados de tamizaje neonatal desde una base de datos PostgreSQL, los estructura en un reporte de 27 columnas y los exporta a CSV con encoding Windows-1252 para consumo por sistemas externos de laboratorio.

## Componentes

### UI (raíz)
- **`Program.cs`**: punto de entrada. Registra code pages y lanza `FechasForm`.
- **`FechasForm.cs`**: formulario inicial con dos date pickers. Invoca `DatabaseService.GenerateReport` y abre `PreviewForm`. Restaura cursor/botón/visibilidad en `finally`.
- **`PreviewForm.cs`**: DataGridView de solo lectura con las 27 columnas. Botón "Exportar" genera el CSV vía `CsvReportWriter` y marca órdenes como procesadas. Coloreado por estado (verde = aceptada, salmón = rechazada).

### Servicios (`Services/`)
- **`ConnectionStringProvider.cs`**: resuelve la cadena de conexión en orden: variable de entorno `LAB2CSV_DB_CONNECTION` → `appsettings.json` junto al ejecutable → `appsettings.json` en directorio actual. Lanza excepción con mensaje actionable si no encuentra nada.
- **`DatabaseService.cs`**: consulta PostgreSQL con Npgsql. Ejecuta el query principal con JOINs sobre `orden_trabajo`, `paciente`, `prueba_orden`, `resultado_numer`, `prueba`, `resultado_alpha`, etc. Agrupa filas por `num_ingreso` en un `Dictionary<string, Dictionary<string, object>>`. Filtra filas con `num_ingreso` vacío, "1" o no numérico. Aplica `BoletaRules` al final. Incluye `MarcarOrdenesComoProcesadas` que actualiza `update = 'X'` en `orden_trabajo_datos_extra`.
- **`PruebaCatalog.cs`**: catálogo estático de los 11 IDs de prueba válidos y su clasificación (numéricos vs. alfabéticos/hemoglobinas).
- **`BoletaRules.cs`**: reglas post-query. `ApplyFinalStatus` cambia rechazada → aceptada si tiene fecha de procesamiento. `ReordenarHemoglobinas` reasigna letras F/A/S/C a columnas fijas 889-892.
- **`ReportValueFormatter.cs`**: formateo de valores de Npgsql. Números con un decimal invariante. Fechas como `yyyy-MM-dd` o `yyyy-MM-dd HH:mm:ss` envueltas en `#`.
- **`CsvReportWriter.cs`**: genera el CSV. Cabeceras entre comillas, `#NULL#` sin comillas, vacío como `""`, comillas internas duplicadas. Encoding Windows-1252 sin BOM, CRLF.
- **`EncodingConfig.cs`**: registro thread-safe de `CodePagesEncodingProvider` para habilitar Windows-1252 en .NET.

### Modelos (`Models/`)
- **`ReportColumn.cs`**: describe una columna del reporte (header + clave fija o ID de prueba).
- **`ReportColumns.cs`**: define las 27 columnas en orden fijo, mezclando claves fijas de boleta y resultados por ID.

## Flujo de datos

```
FechasForm (rango de fechas)
  → DatabaseService.GenerateReport(inicio, fin)
    → Query PostgreSQL con Npgsql
    → Agrupación por num_ingreso en memoria
    → BoletaRules.ApplyFinalStatus + ReordenarHemoglobinas
  → Dictionary<string, Dictionary<string, object>>
  → PreviewForm (DataGridView)
    → Usuario confirma exportación
    → CsvReportWriter.WriteFile (Windows-1252, sin BOM)
    → DatabaseService.MarcarOrdenesComoProcesadas (update='X')
    → Application.Exit()
```

## Catálogo de pruebas

| ID  | Tipo      | Columna CSV        |
|-----|-----------|--------------------|
| 852 | Numérico  | Resultado          |
| 859 | Numérico  | ResultadoIRT       |
| 854 | Numérico  | ResultadoPKU       |
| 883 | Numérico  | Resultado17OH      |
| 886 | Numérico  | ResultadoJarabeA1  |
| 885 | Numérico  | ResultadoJarabeA2  |
| 888 | Numérico  | ResultadoTyr       |
| 889 | Hemoglobina | ResultHbF        |
| 890 | Hemoglobina | ResultHbA        |
| 891 | Hemoglobina | ResultHbS        |
| 892 | Hemoglobina | ResultHbC        |

Hemoglobinas se reordenan al final: sin importar en qué ID llegaron, F va a 889, A a 890, S a 891, C a 892.

## Reglas de negocio preservadas

- **Filtrado de num_ingreso**: se descartan valores vacíos, "1" y no numéricos.
- **Agrupación por boleta**: una orden puede tener múltiples filas (una por prueba); se consolidan en un solo registro.
- **Estado por defecto "R"**: toda boleta nace rechazada. Si al menos una prueba válida tiene resultado, pasa a "A".
- **Edad en días**: si `edad_dias = 0` y `edad_horas > 0`, se convierte dividiendo horas entre 24.
- **Fecha más antigua**: para `Procesamiento` y `FResultado`, se conserva el timestamp mínimo entre todos los resultados de la boleta.
- **Stripping de acentos**: `UtfToAnsi` reemplaza vocales acentuadas y ñ/Ñ por su base latina (sin diacríticos) en nombres de paciente.
- **Pruebas alfa con validado_por**: IDs 889-892 usan `valor_texto` si `validado_por != 0`, si no caen al formatter numérico.

### Rareza legacy documentada

Cuando una boleta tiene una prueba con ID fuera del catálogo válido, se marca como rechazada (`StdoBoleta = "R"`) y se asigna `Paciente = nombrePrueba` (el nombre de la prueba que causó el rechazo, no el nombre real del paciente). Este comportamiento existe en el código original y se preserva tal cual. **No modificar sin decisión de negocio explícita**, ya que sistemas downstream podrían depender de este patrón para detectar boletas rechazadas.

## Contrato CSV exacto

- 27 columnas en orden fijo (ver `ReportColumns.All`).
- Encoding: Windows-1252, sin BOM.
- Separador: coma.
- Terminador de línea: CRLF (`\r\n`).
- Cabeceras: entre comillas dobles (ej: `"codigoE","Boleta",...`).
- Valores:
  - `#NULL#` → sin comillas (cualquier valor que empiece con `#`).
  - Fechas: `#yyyy-MM-dd#` o `#yyyy-MM-dd HH:mm:ss#`.
  - Vacío/null: `""` (dos comillas dobles).
  - Texto normal: entre comillas dobles, comillas internas duplicadas (`"` → `""`).

## Configuración

Resolución de cadena de conexión (en orden de precedencia):
1. Variable de entorno `LAB2CSV_DB_CONNECTION`.
2. `appsettings.json` junto al ejecutable → clave `Database:ConnectionString`.
3. `appsettings.json` en directorio actual (si es distinto).
4. Excepción `InvalidOperationException` con mensaje indicando cómo configurar.

`appsettings.json` está en `.gitignore`. Plantilla sanitizada: `appsettings.Example.json`.
