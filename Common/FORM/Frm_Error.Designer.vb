<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Error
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

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LST_ErrorList = New System.Windows.Forms.ListView()
        Me.SuspendLayout()
        '
        'LST_ErrorList
        '
        Me.LST_ErrorList.BackColor = System.Drawing.SystemColors.Control
        Me.LST_ErrorList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LST_ErrorList.Cursor = System.Windows.Forms.Cursors.Default
        Me.LST_ErrorList.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!)
        Me.LST_ErrorList.FullRowSelect = True
        Me.LST_ErrorList.GridLines = True
        Me.LST_ErrorList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.LST_ErrorList.Location = New System.Drawing.Point(0, 0)
        Me.LST_ErrorList.MultiSelect = False
        Me.LST_ErrorList.Name = "LST_ErrorList"
        Me.LST_ErrorList.Size = New System.Drawing.Size(496, 347)
        Me.LST_ErrorList.TabIndex = 197
        Me.LST_ErrorList.TabStop = False
        Me.LST_ErrorList.UseCompatibleStateImageBehavior = False
        Me.LST_ErrorList.View = System.Windows.Forms.View.Details
        '
        'Frm_Error
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(496, 347)
        Me.Controls.Add(Me.LST_ErrorList)
        Me.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Error"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "エラー"
        Me.TopMost = True
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LST_ErrorList As System.Windows.Forms.ListView
End Class
