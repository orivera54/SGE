''' <summary>
''' Interfaz que define el contrato para operaciones de persistencia de empleados
''' </summary>
Public Interface IEmpleadoRepository
    ''' <summary>
    ''' Obtiene todos los empleados de la base de datos
    ''' </summary>
    ''' <returns>Lista de empleados</returns>
    Function ObtenerTodos() As List(Of Empleado)
    
    ''' <summary>
    ''' Obtiene un empleado por su ID
    ''' </summary>
    ''' <param name="id">ID del empleado</param>
    ''' <returns>Empleado encontrado o Nothing si no existe</returns>
    Function ObtenerPorId(id As Integer) As Empleado
    
    ''' <summary>
    ''' Busca empleados por criterio (nombre o ID)
    ''' </summary>
    ''' <param name="criterio">Criterio de búsqueda</param>
    ''' <returns>Lista de empleados que coinciden con el criterio</returns>
    Function Buscar(criterio As String) As List(Of Empleado)
    
    ''' <summary>
    ''' Inserta un nuevo empleado en la base de datos
    ''' </summary>
    ''' <param name="empleado">Empleado a insertar</param>
    ''' <returns>True si la operación fue exitosa</returns>
    Function Insertar(empleado As Empleado) As Boolean
    
    ''' <summary>
    ''' Actualiza un empleado existente en la base de datos
    ''' </summary>
    ''' <param name="empleado">Empleado con datos actualizados</param>
    ''' <returns>True si la operación fue exitosa</returns>
    Function Actualizar(empleado As Empleado) As Boolean
    
    ''' <summary>
    ''' Elimina un empleado de la base de datos
    ''' </summary>
    ''' <param name="id">ID del empleado a eliminar</param>
    ''' <returns>True si la operación fue exitosa</returns>
    Function Eliminar(id As Integer) As Boolean
End Interface
