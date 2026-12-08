Imports Microsoft.EntityFrameworkCore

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
                e.Property(Function(p) p.Descripcion).HasMaxLength(200)
                e.Property(Function(p) p.Precio).HasPrecision(10, 2)
                e.HasIndex(Function(p) p.Nombre).IsUnique()
            End Sub)
    End Sub

End Class
