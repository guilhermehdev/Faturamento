
Imports System.Runtime.InteropServices
Imports System.Globalization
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

    Private Delegate Function EnumChildWindowCallback(ByVal hWnd As IntPtr, ByVal lParam As IntPtr) As Boolean

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function EnumChildWindows(ByVal hWndParent As IntPtr, ByVal callback As EnumChildWindowCallback, ByVal lParam As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function GetWindowTextLength(ByVal hWnd As IntPtr) As Integer
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function GetWindowText(ByVal hWnd As IntPtr, ByVal text As System.Text.StringBuilder, ByVal maxLength As Integer) As Integer
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function GetClassName(ByVal hWnd As IntPtr, ByVal className As System.Text.StringBuilder, ByVal maxLength As Integer) As Integer
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function SetWindowText(ByVal hWnd As IntPtr, ByVal text As String) As Boolean
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Private Structure JanelaRect
        Public Esquerda As Integer
        Public Superior As Integer
        Public Direita As Integer
        Public Inferior As Integer
    End Structure

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function GetWindowRect(ByVal hWnd As IntPtr, ByRef rect As JanelaRect) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function SetCursorPos(ByVal x As Integer, ByVal y As Integer) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Sub mouse_event(ByVal flags As UInteger, ByVal x As UInteger, ByVal y As UInteger,
                                   ByVal data As UInteger, ByVal extraInfo As IntPtr)
    End Sub

    Private Const MouseLeftDown As UInteger = &H2
    Private Const MouseLeftUp As UInteger = &H4

    Private Const JanelaConferencia As String = "PM768 - Conferência de Atendimentos - Tabela Unificada"
    Private Const JanelaEncaminharAtendimento As String = "PM765 - Encaminhar Atendimento"

    Private _observadorJanelaConferencia As System.Windows.Forms.Timer
    Private _ultimaJanelaAtualizada As IntPtr = IntPtr.Zero
    Private _ultimaDataAtualizada As String = String.Empty
    Private _ultimaJanelaEncaminhamentoAtualizada As IntPtr = IntPtr.Zero
    Private _ultimaDataEncaminhamentoAtualizada As String = String.Empty
    Private _atualizandoDataEncaminhamento As Boolean = False

    ' --- API Windows para ouvir alterações no clipboard ---
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function AddClipboardFormatListener(hWnd As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function RemoveClipboardFormatListener(hWnd As IntPtr) As Boolean
    End Function

    Private Const WM_CLIPBOARDUPDATE As Integer = &H31D

    Private Function StartOrShowProcess(ByVal strProcessName As String) As IntPtr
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
                        Return handle
                    End If

                Next
            Else 'Not running or started...
                Dim novoProcesso As Process = Process.Start(strProcessName)
                If novoProcesso IsNot Nothing Then
                    Try
                        novoProcesso.WaitForInputIdle(5000)
                    Catch
                        ' Alguns processos não permitem WaitForInputIdle.
                    End Try

                    handle = novoProcesso.MainWindowHandle
                    If handle <> 0 Then
                        SetForegroundWindow(handle)
                        Return handle
                    End If
                End If
            End If

        Catch ex As Exception
            ' O processo pode não estar instalado ou pode estar sendo iniciado.
        End Try

        Return FindWindow(Nothing, JanelaConferencia)
    End Function

    Private Function TextoDaJanela(ByVal hWnd As IntPtr) As String
        Dim tamanho As Integer = GetWindowTextLength(hWnd)
        If tamanho <= 0 Then Return String.Empty

        Dim texto As New System.Text.StringBuilder(tamanho + 1)
        GetWindowText(hWnd, texto, texto.Capacity)
        Return texto.ToString().Trim()
    End Function

    Private Function ClasseDaJanela(ByVal hWnd As IntPtr) As String
        Dim classe As New System.Text.StringBuilder(128)
        GetClassName(hWnd, classe, classe.Capacity)
        Return classe.ToString()
    End Function

    Private Function PreencherDataConsulta(ByVal janela As IntPtr) As Boolean
        Dim dataConsulta As String = dtpData.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim campoEncontrado As Boolean = False

        ' Primeiro tenta localizar diretamente o controle que contém a data atual.
        ' Isso evita depender da posição do foco ou da quantidade de TABs da tela.
        If janela <> IntPtr.Zero Then
            Dim callback As EnumChildWindowCallback = Nothing
            callback = Function(hWnd, lParam)
                           Dim textoAtual As String = TextoDaJanela(hWnd)
                           Dim dataAtual As DateTime
                           Dim formatos() As String = {"dd/MM/yyyy", "d/M/yyyy"}

                           If DateTime.TryParseExact(textoAtual, formatos, CultureInfo.InvariantCulture,
                                                     DateTimeStyles.None, dataAtual) Then
                               campoEncontrado = SetWindowText(hWnd, dataConsulta)
                               Return Not campoEncontrado
                           End If

                           Return True
                       End Function

            EnumChildWindows(janela, callback, IntPtr.Zero)
        End If

        If campoEncontrado Then Return True

        ' Fallback para controles que não expõem o texto pela API do Windows.
        ' A tela da Prefeitura abre com o campo Consulta selecionado, portanto
        ' Ctrl+A/Ctrl+V altera somente o conteúdo desse campo.
        If janela <> IntPtr.Zero Then
            SetForegroundWindow(janela)
            Threading.Thread.Sleep(100)
            Clipboard.SetText(dataConsulta)
            SendKeys.SendWait("^a")
            SendKeys.SendWait("^v")
            Return True
        End If

        Return False
    End Function

    Private Function PreencherDataEncaminhamento(ByVal janela As IntPtr) As Boolean
        Dim dataAtendimento As String = dtpData.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        If janela = IntPtr.Zero Then Return False

        ' O campo destacado é um controle mascarado. Não usamos SetWindowText
        ' nem colagem com barras, pois o GACASPP pode deslocar os caracteres.
        ' A posição fixa do campo é usada somente depois de ativar a janela.
        Dim rect As JanelaRect
        If Not GetWindowRect(janela, rect) Then Return False

        If SetForegroundWindow(janela) = 0 Then Return False
        Threading.Thread.Sleep(100)

        ' Coordenada relativa à janela PM765: campo Data, aproximadamente x=50, y=160.
        Return PreencherCampoPorClique(rect.Esquerda + 50, rect.Superior + 160, dataAtendimento)
    End Function

    Private Function PreencherCampoPorClique(ByVal x As Integer, ByVal y As Integer, ByVal valor As String) As Boolean
        If Not SetCursorPos(x, y) Then Return False

        mouse_event(MouseLeftDown, 0, 0, 0, IntPtr.Zero)
        mouse_event(MouseLeftUp, 0, 0, 0, IntPtr.Zero)
        Threading.Thread.Sleep(50)

        If String.IsNullOrEmpty(valor) Then Return True

        ' A máscara aceita os oito dígitos sequenciais. As barras não são
        ' enviadas, porque podem ser interpretadas como avanço de posição.
        SendKeys.SendWait("{HOME}")
        For i As Integer = 1 To 8
            SendKeys.SendWait("{DELETE}")
        Next
        SendKeys.SendWait(valor.Replace("/", String.Empty))
        Return True
    End Function

    Private Function FocarPesquisaMedico(ByVal janela As IntPtr) As Boolean
        If janela = IntPtr.Zero Then Return False

        Dim rectJanela As JanelaRect
        If Not GetWindowRect(janela, rectJanela) Then Return False

        Dim campoPesquisa As IntPtr = IntPtr.Zero
        Dim menorDistancia As Integer = Integer.MaxValue
        Dim callback As EnumChildWindowCallback = Nothing
        callback = Function(hWnd, lParam)
                       Dim classe As String = ClasseDaJanela(hWnd).ToUpperInvariant()
                       If Not classe.Contains("EDIT") Then Return True

                       Dim rectCampo As JanelaRect
                       If Not GetWindowRect(hWnd, rectCampo) Then Return True

                       Dim esquerdaRelativa As Integer = rectCampo.Esquerda - rectJanela.Esquerda
                       Dim topoRelativo As Integer = rectCampo.Superior - rectJanela.Superior
                       Dim largura As Integer = rectCampo.Direita - rectCampo.Esquerda

                       ' O filtro de profissionais é o Edit largo abaixo das abas.
                       If esquerdaRelativa >= 0 AndAlso esquerdaRelativa <= 100 AndAlso
                          topoRelativo >= 200 AndAlso topoRelativo <= 330 AndAlso
                          largura >= 250 Then
                           Dim distancia As Integer = Math.Abs(topoRelativo - 245)
                           If distancia < menorDistancia Then
                               menorDistancia = distancia
                               campoPesquisa = hWnd
                           End If
                       End If

                       Return True
                   End Function

        EnumChildWindows(janela, callback, IntPtr.Zero)

        If campoPesquisa <> IntPtr.Zero Then
            Dim rectCampo As JanelaRect
            If GetWindowRect(campoPesquisa, rectCampo) Then
                Dim centroX As Integer = (rectCampo.Esquerda + rectCampo.Direita) \ 2
                Dim centroY As Integer = (rectCampo.Superior + rectCampo.Inferior) \ 2
                SetForegroundWindow(janela)
                Threading.Thread.Sleep(50)
                Return PreencherCampoPorClique(centroX, centroY, String.Empty)
            End If
        End If

        ' Fallback para versões que não expõem os controles filhos.
        Return PreencherCampoPorClique(rectJanela.Esquerda + 300, rectJanela.Superior + 245, String.Empty)
    End Function

    Private Function PrepararDataConsulta() As Boolean
        Dim janela As IntPtr = StartOrShowProcess("Prefeitura")
        If janela = IntPtr.Zero Then
            janela = FindWindow(Nothing, JanelaConferencia)
        End If

        If janela = IntPtr.Zero Then
            MsgBox("Não foi possível localizar a tela da Prefeitura.", MsgBoxStyle.Exclamation)
            Return False
        End If

        If Not PreencherDataConsulta(janela) Then
            MsgBox("Não foi possível preencher o campo Consulta.", MsgBoxStyle.Exclamation)
            Return False
        End If

        Return True
    End Function

    Private Sub AtualizarDataConsultaSeAberta()
        Dim janela As IntPtr = FindWindow(Nothing, JanelaConferencia)
        If janela = IntPtr.Zero Then
            ' Permite que uma nova abertura seja detectada novamente.
            _ultimaJanelaAtualizada = IntPtr.Zero
            _ultimaDataAtualizada = String.Empty
            Return
        End If

        Dim dataConsulta As String = dtpData.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        If janela = _ultimaJanelaAtualizada AndAlso dataConsulta = _ultimaDataAtualizada Then Return

        If PreencherDataConsulta(janela) Then
            _ultimaJanelaAtualizada = janela
            _ultimaDataAtualizada = dataConsulta
        End If
    End Sub

    Private Sub AtualizarDataEncaminhamentoSeAberta()
        ' SendKeys.SendWait processa eventos da aplicação. Sem este bloqueio,
        ' o Timer pode entrar novamente durante a própria digitação e iniciar
        ' outra sequência de números.
        If _atualizandoDataEncaminhamento Then Return

        Dim janela As IntPtr = FindWindow(Nothing, JanelaEncaminharAtendimento)
        If janela = IntPtr.Zero Then
            _ultimaJanelaEncaminhamentoAtualizada = IntPtr.Zero
            _ultimaDataEncaminhamentoAtualizada = String.Empty
            Return
        End If

        Dim dataAtendimento As String = dtpData.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        If janela = _ultimaJanelaEncaminhamentoAtualizada AndAlso
           dataAtendimento = _ultimaDataEncaminhamentoAtualizada Then Return

        _atualizandoDataEncaminhamento = True
        Try
            If PreencherDataEncaminhamento(janela) Then
                _ultimaJanelaEncaminhamentoAtualizada = janela
                _ultimaDataEncaminhamentoAtualizada = dataAtendimento
                FocarPesquisaMedico(janela)
            End If
        Finally
            _atualizandoDataEncaminhamento = False
        End Try
    End Sub

    Private Sub ObservadorJanelaConferencia_Tick(sender As Object, e As EventArgs)
        AtualizarDataConsultaSeAberta()
        AtualizarDataEncaminhamentoSeAberta()
    End Sub

    Private Sub dtpData_ValueChanged(sender As Object, e As EventArgs) Handles dtpData.ValueChanged
        ' Atualiza imediatamente quando a tela da Prefeitura já está aberta.
        AtualizarDataConsultaSeAberta()
        AtualizarDataEncaminhamentoSeAberta()
    End Sub

    Public Sub Confirmar(ByVal qtd As Integer)
        If Not PrepararDataConsulta() Then Return

        For i As Integer = 1 To qtd
            SendKeys.Send("%(c)") 'for Alt-C
            SendKeys.Send("%(c)") 'for Alt-C
            SendKeys.Send("{DOWN}")
        Next

        SendKeys.Send("{PGUP 2}")

    End Sub

    Public Sub Confirmar_Procedimento(ByVal qtd As Integer)
        If Not PrepararDataConsulta() Then Return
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

        ' Detecta a abertura da tela PM768 e aplica automaticamente a data do dtpData.
        _observadorJanelaConferencia = New System.Windows.Forms.Timer()
        _observadorJanelaConferencia.Interval = 500
        AddHandler _observadorJanelaConferencia.Tick, AddressOf ObservadorJanelaConferencia_Tick
        _observadorJanelaConferencia.Start()
        AtualizarDataConsultaSeAberta()
    End Sub
    Private Sub Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        RemoveClipboardFormatListener(Me.Handle)

        If _observadorJanelaConferencia IsNot Nothing Then
            _observadorJanelaConferencia.Stop()
            _observadorJanelaConferencia.Dispose()
        End If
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
