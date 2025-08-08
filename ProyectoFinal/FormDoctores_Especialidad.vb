Imports CLASES
Imports MySql.Data.MySqlClient

Public Class FormDoctores_Especialidad

    Private Sub FormDoctores_Especialidad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim vista As New VistaDoctor_Especialidad()
        dgvDoctoresEspecialidad.DataSource = vista.ObtenerTodos()
        dgvDoctoresEspecialidad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDoctoresEspecialidad.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

    End Sub


End Class