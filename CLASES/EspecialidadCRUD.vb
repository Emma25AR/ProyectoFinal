Imports MySql.Data.MySqlClient

Public Class EspecialidadCRUD
    Private conexion As New Conexion()

    ' Obtener todas las especialidades
    Public Function ObtenerTodas() As List(Of Especialidad)
        Dim lista As New List(Of Especialidad)()
        Dim query As String = "SELECT * FROM especialidad"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim esp As New Especialidad() With {
                                .Id = reader.GetInt32("id"),
                                .Descripcion = reader.GetString("descripcion")
                            }
                            lista.Add(esp)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar especialidades: " & ex.Message)
        End Try

        Return lista
    End Function

    ' Crear una nueva especialidad
    Public Function Crear(especialidad As Especialidad) As Boolean
        Dim query As String = "INSERT INTO especialidad(descripcion) VALUES (@descripcion)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al crear especialidad: " & ex.Message)
            Return False
        End Try
    End Function

    ' Actualizar especialidad existente
    Public Function Actualizar(especialidad As Especialidad) As Boolean
        Dim query As String = "UPDATE especialidad SET descripcion = @descripcion WHERE id = @id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)
                    cmd.Parameters.AddWithValue("@id", especialidad.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar especialidad: " & ex.Message)
            Return False
        End Try
    End Function

    ' Eliminar especialidad
    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM especialidad WHERE id = @id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar especialidad: " & ex.Message)
            Return False
        End Try
    End Function


End Class
