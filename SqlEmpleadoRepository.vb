Imports System.Data.SqlClient

''' <summary>
''' Implementación de IEmpleadoRepository para SQL Server.
''' Utiliza procedimientos almacenados para todas las operaciones CRUD.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class SqlEmpleadoRepository
    Implements IEmpleadoRepository
    
    Private ReadOnly _connectionManager As IConnectionManager
    
    ''' <summary>
    ''' Constructor que inicializa el repositorio con un gestor de conexiones.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inyecta el gestor de conexiones necesario para las operaciones de base de datos.
    ''' </summary>
    ''' <param name="connectionManager">Gestor de conexiones a la base de datos</param>
    Public Sub New(connectionManager As IConnectionManager)
        If connectionManager Is Nothing Then
            Throw New ArgumentNullException(NameOf(connectionManager))
        End If
        _connectionManager = connectionManager
    End Sub
    
    ''' <summary>
    ''' Obtiene todos los empleados usando el procedimiento almacenado sp_ObtenerTodosEmpleados.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Ejecuta el SP que retorna todos los empleados ordenados por nombre.
    ''' </summary>
    ''' <returns>Lista de todos los empleados en la base de datos</returns>
    Public Function ObtenerTodos() As List(Of Empleado) Implements IEmpleadoRepository.ObtenerTodos
        Dim empleados As New List(Of Empleado)()
        
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_ObtenerTodosEmpleados", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    
                    conexion.Open()
                    Using reader As SqlDataReader = comando.ExecuteReader()
                        While reader.Read()
                            empleados.Add(MapearEmpleado(reader))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException("Error al obtener todos los empleados", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al obtener empleados", ex)
        End Try
        
        Return empleados
    End Function
    
    ''' <summary>
    ''' Obtiene un empleado por ID usando el procedimiento almacenado sp_ObtenerEmpleadoPorId.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Busca un empleado específico por su identificador único.
    ''' </summary>
    ''' <param name="id">ID del empleado a buscar</param>
    ''' <returns>Objeto Empleado si existe, Nothing si no se encuentra</returns>
    Public Function ObtenerPorId(id As Integer) As Empleado Implements IEmpleadoRepository.ObtenerPorId
        Dim empleado As Empleado = Nothing
        
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_ObtenerEmpleadoPorId", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.AddWithValue("@Id", id)
                    
                    conexion.Open()
                    Using reader As SqlDataReader = comando.ExecuteReader()
                        If reader.Read() Then
                            empleado = MapearEmpleado(reader)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException($"Error al obtener el empleado con ID {id}", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al obtener empleado por ID", ex)
        End Try
        
        Return empleado
    End Function
    
    ''' <summary>
    ''' Busca empleados por criterio usando el procedimiento almacenado sp_BuscarEmpleados.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Realiza búsqueda por ID exacto o nombre parcial (case-insensitive).
    ''' </summary>
    ''' <param name="criterio">Texto de búsqueda (ID o nombre)</param>
    ''' <returns>Lista de empleados que coinciden con el criterio</returns>
    Public Function Buscar(criterio As String) As List(Of Empleado) Implements IEmpleadoRepository.Buscar
        Dim empleados As New List(Of Empleado)()
        
        If String.IsNullOrWhiteSpace(criterio) Then
            Return ObtenerTodos()
        End If
        
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_BuscarEmpleados", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.AddWithValue("@Criterio", criterio)
                    
                    conexion.Open()
                    Using reader As SqlDataReader = comando.ExecuteReader()
                        While reader.Read()
                            empleados.Add(MapearEmpleado(reader))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException($"Error al buscar empleados con criterio '{criterio}'", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al buscar empleados", ex)
        End Try
        
        Return empleados
    End Function
    
    ''' <summary>
    ''' Inserta un nuevo empleado usando el procedimiento almacenado sp_InsertarEmpleado.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Crea un nuevo registro de empleado y asigna el ID generado al objeto.
    ''' </summary>
    ''' <param name="empleado">Objeto Empleado con los datos a insertar</param>
    ''' <returns>True si se insertó correctamente, False en caso contrario</returns>
    Public Function Insertar(empleado As Empleado) As Boolean Implements IEmpleadoRepository.Insertar
        If empleado Is Nothing Then
            Throw New ArgumentNullException(NameOf(empleado))
        End If
        
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_InsertarEmpleado", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    
                    comando.Parameters.AddWithValue("@NombreCompleto", empleado.NombreCompleto)
                    comando.Parameters.AddWithValue("@FechaContratacion", empleado.FechaContratacion)
                    comando.Parameters.AddWithValue("@Cargo", empleado.Cargo)
                    comando.Parameters.AddWithValue("@Salario", empleado.Salario)
                    comando.Parameters.AddWithValue("@Departamento", empleado.Departamento)
                    
                    conexion.Open()
                    Dim nuevoId As Object = comando.ExecuteScalar()
                    
                    If nuevoId IsNot Nothing AndAlso IsNumeric(nuevoId) Then
                        empleado.Id = Convert.ToInt32(nuevoId)
                        Return True
                    End If
                    
                    Return False
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException("Error al insertar el empleado", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al insertar empleado", ex)
        End Try
    End Function
    
    ''' <summary>
    ''' Actualiza un empleado existente usando el procedimiento almacenado sp_ActualizarEmpleado.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Modifica todos los campos del empleado excepto el ID.
    ''' </summary>
    ''' <param name="empleado">Objeto Empleado con los datos actualizados</param>
    ''' <returns>True si se actualizó correctamente, False si no se encontró el registro</returns>
    Public Function Actualizar(empleado As Empleado) As Boolean Implements IEmpleadoRepository.Actualizar
        If empleado Is Nothing Then
            Throw New ArgumentNullException(NameOf(empleado))
        End If
        
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_ActualizarEmpleado", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    
                    comando.Parameters.AddWithValue("@Id", empleado.Id)
                    comando.Parameters.AddWithValue("@NombreCompleto", empleado.NombreCompleto)
                    comando.Parameters.AddWithValue("@FechaContratacion", empleado.FechaContratacion)
                    comando.Parameters.AddWithValue("@Cargo", empleado.Cargo)
                    comando.Parameters.AddWithValue("@Salario", empleado.Salario)
                    comando.Parameters.AddWithValue("@Departamento", empleado.Departamento)
                    
                    conexion.Open()
                    Dim resultado As Object = comando.ExecuteScalar()

                    If resultado IsNot Nothing AndAlso IsNumeric(resultado) Then
                        Return Convert.ToInt32(resultado) > 0
                    End If

                    Return False
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException($"Error al actualizar el empleado con ID {empleado.Id}", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al actualizar empleado", ex)
        End Try
    End Function

    ''' <summary>
    ''' Elimina un empleado usando el procedimiento almacenado sp_EliminarEmpleado.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Elimina permanentemente el registro del empleado de la base de datos.
    ''' </summary>
    ''' <param name="id">ID del empleado a eliminar</param>
    ''' <returns>True si se eliminó correctamente, False si no se encontró el registro</returns>
    Public Function Eliminar(id As Integer) As Boolean Implements IEmpleadoRepository.Eliminar
        Try
            Using conexion As SqlConnection = _connectionManager.ObtenerConexion()
                Using comando As New SqlCommand("sp_EliminarEmpleado", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.AddWithValue("@Id", id)

                    conexion.Open()
                    Dim resultado As Object = comando.ExecuteScalar()

                    If resultado IsNot Nothing AndAlso IsNumeric(resultado) Then
                        Return Convert.ToInt32(resultado) > 0
                    End If

                    Return False
                End Using
            End Using
        Catch ex As SqlException
            Throw New DatabaseException($"Error al eliminar el empleado con ID {id}", ex)
        Catch ex As Exception
            Throw New DatabaseException("Error inesperado al eliminar empleado", ex)
        End Try
    End Function
    
    ''' <summary>
    ''' Mapea un SqlDataReader a un objeto Empleado.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Convierte una fila del resultado SQL en un objeto Empleado.
    ''' </summary>
    ''' <param name="reader">SqlDataReader con los datos del empleado</param>
    ''' <returns>Objeto Empleado con los datos mapeados</returns>
    Private Function MapearEmpleado(reader As SqlDataReader) As Empleado
        Return New Empleado() With {
            .Id = Convert.ToInt32(reader("Id")),
            .NombreCompleto = reader("NombreCompleto").ToString(),
            .FechaContratacion = Convert.ToDateTime(reader("FechaContratacion")),
            .Cargo = reader("Cargo").ToString(),
            .Salario = Convert.ToDecimal(reader("Salario")),
            .Departamento = reader("Departamento").ToString()
        }
    End Function
End Class
