# 🩸 Resultados Bloom Tamizaje

![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=flat&logo=windows&logoColor=white)
![Status](https://img.shields.io/badge/Status-Active-success)
![License](https://img.shields.io/badge/License-Apache%202.0-blue)

Aplicación de escritorio desarrollada en **C# con Windows Forms (.NET 9)** para el procesamiento automatizado de datos clínicos provenientes de la plataforma de tamizaje **Bloom**.

La herramienta implementa un flujo **ETL (Extract, Transform, Load)** que permite limpiar, validar y estructurar resultados para su integración con Sistemas de Información de Laboratorio (LIS) o bases de datos SQL Server.

---

## 📋 Descripción del Proyecto

El procesamiento manual de resultados de tamizaje masivo es propenso a errores y consume tiempo valioso.

Esta aplicación resuelve esa problemática mediante:

1. **Ingesta de archivos crudos** generados por equipos Bloom.
2. **Validación y limpieza de datos** con reglas configurables.
3. **Estandarización de formatos** para asegurar integridad clínica.
4. **Carga automatizada en SQL Server** o exportación estructurada.

Es una solución crítica para garantizar la fiabilidad en el reporte de pruebas de tamizaje neonatal/metabólico.

---

## 🚀 Características Principales

- 🖥 **Interfaz gráfica (WinForms):** Uso sencillo para personal de laboratorio.
- 🔄 **Automatización ETL:** Elimina manipulación manual de hojas de cálculo.
- 📊 **Normalización de Datos:** Estandariza variables, unidades y fechas.
- 🛡 **Validación de Integridad:** Detecta registros incompletos o valores fuera de rango.
- 🗄 **Integración con SQL Server:** Inserción segura mediante `System.Data` (ADO.NET).
- 📁 **Exportación Estructurada:** Generación de archivos CSV o Excel listos para auditoría.
- ⚡ **Procesamiento por lotes:** Maneja cientos de muestras en segundos.

---

## 🛠️ Tecnologías Utilizadas

- **Lenguaje:** C#
- **Framework:** .NET 9
- **UI:** Windows Forms
- **Acceso a Datos:** System.Data (ADO.NET)
- **Base de Datos:** SQL Server
- **IDE:** Visual Studio Community

---

## ⚙️ Instalación y Uso

### 1️⃣ Clonar el repositorio

```bash
git clone https://github.com/rots87/resultados-bloom-tamizaje.git
cd resultados-bloom-tamizaje
```

### 2️⃣ Abrir el proyecto

- Abrir el archivo `.sln` en Visual Studio 2022 o superior.
- Restaurar paquetes NuGet si es necesario.
- Configurar la cadena de conexión en `app.config`.

### 3️⃣ Ejecutar

- Presionar `F5` o ejecutar en modo Debug/Release.
- Cargar archivo de entrada desde la interfaz.
- Procesar y exportar resultados.

---

## 📂 Estructura del Proyecto

```text
resultados-bloom-tamizaje/
├── ResultadosBloom.UI/        # Proyecto WinForms (Interfaz)
├── ResultadosBloom.Core/      # Lógica de negocio y validaciones
├── ResultadosBloom.Data/      # Acceso a datos (SQL Server)
├── app.config                 # Configuración y connection string
├── ResultadosBloom.sln        # Solución principal
└── README.md
```

---

## 🔐 Configuración de Base de Datos

Ejemplo de cadena de conexión en `app.config`:

```xml
<connectionStrings>
  <add name="BloomDb"
       connectionString="Server=TU_SERVIDOR;Database=BloomDB;Trusted_Connection=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

⚠ Se recomienda **no subir credenciales reales al repositorio**.

---

## ⚖️ Licencia

Este proyecto está licenciado bajo la **Apache License 2.0**.  
Consulta el archivo `LICENSE` para más detalles.

### Permisos principales

- ✅ Uso comercial  
- ✅ Modificación  
- ✅ Distribución  
- ✅ Uso privado  

---

Desarrollado por **Rots87** 🚀
