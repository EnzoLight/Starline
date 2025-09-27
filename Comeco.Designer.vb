<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Comeco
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Comeco))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.IrParaOAtendimentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IrParaOAtendimentoToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.IrParaOGuichêToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IrParaTelaDeAtendimentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IrParaAdministraçãoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SairToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.comeco_label = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.IrParaOAtendimentoToolStripMenuItem, Me.SairToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'IrParaOAtendimentoToolStripMenuItem
        '
        Me.IrParaOAtendimentoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.IrParaOAtendimentoToolStripMenuItem1, Me.IrParaOGuichêToolStripMenuItem, Me.IrParaTelaDeAtendimentoToolStripMenuItem, Me.IrParaAdministraçãoToolStripMenuItem})
        Me.IrParaOAtendimentoToolStripMenuItem.Name = "IrParaOAtendimentoToolStripMenuItem"
        Me.IrParaOAtendimentoToolStripMenuItem.Size = New System.Drawing.Size(63, 20)
        Me.IrParaOAtendimentoToolStripMenuItem.Text = "Funções"
        '
        'IrParaOAtendimentoToolStripMenuItem1
        '
        Me.IrParaOAtendimentoToolStripMenuItem1.Name = "IrParaOAtendimentoToolStripMenuItem1"
        Me.IrParaOAtendimentoToolStripMenuItem1.Size = New System.Drawing.Size(216, 22)
        Me.IrParaOAtendimentoToolStripMenuItem1.Text = "Ir para o atendimento"
        '
        'IrParaOGuichêToolStripMenuItem
        '
        Me.IrParaOGuichêToolStripMenuItem.Name = "IrParaOGuichêToolStripMenuItem"
        Me.IrParaOGuichêToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.IrParaOGuichêToolStripMenuItem.Text = "Ir para o Guichê"
        '
        'IrParaTelaDeAtendimentoToolStripMenuItem
        '
        Me.IrParaTelaDeAtendimentoToolStripMenuItem.Name = "IrParaTelaDeAtendimentoToolStripMenuItem"
        Me.IrParaTelaDeAtendimentoToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.IrParaTelaDeAtendimentoToolStripMenuItem.Text = "Ir para tela de atendimento"
        '
        'IrParaAdministraçãoToolStripMenuItem
        '
        Me.IrParaAdministraçãoToolStripMenuItem.Name = "IrParaAdministraçãoToolStripMenuItem"
        Me.IrParaAdministraçãoToolStripMenuItem.Size = New System.Drawing.Size(216, 22)
        Me.IrParaAdministraçãoToolStripMenuItem.Text = "Ir para Administração"
        '
        'SairToolStripMenuItem
        '
        Me.SairToolStripMenuItem.Name = "SairToolStripMenuItem"
        Me.SairToolStripMenuItem.Size = New System.Drawing.Size(38, 20)
        Me.SairToolStripMenuItem.Text = "Sair"
        '
        'comeco_label
        '
        Me.comeco_label.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comeco_label.AutoSize = True
        Me.comeco_label.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comeco_label.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.comeco_label.Location = New System.Drawing.Point(299, 199)
        Me.comeco_label.Name = "comeco_label"
        Me.comeco_label.Size = New System.Drawing.Size(167, 45)
        Me.comeco_label.TabIndex = 1
        Me.comeco_label.Text = "STARLINE"
        '
        'Comeco
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.comeco_label)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Comeco"
        Me.Text = "Menu Inicial"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents IrParaOAtendimentoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IrParaOAtendimentoToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents IrParaOGuichêToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IrParaTelaDeAtendimentoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SairToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents comeco_label As Label
    Friend WithEvents IrParaAdministraçãoToolStripMenuItem As ToolStripMenuItem
End Class
