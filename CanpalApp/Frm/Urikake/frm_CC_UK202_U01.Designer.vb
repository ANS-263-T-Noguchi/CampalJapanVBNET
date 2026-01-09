<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_UK202_U01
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_UK202_U01))
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField()
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField()
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField()
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField()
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
        Me.TXT_締め年月 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton()
        Me.CMB_処理区分 = New Common.LibraryComboBox()
        Me.DropDownButton5 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.LBL_締め年月 = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcLabel20 = New GrapeCity.Win.Buttons.GcLabel()
        Me.SHT_明細 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_月次締更新1 = New CampalApp.tmp_月次締更新()
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_締め年月, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CMB_処理区分, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.Text = "売掛月次更新"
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
        Me.FNC_KEY.TabIndex = 355
        Me.FNC_KEY.TabStop = False
        '
        'TXT_締め年月
        '
        Me.TXT_締め年月.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_締め年月.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.TXT_締め年月.DisabledBackColor = System.Drawing.SystemColors.Window
        Me.TXT_締め年月.DisabledForeColor = System.Drawing.SystemColors.WindowText
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        Me.TXT_締め年月.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1})
        Me.TXT_締め年月.DropDownCalendar.CalendarType = GrapeCity.Win.Editors.CalendarType.YearMonth
        Me.TXT_締め年月.Enabled = False
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        Me.TXT_締め年月.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1})
        Me.TXT_締め年月.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_締め年月.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_締め年月.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_締め年月.Location = New System.Drawing.Point(168, 63)
        Me.TXT_締め年月.Name = "TXT_締め年月"
        Me.GcShortcut1.SetShortcuts(Me.TXT_締め年月, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.Space}, New Object() {CType(Me.TXT_締め年月, Object)}, New String() {"SwitchDropDown"}))
        Me.TXT_締め年月.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.TXT_締め年月.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_締め年月.Size = New System.Drawing.Size(95, 22)
        Me.TXT_締め年月.Spin.AllowSpin = False
        Me.TXT_締め年月.Spin.SpinOnKeys = False
        Me.TXT_締め年月.Spin.SpinOnWheel = False
        Me.TXT_締め年月.TabIndex = 1064
        Me.TXT_締め年月.Value = New Date(2015, 9, 24, 0, 0, 0, 0)
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'CMB_処理区分
        '
        Me.CMB_処理区分.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CMB_処理区分.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.CMB_処理区分.DisabledBackColor = System.Drawing.SystemColors.Window
        Me.CMB_処理区分.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.CMB_処理区分.Division = ""
        Me.CMB_処理区分.DropDown.AutoWidth = True
        Me.CMB_処理区分.Enabled = False
        Me.CMB_処理区分.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.CMB_処理区分.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CMB_処理区分.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.CMB_処理区分.IsSystemLibrary = False
        Me.CMB_処理区分.ListDisabledItemStyle.BackColor = System.Drawing.SystemColors.Window
        Me.CMB_処理区分.ListDisabledItemStyle.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CMB_処理区分.ListHeaderPane.Height = 23
        Me.CMB_処理区分.ListHeaderPane.Visible = False
        Me.CMB_処理区分.Location = New System.Drawing.Point(168, 40)
        Me.CMB_処理区分.Name = "CMB_処理区分"
        Me.GcShortcut1.SetShortcuts(Me.CMB_処理区分, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.F2, CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.[Return]), System.Windows.Forms.Keys)}, New Object() {CType(Me.CMB_処理区分, Object), CType(Me.CMB_処理区分, Object)}, New String() {"ShortcutClear", "ApplyRecommendedValue"}))
        Me.CMB_処理区分.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton5})
        Me.CMB_処理区分.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.CMB_処理区分.Size = New System.Drawing.Size(190, 22)
        Me.CMB_処理区分.TabIndex = 1066
        Me.CMB_処理区分.Value = ""
        '
        'DropDownButton5
        '
        Me.DropDownButton5.Name = "DropDownButton5"
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'LBL_締め年月
        '
        Me.LBL_締め年月.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_締め年月.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_締め年月.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_締め年月.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_締め年月.Location = New System.Drawing.Point(19, 63)
        Me.LBL_締め年月.Name = "LBL_締め年月"
        Me.LBL_締め年月.ShadowEffect = ShadowEffect2
        Me.LBL_締め年月.Size = New System.Drawing.Size(148, 22)
        Me.LBL_締め年月.TabIndex = 1062
        Me.LBL_締め年月.Text = "締年月"
        Me.LBL_締め年月.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_締め年月.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'GcLabel20
        '
        Me.GcLabel20.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.GcLabel20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GcLabel20.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.GcLabel20.ForeColor = System.Drawing.SystemColors.WindowText
        Me.GcLabel20.Location = New System.Drawing.Point(19, 40)
        Me.GcLabel20.Name = "GcLabel20"
        Me.GcLabel20.ShadowEffect = ShadowEffect3
        Me.GcLabel20.Size = New System.Drawing.Size(148, 22)
        Me.GcLabel20.TabIndex = 1057
        Me.GcLabel20.Text = "処理区分"
        Me.GcLabel20.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.GcLabel20.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'SHT_明細
        '
        Me.SHT_明細.AllowClipboard = False
        Me.SHT_明細.AllowUserToAddRows = False
        Me.SHT_明細.AllowUserToDeleteRows = False
        Me.SHT_明細.AllowUserToResize = False
        Me.SHT_明細.AllowUserToZoom = False
        Me.SHT_明細.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SHT_明細.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SHT_明細.ClipboardCopyMode = GrapeCity.Win.MultiRow.ClipboardCopyMode.Disable
        Me.SHT_明細.HideSelection = True
        Me.SHT_明細.Location = New System.Drawing.Point(19, 89)
        Me.SHT_明細.Name = "SHT_明細"
        Me.SHT_明細.RowCount = 25
        Me.SHT_明細.Size = New System.Drawing.Size(675, 523)
        Me.SHT_明細.SplitMode = GrapeCity.Win.MultiRow.SplitMode.None
        Me.SHT_明細.TabIndex = 2
        Me.SHT_明細.Template = Me.Tmp_月次締更新1
        Me.SHT_明細.Text = "GcMultiRow1"
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'frm_CC_UK202_U01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.CMB_処理区分)
        Me.Controls.Add(Me.TXT_締め年月)
        Me.Controls.Add(Me.SHT_明細)
        Me.Controls.Add(Me.LBL_締め年月)
        Me.Controls.Add(Me.GcLabel20)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CC_UK202_U01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛月次更新"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_締め年月, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CMB_処理区分, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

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
    Friend WithEvents LBL_締め年月 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents GcLabel20 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents SHT_明細 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents Tmp_月次締更新1 As tmp_月次締更新
    Friend WithEvents TXT_締め年月 As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents CMB_処理区分 As Common.LibraryComboBox
    Friend WithEvents DropDownButton5 As GrapeCity.Win.Editors.DropDownButton
End Class
