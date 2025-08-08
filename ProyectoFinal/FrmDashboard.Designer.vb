<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDashboard
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnConsultaTratamiento = New System.Windows.Forms.Button()
        Me.btnDocEsp = New System.Windows.Forms.Button()
        Me.btnTratamientos = New System.Windows.Forms.Button()
        Me.pnlControlador = New System.Windows.Forms.Panel()
        Me.btnConsultas = New System.Windows.Forms.Button()
        Me.btnEspecialidades = New System.Windows.Forms.Button()
        Me.btnDoctores = New System.Windows.Forms.Button()
        Me.btnPersonas = New System.Windows.Forms.Button()
        Me.btnUsuarios = New System.Windows.Forms.Button()
        Me.lblCerrarSesion = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.DarkCyan
        Me.GroupBox1.Controls.Add(Me.btnConsultaTratamiento)
        Me.GroupBox1.Controls.Add(Me.btnDocEsp)
        Me.GroupBox1.Controls.Add(Me.btnTratamientos)
        Me.GroupBox1.Controls.Add(Me.pnlControlador)
        Me.GroupBox1.Controls.Add(Me.btnConsultas)
        Me.GroupBox1.Controls.Add(Me.btnEspecialidades)
        Me.GroupBox1.Controls.Add(Me.btnDoctores)
        Me.GroupBox1.Controls.Add(Me.btnPersonas)
        Me.GroupBox1.Controls.Add(Me.btnUsuarios)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI Symbol", 12.0!)
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.GroupBox1.Location = New System.Drawing.Point(21, 32)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1648, 633)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Seleccione una Opcion"
        '
        'btnConsultaTratamiento
        '
        Me.btnConsultaTratamiento.BackColor = System.Drawing.Color.LightCyan
        Me.btnConsultaTratamiento.Font = New System.Drawing.Font("Segoe UI Variable Display", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConsultaTratamiento.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnConsultaTratamiento.Location = New System.Drawing.Point(6, 520)
        Me.btnConsultaTratamiento.Name = "btnConsultaTratamiento"
        Me.btnConsultaTratamiento.Size = New System.Drawing.Size(99, 53)
        Me.btnConsultaTratamiento.TabIndex = 8
        Me.btnConsultaTratamiento.Text = "Consultas Tratamientos"
        Me.btnConsultaTratamiento.UseVisualStyleBackColor = False
        '
        'btnDocEsp
        '
        Me.btnDocEsp.BackColor = System.Drawing.Color.LightCyan
        Me.btnDocEsp.Font = New System.Drawing.Font("Segoe UI Variable Display", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDocEsp.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnDocEsp.Location = New System.Drawing.Point(6, 317)
        Me.btnDocEsp.Name = "btnDocEsp"
        Me.btnDocEsp.Size = New System.Drawing.Size(99, 53)
        Me.btnDocEsp.TabIndex = 7
        Me.btnDocEsp.Text = "Doctores Especialidad"
        Me.btnDocEsp.UseVisualStyleBackColor = False
        '
        'btnTratamientos
        '
        Me.btnTratamientos.BackColor = System.Drawing.Color.LightCyan
        Me.btnTratamientos.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTratamientos.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnTratamientos.Location = New System.Drawing.Point(6, 454)
        Me.btnTratamientos.Name = "btnTratamientos"
        Me.btnTratamientos.Size = New System.Drawing.Size(99, 42)
        Me.btnTratamientos.TabIndex = 5
        Me.btnTratamientos.Text = "Tratamientos"
        Me.btnTratamientos.UseVisualStyleBackColor = False
        '
        'pnlControlador
        '
        Me.pnlControlador.ForeColor = System.Drawing.SystemColors.Desktop
        Me.pnlControlador.Location = New System.Drawing.Point(111, 19)
        Me.pnlControlador.Name = "pnlControlador"
        Me.pnlControlador.Size = New System.Drawing.Size(1531, 608)
        Me.pnlControlador.TabIndex = 6
        '
        'btnConsultas
        '
        Me.btnConsultas.BackColor = System.Drawing.Color.LightCyan
        Me.btnConsultas.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnConsultas.Location = New System.Drawing.Point(6, 388)
        Me.btnConsultas.Name = "btnConsultas"
        Me.btnConsultas.Size = New System.Drawing.Size(99, 48)
        Me.btnConsultas.TabIndex = 4
        Me.btnConsultas.Text = "Consultas"
        Me.btnConsultas.UseVisualStyleBackColor = False
        '
        'btnEspecialidades
        '
        Me.btnEspecialidades.BackColor = System.Drawing.Color.LightCyan
        Me.btnEspecialidades.Font = New System.Drawing.Font("Segoe UI Variable Display", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEspecialidades.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnEspecialidades.Location = New System.Drawing.Point(6, 245)
        Me.btnEspecialidades.Name = "btnEspecialidades"
        Me.btnEspecialidades.Size = New System.Drawing.Size(99, 53)
        Me.btnEspecialidades.TabIndex = 3
        Me.btnEspecialidades.Text = "Especialidad"
        Me.btnEspecialidades.UseVisualStyleBackColor = False
        '
        'btnDoctores
        '
        Me.btnDoctores.BackColor = System.Drawing.Color.LightCyan
        Me.btnDoctores.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnDoctores.Location = New System.Drawing.Point(6, 185)
        Me.btnDoctores.Name = "btnDoctores"
        Me.btnDoctores.Size = New System.Drawing.Size(99, 44)
        Me.btnDoctores.TabIndex = 2
        Me.btnDoctores.Text = "Doctores"
        Me.btnDoctores.UseVisualStyleBackColor = False
        '
        'btnPersonas
        '
        Me.btnPersonas.BackColor = System.Drawing.Color.LightCyan
        Me.btnPersonas.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnPersonas.Location = New System.Drawing.Point(6, 125)
        Me.btnPersonas.Name = "btnPersonas"
        Me.btnPersonas.Size = New System.Drawing.Size(99, 44)
        Me.btnPersonas.TabIndex = 1
        Me.btnPersonas.Text = "Personas"
        Me.btnPersonas.UseVisualStyleBackColor = False
        '
        'btnUsuarios
        '
        Me.btnUsuarios.BackColor = System.Drawing.Color.LightCyan
        Me.btnUsuarios.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnUsuarios.Location = New System.Drawing.Point(6, 60)
        Me.btnUsuarios.Name = "btnUsuarios"
        Me.btnUsuarios.Size = New System.Drawing.Size(99, 44)
        Me.btnUsuarios.TabIndex = 0
        Me.btnUsuarios.Text = "Usuarios"
        Me.btnUsuarios.UseVisualStyleBackColor = False
        '
        'lblCerrarSesion
        '
        Me.lblCerrarSesion.AutoSize = True
        Me.lblCerrarSesion.Font = New System.Drawing.Font("Segoe UI Symbol", 12.0!)
        Me.lblCerrarSesion.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblCerrarSesion.Location = New System.Drawing.Point(1502, 18)
        Me.lblCerrarSesion.Name = "lblCerrarSesion"
        Me.lblCerrarSesion.Size = New System.Drawing.Size(104, 21)
        Me.lblCerrarSesion.TabIndex = 1
        Me.lblCerrarSesion.Text = "Cerrar Sesion"
        '
        'FrmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkCyan
        Me.ClientSize = New System.Drawing.Size(1681, 677)
        Me.Controls.Add(Me.lblCerrarSesion)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FrmDashboard"
        Me.Text = "Menu"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnTratamientos As Button
    Friend WithEvents btnConsultas As Button
    Friend WithEvents btnEspecialidades As Button
    Friend WithEvents btnDoctores As Button
    Friend WithEvents btnPersonas As Button
    Friend WithEvents btnUsuarios As Button
    Friend WithEvents pnlControlador As Panel
    Friend WithEvents btnDocEsp As Button
    Friend WithEvents btnConsultaTratamiento As Button
    Friend WithEvents lblCerrarSesion As Label
End Class
