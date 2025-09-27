Public Class ChamarPaciente
    Public Property GuicheAtual As Integer

    Private Sub ChamarPaciente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        guiche_label.Text = guiche_label.Text & GuicheAtual
        PictureBox1.Cursor = Cursors.Hand
        btn_chamarSenha.Cursor = Cursors.Hand

    End Sub

    Private Sub btn_chamarSenha_Click(sender As Object, e As EventArgs) Handles btn_chamarSenha.Click
        Dim senhaPreferencial As String = ""
        Dim senhaComum As String = ""

        ' Buscar próxima senha preferencial
        senhaPreferencial = BuscarProximaSenha("P")
        ' Buscar próxima senha comum
        senhaComum = BuscarProximaSenha("N")

        ' Buscar contador preferencial do banco
        Dim contadorPreferencial As Integer = ObterContadorPreferencial()

        If senhaPreferencial <> "" AndAlso (contadorPreferencial < 2 OrElse senhaComum = "") Then
            ' Chama senha preferencial
            senha_label.Text = "Senha Preferencial: " & senhaPreferencial
            ChamarSenha(senhaPreferencial)
            AtualizarSenha(senhaPreferencial, GuicheAtual)
            AtualizarContadorPreferencial(contadorPreferencial + 1)
        ElseIf senhaComum <> "" Then
            ' Chama senha comum
            senha_label.Text = "Senha Comum: " & senhaComum
            ChamarSenha(senhaComum)
            AtualizarSenha(senhaComum, GuicheAtual)
            AtualizarContadorPreferencial(0)
        Else
            MessageBox.Show("Não há senhas disponíveis.")
        End If
    End Sub

    'Dim Guiche = Integer.Parse(GuicheAtual)
    Private Sub ChamarPaciente_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Fechar_guiche(GuicheAtual)
        Application.Exit()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        LoginGuiche.Show()
        Fechar_guiche(GuicheAtual)
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        CadPaciente.Show()
        Me.Hide()
    End Sub
End Class