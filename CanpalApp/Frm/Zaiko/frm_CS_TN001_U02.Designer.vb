<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CS_TN001_U02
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CS_TN001_U02))
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField()
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField()
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField()
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField()
        Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField()
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField()
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField()
        Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField()
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField()
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField()
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField()
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect4 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect5 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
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
        Me.TXT_INVENTORY_DAY = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.SHT_明細 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_在庫棚卸更新1 = New CampalApp.tmp_在庫棚卸更新()
        Me.BTN_INVENTORY_RELESE = New System.Windows.Forms.Button()
        Me.DSP_INVENTORY_COMP_DAY = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.LBL_INVENTORY_COMP_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.DSP_INVENTORY_COMP_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.DSP_INVENTORY_COMP_USERCD = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.LBL_INVENTORY_COMP_USER = New GrapeCity.Win.Buttons.GcLabel()
        Me.BTN_INVENTORY_COMP = New System.Windows.Forms.Button()
        Me.TXT_STOCK_BACD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.DSP_STOCK_BACD_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_STOCK_BACD = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_INVENTORY_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_INVENTORY_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_INVENTORY_COMP_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_INVENTORY_COMP_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_INVENTORY_COMP_USERCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_STOCK_BACD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_STOCK_BACD_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.Text = "棚卸更新"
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 617)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1350, 32)
        Me.FNC_KEY.TabIndex = 6
        Me.FNC_KEY.TabStop = False
        '
        'Ctl_USR_IFO
        '
        Me.Ctl_USR_IFO.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Ctl_USR_IFO.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Ctl_USR_IFO.Location = New System.Drawing.Point(0, 590)
        Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
        Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1350, 27)
        Me.Ctl_USR_IFO.TabIndex = 356
        Me.Ctl_USR_IFO.TabStop = False
        Me.Ctl_USR_IFO.Visible = False
        '
        'TXT_INVENTORY_DAY
        '
        Me.TXT_INVENTORY_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_INVENTORY_DAY.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        Me.TXT_INVENTORY_DAY.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1})
        Me.TXT_INVENTORY_DAY.DropDownCalendar.CalendarType = GrapeCity.Win.Editors.CalendarType.YearMonth
        Me.TXT_INVENTORY_DAY.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        Me.TXT_INVENTORY_DAY.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1})
        Me.TXT_INVENTORY_DAY.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_INVENTORY_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.TXT_INVENTORY_DAY.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_INVENTORY_DAY.Location = New System.Drawing.Point(168, 40)
        Me.TXT_INVENTORY_DAY.Name = "TXT_INVENTORY_DAY"
        Me.GcShortcut1.SetShortcuts(Me.TXT_INVENTORY_DAY, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.Space}, New Object() {CType(Me.TXT_INVENTORY_DAY, Object)}, New String() {"SwitchDropDown"}))
        Me.TXT_INVENTORY_DAY.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.TXT_INVENTORY_DAY.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_INVENTORY_DAY.Size = New System.Drawing.Size(108, 22)
        Me.TXT_INVENTORY_DAY.Spin.AllowSpin = False
        Me.TXT_INVENTORY_DAY.Spin.SpinOnKeys = False
        Me.TXT_INVENTORY_DAY.Spin.SpinOnWheel = False
        Me.TXT_INVENTORY_DAY.TabIndex = 0
        Me.TXT_INVENTORY_DAY.Value = New Date(9999, 12, 31, 0, 0, 0, 0)
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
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
        Me.SHT_明細.Location = New System.Drawing.Point(19, 94)
        Me.SHT_明細.Name = "SHT_明細"
        Me.SHT_明細.RowCount = 25
        Me.SHT_明細.Size = New System.Drawing.Size(1295, 481)
        Me.SHT_明細.SplitMode = GrapeCity.Win.MultiRow.SplitMode.None
        Me.SHT_明細.TabIndex = 5
        Me.SHT_明細.Template = Me.Tmp_在庫棚卸更新1
        Me.SHT_明細.Text = "GcMultiRow1"
        '
        'BTN_INVENTORY_RELESE
        '
        Me.BTN_INVENTORY_RELESE.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BTN_INVENTORY_RELESE.Font = New System.Drawing.Font("MS UI Gothic", 9.75!)
        Me.BTN_INVENTORY_RELESE.Location = New System.Drawing.Point(1241, 40)
        Me.BTN_INVENTORY_RELESE.Name = "BTN_INVENTORY_RELESE"
        Me.BTN_INVENTORY_RELESE.Size = New System.Drawing.Size(97, 48)
        Me.BTN_INVENTORY_RELESE.TabIndex = 4
        Me.BTN_INVENTORY_RELESE.Text = "棚卸更新解除"
        Me.BTN_INVENTORY_RELESE.UseVisualStyleBackColor = True
        '
        'DSP_INVENTORY_COMP_DAY
        '
        Me.DSP_INVENTORY_COMP_DAY.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DSP_INVENTORY_COMP_DAY.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_INVENTORY_COMP_DAY.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.DSP_INVENTORY_COMP_DAY.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_DAY.DisabledForeColor = System.Drawing.SystemColors.WindowText
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.DSP_INVENTORY_COMP_DAY.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField2, DateMonthDisplayField2, DateLiteralDisplayField3, DateDayDisplayField1})
        Me.DSP_INVENTORY_COMP_DAY.Enabled = False
        DateLiteralField2.Text = "/"
        DateLiteralField3.Text = "/"
        Me.DSP_INVENTORY_COMP_DAY.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField2, DateMonthField2, DateLiteralField3, DateDayField1})
        Me.DSP_INVENTORY_COMP_DAY.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.DSP_INVENTORY_COMP_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.DSP_INVENTORY_COMP_DAY.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.DSP_INVENTORY_COMP_DAY.Location = New System.Drawing.Point(776, 62)
        Me.DSP_INVENTORY_COMP_DAY.Name = "DSP_INVENTORY_COMP_DAY"
        Me.DSP_INVENTORY_COMP_DAY.ReadOnly = True
        Me.DSP_INVENTORY_COMP_DAY.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_DAY.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_INVENTORY_COMP_DAY.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_INVENTORY_COMP_DAY.Size = New System.Drawing.Size(120, 22)
        Me.DSP_INVENTORY_COMP_DAY.TabIndex = 1196
        Me.DSP_INVENTORY_COMP_DAY.TabStop = False
        Me.DSP_INVENTORY_COMP_DAY.Value = New Date(2015, 9, 24, 0, 0, 0, 0)
        '
        'LBL_INVENTORY_COMP_DAY
        '
        Me.LBL_INVENTORY_COMP_DAY.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LBL_INVENTORY_COMP_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_INVENTORY_COMP_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_INVENTORY_COMP_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.LBL_INVENTORY_COMP_DAY.Location = New System.Drawing.Point(776, 41)
        Me.LBL_INVENTORY_COMP_DAY.Name = "LBL_INVENTORY_COMP_DAY"
        Me.LBL_INVENTORY_COMP_DAY.ShadowEffect = ShadowEffect2
        Me.LBL_INVENTORY_COMP_DAY.Size = New System.Drawing.Size(120, 22)
        Me.LBL_INVENTORY_COMP_DAY.TabIndex = 1194
        Me.LBL_INVENTORY_COMP_DAY.Text = "棚卸完了日"
        Me.LBL_INVENTORY_COMP_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_INVENTORY_COMP_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'DSP_INVENTORY_COMP_NAME
        '
        Me.DSP_INVENTORY_COMP_NAME.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DSP_INVENTORY_COMP_NAME.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_INVENTORY_COMP_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_INVENTORY_COMP_NAME.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_NAME.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_INVENTORY_COMP_NAME.DropDown.AllowDrop = False
        Me.DSP_INVENTORY_COMP_NAME.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        Me.DSP_INVENTORY_COMP_NAME.Enabled = False
        Me.DSP_INVENTORY_COMP_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.DSP_INVENTORY_COMP_NAME.HighlightText = True
        Me.DSP_INVENTORY_COMP_NAME.Location = New System.Drawing.Point(975, 62)
        Me.DSP_INVENTORY_COMP_NAME.Name = "DSP_INVENTORY_COMP_NAME"
        Me.DSP_INVENTORY_COMP_NAME.ReadOnly = True
        Me.DSP_INVENTORY_COMP_NAME.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_NAME.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_INVENTORY_COMP_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_INVENTORY_COMP_NAME.Size = New System.Drawing.Size(259, 22)
        Me.DSP_INVENTORY_COMP_NAME.TabIndex = 1198
        Me.DSP_INVENTORY_COMP_NAME.TabStop = False
        Me.DSP_INVENTORY_COMP_NAME.Text = "XXXX5XXX10XXX15XXX20XXX25XXX30"
        '
        'DSP_INVENTORY_COMP_USERCD
        '
        Me.DSP_INVENTORY_COMP_USERCD.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DSP_INVENTORY_COMP_USERCD.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_USERCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_INVENTORY_COMP_USERCD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.DSP_INVENTORY_COMP_USERCD.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_USERCD.DisabledForeColor = System.Drawing.SystemColors.WindowText
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        NumberIntegerPartDisplayField1.MinDigits = 0
        Me.DSP_INVENTORY_COMP_USERCD.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.DSP_INVENTORY_COMP_USERCD.DropDown.AllowDrop = False
        Me.DSP_INVENTORY_COMP_USERCD.Enabled = False
        Me.DSP_INVENTORY_COMP_USERCD.Fields.DecimalPart.MaxDigits = 0
        Me.DSP_INVENTORY_COMP_USERCD.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.DSP_INVENTORY_COMP_USERCD.Fields.IntegerPart.MaxDigits = 7
        Me.DSP_INVENTORY_COMP_USERCD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.DSP_INVENTORY_COMP_USERCD.HighlightText = True
        Me.DSP_INVENTORY_COMP_USERCD.Location = New System.Drawing.Point(895, 62)
        Me.DSP_INVENTORY_COMP_USERCD.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.DSP_INVENTORY_COMP_USERCD.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.DSP_INVENTORY_COMP_USERCD.Name = "DSP_INVENTORY_COMP_USERCD"
        Me.DSP_INVENTORY_COMP_USERCD.ReadOnly = True
        Me.DSP_INVENTORY_COMP_USERCD.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.DSP_INVENTORY_COMP_USERCD.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_INVENTORY_COMP_USERCD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_INVENTORY_COMP_USERCD.Size = New System.Drawing.Size(81, 22)
        Me.DSP_INVENTORY_COMP_USERCD.Spin.AllowSpin = False
        Me.DSP_INVENTORY_COMP_USERCD.Spin.SpinOnKeys = False
        Me.DSP_INVENTORY_COMP_USERCD.Spin.SpinOnWheel = False
        Me.DSP_INVENTORY_COMP_USERCD.TabIndex = 1197
        Me.DSP_INVENTORY_COMP_USERCD.TabStop = False
        Me.DSP_INVENTORY_COMP_USERCD.Value = New Decimal(New Integer() {99999, 0, 0, 0})
        '
        'LBL_INVENTORY_COMP_USER
        '
        Me.LBL_INVENTORY_COMP_USER.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LBL_INVENTORY_COMP_USER.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_INVENTORY_COMP_USER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_INVENTORY_COMP_USER.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.LBL_INVENTORY_COMP_USER.Location = New System.Drawing.Point(895, 41)
        Me.LBL_INVENTORY_COMP_USER.Name = "LBL_INVENTORY_COMP_USER"
        Me.LBL_INVENTORY_COMP_USER.ShadowEffect = ShadowEffect3
        Me.LBL_INVENTORY_COMP_USER.Size = New System.Drawing.Size(339, 22)
        Me.LBL_INVENTORY_COMP_USER.TabIndex = 1195
        Me.LBL_INVENTORY_COMP_USER.Text = "棚卸完了更新作業者"
        Me.LBL_INVENTORY_COMP_USER.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_INVENTORY_COMP_USER.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'BTN_INVENTORY_COMP
        '
        Me.BTN_INVENTORY_COMP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BTN_INVENTORY_COMP.Font = New System.Drawing.Font("MS UI Gothic", 9.75!)
        Me.BTN_INVENTORY_COMP.Location = New System.Drawing.Point(689, 40)
        Me.BTN_INVENTORY_COMP.Name = "BTN_INVENTORY_COMP"
        Me.BTN_INVENTORY_COMP.Size = New System.Drawing.Size(81, 48)
        Me.BTN_INVENTORY_COMP.TabIndex = 3
        Me.BTN_INVENTORY_COMP.Text = "棚卸完了"
        Me.BTN_INVENTORY_COMP.UseVisualStyleBackColor = True
        '
        'TXT_STOCK_BACD
        '
        Me.TXT_STOCK_BACD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_STOCK_BACD.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_STOCK_BACD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_STOCK_BACD.Format = "9"
        Me.TXT_STOCK_BACD.HighlightText = True
        Me.TXT_STOCK_BACD.Location = New System.Drawing.Point(168, 63)
        Me.TXT_STOCK_BACD.Name = "TXT_STOCK_BACD"
        Me.TXT_STOCK_BACD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_STOCK_BACD.Size = New System.Drawing.Size(62, 22)
        Me.TXT_STOCK_BACD.TabIndex = 1
        Me.TXT_STOCK_BACD.Text = "3"
        '
        'DSP_STOCK_BACD_NAME
        '
        Me.DSP_STOCK_BACD_NAME.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_STOCK_BACD_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_STOCK_BACD_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_STOCK_BACD_NAME.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_STOCK_BACD_NAME.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_STOCK_BACD_NAME.Enabled = False
        Me.DSP_STOCK_BACD_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_STOCK_BACD_NAME.HighlightText = True
        Me.DSP_STOCK_BACD_NAME.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.DSP_STOCK_BACD_NAME.Location = New System.Drawing.Point(231, 63)
        Me.DSP_STOCK_BACD_NAME.MaxLength = 500
        Me.DSP_STOCK_BACD_NAME.Name = "DSP_STOCK_BACD_NAME"
        Me.DSP_STOCK_BACD_NAME.ReadOnly = True
        Me.DSP_STOCK_BACD_NAME.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.DSP_STOCK_BACD_NAME.ReadOnlyForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_STOCK_BACD_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_STOCK_BACD_NAME.Size = New System.Drawing.Size(400, 22)
        Me.DSP_STOCK_BACD_NAME.TabIndex = 2
        Me.DSP_STOCK_BACD_NAME.TabStop = False
        Me.DSP_STOCK_BACD_NAME.Text = "----5---10---15---20---25---30---35---40---45---50---55---60"
        '
        'LBL_STOCK_BACD
        '
        Me.LBL_STOCK_BACD.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_STOCK_BACD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_STOCK_BACD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.LBL_STOCK_BACD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_STOCK_BACD.Location = New System.Drawing.Point(19, 63)
        Me.LBL_STOCK_BACD.Name = "LBL_STOCK_BACD"
        Me.LBL_STOCK_BACD.ShadowEffect = ShadowEffect4
        Me.LBL_STOCK_BACD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_STOCK_BACD.TabIndex = 1203
        Me.LBL_STOCK_BACD.Text = "在庫場所CD"
        Me.LBL_STOCK_BACD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_STOCK_BACD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_INVENTORY_DAY
        '
        Me.LBL_INVENTORY_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_INVENTORY_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_INVENTORY_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.LBL_INVENTORY_DAY.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_INVENTORY_DAY.Location = New System.Drawing.Point(19, 40)
        Me.LBL_INVENTORY_DAY.Name = "LBL_INVENTORY_DAY"
        Me.LBL_INVENTORY_DAY.ShadowEffect = ShadowEffect5
        Me.LBL_INVENTORY_DAY.Size = New System.Drawing.Size(148, 22)
        Me.LBL_INVENTORY_DAY.TabIndex = 1204
        Me.LBL_INVENTORY_DAY.Text = "棚卸日"
        Me.LBL_INVENTORY_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_INVENTORY_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'frm_CS_TN001_U02
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.TXT_INVENTORY_DAY)
        Me.Controls.Add(Me.TXT_STOCK_BACD)
        Me.Controls.Add(Me.DSP_STOCK_BACD_NAME)
        Me.Controls.Add(Me.LBL_STOCK_BACD)
        Me.Controls.Add(Me.LBL_INVENTORY_COMP_DAY)
        Me.Controls.Add(Me.LBL_INVENTORY_COMP_USER)
        Me.Controls.Add(Me.BTN_INVENTORY_RELESE)
        Me.Controls.Add(Me.DSP_INVENTORY_COMP_DAY)
        Me.Controls.Add(Me.DSP_INVENTORY_COMP_NAME)
        Me.Controls.Add(Me.DSP_INVENTORY_COMP_USERCD)
        Me.Controls.Add(Me.BTN_INVENTORY_COMP)
        Me.Controls.Add(Me.SHT_明細)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.Controls.Add(Me.LBL_INVENTORY_DAY)
        Me.KeyPreview = True
        Me.Name = "frm_CS_TN001_U02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "棚卸更新"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_INVENTORY_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_INVENTORY_COMP_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_INVENTORY_COMP_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_INVENTORY_COMP_USERCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_STOCK_BACD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_STOCK_BACD_NAME, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents SHT_明細 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents BTN_INVENTORY_RELESE As System.Windows.Forms.Button
    Friend WithEvents DSP_INVENTORY_COMP_DAY As GrapeCity.Win.Editors.GcDate
    Friend WithEvents LBL_INVENTORY_COMP_DAY As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents DSP_INVENTORY_COMP_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_INVENTORY_COMP_USERCD As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents LBL_INVENTORY_COMP_USER As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents BTN_INVENTORY_COMP As System.Windows.Forms.Button
    Friend WithEvents Tmp_在庫棚卸更新1 As tmp_在庫棚卸更新
    Friend WithEvents TXT_STOCK_BACD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_STOCK_BACD_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_STOCK_BACD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_INVENTORY_DAY As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_INVENTORY_DAY As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
End Class
