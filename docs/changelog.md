# Changelog

## v1.0.5 — 2026-12-30

Patch de determinismo en la exportación: dos corridas con el mismo rango de fechas producían CSVs distintos cuando una orden tenía ≥2 pruebas. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado.

### Fixed

- **Exportación no determinista con órdenes de múltiples pruebas**: `ReportQuery` ordenaba solo por `OTDE.fecha_recepcion ASC`, sin desempate; al agrupar por boleta, la **última fila leída ganaba**, por lo que el `StdoBoleta`/nombre de prueba rechazada dependía del orden físico de PostgreSQL. Se corrige en dos niveles: (1) `ORDER BY` total — `OTDE.fecha_recepcion ASC, OT.id ASC, PO.id ASC, PR.id ASC, RN.id ASC, RA.id ASC` — y el SELECT expone `PO.id AS po_id`; (2) precedencia explícita y dependiente-del-orden-independiente en `Services/PruebaSelection.cs` (`Resolver`): si la orden tiene al menos una prueba válida gana `StdoBoleta=A` con `FechaRechazo=#NULL#`; si todas están rechazadas gana `R` con el nombre de la prueba de menor `PO.id` (empate: menor `PR.id`). `ProcessRow` acumula `PruebaRowDecision` por boleta y `AplicarDecisiones` resuelve tras el escaneo, en `GenerateReport` y `GenerateReportAsync`.
  Evidencia: boleta `2652287` alternaba `"Rechazada Mx Insuficiente"` / `"Rechazada Mx Sobresaturada"` entre `docs/test/resultados2.csv` y `resultados3.csv`; con el fix ambas corridas convergen en la prueba de menor `PO.id`.

### Added

- **Tests**: 4 nuevos en `tests/Lab2CSV.Tests/PruebaSelectionTests.cs` (válida gana entre rechazadas; todas rechazadas → menor `PO.id`; empate en `PO.id` → menor `PR.id`; sin pruebas → `R` sin nombre). Suite total: **38/38** (34 previos + 4 nuevos).
- Artefacto de publicación: `dist/v1.0.5/win-x64` (`Lab2CSV.exe` framework-dependent single-file, 2.828.467 B ≈ 2,82 MB, `README.txt` 2.121 B, `appsettings.Example.json`).

### Changed

- `Lab2CSV.csproj`: `Version`/`InformationalVersion` `1.0.4` → `1.0.5`; `FileVersion` → `1.0.5.0`; `AssemblyVersion` se conserva en `1.0.0.0` (patch sin ruptura de API).
- `Services/DatabaseService.cs`: `ReportQuery` con `ORDER BY` de desempate completo y `po_id` en el SELECT; `ProcessRow` firma extendida con el diccionario de decisiones.
- `README.md`, `AGENTS.md`, `docs/architecture.md`: contadores a 38/38, `dist/v1.0.5/win-x64` y nota de salida determinista.

---


## v1.0.4 — 2026-12-30

Patch del cierre limpio de la aplicación tras exportar el CSV. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado.

### Fixed

- **La app no se cerraba tras exportar con éxito**: la ventana final quedaba abierta y `FechasForm` reaparecía. `PreviewForm.BtnExportar_Click` fija ahora `DialogResult = OK` + `Close()` tras escribir el CSV y marcar las órdenes (`update='X'`); `FechasForm` detecta ese `ShowDialog() == DialogResult.OK` y, en su `finally`, cierra `FechasForm` sin re-mostrarla, terminando la aplicación de forma limpia. `Atrás`/Cancelar y los errores de exportación (MessageBox, ventana abierta) mantienen el flujo anterior; se elimina el uso de `Application.Exit()`.

### Verified

- **Paridad CSV interfaz anterior vs nueva**: 4719 filas, 27 columnas, Windows-1252/CRLF sin BOM, `Boleta` clave única en ambos archivos. Solo difieren el orden de filas y la columna `Update` (`#NULL#` → `X` por el marcado de procesadas); única diferencia de campo: `Edad` en boleta `2634237` (2 → 0), atribuible a un cambio de dato en la BD (`orden_trabajo_datos_extra.edad_dias`/`edad_horas`), sin cambio de código ni de consulta.
- **Tests**: 34/34 (sin cambios en la suite); build 0 errores / 0 warnings.
- Artifact de publicación: `dist/v1.0.4/win-x64` (`Lab2CSV.exe` framework-dependent single-file, 2.820.275 B ≈ 2,82 MB, `README.txt`, `appsettings.Example.json`); `dist/v1.0.3` y anteriores intactos.

