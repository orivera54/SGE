Imports System.Windows.Forms

''' <summary>
''' Formulario para crear y editar empleados.
''' Permite ingresar y modificar todos los datos de un empleado.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class FormEmpleado
    Inherits Form
    
    Private _empleadoService As IEmpleadoService
    
    ' Controles UI
    Private lblNombreCompleto As Label
    Private txtNombreCompleto As TextBox
    Private lblFechaContratacion As Label
    Private dtpFechaContratacion As DateTimePicker
    Private lblCargo As Label
    Private txtCargo As TextBox
    Private lblSalario As Label
    Private txtSalario As TextBox
    Private lblDepartamento As Label
    Private cboDepartamento As ComboBox
    Private btnGuardar As Button
    Private btnCancelar As Button
    
    ''' <summary>ID del empleado en modo edición</summary>
    Public Property EmpleadoId As Integer
    
    ''' <summary>Indica si el formulario está en modo edición (True) o creación (False)</summary>
    Public Property ModoEdicion As Boolean
    
    ''' <summary>
    ''' Constructor con inyección de dependencias.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa el formulario con el servicio de empleados y configura el modo inicial.
    ''' </summary>
    ''' <param name="empleadoService">Servicio de lógica de negocio de empleados</param>
    Public Sub New(empleadoService As IEmpleadoService)
        _empleadoService = empleadoService
        EmpleadoId = 0
        ModoEdicion = False
        InitializeComponent()
        CargarDepartamentos()
    End Sub
    
    ''' <summary>
    ''' Inicializa los componentes del formulario.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Crea y configura todos los controles del formulario de empleado.
    ''' </summary>
    Private Sub InitializeComponent()
        ' Me.Text = If(ModoEdicion, "Editar Empleado", "Nuevo Empleado")
        Me.Size = New System.Drawing.Size(500, 400)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        
        ' Label y TextBox para Nombre Completo
        lblNombreCompleto = New Label()
        lblNombreCompleto.Text = "Nombre Completo:"
        lblNombreCompleto.Location = New System.Drawing.Point(30, 30)
        lblNombreCompleto.Size = New System.Drawing.Size(120, 20)
        Me.Controls.Add(lblNombreCompleto)
        
        txtNombreCompleto = New TextBox()
        txtNombreCompleto.Location = New System.Drawing.Point(160, 28)
        txtNombreCompleto.Size = New System.Drawing.Size(280, 20)
        Me.Controls.Add(txtNombreCompleto)
        
        ' Label y DateTimePicker para Fecha de Contratación
        lblFechaContratacion = New Label()
        lblFechaContratacion.Text = "Fecha de Contratación:"
        lblFechaContratacion.Location = New System.Drawing.Point(30, 70)
        lblFechaContratacion.Size = New System.Drawing.Size(120, 20)
        Me.Controls.Add(lblFechaContratacion)
        
        dtpFechaContratacion = New DateTimePicker()
        dtpFechaContratacion.Location = New System.Drawing.Point(160, 68)
        dtpFechaContratacion.Size = New System.Drawing.Size(280, 20)
        dtpFechaContratacion.Format = DateTimePickerFormat.Short
        Me.Controls.Add(dtpFechaContratacion)
        
        ' Label y TextBox para Cargo
        lblCargo = New Label()
        lblCargo.Text = "Cargo:"
        lblCargo.Location = New System.Drawing.Point(30, 110)
        lblCargo.Size = New System.Drawing.Size(120, 20)
        Me.Controls.Add(lblCargo)
        
        txtCargo = New TextBox()
        txtCargo.Location = New System.Drawing.Point(160, 108)
        txtCargo.Size = New System.Drawing.Size(280, 20)
        Me.Controls.Add(txtCargo)
        
        ' Label y TextBox para Salario
        lblSalario = New Label()
        lblSalario.Text = "Salario:"
        lblSalario.Location = New System.Drawing.Point(30, 150)
        lblSalario.Size = New System.Drawing.Size(120, 20)
        Me.Controls.Add(lblSalario)
        
        txtSalario = New TextBox()
        txtSalario.Location = New System.Drawing.Point(160, 148)
        txtSalario.Size = New System.Drawing.Size(280, 20)
        Me.Controls.Add(txtSalario)
        
        ' Label y ComboBox para Departamento
        lblDepartamento = New Label()
        lblDepartamento.Text = "Departamento:"
        lblDepartamento.Location = New System.Drawing.Point(30, 190)
        lblDepartamento.Size = New System.Drawing.Size(120, 20)
        Me.Controls.Add(lblDepartamento)
        
        cboDepartamento = New ComboBox()
        cboDepartamento.Location = New System.Drawing.Point(160, 188)
        cboDepartamento.Size = New System.Drawing.Size(280, 20)
        cboDepartamento.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Controls.Add(cboDepartamento)
        
        ' Botón Guardar
        btnGuardar = New Button()
        btnGuardar.Text = "Guardar"
        btnGuardar.Location = New System.Drawing.Point(240, 280)
        btnGuardar.Size = New System.Drawing.Size(100, 35)
        AddHandler btnGuardar.Click, AddressOf btnGuardar_Click
        Me.Controls.Add(btnGuardar)
        
        ' Botón Cancelar
        btnCancelar = New Button()
        btnCancelar.Text = "Cancelar"
        btnCancelar.Location = New System.Drawing.Point(350, 280)
        btnCancelar.Size = New System.Drawing.Size(100, 35)
        AddHandler btnCancelar.Click, AddressOf btnCancelar_Click
        Me.Controls.Add(btnCancelar)
    End Sub

    ''' <summary>
    ''' Carga la lista de departamentos en el ComboBox.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Llena el ComboBox con los departamentos disponibles en la empresa.
    ''' </summary>
    Private Sub CargarDepartamentos()
        Try
            cboDepartamento.Items.Clear()
            cboDepartamento.Items.Add("Recursos Humanos")
            cboDepartamento.Items.Add("Tecnología")
            cboDepartamento.Items.Add("Ventas")
            cboDepartamento.Items.Add("Marketing")
            cboDepartamento.Items.Add("Finanzas")
            cboDepartamento.Items.Add("Operaciones")
            cboDepartamento.Items.Add("Administración")
            cboDepartamento.Items.Add("Logística")
            cboDepartamento.Items.Add("Atención al Cliente")
            cboDepartamento.Items.Add("Legal")
            
        Catch ex As Exception
            MessageBox.Show("No se pudieron cargar los departamentos disponibles." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Carga los datos del empleado en modo edición.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Obtiene los datos del empleado desde el servicio y los muestra en los controles.
    ''' </summary>
    Private Sub CargarDatosEmpleado()
        Try
            If Not ModoEdicion OrElse EmpleadoId = 0 Then
                Return
            End If
            
            Dim empleado As Empleado = _empleadoService.ObtenerPorId(EmpleadoId)
            
            If empleado Is Nothing Then
                MessageBox.Show("No se encontró el empleado con ID " & EmpleadoId.ToString() & " en la base de datos." & vbCrLf & vbCrLf & _
                              "Es posible que el registro haya sido eliminado.", _
                              "Empleado No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If
            
            ' Cargar datos en los controles
            txtNombreCompleto.Text = empleado.NombreCompleto
            dtpFechaContratacion.Value = empleado.FechaContratacion
            txtCargo.Text = empleado.Cargo
            txtSalario.Text = empleado.Salario.ToString("F2")
            
            ' Seleccionar departamento en el ComboBox
            Dim index As Integer = cboDepartamento.Items.IndexOf(empleado.Departamento)
            If index >= 0 Then
                cboDepartamento.SelectedIndex = index
            End If
            
        Catch ex As DatabaseException
            MessageBox.Show("No se pudieron cargar los datos del empleado desde la base de datos." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al cargar los datos del empleado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Try
    End Sub
    
    ''' <summary>
    ''' Sobrescribe el evento OnLoad del formulario.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Carga los datos del empleado cuando el formulario se muestra en modo edición.
    ''' </summary>
    ''' <param name="e">Argumentos del evento</param>
    Protected Overrides Sub OnLoad(e As EventArgs)
        Try
            MyBase.OnLoad(e)
            
            ' Actualizar el título según el modo
            Me.Text = If(ModoEdicion, "Editar Empleado", "Nuevo Empleado")
            
            ' Cargar datos si está en modo edición
            CargarDatosEmpleado()
        Catch ex As Exception
            MessageBox.Show("Error al inicializar el formulario de empleado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Try
    End Sub
    
    ''' <summary>
    ''' Valida todos los campos del formulario.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que todos los campos tengan valores válidos antes de guardar.
    ''' </summary>
    ''' <returns>True si todos los campos son válidos, False en caso contrario</returns>
    Private Function ValidarCampos() As Boolean
        Dim errores As New List(Of String)
        
        ' Validar Nombre Completo
        If String.IsNullOrWhiteSpace(txtNombreCompleto.Text) Then
            errores.Add("El campo 'Nombre Completo' es obligatorio.")
        ElseIf txtNombreCompleto.Text.Trim().Length < 3 Then
            errores.Add("El 'Nombre Completo' debe tener al menos 3 caracteres.")
        End If
        
        ' Validar Cargo
        If String.IsNullOrWhiteSpace(txtCargo.Text) Then
            errores.Add("El campo 'Cargo' es obligatorio.")
        ElseIf txtCargo.Text.Trim().Length < 2 Then
            errores.Add("El 'Cargo' debe tener al menos 2 caracteres.")
        End If
        
        ' Validar Salario
        Dim salario As Decimal
        If String.IsNullOrWhiteSpace(txtSalario.Text) Then
            errores.Add("El campo 'Salario' es obligatorio.")
        ElseIf Not Decimal.TryParse(txtSalario.Text, salario) Then
            errores.Add("El campo 'Salario' debe ser un valor numérico válido (ejemplo: 50000.00).")
        ElseIf salario <= 0 Then
            errores.Add("El 'Salario' debe ser mayor que cero.")
        ElseIf salario > 999999999 Then
            errores.Add("El 'Salario' ingresado es demasiado alto. Verifique el valor.")
        End If
        
        ' Validar Fecha de Contratación
        If dtpFechaContratacion.Value > DateTime.Now Then
            errores.Add("La 'Fecha de Contratación' no puede ser una fecha futura.")
        ElseIf dtpFechaContratacion.Value < New DateTime(1900, 1, 1) Then
            errores.Add("La 'Fecha de Contratación' no es válida.")
        End If
        
        ' Validar Departamento
        If cboDepartamento.SelectedIndex < 0 Then
            errores.Add("Debe seleccionar un 'Departamento' de la lista.")
        End If
        
        ' Mostrar errores si existen
        If errores.Count > 0 Then
            Dim mensaje As String = "No se puede guardar el empleado. Por favor corrija los siguientes errores:" & vbCrLf & vbCrLf
            For Each errorMsg As String In errores
                mensaje &= "• " & errorMsg & vbCrLf
            Next
            
            MessageBox.Show(mensaje, "Errores de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        
        Return True
    End Function

    ''' <summary>
    ''' Maneja el evento Click del botón Guardar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Valida los datos y guarda el empleado (crea o actualiza según el modo).
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            ' Validar campos
            If Not ValidarCampos() Then
                Return
            End If
            
            ' Crear objeto Empleado con los datos del formulario
            Dim empleado As New Empleado()
            empleado.NombreCompleto = txtNombreCompleto.Text.Trim()
            empleado.FechaContratacion = dtpFechaContratacion.Value
            empleado.Cargo = txtCargo.Text.Trim()
            empleado.Salario = Decimal.Parse(txtSalario.Text)
            empleado.Departamento = cboDepartamento.SelectedItem.ToString()
            
            Dim exitoso As Boolean = False
            
            If ModoEdicion Then
                ' Actualizar empleado existente
                empleado.Id = EmpleadoId
                exitoso = _empleadoService.Actualizar(empleado)
                
                If exitoso Then
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                Else
                    MessageBox.Show("No se pudo actualizar el empleado en la base de datos." & vbCrLf & vbCrLf & _
                                  "Verifique que el registro aún exista e intente nuevamente.", _
                                  "Error al Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                ' Crear nuevo empleado
                exitoso = _empleadoService.Crear(empleado)
                
                If exitoso Then
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                Else
                    MessageBox.Show("No se pudo crear el empleado en la base de datos." & vbCrLf & vbCrLf & _
                                  "Verifique la conexión e intente nuevamente.", _
                                  "Error al Crear", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
            
        Catch ex As DatabaseException
            Dim operacion As String = If(ModoEdicion, "actualizar", "crear")
            MessageBox.Show("No se pudo " & operacion & " el empleado en la base de datos." & vbCrLf & vbCrLf & _
                          "Verifique la conexión a la base de datos e intente nuevamente." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As FormatException
            MessageBox.Show("El formato del salario no es válido." & vbCrLf & vbCrLf & _
                          "Por favor ingrese un valor numérico válido (ejemplo: 50000.00).", _
                          "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Dim operacion As String = If(ModoEdicion, "actualizar", "crear")
            MessageBox.Show("Ocurrió un error inesperado al " & operacion & " el empleado." & vbCrLf & vbCrLf & _
                          "Detalles: " & ex.Message, _
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ''' <summary>
    ''' Maneja el evento Click del botón Cancelar.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Cierra el formulario sin guardar, solicitando confirmación si hay cambios.
    ''' </summary>
    ''' <param name="sender">Objeto que genera el evento</param>
    ''' <param name="e">Argumentos del evento</param>
    Private Sub btnCancelar_Click(sender As Object, e As EventArgs)
        Try
            ' Verificar si hay cambios sin guardar
            Dim hayCambios As Boolean = False
            
            If ModoEdicion Then
                ' En modo edición, verificar si se modificó algo
                If Not String.IsNullOrWhiteSpace(txtNombreCompleto.Text) OrElse _
                   Not String.IsNullOrWhiteSpace(txtCargo.Text) OrElse _
                   Not String.IsNullOrWhiteSpace(txtSalario.Text) Then
                    hayCambios = True
                End If
            Else
                ' En modo creación, verificar si se ingresó algo
                If Not String.IsNullOrWhiteSpace(txtNombreCompleto.Text) OrElse _
                   Not String.IsNullOrWhiteSpace(txtCargo.Text) OrElse _
                   Not String.IsNullOrWhiteSpace(txtSalario.Text) OrElse _
                   cboDepartamento.SelectedIndex >= 0 Then
                    hayCambios = True
                End If
            End If
            
            ' Si hay cambios, confirmar cancelación
            If hayCambios Then
                Dim resultado As DialogResult = MessageBox.Show( _
                    "¿Está seguro que desea cancelar?" & vbCrLf & vbCrLf & _
                    "Los cambios no guardados se perderán.", _
                    "Confirmar Cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                
                If resultado = DialogResult.Yes Then
                    Me.DialogResult = DialogResult.Cancel
                    Me.Close()
                End If
            Else
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
            End If
            
        Catch ex As Exception
            ' En caso de error, permitir cerrar el formulario
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Try
    End Sub
End Class
