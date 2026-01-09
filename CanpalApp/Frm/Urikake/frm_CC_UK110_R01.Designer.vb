<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_UK110_R01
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_UK110_R01))
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField()
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField()
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField()
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField()
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField()
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField()
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ctl_USR_IFO = New Common.Ctl_USR_IFO()
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.TXT_SIME_DAY = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.LBL_SEIKYU_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_SIME_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcLabel3 = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_SEIKYU_CD_2_FR = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SEIKYU_CD_FR = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SEIKYU_CD_2_TO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SEIKYU_CD_TO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIME_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SEIKYU_CD_2_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SEIKYU_CD_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SEIKYU_CD_2_TO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SEIKYU_CD_TO, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PNL_Header.Size = New System.Drawing.Size(1284, 35)
        Me.PNL_Header.TabIndex = 279
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Ctl_MOD_IFO1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(520, 0)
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
        Me.DSP_TITLE.Text = "請求一覧表出力"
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
        Me.STT_MSG.Size = New System.Drawing.Size(1284, 18)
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
        Me.MSG.Width = 1264
        '
        'FNC_KEY
        '
        Me.FNC_KEY.KeySets.Remove("Default")
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 出力", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, True, System.Drawing.Color.Empty, -1, "F10 PDF保存", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, True, System.Drawing.Color.Empty, -1, "F11 CSV保存", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 617)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1284, 32)
        Me.FNC_KEY.TabIndex = 8
        Me.FNC_KEY.TabStop = False
        '
        'Ctl_USR_IFO
        '
        Me.Ctl_USR_IFO.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Ctl_USR_IFO.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Ctl_USR_IFO.Location = New System.Drawing.Point(0, 590)
        Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
        Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1284, 27)
        Me.Ctl_USR_IFO.TabIndex = 7
        Me.Ctl_USR_IFO.TabStop = False
        Me.Ctl_USR_IFO.Visible = False
        '
        'TXT_SIME_DAY
        '
        Me.TXT_SIME_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SIME_DAY.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.TXT_SIME_DAY.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.TXT_SIME_DAY.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.TXT_SIME_DAY.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.TXT_SIME_DAY.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_SIME_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.TXT_SIME_DAY.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_SIME_DAY.Location = New System.Drawing.Point(168, 49)
        Me.TXT_SIME_DAY.Name = "TXT_SIME_DAY"
        Me.GcShortcut1.SetShortcuts(Me.TXT_SIME_DAY, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.Space}, New Object() {CType(Me.TXT_SIME_DAY, Object)}, New String() {"SwitchDropDown"}))
        Me.TXT_SIME_DAY.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.TXT_SIME_DAY.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SIME_DAY.Size = New System.Drawing.Size(140, 22)
        Me.TXT_SIME_DAY.Spin.AllowSpin = False
        Me.TXT_SIME_DAY.Spin.SpinOnKeys = False
        Me.TXT_SIME_DAY.Spin.SpinOnWheel = False
        Me.TXT_SIME_DAY.TabIndex = 0
        Me.TXT_SIME_DAY.Value = New Date(9999, 12, 31, 0, 0, 0, 0)
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'LBL_SEIKYU_CD
        '
        Me.LBL_SEIKYU_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SEIKYU_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SEIKYU_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SEIKYU_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SEIKYU_CD.Location = New System.Drawing.Point(19, 72)
        Me.LBL_SEIKYU_CD.Name = "LBL_SEIKYU_CD"
        Me.LBL_SEIKYU_CD.ShadowEffect = ShadowEffect2
        Me.LBL_SEIKYU_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SEIKYU_CD.TabIndex = 1062
        Me.LBL_SEIKYU_CD.Text = "請求先CD"
        Me.LBL_SEIKYU_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SEIKYU_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_SIME_DAY
        '
        Me.LBL_SIME_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SIME_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SIME_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SIME_DAY.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SIME_DAY.Location = New System.Drawing.Point(19, 49)
        Me.LBL_SIME_DAY.Name = "LBL_SIME_DAY"
        Me.LBL_SIME_DAY.ShadowEffect = ShadowEffect3
        Me.LBL_SIME_DAY.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SIME_DAY.TabIndex = 1057
        Me.LBL_SIME_DAY.Text = "請求締日"
        Me.LBL_SIME_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SIME_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'GcLabel3
        '
        Me.GcLabel3.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.GcLabel3.Location = New System.Drawing.Point(308, 72)
        Me.GcLabel3.Name = "GcLabel3"
        Me.GcLabel3.Size = New System.Drawing.Size(21, 19)
        Me.GcLabel3.TabIndex = 4
        Me.GcLabel3.Text = "～"
        Me.GcLabel3.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.GcLabel3.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_SEIKYU_CD_2_FR
        '
        Me.TXT_SEIKYU_CD_2_FR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SEIKYU_CD_2_FR.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SEIKYU_CD_2_FR.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SEIKYU_CD_2_FR.HighlightText = True
        Me.TXT_SEIKYU_CD_2_FR.Location = New System.Drawing.Point(231, 72)
        Me.TXT_SEIKYU_CD_2_FR.MaxLength = 4
        Me.TXT_SEIKYU_CD_2_FR.Name = "TXT_SEIKYU_CD_2_FR"
        Me.TXT_SEIKYU_CD_2_FR.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SEIKYU_CD_2_FR.Size = New System.Drawing.Size(45, 22)
        Me.TXT_SEIKYU_CD_2_FR.TabIndex = 3
        Me.TXT_SEIKYU_CD_2_FR.Text = "---4"
        '
        'TXT_SEIKYU_CD_FR
        '
        Me.TXT_SEIKYU_CD_FR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SEIKYU_CD_FR.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SEIKYU_CD_FR.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SEIKYU_CD_FR.HighlightText = True
        Me.TXT_SEIKYU_CD_FR.Location = New System.Drawing.Point(168, 72)
        Me.TXT_SEIKYU_CD_FR.MaxLength = 5
        Me.TXT_SEIKYU_CD_FR.Name = "TXT_SEIKYU_CD_FR"
        Me.TXT_SEIKYU_CD_FR.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SEIKYU_CD_FR.Size = New System.Drawing.Size(62, 22)
        Me.TXT_SEIKYU_CD_FR.TabIndex = 2
        Me.TXT_SEIKYU_CD_FR.Text = "----5"
        '
        'TXT_SEIKYU_CD_2_TO
        '
        Me.TXT_SEIKYU_CD_2_TO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SEIKYU_CD_2_TO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SEIKYU_CD_2_TO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SEIKYU_CD_2_TO.HighlightText = True
        Me.TXT_SEIKYU_CD_2_TO.Location = New System.Drawing.Point(392, 72)
        Me.TXT_SEIKYU_CD_2_TO.MaxLength = 4
        Me.TXT_SEIKYU_CD_2_TO.Name = "TXT_SEIKYU_CD_2_TO"
        Me.TXT_SEIKYU_CD_2_TO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SEIKYU_CD_2_TO.Size = New System.Drawing.Size(45, 22)
        Me.TXT_SEIKYU_CD_2_TO.TabIndex = 5
        Me.TXT_SEIKYU_CD_2_TO.Text = "---4"
        '
        'TXT_SEIKYU_CD_TO
        '
        Me.TXT_SEIKYU_CD_TO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SEIKYU_CD_TO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SEIKYU_CD_TO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SEIKYU_CD_TO.HighlightText = True
        Me.TXT_SEIKYU_CD_TO.Location = New System.Drawing.Point(329, 72)
        Me.TXT_SEIKYU_CD_TO.MaxLength = 5
        Me.TXT_SEIKYU_CD_TO.Name = "TXT_SEIKYU_CD_TO"
        Me.TXT_SEIKYU_CD_TO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SEIKYU_CD_TO.Size = New System.Drawing.Size(62, 22)
        Me.TXT_SEIKYU_CD_TO.TabIndex = 4
        Me.TXT_SEIKYU_CD_TO.Text = "----5"
        '
        'frm_CC_UK110_R01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1284, 667)
        Me.Controls.Add(Me.TXT_SEIKYU_CD_2_TO)
        Me.Controls.Add(Me.TXT_SEIKYU_CD_TO)
        Me.Controls.Add(Me.TXT_SEIKYU_CD_2_FR)
        Me.Controls.Add(Me.TXT_SEIKYU_CD_FR)
        Me.Controls.Add(Me.GcLabel3)
        Me.Controls.Add(Me.TXT_SIME_DAY)
        Me.Controls.Add(Me.LBL_SEIKYU_CD)
        Me.Controls.Add(Me.LBL_SIME_DAY)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CC_UK110_R01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "請求一覧表出力"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIME_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SEIKYU_CD_2_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SEIKYU_CD_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SEIKYU_CD_2_TO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SEIKYU_CD_TO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PNL_Header As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents Ctl_MOD_IFO1 As Common.Ctl_MOD_IFO
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents STT_MSG As System.Windows.Forms.StatusBar
    Friend WithEvents ERR As System.Windows.Forms.StatusBarPanel
    Friend WithEvents MSG As System.Windows.Forms.StatusBarPanel
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents Ctl_USR_IFO As Common.Ctl_USR_IFO
    Friend WithEvents Ime1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton9 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton8 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents LBL_SEIKYU_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_SIME_DAY As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_SIME_DAY As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcLabel3 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_SEIKYU_CD_2_FR As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SEIKYU_CD_FR As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SEIKYU_CD_2_TO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SEIKYU_CD_TO As GrapeCity.Win.Editors.GcTextBox
End Class
