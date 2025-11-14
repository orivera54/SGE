Public Class ValidationResult
    Public Property EsValido As Boolean
    Public Property Errores As List(Of String)
    
    Public Sub New()
        Errores = New List(Of String)()
        EsValido = True
    End Sub
End Class
