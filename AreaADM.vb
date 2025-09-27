Public Class AreaADM


    Private Sub AreaADM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: esta linha de código carrega dados na tabela 'StarlineDataSet.USUARIOS'. Você pode movê-la ou removê-la conforme necessário.
        Me.USUARIOSTableAdapter.Fill(Me.StarlineDataSet.USUARIOS)
        cmb_funcao.Items.Clear()
        cmb_funcao.Items.Add("ATENDENTE")
        cmb_funcao.Items.Add("ADM")
        PictureBox1.Cursor = Cursors.Hand
        btn_adicionarColaborador.Cursor = Cursors.Hand
        btn_excluirColaborador.Cursor = Cursors.Hand
    End Sub

    Private Sub btn_adicionarColaborador_Click(sender As Object, e As EventArgs) Handles btn_adicionarColaborador.Click
        Dim nome As String = txt_nome.Text
        Dim senha As String = txt_senha.Text
        Dim funcao As String = ""
        If cmb_funcao.SelectedItem IsNot Nothing Then
            funcao = cmb_funcao.SelectedItem.ToString()
        End If

        If String.IsNullOrWhiteSpace(nome) OrElse String.IsNullOrWhiteSpace(senha) OrElse String.IsNullOrWhiteSpace(funcao) Then
            MsgBox("Preencha todos os campos!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        Try
            InserirColaborador(nome, senha, funcao)

            txt_nome.Text = ""
            txt_senha.Text = ""
            cmb_funcao.SelectedIndex = -1

            txt_nome.Focus()
            Me.USUARIOSTableAdapter.Fill(Me.StarlineDataSet.USUARIOS)
        Catch ex As Exception
            MsgBox("Erro ao adicionar colaborador: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub users_grid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles users_grid.CellContentClick

    End Sub

    Private Sub btn_excluirColaborador_Click(sender As Object, e As EventArgs) Handles btn_excluirColaborador.Click
        If users_grid.SelectedRows.Count = 0 Then
            MsgBox("Selecione um colaborador para excluir.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        For Each col As DataGridViewColumn In users_grid.Columns
            Debug.Print(col.Name)
        Next

        Dim id As Integer = Convert.ToInt32(users_grid.SelectedRows(0).Cells("IDDataGridViewTextBoxColumn").Value)
        ExcluirColaborador(id)

        ' Atualiza o grid após exclusão
        Me.USUARIOSTableAdapter.Fill(Me.StarlineDataSet.USUARIOS)
    End Sub

    Private Sub users_grid_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles users_grid.CellEndEdit
        Try
            ' Obtém a linha editada
            Dim row As DataGridViewRow = users_grid.Rows(e.RowIndex)

            ' Recupera os valores editados
            Dim id As Integer = Convert.ToInt32(row.Cells("IDDataGridViewTextBoxColumn").Value)
            Dim nome As String = row.Cells("NOMEDataGridViewTextBoxColumn").Value.ToString()
            Dim senha As String = row.Cells("SENHADataGridViewTextBoxColumn").Value.ToString()
            Dim funcao As String = row.Cells("FUNCAODataGridViewTextBoxColumn").Value.ToString()

            ' Atualiza no banco
            AtualizarColaborador(id, nome, senha, funcao)

            ' Atualiza o grid
            Me.USUARIOSTableAdapter.Fill(Me.StarlineDataSet.USUARIOS)
        Catch ex As Exception
            MsgBox("Erro ao editar colaborador: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        LoginADM.Show()
        Me.Hide()
    End Sub
End Class