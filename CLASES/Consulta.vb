Public Class Consulta
    Private _Id As Integer
    Private _numero As String
    Private _prioridad As String
    Private _fecha As DateTime
    Private _sintomas As String
    Private _padecimientos As String
    Private _alergias As String
    Private _presion As String
    Private _temperatura As String
    Private _peso As String
    Private _estatura As String
    Private _doctor_id As Integer
    Private _persona_id As Integer
    ' Constructor vacío
    Public Sub New()
    End Sub

    ' Constructor con todos los campos
    Public Sub New(id As Integer, numero As String, prioridad As String, fecha As DateTime,
                   sintomas As String, padecimientos As String, alergias As String, presion As String,
                   temperatura As String, peso As String, estatura As String,
                   doctor_id As Integer, persona_id As Integer)
        _Id = id
        _numero = numero
        _prioridad = prioridad
        _fecha = fecha
        _sintomas = sintomas
        _padecimientos = padecimientos
        _alergias = alergias
        _presion = presion
        _temperatura = temperatura
        _peso = peso
        _estatura = estatura
        _doctor_id = doctor_id
        _persona_id = persona_id
    End Sub

    ' Getters y Setters
    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property

    Public Property Numero As String
        Get
            Return _numero
        End Get
        Set(value As String)
            _numero = value
        End Set
    End Property

    Public Property Prioridad As String
        Get
            Return _prioridad
        End Get
        Set(value As String)
            _prioridad = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _fecha
        End Get
        Set(value As Date)
            _fecha = value
        End Set
    End Property

    Public Property Sintomas As String
        Get
            Return _sintomas
        End Get
        Set(value As String)
            _sintomas = value
        End Set
    End Property

    Public Property Padecimientos As String
        Get
            Return _padecimientos
        End Get
        Set(value As String)
            _padecimientos = value
        End Set
    End Property

    Public Property Presion As String
        Get
            Return _presion
        End Get
        Set(value As String)
            _presion = value
        End Set
    End Property

    Public Property Temperatura As String
        Get
            Return _temperatura
        End Get
        Set(value As String)
            _temperatura = value
        End Set
    End Property

    Public Property Peso As String
        Get
            Return _peso
        End Get
        Set(value As String)
            _peso = value
        End Set
    End Property

    Public Property Estatura As String
        Get
            Return _estatura
        End Get
        Set(value As String)
            _estatura = value
        End Set
    End Property

    Public Property DoctorId As Integer
        Get
            Return _doctor_id
        End Get
        Set(value As Integer)
            _doctor_id = value
        End Set
    End Property

    Public Property PersonaId As Integer
        Get
            Return _persona_id
        End Get
        Set(value As Integer)
            _persona_id = value
        End Set
    End Property

    Public Property Alergias As String
        Get
            Return _alergias
        End Get
        Set(value As String)
            _alergias = value
        End Set
    End Property
End Class
