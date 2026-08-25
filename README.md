# Addon Localización Ramo EC - Generador ATS y Carga XML (Campos LVS)

Este proyecto es una variante del **Add-on para SAP Business One (versión para SAP HANA)** desarrollado en **C# y .NET Framework** utilizando el SDK de SAP (UI API y DI API). Está diseñado específicamente para cubrir los requerimientos de localización fiscal de **Ecuador (SRI)** utilizando la estructura de campos definidos por usuario (UDFs) y tablas correspondientes a la especificación de **Campos LVS**.

---

## 🚀 Características Principales

### 1. Generador ATS (Anexo Transaccional Simplificado)
* **Extracción Basada en Campos LVS**: Procesa datos de transacciones de compra, venta, exportaciones y documentos anulados mapeando la lógica a campos definidos por usuario bajo la especificación LVS.
* **Módulos Soportados**:
  * **Compras**: Detalle de adquisiciones, retenciones y reembolsos.
  * **Ventas y Exportaciones**: Detalle de ventas por establecimiento y exportaciones realizadas.
  * **Anulados**: Registro de comprobantes físicos o electrónicos anulados.
* **Estructura XML SRI**: Genera el archivo XML compatible con la plataforma de validación del Servicio de Rentas Internas (SRI).

### 2. Carga y Descarga de XML (Comprobantes Electrónicos)
* **Descarga Automatizada**: Integración con **Selenium WebDriver** (a través de `DotNetSriUtil`) para autenticar en el portal web del SRI y descargar comprobantes electrónicos recibidos.
* **Procesamiento de Comprobantes**: Validador e importador de archivos XML para simplificar el registro de facturas y retenciones en SAP.
* **Consulta de Autorizaciones**: Web Service configurado para validar y procesar autorizaciones directamente desde el SRI (`AutorizacionComprobantesOfflineService`).

---

## 🛠️ Tecnologías y Librerías Utilizadas

* **Lenguaje**: C# (.NET Framework)
* **SDK de SAP B1**: SAPbouiCOM (UI API) y SAPbobsCOM (DI API) con Framework de formularios `.b1f`.
* **Base de Datos**: SAP HANA (`Sap.Data.Hana`).
* **Lógica de Automatización**: Selenium WebDriver.
* **Librería SRI**: Subproyecto `DotNetSriUtil` para manejo de descargas de comprobantes electrónicos.

---

## 📂 Estructura del Proyecto

* **`ATS/`**: Directorio principal de la solución.
  * **`Ats.sln`**: Solución de Visual Studio.
  * **`Ats/`**: Proyecto principal del Add-on SAP.
    * **`Form1.b1f` / `Form1.b1f.cs`**: Formulario del Generador ATS.
    * **`CargaXML.b1f` / `CargaXML.b1f.cs`**: Formulario de carga y automatización de descargas XML.
    * **`Entities/`**: Modelos de datos para el XML del ATS.
    * **`Utils/`**: Utilidades de base de datos (`Database.cs`), validadores (`FacturaValidator.cs`) y logs.
  * **`DotNetSriUtil/`**: Biblioteca de clases secundaria para la lógica de automatización y descarga de comprobantes mediante Selenium (`SriUtil.cs`).

---

## ⚠️ Requisitos Importantes para el Despliegue

### 1. Base de Datos (SAP HANA)
Requiere que estén creados los procedimientos almacenados específicos de la localización de campos LVS en la base de datos de SAP HANA.

### 2. Tablas y Campos de Usuario (UDFs)
Asegúrese de contar con la estructura de metadatos (campos `@LVS_PARAMS` y campos de usuario específicos como U_LVS_...) creados en SAP Business One antes de iniciar el Add-on.

### 3. Google Chrome Portable
La automatización de descargas requiere de una versión portátil de Google Chrome y su correspondiente `chromedriver.exe` en la carpeta de ejecución de la aplicación, los cuales han sido excluidos del repositorio mediante el archivo `.gitignore` para optimizar el tamaño.
