Public Class FormFTP
    Private ftp As New FtpHelper
    Private Sub btDownload_Click(sender As Object, e As EventArgs) Handles btDownload.Click
        If TextBoxLink.Text.Length > 0 AndAlso TextBoxDestino.Text.Length > 0 Then
            Dim ftpLink As String = TextBoxLink.Text
            Dim caminhoDestino As String = TextBoxDestino.Text

            If FtpHelper.BaixarArquivoFtp(ftpLink, caminhoDestino) Then
                MsgBox("Download concluído!")
            Else
                MsgBox("Falha no download.")
            End If
        Else
            MsgBox("Preencha todos os campos!")
        End If

    End Sub
    Private Sub ButtonDestino_Click(sender As Object, e As EventArgs) Handles ButtonDestino.Click
        SaveFileDialog1.ShowDialog()
        TextBoxDestino.Text = SaveFileDialog1.FileName
    End Sub
    Private Sub FormFTP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBoxDestino.Clear()
        TextBoxLink.Clear()
    End Sub

End Class