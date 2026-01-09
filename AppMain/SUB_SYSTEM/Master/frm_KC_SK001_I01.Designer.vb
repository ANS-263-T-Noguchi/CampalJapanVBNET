<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_KC_SK001_I01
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
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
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
        Dim ShadowEffect4 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim ShadowEffect5 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect6 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect7 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_KC_SK001_I01))
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField()
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim NumberDecimalSeparatorDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField()
        Dim NumberDecimalPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_入庫NO = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_前回入庫NO = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_入庫日 = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton()
        Me.LBL_入庫日 = New GrapeCity.Win.Buttons.GcLabel()
        Me.DSP_入庫区分名 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_入庫区分CD = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.LBL_入庫区分 = New GrapeCity.Win.Buttons.GcLabel()
        Me.DSP_入庫場所名 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_入庫場所CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_備考 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_備考 = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ctl_USR_IFO = New Common.Ctl_USR_IFO()
        Me.SHT = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_入庫入力1 = New AppMain.tmp_入庫入力()
        Me.Tmp_入庫入力2 = New AppMain.tmp_入庫入力()
        Me.DSP_数量合計 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.GcLabel42 = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_計 = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcLabel1 = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_入庫NO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.DSP_前回入庫NO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_入庫場所CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.PNL_Header.SuspendLayout()
        CType(Me.TXT_入庫日, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_入庫区分名, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_入庫区分CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_入庫場所名, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_備考, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_数量合計, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_入庫NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_前回入庫NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_入庫場所CD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PNL_Header
        '
        Me.PNL_Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.PNL_Header.Controls.Add(Me.Ctl_MOD_IFO1)
        Me.PNL_Header.Controls.Add(Me.DSP_TITLE)
        Me.PNL_Header.Location = New System.Drawing.Point(0, 0)
        Me.PNL_Header.Name = "PNL_Header"
        Me.PNL_Header.Size = New System.Drawing.Size(1129, 73)
        Me.PNL_Header.TabIndex = 282
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(2, 46)
        Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
        Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(1125, 25)
        Me.Ctl_MOD_IFO1.TabIndex = 278
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(2, 1)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect1
        Me.DSP_TITLE.Size = New System.Drawing.Size(1123, 48)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "入庫入力"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_入庫NO
        '
        Me.LBL_入庫NO.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(212, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.LBL_入庫NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_入庫NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_入庫NO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_入庫NO.Location = New System.Drawing.Point(86, 99)
        Me.LBL_入庫NO.Name = "LBL_入庫NO"
        Me.LBL_入庫NO.ShadowEffect = ShadowEffect2
        Me.LBL_入庫NO.Size = New System.Drawing.Size(113, 22)
        Me.LBL_入庫NO.TabIndex = 473
        Me.LBL_入庫NO.Text = "入庫NO"
        Me.LBL_入庫NO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_入庫NO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_前回入庫NO
        '
        Me.LBL_前回入庫NO.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_前回入庫NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_前回入庫NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_前回入庫NO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_前回入庫NO.Location = New System.Drawing.Point(302, 99)
        Me.LBL_前回入庫NO.Name = "LBL_前回入庫NO"
        Me.LBL_前回入庫NO.ShadowEffect = ShadowEffect3
        Me.LBL_前回入庫NO.Size = New System.Drawing.Size(113, 22)
        Me.LBL_前回入庫NO.TabIndex = 476
        Me.LBL_前回入庫NO.Text = "前回入庫NO"
        Me.LBL_前回入庫NO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_前回入庫NO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_入庫日
        '
        Me.TXT_入庫日.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_入庫日.ContentAlignment = System.Drawing.ContentAlignment.MiddleCenter
        DateYearDisplayField1.ShowLeadingZero = True
        DateYearDisplayField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.TXT_入庫日.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.TXT_入庫日.EditMode = GrapeCity.Win.Editors.EditMode.Overwrite
        DateYearField1.YearDigit = GrapeCity.Win.Editors.YearDigitType.TwoDigitYear
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.TXT_入庫日.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.TXT_入庫日.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.TXT_入庫日.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_入庫日.HighlightText = GrapeCity.Win.Editors.HighlightText.All
        Me.TXT_入庫日.Location = New System.Drawing.Point(200, 128)
        Me.TXT_入庫日.Name = "TXT_入庫日"
        Me.TXT_入庫日.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.TXT_入庫日.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_入庫日.Size = New System.Drawing.Size(99, 22)
        Me.TXT_入庫日.Spin.AllowSpin = False
        Me.TXT_入庫日.Spin.SpinOnKeys = False
        Me.TXT_入庫日.Spin.SpinOnWheel = False
        Me.TXT_入庫日.TabIndex = 1
        Me.TXT_入庫日.Value = New Date(2015, 9, 24, 0, 0, 0, 0)
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'LBL_入庫日
        '
        Me.LBL_入庫日.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_入庫日.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_入庫日.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_入庫日.Location = New System.Drawing.Point(86, 128)
        Me.LBL_入庫日.Name = "LBL_入庫日"
        Me.LBL_入庫日.ShadowEffect = ShadowEffect4
        Me.LBL_入庫日.Size = New System.Drawing.Size(113, 22)
        Me.LBL_入庫日.TabIndex = 478
        Me.LBL_入庫日.Text = "入庫日"
        Me.LBL_入庫日.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_入庫日.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'DSP_入庫区分名
        '
        Me.DSP_入庫区分名.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_入庫区分名.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_入庫区分名.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_入庫区分名.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_入庫区分名.Enabled = False
        Me.DSP_入庫区分名.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.DSP_入庫区分名.HighlightText = True
        Me.DSP_入庫区分名.Location = New System.Drawing.Point(265, 152)
        Me.DSP_入庫区分名.Name = "DSP_入庫区分名"
        Me.DSP_入庫区分名.ReadOnly = True
        Me.DSP_入庫区分名.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_入庫区分名.Size = New System.Drawing.Size(225, 22)
        Me.DSP_入庫区分名.TabIndex = 480
        Me.DSP_入庫区分名.TabStop = False
        Me.DSP_入庫区分名.Text = "XXXX5XXX10XXX15XXX20XXX25"
        '
        'TXT_入庫区分CD
        '
        Me.TXT_入庫区分CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_入庫区分CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        NumberIntegerPartDisplayField1.MinDigits = 0
        Me.TXT_入庫区分CD.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberIntegerPartDisplayField1})
        Me.TXT_入庫区分CD.DropDown.AllowDrop = False
        Me.TXT_入庫区分CD.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_入庫区分CD.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.TXT_入庫区分CD.Fields.IntegerPart.MaxDigits = 4
        Me.TXT_入庫区分CD.Fields.IntegerPart.MinDigits = 1
        Me.TXT_入庫区分CD.Fields.SignPrefix.NegativePattern = ""
        Me.TXT_入庫区分CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_入庫区分CD.HighlightText = True
        Me.TXT_入庫区分CD.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_入庫区分CD.Location = New System.Drawing.Point(200, 152)
        Me.TXT_入庫区分CD.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.TXT_入庫区分CD.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_入庫区分CD.Name = "TXT_入庫区分CD"
        Me.TXT_入庫区分CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_入庫区分CD.Size = New System.Drawing.Size(64, 22)
        Me.TXT_入庫区分CD.Spin.AllowSpin = False
        Me.TXT_入庫区分CD.Spin.SpinOnKeys = False
        Me.TXT_入庫区分CD.Spin.SpinOnWheel = False
        Me.TXT_入庫区分CD.TabIndex = 2
        Me.TXT_入庫区分CD.Value = New Decimal(New Integer() {9999, 0, 0, 0})
        '
        'LBL_入庫区分
        '
        Me.LBL_入庫区分.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_入庫区分.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_入庫区分.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_入庫区分.Location = New System.Drawing.Point(86, 152)
        Me.LBL_入庫区分.Name = "LBL_入庫区分"
        Me.LBL_入庫区分.ShadowEffect = ShadowEffect5
        Me.LBL_入庫区分.Size = New System.Drawing.Size(113, 22)
        Me.LBL_入庫区分.TabIndex = 481
        Me.LBL_入庫区分.Text = "入庫区分"
        Me.LBL_入庫区分.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_入庫区分.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'DSP_入庫場所名
        '
        Me.DSP_入庫場所名.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_入庫場所名.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_入庫場所名.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_入庫場所名.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_入庫場所名.Enabled = False
        Me.DSP_入庫場所名.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.DSP_入庫場所名.HighlightText = True
        Me.DSP_入庫場所名.Location = New System.Drawing.Point(265, 176)
        Me.DSP_入庫場所名.Name = "DSP_入庫場所名"
        Me.DSP_入庫場所名.ReadOnly = True
        Me.DSP_入庫場所名.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_入庫場所名.Size = New System.Drawing.Size(225, 22)
        Me.DSP_入庫場所名.TabIndex = 483
        Me.DSP_入庫場所名.TabStop = False
        Me.DSP_入庫場所名.Text = "XXXX5XXX10XXX15XXX20XXX25"
        '
        'LBL_入庫場所CD
        '
        Me.LBL_入庫場所CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_入庫場所CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_入庫場所CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_入庫場所CD.Location = New System.Drawing.Point(86, 176)
        Me.LBL_入庫場所CD.Name = "LBL_入庫場所CD"
        Me.LBL_入庫場所CD.ShadowEffect = ShadowEffect6
        Me.LBL_入庫場所CD.Size = New System.Drawing.Size(113, 22)
        Me.LBL_入庫場所CD.TabIndex = 484
        Me.LBL_入庫場所CD.Text = "入庫場所CD"
        Me.LBL_入庫場所CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_入庫場所CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_備考
        '
        Me.TXT_備考.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_備考.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_備考.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_備考.HighlightText = True
        Me.TXT_備考.Location = New System.Drawing.Point(200, 200)
        Me.TXT_備考.Name = "TXT_備考"
        Me.TXT_備考.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_備考.Size = New System.Drawing.Size(776, 22)
        Me.TXT_備考.TabIndex = 4
        Me.TXT_備考.Text = "XXXX5XXX10XXX15XXX20XXX25XXX30XXX35XXX40XXX45XXX50XXX55XXX60XXX65XXX70XXX75XXX80X" & _
    "XX85XXX90XX100"
        '
        'LBL_備考
        '
        Me.LBL_備考.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.LBL_備考.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_備考.Font = New System.Drawing.Font("ＭＳ ゴシック", 10.0!)
        Me.LBL_備考.Location = New System.Drawing.Point(86, 200)
        Me.LBL_備考.Name = "LBL_備考"
        Me.LBL_備考.ShadowEffect = ShadowEffect7
        Me.LBL_備考.Size = New System.Drawing.Size(113, 22)
        Me.LBL_備考.TabIndex = 628
        Me.LBL_備考.Text = "備考"
        Me.LBL_備考.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_備考.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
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
        Me.STT_MSG.TabIndex = 629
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
        'FNC_KEY
        '
        Me.FNC_KEY.KeySets.Remove("Default")
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, True, System.Drawing.Color.Empty, -1, "F1 新規", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, True, System.Drawing.Color.Empty, -1, "F2 修正", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, True, System.Drawing.Color.Empty, -1, "F3 削除", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 項目参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, True, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, True, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, True, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, True, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 登録", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, True, System.Drawing.Color.Empty, -1, "F11 問合せ", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 メニュー", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 673)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1129, 32)
        Me.FNC_KEY.TabIndex = 6
        Me.FNC_KEY.TabStop = False
        '
        'Ctl_USR_IFO
        '
        Me.Ctl_USR_IFO.Location = New System.Drawing.Point(10, 649)
        Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
        Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1114, 25)
        Me.Ctl_USR_IFO.TabIndex = 631
        Me.Ctl_USR_IFO.TabStop = False
        '
        'SHT
        '
        Me.SHT.AllowClipboard = False
        Me.SHT.AllowUserToDeleteRows = False
        Me.SHT.AllowUserToResize = False
        Me.SHT.AllowUserToZoom = False
        Me.SHT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SHT.ClipboardCopyMode = GrapeCity.Win.MultiRow.ClipboardCopyMode.Disable
        Me.SHT.Location = New System.Drawing.Point(87, 224)
        Me.SHT.Name = "SHT"
        Me.SHT.RowCount = 8
        Me.SHT.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.SHT.Size = New System.Drawing.Size(955, 380)
        Me.SHT.TabIndex = 5
        Me.SHT.Template = Me.Tmp_入庫入力1
        Me.SHT.Text = "GcMultiRow1"
        '
        'DSP_数量合計
        '
        Me.DSP_数量合計.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_数量合計.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_数量合計.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 3, 0}
        NumberIntegerPartDisplayField2.MinDigits = 0
        NumberDecimalPartDisplayField1.MaxDigits = 2
        Me.DSP_数量合計.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField2, NumberDecimalSeparatorDisplayField1, NumberDecimalPartDisplayField1})
        Me.DSP_数量合計.DropDown.AllowDrop = False
        Me.DSP_数量合計.Fields.DecimalPart.MaxDigits = 2
        Me.DSP_数量合計.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.DSP_数量合計.Fields.IntegerPart.MaxDigits = 7
        Me.DSP_数量合計.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.DSP_数量合計.HighlightText = True
        Me.DSP_数量合計.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.DSP_数量合計.Location = New System.Drawing.Point(757, 603)
        Me.DSP_数量合計.MaxValue = New Decimal(New Integer() {999999999, 0, 0, 131072})
        Me.DSP_数量合計.MinValue = New Decimal(New Integer() {999999999, 0, 0, -2147352576})
        Me.DSP_数量合計.Name = "DSP_数量合計"
        Me.DSP_数量合計.ReadOnly = True
        Me.DSP_数量合計.Size = New System.Drawing.Size(121, 20)
        Me.DSP_数量合計.Spin.AllowSpin = False
        Me.DSP_数量合計.Spin.SpinOnKeys = False
        Me.DSP_数量合計.Spin.SpinOnWheel = False
        Me.DSP_数量合計.TabIndex = 637
        Me.DSP_数量合計.TabStop = False
        Me.DSP_数量合計.Value = New Decimal(New Integer() {999999999, 0, 0, -2147352576})
        '
        'GcLabel42
        '
        Me.GcLabel42.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GcLabel42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GcLabel42.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.GcLabel42.Location = New System.Drawing.Point(113, 603)
        Me.GcLabel42.Name = "GcLabel42"
        Me.GcLabel42.Size = New System.Drawing.Size(645, 20)
        Me.GcLabel42.TabIndex = 635
        Me.GcLabel42.Text = "数量合計"
        Me.GcLabel42.TextHAlign = GrapeCity.Win.Common.TextHAlign.Right
        Me.GcLabel42.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_計
        '
        Me.LBL_計.BackColor = System.Drawing.Color.RosyBrown
        Me.LBL_計.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_計.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.LBL_計.Location = New System.Drawing.Point(87, 603)
        Me.LBL_計.Name = "LBL_計"
        Me.LBL_計.Size = New System.Drawing.Size(28, 20)
        Me.LBL_計.TabIndex = 633
        Me.LBL_計.Text = "計"
        Me.LBL_計.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_計.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'GcLabel1
        '
        Me.GcLabel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GcLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GcLabel1.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.0!)
        Me.GcLabel1.Location = New System.Drawing.Point(878, 603)
        Me.GcLabel1.Name = "GcLabel1"
        Me.GcLabel1.Size = New System.Drawing.Size(164, 20)
        Me.GcLabel1.TabIndex = 638
        Me.GcLabel1.TextHAlign = GrapeCity.Win.Common.TextHAlign.Right
        Me.GcLabel1.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'TXT_入庫NO
        '
        Me.TXT_入庫NO.BackColor = System.Drawing.SystemColors.Info
        Me.TXT_入庫NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_入庫NO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_入庫NO.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.TXT_入庫NO.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_入庫NO.Enabled = False
        Me.TXT_入庫NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_入庫NO.HighlightText = True
        Me.TXT_入庫NO.Location = New System.Drawing.Point(200, 99)
        Me.TXT_入庫NO.MaxLength = 8
        Me.TXT_入庫NO.Name = "TXT_入庫NO"
        Me.TXT_入庫NO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_入庫NO.Size = New System.Drawing.Size(99, 22)
        Me.TXT_入庫NO.TabIndex = 0
        Me.TXT_入庫NO.Text = "SS999999"
        '
        'DSP_前回入庫NO
        '
        Me.DSP_前回入庫NO.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_前回入庫NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_前回入庫NO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_前回入庫NO.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_前回入庫NO.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_前回入庫NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.DSP_前回入庫NO.HighlightText = True
        Me.DSP_前回入庫NO.Location = New System.Drawing.Point(416, 99)
        Me.DSP_前回入庫NO.MaxLength = 8
        Me.DSP_前回入庫NO.Name = "DSP_前回入庫NO"
        Me.DSP_前回入庫NO.ReadOnly = True
        Me.DSP_前回入庫NO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_前回入庫NO.Size = New System.Drawing.Size(99, 22)
        Me.DSP_前回入庫NO.TabIndex = 818
        Me.DSP_前回入庫NO.Text = "SS999999"
        '
        'TXT_入庫場所CD
        '
        Me.TXT_入庫場所CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_入庫場所CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_入庫場所CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_入庫場所CD.HighlightText = True
        Me.TXT_入庫場所CD.Location = New System.Drawing.Point(200, 176)
        Me.TXT_入庫場所CD.MaxLength = 7
        Me.TXT_入庫場所CD.Name = "TXT_入庫場所CD"
        Me.TXT_入庫場所CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_入庫場所CD.Size = New System.Drawing.Size(64, 22)
        Me.TXT_入庫場所CD.TabIndex = 3
        Me.TXT_入庫場所CD.Text = "XXXX5XX"
        '
        'frm_KC_SK001_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1129, 723)
        Me.Controls.Add(Me.TXT_入庫場所CD)
        Me.Controls.Add(Me.DSP_前回入庫NO)
        Me.Controls.Add(Me.TXT_入庫NO)
        Me.Controls.Add(Me.GcLabel1)
        Me.Controls.Add(Me.DSP_数量合計)
        Me.Controls.Add(Me.GcLabel42)
        Me.Controls.Add(Me.LBL_計)
        Me.Controls.Add(Me.SHT)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.TXT_備考)
        Me.Controls.Add(Me.LBL_備考)
        Me.Controls.Add(Me.DSP_入庫場所名)
        Me.Controls.Add(Me.LBL_入庫場所CD)
        Me.Controls.Add(Me.DSP_入庫区分名)
        Me.Controls.Add(Me.TXT_入庫区分CD)
        Me.Controls.Add(Me.LBL_入庫区分)
        Me.Controls.Add(Me.TXT_入庫日)
        Me.Controls.Add(Me.LBL_入庫日)
        Me.Controls.Add(Me.LBL_前回入庫NO)
        Me.Controls.Add(Me.LBL_入庫NO)
        Me.Controls.Add(Me.PNL_Header)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.KeyPreview = True
        Me.Name = "frm_KC_SK001_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "入庫入力"
        Me.PNL_Header.ResumeLayout(false)
        CType(Me.TXT_入庫日,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DSP_入庫区分名,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.TXT_入庫区分CD,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DSP_入庫場所名,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.TXT_備考,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ERR,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.MSG,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.SHT,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DSP_数量合計,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.TXT_入庫NO,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DSP_前回入庫NO,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.TXT_入庫場所CD,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents PNL_Header As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents Ctl_MOD_IFO1 As Common.Ctl_MOD_IFO
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_入庫NO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_前回入庫NO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_入庫日 As GrapeCity.Win.Editors.GcDate
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents LBL_入庫日 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents DSP_入庫区分名 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_入庫区分CD As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents LBL_入庫区分 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents DSP_入庫場所名 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_入庫場所CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_備考 As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_備考 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents STT_MSG As System.Windows.Forms.StatusBar
    Friend WithEvents ERR As System.Windows.Forms.StatusBarPanel
    Friend WithEvents MSG As System.Windows.Forms.StatusBarPanel
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents Ctl_USR_IFO As Common.Ctl_USR_IFO
    Friend WithEvents SHT As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents DSP_数量合計 As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents GcLabel42 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_計 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents GcLabel1 As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents Tmp_入庫入力2 As AppMain.tmp_入庫入力
    Friend WithEvents TXT_入庫NO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_前回入庫NO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_入庫場所CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents Tmp_入庫入力1 As AppMain.tmp_入庫入力
End Class
