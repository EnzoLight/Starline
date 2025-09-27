Public Class CadPaciente

    Private Async Sub cep_txt_LostFocus(sender As Object, e As EventArgs) Handles cep_txt.LostFocus
        Try
            ' Chama a função do módulo passando o valor do TextBox
            Dim dados = Await ModuloCEP.BuscarCEPAsync(cep_txt.Text)

            If dados.ContainsKey("erro") Then
                MsgBox("CEP não encontrado!", MsgBoxStyle.Critical, MsgBoxStyle.OkOnly)
                Exit Sub
            End If

            ' Preenche os outros campos
            rua_txt.Text = dados("logradouro").ToString()
            bairro_txt.Text = dados("bairro").ToString()
            cidade_txt.Text = dados("localidade").ToString()
            UF_txt.Text = dados("uf").ToString()

        Catch ex As Exception
        End Try
    End Sub

    Private Sub btn_enviarTriagem_Click(sender As Object, e As EventArgs) Handles btn_enviarTriagem.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        ChamarPaciente.Show()
        Me.Hide()
    End Sub
End Class