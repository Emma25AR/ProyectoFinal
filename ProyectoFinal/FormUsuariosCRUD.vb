Imports System.ComponentModel
Imports CLASES

Public Class FormUsuariosCRUD

    Dim usuarioCRUD As New UsuarioCRUD()
    Private Sub Limpiar()
        txtId.Clear()
        txtNombre.Clear()
        txtCorreo.Clear()
        txtPassword.Clear()
        cboTipoUsuario.SelectedIndex = -1
    End Sub

    Private Sub MostrarUsuarios()
        Dim lista As List(Of Usuario) = usuarioCRUD.ObtenerTodos()

        If lista.Count = 0 Then
            MessageBox.Show("No hay usuarios en la base de datos.")
        End If

        dvgUsuarios.DataSource = Nothing
        dvgUsuarios.DataSource = lista
        dvgUsuarios.Columns("Password").Visible = False
        dvgUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim nuevoUsuario As New Usuario(txtNombre.Text, txtPassword.Text, txtCorreo.Text, cboTipoUsuario.Text)

        If String.IsNullOrEmpty(nuevoUsuario.Nombre) OrElse String.IsNullOrEmpty(nuevoUsuario.Password) OrElse String.IsNullOrEmpty(nuevoUsuario.Correo) OrElse String.IsNullOrEmpty(nuevoUsuario.TipoUsuario) Then
            MessageBox.Show("Por favor, ingrese los datos solicitados.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cboTipoUsuario.SelectedIndex = -1 Then
            MessageBox.Show("Por favor, ingrese los datos solicitados.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        If usuarioCRUD.Crear(nuevoUsuario) Then
            MessageBox.Show("Usuario guardado con éxito")
            MostrarUsuarios()
            Limpiar()
        End If
    End Sub

    Private Sub FormUsuariosCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarUsuarios()
    End Sub

    Private Sub dvgUsuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgUsuarios.CellContentClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dvgUsuarios.Rows(e.RowIndex)
            txtId.Text = fila.Cells("Id").Value.ToString()
            txtNombre.Text = fila.Cells("Nombre").Value.ToString()
            txtCorreo.Text = fila.Cells("Correo").Value.ToString()
            txtPassword.Text = ""
            cboTipoUsuario.Text = fila.Cells("TipoUsuario").Value.ToString()

        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtId.Text = "" Then
            MessageBox.Show("Seleccione un usuario para eliminar.")
            Return
        End If


        If usuarioCRUD.Eliminar(CInt(txtId.Text)) Then
            MessageBox.Show("Usuario eliminado.")
            MostrarUsuarios()
            Limpiar()
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrEmpty(txtId.Text) Then
            MessageBox.Show("Selecciona un usuario para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

 


        Dim usuarioActualizado As New Usuario(txtNombre.Text, txtPassword.Text, txtCorreo.Text, cboTipoUsuario.Text)
        usuarioActualizado.Id = Integer.Parse(txtId.Text)

        If usuarioCRUD.Actualizar(usuarioActualizado) Then
            MessageBox.Show("Usuario actualizado correctamente.")
            MostrarUsuarios()
            Limpiar()
        Else
            MessageBox.Show("No se pudo actualizar el usuario.")
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub


    Private Sub txtNombre_Validating(sender As Object, e As CancelEventArgs) Handles txtNombre.Validating
        If String.IsNullOrWhiteSpace(txtNombre.Text) Then
            ErrorProvider1.SetError(txtNombre, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtNombre, "") ' Limpia el error

        End If
    End Sub

    Private Sub txtCorreo_TextChanged(sender As Object, e As EventArgs) Handles txtCorreo.TextChanged

    End Sub

    Private Sub txtCorreo_Validating(sender As Object, e As CancelEventArgs) Handles txtCorreo.Validating
        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            ErrorProvider1.SetError(txtCorreo, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtCorreo, "") ' Limpia el error

        End If
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub

    Private Sub txtPassword_Validating(sender As Object, e As CancelEventArgs) Handles txtPassword.Validating
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            ErrorProvider1.SetError(txtPassword, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtPassword, "") ' Limpia el error

        End If
    End Sub

    Private Sub cboTipoUsuario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTipoUsuario.SelectedIndexChanged

    End Sub

    Private Sub cboTipoUsuario_Validating(sender As Object, e As CancelEventArgs) Handles cboTipoUsuario.Validating
        If cboTipoUsuario.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(cboTipoUsuario.Text) Then
            ErrorProvider1.SetError(cboTipoUsuario, "Debe seleccionar una opción.")
            Exit Sub
        Else
            ErrorProvider1.SetError(cboTipoUsuario, "")
        End If
    End Sub
End Class