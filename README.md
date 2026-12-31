# 🩸 Lab2CSV — Exportador de Resultados Bloom

Aplicación de escritorio WinForms (C# .NET 10) que extrae resultados de tamizaje neonatal desde PostgreSQL, los estructura en un reporte de 27 columnas y los exporta a CSV con encoding Windows-1252 para integración con sistemas de laboratorio.

---

## Estado actual

Versión **1.0.5** (estable), patch sobre `1.0.4`. Refactor estructural completado (v0.2.0), migración a .NET 10, migración de UI a patrón async/cancelación (Fase 1) y validación de rango de fechas inline. En v1.0.1: par de botones `Generar Reporte`/`Cancelar` centrado en `FechasForm` (recentrado al redimensionar), `PreviewForm` ampliado 1,5× con tamaño fijo sin maximizar, y registro de la contraseña de base de datos cifrada con DPAPI vía `Lab2CSV.exe --set-db-password`. En v1.0.2: `Lab2CSV.exe --set-db-password` abre una consola propia (visible desde PowerShell/cmd), pausa antes de cerrarse y muestra los errores en pantalla; `appsettings.json` deja de copiarse en el build/publish (el artifact solo incluye `appsettings.Example.json`); y la lectura del JSON tolera comentarios y coma final, fallando con mensaje claro ante claves duplicadas o un `Database` no-objeto sin sobrescribir el archivo. Cerrar la ventana durante una consulta la cancela y espera a que termine antes de cerrar. En v1.0.3: el ejecutable pasa a subsistema de consola (`OutputType=Exe`); `--set-db-password` se ejecuta en la misma consola del shell y lee la contraseña sin eco, y la GUI oculta automáticamente la consola cuando es exclusiva (doble clic/atajo). En v1.0.4: al exportar con éxito se cierra `PreviewForm` y la aplicación termina de forma limpia (sin re-mostrar `FechasForm`); `Atras`/Cancelar y los errores de exportación mantienen el flujo anterior. En v1.0.5: salida determinista ante órdenes con múltiples pruebas rechazadas (`ORDER BY` con desempates completos y precedencia explícita: prueba válida gana; si todas son rechazadas, menor `PO.id` y luego menor `PR.id`). El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado respecto a v0.2.0.

**Build**: 0 errores, 0 warnings
**Tests**: 38/38 xUnit (21 existentes + 11 de configuración/DPAPI + 2 de argumentos CLI + 4 de precedencia de pruebas)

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
│   ├── PruebaSelection.cs     # Precedencia determinista de pruebas por boleta
│   ├── ReportValueFormatter.cs # Formateo de valores
│   ├── ConnectionStringProvider.cs # Resolución de configuración (+ contraseña DPAPI)
│   ├── AppSettingsFile.cs     # Escritura de appsettings.json (PasswordEncrypted)
│   ├── DpapiPasswordProtector.cs # Cifrado/descifrado DPAPI (Windows)
│   ├── SetDbPasswordCli.cs    # CLI --set-db-password
│   ├── CliArgs.cs             # Detección de argumentos CLI
│   ├── ConsoleWindow.cs       # Oculta la consola propia al abrir la GUI
│   └── EncodingConfig.cs      # Registro de code pages
├── Models/
│   ├── ReportColumn.cs        # Modelo de columna
│   └── ReportColumns.cs       # Definición de 27 columnas
├── tests/Lab2CSV.Tests/       # 38 tests xUnit
├── docs/                      # architecture.md, changelog.md, tasklist.md, graphify-out/ (grafo)
├── appsettings.Example.json   # Plantilla de configuración
├── appsettings.json           # (ignorado por Git)
├── dist/v1.0.5/win-x64/       # Artifact de publicación (exe framework-dependent; dist/ ignorado por Git)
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
    "ConnectionString": "Host=TU_SERVIDOR;Port=5432;Username=TU_USUARIO;Database=TU_BASE",
    "PasswordEncrypted": "GENERAR_CON: Lab2CSV.exe --set-db-password"
  }
}
```

`appsettings.json` está ignorado por Git. **No subir credenciales al repositorio.**

La contraseña ya no se escribe en `ConnectionString`; se guarda cifrada en `Database:PasswordEncrypted` con el comando descrito abajo. Si la cadena incluye `Password=...`, se sigue aceptando como formato legado.

---

## Cómo registrar o cambiar la contraseña de la base de datos

Desde `cmd` o PowerShell, en la carpeta donde está `Lab2CSV.exe`:

```powershell
.\Lab2CSV.exe --set-db-password
```

El comando se ejecuta en la misma consola desde la que se invoca (cmd/PowerShell), sin abrir una ventana nueva. Pide la contraseña sin mostrarla al escribir (sin eco: ni caracteres ni asteriscos; Backspace para corregir, Enter para confirmar, Esc para cancelar), imprime la ruta del `appsettings.json` actualizado y devuelve el prompt. La contraseña se cifra con DPAPI (`DataProtectionScope.CurrentUser`) y se guarda en `Database:PasswordEncrypted` dentro de `appsettings.json` junto al ejecutable, preservando el resto de claves del archivo.

Modo pipe opcional (entrada estándar redirigida):

```powershell
"TU_CLAVE" | .\Lab2CSV.exe --set-db-password
```

Nota: al abrir la GUI desde una consola, esa consola permanece esperando hasta cerrar la aplicación; si se lanza desde un atajo o el Explorador (consola exclusiva), la consola se oculta automáticamente.

`appsettings.json` nunca se copia ni se sobrescribe durante el build o el publish; el archivo real del usuario permanece intacto.

- Solo puede descifrarla esa máquina y ese usuario de Windows.
- Para cambiarla, ejecutar de nuevo `Lab2CSV.exe --set-db-password`.
- `appsettings.json` nunca se versiona (está ignorado por Git).
- La variable de entorno `LAB2CSV_DB_CONNECTION` sigue siendo una alternativa: si está definida, se usa tal cual (con su contraseña incluida).
- El CLI `--set-db-password` solo funciona en Windows (no en Linux/macOS).

---

## Build y ejecución

### Notas de entorno

- **Apuntar el build a Windows desde Linux/macOS** requiere `EnableWindowsTargeting`, porque el TFM es `net10.0-windows`:

  ```bash
  dotnet build Lab2CSV.sln -p:EnableWindowsTargeting=true
  ```

- **`dotnet test` solo corre en Windows**: el testhost hereda `net10.0-windows` y no puede iniciarse en Linux. Desde Linux el build valida compilación, pero la suite de 38 tests debe ejecutarse en Windows.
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
- **Tests de configuración/DPAPI**: `AppSettingsFile` (6: creación, preservación de claves, JSON inválido, tolerancia a comentarios/coma final, claves duplicadas, `Database` no-objeto) y `ConnectionStringProvider.ApplyPassword` (injecta/sustituye contraseña, cadena legada, error sin contraseña).
- **Tests de argumentos CLI**: `CliArgs.IsSetDbPassword` (coincidencia case-insensitive y rechazo de argumentos prefijados o distintos).
- **Tests de precedencia (`PruebaSelection`)**: prueba válida gana a rechazada sin importar orden, y con rechazadas gana menor `PO.id` / menor `PR.id` de forma determinista.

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
4. Guardar la contraseña de PostgreSQL cifrada con DPAPI mediante `Lab2CSV.exe --set-db-password`.

---

## Release

### Publicar el artifact

```bash
dotnet publish Lab2CSV.csproj -c Release -r win-x64 \
  -p:SelfContained=false \
  -p:PublishSingleFile=true \
  -p:DebugType=None \
  -p:DebugSymbols=false \
  -p:EnableWindowsTargeting=true \
  -o dist/v1.0.5/win-x64
```

Los valores de `SelfContained=false`, `PublishSingleFile=true` y `RuntimeIdentifier=win-x64` son los de `Properties/PublishProfiles/FolderProfile.pubxml`. No se incluye `appsettings.json` ni PDB.

```
dist/v1.0.5/win-x64/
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
- **DPAPI**: `System.Security.Cryptography.ProtectedData` 10.0.16 (registro de contraseña DB, solo Windows)

---

## Licencia

Apache License 2.0. Ver `LICENSE` para detalles.

---

Desarrollado por **Rots87**
