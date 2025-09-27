<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CadPaciente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CadPaciente))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.telefone_txt = New System.Windows.Forms.TextBox()
        Me.cpf_txt = New System.Windows.Forms.TextBox()
        Me.sexo_cmb = New System.Windows.Forms.ComboBox()
        Me.idade_txt = New System.Windows.Forms.TextBox()
        Me.nome_txt = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btn_enviarTriagem = New System.Windows.Forms.Button()
        Me.cidade_txt = New System.Windows.Forms.TextBox()
        Me.UF_txt = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.numero_txt = New System.Windows.Forms.TextBox()
        Me.complemento_txt = New System.Windows.Forms.TextBox()
        Me.bairro_txt = New System.Windows.Forms.TextBox()
        Me.rua_txt = New System.Windows.Forms.TextBox()
        Me.cep_txt = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label2.Location = New System.Drawing.Point(49, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Nome:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label3.Location = New System.Drawing.Point(49, 134)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Telefone/Celular:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label4.Location = New System.Drawing.Point(304, 95)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "CPF:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label5.Location = New System.Drawing.Point(30, 61)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(31, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "CEP:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label6.Location = New System.Drawing.Point(30, 93)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Rua;"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label7.Location = New System.Drawing.Point(30, 124)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Bairro:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label8.Location = New System.Drawing.Point(197, 93)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(47, 13)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Número:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label9.Location = New System.Drawing.Point(197, 124)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(74, 13)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "Complemento:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.telefone_txt)
        Me.Panel1.Controls.Add(Me.cpf_txt)
        Me.Panel1.Controls.Add(Me.sexo_cmb)
        Me.Panel1.Controls.Add(Me.idade_txt)
        Me.Panel1.Controls.Add(Me.nome_txt)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(54, 36)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(492, 174)
        Me.Panel1.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label1.Location = New System.Drawing.Point(88, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(306, 30)
        Me.Label1.TabIndex = 30
        Me.Label1.Text = "INFORMAÇÕES DO PACIENTE"
        '
        'telefone_txt
        '
        Me.telefone_txt.Location = New System.Drawing.Point(144, 131)
        Me.telefone_txt.Name = "telefone_txt"
        Me.telefone_txt.Size = New System.Drawing.Size(119, 20)
        Me.telefone_txt.TabIndex = 19
        '
        'cpf_txt
        '
        Me.cpf_txt.Location = New System.Drawing.Point(340, 92)
        Me.cpf_txt.Name = "cpf_txt"
        Me.cpf_txt.Size = New System.Drawing.Size(119, 20)
        Me.cpf_txt.TabIndex = 18
        '
        'sexo_cmb
        '
        Me.sexo_cmb.FormattingEnabled = True
        Me.sexo_cmb.Items.AddRange(New Object() {"MASCULINO", "FEMININO"})
        Me.sexo_cmb.Location = New System.Drawing.Point(186, 91)
        Me.sexo_cmb.Name = "sexo_cmb"
        Me.sexo_cmb.Size = New System.Drawing.Size(103, 21)
        Me.sexo_cmb.TabIndex = 17
        '
        'idade_txt
        '
        Me.idade_txt.Location = New System.Drawing.Point(93, 92)
        Me.idade_txt.Name = "idade_txt"
        Me.idade_txt.Size = New System.Drawing.Size(36, 20)
        Me.idade_txt.TabIndex = 16
        '
        'nome_txt
        '
        Me.nome_txt.Location = New System.Drawing.Point(93, 55)
        Me.nome_txt.Name = "nome_txt"
        Me.nome_txt.Size = New System.Drawing.Size(277, 20)
        Me.nome_txt.TabIndex = 15
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label11.Location = New System.Drawing.Point(146, 95)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(34, 13)
        Me.Label11.TabIndex = 13
        Me.Label11.Text = "Sexo:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label10.Location = New System.Drawing.Point(49, 95)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(37, 13)
        Me.Label10.TabIndex = 12
        Me.Label10.Text = "Idade:"
        '
        'btn_enviarTriagem
        '
        Me.btn_enviarTriagem.BackColor = System.Drawing.Color.White
        Me.btn_enviarTriagem.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_enviarTriagem.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btn_enviarTriagem.Location = New System.Drawing.Point(168, 409)
        Me.btn_enviarTriagem.Name = "btn_enviarTriagem"
        Me.btn_enviarTriagem.Size = New System.Drawing.Size(253, 59)
        Me.btn_enviarTriagem.TabIndex = 29
        Me.btn_enviarTriagem.Text = "ENVIAR DADOS"
        Me.btn_enviarTriagem.UseVisualStyleBackColor = False
        '
        'cidade_txt
        '
        Me.cidade_txt.Location = New System.Drawing.Point(355, 58)
        Me.cidade_txt.Name = "cidade_txt"
        Me.cidade_txt.Size = New System.Drawing.Size(113, 20)
        Me.cidade_txt.TabIndex = 28
        '
        'UF_txt
        '
        Me.UF_txt.Location = New System.Drawing.Point(242, 58)
        Me.UF_txt.Name = "UF_txt"
        Me.UF_txt.Size = New System.Drawing.Size(38, 20)
        Me.UF_txt.TabIndex = 27
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label14.Location = New System.Drawing.Point(197, 61)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(43, 13)
        Me.Label14.TabIndex = 26
        Me.Label14.Text = "Estado:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label13.Location = New System.Drawing.Point(306, 62)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(43, 13)
        Me.Label13.TabIndex = 25
        Me.Label13.Text = "Cidade:"
        '
        'numero_txt
        '
        Me.numero_txt.Location = New System.Drawing.Point(250, 90)
        Me.numero_txt.Name = "numero_txt"
        Me.numero_txt.Size = New System.Drawing.Size(63, 20)
        Me.numero_txt.TabIndex = 24
        '
        'complemento_txt
        '
        Me.complemento_txt.Location = New System.Drawing.Point(277, 121)
        Me.complemento_txt.Name = "complemento_txt"
        Me.complemento_txt.Size = New System.Drawing.Size(82, 20)
        Me.complemento_txt.TabIndex = 23
        '
        'bairro_txt
        '
        Me.bairro_txt.Location = New System.Drawing.Point(67, 121)
        Me.bairro_txt.Name = "bairro_txt"
        Me.bairro_txt.Size = New System.Drawing.Size(119, 20)
        Me.bairro_txt.TabIndex = 22
        '
        'rua_txt
        '
        Me.rua_txt.Location = New System.Drawing.Point(67, 90)
        Me.rua_txt.Name = "rua_txt"
        Me.rua_txt.Size = New System.Drawing.Size(119, 20)
        Me.rua_txt.TabIndex = 21
        '
        'cep_txt
        '
        Me.cep_txt.Location = New System.Drawing.Point(67, 58)
        Me.cep_txt.Name = "cep_txt"
        Me.cep_txt.Size = New System.Drawing.Size(119, 20)
        Me.cep_txt.TabIndex = 20
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label12.Location = New System.Drawing.Point(183, 20)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(121, 30)
        Me.Label12.TabIndex = 14
        Me.Label12.Text = "ENDEREÇO"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel2.Controls.Add(Me.complemento_txt)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.cidade_txt)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.UF_txt)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label14)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.numero_txt)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.cep_txt)
        Me.Panel2.Controls.Add(Me.bairro_txt)
        Me.Panel2.Controls.Add(Me.rua_txt)
        Me.Panel2.Location = New System.Drawing.Point(54, 226)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(492, 174)
        Me.Panel2.TabIndex = 13
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 35)
        Me.PictureBox1.TabIndex = 30
        Me.PictureBox1.TabStop = False
        '
        'CadPaciente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(601, 480)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.btn_enviarTriagem)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CadPaciente"
        Me.Text = "CadPaciente"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents bairro_txt As TextBox
    Friend WithEvents rua_txt As TextBox
    Friend WithEvents cep_txt As TextBox
    Friend WithEvents telefone_txt As TextBox
    Friend WithEvents cpf_txt As TextBox
    Friend WithEvents sexo_cmb As ComboBox
    Friend WithEvents idade_txt As TextBox
    Friend WithEvents nome_txt As TextBox
    Friend WithEvents cidade_txt As TextBox
    Friend WithEvents UF_txt As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents numero_txt As TextBox
    Friend WithEvents complemento_txt As TextBox
    Friend WithEvents btn_enviarTriagem As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox1 As PictureBox
End Class
