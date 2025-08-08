Imports System.ComponentModel
Imports System.Security.Cryptography
Imports System.Text
Imports CLASES
Imports MySql.Data.MySqlClient

Public Class FrmLogin

    Dim conexion As New Conexion()



    Private Sub txtUsuario_MouseHover(sender As Object, e As EventArgs) Handles txtUsuario.MouseHover
        ttmensaje.SetToolTip(txtUsuario, "Ingrese el nombre del usuario ")
        ttmensaje.ToolTipTitle = "Nombre de Usuario"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub


    Private Sub txtPassword_MouseHover(sender As Object, e As EventArgs) Handles txtPassword.MouseHover
        ttmensaje.SetToolTip(txtPassword, "Ingrese la contraseña del usuario ")
        ttmensaje.ToolTipTitle = "Contraseña"
        ttmensaje.ToolTipIcon = ToolTipIcon.Info
    End Sub

    Private Sub txtUsuario_Validating(sender As Object, e As CancelEventArgs) Handles txtUsuario.Validating

        If String.IsNullOrWhiteSpace(txtUsuario.Text) Then
            ErrorIcono.SetError(txtUsuario, "El campo es obligatorio")
        Else
            ErrorIcono.SetError(txtUsuario, "") ' Limpia el error

        End If
    End Sub
    Private Sub txtPassword_Validating(sender As Object, e As CancelEventArgs) Handles txtPassword.Validating

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ErrorIcono.SetError(txtPassword, "El campo es obligatorio")
        Else
            ErrorIcono.SetError(txtPassword, "") ' Limpia el error

        End If
    End Sub

    Private Sub btnCrear_Click(sender As Object, e As EventArgs) Handles btnCrear.Click
        FrmCrearCuenta.Show()
        Me.Hide()
    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        If Login() = True Then
            frmDashboard.Show()
            txtUsuario.Clear()
            txtPassword.Clear()
            Me.Hide()
        Else

            MessageBox.Show("Error de base de datos al registrar usuario: ", "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Clear()
            txtPassword.Clear()
            txtUsuario.Focus()
        End If

    End Sub


    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = sha256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function
    Public Function Login() As Boolean
        Dim correo As String = txtUsuario.Text.Trim() 'LA INFO LIMPIAR
        Dim password As String = txtPassword.Text.Trim()
        Dim conn = conexion.Abrir()
        Dim query As String = "SELECT * FROM usuarios WHERE correo = @correo AND password = @password"
        Dim cmd As New MySqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@correo", correo)
        cmd.Parameters.AddWithValue("@password", HashSHA256(password))
        Dim reader As MySqlDataReader = cmd.ExecuteReader()
        Dim result As Boolean = reader.HasRows
        Return result
    End Function

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class