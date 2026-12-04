# Sistema de Gestión de Biblioteca (WinForms + SQL Server)

Aplicación de escritorio desarrollada en **C# (.NET 10 / Windows Forms)** conectada a **SQL Server** para administrar el catálogo de una biblioteca (`BibliotecaDB1`), incluyendo operaciones CRUD completas y generación de reportes descargables en **PDF** y **Excel**.

## Características principales

* **Gestión de libros (CRUD):**
  * Registro de nuevos libros con validación de campos obligatorios y control de códigos duplicados.
  * Visualización del catálogo en tiempo real mediante `DataGridView`.
  * Edición y eliminación de registros seleccionados con confirmación previa.
  * Limpieza rápida del formulario.
* **Módulo de reportes (`FormReportes`):**
  * Vista general de los libros almacenados en la base de datos.
  * Exportación de reportes a **PDF** utilizando **QuestPDF**.
  * Exportación de hojas de cálculo a **Excel (`.xlsx`)** utilizando **ClosedXML**.

## Tecnologías utilizadas

* **Lenguaje y Framework:** C# / .NET 10 (Windows Forms)
* **Base de datos:** SQL Server (`Microsoft.Data.SqlClient`)
* **Generación de PDF:** `QuestPDF`
* **Generación de Excel:** `ClosedXML`

## Estructura de la base de datos

El proyecto trabaja sobre la base de datos **`BibliotecaDB1`** y la tabla **`Libros`**:

| Columna | Tipo de dato | Descripción |
| :--- | :--- | :--- |
| `IdLibro` | `INT` (PK, Identity) | Identificador interno del registro |
| `CodigoLibro` | `VARCHAR` / `NVARCHAR` (Unique) | Código único del libro |
| `Titulo` | `NVARCHAR` | Título de la obra |
| `Autor` | `NVARCHAR` | Autor del libro |
| `Genero` | `NVARCHAR` | Categoría o género literario |
| `AnioPublicacion` | `INT` | Año de publicación |
| `Estado` | `VARCHAR` / `NVARCHAR` | Estado actual (`Disponible` o `Prestado`) |

## Cómo ejecutar el proyecto

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/Jthommy-gif/practica-sistema-biblioteca-winforms.git](https://github.com/Jthommy-gif/practica-sistema-biblioteca-winforms.git)

1.Crear la base de datos BibliotecaDB1 y la tabla Libros en tu instancia de SQL Server.

2.Verificar o ajustar la cadena de conexión en Form1.cs y FormReportes.cs según tu servidor local (Server=localhost\SQLEXPRESS02;Database=BibliotecaDB1;...).

3.Abrir PracticaForms1.slnx en Visual Studio, restaurar los paquetes NuGet (Microsoft.Data.SqlClient, QuestPDF, ClosedXML) y ejecutar la solución.

### Cómo agregarlo y subirlo a GitHub desde Git Bash

1. Crea el archivo `README.md` en la raíz de `PracticaForms1` (puedes hacerlo desde Visual Studio o en Git Bash).
2. Súbelo con:

```bash
git add README.md
git commit -m "Agrega README.md con documentación del proyecto"
git push


   
