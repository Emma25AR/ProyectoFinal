Imports CLASES

Public Class FormConsultaCRUD
    Private consultaCRUD As New ConsultaCRUD()
    Private doctorCRUD As New DoctorCRUD()
    Private personaCRUD As New PersonaCRUD()


    Private Sub FormConsultaCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarConsultas()
        CargarPacientes()
        CargarDoctores()
    End Sub

    Private Sub MostrarConsultas()
        Dim lista As List(Of Consulta) = consultaCRUD.ObtenerTodos()

        If lista.Count = 0 Then
            MessageBox.Show("No hay consultas en la base de datos.")
        End If

        dgvConsultas.DataSource = Nothing ' Para forzar refresco
        dgvConsultas.DataSource = lista
        dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub

    Private Sub CargarPacientes()
        cmbPaciente.DataSource = personaCRUD.ObtenerTodos()
        cmbPaciente.DisplayMember = "NombreCompleto" ' Asegúrate de tener esta propiedad en tu clase Persona
        cmbPaciente.ValueMember = "Id"
    End Sub

    Private Sub CargarDoctores()
        cmbDoctor.DataSource = doctorCRUD.ObtenerTodos()
        cmbDoctor.DisplayMember = "NombreCompleto" ' Asegúrate de tener esta propiedad en Doctor
        cmbDoctor.ValueMember = "Id"
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        Dim nuevaConsulta As New Consulta With {
            .Numero = txtNumero.Text,
            .Prioridad = txtPrioridad.Text,
            .Fecha = dtpFecha.Value,
            .Sintomas = txtSintomas.Text,
            .Padecimientos = txtPadecimientos.Text,
            .Alergias = txtAlergias.Text,
            .Presion = txtPresion.Text,
            .Temperatura = txtTemperatura.Text,
            .Peso = txtPeso.Text,
            .Estatura = txtEstatura.Text,
            .DoctorId = cmbDoctor.SelectedValue,
            .PersonaId = cmbPaciente.SelectedValue
        }

        ErrorProvider1.Clear()
        Dim camposValidos As Boolean = True

        ' Validación de campos obligatorios
        If String.IsNullOrWhiteSpace(txtNumero.Text) Then
            ErrorProvider1.SetError(txtNumero, "Ingrese el número de consulta.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtPrioridad.Text) Then
            ErrorProvider1.SetError(txtPrioridad, "Ingrese la prioridad.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtSintomas.Text) Then
            ErrorProvider1.SetError(txtSintomas, "Ingrese los síntomas.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtPadecimientos.Text) Then
            ErrorProvider1.SetError(txtPadecimientos, "Ingrese los padecimientos.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtAlergias.Text) Then
            ErrorProvider1.SetError(txtAlergias, "Ingrese las alergias.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtPresion.Text) Then
            ErrorProvider1.SetError(txtPresion, "Ingrese la presión.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtTemperatura.Text) Then
            ErrorProvider1.SetError(txtTemperatura, "Ingrese la temperatura.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtPeso.Text) Then
            ErrorProvider1.SetError(txtPeso, "Ingrese el peso.")
            camposValidos = False
        End If

        If String.IsNullOrWhiteSpace(txtEstatura.Text) Then
            ErrorProvider1.SetError(txtEstatura, "Ingrese la estatura.")
            camposValidos = False
        End If

        If cmbDoctor.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cmbDoctor, "Seleccione un doctor.")
            camposValidos = False
        End If

        If cmbPaciente.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cmbPaciente, "Seleccione un paciente.")
            camposValidos = False
        End If

        If Not camposValidos Then
            MessageBox.Show("Por favor complete todos los campos obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If consultaCRUD.Crear(nuevaConsulta) Then
            MessageBox.Show("Consulta registrada con éxito")
            MostrarConsultas()
            Limpiar()
        End If
    End Sub
    Private Sub Limpiar()
        txtNumero.Clear()
        txtPrioridad.Clear()
        txtSintomas.Clear()
        txtPadecimientos.Clear()
        txtAlergias.Clear()
        txtPresion.Clear()
        txtTemperatura.Clear()
        txtPeso.Clear()
        txtEstatura.Clear()
        cmbDoctor.SelectedIndex = -1
        cmbPaciente.SelectedIndex = -1
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If dgvConsultas.CurrentRow IsNot Nothing Then
            Dim id As Integer = dgvConsultas.CurrentRow.Cells("Id").Value
            If MessageBox.Show("¿Desea eliminar esta consulta?", "Confirmar", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                If consultaCRUD.Eliminar(id) Then
                    MessageBox.Show("Consulta eliminada")
                    MostrarConsultas()
                    Limpiar()
                End If
            End If
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If dgvConsultas.CurrentRow IsNot Nothing Then
            Dim consultaActualizada As New Consulta With {
                .Id = dgvConsultas.CurrentRow.Cells("Id").Value,
                .Numero = txtNumero.Text,
                .Prioridad = txtPrioridad.Text,
                .Fecha = dtpFecha.Value,
                .Sintomas = txtSintomas.Text,
                .Padecimientos = txtPadecimientos.Text,
                .Alergias = txtAlergias.Text,
                .Presion = txtPresion.Text,
                .Temperatura = txtTemperatura.Text,
                .Peso = txtPeso.Text,
                .Estatura = txtEstatura.Text,
                .DoctorId = cmbDoctor.SelectedValue,
                .PersonaId = cmbPaciente.SelectedValue
            }

            If consultaCRUD.Actualizar(consultaActualizada) Then
                MessageBox.Show("Consulta actualizada")
                MostrarConsultas()
                Limpiar()
            End If
        End If
    End Sub

    Private Sub dgvConsultas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvConsultas.CellContentClick
        If e.RowIndex >= 0 Then
            Dim fila = dgvConsultas.Rows(e.RowIndex)
            txtNumero.Text = fila.Cells("Numero").Value.ToString()
            txtPrioridad.Text = fila.Cells("Prioridad").Value.ToString()
            dtpFecha.Value = Convert.ToDateTime(fila.Cells("Fecha").Value)
            txtSintomas.Text = fila.Cells("Sintomas").Value.ToString()
            txtPadecimientos.Text = fila.Cells("Padecimientos").Value.ToString()
            txtAlergias.Text = fila.Cells("Alergias").Value.ToString()
            txtPresion.Text = fila.Cells("Presion").Value.ToString()
            txtTemperatura.Text = fila.Cells("Temperatura").Value.ToString()
            txtPeso.Text = fila.Cells("Peso").Value.ToString()
            txtEstatura.Text = fila.Cells("Estatura").Value.ToString()
            cmbDoctor.SelectedValue = fila.Cells("DoctorId").Value
            cmbPaciente.SelectedValue = fila.Cells("PersonaId").Value
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub
End Class