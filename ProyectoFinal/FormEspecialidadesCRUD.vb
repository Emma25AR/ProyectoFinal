Imports System.ComponentModel
Imports System.Runtime.InteropServices.ComTypes
Imports CLASES

Public Class FormEspecialidadesCRUD
    Dim especialidad As New EspecialidadCRUD()
    Private especialidadSeleccionada As Especialidad
    Private Sub FormEspecialidadesCRUD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarEspecialidades()
    End Sub


    Private Sub CargarEspecialidades()
        Dim lista = especialidad.ObtenerTodas()
        dgvEspecialidades.DataSource = lista
        dgvEspecialidades.Columns("Id").HeaderText = "ID"
        dgvEspecialidades.Columns("Descripcion").HeaderText = "Nombre de Especialidad"
        dgvEspecialidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub dgvEspecialidades_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEspecialidades.CellContentClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dgvEspecialidades.Rows(e.RowIndex)
            txtId.Text = fila.Cells("Id").Value.ToString()
            txtEspecialidad.Text = fila.Cells("descripcion").Value.ToString()
        End If
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtEspecialidad.Text.Trim() = "" Then
            MessageBox.Show("Ingrese un nombre de especialidad.")
            Return
        End If

        Dim nuevaEsp As New Especialidad With {
            .Descripcion = txtEspecialidad.Text.Trim()
        }

        If especialidad.Crear(nuevaEsp) Then
            MessageBox.Show("Especialidad agregada correctamente.")
            txtEspecialidad.Clear()
            CargarEspecialidades()
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If txtId.Text = "" Then
            MessageBox.Show("Seleccione una Especialidad primero.")
            Return
        End If

        Dim especialidadA As New Especialidad With {
            .Id = Convert.ToInt32(txtId.Text),
            .Descripcion = txtEspecialidad.Text
    }

        If especialidad.Actualizar(especialidadA) Then
            MessageBox.Show("Especialidad actualizado.")
            CargarEspecialidades()
            Limpiar()
        Else
            MessageBox.Show("Error al actualizar.")
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtId.Text = "" Then
            MessageBox.Show("Seleccione una Especialidad para eliminar.")
            Return
        End If

        If especialidad.Eliminar(CInt(txtId.Text)) Then
            MessageBox.Show("Se ha eliminado la Especialidad.")
            CargarEspecialidades()
            Limpiar()
        End If

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub

    Private Sub Limpiar()
        txtId.Clear()
        txtEspecialidad.Clear()

    End Sub


    Private Sub txtEspecialidad_Validating(sender As Object, e As CancelEventArgs) Handles txtEspecialidad.Validating
        If String.IsNullOrWhiteSpace(txtEspecialidad.Text) Then
            ErrorProvider1.SetError(txtEspecialidad, "El campo es obligatorio")
        Else
            ErrorProvider1.SetError(txtEspecialidad, "") ' Limpia el error

        End If
    End Sub
End Class