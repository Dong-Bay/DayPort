<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScheduleControl
    Inherits System.Windows.Forms.UserControl

    'UserControl はコンポーネント一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnCreate = New System.Windows.Forms.Button()
        Me.txtEnd = New System.Windows.Forms.TextBox()
        Me.txtStart = New System.Windows.Forms.TextBox()
        Me.allDayCheck = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LabelDate = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(14, 120)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(62, 23)
        Me.btnExport.TabIndex = 19
        Me.btnExport.Text = "ICS出力"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Location = New System.Drawing.Point(159, 120)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(48, 23)
        Me.btnCreate.TabIndex = 17
        Me.btnCreate.Text = "作成"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'txtEnd
        '
        Me.txtEnd.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtEnd.Location = New System.Drawing.Point(168, 95)
        Me.txtEnd.Name = "txtEnd"
        Me.txtEnd.Size = New System.Drawing.Size(40, 19)
        Me.txtEnd.TabIndex = 16
        '
        'txtStart
        '
        Me.txtStart.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtStart.Location = New System.Drawing.Point(66, 95)
        Me.txtStart.MaxLength = 4
        Me.txtStart.Name = "txtStart"
        Me.txtStart.Size = New System.Drawing.Size(40, 19)
        Me.txtStart.TabIndex = 14
        '
        'allDayCheck
        '
        Me.allDayCheck.AutoSize = True
        Me.allDayCheck.Location = New System.Drawing.Point(159, 26)
        Me.allDayCheck.Name = "allDayCheck"
        Me.allDayCheck.Size = New System.Drawing.Size(48, 16)
        Me.allDayCheck.TabIndex = 11
        Me.allDayCheck.Text = "終日"
        Me.allDayCheck.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(143, 12)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "【カレンダースケジュール作成】"
        '
        'txtTitle
        '
        Me.txtTitle.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.txtTitle.Location = New System.Drawing.Point(10, 62)
        Me.txtTitle.Multiline = True
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(199, 30)
        Me.txtTitle.TabIndex = 13
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 12)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "件名："
        '
        'LabelDate
        '
        Me.LabelDate.AutoSize = True
        Me.LabelDate.Location = New System.Drawing.Point(10, 27)
        Me.LabelDate.Name = "LabelDate"
        Me.LabelDate.Size = New System.Drawing.Size(38, 12)
        Me.LabelDate.TabIndex = 10
        Me.LabelDate.Text = "Label2"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 98)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 12)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "開始時刻："
        '
        'ScheduleControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.txtEnd)
        Me.Controls.Add(Me.txtStart)
        Me.Controls.Add(Me.allDayCheck)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtTitle)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.LabelDate)
        Me.Controls.Add(Me.Label4)
        Me.Name = "ScheduleControl"
        Me.Size = New System.Drawing.Size(219, 150)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExport As Button
    Friend WithEvents btnCreate As Button
    Friend WithEvents txtEnd As TextBox
    Friend WithEvents txtStart As TextBox
    Friend WithEvents allDayCheck As CheckBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents LabelDate As Label
    Friend WithEvents Label4 As Label
End Class
