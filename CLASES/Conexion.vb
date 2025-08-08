Imports MySql.Data.MySqlClient

Public Class Conexion

    Private ReadOnly cadena As String = "server=localhost;user=root;password=password;database=db_clinica;"

    Public Function Abrir() As MySqlConnection
        Dim nuevaConexion As New MySqlConnection(cadena)
        nuevaConexion.Open()
        Return nuevaConexion
    End Function

End Class
