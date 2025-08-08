Imports MySql.Data.MySqlClient

Public Class TratamientoCRUD
    Private conexion As New Conexion()

    ' Obtener todas las especialidades
    Public Function ObtenerTodos() As List(Of Tratamiento)
        Dim lista As New List(Of Tratamiento)()
        Dim query As String = "SELECT * FROM tratamientos"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim t As New Tratamiento() With {
                            .Id = reader.GetInt32("id"),
                            .Descripcion = reader.GetString("descripcion"),
                            .consultaId = reader.GetInt32("consulta_id")
                        }
                            lista.Add(t)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener tratamientos: " & ex.Message)
        End Try

        Return lista
    End Function

    ' Crear una nueva especialidad
    Public Function Crear(t As Tratamiento) As Boolean
        Dim query As String = "INSERT INTO tratamientos (descripcion, consulta_id) VALUES (@descripcion, @consulta_id)"
        Dim cmd As New MySqlCommand(query, conexion.Abrir())
        cmd.Parameters.AddWithValue("@descripcion", t.Descripcion)
        cmd.Parameters.AddWithValue("@consulta_id", t.consultaId)
        Dim resultado = cmd.ExecuteNonQuery()

        Return resultado > 0
    End Function

    ' Actualizar especialidad existente
    Public Function Actualizar(t As Tratamiento) As Boolean
        Dim query As String = "UPDATE tratamientos SET descripcion = @descripcion WHERE id = @id"
        Dim cmd As New MySqlCommand(query, conexion.Abrir())
        cmd.Parameters.AddWithValue("@descripcion", t.Descripcion)
        cmd.Parameters.AddWithValue("@id", t.Id)
        Dim resultado = cmd.ExecuteNonQuery()

        Return resultado > 0
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM tratamientos WHERE id = @id"
        Dim cmd As New MySqlCommand(query, conexion.Abrir())
        cmd.Parameters.AddWithValue("@id", id)
        Dim resultado = cmd.ExecuteNonQuery()
        Return resultado > 0
    End Function

    Public Function ObtenerConsultas() As DataTable
        Dim dt As New DataTable()
        Dim query As String = "SELECT id, numero FROM consulta"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener consultas: " & ex.Message)
        End Try
        Return dt
    End Function
End Class
