<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_CODEHELPER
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
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Me.LST_VIW = New System.Windows.Forms.ListView()
        Me.GcContainer1 = New GrapeCity.Win.Containers.GcContainer()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.LBL_LST_MSG = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'LST_VIW
        '
        Me.LST_VIW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LST_VIW.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LST_VIW.FullRowSelect = True
        Me.LST_VIW.GridLines = True
        Me.LST_VIW.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.LST_VIW.Location = New System.Drawing.Point(0, 73)
        Me.LST_VIW.Name = "LST_VIW"
        Me.LST_VIW.Size = New System.Drawing.Size(369, 455)
        Me.LST_VIW.TabIndex = 8
        Me.LST_VIW.TabStop = False
        Me.LST_VIW.UseCompatibleStateImageBehavior = False
        Me.LST_VIW.View = System.Windows.Forms.View.Details
        '
        'GcContainer1
        '
        Me.GcContainer1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.GcContainer1.Controls.Add(Me.DSP_TITLE)
        Me.GcContainer1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GcContainer1.Location = New System.Drawing.Point(0, 0)
        Me.GcContainer1.Name = "GcContainer1"
        Me.GcContainer1.Size = New System.Drawing.Size(369, 32)
        Me.GcContainer1.TabIndex = 9
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.DSP_TITLE.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(0, 0)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect2
        Me.DSP_TITLE.Size = New System.Drawing.Size(369, 32)
        Me.DSP_TITLE.TabIndex = 278
        Me.DSP_TITLE.Text = "入庫入力"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'FNC_KEY
        '
        Me.FNC_KEY.KeySets.Remove("Default")
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "F1 新規", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "F2 修正", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "F3 削除", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "F4 項目参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, True, System.Drawing.Color.Empty, -1, "F9 選択", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F12 戻る", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, -1, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 528)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(369, 32)
        Me.FNC_KEY.TabIndex = 10
        Me.FNC_KEY.TabStop = False
        '
        'LBL_LST_MSG
        '
        Me.LBL_LST_MSG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_LST_MSG.Dock = System.Windows.Forms.DockStyle.Top
        Me.LBL_LST_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_LST_MSG.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_LST_MSG.Location = New System.Drawing.Point(0, 32)
        Me.LBL_LST_MSG.Name = "LBL_LST_MSG"
        Me.LBL_LST_MSG.Size = New System.Drawing.Size(369, 41)
        Me.LBL_LST_MSG.TabIndex = 494
        Me.LBL_LST_MSG.Text = "以下に検索結果を表示します。"
        Me.LBL_LST_MSG.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_LST_MSG.TextVAlign = GrapeCity.Win.Common.TextVAlign.Top
        '
        'FRM_CODEHELPER
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(369, 560)
        Me.Controls.Add(Me.LST_VIW)
        Me.Controls.Add(Me.LBL_LST_MSG)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.GcContainer1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FRM_CODEHELPER"
        Me.Text = "FRM_CODEHELPER"
        Me.GcContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LST_VIW As System.Windows.Forms.ListView
    Friend WithEvents GcContainer1 As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents LBL_LST_MSG As GrapeCity.Win.Buttons.GcLabel
End Class
