<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Main
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnConfirmar = New System.Windows.Forms.Button()
        Me.numericRegistros = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lbDescricaoProced = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbEspecialidades = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbProcedimentos = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.numericRegistrosProcedimento = New System.Windows.Forms.NumericUpDown()
        Me.btnProcedimento = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FTPToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FTPToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.dtpData = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.numericRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.numericRegistrosProcedimento, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnConfirmar
        '
        Me.btnConfirmar.Location = New System.Drawing.Point(151, 47)
        Me.btnConfirmar.Name = "btnConfirmar"
        Me.btnConfirmar.Size = New System.Drawing.Size(42, 23)
        Me.btnConfirmar.TabIndex = 0
        Me.btnConfirmar.Text = "OK"
        Me.btnConfirmar.UseVisualStyleBackColor = True
        '
        'numericRegistros
        '
        Me.numericRegistros.Location = New System.Drawing.Point(21, 49)
        Me.numericRegistros.Name = "numericRegistros"
        Me.numericRegistros.Size = New System.Drawing.Size(124, 20)
        Me.numericRegistros.TabIndex = 1
        Me.numericRegistros.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.numericRegistros)
        Me.GroupBox1.Controls.Add(Me.btnConfirmar)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(217, 100)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Confirmar"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Nº Reg"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.cbEspecialidades)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.cbProcedimentos)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.numericRegistrosProcedimento)
        Me.GroupBox2.Controls.Add(Me.btnProcedimento)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 143)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(217, 245)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Confirmar com procediento"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lbDescricaoProced)
        Me.GroupBox3.Location = New System.Drawing.Point(21, 129)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(172, 100)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Descrição"
        '
        'lbDescricaoProced
        '
        Me.lbDescricaoProced.Location = New System.Drawing.Point(11, 22)
        Me.lbDescricaoProced.Name = "lbDescricaoProced"
        Me.lbDescricaoProced.Size = New System.Drawing.Size(155, 70)
        Me.lbDescricaoProced.TabIndex = 8
        Me.lbDescricaoProced.Text = "Procedimento"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(67, 33)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Especialidades"
        '
        'cbEspecialidades
        '
        Me.cbEspecialidades.FormattingEnabled = True
        Me.cbEspecialidades.Items.AddRange(New Object() {"FONOAUDIOLOGIA", "OFTALMOLOGIA", "OTORRINO", "USG", "DERMATO"})
        Me.cbEspecialidades.Location = New System.Drawing.Point(70, 49)
        Me.cbEspecialidades.Name = "cbEspecialidades"
        Me.cbEspecialidades.Size = New System.Drawing.Size(123, 21)
        Me.cbEspecialidades.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(18, 86)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Procedimentos"
        '
        'cbProcedimentos
        '
        Me.cbProcedimentos.FormattingEnabled = True
        Me.cbProcedimentos.Location = New System.Drawing.Point(21, 102)
        Me.cbProcedimentos.Name = "cbProcedimentos"
        Me.cbProcedimentos.Size = New System.Drawing.Size(124, 21)
        Me.cbProcedimentos.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 33)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Nº Reg"
        '
        'numericRegistrosProcedimento
        '
        Me.numericRegistrosProcedimento.Location = New System.Drawing.Point(21, 49)
        Me.numericRegistrosProcedimento.Name = "numericRegistrosProcedimento"
        Me.numericRegistrosProcedimento.Size = New System.Drawing.Size(43, 20)
        Me.numericRegistrosProcedimento.TabIndex = 1
        Me.numericRegistrosProcedimento.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'btnProcedimento
        '
        Me.btnProcedimento.Location = New System.Drawing.Point(151, 101)
        Me.btnProcedimento.Name = "btnProcedimento"
        Me.btnProcedimento.Size = New System.Drawing.Size(42, 23)
        Me.btnProcedimento.TabIndex = 0
        Me.btnProcedimento.Text = "OK"
        Me.btnProcedimento.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 391)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(248, 22)
        Me.StatusStrip1.TabIndex = 4
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(119, 17)
        Me.ToolStripStatusLabel1.Text = "ToolStripStatusLabel1"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FTPToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(248, 24)
        Me.MenuStrip1.TabIndex = 5
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FTPToolStripMenuItem
        '
        Me.FTPToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FTPToolStripMenuItem1})
        Me.FTPToolStripMenuItem.Name = "FTPToolStripMenuItem"
        Me.FTPToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.FTPToolStripMenuItem.Text = "Arquivo"
        '
        'FTPToolStripMenuItem1
        '
        Me.FTPToolStripMenuItem1.Name = "FTPToolStripMenuItem1"
        Me.FTPToolStripMenuItem1.Size = New System.Drawing.Size(93, 22)
        Me.FTPToolStripMenuItem1.Text = "FTP"
        '
        'dtpData
        '
        Me.dtpData.CustomFormat = "dd/MM/yyyy"
        Me.dtpData.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpData.Location = New System.Drawing.Point(136, 5)
        Me.dtpData.Name = "dtpData"
        Me.dtpData.Size = New System.Drawing.Size(93, 20)
        Me.dtpData.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(104, 8)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(30, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Data"
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(248, 413)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtpData)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Estagiário do Faturamento"
        Me.TopMost = True
        CType(Me.numericRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.numericRegistrosProcedimento, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnConfirmar As System.Windows.Forms.Button
    Friend WithEvents numericRegistros As System.Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents numericRegistrosProcedimento As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnProcedimento As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbProcedimentos As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cbEspecialidades As System.Windows.Forms.ComboBox
    Friend WithEvents lbDescricaoProced As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FTPToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FTPToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents dtpData As DateTimePicker
    Friend WithEvents Label5 As Label
End Class