### Changed

- `Lab2CSV.csproj`: `Version`/`InformationalVersion` `1.0.3` → `1.0.4`; `FileVersion` → `1.0.4.0`; `AssemblyVersion` se conserva en `1.0.0.0` (patch sin ruptura de API).
- `PreviewForm.cs` / `FechasForm.cs`: flujo de cierre descrito arriba.
- `.gitignore`: `docs/test/` queda ignorado (CSV de referencia de laboratorio aportados a mano, no versionables).

---


## v1.0.3 — 2026-12-30

Patch del CLI `--set-db-password` en consola. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado.

### Fixed

- **`--set-db-password` no pedía la contraseña**: siendo el proyecto `WinExe`, el proceso arrancaba sin consola adjunta y `Console.IsInputRedirected` resultaba `true`, por lo que el flujo omitía el prompt. `Lab2CSV.csproj` pasa a `OutputType=Exe` (subsistema de consola): el comando hereda la consola del shell (cmd/PowerShell) y el prompt se muestra **en la misma consola**, sin ventanas nuevas.
- **Contraseña visible al escribir**: la lectura pasa a ser **sin eco** (ni caracteres ni asteriscos; Backspace corrige, Enter confirma, Esc cancela), con fallback a `Console.ReadLine` cuando stdin está realmente redirigido (modo pipe).
- **Consola junto a la GUI**: lanzada la GUI desde un atajo/Explorador (consola exclusiva), esta se **oculta automáticamente** tras procesar los argumentos (`Services/ConsoleWindow.cs` con `user32.dll!ShowWindow`; detección de argumentos centralizada en `Services/CliArgs.IsSetDbPassword`, evaluada en `Program.cs` antes de iniciar WinForms).

### Added

- **Tests**: 2 nuevos en `tests/Lab2CSV.Tests/CliArgsTests.cs` (coincidencia case-insensitive de `--set-db-password`; rechazo de argumentos prefijados o distintos). Suite total: **34/34** (32 previos + 2 nuevos).
- Artefacto de publicación: `dist/v1.0.3/win-x64` (`Lab2CSV.exe` framework-dependent single-file, 2.820.275 B ≈ 2,82 MB, `README.txt`, `appsettings.Example.json`); `dist/v1.0.2`, `dist/v1.0.1` y `dist/v1.0.0` intactos.

### Changed

- `Lab2CSV.csproj`: `OutputType` `WinExe` → `Exe`; `Version`/`InformationalVersion` `1.0.2` → `1.0.3`; `FileVersion` → `1.0.3.0`; `AssemblyVersion` se conserva en `1.0.0.0` (patch sin ruptura de API).
- `Services/SetDbPasswordCli.cs`: reescrito sobre la consola heredada — prompt sin eco, pausa antes de cerrar y errores visibles, sin P/Invoke.
- `README.md`: sección de contraseña reescrita (misma consola, sin eco, consola oculta al abrir la GUI) y contadores actualizados a 34/34.

---


## v1.0.2 — 2026-12-30

Patch de experiencia del CLI `--set-db-password` y robustura de `appsettings.json`. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado.

### Fixed

- **CLI `--set-db-password` invisible desde PowerShell/cmd**: siendo el proyecto `WinExe`, la consola heredada del terminal no siempre quedaba adjunta y el flujo (pedir contraseña, resultados, errores) podía no verse. `Services/SetDbPasswordCli.cs` abre ahora una **consola propia** vía `AllocConsole`; si stdin está redirigido hace fallback a `Console.ReadLine` (permite pipe), muestra los errores en la misma consola y **pausa antes de cerrarse** ("presione una tecla") para que el resultado —incluida la ruta del `appsettings.json` actualizado— sea legible.
- **`appsettings.json` deja de copiarse en build/publish**: se eliminó el elemento `None Update="appsettings.json"` con `CopyToOutputDirectory`/`CopyToPublishDirectory` de `Lab2CSV.csproj`. El archivo real del usuario ya no puede sobrescribirse con el del repositorio ni acabar incluido en el artifact; solo viaja `appsettings.Example.json` como plantilla.
- **Lectura robusta de `appsettings.json`** (`Services/AppSettingsFile.cs`): el parser tolera **comentarios** (`JsonCommentHandling.Skip`) y **coma final** (`AllowTrailingCommas`); ante **claves duplicadas** o un `Database` **no-objeto** falla con mensaje claro y accionable **sin sobrescribir** el archivo.

