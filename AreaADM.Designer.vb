<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AreaADM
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AreaADM))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txt_nome = New System.Windows.Forms.TextBox()
        Me.cmb_funcao = New System.Windows.Forms.ComboBox()
        Me.txt_senha = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.btn_adicionarColaborador = New System.Windows.Forms.Button()
        Me.btn_excluirColaborador = New System.Windows.Forms.Button()
        Me.users_grid = New System.Windows.Forms.DataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NOMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SENHADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FUNCAODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.USUARIOSBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StarlineDataSet = New StarLine.StarlineDataSet()
        Me.StarlineDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.USUARIOSTableAdapter = New StarLine.StarlineDataSetTableAdapters.USUARIOSTableAdapter()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2.SuspendLayout()
        CType(Me.users_grid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.USUARIOSBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StarlineDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StarlineDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel2.Controls.Add(Me.txt_nome)
        Me.Panel2.Controls.Add(Me.cmb_funcao)
        Me.Panel2.Controls.Add(Me.txt_senha)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Location = New System.Drawing.Point(117, 56)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(534, 207)
        Me.Panel2.TabIndex = 31
        '
        'txt_nome
        '
        Me.txt_nome.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_nome.Location = New System.Drawing.Point(123, 129)
        Me.txt_nome.Name = "txt_nome"
        Me.txt_nome.Size = New System.Drawing.Size(153, 31)
        Me.txt_nome.TabIndex = 20
        '
        'cmb_funcao
        '
        Me.cmb_funcao.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_funcao.FormattingEnabled = True
        Me.cmb_funcao.Location = New System.Drawing.Point(145, 84)
        Me.cmb_funcao.Name = "cmb_funcao"
        Me.cmb_funcao.Size = New System.Drawing.Size(334, 33)
        Me.cmb_funcao.TabIndex = 29
        '
        'txt_senha
        '
        Me.txt_senha.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_senha.Location = New System.Drawing.Point(360, 129)
        Me.txt_senha.Name = "txt_senha"
        Me.txt_senha.Size = New System.Drawing.Size(119, 31)
        Me.txt_senha.TabIndex = 28
        Me.txt_senha.UseSystemPasswordChar = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label7.Location = New System.Drawing.Point(49, 87)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(90, 25)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Função:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label5.Location = New System.Drawing.Point(46, 132)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(74, 25)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Nome:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label13.Location = New System.Drawing.Point(284, 132)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(80, 25)
        Me.Label13.TabIndex = 25
        Me.Label13.Text = "Senha:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.AliceBlue
        Me.Label12.Location = New System.Drawing.Point(123, 31)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(294, 30)
        Me.Label12.TabIndex = 14
        Me.Label12.Text = "GERENCIAR COLABORADOR"
        '
        'btn_adicionarColaborador
        '
        Me.btn_adicionarColaborador.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_adicionarColaborador.BackColor = System.Drawing.Color.White
        Me.btn_adicionarColaborador.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_adicionarColaborador.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btn_adicionarColaborador.Location = New System.Drawing.Point(217, 283)
        Me.btn_adicionarColaborador.Name = "btn_adicionarColaborador"
        Me.btn_adicionarColaborador.Size = New System.Drawing.Size(153, 59)
        Me.btn_adicionarColaborador.TabIndex = 32
        Me.btn_adicionarColaborador.Text = "ADICIONAR"
        Me.btn_adicionarColaborador.UseVisualStyleBackColor = False
        '
        'btn_excluirColaborador
        '
        Me.btn_excluirColaborador.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_excluirColaborador.BackColor = System.Drawing.Color.White
        Me.btn_excluirColaborador.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_excluirColaborador.ForeColor = System.Drawing.Color.RoyalBlue
        Me.btn_excluirColaborador.Location = New System.Drawing.Point(406, 283)
        Me.btn_excluirColaborador.Name = "btn_excluirColaborador"
        Me.btn_excluirColaborador.Size = New System.Drawing.Size(142, 59)
        Me.btn_excluirColaborador.TabIndex = 35
        Me.btn_excluirColaborador.Text = "EXCLUIR"
        Me.btn_excluirColaborador.UseVisualStyleBackColor = False
        '
        'users_grid
        '
        Me.users_grid.AllowUserToOrderColumns = True
        Me.users_grid.AutoGenerateColumns = False
        Me.users_grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.users_grid.BackgroundColor = System.Drawing.SystemColors.Desktop
        Me.users_grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.users_grid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.NOMEDataGridViewTextBoxColumn, Me.SENHADataGridViewTextBoxColumn, Me.FUNCAODataGridViewTextBoxColumn})
        Me.users_grid.DataSource = Me.USUARIOSBindingSource
        Me.users_grid.GridColor = System.Drawing.SystemColors.ActiveCaption
        Me.users_grid.Location = New System.Drawing.Point(117, 373)
        Me.users_grid.Name = "users_grid"
        Me.users_grid.Size = New System.Drawing.Size(534, 165)
        Me.users_grid.TabIndex = 36
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'NOMEDataGridViewTextBoxColumn
        '
        Me.NOMEDataGridViewTextBoxColumn.DataPropertyName = "NOME"
        Me.NOMEDataGridViewTextBoxColumn.HeaderText = "NOME"
        Me.NOMEDataGridViewTextBoxColumn.Name = "NOMEDataGridViewTextBoxColumn"
        '
        'SENHADataGridViewTextBoxColumn
        '
        Me.SENHADataGridViewTextBoxColumn.DataPropertyName = "SENHA"
        Me.SENHADataGridViewTextBoxColumn.HeaderText = "SENHA"
        Me.SENHADataGridViewTextBoxColumn.Name = "SENHADataGridViewTextBoxColumn"
        '
        'FUNCAODataGridViewTextBoxColumn
        '
        Me.FUNCAODataGridViewTextBoxColumn.DataPropertyName = "FUNCAO"
        Me.FUNCAODataGridViewTextBoxColumn.HeaderText = "FUNCAO"
        Me.FUNCAODataGridViewTextBoxColumn.Name = "FUNCAODataGridViewTextBoxColumn"
        '
        'USUARIOSBindingSource
        '
        Me.USUARIOSBindingSource.DataMember = "USUARIOS"
        Me.USUARIOSBindingSource.DataSource = Me.StarlineDataSet
        '
        'StarlineDataSet
        '
        Me.StarlineDataSet.DataSetName = "StarlineDataSet"
        Me.StarlineDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'StarlineDataSetBindingSource
        '
        Me.StarlineDataSetBindingSource.DataSource = Me.StarlineDataSet
        Me.StarlineDataSetBindingSource.Position = 0
        '
        'USUARIOSTableAdapter
        '
        Me.USUARIOSTableAdapter.ClearBeforeFill = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 35)
        Me.PictureBox1.TabIndex = 33
        Me.PictureBox1.TabStop = False
        '
        'AreaADM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(777, 571)
        Me.Controls.Add(Me.users_grid)
        Me.Controls.Add(Me.btn_excluirColaborador)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.btn_adicionarColaborador)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AreaADM"
        Me.Text = "AreaADM"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.users_grid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.USUARIOSBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StarlineDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StarlineDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents txt_senha As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txt_nome As TextBox
    Friend WithEvents btn_adicionarColaborador As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cmb_funcao As ComboBox
    Friend WithEvents btn_excluirColaborador As Button
    Friend WithEvents users_grid As DataGridView
    Friend WithEvents StarlineDataSetBindingSource As BindingSource
    Friend WithEvents StarlineDataSet As StarlineDataSet
    Friend WithEvents USUARIOSBindingSource As BindingSource
    Friend WithEvents USUARIOSTableAdapter As StarlineDataSetTableAdapters.USUARIOSTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NOMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SENHADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents FUNCAODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
