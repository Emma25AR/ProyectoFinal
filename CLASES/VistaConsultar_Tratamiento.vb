Imports MySql.Data.MySqlClient

Public Class VistaConsultar_Tratamiento
    Private conexion As New Conexion()

    Public Function ObtenerTodos() As DataTable
        Dim tabla As New DataTable()
        Dim query As String = "SELECT * FROM db_clinica.vista_consultas_tratamientos"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar la vista Consultas_Tratamiento: " & ex.Message)
        End Try

        Return tabla
    End Function
End Class
