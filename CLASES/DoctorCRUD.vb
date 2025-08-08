Imports MySql.Data.MySqlClient

Public Class DoctorCRUD
    Private conexion As New Conexion()

    Public Function Crear(doctor As Doctor) As Boolean
        Dim query As String = "INSERT INTO doctor(identificacion, nombre_completo, apellidos, direccion, telefono, correo, edad, sexo, fecha_nacimiento, tipo_sangre, contacto_emergencia, usuarios_id, especialidad_id) " &
                              "VALUES (@identificacion, @nombre_completo, @apellidos, @direccion, @telefono, @correo, @edad, @sexo, @fecha_nacimiento, @tipo_sangre, @contacto_emergencia, @usuarios_id, @especialidad_id)"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", doctor.identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", doctor.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", doctor.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", doctor.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", doctor.Telefono)
                    cmd.Parameters.AddWithValue("@correo", doctor.Correo)
                    cmd.Parameters.AddWithValue("@edad", doctor.Edad)
                    cmd.Parameters.AddWithValue("@sexo", doctor.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", doctor.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", doctor.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emergencia", doctor.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", doctor.UsuarioId)
                    cmd.Parameters.AddWithValue("@especialidad_id", doctor.EspecialidadId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error MySQL al crear doctor: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(doctor As Doctor) As Boolean
        Dim query As String = "UPDATE doctor SET identificacion=@identificacion, nombre_completo=@nombre_completo, apellidos=@apellidos, direccion=@direccion, telefono=@telefono, correo=@correo, edad=@edad, sexo=@sexo, fecha_nacimiento=@fecha_nacimiento, tipo_sangre=@tipo_sangre, contacto_emergencia=@contacto_emergencia, usuarios_id=@usuarios_id, especialidad_id =@especialidad_id " &
                              "WHERE id=@id"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", doctor.identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", doctor.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", doctor.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", doctor.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", doctor.Telefono)
                    cmd.Parameters.AddWithValue("@correo", doctor.Correo)
                    cmd.Parameters.AddWithValue("@edad", doctor.Edad)
                    cmd.Parameters.AddWithValue("@sexo", doctor.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", doctor.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", doctor.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emergencia", doctor.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", doctor.UsuarioId)
                    cmd.Parameters.AddWithValue("@especialidad_id", doctor.EspecialidadId)
                    cmd.Parameters.AddWithValue("@id", doctor.Id)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar doctor: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM doctor WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar doctor: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function ObtenerTodos() As List(Of Doctor)
        Dim lista As New List(Of Doctor)()
        Dim query As String = "SELECT * FROM doctor"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim doctor As New Doctor() With {
                                .Id = reader.GetInt32("id"),
                                .identificacion = reader.GetString("identificacion"),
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
                                .UsuarioId = reader.GetInt32("usuarios_id"),
                                .EspecialidadId = reader.GetInt32("especialidad_id")
                            }
                            lista.Add(doctor)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener personas: " & ex.Message)
        End Try

        Return lista
    End Function

    Public Function ObtenerDoctoresConEspecialidad() As DataTable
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
            MessageBox.Show("Error al obtener doctores con especialidad: " & ex.Message)
        End Try

        Return tabla
    End Function
End Class
