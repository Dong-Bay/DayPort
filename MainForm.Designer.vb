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
        Me.pnlToolArea = New System.Windows.Forms.Panel()
        Me.lblSchedule = New System.Windows.Forms.LinkLabel()
        Me.lblPayDay = New System.Windows.Forms.LinkLabel()
        Me.lblWareki = New System.Windows.Forms.LinkLabel()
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
        'pnlToolArea
        '
        Me.pnlToolArea.Location = New System.Drawing.Point(0, 325)
        Me.pnlToolArea.Name = "pnlToolArea"
        Me.pnlToolArea.Size = New System.Drawing.Size(219, 150)
        Me.pnlToolArea.TabIndex = 3
        '
        'lblSchedule
        '
        Me.lblSchedule.ActiveLinkColor = System.Drawing.Color.LemonChiffon
        Me.lblSchedule.AutoSize = True
        Me.lblSchedule.Font = New System.Drawing.Font("MS UI Gothic", 7.0!)
        Me.lblSchedule.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lblSchedule.Location = New System.Drawing.Point(96, 478)
        Me.lblSchedule.Name = "lblSchedule"
        Me.lblSchedule.Size = New System.Drawing.Size(15, 10)
        Me.lblSchedule.TabIndex = 1
        Me.lblSchedule.TabStop = True
        Me.lblSchedule.Text = "●"
        '
        'lblPayDay
        '
        Me.lblPayDay.ActiveLinkColor = System.Drawing.Color.LemonChiffon
        Me.lblPayDay.AutoSize = True
        Me.lblPayDay.Font = New System.Drawing.Font("MS UI Gothic", 7.0!)
        Me.lblPayDay.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lblPayDay.Location = New System.Drawing.Point(108, 478)
        Me.lblPayDay.Name = "lblPayDay"
        Me.lblPayDay.Size = New System.Drawing.Size(15, 10)
        Me.lblPayDay.TabIndex = 2
        Me.lblPayDay.TabStop = True
        Me.lblPayDay.Text = "●"
        '
        'lblWareki
        '
        Me.lblWareki.ActiveLinkColor = System.Drawing.Color.LemonChiffon
        Me.lblWareki.AutoSize = True
        Me.lblWareki.Font = New System.Drawing.Font("MS UI Gothic", 7.0!)
        Me.lblWareki.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lblWareki.Location = New System.Drawing.Point(120, 478)
        Me.lblWareki.Name = "lblWareki"
        Me.lblWareki.Size = New System.Drawing.Size(15, 10)
        Me.lblWareki.TabIndex = 3
        Me.lblWareki.TabStop = True
        Me.lblWareki.Text = "●"
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(219, 490)
        Me.Controls.Add(Me.lblWareki)
        Me.Controls.Add(Me.lblPayDay)
        Me.Controls.Add(Me.lblSchedule)
        Me.Controls.Add(Me.pnlToolArea)
        Me.Controls.Add(Me.ListBoxAgenda)
        Me.Controls.Add(Me.labelFiscal)
        Me.Controls.Add(Me.MonthCalendar1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "MainForm"
        Me.Opacity = 0.92R
        Me.ShowInTaskbar = False
        Me.Text = "Form1"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents hoverTimer As Timer
    Friend WithEvents hideTimer As Timer
    Friend WithEvents MonthCalendar1 As MonthCalendar
    Friend WithEvents labelFiscal As Label
    Friend WithEvents ListBoxAgenda As ListBox
    Friend WithEvents pnlToolArea As Panel
    Friend WithEvents lblSchedule As LinkLabel
    Friend WithEvents lblPayDay As LinkLabel
    Friend WithEvents lblWareki As LinkLabel
End Class
