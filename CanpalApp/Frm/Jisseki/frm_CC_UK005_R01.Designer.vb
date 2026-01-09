<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_UK005_R01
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_UK005_R01))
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
		Me.LBL_SIME_DAY = New GrapeCity.Win.Buttons.GcLabel()
		Me.LBL_REPORT_KBN = New GrapeCity.Win.Buttons.GcLabel()
		Me.CON_REPORT_KBN = New GrapeCity.Win.Containers.GcContainer()
		Me.RadioButton1 = New System.Windows.Forms.RadioButton()
		Me.RBN_REPORT_1 = New System.Windows.Forms.RadioButton()
		Me.RBN_OUTPUT_2 = New System.Windows.Forms.RadioButton()
		Me.PNL_Header.SuspendLayout()
		CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_SIME_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.CON_REPORT_KBN.SuspendLayout()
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
		Me.PNL_Header.Size = New System.Drawing.Size(1350, 34)
		Me.PNL_Header.TabIndex = 279
		'
		'Ctl_MOD_IFO1
		'
		Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(81, Byte), Integer))
		Me.Ctl_MOD_IFO1.Dock = System.Windows.Forms.DockStyle.Right
		Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(586, 0)
		Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
		Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(764, 34)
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
		Me.DSP_TITLE.Size = New System.Drawing.Size(462, 33)
		Me.DSP_TITLE.TabIndex = 277
		Me.DSP_TITLE.Text = "売上順位表"
		Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
		Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
		'
		'STT_MSG
		'
		Me.STT_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.STT_MSG.Location = New System.Drawing.Point(0, 660)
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
		Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 出力", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, True, System.Drawing.Color.Empty, -1, "F10 PDF保存", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, True, System.Drawing.Color.Empty, -1, "F11 CSV保存", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
		Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
		Me.FNC_KEY.ActiveKeySet = "Default"
		Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
		Me.FNC_KEY.ColumnGroups = "4|4|4"
		Me.FNC_KEY.Location = New System.Drawing.Point(0, 628)
		Me.FNC_KEY.Name = "FNC_KEY"
		Me.FNC_KEY.Size = New System.Drawing.Size(1350, 32)
		Me.FNC_KEY.TabIndex = 8
		Me.FNC_KEY.TabStop = False
		'
		'Ctl_USR_IFO
		'
		Me.Ctl_USR_IFO.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.Ctl_USR_IFO.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Ctl_USR_IFO.Location = New System.Drawing.Point(0, 601)
		Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
		Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1350, 27)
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
		'LBL_SIME_DAY
		'
		Me.LBL_SIME_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
		Me.LBL_SIME_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.LBL_SIME_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.LBL_SIME_DAY.ForeColor = System.Drawing.SystemColors.WindowText
		Me.LBL_SIME_DAY.Location = New System.Drawing.Point(19, 49)
		Me.LBL_SIME_DAY.Name = "LBL_SIME_DAY"
		Me.LBL_SIME_DAY.ShadowEffect = ShadowEffect2
		Me.LBL_SIME_DAY.Size = New System.Drawing.Size(148, 22)
		Me.LBL_SIME_DAY.TabIndex = 1057
		Me.LBL_SIME_DAY.Text = "年月日"
		Me.LBL_SIME_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
		Me.LBL_SIME_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
		'
		'LBL_REPORT_KBN
		'
		Me.LBL_REPORT_KBN.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
		Me.LBL_REPORT_KBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.LBL_REPORT_KBN.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.LBL_REPORT_KBN.ForeColor = System.Drawing.SystemColors.WindowText
		Me.LBL_REPORT_KBN.Location = New System.Drawing.Point(19, 71)
		Me.LBL_REPORT_KBN.Name = "LBL_REPORT_KBN"
		Me.LBL_REPORT_KBN.ShadowEffect = ShadowEffect3
		Me.LBL_REPORT_KBN.Size = New System.Drawing.Size(149, 22)
		Me.LBL_REPORT_KBN.TabIndex = 1410
		Me.LBL_REPORT_KBN.Text = "帳票種別"
		Me.LBL_REPORT_KBN.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
		Me.LBL_REPORT_KBN.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
		Me.LBL_REPORT_KBN.Visible = False
		'
		'CON_REPORT_KBN
		'
		Me.CON_REPORT_KBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.CON_REPORT_KBN.Controls.Add(Me.RadioButton1)
		Me.CON_REPORT_KBN.Controls.Add(Me.RBN_REPORT_1)
		Me.CON_REPORT_KBN.Controls.Add(Me.RBN_OUTPUT_2)
		Me.CON_REPORT_KBN.Location = New System.Drawing.Point(169, 71)
		Me.CON_REPORT_KBN.Name = "CON_REPORT_KBN"
		Me.CON_REPORT_KBN.Size = New System.Drawing.Size(429, 22)
		Me.CON_REPORT_KBN.TabIndex = 1409
		Me.CON_REPORT_KBN.Visible = False
		'
		'RadioButton1
		'
		Me.RadioButton1.BackColor = System.Drawing.Color.Transparent
		Me.RadioButton1.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
		Me.RadioButton1.Location = New System.Drawing.Point(203, 0)
		Me.RadioButton1.Name = "RadioButton1"
		Me.RadioButton1.Size = New System.Drawing.Size(100, 22)
		Me.RadioButton1.TabIndex = 2
		Me.RadioButton1.Text = "分類別"
		Me.RadioButton1.UseVisualStyleBackColor = False
		'
		'RBN_REPORT_1
		'
		Me.RBN_REPORT_1.BackColor = System.Drawing.Color.Transparent
		Me.RBN_REPORT_1.Checked = True
		Me.RBN_REPORT_1.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
		Me.RBN_REPORT_1.Location = New System.Drawing.Point(3, 0)
		Me.RBN_REPORT_1.Name = "RBN_REPORT_1"
		Me.RBN_REPORT_1.Size = New System.Drawing.Size(100, 22)
		Me.RBN_REPORT_1.TabIndex = 0
		Me.RBN_REPORT_1.TabStop = True
		Me.RBN_REPORT_1.Text = "得意先別"
		Me.RBN_REPORT_1.UseVisualStyleBackColor = False
		'
		'RBN_OUTPUT_2
		'
		Me.RBN_OUTPUT_2.BackColor = System.Drawing.Color.Transparent
		Me.RBN_OUTPUT_2.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
		Me.RBN_OUTPUT_2.Location = New System.Drawing.Point(103, 0)
		Me.RBN_OUTPUT_2.Name = "RBN_OUTPUT_2"
		Me.RBN_OUTPUT_2.Size = New System.Drawing.Size(100, 22)
		Me.RBN_OUTPUT_2.TabIndex = 1
		Me.RBN_OUTPUT_2.Text = "商品別"
		Me.RBN_OUTPUT_2.UseVisualStyleBackColor = False
		'
		'frm_CC_UK005_R01
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1350, 678)
		Me.Controls.Add(Me.LBL_REPORT_KBN)
		Me.Controls.Add(Me.CON_REPORT_KBN)
		Me.Controls.Add(Me.TXT_SIME_DAY)
		Me.Controls.Add(Me.LBL_SIME_DAY)
		Me.Controls.Add(Me.Ctl_USR_IFO)
		Me.Controls.Add(Me.FNC_KEY)
		Me.Controls.Add(Me.STT_MSG)
		Me.Controls.Add(Me.PNL_Header)
		Me.KeyPreview = True
		Me.Name = "frm_CC_UK005_R01"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "得意先別売上日報"
		Me.PNL_Header.ResumeLayout(False)
		CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_SIME_DAY, System.ComponentModel.ISupportInitialize).EndInit()
		Me.CON_REPORT_KBN.ResumeLayout(False)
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
	Friend WithEvents LBL_SIME_DAY As GrapeCity.Win.Buttons.GcLabel
	Friend WithEvents TXT_SIME_DAY As GrapeCity.Win.Editors.GcDate
	Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
 Friend WithEvents LBL_REPORT_KBN As GrapeCity.Win.Buttons.GcLabel
 Friend WithEvents CON_REPORT_KBN As GrapeCity.Win.Containers.GcContainer
 Friend WithEvents RBN_REPORT_1 As System.Windows.Forms.RadioButton
 Friend WithEvents RBN_OUTPUT_2 As System.Windows.Forms.RadioButton
 Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
End Class
