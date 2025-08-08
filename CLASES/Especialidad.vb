Imports Mysqlx.Crud.Order.Types

Public Class Especialidad
    Private _Id As Integer
    Private _descripcion As String

    Public Sub New()
    End Sub

    Public Sub New(descripcion As String)
        _descripcion = descripcion

    End Sub

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property
End Class
