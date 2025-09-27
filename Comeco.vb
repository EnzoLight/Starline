Public Class Comeco
    Public Property GuicheAtual As String
    Private Sub LogarNoGuichêToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub attendance_label_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Comeco_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Conecta_banco()
        'Dim guiche As Integer = 4
        'Fechar_guiche(guiche)
        comeco_label.Text = "BEM VINDO AO STARLINE" & vbCrLf & "SELECIONE UMA OPÇÃO NO MENU"
        comeco_label.TextAlign = ContentAlignment.MiddleCenter
        MenuStrip1.Cursor = Cursors.Hand
        ' Centraliza a label no meio do formulário
        comeco_label.AutoSize = False
        comeco_label.Width = 400 ' Defina a largura desejada
        comeco_label.Height = 100 ' Defina a altura desejada
        comeco_label.Left = (Me.ClientSize.Width - comeco_label.Width) \ 2
        comeco_label.Top = (Me.ClientSize.Height - comeco_label.Height) \ 2
    End Sub



    Private Sub IrParaOAtendimentoToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles IrParaOAtendimentoToolStripMenuItem1.Click
        Inicio.Show()
        Me.Hide()
    End Sub

    Private Sub IrParaOGuichêToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IrParaOGuichêToolStripMenuItem.Click
        LoginAtendente.Show()
        Me.Hide()
    End Sub

    Private Sub IrParaTelaDeAtendimentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IrParaTelaDeAtendimentoToolStripMenuItem.Click
        Tela_chamada.Show()
        Me.Hide()
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub IrParaAdministraçãoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IrParaAdministraçãoToolStripMenuItem.Click
        LoginADM.Show()
        Me.Hide()
    End Sub

    Private Sub IrParaOAtendimentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IrParaOAtendimentoToolStripMenuItem.Click

    End Sub
End Class