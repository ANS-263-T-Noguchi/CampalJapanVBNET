<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ctl_MOD_IFO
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
        Me.LBL_User = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_MODE = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.SuspendLayout()
        '
        'LBL_User
        '
        Me.LBL_User.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.LBL_User.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_User.Dock = System.Windows.Forms.DockStyle.Right
        Me.LBL_User.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_User.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_User.Location = New System.Drawing.Point(643, 0)
        Me.LBL_User.Name = "LBL_User"
        Me.LBL_User.Size = New System.Drawing.Size(359, 25)
        Me.LBL_User.TabIndex = 278
        Me.LBL_User.Text = "XXXX5XXXX10:    XXXX5XXXX10XXXX15XXXX20"
        Me.LBL_User.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_User.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_MODE
        '
        Me.LBL_MODE.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.LBL_MODE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_MODE.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LBL_MODE.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_MODE.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_MODE.Location = New System.Drawing.Point(0, 0)
        Me.LBL_MODE.Name = "LBL_MODE"
        Me.LBL_MODE.Size = New System.Drawing.Size(643, 25)
        Me.LBL_MODE.TabIndex = 279
        Me.LBL_MODE.Text = "処理モード"
        Me.LBL_MODE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_MODE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_DAY
        '
        Me.LBL_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.LBL_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_DAY.Dock = System.Windows.Forms.DockStyle.Right
        Me.LBL_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_DAY.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_DAY.Location = New System.Drawing.Point(1002, 0)
        Me.LBL_DAY.Name = "LBL_DAY"
        Me.LBL_DAY.Size = New System.Drawing.Size(120, 25)
        Me.LBL_DAY.TabIndex = 280
        Me.LBL_DAY.Text = "yyyy/MM/dd"
        Me.LBL_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'Ctl_MOD_IFO
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.Controls.Add(Me.LBL_MODE)
        Me.Controls.Add(Me.LBL_User)
        Me.Controls.Add(Me.LBL_DAY)
        Me.Name = "Ctl_MOD_IFO"
        Me.Size = New System.Drawing.Size(1122, 25)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LBL_User As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_MODE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_DAY As GrapeCity.Win.Buttons.GcLabel

End Class
