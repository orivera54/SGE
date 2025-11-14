''' <summary>
''' Clase que representa un empleado en el sistema.
''' Autor: Oscar Javier Rivera
''' Fecha: Noviembre 2025
''' </summary>
Public Class Empleado
    ''' <summary>Identificador único del empleado</summary>
    Public Property Id As Integer
    
    ''' <summary>Nombre completo del empleado</summary>
    Public Property NombreCompleto As String
    
    ''' <summary>Fecha en que el empleado fue contratado</summary>
    Public Property FechaContratacion As Date
    
    ''' <summary>Cargo o posición del empleado en la empresa</summary>
    Public Property Cargo As String
    
    ''' <summary>Salario mensual del empleado</summary>
    Public Property Salario As Decimal
    
    ''' <summary>Departamento al que pertenece el empleado</summary>
    Public Property Departamento As String
    
    ''' <summary>
    ''' Constructor vacío.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa un nuevo empleado con valores por defecto.
    ''' </summary>
    Public Sub New()
        ' Constructor vacío
    End Sub
    
    ''' <summary>
    ''' Constructor con parámetros.
    ''' Autor: Oscar Javier Rivera
    ''' Fecha: Noviembre 2025
    ''' Descripción: Inicializa un empleado con todos sus datos.
    ''' </summary>
    ''' <param name="id">ID del empleado</param>
    ''' <param name="nombre">Nombre completo</param>
    ''' <param name="fecha">Fecha de contratación</param>
    ''' <param name="cargo">Cargo del empleado</param>
    ''' <param name="salario">Salario mensual</param>
    ''' <param name="departamento">Departamento</param>
    Public Sub New(id As Integer, nombre As String, fecha As Date, 
                   cargo As String, salario As Decimal, departamento As String)
        Me.Id = id
        Me.NombreCompleto = nombre
        Me.FechaContratacion = fecha
        Me.Cargo = cargo
        Me.Salario = salario
        Me.Departamento = departamento
    End Sub
End Class
