# ApiProductos — CRUD con API REST en Visual Basic, Entity Framework e inyección de dependencias

API REST en **VB.NET (ASP.NET Core 8)** que realiza un CRUD de productos usando
**Entity Framework Core** con **SQL Server** e **inyección de dependencias**.

## Estructura

```
ApiProductos/
├── Program.vb                     -> registro de servicios (DI) y arranque
├── appsettings.json               -> cadena de conexión
├── Models/Producto.vb             -> entidad
├── Data/AppDbContext.vb           -> DbContext de Entity Framework
├── Services/IProductoService.vb   -> interfaz (contrato)
├── Services/ProductoService.vb    -> implementación del CRUD con EF
├── Controllers/ProductosController.vb -> endpoints REST
└── ApiProductos.http              -> peticiones de prueba
```

## Cómo funciona la inyección de dependencias

En `Program.vb`:

```vb
builder.Services.AddDbContext(Of AppDbContext)(Sub(o) o.UseSqlServer(cadena))
builder.Services.AddScoped(Of IProductoService, ProductoService)()
```

- El controlador pide un `IProductoService` en su constructor.
- ASP.NET Core le entrega un `ProductoService`, que a su vez recibe el `AppDbContext`.
- Nadie usa `New` para crear esas dependencias: las resuelve el contenedor.

## Requisitos

- Visual Studio 2022 (carga de trabajo "ASP.NET y desarrollo web") o .NET 8 SDK
- SQL Server o SQL Server Express LocalDB (viene con Visual Studio)

## Ejecutar

1. Abrí `ApiProductos.sln` en Visual Studio (o `dotnet run` en la carpeta).
2. Si no usás LocalDB, cambiá la cadena `Conexion` en `appsettings.json`, por ejemplo:
   `Server=localhost;Database=IpdmProductosDb;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True`
3. Presioná F5. Se abre Swagger en `https://localhost:7080/swagger`.
4. La base `IpdmProductosDb` y la tabla `Productos` se crean solas al iniciar
   (`EnsureCreated`), con dos productos de ejemplo.

## Endpoints

| Método | Ruta                 | Acción            |
|--------|----------------------|-------------------|
| GET    | /api/productos       | Listar todos      |
| GET    | /api/productos/{id}  | Obtener por id    |
| POST   | /api/productos       | Crear             |
| PUT    | /api/productos/{id}  | Actualizar        |
| DELETE | /api/productos/{id}  | Eliminar          |

## Nota sobre migraciones

Se usa `EnsureCreated()` porque las herramientas de migraciones de EF Core
generan código en C#. Si querés migraciones en VB, existe el paquete
`EntityFrameworkCore.VisualBasic`; en ese caso reemplazá `EnsureCreated()`
por `Migrate()`.
