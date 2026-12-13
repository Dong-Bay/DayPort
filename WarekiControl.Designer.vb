<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WarekiControl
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
        Me.lstWareki = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lstWareki
        '
        Me.lstWareki.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.lstWareki.FormattingEnabled = True
        Me.lstWareki.ItemHeight = 12
        Me.lstWareki.Location = New System.Drawing.Point(3, 24)
        Me.lstWareki.Name = "lstWareki"
        Me.lstWareki.Size = New System.Drawing.Size(213, 124)
        Me.lstWareki.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 12)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "【和暦早見表】"
        '
        'WarekiControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lstWareki)
        Me.Name = "WarekiControl"
        Me.Size = New System.Drawing.Size(219, 150)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstWareki As ListBox
    Friend WithEvents Label1 As Label
End Class
