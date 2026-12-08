Imports Microsoft.EntityFrameworkCore
Imports ApiProductos.Models

Namespace Data

    ''' <summary>
    ''' Contexto de Entity Framework: representa la sesión con la base de datos.
    ''' Las opciones (cadena de conexión, proveedor) llegan por inyección de dependencias.
    ''' </summary>
    Public Class AppDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of AppDbContext))
            MyBase.New(options)
        End Sub

        Public Property Productos As DbSet(Of Producto)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            modelBuilder.Entity(Of Producto)(
                Sub(e)
                    e.ToTable("Productos")
                    e.HasKey(Function(p) p.Id)
                    e.Property(Function(p) p.Nombre).IsRequired().HasMaxLength(100)
                    e.Property(Function(p) p.Descripcion).HasMaxLength(250)
                    e.Property(Function(p) p.Precio).HasPrecision(18, 2)
                End Sub)

            ' Datos iniciales de ejemplo
            modelBuilder.Entity(Of Producto)().HasData(
                New Producto With {.Id = 1, .Nombre = "Teclado", .Descripcion = "Teclado USB", .Precio = 85000D, .Stock = 10, .FechaCreacion = New DateTime(2026, 1, 1)},
                New Producto With {.Id = 2, .Nombre = "Mouse", .Descripcion = "Mouse óptico", .Precio = 45000D, .Stock = 25, .FechaCreacion = New DateTime(2026, 1, 1)})
        End Sub

    End Class

End Namespace
