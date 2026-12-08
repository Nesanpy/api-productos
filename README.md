# API REST - Productos

API REST desarrollada en VB.NET con ASP.NET Core, organizada en Controller, Service y Repository. Los datos se almacenan en SQL Server con Entity Framework Core.

## Requisitos

- .NET 10 SDK
- SQL Server (instancia `.\SQLEXPRESS`)

## Base de datos

La cadena de conexión está en `ApiProductos/appsettings.json` (`ConnectionStrings:ConexionBD`).

Al iniciar, la aplicación crea la base `ProductosDB` y la tabla `Productos` si no existen. Opcionalmente se puede ejecutar `Database/script.sql` en SQL Server, que además carga tres productos de ejemplo.

## Cómo ejecutar

```bash
cd ApiProductos
dotnet run
```

Swagger: http://localhost:5080/swagger

## Endpoints

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/productos` | Lista los productos. Filtro opcional: `?nombre=texto` | 200 |
| GET | `/api/productos/{id}` | Obtiene un producto por Id | 200, 404 |
| POST | `/api/productos` | Crea un producto | 201, 400, 409 |
| PUT | `/api/productos/{id}` | Modifica un producto | 200, 400, 404, 409 |
| DELETE | `/api/productos/{id}` | Elimina un producto | 204, 404 |

## Modelo

| Campo | Regla |
|---|---|
| Nombre | Obligatorio, máximo 100 caracteres, único (sin distinguir mayúsculas) |
| Descripcion | Opcional, máximo 200 caracteres |
| Precio | Mayor que cero |
| Stock | No negativo |
| FechaRegistro | Se asigna automáticamente al crear |

## Estructura

```
ApiProductos/
├── Controllers/    Endpoints HTTP
├── Servicios/      Lógica y reglas de negocio
├── Repositories/   Acceso a datos con EF Core
├── Models/         Entidad Producto
├── DTOs/           Datos de entrada y salida
├── Data/           AppDbContext
├── Middleware/     Manejo global de errores
├── Exceptions/     Excepciones de negocio (404, 409)
└── Program.vb      Inyección de dependencias y pipeline
```

Los errores inesperados se registran en el log y se devuelven como un 500 con mensaje genérico.

## Pruebas rápidas en Swagger

1. `POST /api/productos` con `{"nombre":"Auriculares","precio":150000,"stock":12}` devuelve 201.
2. Repetir con `"nombre":"AURICULARES"` devuelve 409.
3. `POST` con `{"nombre":"","precio":0,"stock":-1}` devuelve 400.
4. `GET /api/productos?nombre=aur` devuelve 200 con el producto.
5. `PUT /api/productos/{id}` con datos nuevos devuelve 200.
6. `GET /api/productos/999` devuelve 404.
7. `DELETE /api/productos/{id}` devuelve 204.
