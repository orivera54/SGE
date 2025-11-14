Imports System.Configuration

''' <summary>
''' Contenedor de inyección de dependencias que configura y proporciona instancias
''' de las dependencias del sistema usando el patrón Singleton.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class DependencyContainer
    Private Shared _instance As DependencyContainer
    Private Shared ReadOnly _lock As New Object()

    Private _connectionManager As IConnectionManager
    Private _empleadoRepository As IEmpleadoRepository
    Private _validador As IValidador
    Private _empleadoService As IEmpleadoService

    ''' <summary>
    ''' Constructor privado para implementar el patrón Singleton.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa el contenedor y configura todas las dependencias del sistema.
    ''' </summary>
    Private Sub New()
        ConfigurarDependencias()
    End Sub

    ''' <summary>
    ''' Obtiene la instancia única del contenedor de dependencias.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Implementa el patrón Singleton con doble verificación de bloqueo (thread-safe).
    ''' </summary>
    ''' <returns>La instancia única del DependencyContainer</returns>
    Public Shared Function Instance() As DependencyContainer
        If _instance Is Nothing Then
            SyncLock _lock
                If _instance Is Nothing Then
                    _instance = New DependencyContainer()
                End If
            End SyncLock
        End If
        Return _instance
    End Function

    ''' <summary>
    ''' Configura todas las dependencias del sistema en el orden correcto.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Lee la cadena de conexión desde App.config y crea las instancias necesarias
    ''' respetando el orden de dependencias (ConnectionManager → Repository → Validator → Service).
    ''' </summary>
    Private Sub ConfigurarDependencias()
        Try
            ' Leer connection string desde App.config
            Dim connectionString As String = ConfigurationManager.ConnectionStrings("SGEConnection").ConnectionString

            ' Configurar dependencias en orden jerárquico
            ' 1. Gestor de conexiones (capa más baja)
            _connectionManager = New SqlConnectionManager(connectionString)

            ' 2. Repositorio (depende del gestor de conexiones)
            _empleadoRepository = New SqlEmpleadoRepository(_connectionManager)

            ' 3. Validador (independiente)
            _validador = New EmpleadoValidador()

            ' 4. Servicio (depende del repositorio y validador)
            _empleadoService = New EmpleadoService(_empleadoRepository, _validador)

        Catch ex As Exception
            Throw New InvalidOperationException("Error al configurar las dependencias del sistema: " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Obtiene la instancia configurada del servicio de empleados.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Proporciona acceso al servicio de lógica de negocio de empleados.
    ''' </summary>
    ''' <returns>Implementación de IEmpleadoService</returns>
    Public Function ObtenerEmpleadoService() As IEmpleadoService
        If _empleadoService Is Nothing Then
            Throw New InvalidOperationException("El servicio de empleados no ha sido configurado correctamente.")
        End If
        Return _empleadoService
    End Function

    ''' <summary>
    ''' Obtiene la instancia configurada del gestor de conexiones.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Proporciona acceso al gestor de conexiones a la base de datos.
    ''' </summary>
    ''' <returns>Implementación de IConnectionManager</returns>
    Public Function ObtenerConnectionManager() As IConnectionManager
        If _connectionManager Is Nothing Then
            Throw New InvalidOperationException("El gestor de conexiones no ha sido configurado correctamente.")
        End If
        Return _connectionManager
    End Function

    ''' <summary>
    ''' Obtiene la instancia configurada del repositorio de empleados.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Proporciona acceso al repositorio de acceso a datos de empleados.
    ''' </summary>
    ''' <returns>Implementación de IEmpleadoRepository</returns>
    Public Function ObtenerEmpleadoRepository() As IEmpleadoRepository
        If _empleadoRepository Is Nothing Then
            Throw New InvalidOperationException("El repositorio de empleados no ha sido configurado correctamente.")
        End If
        Return _empleadoRepository
    End Function

    ''' <summary>
    ''' Obtiene la instancia configurada del validador de empleados.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Proporciona acceso al validador de reglas de negocio de empleados.
    ''' </summary>
    ''' <returns>Implementación de IValidador</returns>
    Public Function ObtenerValidador() As IValidador
        If _validador Is Nothing Then
            Throw New InvalidOperationException("El validador no ha sido configurado correctamente.")
        End If
        Return _validador
    End Function
End Class
