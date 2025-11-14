Imports System.Data.SqlClient

''' <summary>
''' Implementación de IConnectionManager para SQL Server.
''' Gestiona las conexiones a la base de datos SQL Server.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class SqlConnectionManager
    Implements IConnectionManager
    
    Private ReadOnly _connectionString As String
    
    ''' <summary>
    ''' Constructor que inicializa el gestor de conexiones con la cadena de conexión.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Almacena la cadena de conexión para crear conexiones a SQL Server.
    ''' </summary>
    ''' <param name="connectionString">Cadena de conexión a SQL Server</param>
    Public Sub New(connectionString As String)
        If String.IsNullOrWhiteSpace(connectionString) Then
            Throw New ArgumentException("La cadena de conexión no puede estar vacía", NameOf(connectionString))
        End If
        _connectionString = connectionString
    End Sub
    
    ''' <summary>
    ''' Obtiene una nueva conexión a la base de datos.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Crea y retorna una nueva instancia de SqlConnection sin abrirla.
    ''' </summary>
    ''' <returns>Instancia de SqlConnection configurada pero no abierta</returns>
    Public Function ObtenerConexion() As SqlConnection Implements IConnectionManager.ObtenerConexion
        Try
            Dim conexion As New SqlConnection(_connectionString)
            Return conexion
        Catch ex As Exception
            Throw New DatabaseException("Error al crear la conexión a la base de datos", ex)
        End Try
    End Function
    
    ''' <summary>
    ''' Prueba la conexión a la base de datos.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Intenta abrir una conexión para verificar que la configuración es correcta.
    ''' </summary>
    ''' <returns>True si la conexión es exitosa, False en caso contrario</returns>
    Public Function ProbarConexion() As Boolean Implements IConnectionManager.ProbarConexion
        Try
            Using conexion As SqlConnection = ObtenerConexion()
                conexion.Open()
                Return conexion.State = ConnectionState.Open
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class

''' <summary>
''' Excepción personalizada para errores de base de datos.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class DatabaseException
    Inherits Exception
    
    ''' <summary>
    ''' Constructor de la excepción DatabaseException.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Crea una excepción con mensaje personalizado y excepción interna.
    ''' </summary>
    ''' <param name="mensaje">Mensaje descriptivo del error</param>
    ''' <param name="inner">Excepción original que causó el error</param>
    Public Sub New(mensaje As String, inner As Exception)
        MyBase.New(mensaje, inner)
    End Sub
End Class
