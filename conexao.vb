Imports System.Data.SqlClient
Imports System.Speech.Synthesis


Module conexao
    Public conn As SqlConnection
    Public sql, diretorio As String
    Public count As Int64
    Public audio As Object
    Public nomeVozOpcional As String
    'Friend WithEvents cmb_Guiche As ComboBox

    ' 🔹 Conexão com o banco Azure SQL
    Sub Conecta_banco()
        Try
            Dim connStr As String = "Server=tcp:starlinex.database.windows.net,1433;" &
                                    "Database=Starline;" &
                                    "User ID=sabicol;" &
                                    "Password=colsabi12@;" &
                                    "Encrypt=True;" &
                                    "TrustServerCertificate=False;" &
                                    "Connection Timeout=30;"

            conn = New SqlConnection(connStr)
            conn.Open()
            MsgBox("Conexão realizada com sucesso", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Starline")

        Catch ex As Exception
            MsgBox("Erro na conexão" & Environment.NewLine & ex.ToString(), MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "SQL SERVER")
        End Try
    End Sub

    ' 🔹 Criar chamada
    Sub Criar_chamada(tipo As String)
        If tipo Is Nothing Then
            Throw New ArgumentNullException(NameOf(tipo))
        End If

        Try
            Dim lastId As Integer = 0

            Dim lastIdQuery As String = "SELECT TOP 1 ID FROM CHAMADAS WHERE TIPO = @tipo ORDER BY ID DESC"
            Using cmd As New SqlCommand(lastIdQuery, conn)
                cmd.Parameters.AddWithValue("@tipo", tipo)
                Dim reader = cmd.ExecuteReader()
                If reader.Read() Then
                    lastId = CInt(reader("ID"))
                End If
                reader.Close()
            End Using

            Dim prefix = If(tipo = "P", "PREF", "PAD")
            Dim newNumber As Integer = lastId + 1
            Dim formatNumber = prefix & newNumber.ToString("D3")

            MsgBox(formatNumber, MsgBoxStyle.Information + MsgBoxStyle.OkOnly)

            Dim sqlInsert As String = "INSERT INTO CHAMADAS (NUMERO, TIPO) VALUES (@numero, @tipo)"
            Using cmd As New SqlCommand(sqlInsert, conn)
                cmd.Parameters.AddWithValue("@numero", formatNumber)
                cmd.Parameters.AddWithValue("@tipo", tipo)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    'MsgBox("Inserção realizada com sucesso! (" & rowsAffected & " registro(s))")
                    MsgBox("Senha registrada com sucesso!", MsgBoxStyle.OkOnly)
                Else
                    MsgBox("Nenhum registro inserido.")
                End If
            End Using

        Catch ex As Exception
            MsgBox(ex.ToString())
        End Try
    End Sub

    Public Property GuicheAtual As Integer

    ' 🔹 Abrir guichê
    Sub Abrir_guiche(id As Integer)
        Try

            Dim sqlUpdate As String = "UPDATE GUICHES SET STATUS = 'A' WHERE id = @id AND STATUS <> 'A'"
            Using cmd As New SqlCommand(sqlUpdate, conn)
                cmd.Parameters.AddWithValue("@id", id)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    'MsgBox("GUICHÊ ABERTO! (" & rowsAffected & " registro(s))", MsgBoxStyle.OkOnly)
                    MsgBox("GUICHÊ ABERTO!", MsgBoxStyle.OkOnly)
                    Dim frmChamarPaciente As New ChamarPaciente()
                    frmChamarPaciente.GuicheAtual = id
                    frmChamarPaciente.Show()
                    LoginGuiche.Hide()

                Else
                    MsgBox("O GUICHÊ SELECIONADO JÁ ESTÁ ABERTO", MsgBoxStyle.OkOnly)

                End If
            End Using

        Catch ex As Exception
            MsgBox("Erro ao abrir guichê: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub
    Function BuscarProximaSenha(tipo As String) As String

        Dim sqlSelect As String = "SELECT TOP 1 NUMERO FROM CHAMADAS WHERE TIPO = @tipo AND STATUS = 'P' ORDER BY ID ASC"
        Using cmd As New SqlCommand(sqlSelect, conn)
            cmd.Parameters.AddWithValue("@tipo", tipo)
            Dim reader = cmd.ExecuteReader()
            If reader.Read() Then
                Dim senha = reader("NUMERO").ToString()
                reader.Close()
                Return senha
            Else
                reader.Close()
                Return ""
            End If
        End Using
    End Function

    ' Em vez de String
    Sub AtualizarSenha(senha As String, guicheID As Integer)
        Dim sqlUpdate As String = "UPDATE CHAMADAS SET STATUS = 'A', DATA_HORA_CHAMADA = GETDATE(), GUICHE_ID = @guiche WHERE NUMERO = @numero"
        Using updateCmd As New SqlCommand(sqlUpdate, conn)
            updateCmd.Parameters.AddWithValue("@numero", senha)
            updateCmd.Parameters.AddWithValue("@guiche", guicheID)
            updateCmd.ExecuteNonQuery()
        End Using
    End Sub


    'Sub AtualizarSenha(senha As String, guicheID As String)
    '    ' Atualiza o status da senha para 'A' (Atendido)
    '    Dim sqlUpdate As String = "UPDATE CHAMADAS SET STATUS = 'A', DATA_HORA_CHAMADA = GETDATE(), GUICHE_ID = @guiche WHERE NUMERO = @numero"
    '    Using updateCmd As New SqlCommand(sqlUpdate, conn)
    '        updateCmd.Parameters.AddWithValue("@numero", senha)
    '        updateCmd.Parameters.AddWithValue("@guiche", guicheID)
    '        updateCmd.ExecuteNonQuery()
    '    End Using
    'End Sub

    Sub ChamarSenha(senha As String)
        ' Lógica para chamar/exibir a senha
        MessageBox.Show("Senha chamada: " & senha)
    End Sub

    Sub Fechar_guiche(guiche As Integer)
        Dim sqlUpdate As String = "UPDATE GUICHES SET STATUS = 'I' WHERE id = @id AND STATUS <> 'I'"
        Using cmd As New SqlCommand(sqlUpdate, conn)
            cmd.Parameters.AddWithValue("@id", guiche)

            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            If rowsAffected > 0 Then
                'MsgBox("GUICHÊ FECHADO! (" & rowsAffected & " registro(s))", MsgBoxStyle.OkOnly)
                MsgBox("GUICHÊ FECHADO!", MsgBoxStyle.OkOnly)
            Else
                MsgBox("GUICHÊ JÁ FECHADO", MsgBoxStyle.OkOnly)

            End If
        End Using

    End Sub

    Function Retorna_chamada() As String()()
        Dim sqlSelect As String = "SELECT TOP 5 NUMERO, GUICHE_ID 
                               FROM CHAMADAS 
                               WHERE STATUS='A' 
                               ORDER BY DATA_HORA_CHAMADA DESC"

        Dim resultado As New List(Of String())()

        Using cmd As New SqlCommand(sqlSelect, conn)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    ' Cria um array com NUMERO e GUICHE_ID
                    Dim linha As String() = {
                    reader("NUMERO").ToString(),
                    If(reader("GUICHE_ID") IsNot DBNull.Value, reader("GUICHE_ID").ToString(), "")
                }
                    resultado.Add(linha)
                End While
            End Using
        End Using

        Return resultado.ToArray()
    End Function


    Sub FalarSenha(senha As String, guiche As String)
        Using synth As New SpeechSynthesizer()
            ' Configura volume e velocidade
            synth.Volume = 100   ' 0-100
            synth.Rate = 0       ' -10 a 10

            ' Seleciona uma voz em português (se estiver instalada)
            ' Exemplo: "Microsoft Maria Desktop - Portuguese (Brazil)"
            Dim vozPTBR As String = "Microsoft Maria Desktop - Portuguese (Brazil)"
            If synth.GetInstalledVoices().Any(Function(v) v.VoiceInfo.Name = vozPTBR) Then
                synth.SelectVoice(vozPTBR)
            Else
                ' Se a voz não estiver instalada, usa a padrão do sistema
                synth.SelectVoice(synth.GetInstalledVoices()(0).VoiceInfo.Name)
            End If

            ' Texto que será falado
            Dim senhaTexto As String = $"Senha {senha}"
            Dim guicheTexto As String = $"{guiche}"

            ' Fala o texto
            synth.Speak(senhaTexto)
            synth.Speak(guicheTexto)
        End Using
    End Sub

    ' 🔹 Função para obter o contador preferencial do banco
    Function ObterContadorPreferencial() As Integer
        Dim sqlSelect As String = "SELECT TOP 1 CONTADOR FROM CONTADOR_PREF ORDER BY ID DESC"
        Using cmd As New SqlCommand(sqlSelect, conn)
            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                Return Convert.ToInt32(result)
            Else
                Return 0
            End If
        End Using
    End Function

    ' 🔹 Função para atualizar o contador preferencial no banco
    Sub AtualizarContadorPreferencial(novoValor As Integer)
        Dim sqlUpdate As String = "UPDATE CONTADOR_PREF SET CONTADOR = @contador WHERE ID = (SELECT TOP 1 ID FROM CONTADOR_PREF ORDER BY ID DESC)"
        Using cmd As New SqlCommand(sqlUpdate, conn)
            cmd.Parameters.AddWithValue("@contador", novoValor)
            cmd.ExecuteNonQuery()
        End Using
    End Sub


    Private loginValido As Boolean = False

    Function ValidaLogin(nome As String, senha As String) As Boolean
        Try
            ' A consulta SQL correta com parâmetros
            Dim sqlSelect As String = "SELECT COUNT(*) FROM USUARIOS WHERE NOME = @nome AND SENHA = @senha"

            ' Usa um bloco Using para garantir que o objeto SqlCommand seja descartado
            ' Adiciona o objeto de conexão (conn) ao SqlCommand
            Using cmd As New SqlCommand(sqlSelect, conn)
                cmd.Parameters.AddWithValue("@nome", nome)
                cmd.Parameters.AddWithValue("@senha", senha)

                ' O método ExecuteScalar() retorna a primeira coluna da primeira linha do resultado
                ' da consulta. Perfeito para SELECT COUNT(*).
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' Retorna True se count for maior que 0, indicando que o usuário foi encontrado
                Return (count > 0)
            End Using

        Catch ex As Exception
            MessageBox.Show("Erro ao validar login: " & ex.Message)
            ' Retorna False em caso de erro
            Return False
        End Try
    End Function

    Function ValidaLoginADM(nome As String, senha As String) As Boolean
        Try
            ' A consulta SQL correta com parâmetros
            Dim sqlSelect As String = "SELECT COUNT(*) FROM USUARIOS WHERE NOME = @nome AND SENHA = @senha AND FUNCAO = 'ADM'"

            ' Usa um bloco Using para garantir que o objeto SqlCommand seja descartado
            ' Adiciona o objeto de conexão (conn) ao SqlCommand
            Using cmd As New SqlCommand(sqlSelect, conn)
                cmd.Parameters.AddWithValue("@nome", nome)
                cmd.Parameters.AddWithValue("@senha", senha)

                ' O método ExecuteScalar() retorna a primeira coluna da primeira linha do resultado
                ' da consulta. Perfeito para SELECT COUNT(*).
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' Retorna True se count for maior que 0, indicando que o usuário foi encontrado
                Return (count > 0)
            End Using

        Catch ex As Exception
            MessageBox.Show("Erro ao validar login: " & ex.Message)
            ' Retorna False em caso de erro
            Return False
        End Try
    End Function

    ' 🔹 Função para inserir colaborador na tabela USUARIOS
    Sub InserirColaborador(nome As String, senha As String, funcao As String)
        Try
            Dim sqlInsert As String = "INSERT INTO USUARIOS (NOME, SENHA, FUNCAO) VALUES (@nome, @senha, @funcao)"
            Using cmd As New SqlCommand(sqlInsert, conn)
                cmd.Parameters.AddWithValue("@nome", nome)
                cmd.Parameters.AddWithValue("@senha", senha)
                cmd.Parameters.AddWithValue("@funcao", funcao)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MsgBox("Colaborador inserido com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Else
                    MsgBox("Nenhum colaborador inserido.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
                End If
            End Using
        Catch ex As Exception
            MsgBox("Erro ao inserir colaborador: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    ' 🔹 Função para excluir colaborador pelo ID
    Sub ExcluirColaborador(id As Integer)
        Try
            Dim sqlDelete As String = "DELETE FROM USUARIOS WHERE ID = @id"
            Using cmd As New SqlCommand(sqlDelete, conn)
                cmd.Parameters.AddWithValue("@id", id)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MsgBox("Colaborador excluído com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                Else
                    MsgBox("Nenhum colaborador excluído.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
                End If
            End Using
        Catch ex As Exception
            MsgBox("Erro ao excluir colaborador: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    ' 🔹 Função para atualizar colaborador pelo ID
    Sub AtualizarColaborador(id As Integer, nome As String, senha As String, funcao As String)
        Try
            ' Busca os dados atuais do colaborador
            Dim sqlSelect As String = "SELECT NOME, SENHA, FUNCAO FROM USUARIOS WHERE ID = @id"
            Dim nomeAtual As String = "", senhaAtual As String = "", funcaoAtual As String = ""

            Using cmdSelect As New SqlCommand(sqlSelect, conn)
                cmdSelect.Parameters.AddWithValue("@id", id)
                Using reader As SqlDataReader = cmdSelect.ExecuteReader()
                    If reader.Read() Then
                        nomeAtual = reader("NOME").ToString()
                        senhaAtual = reader("SENHA").ToString()
                        funcaoAtual = reader("FUNCAO").ToString()
                    End If
                End Using
            End Using

            ' Só atualiza se algum dado mudou
            If nome <> nomeAtual OrElse senha <> senhaAtual OrElse funcao <> funcaoAtual Then
                Dim sqlUpdate As String = "UPDATE USUARIOS SET NOME = @nome, SENHA = @senha, FUNCAO = @funcao WHERE ID = @id"
                Using cmd As New SqlCommand(sqlUpdate, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.Parameters.AddWithValue("@nome", nome)
                    cmd.Parameters.AddWithValue("@senha", senha)
                    cmd.Parameters.AddWithValue("@funcao", funcao)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MsgBox("Colaborador atualizado com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                    Else

                    End If
                End Using
            End If
            ' Se não mudou nada, não faz nada (nem exibe mensagem)
        Catch ex As Exception
            MsgBox("Erro ao atualizar colaborador: " & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try
    End Sub


End Module


