<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDoctoresCRUD
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTipoSangre = New System.Windows.Forms.TextBox()
        Me.txtContactoE = New System.Windows.Forms.TextBox()
        Me.txtFechaN = New System.Windows.Forms.TextBox()
        Me.txtSexo = New System.Windows.Forms.TextBox()
        Me.txtCorreo = New System.Windows.Forms.TextBox()
        Me.txtEdad = New System.Windows.Forms.TextBox()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.dgvDoctores = New System.Windows.Forms.DataGridView()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.txtApellidos = New System.Windows.Forms.TextBox()
        Me.txtIdentificacion = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.cbEspecialidades = New System.Windows.Forms.ComboBox()
        Me.cmbUsuario = New System.Windows.Forms.ComboBox()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.dgvDoctores, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label9.Location = New System.Drawing.Point(573, 126)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 21)
        Me.Label9.TabIndex = 75
        Me.Label9.Text = "Usuario"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label10.Location = New System.Drawing.Point(573, 93)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(178, 21)
        Me.Label10.TabIndex = 74
        Me.Label10.Text = "Contacto de Emergencia"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label11.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label11.Location = New System.Drawing.Point(573, 56)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(114, 21)
        Me.Label11.TabIndex = 73
        Me.Label11.Text = "Tipo de Sangre"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label12.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label12.Location = New System.Drawing.Point(573, 13)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(155, 21)
        Me.Label12.TabIndex = 72
        Me.Label12.Text = "Fecha de Nacimiento"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label5.Location = New System.Drawing.Point(309, 128)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 21)
        Me.Label5.TabIndex = 71
        Me.Label5.Text = "Sexo"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label6.Location = New System.Drawing.Point(309, 93)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(44, 21)
        Me.Label6.TabIndex = 70
        Me.Label6.Text = "Edad"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label7.Location = New System.Drawing.Point(309, 56)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 21)
        Me.Label7.TabIndex = 69
        Me.Label7.Text = "Correo"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label8.Location = New System.Drawing.Point(309, 13)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 21)
        Me.Label8.TabIndex = 68
        Me.Label8.Text = "Telefono"
        '
        'txtTipoSangre
        '
        Me.txtTipoSangre.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtTipoSangre.Location = New System.Drawing.Point(757, 48)
        Me.txtTipoSangre.Name = "txtTipoSangre"
        Me.txtTipoSangre.Size = New System.Drawing.Size(132, 29)
        Me.txtTipoSangre.TabIndex = 67
        '
        'txtContactoE
        '
        Me.txtContactoE.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtContactoE.Location = New System.Drawing.Point(757, 88)
        Me.txtContactoE.Name = "txtContactoE"
        Me.txtContactoE.Size = New System.Drawing.Size(132, 29)
        Me.txtContactoE.TabIndex = 66
        '
        'txtFechaN
        '
        Me.txtFechaN.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtFechaN.Location = New System.Drawing.Point(757, 7)
        Me.txtFechaN.Name = "txtFechaN"
        Me.txtFechaN.Size = New System.Drawing.Size(132, 29)
        Me.txtFechaN.TabIndex = 65
        '
        'txtSexo
        '
        Me.txtSexo.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSexo.Location = New System.Drawing.Point(435, 118)
        Me.txtSexo.Name = "txtSexo"
        Me.txtSexo.Size = New System.Drawing.Size(132, 29)
        Me.txtSexo.TabIndex = 64
        '
        'txtCorreo
        '
        Me.txtCorreo.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtCorreo.Location = New System.Drawing.Point(435, 48)
        Me.txtCorreo.Name = "txtCorreo"
        Me.txtCorreo.Size = New System.Drawing.Size(132, 29)
        Me.txtCorreo.TabIndex = 63
        '
        'txtEdad
        '
        Me.txtEdad.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtEdad.Location = New System.Drawing.Point(435, 83)
        Me.txtEdad.Name = "txtEdad"
        Me.txtEdad.Size = New System.Drawing.Size(132, 29)
        Me.txtEdad.TabIndex = 62
        '
        'txtTelefono
        '
        Me.txtTelefono.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtTelefono.Location = New System.Drawing.Point(435, 13)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(132, 29)
        Me.txtTelefono.TabIndex = 61
        '
        'txtDireccion
        '
        Me.txtDireccion.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtDireccion.Location = New System.Drawing.Point(158, 118)
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(132, 29)
        Me.txtDireccion.TabIndex = 60
        '
        'dgvDoctores
        '
        Me.dgvDoctores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDoctores.GridColor = System.Drawing.Color.Black
        Me.dgvDoctores.Location = New System.Drawing.Point(16, 196)
        Me.dgvDoctores.Name = "dgvDoctores"
        Me.dgvDoctores.Size = New System.Drawing.Size(1193, 114)
        Me.dgvDoctores.TabIndex = 59
        '
        'btnEliminar
        '
        Me.btnEliminar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnEliminar.Location = New System.Drawing.Point(907, 96)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(93, 39)
        Me.btnEliminar.TabIndex = 58
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnLimpiar.Location = New System.Drawing.Point(907, 143)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(93, 37)
        Me.btnLimpiar.TabIndex = 57
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'btnGuardar
        '
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnGuardar.Location = New System.Drawing.Point(907, 2)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(93, 42)
        Me.btnGuardar.TabIndex = 56
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'btnActualizar
        '
        Me.btnActualizar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnActualizar.Location = New System.Drawing.Point(907, 48)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(93, 42)
        Me.btnActualizar.TabIndex = 55
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label4.Location = New System.Drawing.Point(12, 128)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 21)
        Me.Label4.TabIndex = 54
        Me.Label4.Text = "Direccion"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label3.Location = New System.Drawing.Point(12, 96)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 21)
        Me.Label3.TabIndex = 53
        Me.Label3.Text = "Apellidos"
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.label2.Location = New System.Drawing.Point(12, 56)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(140, 21)
        Me.label2.TabIndex = 52
        Me.label2.Text = "Nombre Completo"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(12, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 21)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "Identificacion"
        '
        'txtId
        '
        Me.txtId.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtId.Location = New System.Drawing.Point(979, 148)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(21, 29)
        Me.txtId.TabIndex = 50
        '
        'txtNombre
        '
        Me.txtNombre.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtNombre.Location = New System.Drawing.Point(158, 48)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(132, 29)
        Me.txtNombre.TabIndex = 49
        '
        'txtApellidos
        '
        Me.txtApellidos.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtApellidos.Location = New System.Drawing.Point(158, 83)
        Me.txtApellidos.Name = "txtApellidos"
        Me.txtApellidos.Size = New System.Drawing.Size(132, 29)
        Me.txtApellidos.TabIndex = 48
        '
        'txtIdentificacion
        '
        Me.txtIdentificacion.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtIdentificacion.Location = New System.Drawing.Point(158, 13)
        Me.txtIdentificacion.Name = "txtIdentificacion"
        Me.txtIdentificacion.Size = New System.Drawing.Size(132, 29)
        Me.txtIdentificacion.TabIndex = 47
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.Label13.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label13.Location = New System.Drawing.Point(573, 161)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(95, 21)
        Me.Label13.TabIndex = 77
        Me.Label13.Text = "Especialidad"
        '
        'cbEspecialidades
        '
        Me.cbEspecialidades.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.cbEspecialidades.FormattingEnabled = True
        Me.cbEspecialidades.Location = New System.Drawing.Point(757, 161)
        Me.cbEspecialidades.Name = "cbEspecialidades"
        Me.cbEspecialidades.Size = New System.Drawing.Size(132, 29)
        Me.cbEspecialidades.TabIndex = 78
        '
        'cmbUsuario
        '
        Me.cmbUsuario.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.cmbUsuario.FormattingEnabled = True
        Me.cmbUsuario.Location = New System.Drawing.Point(757, 123)
        Me.cmbUsuario.Name = "cmbUsuario"
        Me.cmbUsuario.Size = New System.Drawing.Size(121, 29)
        Me.cmbUsuario.TabIndex = 79
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'FormDoctoresCRUD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkCyan
        Me.ClientSize = New System.Drawing.Size(1249, 397)
        Me.Controls.Add(Me.cmbUsuario)
        Me.Controls.Add(Me.cbEspecialidades)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtTipoSangre)
        Me.Controls.Add(Me.txtContactoE)
        Me.Controls.Add(Me.txtFechaN)
        Me.Controls.Add(Me.txtSexo)
        Me.Controls.Add(Me.txtCorreo)
        Me.Controls.Add(Me.txtEdad)
        Me.Controls.Add(Me.txtTelefono)
        Me.Controls.Add(Me.txtDireccion)
        Me.Controls.Add(Me.dgvDoctores)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.btnActualizar)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.txtApellidos)
        Me.Controls.Add(Me.txtIdentificacion)
        Me.Name = "FormDoctoresCRUD"
        Me.Text = "Doctores"
        CType(Me.dgvDoctores, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtTipoSangre As TextBox
    Friend WithEvents txtContactoE As TextBox
    Friend WithEvents txtFechaN As TextBox
    Friend WithEvents txtSexo As TextBox
    Friend WithEvents txtCorreo As TextBox
    Friend WithEvents txtEdad As TextBox
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents dgvDoctores As DataGridView
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnActualizar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtApellidos As TextBox
    Friend WithEvents txtIdentificacion As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents cbEspecialidades As ComboBox
    Friend WithEvents cmbUsuario As ComboBox
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