### Added

- **Tests**: 3 nuevos en `AppSettingsFileTests` (comentarios/coma final, claves duplicadas, `Database` no-objeto). Suite total: **32/32** (29 previos + 3 nuevos).
- Artifact de publicación: `dist/v1.0.2/win-x64` (`Lab2CSV.exe` framework-dependent single-file, 2.820.275 B ≈ 2,82 MB, `README.txt`, `appsettings.Example.json`); `dist/v1.0.1`, `dist/v1.0.0` y `dist/v1.0.0-preview.1` intactos.

### Changed

- `Lab2CSV.csproj`: `Version`/`InformationalVersion` `1.0.1` → `1.0.2`; `FileVersion` → `1.0.2.0`; `AssemblyVersion` se conserva en `1.0.0.0` (patch sin ruptura de API).
- `README.md`: sección de contraseña reescrita — consola propia, fallback a stdin redirigido, pausa antes de cerrar y nota de que `appsettings.json` no se copia en build/publish.

---


## v1.0.1 — 2026-12-30

Patch de pulido de UI y gestión segura de la contraseña de base de datos. El contrato CSV (27 columnas, Windows-1252 sin BOM, CRLF) permanece invariado.

### Fixed

- **`FechasForm`**: el botón `Generar Reporte` quedaba descentrado. Ahora el par `Generar Reporte` + `Cancelar` se centra horizontalmente en bloque y se recentra al redimensionar la ventana (`FechasForm.Designer.cs`, `FechasForm.cs`).
- **`PreviewForm`**: ventana amplizada 1,5× (`ClientSize` `1200×675`, grid `1176×616`, botones en `894,634` / `1044,634`), con `FormBorderStyle = FixedSingle` y `MaximizeBox = false` (tamaño fijo, sin maximizar) y `StartPosition = CenterScreen`.

### Added

- **Registro de contraseña de DB con DPAPI**: CLI `Lab2CSV.exe --set-db-password` (`Program.cs`, `Services/SetDbPasswordCli.cs`) pide la contraseña por consola y la cifra con DPAPI `CurrentUser` (`Services/DpapiPasswordProtector.cs`) guardándola en `Database:PasswordEncrypted` de `appsettings.json` sin tocar el resto de claves (`Services/AppSettingsFile.cs`). `ConnectionStringProvider.ApplyPassword` inyecta/sobrescribe `Password` en la cadena al conectar; si `PasswordEncrypted` es un placeholder sin cifrar o inválido, el error es claro y accionable. `appsettings.Example.json` ya no incluye `Password=` en la cadena. Nueva dependencia: `System.Security.Cryptography.ProtectedData` 10.0.16. El CLI solo funciona en Windows.
- **Tests**: 8 nuevos — `AppSettingsFileTests` (3: creación, preservación de claves, JSON inválido) y `ConnectionStringProviderTests` (5: inyección de contraseña, sustitución, cadena legada, placeholder sin cifrar, sin contraseña). Suite total: **29/29** (21 previos + 8 nuevos).
- Artifact de publicación: `dist/v1.0.1/win-x64` (`Lab2CSV.exe` framework-dependent single-file ~2,82 MB, `README.txt` con sección de contraseña DB, `appsettings.Example.json`).

### Changed

- `Lab2CSV.csproj`: `Version`/`InformationalVersion` `1.0.0` → `1.0.1`; `FileVersion` → `1.0.1.0`; añadido `InternalsVisibleTo Lab2CSV.Tests`.

### Security

- La contraseña de PostgreSQL puede archivarse cifrada con DPAPI (ámbito CurrentUser: solo la descifran esa máquina y ese usuario de Windows) en lugar de texto plano en `appsettings.json`. La variable `LAB2CSV_DB_CONNECTION` conserva prioridad si está definida. `PasswordEncrypted` nunca se versiona (`appsettings.json` sigue ignorado por Git).
- **Nota persistente**: las credenciales originales siguen presentes en el historial Git de versiones anteriores. Rotar las credenciales de PostgreSQL antes de producción.

---

## v1.0.0 — 2026-12-30

