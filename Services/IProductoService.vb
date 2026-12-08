Imports ApiProductos.Models

Namespace Services

    ''' <summary>
    ''' Contrato del servicio. El controlador depende de esta interfaz,
    ''' no de la clase concreta (inyección de dependencias).
    ''' </summary>
    Public Interface IProductoService
        Function ObtenerTodosAsync() As Task(Of List(Of Producto))
        Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto)
        Function CrearAsync(producto As Producto) As Task(Of Producto)
        Function ActualizarAsync(id As Integer, producto As Producto) As Task(Of Boolean)
        Function EliminarAsync(id As Integer) As Task(Of Boolean)
    End Interface

End Namespace
