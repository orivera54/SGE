Imports System.Windows.Forms
Imports System.Threading

''' <summary>
''' Módulo principal de la aplicación Sistema de Gestión de Empleados.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Module Program
    ''' <summary>
    ''' Punto de entrada principal de la aplicación.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Configura el contenedor de dependencias, verifica la conexión a la base de datos
    ''' e inicia la aplicación con el formulario principal.
    ''' </summary>
    <STAThread()>
    Sub Main()
        ' Configurar manejo de excepciones global
        AddHandler Application.ThreadException, AddressOf Application_ThreadException
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf CurrentDomain_UnhandledException
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        
        Try
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            
            ' Obtener el contenedor de dependencias (Singleton)
            Dim container As DependencyContainer = DependencyContainer.Instance()
            
            ' Verificar conexión a la base de datos
            Dim connectionManager As IConnectionManager = container.ObtenerConnectionManager()
            If Not connectionManager.ProbarConexion() Then
                MessageBox.Show("No se pudo conectar a la base de datos. Verifique la configuración en App.config.", _
                               "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            
            ' Obtener el servicio de empleados desde el contenedor
            Dim empleadoService As IEmpleadoService = container.ObtenerEmpleadoService()
            
            ' Iniciar la aplicación con FormPrincipal
            Application.Run(New FormPrincipal(empleadoService))
            
        Catch ex As Exception
            MessageBox.Show("Error al inicializar la aplicación: " & ex.Message & vbCrLf & vbCrLf & _
                           "Detalles: " & ex.StackTrace, _
                           "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja excepciones no controladas en el hilo de la UI.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Captura y muestra errores no controlados que ocurren en el hilo de la interfaz de usuario.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento con información de la excepción</param>
    Private Sub Application_ThreadException(sender As Object, e As ThreadExceptionEventArgs)
        MessageBox.Show("Ha ocurrido un error inesperado en la aplicación:" & vbCrLf & vbCrLf & _
                       e.Exception.Message, _
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
    
    ''' <summary>
    ''' Maneja excepciones no controladas en el dominio de la aplicación.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Captura errores críticos no controlados que ocurren fuera del hilo de la UI.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento con información de la excepción</param>
    Private Sub CurrentDomain_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs)
        Dim ex As Exception = TryCast(e.ExceptionObject, Exception)
        If ex IsNot Nothing Then
            MessageBox.Show("Ha ocurrido un error crítico en la aplicación:" & vbCrLf & vbCrLf & _
                           ex.Message, _
                           "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Module
