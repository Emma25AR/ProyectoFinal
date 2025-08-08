Imports System.ComponentModel
Imports CLASES

Public Class FormTratamientosCRUD


    Private tratamiento As New TratamientoCRUD()
    '' Private consultaDAO As New ConsultaCrud()
    Private Sub FormTratamientosCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarTratamientos()
        CargarConsultas()
    End Sub


    Private Sub MostrarTratamientos()
        dgvTratamientos.DataSource = Nothing
        dgvTratamientos.DataSource = tratamiento.ObtenerTodos()
        dgvTratamientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub


    Private Sub CargarConsultas()
        Dim consultas As DataTable = tratamiento.ObtenerConsultas()
        cmbConsulta.DataSource = consultas
        cmbConsulta.DisplayMember = "numero" ' O el campo que quieras mostrar
        cmbConsulta.ValueMember = "id"
    End Sub
    Private Sub dgvTratamientos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTratamientos.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dgvTratamientos.Rows(e.RowIndex)
            txtId.Text = fila.Cells("Id").Value.ToString()
            txtTratamiento.Text = fila.Cells("Descripcion").Value.ToString()
            cmbConsulta.SelectedValue = CInt(fila.Cells("ConsultaId").Value)
        End If
    End Sub

    Public Sub limpiar()
        txtId.Clear()
        txtTratamiento.Clear()
        cmbConsulta.SelectedIndex = -1

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        limpiar()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If String.IsNullOrWhiteSpace(txtTratamiento.Text) Then
            MessageBox.Show("Debe ingresar una descripción para el tratamiento.")
            Return
        End If

        Dim nuevoTratamiento As New Tratamiento With {
            .Descripcion = txtTratamiento.Text,
            .consultaId = Convert.ToInt32(cmbConsulta.SelectedValue)
        }

        If tratamiento.Crear(nuevoTratamiento) Then
            MessageBox.Show("Tratamiento guardado correctamente.")
            MostrarTratamientos()
            limpiar()
        Else
            MessageBox.Show("Error al guardar el tratamiento.")
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If txtId.Text = "" Then
            MessageBox.Show("Seleccione un tratamiento primero.")
            Return
        End If

        Dim t As New Tratamiento With {
            .Id = Convert.ToInt32(txtId.Text),
            .Descripcion = txtTratamiento.Text
    }

        If tratamiento.Actualizar(t) Then
            MessageBox.Show("Tratamiento actualizado.")
            MostrarTratamientos()
            limpiar()
        Else
            MessageBox.Show("Error al actualizar.")
        End If
    End Sub

    Private Sub txtTratamiento_TextChanged(sender As Object, e As EventArgs) Handles txtTratamiento.TextChanged

    End Sub

    Private Sub txtTratamiento_Validating(sender As Object, e As CancelEventArgs) Handles txtTratamiento.Validating
        If String.IsNullOrWhiteSpace(txtTratamiento.Text) Then
            ErrorProvider1.SetError(txtTratamiento, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtTratamiento, "") ' Limpia el error

        End If
    End Sub


    Private Sub cmbConsulta_Validating(sender As Object, e As CancelEventArgs) Handles cmbConsulta.Validating
        If cmbConsulta.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(cmbConsulta.Text) Then
            ErrorProvider1.SetError(cmbConsulta, "Debe seleccionar una opción.")
            Exit Sub
        Else
            ErrorProvider1.SetError(cmbConsulta, "") ' Borra el error si es válido
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtId.Text) Then
            MessageBox.Show("Seleccione un tratamiento para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirmacion As DialogResult = MessageBox.Show("¿Está seguro de que desea eliminar este tratamiento?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirmacion = DialogResult.Yes Then
            Dim idTratamiento As Integer = Convert.ToInt32(txtId.Text)

            If tratamiento.Eliminar(idTratamiento) Then
                MessageBox.Show("Tratamiento eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MostrarTratamientos()
                limpiar()
            Else
                MessageBox.Show("Error al eliminar el tratamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub
End Class