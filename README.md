# Tisup - Gestión de Tickets e Incidentes

Tisup es una solución web desarrollada en **.NET 8** utilizando **Blazor Server**. El sistema permite centralizar la administración de incidencias técnicas, permitiendo el seguimiento desde la apertura hasta la resolución de cada ticket.

## 🛠️ Tecnologías
* **Framework:** .NET 8 (Blazor Interactive Server)
* **ORM:** Entity Framework Core (Code First)
* **Base de Datos:** SQL Server
* **UI:** Bootstrap 5

## 📌 Características
* **Gestión de Empleados:** CRUD completo para el alta y mantenimiento de técnicos.
* **Control de Tickets:** Registro de incidentes con asignación de técnicos y estados.
* **Base de Datos Relacional:** Implementación de relaciones 1:N entre Tickets, Empleados y Estados.
* **Actualización en Tiempo Real:** Interfaz reactiva gracias al renderizado de Blazor Server.

## 🚀 Instalación y Uso
1. Clonar el repositorio.
2. Configurar el `ConnectionString` en el archivo `appsettings.json`.
3. Ejecutar las migraciones desde la Consola.