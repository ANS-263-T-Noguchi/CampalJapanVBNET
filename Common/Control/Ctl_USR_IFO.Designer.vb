<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ctl_USR_IFO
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
        Me.GcLabel1 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_User = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_登録情報 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_登録ユーザー情報 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_登録日時 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_更新ユーザー情報 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_更新情報 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_更新日時 = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcLabel2 = New GrapeCity.Win.Buttons.GcLabel()
        Me.SuspendLayout()
        '
        'GcLabel1
        '
        Me.GcLabel1.BackColor = System.Drawing.SystemColors.WindowText
        Me.GcLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GcLabel1.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.GcLabel1.ForeColor = System.Drawing.SystemColors.Window
        Me.GcLabel1.Location = New System.Drawing.Point(0, 0)
        Me.GcLabel1.Name = "GcLabel1"
        Me.GcLabel1.Size = New System.Drawing.Size(102, 25)
        Me.GcLabel1.TabIndex = 0
        Me.GcLabel1.Text = "ユーザーID"
        Me.GcLabel1.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.GcLabel1.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_User
        '
        Me.LBL_User.BackColor = System.Drawing.SystemColors.Info
        Me.LBL_User.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_User.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_User.Location = New System.Drawing.Point(102, 0)
        Me.LBL_User.Name = "LBL_User"
        Me.LBL_User.Size = New System.Drawing.Size(154, 25)
        Me.LBL_User.TabIndex = 1
        Me.LBL_User.Text = "XXXXX:XXXXXXXX10"
        Me.LBL_User.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_User.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_登録情報
        '
        Me.LBL_登録情報.BackColor = System.Drawing.SystemColors.WindowText
        Me.LBL_登録情報.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_登録情報.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_登録情報.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_登録情報.Location = New System.Drawing.Point(256, 0)
        Me.LBL_登録情報.Name = "LBL_登録情報"
        Me.LBL_登録情報.Size = New System.Drawing.Size(94, 25)
        Me.LBL_登録情報.TabIndex = 2
        Me.LBL_登録情報.Text = "登録情報"
        Me.LBL_登録情報.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_登録情報.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_登録ユーザー情報
        '
        Me.LBL_登録ユーザー情報.BackColor = System.Drawing.SystemColors.Info
        Me.LBL_登録ユーザー情報.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_登録ユーザー情報.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_登録ユーザー情報.Location = New System.Drawing.Point(350, 0)
        Me.LBL_登録ユーザー情報.Name = "LBL_登録ユーザー情報"
        Me.LBL_登録ユーザー情報.Size = New System.Drawing.Size(154, 25)
        Me.LBL_登録ユーザー情報.TabIndex = 3
        Me.LBL_登録ユーザー情報.Text = "XXXXXX:XXXXXXXX10"
        Me.LBL_登録ユーザー情報.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_登録ユーザー情報.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_登録日時
        '
        Me.LBL_登録日時.BackColor = System.Drawing.SystemColors.Info
        Me.LBL_登録日時.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_登録日時.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_登録日時.Location = New System.Drawing.Point(503, 0)
        Me.LBL_登録日時.Name = "LBL_登録日時"
        Me.LBL_登録日時.Size = New System.Drawing.Size(174, 25)
        Me.LBL_登録日時.TabIndex = 4
        Me.LBL_登録日時.Text = "yyyy/MM/dd HH:mm:ss"
        Me.LBL_登録日時.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_登録日時.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_更新ユーザー情報
        '
        Me.LBL_更新ユーザー情報.BackColor = System.Drawing.SystemColors.Info
        Me.LBL_更新ユーザー情報.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_更新ユーザー情報.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_更新ユーザー情報.Location = New System.Drawing.Point(798, 0)
        Me.LBL_更新ユーザー情報.Name = "LBL_更新ユーザー情報"
        Me.LBL_更新ユーザー情報.Size = New System.Drawing.Size(156, 25)
        Me.LBL_更新ユーザー情報.TabIndex = 6
        Me.LBL_更新ユーザー情報.Text = "XXXXXX:XXXXXXXX10"
        Me.LBL_更新ユーザー情報.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_更新ユーザー情報.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_更新情報
        '
        Me.LBL_更新情報.BackColor = System.Drawing.SystemColors.WindowText
        Me.LBL_更新情報.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_更新情報.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_更新情報.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_更新情報.Location = New System.Drawing.Point(677, 0)
        Me.LBL_更新情報.Name = "LBL_更新情報"
        Me.LBL_更新情報.Size = New System.Drawing.Size(121, 25)
        Me.LBL_更新情報.TabIndex = 5
        Me.LBL_更新情報.Text = "更新情報"
        Me.LBL_更新情報.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_更新情報.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_更新日時
        '
        Me.LBL_更新日時.BackColor = System.Drawing.SystemColors.Info
        Me.LBL_更新日時.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_更新日時.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.LBL_更新日時.Location = New System.Drawing.Point(953, 0)
        Me.LBL_更新日時.Name = "LBL_更新日時"
        Me.LBL_更新日時.Size = New System.Drawing.Size(156, 25)
        Me.LBL_更新日時.TabIndex = 7
        Me.LBL_更新日時.Text = "yyyy/MM/dd HH:mm:ss"
        Me.LBL_更新日時.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_更新日時.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'GcLabel2
        '
        Me.GcLabel2.BackColor = System.Drawing.SystemColors.Info
        Me.GcLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GcLabel2.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.GcLabel2.Location = New System.Drawing.Point(1108, 0)
        Me.GcLabel2.Name = "GcLabel2"
        Me.GcLabel2.Size = New System.Drawing.Size(275, 25)
        Me.GcLabel2.TabIndex = 8
        Me.GcLabel2.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.GcLabel2.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'Ctl_USR_IFO
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GcLabel2)
        Me.Controls.Add(Me.LBL_更新日時)
        Me.Controls.Add(Me.LBL_更新ユーザー情報)
        Me.Controls.Add(Me.LBL_更新情報)
        Me.Controls.Add(Me.LBL_登録日時)
        Me.Controls.Add(Me.LBL_登録ユーザー情報)
        Me.Controls.Add(Me.LBL_登録情報)
        Me.Controls.Add(Me.LBL_User)
        Me.Controls.Add(Me.GcLabel1)
        Me.Name = "Ctl_USR_IFO"
        Me.Size = New System.Drawing.Size(1366, 25)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GcLabel1 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_User As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_登録情報 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_登録ユーザー情報 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_登録日時 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_更新ユーザー情報 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_更新情報 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_更新日時 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents GcLabel2 As GrapeCity.Win.Buttons.GcLabel

End Class
