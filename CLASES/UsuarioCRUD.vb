Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Public Class UsuarioCRUD
    Private conexion As New Conexion()

    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function


    Public Function Crear(usuario As Usuario) As Boolean
        Dim query As String = "INSERT INTO usuarios(nombre,correo, password,tipo_usuario) VALUES (@nombre,@correo, @password,@tipo_usuario)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre)
                    cmd.Parameters.AddWithValue("@password", HashSHA256(usuario.Password))
                    cmd.Parameters.AddWithValue("@correo", usuario.Correo)
                    cmd.Parameters.AddWithValue("@tipo_usuario", usuario.TipoUsuario)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al crear usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(usuario As Usuario) As Boolean
        Dim query As String = "UPDATE usuarios SET nombre=@nombre, password=@password, correo=@correo, tipo_usuario=@tipo_usuario WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre)
                    cmd.Parameters.AddWithValue("@password", HashSHA256(usuario.Password))
                    cmd.Parameters.AddWithValue("@correo", usuario.Correo)
                    cmd.Parameters.AddWithValue("@tipo_usuario", usuario.TipoUsuario)
                    cmd.Parameters.AddWithValue("@id", usuario.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM usuarios WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As MySqlException When ex.Number = 1451 ' Error de FK (restricción)
            MessageBox.Show("No se puede eliminar el usuario porque está relacionado con otras entidades (persona, doctor, etc.).")
            Return False
        Catch ex As Exception
            MessageBox.Show("Error al eliminar usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function ObtenerTodos() As List(Of Usuario)
        Dim lista As New List(Of Usuario)()
        Dim query As String = "SELECT id, nombre, correo, tipo_usuario FROM usuarios"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim usuario As New Usuario()
                            usuario.Id = reader.GetInt32("id")
                            usuario.Nombre = reader.GetString("nombre")
                            usuario.Correo = reader.GetString("correo")
                            usuario.TipoUsuario = reader.GetString("tipo_usuario")
                            lista.Add(usuario)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener usuarios: " & ex.Message)
        End Try

        Return lista
    End Function

End Class
