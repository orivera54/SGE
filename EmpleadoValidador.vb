''' <summary>
''' Implementa la validación de datos de empleados según las reglas de negocio.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class EmpleadoValidador
    Implements IValidador

    ''' <summary>
    ''' Valida todos los campos de un empleado según las reglas de negocio.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Aplica todas las reglas de validación (Requisitos 2.1-2.5) y retorna el resultado.
    ''' </summary>
    ''' <param name="empleado">Objeto Empleado a validar</param>
    ''' <returns>ValidationResult con el estado de validación y lista de errores</returns>
    Public Function ValidarEmpleado(empleado As Empleado) As ValidationResult Implements IValidador.ValidarEmpleado
        Dim resultado As New ValidationResult()

        ' Validar Nombre Completo (Requisito 2.1)
        If Not ValidarNombreCompleto(empleado.NombreCompleto) Then
            resultado.EsValido = False
            resultado.Errores.Add("El campo Nombre Completo es obligatorio.")
        End If

        ' Validar Fecha de Contratación (Requisito 2.2)
        If Not ValidarFechaContratacion(empleado.FechaContratacion) Then
            resultado.EsValido = False
            resultado.Errores.Add("El campo Fecha de Contratación es obligatorio y debe ser una fecha válida.")
        End If

        ' Validar Cargo (Requisito 2.3)
        If Not ValidarCargo(empleado.Cargo) Then
            resultado.EsValido = False
            resultado.Errores.Add("El campo Cargo es obligatorio.")
        End If

        ' Validar Salario (Requisito 2.4)
        If Not ValidarSalario(empleado.Salario) Then
            resultado.EsValido = False
            resultado.Errores.Add("El campo Salario debe ser un valor numérico mayor a cero.")
        End If

        ' Validar Departamento (Requisito 2.5)
        If Not ValidarDepartamento(empleado.Departamento) Then
            resultado.EsValido = False
            resultado.Errores.Add("El campo Departamento es obligatorio.")
        End If

        Return resultado
    End Function

    ''' <summary>
    ''' Valida que el nombre completo no esté vacío.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que el nombre no sea nulo, vacío o solo espacios en blanco.
    ''' </summary>
    ''' <param name="nombre">Nombre completo a validar</param>
    ''' <returns>True si es válido, False en caso contrario</returns>
    Private Function ValidarNombreCompleto(nombre As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(nombre)
    End Function

    ''' <summary>
    ''' Valida que la fecha de contratación sea válida.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que la fecha no sea mínima y no sea futura.
    ''' </summary>
    ''' <param name="fecha">Fecha de contratación a validar</param>
    ''' <returns>True si es válida, False en caso contrario</returns>
    Private Function ValidarFechaContratacion(fecha As Date) As Boolean
        ' Verificar que no sea la fecha por defecto y que no sea futura
        Return fecha <> Date.MinValue AndAlso fecha <= Date.Today
    End Function

    ''' <summary>
    ''' Valida que el cargo no esté vacío.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que el cargo no sea nulo, vacío o solo espacios en blanco.
    ''' </summary>
    ''' <param name="cargo">Cargo a validar</param>
    ''' <returns>True si es válido, False en caso contrario</returns>
    Private Function ValidarCargo(cargo As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(cargo)
    End Function

    ''' <summary>
    ''' Valida que el salario sea un valor positivo.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que el salario sea mayor que cero.
    ''' </summary>
    ''' <param name="salario">Salario a validar</param>
    ''' <returns>True si es válido, False en caso contrario</returns>
    Private Function ValidarSalario(salario As Decimal) As Boolean
        Return salario > 0
    End Function

    ''' <summary>
    ''' Valida que el departamento no esté vacío.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Verifica que el departamento no sea nulo, vacío o solo espacios en blanco.
    ''' </summary>
    ''' <param name="departamento">Departamento a validar</param>
    ''' <returns>True si es válido, False en caso contrario</returns>
    Private Function ValidarDepartamento(departamento As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(departamento)
    End Function
End Class
