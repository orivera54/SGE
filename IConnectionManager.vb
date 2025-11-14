Imports System.Data.SqlClient

''' <summary>
''' Interfaz que define el contrato para la gestión de conexiones a base de datos
''' </summary>
Public Interface IConnectionManager
    ''' <summary>
    ''' Obtiene una nueva conexión a la base de datos
    ''' </summary>
    ''' <returns>Instancia de SqlConnection</returns>
    Function ObtenerConexion() As SqlConnection
    
    ''' <summary>
    ''' Prueba la conexión a la base de datos
    ''' </summary>
    ''' <returns>True si la conexión es exitosa, False en caso contrario</returns>
    Function ProbarConexion() As Boolean
End Interface
