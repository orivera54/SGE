Imports System.Windows.Forms

''' <summary>
''' Formulario principal del Sistema de Gestión de Empleados.
''' Muestra la lista de empleados y permite realizar operaciones CRUD.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class FormPrincipal
    Inherits Form
    
    Private _empleadoService As IEmpleadoService
    
    ' Controles UI
    Private dgvEmpleados As DataGridView
    Private txtBuscar As TextBox
    Private btnBuscar As Button
    Private btnNuevo As Button
    Private btnEditar As Button
    Private btnEliminar As Button
    Private btnRefrescar As Button
    Private lblBuscar As Label
    
    ''' <summary>
    ''' Constructor con inyección de dependencias.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa el formulario con el servicio de empleados y carga la lista inicial.
    ''' </summary>
    ''' <param name="empleadoService">Servicio de lógica de negocio de empleados</param>
    Public Sub New(empleadoService As IEmpleadoService)
        _empleadoService = empleadoService
        InitializeComponent()
        CargarEmpleados()
    End Sub
    
    ''' <summary>
    ''' Inicializa los componentes del formulario.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Crea y configura todos los controles de la interfaz de usuario.
    ''' </summary>
    Private Sub InitializeComponent()
        Me.Text = "Sistema de Gestión de Empleados"
        Me.Size = New System.Drawing.Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        
        ' Label de búsqueda
        lblBuscar = New Label()
        lblBuscar.Text = "Buscar:"
        lblBuscar.Location = New System.Drawing.Point(20, 20)
        lblBuscar.Size = New System.Drawing.Size(60, 20)
        Me.Controls.Add(lblBuscar)
        
        ' TextBox de búsqueda
        txtBuscar = New TextBox()
        txtBuscar.Location = New System.Drawing.Point(85, 18)
        txtBuscar.Size = New System.Drawing.Size(250, 20)
        Me.Controls.Add(txtBuscar)
        
        ' Botón Buscar
        btnBuscar = New Button()
        btnBuscar.Text = "Buscar"
        btnBuscar.Location = New System.Drawing.Point(345, 16)
        btnBuscar.Size = New System.Drawing.Size(80, 25)
        AddHandler btnBuscar.Click, AddressOf btnBuscar_Click
        Me.Controls.Add(btnBuscar)
        
        ' Botón Refrescar
        btnRefrescar = New Button()
        btnRefrescar.Text = "Refrescar"
        btnRefrescar.Location = New System.Drawing.Point(435, 16)
        btnRefrescar.Size = New System.Drawing.Size(80, 25)
        AddHandler btnRefrescar.Click, AddressOf btnRefrescar_Click
        Me.Controls.Add(btnRefrescar)
        
        ' DataGridView
        dgvEmpleados = New DataGridView()
        dgvEmpleados.Location = New System.Drawing.Point(20, 60)
        dgvEmpleados.Size = New System.Drawing.Size(940, 420)
        dgvEmpleados.AllowUserToAddRows = False
        dgvEmpleados.AllowUserToDeleteRows = False
        dgvEmpleados.ReadOnly = True
        dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmpleados.MultiSelect = False
        dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.Controls.Add(dgvEmpleados)
        
        ' Botón Nuevo
        btnNuevo = New Button()
        btnNuevo.Text = "Nuevo Empleado"
        btnNuevo.Location = New System.Drawing.Point(20, 500)
        btnNuevo.Size = New System.Drawing.Size(120, 30)
        AddHandler btnNuevo.Click, AddressOf btnNuevo_Click
        Me.Controls.Add(btnNuevo)
        
        ' Botón Editar
        btnEditar = New Button()
        btnEditar.Text = "Editar"
        btnEditar.Location = New System.Drawing.Point(150, 500)
        btnEditar.Size = New System.Drawing.Size(100, 30)
        AddHandler btnEditar.Click, AddressOf btnEditar_Click
        Me.Controls.Add(btnEditar)
        
        ' Botón Eliminar
        btnEliminar = New Button()
        btnEliminar.Text = "Eliminar"
        btnEliminar.Location = New System.Drawing.Point(260, 500)
        btnEliminar.Size = New System.Drawing.Size(100, 30)
        AddHandler btnEliminar.Click, AddressOf btnEliminar_Click
        Me.Controls.Add(btnEliminar)
    End Sub

    ''' <summary>
    ''' Carga todos los empleados en el DataGridView.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Obtiene la lista completa de empleados del servicio y la muestra en la grilla.
    ''' </summary>
    Private Sub CargarEmpleados()
        Try
            Dim empleados As List(Of Empleado) = _empleadoService.ObtenerTodos()
            dgvEmpleados.DataSource = empleados
            
            ' Configurar encabezados de columnas
            If dgvEmpleados.Columns.Count > 0 Then
                dgvEmpleados.Columns("Id").HeaderText = "ID"
                dgvEmpleados.Columns("NombreCompleto").HeaderText = "Nombre Completo"
                dgvEmpleados.Columns("FechaContratacion").HeaderText = "Fecha de Contratación"
                dgvEmpleados.Columns("Cargo").HeaderText = "Cargo"
                dgvEmpleados.Columns("Salario").HeaderText = "Salario"
                dgvEmpleados.Columns("Salario").DefaultCellStyle.Format = "C2"
                dgvEmpleados.Columns("Departamento").HeaderText = "Departamento"
            End If
            
        Catch ex As DatabaseException
            MessageBox.Show("No se pudo conectar a la base de datos para cargar los empleados." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al cargar la lista de empleados." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Busca empleados según el criterio ingresado.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Realiza búsqueda por ID o nombre y muestra los resultados en el DataGridView.
    ''' </summary>
    Private Sub BuscarEmpleados()
        Try
            Dim criterio As String = txtBuscar.Text.Trim()
            
            If String.IsNullOrEmpty(criterio) Then
                ' Si no hay criterio, mostrar todos
                CargarEmpleados()
                Return
            End If
            
            Dim empleados As List(Of Empleado) = _empleadoService.Buscar(criterio)
            dgvEmpleados.DataSource = empleados
            
            If empleados.Count = 0 Then
                MessageBox.Show("No se encontraron empleados que coincidan con el criterio de búsqueda: '" & criterio & "'", _
                              "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Se encontraron " & empleados.Count.ToString() & " empleado(s).", _
                              "Búsqueda Completada", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            
        Catch ex As DatabaseException
            MessageBox.Show("No se pudo realizar la búsqueda en la base de datos." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al buscar empleados." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Buscar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Ejecuta la búsqueda de empleados cuando el usuario hace clic en el botón.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Try
            BuscarEmpleados()
        Catch ex As Exception
            MessageBox.Show("Error al ejecutar la búsqueda." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Refrescar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Limpia el criterio de búsqueda y recarga la lista completa de empleados.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs)
        Try
            txtBuscar.Text = ""
            CargarEmpleados()
            MessageBox.Show("La lista de empleados se ha actualizado correctamente.", _
                          "Lista Actualizada", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error al refrescar la lista de empleados." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Nuevo.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Abre el formulario de empleado en modo creación para agregar un nuevo empleado.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnNuevo_Click(sender As Object, e As EventArgs)
        Try
            Dim formEmpleado As New FormEmpleado(_empleadoService)
            formEmpleado.ModoEdicion = False
            
            If formEmpleado.ShowDialog() = DialogResult.OK Then
                CargarEmpleados()
                MessageBox.Show("El empleado se ha creado exitosamente.", _
                              "Empleado Creado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario para crear un nuevo empleado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Editar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Abre el formulario de empleado en modo edición para modificar el empleado seleccionado.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnEditar_Click(sender As Object, e As EventArgs)
        Try
            If dgvEmpleados.SelectedRows.Count = 0 Then
                MessageBox.Show("Por favor seleccione un empleado de la lista para editar.", _
                              "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            Dim empleadoId As Integer = CInt(dgvEmpleados.SelectedRows(0).Cells("Id").Value)
            Dim nombreEmpleado As String = dgvEmpleados.SelectedRows(0).Cells("NombreCompleto").Value.ToString()
            
            Dim formEmpleado As New FormEmpleado(_empleadoService)
            formEmpleado.ModoEdicion = True
            formEmpleado.EmpleadoId = empleadoId
            
            If formEmpleado.ShowDialog() = DialogResult.OK Then
                CargarEmpleados()
                MessageBox.Show("Los datos del empleado '" & nombreEmpleado & "' se han actualizado exitosamente.", _
                              "Empleado Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            
        Catch ex As Exception
            MessageBox.Show("No se pudo editar el empleado seleccionado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Eliminar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Solicita confirmación y elimina el empleado seleccionado de la base de datos.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs)
        Try
            If dgvEmpleados.SelectedRows.Count = 0 Then
                MessageBox.Show("Por favor seleccione un empleado de la lista para eliminar.", _
                              "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            Dim empleadoId As Integer = CInt(dgvEmpleados.SelectedRows(0).Cells("Id").Value)
            Dim nombreEmpleado As String = dgvEmpleados.SelectedRows(0).Cells("NombreCompleto").Value.ToString()
            Dim cargo As String = dgvEmpleados.SelectedRows(0).Cells("Cargo").Value.ToString()
            
            ' Diálogo de confirmación con información detallada
            Dim mensaje As String = "¿Está seguro que desea eliminar al empleado?" & vbCrLf & vbCrLf & _
                                   "Nombre: " & nombreEmpleado & vbCrLf & _
                                   "Cargo: " & cargo & vbCrLf & vbCrLf & _
                                   "Esta acción no se puede deshacer."
            
            Dim resultado As DialogResult = MessageBox.Show(mensaje, _
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            
            If resultado = DialogResult.Yes Then
                Dim exitoso As Boolean = _empleadoService.Eliminar(empleadoId)
                
                If exitoso Then
                    CargarEmpleados()
                    MessageBox.Show("El empleado '" & nombreEmpleado & "' ha sido eliminado exitosamente.", _
                                  "Empleado Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("No se pudo eliminar el empleado. Es posible que el registro ya no exista.", _
                                  "Error al Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
            
        Catch ex As DatabaseException
            MessageBox.Show("No se pudo eliminar el empleado de la base de datos." & vbCrLf & vbCrLf & _
                          "El empleado puede estar referenciado en otros registros o la conexión falló." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al eliminar el empleado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
