<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_KI001_R01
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_KI001_R01))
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
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.SHT_明細 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_会計システムデータ作成1 = New CampalApp.tmp_会計システムデータ作成()
        Me.Tmp_在庫CSV1 = New CampalApp.tmp_在庫CSV()
        Me.TXT_SYUKA_DAY = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton()
        Me.LBL_SYUKA_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_TORI_KBN = New GrapeCity.Win.Buttons.GcLabel()
        Me.CMB_処理 = New Common.LibraryComboBox()
        Me.DropDownButton10 = New GrapeCity.Win.Editors.DropDownButton()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CMB_処理, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.Font = New System.Drawing.Font("MS Gothic", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(2, 1)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect1
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 34)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "会計システムデータ作成"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'STT_MSG
        '
        Me.STT_MSG.Font = New System.Drawing.Font("MS Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 出力", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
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
        Me.SHT_明細.Location = New System.Drawing.Point(17, 85)
        Me.SHT_明細.Name = "SHT_明細"
        Me.SHT_明細.RowCount = 30
        Me.SHT_明細.Size = New System.Drawing.Size(1315, 526)
        Me.SHT_明細.SplitMode = GrapeCity.Win.MultiRow.SplitMode.None
        Me.SHT_明細.TabIndex = 1072
        Me.SHT_明細.Template = Me.Tmp_会計システムデータ作成1
        Me.SHT_明細.Text = "GcMultiRow1"
        '
        'TXT_SYUKA_DAY
        '
        Me.TXT_SYUKA_DAY.BackColor = System.Drawing.Color.White
        Me.TXT_SYUKA_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SYUKA_DAY.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.TXT_SYUKA_DAY.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.TXT_SYUKA_DAY.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.TXT_SYUKA_DAY.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.TXT_SYUKA_DAY.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_SYUKA_DAY.Font = New System.Drawing.Font("MS Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SYUKA_DAY.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_SYUKA_DAY.Location = New System.Drawing.Point(166, 61)
        Me.TXT_SYUKA_DAY.Name = "TXT_SYUKA_DAY"
        Me.TXT_SYUKA_DAY.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.TXT_SYUKA_DAY.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SYUKA_DAY.Size = New System.Drawing.Size(114, 22)
        Me.TXT_SYUKA_DAY.Spin.AllowSpin = False
        Me.TXT_SYUKA_DAY.Spin.SpinOnKeys = False
        Me.TXT_SYUKA_DAY.Spin.SpinOnWheel = False
        Me.TXT_SYUKA_DAY.TabIndex = 1
        Me.TXT_SYUKA_DAY.Value = New Date(2016, 2, 24, 0, 0, 0, 0)
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'LBL_SYUKA_DAY
        '
        Me.LBL_SYUKA_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SYUKA_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SYUKA_DAY.Font = New System.Drawing.Font("MS Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SYUKA_DAY.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SYUKA_DAY.Location = New System.Drawing.Point(17, 61)
        Me.LBL_SYUKA_DAY.Name = "LBL_SYUKA_DAY"
        Me.LBL_SYUKA_DAY.ShadowEffect = ShadowEffect2
        Me.LBL_SYUKA_DAY.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SYUKA_DAY.TabIndex = 1183
        Me.LBL_SYUKA_DAY.Text = "終了日"
        Me.LBL_SYUKA_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SYUKA_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_TORI_KBN
        '
        Me.LBL_TORI_KBN.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_TORI_KBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_TORI_KBN.Font = New System.Drawing.Font("MS Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_TORI_KBN.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_TORI_KBN.Location = New System.Drawing.Point(17, 38)
        Me.LBL_TORI_KBN.Name = "LBL_TORI_KBN"
        Me.LBL_TORI_KBN.ShadowEffect = ShadowEffect3
        Me.LBL_TORI_KBN.Size = New System.Drawing.Size(148, 22)
        Me.LBL_TORI_KBN.TabIndex = 1186
        Me.LBL_TORI_KBN.Text = "処理"
        Me.LBL_TORI_KBN.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_TORI_KBN.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'CMB_処理
        '
        Me.CMB_処理.AlternateText.Null.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CMB_処理.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CMB_処理.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.CMB_処理.Division = "247"
        Me.CMB_処理.DropDown.AutoWidth = True
        Me.CMB_処理.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.CMB_処理.Font = New System.Drawing.Font("MS Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CMB_処理.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.CMB_処理.IsSystemLibrary = True
        Me.CMB_処理.ListHeaderPane.Height = 22
        Me.CMB_処理.ListHeaderPane.Visible = False
        Me.CMB_処理.Location = New System.Drawing.Point(166, 38)
        Me.CMB_処理.Name = "CMB_処理"
        Me.CMB_処理.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton10})
        Me.CMB_処理.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.CMB_処理.Size = New System.Drawing.Size(296, 22)
        Me.CMB_処理.Spin.AllowSpin = False
        Me.CMB_処理.Spin.SpinOnKeys = False
        Me.CMB_処理.Spin.SpinOnWheel = False
        Me.CMB_処理.TabIndex = 0
        Me.CMB_処理.Value = ""
        '
        'DropDownButton10
        '
        Me.DropDownButton10.Name = "DropDownButton10"
        '
        'frm_CC_KI001_R01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.LBL_TORI_KBN)
        Me.Controls.Add(Me.CMB_処理)
        Me.Controls.Add(Me.TXT_SYUKA_DAY)
        Me.Controls.Add(Me.LBL_SYUKA_DAY)
        Me.Controls.Add(Me.SHT_明細)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CC_KI001_R01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫CSV"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CMB_処理, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents SHT_明細 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents Tmp_在庫CSV1 As CampalApp.tmp_在庫CSV
    Friend WithEvents TXT_SYUKA_DAY As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents LBL_SYUKA_DAY As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_TORI_KBN As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents CMB_処理 As Common.LibraryComboBox
    Friend WithEvents DropDownButton10 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Tmp_会計システムデータ作成1 As CampalApp.tmp_会計システムデータ作成
End Class