Promoción de `1.0.0-preview.1` a la primera versión estable. Cierre de Contract A: corrección de una doble suscripción de evento que duplicaba la confirmación al Exportar, separador CRLF explícito en la escritura del reporte con test de paridad dedicado, `dist/` ignorado por Git y artefacto de publicación framework-dependent regenerado.

### Added

- Test de paridad `Build_UsesOnlyCrLf_NoIsolatedLf` en `tests/Lab2CSV.Tests/CsvParityTests.cs`: sobre datos de casos límite verifica que la salida contiene `\r\n`, que al eliminar las secuencias `\r\n` no queda ningún `\n` suelto y que el documento termina en `\r\n`. Blindaje explícito del contrato CRLF frente a `Environment.NewLine`.
- Suite total: **21 tests** (20 previos + 1 nuevo), todos pasando.
- Grafo de conocimiento bajo `docs/`: `docs/graphify-out/` (252 nodos, 456 aristas, 16 comunidades; graphify 0.9.105), documentado en `docs/graphify/README.md`. Se versionan `graph.json`, `graph.html`, `GRAPH_REPORT.md` y `manifest.json`; quedan fuera `cache/` y el estado local con rutas absolutas.
- Artifact de publicación: `dist/v1.0.0/win-x64` (`Lab2CSV.exe` framework-dependent single-file ~2,8 MB, `README.txt`, `appsettings.Example.json`).

### Changed

- `Lab2CSV.csproj`: `Version` y `InformationalVersion` de `1.0.0-preview.1` → `1.0.0`; `AssemblyVersion` y `FileVersion` → `1.0.0.0`.
- `Services/CsvReportWriter.cs` (`Build`): los saltos de línea se emiten con la constante `private const string RowSeparator = "\r\n"` vía `Append(...)` en lugar de `AppendLine()`, cuyo terminador depende del `Environment.NewLine` del proceso y podía producir LF aislado fuera de Windows.
- `FechasForm.Designer.cs`: `Text` del formulario establecido a `"FechasForm"`.
- Binarios de `dist/` destrackeados del índice de Git (`git rm --cached -r dist`); la regla `dist/` en `.gitignore` evita recurrencia. `dist/v1.0.0-preview.1` se conserva en disco pero deja de versionarse.

### Fixed

- **Doble suscripción a `btnAtras.Click` en `PreviewForm`**: el handler estaba enlazado dos veces (una en el constructor y otra en `PreviewForm.Designer.cs`), por lo que la confirmación de salida se mostraba dos veces seguidas. Se elimina la suscripción duplicada del código manual y queda únicamente la del Designer.

### Security

- Sin cambios en el manejo de credenciales. `appsettings.json` sigue ignorado por Git y excluido del artifact; la cadena de conexión se resuelve por `LAB2CSV_DB_CONNECTION` o `appsettings.json`.
- **Nota persistente**: las credenciales originales siguen presentes en el historial Git de versiones anteriores. Rotar las credenciales de PostgreSQL antes de producción.

---

## v1.0.0-preview.1 — 2026-11-30

Primer preview sobre la base v0.2.0. Migración de framework a .NET 10, actualización de dependencias, migración de la consulta a patrón async con cancelación cooperativa, validación de rango de fechas inline y limpieza de artefactos binarios del repositorio.

### Added

- `DateRangeValidator.cs`: clase estática de validación de rango de fechas. Expone `bool IsValid(DateTime inicio, DateTime fin)`, `DateTime GetExclusiveEnd(DateTime fin)` y `const string InvalidRangeMessage`.
- 4 tests nuevos para `DateRangeValidator` en `tests/Lab2CSV.Tests` (mismo día válido, rango invertido inválido, `GetExclusiveEnd` suma un día y descarta hora, mensaje no vacío).
- Total suite: **20 tests** (16 previos + 4 nuevos), todos pasando.
- Barra de progreso marquee y botón "Cancelar" en `FechasForm` durante la consulta.
- Artifact de publicación: `dist/v1.0.0-preview.1/win-x64` (exe framework-dependent win-x64, sin `appsettings.json` ni PDB).

### Changed

