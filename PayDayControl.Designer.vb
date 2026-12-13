<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PayDayControl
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
        Me.components = New System.ComponentModel.Container()
        Me.paymentWithContract = New System.Windows.Forms.Label()
        Me.billingDateWithContract = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.billingDateWithoutContract = New System.Windows.Forms.Label()
        Me.LabelDate = New System.Windows.Forms.Label()
        Me.paymentWithoutContract = New System.Windows.Forms.Label()
        Me.copyText = New System.Windows.Forms.Label()
        Me.tmrCopyMessage = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'paymentWithContract
        '
        Me.paymentWithContract.AutoSize = True
        Me.paymentWithContract.Location = New System.Drawing.Point(70, 97)
        Me.paymentWithContract.Name = "paymentWithContract"
        Me.paymentWithContract.Size = New System.Drawing.Size(53, 12)
        Me.paymentWithContract.TabIndex = 15
        Me.paymentWithContract.Text = "入力値⇒"
        '
        'billingDateWithContract
        '
        Me.billingDateWithContract.AutoSize = True
        Me.billingDateWithContract.Location = New System.Drawing.Point(10, 77)
        Me.billingDateWithContract.Name = "billingDateWithContract"
        Me.billingDateWithContract.Size = New System.Drawing.Size(53, 12)
        Me.billingDateWithContract.TabIndex = 14
        Me.billingDateWithContract.Text = "25日後⇒"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 12)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "【支払日確認】"
        '
        'billingDateWithoutContract
        '
        Me.billingDateWithoutContract.AutoSize = True
        Me.billingDateWithoutContract.Location = New System.Drawing.Point(10, 32)
        Me.billingDateWithoutContract.Name = "billingDateWithoutContract"
        Me.billingDateWithoutContract.Size = New System.Drawing.Size(53, 12)
        Me.billingDateWithoutContract.TabIndex = 11
        Me.billingDateWithoutContract.Text = "15日後⇒"
        '
        'LabelDate
        '
        Me.LabelDate.AutoSize = True
        Me.LabelDate.Location = New System.Drawing.Point(88, 7)
        Me.LabelDate.Name = "LabelDate"
        Me.LabelDate.Size = New System.Drawing.Size(38, 12)
        Me.LabelDate.TabIndex = 10
        Me.LabelDate.Text = "Label2"
        '
        'paymentWithoutContract
        '
        Me.paymentWithoutContract.AutoSize = True
        Me.paymentWithoutContract.Location = New System.Drawing.Point(70, 52)
        Me.paymentWithoutContract.Name = "paymentWithoutContract"
        Me.paymentWithoutContract.Size = New System.Drawing.Size(53, 12)
        Me.paymentWithoutContract.TabIndex = 13
        Me.paymentWithoutContract.Text = "入力値⇒"
        '
        'copyText
        '
        Me.copyText.AutoSize = True
        Me.copyText.Location = New System.Drawing.Point(12, 124)
        Me.copyText.Name = "copyText"
        Me.copyText.Size = New System.Drawing.Size(0, 12)
        Me.copyText.TabIndex = 16
        '
        'tmrCopyMessage
        '
        '
        'PayDayControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.copyText)
        Me.Controls.Add(Me.paymentWithContract)
        Me.Controls.Add(Me.billingDateWithContract)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.billingDateWithoutContract)
        Me.Controls.Add(Me.LabelDate)
        Me.Controls.Add(Me.paymentWithoutContract)
        Me.Name = "PayDayControl"
        Me.Size = New System.Drawing.Size(219, 150)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents paymentWithContract As Label
    Friend WithEvents billingDateWithContract As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents billingDateWithoutContract As Label
    Friend WithEvents LabelDate As Label
    Friend WithEvents paymentWithoutContract As Label
    Friend WithEvents copyText As Label
    Friend WithEvents tmrCopyMessage As Timer
End Class
