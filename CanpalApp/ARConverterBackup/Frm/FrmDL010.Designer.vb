Imports Common

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDL010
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
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField()
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim ShadowEffect1 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField()
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim ShadowEffect4 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDL010))
        Me.LBL_SEPOPENO = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_OPENO開始 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.LBL_管理NO = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_OPENO終了 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_OPENO = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_管理NO開始 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.LBL_SEP管理番号 = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_管理NO終了 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.LBL_エラーのみ = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_エラーのみ = New System.Windows.Forms.CheckBox()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        CType(Me.TXT_OPENO開始, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_OPENO終了, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PNL_Header.SuspendLayout()
        CType(Me.TXT_管理NO開始, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_管理NO終了, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LBL_SEPOPENO
        '
        Me.LBL_SEPOPENO.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_SEPOPENO.Location = New System.Drawing.Point(190, 78)
        Me.LBL_SEPOPENO.Name = "LBL_SEPOPENO"
        Me.LBL_SEPOPENO.Size = New System.Drawing.Size(19, 19)
        Me.LBL_SEPOPENO.TabIndex = 422
        Me.LBL_SEPOPENO.Text = "～"
        Me.LBL_SEPOPENO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_SEPOPENO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_OPENO開始
        '
        Me.TXT_OPENO開始.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_OPENO開始.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.TXT_OPENO開始.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.TXT_OPENO開始.DropDown.AllowDrop = False
        Me.TXT_OPENO開始.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_OPENO開始.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.TXT_OPENO開始.Fields.IntegerPart.MaxDigits = 5
        Me.TXT_OPENO開始.Fields.IntegerPart.MinDigits = 1
        Me.TXT_OPENO開始.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_OPENO開始.HighlightText = True
        Me.TXT_OPENO開始.Location = New System.Drawing.Point(125, 74)
        Me.TXT_OPENO開始.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.TXT_OPENO開始.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_OPENO開始.Name = "TXT_OPENO開始"
        Me.TXT_OPENO開始.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_OPENO開始.Size = New System.Drawing.Size(48, 22)
        Me.TXT_OPENO開始.Spin.AllowSpin = False
        Me.TXT_OPENO開始.Spin.SpinOnKeys = False
        Me.TXT_OPENO開始.Spin.SpinOnWheel = False
        Me.TXT_OPENO開始.TabIndex = 0
        Me.TXT_OPENO開始.Value = New Decimal(New Integer() {99999, 0, 0, 0})
        '
        'FNC_KEY
        '
        Me.FNC_KEY.KeySets.Remove("Default")
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, True, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, True, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, True, System.Drawing.Color.Empty, -1, "F3 クリア", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, False, System.Drawing.Color.Empty, -1, "F4 項目参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, True, System.Drawing.Color.Empty, -1, "印刷設定", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, True, System.Drawing.Color.Empty, -1, "F10 PDF保存", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, True, System.Drawing.Color.Empty, -1, "F11 CSV保存", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 戻る", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 673)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1129, 32)
        Me.FNC_KEY.TabIndex = 494
        Me.FNC_KEY.TabStop = False
        '
        'LBL_管理NO
        '
        Me.LBL_管理NO.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_管理NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_管理NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_管理NO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_管理NO.Location = New System.Drawing.Point(15, 98)
        Me.LBL_管理NO.Name = "LBL_管理NO"
        Me.LBL_管理NO.ShadowEffect = ShadowEffect1
        Me.LBL_管理NO.Size = New System.Drawing.Size(109, 22)
        Me.LBL_管理NO.TabIndex = 495
        Me.LBL_管理NO.Text = "管理NO"
        Me.LBL_管理NO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_管理NO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_OPENO終了
        '
        Me.TXT_OPENO終了.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_OPENO終了.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.TXT_OPENO終了.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.TXT_OPENO終了.DropDown.AllowDrop = False
        Me.TXT_OPENO終了.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_OPENO終了.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.TXT_OPENO終了.Fields.IntegerPart.MaxDigits = 5
        Me.TXT_OPENO終了.Fields.IntegerPart.MinDigits = 1
        Me.TXT_OPENO終了.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_OPENO終了.HighlightText = True
        Me.TXT_OPENO終了.Location = New System.Drawing.Point(223, 74)
        Me.TXT_OPENO終了.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.TXT_OPENO終了.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_OPENO終了.Name = "TXT_OPENO終了"
        Me.TXT_OPENO終了.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_OPENO終了.Size = New System.Drawing.Size(48, 22)
        Me.TXT_OPENO終了.Spin.AllowSpin = False
        Me.TXT_OPENO終了.Spin.SpinOnKeys = False
        Me.TXT_OPENO終了.Spin.SpinOnWheel = False
        Me.TXT_OPENO終了.TabIndex = 1
        Me.TXT_OPENO終了.Value = New Decimal(New Integer() {99999, 0, 0, 0})
        '
        'PNL_Header
        '
        Me.PNL_Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.PNL_Header.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PNL_Header.Controls.Add(Me.Ctl_MOD_IFO1)
        Me.PNL_Header.Controls.Add(Me.DSP_TITLE)
        Me.PNL_Header.Dock = System.Windows.Forms.DockStyle.Top
        Me.PNL_Header.Location = New System.Drawing.Point(0, 0)
        Me.PNL_Header.Name = "PNL_Header"
        Me.PNL_Header.Size = New System.Drawing.Size(1129, 52)
        Me.PNL_Header.TabIndex = 497
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.Ctl_MOD_IFO1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(0, 29)
        Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
        Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(1125, 19)
        Me.Ctl_MOD_IFO1.TabIndex = 278
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.DSP_TITLE.Dock = System.Windows.Forms.DockStyle.Top
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(0, 0)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect2
        Me.DSP_TITLE.Size = New System.Drawing.Size(1125, 29)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_OPENO
        '
        Me.LBL_OPENO.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_OPENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_OPENO.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_OPENO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_OPENO.Location = New System.Drawing.Point(15, 74)
        Me.LBL_OPENO.Name = "LBL_OPENO"
        Me.LBL_OPENO.ShadowEffect = ShadowEffect3
        Me.LBL_OPENO.Size = New System.Drawing.Size(109, 22)
        Me.LBL_OPENO.TabIndex = 498
        Me.LBL_OPENO.Text = "OPENO"
        Me.LBL_OPENO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_OPENO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_管理NO開始
        '
        Me.TXT_管理NO開始.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_管理NO開始.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {0}
        Me.TXT_管理NO開始.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField3})
        Me.TXT_管理NO開始.DropDown.AllowDrop = False
        Me.TXT_管理NO開始.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_管理NO開始.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.TXT_管理NO開始.Fields.IntegerPart.MaxDigits = 6
        Me.TXT_管理NO開始.Fields.IntegerPart.MinDigits = 1
        Me.TXT_管理NO開始.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_管理NO開始.HighlightText = True
        Me.TXT_管理NO開始.Location = New System.Drawing.Point(125, 98)
        Me.TXT_管理NO開始.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.TXT_管理NO開始.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_管理NO開始.Name = "TXT_管理NO開始"
        Me.TXT_管理NO開始.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_管理NO開始.Size = New System.Drawing.Size(56, 22)
        Me.TXT_管理NO開始.Spin.AllowSpin = False
        Me.TXT_管理NO開始.Spin.SpinOnKeys = False
        Me.TXT_管理NO開始.Spin.SpinOnWheel = False
        Me.TXT_管理NO開始.TabIndex = 2
        Me.TXT_管理NO開始.Value = New Decimal(New Integer() {99999, 0, 0, 0})
        '
        'LBL_SEP管理番号
        '
        Me.LBL_SEP管理番号.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_SEP管理番号.Location = New System.Drawing.Point(190, 102)
        Me.LBL_SEP管理番号.Name = "LBL_SEP管理番号"
        Me.LBL_SEP管理番号.Size = New System.Drawing.Size(19, 19)
        Me.LBL_SEP管理番号.TabIndex = 500
        Me.LBL_SEP管理番号.Text = "～"
        Me.LBL_SEP管理番号.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_SEP管理番号.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_管理NO終了
        '
        Me.TXT_管理NO終了.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_管理NO終了.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {0}
        Me.TXT_管理NO終了.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField4})
        Me.TXT_管理NO終了.DropDown.AllowDrop = False
        Me.TXT_管理NO終了.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_管理NO終了.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.TXT_管理NO終了.Fields.IntegerPart.MaxDigits = 6
        Me.TXT_管理NO終了.Fields.IntegerPart.MinDigits = 1
        Me.TXT_管理NO終了.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_管理NO終了.HighlightText = True
        Me.TXT_管理NO終了.Location = New System.Drawing.Point(223, 98)
        Me.TXT_管理NO終了.MaxValue = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.TXT_管理NO終了.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_管理NO終了.Name = "TXT_管理NO終了"
        Me.TXT_管理NO終了.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_管理NO終了.Size = New System.Drawing.Size(56, 22)
        Me.TXT_管理NO終了.Spin.AllowSpin = False
        Me.TXT_管理NO終了.Spin.SpinOnKeys = False
        Me.TXT_管理NO終了.Spin.SpinOnWheel = False
        Me.TXT_管理NO終了.TabIndex = 3
        Me.TXT_管理NO終了.Value = New Decimal(New Integer() {999999, 0, 0, 0})
        '
        'LBL_エラーのみ
        '
        Me.LBL_エラーのみ.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_エラーのみ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_エラーのみ.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_エラーのみ.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_エラーのみ.Location = New System.Drawing.Point(15, 122)
        Me.LBL_エラーのみ.Name = "LBL_エラーのみ"
        Me.LBL_エラーのみ.ShadowEffect = ShadowEffect4
        Me.LBL_エラーのみ.Size = New System.Drawing.Size(109, 22)
        Me.LBL_エラーのみ.TabIndex = 502
        Me.LBL_エラーのみ.Text = "エラーのみ出力"
        Me.LBL_エラーのみ.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_エラーのみ.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_エラーのみ
        '
        Me.TXT_エラーのみ.AutoSize = True
        Me.TXT_エラーのみ.Location = New System.Drawing.Point(131, 127)
        Me.TXT_エラーのみ.Name = "TXT_エラーのみ"
        Me.TXT_エラーのみ.Size = New System.Drawing.Size(15, 14)
        Me.TXT_エラーのみ.TabIndex = 4
        Me.TXT_エラーのみ.UseVisualStyleBackColor = True
        '
        'STT_MSG
        '
        Me.STT_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.STT_MSG.Location = New System.Drawing.Point(0, 705)
        Me.STT_MSG.Name = "STT_MSG"
        Me.STT_MSG.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.ERR, Me.MSG})
        Me.STT_MSG.ShowPanels = True
        Me.STT_MSG.Size = New System.Drawing.Size(1129, 18)
        Me.STT_MSG.SizingGrip = False
        Me.STT_MSG.TabIndex = 504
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
        Me.MSG.Width = 1109
        '
        'FrmDL010
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1129, 723)
        Me.Controls.Add(Me.TXT_エラーのみ)
        Me.Controls.Add(Me.LBL_エラーのみ)
        Me.Controls.Add(Me.TXT_管理NO終了)
        Me.Controls.Add(Me.TXT_管理NO開始)
        Me.Controls.Add(Me.LBL_SEP管理番号)
        Me.Controls.Add(Me.LBL_OPENO)
        Me.Controls.Add(Me.PNL_Header)
        Me.Controls.Add(Me.TXT_OPENO終了)
        Me.Controls.Add(Me.LBL_管理NO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.TXT_OPENO開始)
        Me.Controls.Add(Me.LBL_SEPOPENO)
        Me.Controls.Add(Me.STT_MSG)
        Me.Name = "FrmDL010"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.TXT_OPENO開始, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_OPENO終了, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.TXT_管理NO開始, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_管理NO終了, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LBL_SEPOPENO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_OPENO開始 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents LBL_管理NO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_OPENO終了 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents PNL_Header As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents Ctl_MOD_IFO1 As Common.Ctl_MOD_IFO
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_OPENO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_管理NO開始 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents LBL_SEP管理番号 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_管理NO終了 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents LBL_エラーのみ As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_エラーのみ As System.Windows.Forms.CheckBox
    Friend WithEvents STT_MSG As System.Windows.Forms.StatusBar
    Friend WithEvents ERR As System.Windows.Forms.StatusBarPanel
    Friend WithEvents MSG As System.Windows.Forms.StatusBarPanel
End Class
