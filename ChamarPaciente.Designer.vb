<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChamarPaciente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChamarPaciente))
        Me.btn_chamarSenha = New System.Windows.Forms.Button()
        Me.guiche_label = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.senha_label = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_chamarSenha
        '
        Me.btn_chamarSenha.BackColor = System.Drawing.Color.White
        Me.btn_chamarSenha.Font = New System.Drawing.Font("Segoe UI Semibold", 18.25!, System.Drawing.FontStyle.Bold)
        Me.btn_chamarSenha.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btn_chamarSenha.Location = New System.Drawing.Point(146, 155)
        Me.btn_chamarSenha.Name = "btn_chamarSenha"
        Me.btn_chamarSenha.Size = New System.Drawing.Size(335, 102)
        Me.btn_chamarSenha.TabIndex = 17
        Me.btn_chamarSenha.Text = "CHAMAR SENHA"
        Me.btn_chamarSenha.UseVisualStyleBackColor = False
        '
        'guiche_label
        '
        Me.guiche_label.AutoSize = True
        Me.guiche_label.BackColor = System.Drawing.Color.Transparent
        Me.guiche_label.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.guiche_label.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.guiche_label.Location = New System.Drawing.Point(250, 8)
        Me.guiche_label.Name = "guiche_label"
        Me.guiche_label.Size = New System.Drawing.Size(147, 45)
        Me.guiche_label.TabIndex = 9
        Me.guiche_label.Text = "GUICHE "
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel4.Controls.Add(Me.PictureBox1)
        Me.Panel4.Controls.Add(Me.guiche_label)
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(627, 53)
        Me.Panel4.TabIndex = 19
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 10)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 35)
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.senha_label)
        Me.Panel1.Location = New System.Drawing.Point(0, 399)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(627, 53)
        Me.Panel1.TabIndex = 20
        '
        'senha_label
        '
        Me.senha_label.AutoSize = True
        Me.senha_label.BackColor = System.Drawing.Color.Transparent
        Me.senha_label.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.senha_label.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.senha_label.Location = New System.Drawing.Point(3, 0)
        Me.senha_label.Name = "senha_label"
        Me.senha_label.Size = New System.Drawing.Size(306, 45)
        Me.senha_label.TabIndex = 10
        Me.senha_label.Text = "SENHA CHAMADA"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Button1.Location = New System.Drawing.Point(230, 263)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(167, 65)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "CADASTRAR PACIENTE"
        Me.Button1.UseVisualStyleBackColor = False
        Me.Button1.Visible = False
        '
        'ChamarPaciente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(626, 450)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.btn_chamarSenha)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ChamarPaciente"
        Me.Text = "ChamarPaciente"
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_chamarSenha As Button
    Friend WithEvents guiche_label As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents senha_label As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
End Class
