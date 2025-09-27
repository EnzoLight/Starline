Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class LoginADM
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Comeco.Show()
        Me.Hide()
    End Sub

    Private Sub btn_abrirGuiche_Click(sender As Object, e As EventArgs) Handles btn_abrirGuiche.Click
        ' Chama a função ValidaLogin e usa seu valor de retorno diretamente no "If"
        If conexao.ValidaLoginADM(nome_txt.Text, senha_txt.Text) Then
            MessageBox.Show("Login válido!")

            ' Abrir a próxima tela e fechar a atual
            AreaADM.Show()
            Me.Hide()
        Else
            MessageBox.Show("Usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub



    Private isMasked As Boolean = True ' estado inicial: censurado (true = mascarado)

    Private Sub LoginADM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Inicializa estado inicial
        isMasked = True
        senha_txt.UseSystemPasswordChar = True
        PictureBox2.Image = My.Resources.hide   ' imagem olho fechado = mascarado
        PictureBox2.Cursor = Cursors.Hand
        PictureBox1.Cursor = Cursors.Hand
        btn_abrirGuiche.Cursor = Cursors.Hand
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        ' Alterna o estado
        isMasked = Not isMasked

        ' Aplica máscara na TextBox
        senha_txt.UseSystemPasswordChar = isMasked

        ' Troca a imagem conforme estado
        If isMasked Then
            PictureBox2.Image = My.Resources.hide
        Else
            PictureBox2.Image = My.Resources.view
        End If
    End Sub
    'Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    If PictureBox2.Image Is My.Resources.view Then
    '        PictureBox2.Image = My.Resources.hide
    '    Else
    '        PictureBox2.Image = My.Resources.view
    '    End If
    'End Sub

End Class