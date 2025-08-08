Imports CLASES

Public Class FormDoctoresCRUD
    Dim doctorCRUD As New DoctorCRUD()

    Private Sub CargarEspecialidades()
        Dim especialidadCrud As New EspecialidadCRUD()
        Dim especialidades As List(Of Especialidad) = especialidadCrud.ObtenerTodas()

        cbEspecialidades.DataSource = especialidades
        cbEspecialidades.DisplayMember = "Descripcion"
        cbEspecialidades.ValueMember = "Id"
    End Sub
    Private Sub FormDoctoresCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarEspecialidades()
        CargarUsuarios()
        MostrarDoctores()
    End Sub

    Private Sub CargarUsuarios()
        Dim usuarioCRUD As New UsuarioCRUD()
        Dim listaUsuarios = usuarioCrud.ObtenerTodos()

        cmbUsuario.DataSource = listaUsuarios
        cmbUsuario.DisplayMember = "Nombre"
        cmbUsuario.ValueMember = "Id"
        cmbUsuario.SelectedIndex = -1
    End Sub

    Private Sub MostrarDoctores()
        Dim lista As List(Of Doctor) = doctorCRUD.ObtenerTodos()

        If lista.Count = 0 Then
            MessageBox.Show("No hay Doctores en la base de datos.")
        End If

        dgvDoctores.DataSource = Nothing ' Para forzar refresco
        dgvDoctores.DataSource = lista
        For Each col As DataGridViewColumn In dgvDoctores.Columns
            Console.WriteLine("Columna: " & col.Name)
        Next
        dgvDoctores.Columns("ContactoEmergencia").Visible = False
        dgvDoctores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

    End Sub

    Private Sub CargarDoctoresConEspecialidad()
        Dim dao As New DoctorCRUD()
        Dim dt As DataTable = dao.ObtenerDoctoresConEspecialidad()
        dgvDoctores.DataSource = dt
        dgvDoctores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim nuevoDoctor As New Doctor(txtIdentificacion.Text, txtNombre.Text, txtApellidos.Text, txtDireccion.Text, txtTelefono.Text,
                                txtCorreo.Text, txtEdad.Text, txtSexo.Text, txtFechaN.Text, txtTipoSangre.Text, txtContactoE.Text, CInt(cmbUsuario.SelectedValue))

        nuevoDoctor.EspecialidadId = CInt(cbEspecialidades.SelectedValue)

        ErrorProvider1.Clear()

        Dim camposValidos As Boolean = True

        ' Validación de campos obligatorios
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

        If cmbUsuario.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cmbUsuario, "Seleccione un usuario.")
            camposValidos = False
        End If

        If cbEspecialidades.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cbEspecialidades, "Seleccione una especialidad.")
            camposValidos = False
        End If

        If Not camposValidos Then
            MessageBox.Show("Por favor complete todos los campos requeridos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If doctorCRUD.Crear(nuevoDoctor) Then
            MessageBox.Show("Usuario guardado con éxito")
            MostrarDoctores()
        End If
    End Sub

    Private Sub dgvDoctores_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDoctores.CellContentClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dgvDoctores.Rows(e.RowIndex)

            txtId.Text = fila.Cells("Id").Value.ToString()
            Console.WriteLine("Columnas disponibles en DataGridView:")
            For Each col As DataGridViewColumn In dgvDoctores.Columns
                Console.WriteLine(col.Name)
            Next
            txtIdentificacion.Text = fila.Cells("Identificacion").Value.ToString()
            txtNombre.Text = fila.Cells("NombreCompleto").Value.ToString()
            txtApellidos.Text = fila.Cells("Apellidos").Value.ToString()
            txtDireccion.Text = fila.Cells("Direccion").Value.ToString()
            txtTelefono.Text = fila.Cells("Telefono").Value.ToString()
            txtCorreo.Text = fila.Cells("Correo").Value.ToString()
            txtEdad.Text = fila.Cells("Edad").Value.ToString()
            txtSexo.Text = fila.Cells("Sexo").Value.ToString()
            txtFechaN.Text = fila.Cells("FechaNacimiento").Value.ToString()
            txtTipoSangre.Text = fila.Cells("TipoSangre").Value.ToString()
            txtContactoE.Text = fila.Cells("ContactoEmergencia").Value.ToString()
            cmbUsuario.SelectedValue = CInt(fila.Cells("UsuarioId").Value)
            cbEspecialidades.SelectedValue = CInt(fila.Cells("EspecialidadId").Value)
        End If

    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrEmpty(txtId.Text) Then
            MessageBox.Show("Selecciona un doctor para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim doctorActualizado As New Doctor With {
        .Id = CInt(txtId.Text),
        .identificacion = txtIdentificacion.Text,
        .NombreCompleto = txtNombre.Text,
        .Apellidos = txtApellidos.Text,
        .Direccion = txtDireccion.Text,
        .Telefono = txtTelefono.Text,
        .Correo = txtCorreo.Text,
        .Edad = txtEdad.Text,
        .Sexo = txtSexo.Text,
        .FechaNacimiento = txtFechaN.Text,
        .TipoSangre = txtTipoSangre.Text,
        .ContactoEmergencia = txtContactoE.Text,
        .UsuarioId = CInt(cmbUsuario.SelectedValue),
        .EspecialidadId = CInt(cbEspecialidades.SelectedValue)
            }
        If doctorCRUD.Actualizar(doctorActualizado) Then
            MessageBox.Show("Doctor actualizado correctamente.")
            MostrarDoctores()
            Limpiar()
        Else
            MessageBox.Show("No se pudo actualizar el doctor.")
        End If
    End Sub

    Private Sub Limpiar()
        txtId.Clear()
        txtIdentificacion.Clear()
        txtNombre.Clear()
        txtApellidos.Clear()
        txtDireccion.Clear()
        txtTelefono.Clear()
        txtCorreo.Clear()
        txtEdad.Clear()
        txtSexo.Clear()
        txtFechaN.Clear()
        txtTipoSangre.Clear()
        txtContactoE.Clear()
        cmbUsuario.SelectedIndex = -1
        cbEspecialidades.SelectedIndex = -1
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrEmpty(txtId.Text) Then
            MessageBox.Show("Selecciona un doctor para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id As Integer = CInt(txtId.Text)

        If MessageBox.Show("¿Está seguro de que desea eliminar este doctor?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If doctorCRUD.Eliminar(id) Then
                MessageBox.Show("Doctor eliminado correctamente.")
                MostrarDoctores()
                Limpiar()
            Else
                MessageBox.Show("No se pudo eliminar el doctor.")
            End If
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub
End Class