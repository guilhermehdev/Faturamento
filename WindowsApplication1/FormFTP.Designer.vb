<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormFTP
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TextBoxLink = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btDownload = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxDestino = New System.Windows.Forms.TextBox()
        Me.ButtonDestino = New System.Windows.Forms.Button()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.SuspendLayout()
        '
        'TextBoxLink
        '
        Me.TextBoxLink.Location = New System.Drawing.Point(12, 25)
        Me.TextBoxLink.Name = "TextBoxLink"
        Me.TextBoxLink.Size = New System.Drawing.Size(396, 20)
        Me.TextBoxLink.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(27, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Link"
        '
        'btDownload
        '
        Me.btDownload.Location = New System.Drawing.Point(333, 64)
        Me.btDownload.Name = "btDownload"
        Me.btDownload.Size = New System.Drawing.Size(75, 23)
        Me.btDownload.TabIndex = 4
        Me.btDownload.Text = "Download"
        Me.btDownload.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 48)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Pasta destino"
        '
        'TextBoxDestino
        '
        Me.TextBoxDestino.Location = New System.Drawing.Point(47, 66)
        Me.TextBoxDestino.Name = "TextBoxDestino"
        Me.TextBoxDestino.Size = New System.Drawing.Size(280, 20)
        Me.TextBoxDestino.TabIndex = 6
        '
        'ButtonDestino
        '
        Me.ButtonDestino.Location = New System.Drawing.Point(12, 64)
        Me.ButtonDestino.Name = "ButtonDestino"
        Me.ButtonDestino.Size = New System.Drawing.Size(29, 23)
        Me.ButtonDestino.TabIndex = 7
        Me.ButtonDestino.Text = "..."
        Me.ButtonDestino.UseVisualStyleBackColor = True
        '
        'FormFTP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(420, 108)
        Me.Controls.Add(Me.ButtonDestino)
        Me.Controls.Add(Me.TextBoxDestino)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btDownload)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxLink)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormFTP"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FTP"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBoxLink As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btDownload As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBoxDestino As TextBox
    Friend WithEvents ButtonDestino As Button
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
End Class
