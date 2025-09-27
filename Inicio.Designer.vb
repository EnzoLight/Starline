<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Inicio
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Inicio))
        Me.attendance_label = New System.Windows.Forms.Label()
        Me.btn_preferencial = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btn_padrao = New System.Windows.Forms.Button()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'attendance_label
        '
        Me.attendance_label.AutoSize = True
        Me.attendance_label.BackColor = System.Drawing.Color.Transparent
        Me.attendance_label.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.attendance_label.ForeColor = System.Drawing.Color.AliceBlue
        Me.attendance_label.Location = New System.Drawing.Point(51, 36)
        Me.attendance_label.Name = "attendance_label"
        Me.attendance_label.Size = New System.Drawing.Size(568, 45)
        Me.attendance_label.TabIndex = 0
        Me.attendance_label.Text = "ESCOLHA O TIPO DE ATENDIMENTO"
        '
        'btn_preferencial
        '
        Me.btn_preferencial.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_preferencial.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_preferencial.Location = New System.Drawing.Point(187, 257)
        Me.btn_preferencial.Name = "btn_preferencial"
        Me.btn_preferencial.Size = New System.Drawing.Size(299, 86)
        Me.btn_preferencial.TabIndex = 1
        Me.btn_preferencial.Text = "PREFERENCIAL"
        Me.btn_preferencial.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.btn_padrao)
        Me.Panel1.Controls.Add(Me.attendance_label)
        Me.Panel1.Controls.Add(Me.btn_preferencial)
        Me.Panel1.Location = New System.Drawing.Point(136, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(664, 406)
        Me.Panel1.TabIndex = 2
        '
        'btn_padrao
        '
        Me.btn_padrao.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_padrao.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_padrao.Location = New System.Drawing.Point(187, 142)
        Me.btn_padrao.Name = "btn_padrao"
        Me.btn_padrao.Size = New System.Drawing.Size(299, 86)
        Me.btn_padrao.TabIndex = 2
        Me.btn_padrao.Text = "COMUM"
        Me.btn_padrao.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 35)
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'Inicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(980, 604)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Inicio"
        Me.Text = "Inicio"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents attendance_label As Label
    Friend WithEvents btn_preferencial As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_padrao As Button
    Friend WithEvents PageSetupDialog1 As PageSetupDialog
    Friend WithEvents PictureBox1 As PictureBox
End Class
