Public Class Tela_chamada
    Private ultimaChamada As String()() = Nothing
    Private chamadasTimer As New Timer()
    Private Sub Tela_chamada_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CentralizarElementosSenhaPanel()
        AdicionaChamadas()

        ' Configura o Timer
        chamadasTimer.Interval = 5000 ' 5 segundos
        AddHandler chamadasTimer.Tick, AddressOf AtualizaChamadas
        chamadasTimer.Start()
    End Sub

    Private Sub CloseButton_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Private Sub CallTimer_Tick(sender As Object, e As EventArgs)
        ' Lógica para buscar o próximo número chamado do banco de dados
        ' Aqui você pode implementar a lógica para buscar o próximo número chamado do banco de dados.
        ' Por enquanto, vamos apenas simular com um número aleatório.
        Dim random As New Random()
        Dim nextCallNumber As String = "N" & random.Next(1, 100).ToString("D3")
        ' Atualiza o label com o próximo número chamado
        Dim callLabel As Label = CType(Me.Controls("callLabel"), Label)
    End Sub

    Private Sub CentralizarElementosSenhaPanel()
        ' Cria o TableLayoutPanel
        Dim centralPanel As New TableLayoutPanel With {
        .RowCount = senha_panel.Controls.Count,
        .ColumnCount = 1,
        .Dock = DockStyle.Fill
    }

        ' Define altura igual para cada linha
        For i As Integer = 0 To senha_panel.Controls.Count - 1
            centralPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 100 / senha_panel.Controls.Count))
        Next

        ' Move os controles existentes para o TableLayoutPanel
        While senha_panel.Controls.Count > 0
            Dim ctrl = senha_panel.Controls(0)
            senha_panel.Controls.Remove(ctrl)
            ctrl.Dock = DockStyle.Fill
            If TypeOf ctrl Is Label Then
                CType(ctrl, Label).TextAlign = ContentAlignment.MiddleCenter
            End If
            centralPanel.Controls.Add(ctrl, 0, centralPanel.Controls.Count)
        End While

        senha_panel.Controls.Add(centralPanel)
    End Sub

    Private Sub AtualizaChamadas(sender As Object, e As EventArgs)
        AdicionaChamadas()
    End Sub
    Private Sub AdicionaChamadas()
        Dim chamadas As String()() = Retorna_chamada()

        ' Compara com a última chamada
        If ultimaChamada IsNot Nothing AndAlso chamadas.Length = ultimaChamada.Length Then
            Dim igual As Boolean = True
            For i As Integer = 0 To chamadas.Length - 1
                If chamadas(i)(0) <> ultimaChamada(i)(0) OrElse chamadas(i)(1) <> ultimaChamada(i)(1) Then
                    igual = False
                    Exit For
                End If
            Next
            If igual Then
                ' Se os dados são iguais, não atualiza nada
                Return
            End If
        End If

        ' Atualiza os labels
        senha_principal.Text = ""
        guiche_principal.Text = ""
        Senha2.Text = ""
        Guiche2.Text = ""
        Senha3.Text = ""
        Guiche3.Text = ""
        Senha4.Text = ""
        Guiche4.Text = ""
        Senha5.Text = ""
        Guiche5.Text = ""

        For i As Integer = 0 To chamadas.Length - 1
            Dim numero As String = chamadas(i)(0)
            Dim guiche As String = chamadas(i)(1)

            Select Case i
                Case 0
                    senha_principal.Text = numero
                    guiche_principal.Text = "Guiche " & guiche
                    FalarSenha(numero, guiche_principal.Text)
                Case 1
                    Senha2.Text = numero
                    Guiche2.Text = "Guiche " & guiche
                Case 2
                    Senha3.Text = numero
                    Guiche3.Text = "Guiche " & guiche
                Case 3
                    Senha4.Text = numero
                    Guiche4.Text = "Guiche " & guiche
                Case 4
                    Senha5.Text = numero
                    Guiche5.Text = "Guiche " & guiche
            End Select
        Next

        ' Guarda o estado atual para a próxima verificação
        ultimaChamada = chamadas
    End Sub


    Private Sub Tela_chamada_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Comeco.Show()
        Me.Hide()
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CentralizarPanel()
    End Sub

    Private Sub inicio_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        CentralizarPanel()
    End Sub

    Private Sub CentralizarPanel()
        Panel3.Left = (Me.ClientSize.Width - Panel3.Width) \ 2
        Panel3.Top = (Me.ClientSize.Height - Panel3.Height) \ 2
    End Sub

End Class