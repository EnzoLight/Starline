<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Tela_chamada
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Tela_chamada))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.aviso_padrao = New System.Windows.Forms.TextBox()
        Me.Guiche4 = New System.Windows.Forms.Label()
        Me.Guiche3 = New System.Windows.Forms.Label()
        Me.Guiche2 = New System.Windows.Forms.Label()
        Me.Senha3 = New System.Windows.Forms.Label()
        Me.Senha4 = New System.Windows.Forms.Label()
        Me.Senha5 = New System.Windows.Forms.Label()
        Me.Guiche5 = New System.Windows.Forms.Label()
        Me.Senha2 = New System.Windows.Forms.Label()
        Me.senha_panel = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.senha_principal = New System.Windows.Forms.Label()
        Me.guiche_principal = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.comeco_label = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2.SuspendLayout()
        Me.senha_panel.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel2.Controls.Add(Me.aviso_padrao)
        Me.Panel2.Location = New System.Drawing.Point(14, 282)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(519, 196)
        Me.Panel2.TabIndex = 7
        '
        'aviso_padrao
        '
        Me.aviso_padrao.BackColor = System.Drawing.Color.RoyalBlue
        Me.aviso_padrao.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.aviso_padrao.Font = New System.Drawing.Font("Microsoft YaHei", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.aviso_padrao.ForeColor = System.Drawing.Color.AliceBlue
        Me.aviso_padrao.Location = New System.Drawing.Point(17, 18)
        Me.aviso_padrao.Multiline = True
        Me.aviso_padrao.Name = "aviso_padrao"
        Me.aviso_padrao.Size = New System.Drawing.Size(484, 161)
        Me.aviso_padrao.TabIndex = 0
        Me.aviso_padrao.Text = "Por favor, mantenha seus documentos em mãos e aguarde ser chamado pela sua senha." &
    " " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "OBRIGADO, SEU BROXA!!!"
        Me.aviso_padrao.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Guiche4
        '
        Me.Guiche4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guiche4.AutoSize = True
        Me.Guiche4.BackColor = System.Drawing.Color.Transparent
        Me.Guiche4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guiche4.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Guiche4.Location = New System.Drawing.Point(80, 57)
        Me.Guiche4.Name = "Guiche4"
        Me.Guiche4.Size = New System.Drawing.Size(105, 25)
        Me.Guiche4.TabIndex = 10
        Me.Guiche4.Text = "GUICHE:"
        '
        'Guiche3
        '
        Me.Guiche3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guiche3.AutoSize = True
        Me.Guiche3.BackColor = System.Drawing.Color.Transparent
        Me.Guiche3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guiche3.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Guiche3.Location = New System.Drawing.Point(80, 63)
        Me.Guiche3.Name = "Guiche3"
        Me.Guiche3.Size = New System.Drawing.Size(105, 25)
        Me.Guiche3.TabIndex = 9
        Me.Guiche3.Text = "GUICHE:"
        '
        'Guiche2
        '
        Me.Guiche2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guiche2.AutoSize = True
        Me.Guiche2.BackColor = System.Drawing.Color.Transparent
        Me.Guiche2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guiche2.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Guiche2.Location = New System.Drawing.Point(80, 58)
        Me.Guiche2.Name = "Guiche2"
        Me.Guiche2.Size = New System.Drawing.Size(105, 25)
        Me.Guiche2.TabIndex = 8
        Me.Guiche2.Text = "GUICHE:"
        Me.Guiche2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Senha3
        '
        Me.Senha3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Senha3.AutoSize = True
        Me.Senha3.BackColor = System.Drawing.Color.Transparent
        Me.Senha3.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Senha3.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Senha3.Location = New System.Drawing.Point(53, 24)
        Me.Senha3.Name = "Senha3"
        Me.Senha3.Size = New System.Drawing.Size(152, 39)
        Me.Senha3.TabIndex = 2
        Me.Senha3.Text = "SENHA:"
        '
        'Senha4
        '
        Me.Senha4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Senha4.AutoSize = True
        Me.Senha4.BackColor = System.Drawing.Color.Transparent
        Me.Senha4.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Senha4.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Senha4.Location = New System.Drawing.Point(53, 18)
        Me.Senha4.Name = "Senha4"
        Me.Senha4.Size = New System.Drawing.Size(152, 39)
        Me.Senha4.TabIndex = 3
        Me.Senha4.Text = "SENHA:"
        '
        'Senha5
        '
        Me.Senha5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Senha5.AutoSize = True
        Me.Senha5.BackColor = System.Drawing.Color.Transparent
        Me.Senha5.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Senha5.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Senha5.Location = New System.Drawing.Point(53, 19)
        Me.Senha5.Name = "Senha5"
        Me.Senha5.Size = New System.Drawing.Size(152, 39)
        Me.Senha5.TabIndex = 4
        Me.Senha5.Text = "SENHA:"
        '
        'Guiche5
        '
        Me.Guiche5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Guiche5.AutoSize = True
        Me.Guiche5.BackColor = System.Drawing.Color.Transparent
        Me.Guiche5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guiche5.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Guiche5.Location = New System.Drawing.Point(80, 58)
        Me.Guiche5.Name = "Guiche5"
        Me.Guiche5.Size = New System.Drawing.Size(105, 25)
        Me.Guiche5.TabIndex = 11
        Me.Guiche5.Text = "GUICHE:"
        '
        'Senha2
        '
        Me.Senha2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Senha2.AutoSize = True
        Me.Senha2.BackColor = System.Drawing.Color.Transparent
        Me.Senha2.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Senha2.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Senha2.Location = New System.Drawing.Point(53, 19)
        Me.Senha2.Name = "Senha2"
        Me.Senha2.Size = New System.Drawing.Size(152, 39)
        Me.Senha2.TabIndex = 6
        Me.Senha2.Text = "SENHA:"
        '
        'senha_panel
        '
        Me.senha_panel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.senha_panel.BackColor = System.Drawing.Color.RoyalBlue
        Me.senha_panel.Controls.Add(Me.Label1)
        Me.senha_panel.Controls.Add(Me.senha_principal)
        Me.senha_panel.Controls.Add(Me.guiche_principal)
        Me.senha_panel.Location = New System.Drawing.Point(14, 22)
        Me.senha_panel.Name = "senha_panel"
        Me.senha_panel.Size = New System.Drawing.Size(519, 220)
        Me.senha_panel.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label1.Location = New System.Drawing.Point(205, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 25)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "SENHA"
        '
        'senha_principal
        '
        Me.senha_principal.AutoSize = True
        Me.senha_principal.BackColor = System.Drawing.Color.Transparent
        Me.senha_principal.Font = New System.Drawing.Font("Microsoft Sans Serif", 54.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.senha_principal.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.senha_principal.Location = New System.Drawing.Point(106, 51)
        Me.senha_principal.Name = "senha_principal"
        Me.senha_principal.Size = New System.Drawing.Size(293, 83)
        Me.senha_principal.TabIndex = 5
        Me.senha_principal.Text = "SENHA"
        '
        'guiche_principal
        '
        Me.guiche_principal.AutoSize = True
        Me.guiche_principal.BackColor = System.Drawing.Color.Transparent
        Me.guiche_principal.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.guiche_principal.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.guiche_principal.Location = New System.Drawing.Point(202, 144)
        Me.guiche_principal.Name = "guiche_principal"
        Me.guiche_principal.Size = New System.Drawing.Size(98, 25)
        Me.guiche_principal.TabIndex = 7
        Me.guiche_principal.Text = "GUICHE"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel1)
        Me.Panel3.Controls.Add(Me.senha_panel)
        Me.Panel3.Controls.Add(Me.Panel2)
        Me.Panel3.Location = New System.Drawing.Point(23, 74)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1011, 496)
        Me.Panel3.TabIndex = 8
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.Panel8)
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Location = New System.Drawing.Point(606, 22)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(356, 456)
        Me.Panel1.TabIndex = 8
        '
        'Panel8
        '
        Me.Panel8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel8.BackColor = System.Drawing.Color.AliceBlue
        Me.Panel8.Controls.Add(Me.Senha5)
        Me.Panel8.Controls.Add(Me.Guiche5)
        Me.Panel8.Location = New System.Drawing.Point(52, 338)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(257, 101)
        Me.Panel8.TabIndex = 15
        '
        'Panel7
        '
        Me.Panel7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel7.BackColor = System.Drawing.Color.AliceBlue
        Me.Panel7.Controls.Add(Me.Senha4)
        Me.Panel7.Controls.Add(Me.Guiche4)
        Me.Panel7.Location = New System.Drawing.Point(52, 231)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(257, 101)
        Me.Panel7.TabIndex = 14
        '
        'Panel6
        '
        Me.Panel6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel6.BackColor = System.Drawing.Color.AliceBlue
        Me.Panel6.Controls.Add(Me.Senha3)
        Me.Panel6.Controls.Add(Me.Guiche3)
        Me.Panel6.Location = New System.Drawing.Point(52, 124)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(257, 101)
        Me.Panel6.TabIndex = 13
        '
        'Panel5
        '
        Me.Panel5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel5.BackColor = System.Drawing.Color.AliceBlue
        Me.Panel5.Controls.Add(Me.Senha2)
        Me.Panel5.Controls.Add(Me.Guiche2)
        Me.Panel5.Location = New System.Drawing.Point(52, 17)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(257, 101)
        Me.Panel5.TabIndex = 12
        '
        'comeco_label
        '
        Me.comeco_label.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.comeco_label.AutoSize = True
        Me.comeco_label.BackColor = System.Drawing.Color.Transparent
        Me.comeco_label.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comeco_label.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.comeco_label.Location = New System.Drawing.Point(223, 0)
        Me.comeco_label.Name = "comeco_label"
        Me.comeco_label.Size = New System.Drawing.Size(576, 45)
        Me.comeco_label.TabIndex = 9
        Me.comeco_label.Text = "BEM VINDO AO HOSPITAL STARLINE"
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel4.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel4.Controls.Add(Me.PictureBox1)
        Me.Panel4.Controls.Add(Me.comeco_label)
        Me.Panel4.Location = New System.Drawing.Point(0, 1)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1034, 53)
        Me.Panel4.TabIndex = 10
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 10)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 35)
        Me.PictureBox1.TabIndex = 10
        Me.PictureBox1.TabStop = False
        '
        'Tela_chamada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(1035, 591)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Tela_chamada"
        Me.Text = "Tela de chamada"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.senha_panel.ResumeLayout(False)
        Me.senha_panel.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents aviso_padrao As TextBox
    Friend WithEvents Senha2 As Label
    Friend WithEvents Guiche4 As Label
    Friend WithEvents Guiche3 As Label
    Friend WithEvents Guiche2 As Label
    Friend WithEvents Senha3 As Label
    Friend WithEvents Senha4 As Label
    Friend WithEvents Senha5 As Label
    Friend WithEvents Guiche5 As Label
    Friend WithEvents senha_panel As Panel
    Friend WithEvents senha_principal As Label
    Friend WithEvents guiche_principal As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents comeco_label As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel6 As Panel
End Class
