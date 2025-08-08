Imports MySql.Data.MySqlClient

Public Class ConsultaCRUD
    Private conexion As New Conexion()



    Public Function Crear(consulta As Consulta) As Integer
        Dim query As String = "INSERT INTO consulta(numero, prioridad, fecha, sintomas, padecimientos, alergias, presion, temperatura, peso, estatura, doctor_id, persona_id) " &
                              "VALUES (@numero, @prioridad, @fecha, @sintomas, @padecimientos, @alergias, @presion, @temperatura, @peso, @estatura, @doctor_id, @persona_id)"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@numero", consulta.Numero)
                    cmd.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
                    cmd.Parameters.AddWithValue("@fecha", consulta.Fecha)
                    cmd.Parameters.AddWithValue("@sintomas", consulta.Sintomas)
                    cmd.Parameters.AddWithValue("@padecimientos", consulta.Padecimientos)
                    cmd.Parameters.AddWithValue("@alergias", consulta.Alergias)
                    cmd.Parameters.AddWithValue("@presion", consulta.Presion)
                    cmd.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
                    cmd.Parameters.AddWithValue("@peso", consulta.Peso)
                    cmd.Parameters.AddWithValue("@estatura", consulta.Estatura)
                    cmd.Parameters.AddWithValue("@doctor_id", consulta.DoctorId)
                    cmd.Parameters.AddWithValue("@persona_id", consulta.PersonaId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al crear persona: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function ObtenerTodos() As List(Of Consulta)
        Dim lista As New List(Of Consulta)()
        Dim query As String = "SELECT * FROM consulta"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim consulta As New Consulta() With {
                                .Id = reader.GetInt32("id"),
                                .Numero = reader.GetString("numero"),
                                .Prioridad = reader.GetString("prioridad"),
                                .Fecha = reader.GetDateTime("fecha"),
                                .Sintomas = reader.GetString("sintomas"),
                                .Padecimientos = reader.GetString("padecimientos"),
                                .Alergias = reader.GetString("alergias"),
                                .Presion = reader.GetString("presion"),
                                .Temperatura = reader.GetString("temperatura"),
                                .Peso = reader.GetString("peso"),
                                .Estatura = reader.GetString("estatura"),
                                .DoctorId = reader.GetInt32("doctor_id"),
                                .PersonaId = reader.GetInt32("persona_id")
                           }
                            lista.Add(consulta)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener consultas: " & ex.Message)
        End Try

        Return lista
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM consulta WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar consulta: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(consulta As Consulta) As Boolean
        Dim query As String = "UPDATE consulta SET numero=@numero, prioridad=@prioridad, fecha=@fecha, sintomas=@sintomas, padecimientos=@padecimientos, alergias=@alergias, presion=@presion, temperatura=@temperatura, peso=@peso, estatura=@estatura, doctor_id=@doctor_id, persona_id=@persona_id " &
                              "WHERE id=@id"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", consulta.Id)
                    cmd.Parameters.AddWithValue("@numero", consulta.Numero)
                    cmd.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
                    cmd.Parameters.AddWithValue("@fecha", consulta.Fecha)
                    cmd.Parameters.AddWithValue("@sintomas", consulta.Sintomas)
                    cmd.Parameters.AddWithValue("@padecimientos", consulta.Padecimientos)
                    cmd.Parameters.AddWithValue("@alergias", consulta.Alergias)
                    cmd.Parameters.AddWithValue("@presion", consulta.Presion)
                    cmd.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
                    cmd.Parameters.AddWithValue("@peso", consulta.Peso)
                    cmd.Parameters.AddWithValue("@estatura", consulta.Estatura)
                    cmd.Parameters.AddWithValue("@doctor_id", consulta.DoctorId)
                    cmd.Parameters.AddWithValue("@persona_id", consulta.PersonaId)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar consulta: " & ex.Message)
            Return False
        End Try
    End Function
End Class
