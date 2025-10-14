
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions

Public Class Main

    Declare Auto Function FindWindow Lib "User32.dll" (ByVal lpClassName As String, ByVal lpWindowName As String) As IntPtr
    Declare Auto Function SetForegroundWindow Lib "User32.dll" (ByVal Hwnd As IntPtr) As Long
    Declare Auto Function FindWindowEx Lib "User32.dll" (ByVal hwndParent As IntPtr, ByVal hwndChildAfter As IntPtr, ByVal lpszClass As String, ByVal lpszWindow As String) As IntPtr
    Declare Auto Function SetWindowPos Lib "User32.dll" (ByVal hWnd As Long, ByVal hWndInsertAfter As Long, ByVal X As Long, ByVal Y As Long, ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long)
    Const HWND_TOPMOST = -1
    Const HWND_NOTOPMOST = -2
    Const SWP_NOSIZE = &H1
    Const SWP_NOMOVE = &H2
    Const SWP_NOACTIVATE = &H10
    Const SWP_SHOWWINDOW = &H40

    Declare Auto Function ShowWindow Lib "User32.dll" (ByVal handle As IntPtr, ByVal nCmdShow As Integer) As Boolean
    Declare Auto Function IsIconic Lib "User32.dll" (ByVal handle As IntPtr) As Boolean

    ' --- API Windows para ouvir alterações no clipboard ---
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function AddClipboardFormatListener(hWnd As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function RemoveClipboardFormatListener(hWnd As IntPtr) As Boolean
    End Function

    Private Const WM_CLIPBOARDUPDATE As Integer = &H31D

    Private Sub StartOrShowProcess(ByVal strProcessName As String)
        Try
            Dim handle As IntPtr
            Dim proc As Process() = Process.GetProcessesByName(strProcessName)
            If proc.Count > 0 Then
                For Each procP As Process In proc
                    handle = procP.MainWindowHandle
                    ' Do we have handle and minimized or not minimized?
                    If handle <> 0 Then
                        ShowWindow(handle, 9)
                        SetForegroundWindow(handle)
                    End If

                Next
            Else 'Not running or started...
                Process.Start(strProcessName)
            End If

        Catch ex As Exception
            'Handle your error...
        End Try
    End Sub

    Public Sub Confirmar(ByVal qtd As Integer)
        StartOrShowProcess("Prefeitura")

        For i As Integer = 1 To qtd
            SendKeys.Send("%(c)") 'for Alt-C
            SendKeys.Send("%(c)") 'for Alt-C
            SendKeys.Send("{DOWN}")
        Next

        SendKeys.Send("{PGUP 2}")

    End Sub

    Public Sub Confirmar_Procedimento(ByVal qtd As Integer)
        StartOrShowProcess("Prefeitura")
        Try

            Clipboard.SetText(cbProcedimentos.Text)

            If cbEspecialidades.SelectedIndex = 4 Then

                For i As Integer = 1 To qtd
                    SendKeys.Send("%(i)") 'for Alt-I
                    SendKeys.Send("{TAB 3}") 'for Tab
                    SendKeys.Send("+{F10}") 'for Shift-f10
                    SendKeys.Send("{DOWN 4}")
                    SendKeys.Send("{ENTER}")
                    SendKeys.Send("{TAB 2}") 'for Tab
                    SendKeys.Send("1")
                    SendKeys.Send("{TAB 3}") 'for Tab
                    SendKeys.Send("L720")
                    SendKeys.Send("%(c)") 'for Alt-C
                    SendKeys.Send("{DOWN}")
                Next

            Else

                For i As Integer = 1 To qtd
                    SendKeys.Send("%(i)") 'for Alt-I
                    SendKeys.Send("{TAB 3}") 'for Tab
                    SendKeys.Send("+{F10}") 'for Shift-f10
                    SendKeys.Send("{DOWN 4}")
                    SendKeys.Send("{ENTER}")
                    SendKeys.Send("{TAB 2}") 'for Tab
                    SendKeys.Send("1")
                    SendKeys.Send("%(c)") 'for Alt-C
                    SendKeys.Send("{DOWN}")
                Next

            End If

            SendKeys.Send("{PGUP 2}")

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirmar.Click
        Confirmar(numericRegistros.Value)
    End Sub

    Private Sub btnProcedimento_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcedimento.Click
        Confirmar_Procedimento(numericRegistrosProcedimento.Value)
    End Sub

    Private Sub cbEspecialidades_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEspecialidades.SelectionChangeCommitted

        cbProcedimentos.Items.Clear()

        If cbEspecialidades.SelectedIndex = 0 Then

            cbProcedimentos.Items.Add("0301010048")
            cbProcedimentos.Items.Add("0211070041")
            cbProcedimentos.Items.Add("0211070211")
            cbProcedimentos.Items.Add("0211070084")
            cbProcedimentos.Items.Add("0211070157")

        ElseIf cbEspecialidades.SelectedIndex = 1 Then

            cbProcedimentos.Items.Add("0211060020")
            cbProcedimentos.Items.Add("0211060062")
            cbProcedimentos.Items.Add("0211060259")
            cbProcedimentos.Items.Add("0211060151")
            cbProcedimentos.Items.Add("0211060100")
            cbProcedimentos.Items.Add("0301010072")

        ElseIf cbEspecialidades.SelectedIndex = 2 Then

            cbProcedimentos.Items.Add("0301010072")
            cbProcedimentos.Items.Add("0209040041")

        ElseIf cbEspecialidades.SelectedIndex = 3 Then

            cbProcedimentos.Items.Add("0205020046")
            cbProcedimentos.Items.Add("0205020054")
            cbProcedimentos.Items.Add("0205020100")
            cbProcedimentos.Items.Add("0205020160")
            cbProcedimentos.Items.Add("0205020062")
            cbProcedimentos.Items.Add("0205020127")
            cbProcedimentos.Items.Add("0205020097")
            cbProcedimentos.Items.Add("0205020186")
            cbProcedimentos.Items.Add("0205020070")

        ElseIf cbEspecialidades.SelectedIndex = 4 Then

            cbProcedimentos.Items.Add("0401010074")

        Else

            cbProcedimentos.Items.Clear()

        End If

        cbProcedimentos.SelectedIndex = 0
        cbProcedimentos.Focus()

    End Sub


    Private Sub cbProcedimentos_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbProcedimentos.TextChanged

        If cbEspecialidades.SelectedIndex = 0 Then

            If cbProcedimentos.SelectedIndex = 0 Then
                lbDescricaoProced.Text = "CONSULTA DE PROFISSIONAIS DE NIVEL SUPERIOR"
            ElseIf cbProcedimentos.SelectedIndex = 1 Then
                lbDescricaoProced.Text = "AUDIOMETRIA TONAL LIMIAR"
            ElseIf cbProcedimentos.SelectedIndex = 2 Then
                lbDescricaoProced.Text = "LOGOAUDIOMETRIA"
            ElseIf cbProcedimentos.SelectedIndex = 3 Then
                lbDescricaoProced.Text = "AVALIAÇÃO MIOFUNCIONAL DE SISTEMA ESTOMATOGNATICO"
            ElseIf cbProcedimentos.SelectedIndex = 4 Then
                lbDescricaoProced.Text = "ESTUDO DE EMISSÕES OTOACÚSTICAS"
            End If

        End If

        If cbEspecialidades.SelectedIndex = 1 Then

            If cbProcedimentos.SelectedIndex = 0 Then
                lbDescricaoProced.Text = "FUNDO DE OLHO"
            ElseIf cbProcedimentos.SelectedIndex = 1 Then
                lbDescricaoProced.Text = "PRESSÃO OCULAR"
            ElseIf cbProcedimentos.SelectedIndex = 2 Then
                lbDescricaoProced.Text = "TONOMETRIA"
            ElseIf cbProcedimentos.SelectedIndex = 3 Then
                lbDescricaoProced.Text = "ACUIDADE"
            ElseIf cbProcedimentos.SelectedIndex = 4 Then
                lbDescricaoProced.Text = "FUNDOSCOPIA"
            ElseIf cbProcedimentos.SelectedIndex = 5 Then
                lbDescricaoProced.Text = "CONSULTA MEDICA EM ATENCAO ESPECIALIZADA"
            End If

        End If

        If cbEspecialidades.SelectedIndex = 2 Then

            If cbProcedimentos.SelectedIndex = 0 Then
                lbDescricaoProced.Text = "CONSULTA MEDICA EM ATENCAO ESPECIALIZADA"
            ElseIf cbProcedimentos.SelectedIndex = 1 Then
                lbDescricaoProced.Text = "NASOFIBROLARINGOSCOPIA"
            End If

        End If

        If cbEspecialidades.SelectedIndex = 3 Then

            If cbProcedimentos.SelectedIndex = 0 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE ABDOMEN TOTAL"
            ElseIf cbProcedimentos.SelectedIndex = 1 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE APARELHO URINARIO"
            ElseIf cbProcedimentos.SelectedIndex = 2 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE PROSTATA POR VIA ABDOMINAL"
            ElseIf cbProcedimentos.SelectedIndex = 3 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA PELVICA (GINECOLOGICA)"
            ElseIf cbProcedimentos.SelectedIndex = 4 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE ARTICULACAO"
            ElseIf cbProcedimentos.SelectedIndex = 5 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE TIREOIDE"
            ElseIf cbProcedimentos.SelectedIndex = 6 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA MAMARIA BILATERAL"
            ElseIf cbProcedimentos.SelectedIndex = 7 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA TRANSVAGINAL"
            ElseIf cbProcedimentos.SelectedIndex = 8 Then
                lbDescricaoProced.Text = "ULTRASSONOGRAFIA DE BOLSA ESCROTAL"
            End If

        End If

        If cbEspecialidades.SelectedIndex = 4 Then
            lbDescricaoProced.Text = "EXERESE DE TUMOR DE PELE E ANEXOS"
        End If

    End Sub

    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Registra para receber notificações do clipboard
        AddClipboardFormatListener(Me.Handle)
        ToolStripStatusLabel1.Text = "Monitor de clipboard ativo."
    End Sub
    Private Sub Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        RemoveClipboardFormatListener(Me.Handle)
    End Sub

    ' Intercepta mensagens do Windows
    Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)
        If m.Msg = WM_CLIPBOARDUPDATE Then
            OnClipboardUpdated()
        End If
        MyBase.WndProc(m)
    End Sub

    ' --- campo para evitar loop ao escrever no clipboard ---
    Private _suppressClipboardUpdate As Boolean = False

    Private Sub OnClipboardUpdated()
        ' Se estivermos nós mesmos atualizando o clipboard, ignora este evento
        If _suppressClipboardUpdate Then
            Return
        End If

        Try
            If Clipboard.ContainsText() Then
                Dim text As String = Clipboard.GetText().Trim()
                Dim pattern As String = "\b\d{3}\.?\d{3}\.?\d{3}-?\d{2}\b"
                Dim matches As MatchCollection = Regex.Matches(text, pattern)

                For Each m As Match In matches
                    Dim raw As String = Regex.Replace(m.Value, "[^\d]", "") ' só dígitos
                    If raw.Length = 11 AndAlso IsCpfValid(raw) Then
                        ' Se quiser evitar regravar quando já está no formato desejado:
                        If Clipboard.GetText() <> raw Then
                            Try
                                _suppressClipboardUpdate = True
                                Clipboard.Clear()
                                Clipboard.SetText(raw) ' grava APENAS os dígitos
                            Catch ex As Exception
                                Debug.WriteLine("Erro ao gravar no clipboard: " & ex.Message)
                            Finally
                                ' reabilita o processamento depois de um curto intervalo
                                Dim reenableTimer As New System.Windows.Forms.Timer()
                                reenableTimer.Interval = 200
                                AddHandler reenableTimer.Tick, Sub(s, ev)
                                                                   _suppressClipboardUpdate = False
                                                                   reenableTimer.Stop()
                                                                   reenableTimer.Dispose()
                                                               End Sub
                                reenableTimer.Start()
                            End Try
                        End If

                        ' Atualiza UI / log (opcional)
                        'lstFoundCpfs.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - {raw}")
                        'lblStatus.Text = "CPF normalizado para clipboard: " & raw

                        ' Se só quiser a primeira ocorrência, descomente a linha abaixo:
                        ' Exit For

                        ToolStripStatusLabel1.Text = $"CPF encontrado: {text}"

                    End If
                Next
            End If
        Catch ex As Exception
            Debug.WriteLine("Erro ao acessar clipboard: " & ex.Message)
        End Try
    End Sub

    ' --- Função de validação de CPF (verifica dígitos verificadores) ---
    Private Function IsCpfValid(cpf As String) As Boolean
        ' cpf: só dígitos (11 chars)
        If String.IsNullOrEmpty(cpf) OrElse cpf.Length <> 11 Then Return False

        ' rejeita sequências óbvias
        Dim invalidos() As String = {"00000000000", "11111111111", "22222222222", "33333333333",
                                     "44444444444", "55555555555", "66666666666", "77777777777",
                                     "88888888888", "99999999999"}
        If invalidos.Contains(cpf) Then Return False

        Try
            Dim nums(10) As Integer
            For i As Integer = 0 To 10
                nums(i) = CInt(cpf(i).ToString())
            Next

            ' calcular primeiro dígito verificador
            Dim soma As Integer = 0
            For i As Integer = 0 To 8
                soma += nums(i) * (10 - i)
            Next
            Dim resto As Integer = soma Mod 11
            Dim dv1 As Integer = If(resto < 2, 0, 11 - resto)
            If dv1 <> nums(9) Then Return False

            ' calcular segundo dígito verificador
            soma = 0
            For i As Integer = 0 To 9
                soma += nums(i) * (11 - i)
            Next
            resto = soma Mod 11
            Dim dv2 As Integer = If(resto < 2, 0, 11 - resto)
            If dv2 <> nums(10) Then Return False

            Return True
        Catch
            Return False
        End Try
    End Function

    ' Formata CPF com pontuação: 000.000.000-00
    Private Function FormatCpf(cpf As String) As String
        If cpf.Length <> 11 Then Return cpf
        Return $"{cpf.Substring(0, 3)}.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-{cpf.Substring(9, 2)}"
    End Function

    Private Sub FTPToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles FTPToolStripMenuItem1.Click
        FormFTP.ShowDialog()
    End Sub

End Class