<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_M101_U01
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
        Me.components = New System.ComponentModel.Container()
        Dim ShadowEffect1 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_M101_U01))
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.Tmp_在庫報告データ取込1 = New CampalApp.tmp_在庫報告データ取込()
        Me.BTN_CSV1 = New System.Windows.Forms.Button()
        Me.TXT_CSV1 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_CSV1 = New GrapeCity.Win.Buttons.GcLabel()
        Me.BTN_CSV2 = New System.Windows.Forms.Button()
        Me.TXT_CSV2 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_CSV2 = New GrapeCity.Win.Buttons.GcLabel()
        Me.CHK01 = New System.Windows.Forms.CheckBox()
        Me.CHK02 = New System.Windows.Forms.CheckBox()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CSV1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CSV2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PNL_Header
        '
        Me.PNL_Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.PNL_Header.Controls.Add(Me.Ctl_MOD_IFO1)
        Me.PNL_Header.Controls.Add(Me.DSP_TITLE)
        Me.PNL_Header.Dock = System.Windows.Forms.DockStyle.Top
        Me.PNL_Header.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PNL_Header.Location = New System.Drawing.Point(0, 0)
        Me.PNL_Header.Name = "PNL_Header"
        Me.PNL_Header.Size = New System.Drawing.Size(1350, 35)
        Me.PNL_Header.TabIndex = 279
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Ctl_MOD_IFO1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(586, 0)
        Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
        Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(764, 35)
        Me.Ctl_MOD_IFO1.TabIndex = 278
        Me.Ctl_MOD_IFO1.TabStop = False
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(2, 1)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect1
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 34)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "商品データ　アップロード"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'STT_MSG
        '
        Me.STT_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.STT_MSG.Location = New System.Drawing.Point(0, 649)
        Me.STT_MSG.Name = "STT_MSG"
        Me.STT_MSG.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.ERR, Me.MSG})
        Me.STT_MSG.ShowPanels = True
        Me.STT_MSG.Size = New System.Drawing.Size(1350, 18)
        Me.STT_MSG.SizingGrip = False
        Me.STT_MSG.TabIndex = 314
        '
        'ERR
        '
        Me.ERR.BorderStyle = System.Windows.Forms.StatusBarPanelBorderStyle.None
        Me.ERR.Icon = CType(resources.GetObject("ERR.Icon"), System.Drawing.Icon)
        Me.ERR.MinWidth = 0
        Me.ERR.Name = "ERR"
        Me.ERR.ToolTipText = "エラー"
        Me.ERR.Width = 20
        '
        'MSG
        '
        Me.MSG.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Spring
        Me.MSG.Name = "MSG"
        Me.MSG.Text = "ここにメッセージを表示します"
        Me.MSG.Width = 1330
        '
        'FNC_KEY
        '
        Me.FNC_KEY.KeySets.Remove("Default")
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, False, System.Drawing.Color.Empty, -1, "", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 617)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1350, 32)
        Me.FNC_KEY.TabIndex = 11
        Me.FNC_KEY.TabStop = False
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'BTN_CSV1
        '
        Me.BTN_CSV1.Enabled = False
        Me.BTN_CSV1.Location = New System.Drawing.Point(1072, 100)
        Me.BTN_CSV1.Name = "BTN_CSV1"
        Me.BTN_CSV1.Size = New System.Drawing.Size(41, 22)
        Me.BTN_CSV1.TabIndex = 2
        Me.BTN_CSV1.Text = "・・・"
        Me.BTN_CSV1.UseVisualStyleBackColor = True
        '
        'TXT_CSV1
        '
        Me.TXT_CSV1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_CSV1.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_CSV1.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.TXT_CSV1.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_CSV1.Enabled = False
        Me.TXT_CSV1.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_CSV1.HighlightText = True
        Me.TXT_CSV1.Location = New System.Drawing.Point(295, 100)
        Me.TXT_CSV1.Name = "TXT_CSV1"
        Me.TXT_CSV1.ReadOnly = True
        Me.TXT_CSV1.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.TXT_CSV1.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_CSV1.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_CSV1.Size = New System.Drawing.Size(776, 22)
        Me.TXT_CSV1.TabIndex = 1
        Me.TXT_CSV1.TabStop = False
        Me.TXT_CSV1.Text = "XXXX5XXX10XXX15XXX20XXX25XXX30XXX35XXX40XXX45XXX50XXX55XXX60XXX65XXX70XXX75XXX80X" & _
    "XX85XXX90XX100"
        '
        'LBL_CSV1
        '
        Me.LBL_CSV1.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_CSV1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_CSV1.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_CSV1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_CSV1.Location = New System.Drawing.Point(164, 100)
        Me.LBL_CSV1.Name = "LBL_CSV1"
        Me.LBL_CSV1.ShadowEffect = ShadowEffect2
        Me.LBL_CSV1.Size = New System.Drawing.Size(129, 22)
        Me.LBL_CSV1.TabIndex = 0
        Me.LBL_CSV1.Text = "商品マスタCSV"
        Me.LBL_CSV1.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_CSV1.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'BTN_CSV2
        '
        Me.BTN_CSV2.Enabled = False
        Me.BTN_CSV2.Location = New System.Drawing.Point(1072, 125)
        Me.BTN_CSV2.Name = "BTN_CSV2"
        Me.BTN_CSV2.Size = New System.Drawing.Size(41, 22)
        Me.BTN_CSV2.TabIndex = 317
        Me.BTN_CSV2.Text = "・・・"
        Me.BTN_CSV2.UseVisualStyleBackColor = True
        '
        'TXT_CSV2
        '
        Me.TXT_CSV2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_CSV2.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_CSV2.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.TXT_CSV2.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_CSV2.Enabled = False
        Me.TXT_CSV2.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_CSV2.HighlightText = True
        Me.TXT_CSV2.Location = New System.Drawing.Point(295, 125)
        Me.TXT_CSV2.Name = "TXT_CSV2"
        Me.TXT_CSV2.ReadOnly = True
        Me.TXT_CSV2.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.TXT_CSV2.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_CSV2.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_CSV2.Size = New System.Drawing.Size(776, 22)
        Me.TXT_CSV2.TabIndex = 316
        Me.TXT_CSV2.TabStop = False
        Me.TXT_CSV2.Text = "XXXX5XXX10XXX15XXX20XXX25XXX30XXX35XXX40XXX45XXX50XXX55XXX60XXX65XXX70XXX75XXX80X" & _
    "XX85XXX90XX100"
        '
        'LBL_CSV2
        '
        Me.LBL_CSV2.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_CSV2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_CSV2.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_CSV2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_CSV2.Location = New System.Drawing.Point(164, 125)
        Me.LBL_CSV2.Name = "LBL_CSV2"
        Me.LBL_CSV2.ShadowEffect = ShadowEffect3
        Me.LBL_CSV2.Size = New System.Drawing.Size(129, 22)
        Me.LBL_CSV2.TabIndex = 315
        Me.LBL_CSV2.Text = "商品カタログCSV"
        Me.LBL_CSV2.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_CSV2.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'CHK01
        '
        Me.CHK01.AutoSize = True
        Me.CHK01.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CHK01.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CHK01.Location = New System.Drawing.Point(143, 106)
        Me.CHK01.Name = "CHK01"
        Me.CHK01.Size = New System.Drawing.Size(15, 14)
        Me.CHK01.TabIndex = 318
        Me.CHK01.UseVisualStyleBackColor = True
        '
        'CHK02
        '
        Me.CHK02.AutoSize = True
        Me.CHK02.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CHK02.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CHK02.Location = New System.Drawing.Point(143, 128)
        Me.CHK02.Name = "CHK02"
        Me.CHK02.Size = New System.Drawing.Size(15, 14)
        Me.CHK02.TabIndex = 319
        Me.CHK02.UseVisualStyleBackColor = True
        '
        'frm_CC_M101_U01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.CHK02)
        Me.Controls.Add(Me.CHK01)
        Me.Controls.Add(Me.BTN_CSV2)
        Me.Controls.Add(Me.TXT_CSV2)
        Me.Controls.Add(Me.LBL_CSV2)
        Me.Controls.Add(Me.BTN_CSV1)
        Me.Controls.Add(Me.TXT_CSV1)
        Me.Controls.Add(Me.LBL_CSV1)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CC_M101_U01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "商品データ　アップロード"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CSV1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CSV2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PNL_Header As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents Ctl_MOD_IFO1 As Common.Ctl_MOD_IFO
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents STT_MSG As System.Windows.Forms.StatusBar
    Friend WithEvents ERR As System.Windows.Forms.StatusBarPanel
    Friend WithEvents MSG As System.Windows.Forms.StatusBarPanel
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents Ime1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton9 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton8 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents BTN_CSV1 As System.Windows.Forms.Button
    Friend WithEvents TXT_CSV1 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_CSV1 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents Tmp_在庫報告データ取込1 As tmp_在庫報告データ取込
    Friend WithEvents BTN_CSV2 As System.Windows.Forms.Button
    Friend WithEvents TXT_CSV2 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_CSV2 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents CHK01 As System.Windows.Forms.CheckBox
    Friend WithEvents CHK02 As System.Windows.Forms.CheckBox
End Class