- Target framework: `net9.0-windows` → `net10.0-windows`.
- Npgsql: 10.0.1 → 11.0.0.
- `System.Text.Encoding.CodePages`: 10.0.2 → 11.0.0.
- xUnit: 2.9.2 → 2.9.3; xunit.runner.visualstudio: 2.8.2 → 4.0.1; Microsoft.NET.Test.Sdk: 17.12.0 → 18.12.0; coverlet.collector: 6.0.2 → 10.1.1.
- `DatabaseService.GenerateReport` → `GenerateReportAsync` con `CancellationToken`. Consulta async vía Npgsql; cancelación cooperativa al presionar Cancelar.
- `FechasForm` usa `GenerateReportAsync` con validación inline (`DateRangeValidator`) antes de tocar la base de datos. Sin MessageBox de advertencia en el flujo normal.
- Binarios y artefactos de build (`bin/`, `obj/`, `.vs/`) destrackeados (ya estaban en `.gitignore`, se removieron del tracking).
- `dist/v0.2.0` eliminado del repositorio.

### Fixed

- Validación de rango de fechas: `FechasForm` ahora valida `desde <= hasta` inline antes de ejecutar la consulta, evitando errores de base de datos por rango invertido.
- Cierre de ventana durante una consulta: se cancela la consulta y se bloquea el cierre hasta que termine (`FormClosing`), evitando tocar controles liberados.

### Security

- Sin cambios en el manejo de credenciales. La cadena de conexión sigue resuelta por variable de entorno o `appsettings.json` (ignorado por Git).
- **Nota**: las credenciales originales siguen en el historial Git. Rotar credenciales de PostgreSQL antes de producción.

---

## v0.2.0 — 2026-11-30

Refactor estructural del proyecto. Se extrajeron responsabilidades monolíticas en clases especializadas, se movió la configuración fuera del código fuente, se corrigió encoding y se agregó suite de tests con paridad byte-a-byte contra el comportamiento legacy.

### Added

- Suite de tests xUnit con 16 tests en `tests/Lab2CSV.Tests`:
  - `CsvParityTests`: oráculo legacy + fuzz determinista (200 iteraciones × 50 filas) que compara el CSV nuevo contra el comportamiento original de `PreviewForm`.
  - `BoletaRulesTests`: reordenamiento de hemoglobinas y transición de estado.
  - `PruebaCatalogTests`: verificación del catálogo de IDs.
  - `ReportValueFormatterTests`: formato numérico, fechas y timestamps.
- `PruebaCatalog.cs`: catálogo estático de los 11 IDs de prueba válidos.
- `BoletaRules.cs`: reglas post-query (estado final, reordenamiento de hemoglobinas).
- `ReportValueFormatter.cs`: formateo de valores de Npgsql (números, fechas, timestamps).
- `CsvReportWriter.cs`: generación de CSV con paridad byte-a-byte respecto al formato histórico.
- `ReportColumn.cs` / `ReportColumns.cs`: modelo de columnas del reporte.
- `EncodingConfig.cs`: registro thread-safe de code pages para Windows-1252.
- `ConnectionStringProvider.cs`: resolución de cadena de conexión desde variable de entorno o `appsettings.json`.
- `appsettings.Example.json`: plantilla sanitizada de configuración.
- Documentación: `AGENTS.md`, `docs/architecture.md`, `docs/changelog.md`, `docs/tasklist.md`.

### Changed

- `DatabaseService.cs` reducido: delega formateo, catálogo, reglas y CSV a sus módulos.
- Configuración movida de código hardcodeado a `appsettings.json` + variable de entorno `LAB2CSV_DB_CONNECTION`.
- `FechasForm.cs`: restauración de cursor, botón y visibilidad en bloque `finally`.
- CSV generado con encoding Windows-1252 sin BOM y terminador CRLF (verificado en tests).
- Estructura de proyecto simplificada de 3 proyectos a 1 proyecto + 1 proyecto de tests.

### Fixed

- Encoding de `FechasForm.cs`: corregido de ANSI a UTF-8 (el archivo original tenía caracteres mal codificados).
- Encoding del CSV de salida: garantizado Windows-1252 sin BOM mediante `CodePagesEncodingProvider`.
- Restauración de UI en `FechasForm`: el cursor, botón y formulario ahora se restauran incluso si la consulta falla.

### Security

- Credenciales de base de datos eliminadas del código fuente y movidas a `appsettings.json` (ignorado por Git) o variable de entorno.
- Se eliminó `repomix-output.xml` (artefacto generado) por contener la cadena de conexión histórica en texto plano; se agregó a `.gitignore` para prevenir recurrencia.
- **Nota**: las credenciales originales siguen en el historial Git. Se recomienda rotar las credenciales de PostgreSQL antes de usar esta versión en producción.
