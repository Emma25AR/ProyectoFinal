Imports CLASES
Imports ClosedXML.Excel

Public Class FormConsulta_Tratamiento
    Private Sub FormConsulta_Tratamiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim vista As New VistaConsultar_Tratamiento()
        dgvConsultaTratmiento.DataSource = vista.ObtenerTodos()
        dgvConsultaTratmiento.Columns("tratamiento_id").Visible = False
        dgvConsultaTratmiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvConsultaTratmiento.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

    End Sub

    Private Sub btnExportar_Click(sender As Object, e As EventArgs) Handles btnExportar.Click
        If dgvConsultaTratmiento.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para exportar.")
            Return
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel Workbook|*.xlsx"
        sfd.Title = "Guardar Reporte de Consultas"
        sfd.FileName = "ReporteConsultas.xlsx"

        If sfd.ShowDialog() = DialogResult.OK Then
            Dim wb As New XLWorkbook()
            Dim dt As DataTable = CType(dgvConsultaTratmiento.DataSource, DataTable)
            wb.Worksheets.Add(dt, "Consultas")
            wb.SaveAs(sfd.FileName)
            MessageBox.Show("Reporte exportado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class