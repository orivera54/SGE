''' <summary>
''' Implementa las operaciones de negocio relacionadas con empleados.
''' Coordina el repositorio y el validador (Requisitos 6.1, 6.2).
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class EmpleadoService
    Implements IEmpleadoService

    Private ReadOnly _repository As IEmpleadoRepository
    Private ReadOnly _validador As IValidador

    ''' <summary>
    ''' Constructor con inyección de dependencias.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa el servicio con las dependencias necesarias (repositorio y validador).
    ''' </summary>
    ''' <param name="repository">Repositorio de empleados para acceso a datos</param>
    ''' <param name="validador">Validador de reglas de negocio de empleados</param>
    Public Sub New(repository As IEmpleadoRepository, validador As IValidador)
        If repository Is Nothing Then
            Throw New ArgumentNullException(NameOf(repository))
        End If
        If validador Is Nothing Then
            Throw New ArgumentNullException(NameOf(validador))
        End If

        _repository = repository
        _validador = validador
    End Sub

    ''' <summary>
    ''' Obtiene todos los empleados del repositorio.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Recupera la lista completa de empleados desde el repositorio.
    ''' </summary>
    ''' <returns>Lista de todos los empleados</returns>
    Public Function ObtenerTodos() As List(Of Empleado) Implements IEmpleadoService.ObtenerTodos
        Try
            Return _repository.ObtenerTodos()
        Catch ex As Exception
            Throw New Exception("Error al obtener la lista de empleados.", ex)
        End Try
    End Function

    ''' <summary>
    ''' Obtiene un empleado específico por su ID.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Busca y retorna un empleado por su identificador único.
    ''' </summary>
    ''' <param name="id">ID del empleado a buscar</param>
    ''' <returns>Objeto Empleado si se encuentra, Nothing si no existe</returns>
    Public Function ObtenerPorId(id As Integer) As Empleado Implements IEmpleadoService.ObtenerPorId
        If id <= 0 Then
            Throw New ArgumentException("El ID debe ser mayor a cero.", NameOf(id))
        End If

        Try
            Return _repository.ObtenerPorId(id)
        Catch ex As Exception
            Throw New Exception($"Error al obtener el empleado con ID {id}.", ex)
        End Try
    End Function

    ''' <summary>
    ''' Busca empleados por criterio (nombre o ID).
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Realiza búsqueda de empleados por nombre parcial o ID exacto.
    ''' </summary>
    ''' <param name="criterio">Texto de búsqueda (nombre o ID)</param>
    ''' <returns>Lista de empleados que coinciden con el criterio</returns>
    Public Function Buscar(criterio As String) As List(Of Empleado) Implements IEmpleadoService.Buscar
        If String.IsNullOrWhiteSpace(criterio) Then
            Return ObtenerTodos()
        End If

        Try
            Return _repository.Buscar(criterio)
        Catch ex As Exception
            Throw New Exception("Error al buscar empleados.", ex)
        End Try
    End Function

    ''' <summary>
    ''' Crea un nuevo empleado después de validar sus datos.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Valida los datos del empleado según las reglas de negocio y lo inserta en el repositorio.
    ''' </summary>
    ''' <param name="empleado">Objeto Empleado con los datos a crear</param>
    ''' <returns>True si se creó exitosamente, False en caso contrario</returns>
    Public Function Crear(empleado As Empleado) As Boolean Implements IEmpleadoService.Crear
        If empleado Is Nothing Then
            Throw New ArgumentNullException(NameOf(empleado))
        End If

        ' Validar el empleado antes de crear (Requisitos 2.1-2.5)
        Dim resultadoValidacion As ValidationResult = _validador.ValidarEmpleado(empleado)
        If Not resultadoValidacion.EsValido Then
            Dim mensajeError As String = String.Join(Environment.NewLine, resultadoValidacion.Errores)
            Throw New Exception($"Validación fallida:{Environment.NewLine}{mensajeError}")
        End If

        Try
            Return _repository.Insertar(empleado)
        Catch ex As Exception
            Throw New Exception("Error al crear el empleado.", ex)
        End Try
    End Function

    ''' <summary>
    ''' Actualiza un empleado existente después de validar sus datos.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Valida los datos del empleado y actualiza el registro en el repositorio.
    ''' </summary>
    ''' <param name="empleado">Objeto Empleado con los datos actualizados</param>
    ''' <returns>True si se actualizó exitosamente, False en caso contrario</returns>
    Public Function Actualizar(empleado As Empleado) As Boolean Implements IEmpleadoService.Actualizar
        If empleado Is Nothing Then
            Throw New ArgumentNullException(NameOf(empleado))
        End If

        If empleado.Id <= 0 Then
            Throw New ArgumentException("El ID del empleado debe ser mayor a cero.", NameOf(empleado))
        End If

        ' Validar el empleado antes de actualizar 
        Dim resultadoValidacion As ValidationResult = _validador.ValidarEmpleado(empleado)
        If Not resultadoValidacion.EsValido Then
            Dim mensajeError As String = String.Join(Environment.NewLine, resultadoValidacion.Errores)
            Throw New Exception($"Validación fallida:{Environment.NewLine}{mensajeError}")
        End If

        Try
            Return _repository.Actualizar(empleado)
        Catch ex As Exception
            Throw New Exception("Error al actualizar el empleado.", ex)
        End Try
    End Function

    ''' <summary>
    ''' Elimina un empleado por su ID.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Elimina permanentemente un empleado del repositorio.
    ''' </summary>
    ''' <param name="id">ID del empleado a eliminar</param>
    ''' <returns>True si se eliminó exitosamente, False en caso contrario</returns>
    Public Function Eliminar(id As Integer) As Boolean Implements IEmpleadoService.Eliminar
        If id <= 0 Then
            Throw New ArgumentException("El ID debe ser mayor a cero.", NameOf(id))
        End If

        Try
            Return _repository.Eliminar(id)
        Catch ex As Exception
            Throw New Exception($"Error al eliminar el empleado con ID {id}.", ex)
        End Try
    End Function
End Class
