Imports CLASES

Public Class FrmDashboard

    Private formActual As Form = Nothing

    Private Sub abrirFormHijo(formHijo As Form)

        If formActual IsNot Nothing Then formActual.Close()


        formActual = formHijo
        formHijo.TopLevel = False
        formHijo.FormBorderStyle = FormBorderStyle.None
        formHijo.Dock = DockStyle.Fill
        pnlControlador.Controls.Add(formHijo)
        pnlControlador.Tag = formHijo
        formHijo.BringToFront()
        formHijo.Show()



    End Sub

    Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click
        abrirFormHijo(New FormUsuariosCRUD)
    End Sub

    Private Sub btnPersonas_Click(sender As Object, e As EventArgs) Handles btnPersonas.Click
        abrirFormHijo(New FormPersonasCRUD)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDoctores.Click
        abrirFormHijo(New FormDoctoresCRUD)
    End Sub

    Private Sub btnEspecialidades_Click(sender As Object, e As EventArgs) Handles btnEspecialidades.Click
        abrirFormHijo(New FormEspecialidadesCRUD)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnConsultas.Click
        abrirFormHijo(New FormConsultaCRUD)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnTratamientos.Click
        abrirFormHijo(New FormTratamientosCRUD)
    End Sub

    Private Sub btnDocEsp_Click(sender As Object, e As EventArgs) Handles btnDocEsp.Click
        abrirFormHijo(New FormDoctores_Especialidad)
    End Sub

    Private Sub btnConsultaTratamiento_Click(sender As Object, e As EventArgs) Handles btnConsultaTratamiento.Click
        abrirFormHijo(New FormConsulta_Tratamiento)
    End Sub

    Private Sub lblCerrarSesion_Click(sender As Object, e As EventArgs) Handles lblCerrarSesion.Click
        Dim opcion As DialogResult

        opcion = MessageBox.Show("Desea cerrar Sesion?", "Salir de la App", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If (opcion = DialogResult.Yes) Then
            MessageBox.Show("Muchas Gracias por su Visita!", "Adios", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
            FrmLogin.Show()

        End If
    End Sub
End Class