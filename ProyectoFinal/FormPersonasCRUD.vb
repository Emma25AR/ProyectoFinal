Imports System.ComponentModel
Imports CLASES
Public Class FormPersonasCRUD

    Dim personaCRUD As New PersonaCRUD()
    Private Sub FormPersonasCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarPersonas()
        CargarUsuarios()
    End Sub


    Private Sub Limpiar()
        txtId.Clear()
        txtIdentificacion.Clear()
        txtNombre.Clear()
        txtApellidos.Clear()
    End Sub
    Private Sub CargarUsuarios()
        Dim usuarioCrud As New UsuarioCRUD()
        Dim listaUsuarios = usuarioCrud.ObtenerTodos()

        cbUsuarios.DataSource = listaUsuarios
        cbUsuarios.DisplayMember = "Nombre"
        cbUsuarios.ValueMember = "Id"
        cbUsuarios.SelectedIndex = -1
    End Sub

    Private Sub MostrarPersonas()
        Dim lista As List(Of Persona) = personaCRUD.ObtenerTodos()

        If lista.Count = 0 Then
            MessageBox.Show("No hay personas en la base de datos.")
        End If

        dgvPersonas.DataSource = Nothing
        dgvPersonas.DataSource = lista
        dgvPersonas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim nuevaPersona As New Persona(txtIdentificacion.Text, txtNombre.Text, txtApellidos.Text, txtDireccion.Text, txtTelefono.Text,
                                        txtCorreo.Text, txtEdad.Text, txtSexo.Text, txtFechaN.Text, txtTipoSangre.Text, txtContactoE.Text, CInt(cbUsuarios.SelectedValue))

        ErrorProvider1.Clear()

        Dim camposValidos As Boolean = True

        If String.IsNullOrWhiteSpace(txtIdentificacion.Text) Then
            ErrorProvider1.SetError(txtIdentificacion, "Ingrese la identificación.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtNombre.Text) Then
            ErrorProvider1.SetError(txtNombre, "Ingrese el nombre.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtApellidos.Text) Then
            ErrorProvider1.SetError(txtApellidos, "Ingrese los apellidos.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtDireccion.Text) Then
            ErrorProvider1.SetError(txtDireccion, "Ingrese la dirección.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtTelefono.Text) Then
            ErrorProvider1.SetError(txtTelefono, "Ingrese el teléfono.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            ErrorProvider1.SetError(txtCorreo, "Ingrese el correo.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtEdad.Text) Then
            ErrorProvider1.SetError(txtEdad, "Ingrese la edad.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtSexo.Text) Then
            ErrorProvider1.SetError(txtSexo, "Ingrese el sexo.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtFechaN.Text) Then
            ErrorProvider1.SetError(txtFechaN, "Ingrese la fecha de nacimiento.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtTipoSangre.Text) Then
            ErrorProvider1.SetError(txtTipoSangre, "Ingrese el tipo de sangre.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtContactoE.Text) Then
            ErrorProvider1.SetError(txtContactoE, "Ingrese el contacto de emergencia.")
            camposValidos = False
        End If

        If cbUsuarios.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cbUsuarios, "Seleccione un usuario.")
            camposValidos = False
        End If

        ' Si hay algún campo inválido, salir
        If Not camposValidos Then
            MessageBox.Show("Por favor complete todos los campos requeridos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If personaCRUD.Crear(nuevaPersona) Then
            MessageBox.Show("Persona guardada con éxito")
            MostrarPersonas()
            Limpiar()
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtId.Text) Then
            MessageBox.Show("Seleccione una persona para eliminar.")
            Return
        End If

        Dim idPersona As Integer
        If Not Integer.TryParse(txtId.Text, idPersona) Then
            MessageBox.Show("ID inválido.")
            Return
        End If

        Dim confirm = MessageBox.Show("¿Está seguro de que desea eliminar esta persona?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            If personaCRUD.Eliminar(idPersona) Then
                MessageBox.Show("Persona eliminada con éxito.")
                MostrarPersonas()
                Limpiar()
            Else
                MessageBox.Show("No se pudo eliminar la persona. Asegúrese de que no esté relacionada con otras tablas.")
            End If
        End If
    End Sub

    Private Sub dgvPersonas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPersonas.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvPersonas.Rows(e.RowIndex)

            txtId.Text = row.Cells("Id").Value.ToString()
            txtIdentificacion.Text = row.Cells("Identificacion").Value.ToString()
            txtNombre.Text = row.Cells("NombreCompleto").Value.ToString()
            txtApellidos.Text = row.Cells("Apellidos").Value.ToString()
            txtDireccion.Text = row.Cells("Direccion").Value.ToString()
            txtTelefono.Text = row.Cells("Telefono").Value.ToString()
            txtCorreo.Text = row.Cells("Correo").Value.ToString()
            txtEdad.Text = row.Cells("Edad").Value.ToString()
            txtSexo.Text = row.Cells("Sexo").Value.ToString()
            txtFechaN.Text = row.Cells("FechaNacimiento").Value.ToString()
            txtTipoSangre.Text = row.Cells("TipoSangre").Value.ToString()
            txtContactoE.Text = row.Cells("ContactoEmergencia").Value.ToString()
            cbUsuarios.SelectedValue = CInt(row.Cells("UsuarioId").Value)
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrEmpty(txtId.Text) Then
            MessageBox.Show("Selecciona un usuario para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim personaActualizado As New Persona(txtIdentificacion.Text, txtNombre.Text, txtApellidos.Text, txtDireccion.Text, txtTelefono.Text,
                                        txtCorreo.Text, txtEdad.Text, txtSexo.Text, txtFechaN.Text, txtTipoSangre.Text, txtContactoE.Text, CInt(cbUsuarios.SelectedValue))
        personaActualizado.Id = Integer.Parse(txtId.Text)

        If personaCRUD.Actualizar(personaActualizado) Then
            MessageBox.Show("Usuario actualizado correctamente.")
            MostrarPersonas()
            Limpiar()
        Else
            MessageBox.Show("No se pudo actualizar el usuario.")
        End If
    End Sub



    Private Sub txtIdentificacion_Validating(sender As Object, e As CancelEventArgs) Handles txtIdentificacion.Validating
        If String.IsNullOrWhiteSpace(txtIdentificacion.Text) Then
            ErrorProvider1.SetError(txtIdentificacion, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtIdentificacion, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtNombre_Validating(sender As Object, e As CancelEventArgs) Handles txtNombre.Validating
        If String.IsNullOrWhiteSpace(txtNombre.Text) Then
            ErrorProvider1.SetError(txtNombre, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtNombre, "") ' Limpia el error

        End If
    End Sub

    Private Sub txtApellidos_TextChanged(sender As Object, e As EventArgs) Handles txtApellidos.Validating
        If String.IsNullOrWhiteSpace(txtApellidos.Text) Then
            ErrorProvider1.SetError(txtApellidos, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtApellidos, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtDireccion_Validating(sender As Object, e As CancelEventArgs) Handles txtDireccion.Validating
        If String.IsNullOrWhiteSpace(txtDireccion.Text) Then
            ErrorProvider1.SetError(txtDireccion, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtDireccion, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtTelefono_Validating(sender As Object, e As CancelEventArgs) Handles txtTelefono.Validating
        If String.IsNullOrWhiteSpace(txtTelefono.Text) Then
            ErrorProvider1.SetError(txtTelefono, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtTelefono, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtCorreo_Validating(sender As Object, e As CancelEventArgs) Handles txtCorreo.Validating
        If String.IsNullOrWhiteSpace(txtCorreo.Text) Then
            ErrorProvider1.SetError(txtCorreo, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtCorreo, "") ' Limpia el error

        End If
    End Sub



    Private Sub txtEdad_Validating(sender As Object, e As CancelEventArgs) Handles txtEdad.Validating
        If String.IsNullOrWhiteSpace(txtEdad.Text) Then
            ErrorProvider1.SetError(txtEdad, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtEdad, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtSexo_Validating(sender As Object, e As CancelEventArgs) Handles txtSexo.Validating
        If String.IsNullOrWhiteSpace(txtSexo.Text) Then
            ErrorProvider1.SetError(txtSexo, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtSexo, "") ' Limpia el error

        End If
    End Sub

    Private Sub txtFechaN_TextChanged(sender As Object, e As EventArgs) Handles txtFechaN.TextChanged

    End Sub

    Private Sub txtFechaN_Validating(sender As Object, e As CancelEventArgs) Handles txtFechaN.Validating
        If String.IsNullOrWhiteSpace(txtFechaN.Text) Then
            ErrorProvider1.SetError(txtFechaN, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtFechaN, "") ' Limpia el error

        End If
    End Sub



    Private Sub txtTipoSangre_Validating(sender As Object, e As CancelEventArgs) Handles txtTipoSangre.Validating
        If String.IsNullOrWhiteSpace(txtTipoSangre.Text) Then
            ErrorProvider1.SetError(txtTipoSangre, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtTipoSangre, "") ' Limpia el error

        End If
    End Sub


    Private Sub txtContactoE_Validating(sender As Object, e As CancelEventArgs) Handles txtContactoE.Validating
        If String.IsNullOrWhiteSpace(txtContactoE.Text) Then
            ErrorProvider1.SetError(txtContactoE, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtContactoE, "") ' Limpia el error

        End If
    End Sub

    Private Sub cbUsuarios_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbUsuarios.SelectedIndexChanged

    End Sub

    Private Sub cbUsuarios_Validating(sender As Object, e As CancelEventArgs) Handles cbUsuarios.Validating
        If cbUsuarios.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(cbUsuarios.Text) Then
            ErrorProvider1.SetError(cbUsuarios, "Debe seleccionar una opción.")
            Exit Sub
        Else
            ErrorProvider1.SetError(cbUsuarios, "") ' Borra el error si es válido
        End If
    End Sub
End Class