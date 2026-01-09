<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Wait
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナで必要です。
    Private components As System.ComponentModel.IContainer 'グループ化できるコントロール⇒コンテナ

    'メモ: 以下のプロシージャは Windows フォーム デザイナで必要です。
    'Windows フォーム デザイナを使用して変更できます。  
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LBL_MSG = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'LBL_MSG
        '
        Me.LBL_MSG.BackColor = System.Drawing.Color.White
        Me.LBL_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_MSG.ForeColor = System.Drawing.Color.Navy
        Me.LBL_MSG.Location = New System.Drawing.Point(0, 0)
        Me.LBL_MSG.Name = "LBL_MSG"
        Me.LBL_MSG.Size = New System.Drawing.Size(352, 24)
        Me.LBL_MSG.TabIndex = 10000
        Me.LBL_MSG.Text = "メッセージ"
        Me.LBL_MSG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Frm_Wait
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit '画面や表示領域の広さに合わせて自動的に拡大・縮小する　クラスの親の従う
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(352, 22)
        Me.Controls.Add(Me.LBL_MSG)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Wait"
        Me.Opacity = 0.8
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "暫くお待ち下さい・・・"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LBL_MSG As System.Windows.Forms.Label
End Class
