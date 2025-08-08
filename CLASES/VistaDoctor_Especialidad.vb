Imports MySql.Data.MySqlClient

Public Class VistaDoctor_Especialidad
    Private conexion As New Conexion()

    Public Function ObtenerTodos() As DataTable
        Dim tabla As New DataTable()
        Dim query As String = "SELECT * FROM vista_doctores_especialidad"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar la vista doctores-especialidad: " & ex.Message)
        End Try

        Return tabla
    End Function
End Class
