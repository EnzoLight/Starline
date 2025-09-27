Public Class LoginGuiche

    'Dim guicheAtual


    Private Sub btn_abrirGuiche_Click(sender As Object, e As EventArgs) Handles btn_abrirGuiche.Click
        Try
            If cmb_Guiche.SelectedItem = Nothing Then
                MsgBox("Selecione um guiche para ser aberto!", MsgBoxStyle.OkOnly)
                Return
            End If

            Dim guicheText = cmb_Guiche.Text
            Dim guicheId = Integer.Parse(guicheText.Replace("GUICHE ", ""))
            Abrir_guiche(guicheId)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LoginGuiche_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        LoginAtendente.Show()
        Me.Hide()
    End Sub
End Class