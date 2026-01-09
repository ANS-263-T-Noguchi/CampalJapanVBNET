<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CK_F201_U301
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CK_F201_U301))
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
        Me.TXT_NYUKABI = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.TXT_SHIIRE_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.DSP_SHIIRE_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_SHIIRE_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.Tmp_入庫入力照会1 = New CampalApp.tmp_入庫入力照会()
        Me.LBL_NYUKABI = New GrapeCity.Win.Buttons.GcLabel()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_NYUKABI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SHIIRE_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_SHIIRE_CD, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.Text = "入荷仕入買掛計上"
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 終了", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 628)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1350, 32)
        Me.FNC_KEY.TabIndex = 355
        Me.FNC_KEY.TabStop = False
        '
        'TXT_NYUKABI
        '
        Me.TXT_NYUKABI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_NYUKABI.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.TXT_NYUKABI.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.TXT_NYUKABI.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.TXT_NYUKABI.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.TXT_NYUKABI.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_NYUKABI.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!)
        Me.TXT_NYUKABI.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_NYUKABI.Location = New System.Drawing.Point(170, 66)
        Me.TXT_NYUKABI.Name = "TXT_NYUKABI"
        Me.GcShortcut1.SetShortcuts(Me.TXT_NYUKABI, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.Space}, New Object() {CType(Me.TXT_NYUKABI, Object)}, New String() {"SwitchDropDown"}))
        Me.TXT_NYUKABI.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.TXT_NYUKABI.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_NYUKABI.Size = New System.Drawing.Size(140, 22)
        Me.TXT_NYUKABI.Spin.AllowSpin = False
        Me.TXT_NYUKABI.Spin.SpinOnKeys = False
        Me.TXT_NYUKABI.Spin.SpinOnWheel = False
        Me.TXT_NYUKABI.TabIndex = 0
        Me.TXT_NYUKABI.Value = New Date(9999, 12, 31, 0, 0, 0, 0)
        '
        'DropDownButton1
        '
        Me.DropDownButton1.ButtonWidth = 16
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'DropDownButton9
        '
        Me.DropDownButton9.ButtonWidth = 16
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.ButtonWidth = 16
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'TXT_SHIIRE_CD
        '
        Me.TXT_SHIIRE_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SHIIRE_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_SHIIRE_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SHIIRE_CD.HighlightText = True
        Me.TXT_SHIIRE_CD.Location = New System.Drawing.Point(171, 94)
        Me.TXT_SHIIRE_CD.MaxLength = 5
        Me.TXT_SHIIRE_CD.Name = "TXT_SHIIRE_CD"
        Me.TXT_SHIIRE_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SHIIRE_CD.Size = New System.Drawing.Size(62, 22)
        Me.TXT_SHIIRE_CD.TabIndex = 1
        Me.TXT_SHIIRE_CD.Text = "----3"
        '
        'DSP_SHIIRE_CD
        '
        Me.DSP_SHIIRE_CD.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_SHIIRE_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_SHIIRE_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_SHIIRE_CD.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_SHIIRE_CD.DisabledForeColor = System.Drawing.SystemColors.ControlText
        Me.DSP_SHIIRE_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_SHIIRE_CD.HighlightText = True
        Me.DSP_SHIIRE_CD.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.DSP_SHIIRE_CD.Location = New System.Drawing.Point(234, 94)
        Me.DSP_SHIIRE_CD.MaxLength = 500
        Me.DSP_SHIIRE_CD.Name = "DSP_SHIIRE_CD"
        Me.DSP_SHIIRE_CD.ReadOnly = True
        Me.DSP_SHIIRE_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_SHIIRE_CD.Size = New System.Drawing.Size(405, 22)
        Me.DSP_SHIIRE_CD.TabIndex = 1055
        Me.DSP_SHIIRE_CD.TabStop = False
        Me.DSP_SHIIRE_CD.Text = "----5---10---15---20---25---30---35---40---45---50---55---60"
        '
        'LBL_SHIIRE_CD
        '
        Me.LBL_SHIIRE_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SHIIRE_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHIIRE_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHIIRE_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SHIIRE_CD.Location = New System.Drawing.Point(22, 94)
        Me.LBL_SHIIRE_CD.Name = "LBL_SHIIRE_CD"
        Me.LBL_SHIIRE_CD.ShadowEffect = ShadowEffect2
        Me.LBL_SHIIRE_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHIIRE_CD.TabIndex = 1054
        Me.LBL_SHIIRE_CD.Text = "手配先CD"
        Me.LBL_SHIIRE_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHIIRE_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_NYUKABI
        '
        Me.LBL_NYUKABI.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_NYUKABI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_NYUKABI.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_NYUKABI.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_NYUKABI.Location = New System.Drawing.Point(21, 66)
        Me.LBL_NYUKABI.Name = "LBL_NYUKABI"
        Me.LBL_NYUKABI.ShadowEffect = ShadowEffect3
        Me.LBL_NYUKABI.Size = New System.Drawing.Size(148, 22)
        Me.LBL_NYUKABI.TabIndex = 1180
        Me.LBL_NYUKABI.Text = "入荷日"
        Me.LBL_NYUKABI.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_NYUKABI.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'frm_CK_F201_U301
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 678)
        Me.Controls.Add(Me.TXT_NYUKABI)
        Me.Controls.Add(Me.LBL_NYUKABI)
        Me.Controls.Add(Me.TXT_SHIIRE_CD)
        Me.Controls.Add(Me.DSP_SHIIRE_CD)
        Me.Controls.Add(Me.LBL_SHIIRE_CD)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CK_F201_U301"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "入荷仕入買掛計上"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_NYUKABI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SHIIRE_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_SHIIRE_CD, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents TXT_SHIIRE_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_SHIIRE_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_SHIIRE_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents Tmp_入庫入力照会1 As tmp_入庫入力照会
    Friend WithEvents TXT_NYUKABI As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents LBL_NYUKABI As GrapeCity.Win.Buttons.GcLabel
End Class
