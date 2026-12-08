Imports Microsoft.EntityFrameworkCore
Imports ApiProductos.Data
Imports ApiProductos.Models

Namespace Services

    ''' <summary>
    ''' Implementación del CRUD con Entity Framework.
    ''' El AppDbContext se recibe por el constructor (inyección de dependencias).
    ''' </summary>
    Public Class ProductoService
        Implements IProductoService

        Private ReadOnly _contexto As AppDbContext

        Public Sub New(contexto As AppDbContext)
            _contexto = contexto
        End Sub

        Public Async Function ObtenerTodosAsync() As Task(Of List(Of Producto)) _
            Implements IProductoService.ObtenerTodosAsync

            Return Await _contexto.Productos.AsNoTracking().OrderBy(Function(p) p.Id).ToListAsync()
        End Function

        Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto) _
            Implements IProductoService.ObtenerPorIdAsync

            Return Await _contexto.Productos.AsNoTracking().FirstOrDefaultAsync(Function(p) p.Id = id)
        End Function

        Public Async Function CrearAsync(producto As Producto) As Task(Of Producto) _
            Implements IProductoService.CrearAsync

            producto.Id = 0 ' lo genera la base de datos
            producto.FechaCreacion = DateTime.Now
            _contexto.Productos.Add(producto)
            Await _contexto.SaveChangesAsync()
            Return producto
        End Function

        Public Async Function ActualizarAsync(id As Integer, producto As Producto) As Task(Of Boolean) _
            Implements IProductoService.ActualizarAsync

            Dim existente = Await _contexto.Productos.FirstOrDefaultAsync(Function(p) p.Id = id)
            If existente Is Nothing Then Return False

            existente.Nombre = producto.Nombre
            existente.Descripcion = producto.Descripcion
            existente.Precio = producto.Precio
            existente.Stock = producto.Stock

            Await _contexto.SaveChangesAsync()
            Return True
        End Function

        Public Async Function EliminarAsync(id As Integer) As Task(Of Boolean) _
            Implements IProductoService.EliminarAsync

            Dim existente = Await _contexto.Productos.FirstOrDefaultAsync(Function(p) p.Id = id)
            If existente Is Nothing Then Return False

            _contexto.Productos.Remove(existente)
            Await _contexto.SaveChangesAsync()
            Return True
        End Function

    End Class

End Namespace
