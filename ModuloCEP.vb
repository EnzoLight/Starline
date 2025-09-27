Imports System.Net.Http
Imports System.Threading.Tasks
Imports Newtonsoft.Json.Linq ' Precisa instalar o pacote Newtonsoft.Json (via NuGet)


Module ModuloCEP
    Public Async Function BuscarCEPAsync(cep As String) As Task(Of JObject)
        Using client As New HttpClient()
            Dim url As String = $"https://viacep.com.br/ws/{cep}/json/"
            Dim resposta As HttpResponseMessage = Await client.GetAsync(url)
            resposta.EnsureSuccessStatusCode()

            Dim conteudo As String = Await resposta.Content.ReadAsStringAsync()
            Return JObject.Parse(conteudo)
        End Using
    End Function
End Module