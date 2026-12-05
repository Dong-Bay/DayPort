<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.hoverTimer = New System.Windows.Forms.Timer(Me.components)
        Me.hideTimer = New System.Windows.Forms.Timer(Me.components)
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar()
        Me.labelFiscal = New System.Windows.Forms.Label()
        Me.ListBoxAgenda = New System.Windows.Forms.ListBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnCreate = New System.Windows.Forms.Button()
        Me.txtEnd = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtStart = New System.Windows.Forms.TextBox()
        Me.allDayCheck = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LabelDate = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'hoverTimer
        '
        '
        'hideTimer
        '
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Location = New System.Drawing.Point(10, 7)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 0
        Me.MonthCalendar1.TabStop = False
        '
        'labelFiscal
        '
        Me.labelFiscal.AutoSize = True
        Me.labelFiscal.Location = New System.Drawing.Point(8, 309)
        Me.labelFiscal.Name = "labelFiscal"
        Me.labelFiscal.Size = New System.Drawing.Size(38, 12)
        Me.labelFiscal.TabIndex = 1
        Me.labelFiscal.Text = "Label1"
        '
        'ListBoxAgenda
        '
        Me.ListBoxAgenda.FormattingEnabled = True
        Me.ListBoxAgenda.HorizontalScrollbar = True
        Me.ListBoxAgenda.ItemHeight = 12
        Me.ListBoxAgenda.Location = New System.Drawing.Point(10, 170)
        Me.ListBoxAgenda.Name = "ListBoxAgenda"
        Me.ListBoxAgenda.Size = New System.Drawing.Size(199, 136)
        Me.ListBoxAgenda.TabIndex = 2
        Me.ListBoxAgenda.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Panel1.Controls.Add(Me.btnExport)
        Me.Panel1.Controls.Add(Me.btnCreate)
        Me.Panel1.Controls.Add(Me.txtEnd)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtStart)
        Me.Panel1.Controls.Add(Me.allDayCheck)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtTitle)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.LabelDate)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(5, 330)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(209, 150)
        Me.Panel1.TabIndex = 4
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(9, 120)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(92, 23)
        Me.btnExport.TabIndex = 9
        Me.btnExport.Text = "ICS出力＆クリア"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Location = New System.Drawing.Point(154, 120)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(48, 23)
        Me.btnCreate.TabIndex = 5
        Me.btnCreate.Text = "作成"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'txtEnd
        '
        Me.txtEnd.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtEnd.Location = New System.Drawing.Point(163, 95)
        Me.txtEnd.Name = "txtEnd"
        Me.txtEnd.Size = New System.Drawing.Size(40, 19)
        Me.txtEnd.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(107, 98)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 12)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "終了時刻："
        '
        'txtStart
        '
        Me.txtStart.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtStart.Location = New System.Drawing.Point(61, 95)
        Me.txtStart.MaxLength = 4
        Me.txtStart.Name = "txtStart"
        Me.txtStart.Size = New System.Drawing.Size(40, 19)
        Me.txtStart.TabIndex = 3
        '
        'allDayCheck
        '
        Me.allDayCheck.AutoSize = True
        Me.allDayCheck.Location = New System.Drawing.Point(154, 26)
        Me.allDayCheck.Name = "allDayCheck"
        Me.allDayCheck.Size = New System.Drawing.Size(48, 16)
        Me.allDayCheck.TabIndex = 1
        Me.allDayCheck.Text = "終日"
        Me.allDayCheck.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(7, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(143, 12)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "【カレンダースケジュール作成】"
        '
        'txtTitle
        '
        Me.txtTitle.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.txtTitle.Location = New System.Drawing.Point(5, 62)
        Me.txtTitle.Multiline = True
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(199, 30)
        Me.txtTitle.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 12)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "件名："
        '
        'LabelDate
        '
        Me.LabelDate.AutoSize = True
        Me.LabelDate.Location = New System.Drawing.Point(5, 27)
        Me.LabelDate.Name = "LabelDate"
        Me.LabelDate.Size = New System.Drawing.Size(38, 12)
        Me.LabelDate.TabIndex = 0
        Me.LabelDate.Text = "Label2"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(5, 98)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 12)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "開始時刻："
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(219, 485)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ListBoxAgenda)
        Me.Controls.Add(Me.labelFiscal)
        Me.Controls.Add(Me.MonthCalendar1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "MainForm"
        Me.Opacity = 0.92R
        Me.ShowInTaskbar = False
        Me.Text = "Form1"
        Me.TopMost = True
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents hoverTimer As Timer
    Friend WithEvents hideTimer As Timer
    Friend WithEvents MonthCalendar1 As MonthCalendar
    Friend WithEvents labelFiscal As Label
    Friend WithEvents ListBoxAgenda As ListBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LabelDate As Label
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtStart As TextBox
    Friend WithEvents allDayCheck As CheckBox
    Friend WithEvents txtEnd As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnCreate As Button
    Friend WithEvents btnExport As Button
End Class
