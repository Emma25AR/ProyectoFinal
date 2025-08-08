Imports MySql.Data.MySqlClient

Public Class PersonaCRUD
    Private conexion As New Conexion()

    Public Function Crear(persona As Persona) As Boolean
        Dim query As String = "INSERT INTO persona(identificacion, nombre_completo, apellidos, direccion, telefono, correo, edad, sexo, fecha_nacimiento, tipo_sangre, contacto_emergencia, usuarios_id) " &
                              "VALUES (@identificacion, @nombre_completo, @apellidos, @direccion, @telefono, @correo, @edad, @sexo, @fecha_nacimiento, @tipo_sangre, @contacto_emergencia, @usuarios_id)"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", persona.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", persona.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", persona.Telefono)
                    cmd.Parameters.AddWithValue("@correo", persona.Correo)
                    cmd.Parameters.AddWithValue("@edad", persona.Edad)
                    cmd.Parameters.AddWithValue("@sexo", persona.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", persona.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", persona.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emergencia", persona.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", persona.UsuarioId)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al crear persona: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(persona As Persona) As Boolean
        Dim query As String = "UPDATE persona SET identificacion=@identificacion, nombre_completo=@nombre_completo, apellidos=@apellidos, direccion=@direccion, telefono=@telefono, correo=@correo, edad=@edad, sexo=@sexo, fecha_nacimiento=@fecha_nacimiento, tipo_sangre=@tipo_sangre, contacto_emergencia=@contacto_emergencia, usuarios_id=@usuarios_id " &
                              "WHERE id=@id"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", persona.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", persona.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", persona.Telefono)
                    cmd.Parameters.AddWithValue("@correo", persona.Correo)
                    cmd.Parameters.AddWithValue("@edad", persona.Edad)
                    cmd.Parameters.AddWithValue("@sexo", persona.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", persona.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", persona.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emergencia", persona.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", persona.UsuarioId)
                    cmd.Parameters.AddWithValue("@id", persona.Id)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar persona: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM persona WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar persona: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function ObtenerTodos() As List(Of Persona)
        Dim lista As New List(Of Persona)()
        Dim query As String = "SELECT * FROM persona"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim persona As New Persona() With {
                                .Id = reader.GetInt32("id"),
                                .Identificacion = reader.GetString("identificacion"),
                                .NombreCompleto = reader.GetString("nombre_completo"),
                                .Apellidos = reader.GetString("apellidos"),
                                .Direccion = reader.GetString("direccion"),
                                .Telefono = reader.GetString("telefono"),
                                .Correo = reader.GetString("correo"),
                                .Edad = reader.GetString("edad"),
                                .Sexo = reader.GetString("sexo"),
                                .FechaNacimiento = reader.GetString("fecha_nacimiento"),
                                .TipoSangre = reader.GetString("tipo_sangre"),
                                .ContactoEmergencia = reader.GetString("contacto_emergencia"),
                                .UsuarioId = reader.GetInt32("usuarios_id")
                            }
                            lista.Add(persona)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener personas: " & ex.Message)
        End Try

        Return lista
    End Function
End Class
