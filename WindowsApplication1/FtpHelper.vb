Imports System.Net

Public Class FtpHelper
    Public Shared Function BaixarArquivoFtp(ftpUrl As String, destino As String, Optional usuario As String = Nothing, Optional senha As String = Nothing) As Boolean
        Try
            Using client As New WebClient()
                ' Adiciona credenciais se forem informadas
                If Not String.IsNullOrEmpty(usuario) AndAlso Not String.IsNullOrEmpty(senha) Then
                    client.Credentials = New NetworkCredential(usuario, senha)
                End If

                client.DownloadFile(ftpUrl, destino)
            End Using

            Return True
        Catch ex As Exception
            Console.WriteLine("Erro: " & ex.Message)
            Return False
        End Try
    End Function
End Class
