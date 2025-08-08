Public Class Doctor
    Private _Id As Integer
    Private _identificacion As String
    Private _nombre_completo As String
    Private _apellidos As String
    Private _direccion As String
    Private _telefono As String
    Private _correo As String
    Private _edad As String
    Private _sexo As String
    Private _fecha_nacimiento As String
    Private _tipo_sangre As String
    Private _contacto_emergencia As String
    Private _usuarios_id As Integer
    Private _especialidad_id As Integer


    Public Sub New()
    End Sub


    Public Sub New(identificacion As String, nombre_completo As String, apellidos As String, direccion As String, telefono As String, correo As String, edad As String, sexo As String,
                   fecha_nacimiento As String, tipo_sangre As String, contacto_emergencia As String, usuarios_id As Integer)
        _identificacion = identificacion
        _nombre_completo = nombre_completo
        _apellidos = apellidos
        _direccion = direccion
        _telefono = telefono
        _correo = correo
        _edad = edad
        _sexo = sexo
        _fecha_nacimiento = fecha_nacimiento
        _tipo_sangre = tipo_sangre
        _contacto_emergencia = contacto_emergencia
        _usuarios_id = usuarios_id

    End Sub

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property

    Public Property identificacion As String
        Get
            Return _identificacion
        End Get
        Set(value As String)
            _identificacion = value
        End Set
    End Property

    Public Property NombreCompleto As String
        Get
            Return _nombre_completo
        End Get
        Set(value As String)
            _nombre_completo = value
        End Set
    End Property

    Public Property Apellidos As String
        Get
            Return _apellidos
        End Get
        Set(value As String)
            _apellidos = value
        End Set
    End Property

    Public Property Direccion As String
        Get
            Return _direccion
        End Get
        Set(value As String)
            _direccion = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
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

    Public Property Edad As String
        Get
            Return _edad
        End Get
        Set(value As String)
            _edad = value
        End Set


    End Property

    Public Property Sexo As String
        Get
            Return _sexo
        End Get
        Set(value As String)
            _sexo = value
        End Set
    End Property

    Public Property FechaNacimiento As String
        Get
            Return _fecha_nacimiento
        End Get
        Set(value As String)
            _fecha_nacimiento = value
        End Set
    End Property
    Public Property TipoSangre As String
        Get
            Return _tipo_sangre
        End Get
        Set(value As String)
            _tipo_sangre = value
        End Set
    End Property

    Public Property ContactoEmergencia As String
        Get
            Return _contacto_emergencia
        End Get
        Set(value As String)
            _contacto_emergencia = value
        End Set
    End Property

    Public Property UsuarioId As Integer
        Get
            Return _usuarios_id
        End Get
        Set(value As Integer)
            _usuarios_id = value
        End Set
    End Property

    Public Property EspecialidadId As Integer
        Get
            Return _especialidad_id
        End Get
        Set(value As Integer)
            _especialidad_id = value
        End Set
    End Property
End Class
