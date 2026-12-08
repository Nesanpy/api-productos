Public Class ProductoService
    Implements IProductoService

    Private ReadOnly repository As IProductoRepository

    Public Sub New(repository As IProductoRepository)
        Me.repository = repository
    End Sub

    Public Async Function ObtenerTodosAsync(nombre As String) As Task(Of List(Of ProductoRespuestaDto)) Implements IProductoService.ObtenerTodosAsync
        Dim productos = Await repository.ObtenerTodosAsync(nombre)
        Return productos.Select(Function(p) ADto(p)).ToList()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of ProductoRespuestaDto) Implements IProductoService.ObtenerPorIdAsync
        Dim producto = Await repository.ObtenerPorIdAsync(id)
        If producto Is Nothing Then Throw NoEncontrado(id)
        Return ADto(producto)
    End Function

    Public Async Function CrearAsync(dto As ProductoDto) As Task(Of ProductoRespuestaDto) Implements IProductoService.CrearAsync
        Dim nombre = dto.Nombre.Trim()
        If Await repository.ExisteNombreAsync(nombre, 0) Then
            Throw New ConflictException("Ya existe un producto con ese nombre.")
        End If

        Dim producto As New Producto With {
            .Nombre = nombre,
            .Descripcion = dto.Descripcion?.Trim(),
            .Precio = dto.Precio,
            .Stock = dto.Stock,
            .FechaRegistro = DateTime.Now
        }

        Await repository.AgregarAsync(producto)
        Return ADto(producto)
    End Function

    Public Async Function ModificarAsync(id As Integer, dto As ProductoDto) As Task(Of ProductoRespuestaDto) Implements IProductoService.ModificarAsync
        Dim producto = Await repository.ObtenerPorIdAsync(id)
        If producto Is Nothing Then Throw NoEncontrado(id)

        Dim nombre = dto.Nombre.Trim()
        If Await repository.ExisteNombreAsync(nombre, id) Then
            Throw New ConflictException("Ya existe otro producto con ese nombre.")
        End If

        producto.Nombre = nombre
        producto.Descripcion = dto.Descripcion?.Trim()
        producto.Precio = dto.Precio
        producto.Stock = dto.Stock

        Await repository.ModificarAsync(producto)
        Return ADto(producto)
    End Function

    Public Async Function EliminarAsync(id As Integer) As Task Implements IProductoService.EliminarAsync
        Dim producto = Await repository.ObtenerPorIdAsync(id)
        If producto Is Nothing Then Throw NoEncontrado(id)

        Await repository.EliminarAsync(producto)
    End Function

    Private Shared Function ADto(producto As Producto) As ProductoRespuestaDto
        Return New ProductoRespuestaDto With {
            .Id = producto.Id,
            .Nombre = producto.Nombre,
            .Descripcion = producto.Descripcion,
            .Precio = producto.Precio,
            .Stock = producto.Stock,
            .FechaRegistro = producto.FechaRegistro
        }
    End Function

    Private Shared Function NoEncontrado(id As Integer) As NotFoundException
        Return New NotFoundException($"No existe un producto con id {id}.")
    End Function

End Class
