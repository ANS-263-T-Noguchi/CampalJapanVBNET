<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_F101_I01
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
        Dim ShadowEffect5 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_F101_I01))
        Dim ShadowEffect6 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim DateYearDisplayField3 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField()
        Dim DateLiteralDisplayField5 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateMonthDisplayField3 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField()
        Dim DateLiteralDisplayField6 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField()
        Dim DateDayDisplayField3 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField()
        Dim DateYearField3 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField()
        Dim DateLiteralField5 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateMonthField3 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField()
        Dim DateLiteralField6 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField()
        Dim DateDayField3 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.SHT02 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_出荷指示入力1 = New CampalApp.tmp_出荷指示入力()
        Me.LBL_SYUKA_DAY = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_SYUKA_DAY = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton()
        Me.SHT01 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_出荷指示入力_倉庫一覧1 = New CampalApp.tmp_出荷指示入力_倉庫一覧()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT02, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT01, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PNL_Header
        '
        Me.PNL_Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.PNL_Header.Controls.Add(Me.DSP_TITLE)
        Me.PNL_Header.Controls.Add(Me.Ctl_MOD_IFO1)
        Me.PNL_Header.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PNL_Header.Location = New System.Drawing.Point(0, 0)
        Me.PNL_Header.Name = "PNL_Header"
        Me.PNL_Header.Size = New System.Drawing.Size(1350, 35)
        Me.PNL_Header.TabIndex = 279
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(2, 1)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect5
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 34)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "出荷指示入力"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(586, 0)
        Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
        Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(764, 35)
        Me.Ctl_MOD_IFO1.TabIndex = 278
        Me.Ctl_MOD_IFO1.TabStop = False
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, False, System.Drawing.Color.Empty, -1, "", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, True, System.Drawing.Color.Empty, -1, "F10 在庫照会", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 メニューへ", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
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
        'SHT02
        '
        Me.SHT02.AllowClipboard = False
        Me.SHT02.AllowUserToAddRows = False
        Me.SHT02.AllowUserToDeleteRows = False
        Me.SHT02.AllowUserToResize = False
        Me.SHT02.AllowUserToZoom = False
        Me.SHT02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SHT02.ClipboardCopyMode = GrapeCity.Win.MultiRow.ClipboardCopyMode.Disable
        Me.SHT02.Location = New System.Drawing.Point(259, 67)
        Me.SHT02.Name = "SHT02"
        Me.SHT02.RowCount = 23
        Me.SHT02.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.SHT02.SingleBorderColor = System.Drawing.SystemColors.WindowText
        Me.SHT02.Size = New System.Drawing.Size(1084, 544)
        Me.SHT02.TabIndex = 822
        Me.SHT02.Template = Me.Tmp_出荷指示入力1
        Me.SHT02.Text = "GcMultiRow1"
        '
        'LBL_SYUKA_DAY
        '
        Me.LBL_SYUKA_DAY.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SYUKA_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SYUKA_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SYUKA_DAY.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SYUKA_DAY.Location = New System.Drawing.Point(9, 41)
        Me.LBL_SYUKA_DAY.Name = "LBL_SYUKA_DAY"
        Me.LBL_SYUKA_DAY.ShadowEffect = ShadowEffect6
        Me.LBL_SYUKA_DAY.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SYUKA_DAY.TabIndex = 852
        Me.LBL_SYUKA_DAY.Text = "出荷日"
        Me.LBL_SYUKA_DAY.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SYUKA_DAY.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_SYUKA_DAY
        '
        Me.TXT_SYUKA_DAY.BackColor = System.Drawing.Color.White
        Me.TXT_SYUKA_DAY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SYUKA_DAY.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField3.ShowLeadingZero = True
        DateYearDisplayField3.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.TXT_SYUKA_DAY.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.TXT_SYUKA_DAY.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField3.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.TXT_SYUKA_DAY.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.TXT_SYUKA_DAY.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_SYUKA_DAY.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SYUKA_DAY.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_SYUKA_DAY.Location = New System.Drawing.Point(158, 41)
        Me.TXT_SYUKA_DAY.Name = "TXT_SYUKA_DAY"
        Me.TXT_SYUKA_DAY.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.TXT_SYUKA_DAY.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SYUKA_DAY.Size = New System.Drawing.Size(114, 22)
        Me.TXT_SYUKA_DAY.Spin.AllowSpin = False
        Me.TXT_SYUKA_DAY.Spin.SpinOnKeys = False
        Me.TXT_SYUKA_DAY.Spin.SpinOnWheel = False
        Me.TXT_SYUKA_DAY.TabIndex = 871
        Me.TXT_SYUKA_DAY.Value = New Date(2016, 2, 24, 0, 0, 0, 0)
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'SHT01
        '
        Me.SHT01.AllowClipboard = False
        Me.SHT01.AllowUserToAddRows = False
        Me.SHT01.AllowUserToDeleteRows = False
        Me.SHT01.AllowUserToResize = False
        Me.SHT01.AllowUserToZoom = False
        Me.SHT01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SHT01.ClipboardCopyMode = GrapeCity.Win.MultiRow.ClipboardCopyMode.Disable
        Me.SHT01.Location = New System.Drawing.Point(9, 67)
        Me.SHT01.Name = "SHT01"
        Me.SHT01.RowCount = 23
        Me.SHT01.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.SHT01.SingleBorderColor = System.Drawing.SystemColors.WindowText
        Me.SHT01.Size = New System.Drawing.Size(244, 544)
        Me.SHT01.TabIndex = 872
        Me.SHT01.Template = Me.Tmp_出荷指示入力_倉庫一覧1
        Me.SHT01.Text = "GcMultiRow1"
        '
        'frm_CC_F101_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.SHT01)
        Me.Controls.Add(Me.TXT_SYUKA_DAY)
        Me.Controls.Add(Me.LBL_SYUKA_DAY)
        Me.Controls.Add(Me.PNL_Header)
        Me.Controls.Add(Me.SHT02)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.KeyPreview = True
        Me.Name = "frm_CC_F101_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "出荷指示入力"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT02, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT01, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents SHT02 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents LBL_SYUKA_DAY As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_SYUKA_DAY As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Tmp_出荷指示入力1 As CampalApp.tmp_出荷指示入力
    Friend WithEvents SHT01 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents Tmp_出荷指示入力_倉庫一覧1 As CampalApp.tmp_出荷指示入力_倉庫一覧
End Class
