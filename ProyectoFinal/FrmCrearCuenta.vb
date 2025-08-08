
Imports System.ComponentModel
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports CLASES
Imports MySql.Data.MySqlClient

Public Class FrmCrearCuenta
    Dim conexion As New Conexion()
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim usuario As New Usuario(txtNombre.Text.Trim(), txtPassword.Text.Trim(), txtCorreo.Text.Trim(), cboTipoUsuario.Text.Trim())

        If String.IsNullOrEmpty(usuario.Nombre) OrElse String.IsNullOrEmpty(usuario.Password) OrElse String.IsNullOrEmpty(usuario.Correo) Then
            MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return ' Salir del sub si los campos están vacíos
        End If

        If cboTipoUsuario.SelectedIndex = -1 Then
            MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim conn = conexion.Abrir()
            Dim insertQuery As String = "INSERT INTO usuarios(nombre,correo, password,tipo_usuario) VALUES (@nombre,@correo, @password,@tipo_usuario)"
            Using command As New MySqlCommand(insertQuery, conn)
                ' Añadir parámetros para evitar inyección SQL
                command.Parameters.AddWithValue("@nombre", usuario.Nombre)
                command.Parameters.AddWithValue("@correo", usuario.Correo)
                command.Parameters.AddWithValue("@password", HashSHA256(usuario.Password))
                command.Parameters.AddWithValue("@tipo_usuario", usuario.TipoUsuario)

                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Usuario '" & usuario.Nombre & "' registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' Opcional: Limpiar los campos después de un registro exitoso
                    txtNombre.Clear()
                    txtPassword.Clear()
                    txtCorreo.Clear()
                    cboTipoUsuario.SelectedIndex = -1
                    txtNombre.Focus() ' Poner el foco en el campo de usuario
                Else
                    MessageBox.Show("No se pudo registrar el usuario. Inténtelo de nuevo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error de base de datos al registrar usuario: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        Me.Close()
        FrmLogin.Show()
    End Sub



    Private Sub txtNombre_Validating(sender As Object, e As CancelEventArgs) Handles txtNombre.Validating
        If String.IsNullOrWhiteSpace(txtNombre.Text) Then
            ErrorProvider1.SetError(txtNombre, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtNombre, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtCorreo_Validating(sender As Object, e As CancelEventArgs) Handles txtCorreo.Validating
        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            ErrorProvider1.SetError(txtCorreo, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtCorreo, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtPassword_Validating(sender As Object, e As CancelEventArgs) Handles txtPassword.Validating
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ErrorProvider1.SetError(txtPassword, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtPassword, "") ' Limpia el error

        End If
    End Sub
End Class