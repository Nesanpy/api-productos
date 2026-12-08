Imports Microsoft.AspNetCore.Mvc
Imports ApiProductos.Models
Imports ApiProductos.Services

Namespace Controllers

    ''' <summary>
    ''' API REST de productos:
    '''   GET    api/productos        -> lista todos
    '''   GET    api/productos/{id}   -> obtiene uno
    '''   POST   api/productos        -> crea
    '''   PUT    api/productos/{id}   -> actualiza
    '''   DELETE api/productos/{id}   -> elimina
    ''' </summary>
    <ApiController>
    <Route("api/[controller]")>
    Public Class ProductosController
        Inherits ControllerBase

        Private ReadOnly _servicio As IProductoService

        ' ASP.NET Core inyecta aquí la implementación registrada en Program.vb
        Public Sub New(servicio As IProductoService)
            _servicio = servicio
        End Sub

        <HttpGet>
        Public Async Function ObtenerTodos() As Task(Of IActionResult)
            Dim lista = Await _servicio.ObtenerTodosAsync()
            Return Ok(lista)
        End Function

        <HttpGet("{id:int}")>
        Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
            Dim producto = Await _servicio.ObtenerPorIdAsync(id)
            If producto Is Nothing Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return Ok(producto)
        End Function

        <HttpPost>
        Public Async Function Crear(<FromBody> producto As Producto) As Task(Of IActionResult)
            Dim creado = Await _servicio.CrearAsync(producto)
            Return CreatedAtAction(NameOf(ObtenerPorId), New With {.id = creado.Id}, creado)
        End Function

        <HttpPut("{id:int}")>
        Public Async Function Actualizar(id As Integer, <FromBody> producto As Producto) As Task(Of IActionResult)
            Dim actualizado = Await _servicio.ActualizarAsync(id, producto)
            If Not actualizado Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return NoContent()
        End Function

        <HttpDelete("{id:int}")>
        Public Async Function Eliminar(id As Integer) As Task(Of IActionResult)
            Dim eliminado = Await _servicio.EliminarAsync(id)
            If Not eliminado Then Return NotFound(New With {.mensaje = $"No existe el producto {id}"})
            Return NoContent()
        End Function

    End Class

End Namespace
