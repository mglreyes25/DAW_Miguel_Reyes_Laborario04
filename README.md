# Calzado Innovador S.A. — Gestión de Órdenes de Producción

Aplicación web desarrollada en **ASP.NET Core MVC 8.0** + **Entity Framework Core (Code First)**
para el Laboratorio Integrador "Gestión de Órdenes de Producción y Procesos de Fabricación".

## Tecnologías
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8 (Code First + Migraciones)
- SQLite por defecto (fácil de correr sin instalar nada) — también incluye el paquete de SQL Server
- Bootstrap 5

## Modelo de datos

- **OrdenProduccion**: NumeroOrden, NombreProducto, CantidadAProducir, FechaCreacion,
  FechaEntregaEstimada, Observaciones.
- **ProcesoFabricacion**: Nombre, Descripcion, DuracionEstimadaHoras.
- **OrdenProceso** (tabla puente, relación **muchos a muchos**): OrdenProduccionId +
  ProcesoFabricacionId (clave primaria compuesta, evita duplicados), Completado, FechaCompletado.

El **Estado** y el **% de avance** de una orden se calculan dinámicamente a partir de cuántos
procesos asociados están marcados como `Completado`.

## Cómo ejecutar el proyecto

1. Instala el [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. Restaura los paquetes:
   ```
   dotnet restore
   ```
3. Crea la migración inicial y la base de datos (usa SQLite por defecto, no requiere instalar nada más):
   ```
   dotnet tool install --global dotnet-ef   (si no lo tienes instalado)
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   > Nota: `Program.cs` también llama a `db.Database.Migrate()` al iniciar, así que basta con
   > correr `dotnet ef migrations add InitialCreate` una vez; al ejecutar la app se aplicará sola.
4. Ejecuta la aplicación:
   ```
   dotnet run
   ```
5. Abre el navegador en la URL que indique la consola (por ejemplo `https://localhost:5001`).

### Usar SQL Server en lugar de SQLite
En `Program.cs`, comenta el bloque `UseSqlite(...)` y descomenta el bloque `UseSqlServer(...)`.
Ajusta la cadena `SqlServerConnection` en `appsettings.json` según tu instancia local.
Luego vuelve a generar las migraciones (`dotnet ef migrations add InitialCreate`).

## Funcionalidades implementadas
- CRUD completo de Órdenes de Producción (crear, editar, eliminar, listar, detalle).
- CRUD completo de Procesos de Fabricación (crear, editar, eliminar, listar).
- Asociación de uno o varios procesos a una orden mediante casillas de verificación,
  tanto al crear como al editar.
- Detalle de la orden con la lista de procesos asociados y botón para marcar cada
  proceso como completado/pendiente (esto alimenta el % de avance y el Estado).
- Validaciones del lado del servidor con Data Annotations: campos obligatorios,
  cantidad > 0, fechas válidas, nombres de proceso únicos, número de orden único,
  al menos un proceso asociado por orden, sin procesos duplicados en la misma orden
  (garantizado también por la clave primaria compuesta de la tabla puente).
- Mensajes de confirmación (TempData) para operaciones exitosas y de error.
- Interfaz responsiva con Bootstrap 5: navbar, tablas, formularios, badges de estado,
  barra de progreso de avance.
- Datos semilla (`HasData`) con 5 procesos típicos de una fábrica de zapatos
  (Corte, Costura, Ensamblado, Control de calidad, Empaque).

## Estructura del proyecto
```
CalzadoInnovador/
├── Controllers/
│   ├── HomeController.cs
│   ├── OrdenesProduccionController.cs
│   └── ProcesosFabricacionController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── OrdenProduccion.cs
│   ├── ProcesoFabricacion.cs
│   ├── OrdenProceso.cs
│   ├── EstadoOrden.cs
│   └── ViewModels/AsociarProcesosViewModel.cs
├── Views/
│   ├── Home/Index.cshtml
│   ├── OrdenesProduccion/ (Index, Create, Edit, Details, Delete)
│   ├── ProcesosFabricacion/ (Index, Create, Edit, Delete)
│   └── Shared/_Layout.cshtml
├── wwwroot/css/site.css
└── Program.cs
```
