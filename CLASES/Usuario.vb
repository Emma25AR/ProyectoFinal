Public Class Usuario
    Private _Id As Integer
    Private _nombre As String
    Private _password As String
    Private _correo As String
    Private _TipoUsuario As String


    Public Sub New()
    End Sub


    Public Sub New(nombre As String, password As String, correo As String, tipoUsuario As String)
        _nombre = nombre
        _password = password
        _correo = correo
        _TipoUsuario = tipoUsuario
    End Sub

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property


    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property



    Public Property Password As String
        Get
            Return _password
        End Get
        Set(value As String)
            _password = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
        End Set
    End Property

    Public Property TipoUsuario As String
        Get
            Return _TipoUsuario
        End Get
        Set(value As String)
            _TipoUsuario = value
        End Set
    End Property
End Class
