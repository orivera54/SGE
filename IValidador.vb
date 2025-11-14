''' <summary>
''' Interfaz que define el contrato para validación de empleados
''' </summary>
Public Interface IValidador
    ''' <summary>
    ''' Valida los datos de un empleado
    ''' </summary>
    ''' <param name="empleado">El empleado a validar</param>
    ''' <returns>Resultado de la validación con lista de errores si aplica</returns>
    Function ValidarEmpleado(empleado As Empleado) As ValidationResult
End Interface
