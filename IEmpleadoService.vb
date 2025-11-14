''' <summary>
''' Interfaz que define el contrato para operaciones de negocio de empleados
''' </summary>
Public Interface IEmpleadoService
    ''' <summary>
    ''' Obtiene todos los empleados
    ''' </summary>
    ''' <returns>Lista de todos los empleados</returns>
    Function ObtenerTodos() As List(Of Empleado)

    ''' <summary>
    ''' Obtiene un empleado por su ID
    ''' </summary>
    ''' <param name="id">ID del empleado</param>
    ''' <returns>El empleado encontrado o Nothing si no existe</returns>
    Function ObtenerPorId(id As Integer) As Empleado

    ''' <summary>
    ''' Busca empleados por criterio (nombre o ID)
    ''' </summary>
    ''' <param name="criterio">Criterio de búsqueda</param>
    ''' <returns>Lista de empleados que coinciden con el criterio</returns>
    Function Buscar(criterio As String) As List(Of Empleado)

    ''' <summary>
    ''' Crea un nuevo empleado
    ''' </summary>
    ''' <param name="empleado">El empleado a crear</param>
    ''' <returns>True si se creó exitosamente, False en caso contrario</returns>
    Function Crear(empleado As Empleado) As Boolean

    ''' <summary>
    ''' Actualiza un empleado existente
    ''' </summary>
    ''' <param name="empleado">El empleado con los datos actualizados</param>
    ''' <returns>True si se actualizó exitosamente, False en caso contrario</returns>
    Function Actualizar(empleado As Empleado) As Boolean

    ''' <summary>
    ''' Elimina un empleado por su ID
    ''' </summary>
    ''' <param name="id">ID del empleado a eliminar</param>
    ''' <returns>True si se eliminó exitosamente, False en caso contrario</returns>
    Function Eliminar(id As Integer) As Boolean
End Interface
