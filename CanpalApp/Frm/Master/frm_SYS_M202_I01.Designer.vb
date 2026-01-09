<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_SYS_M202_I01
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
        Dim ShadowEffect11 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_SYS_M202_I01))
        Dim ShadowEffect12 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect13 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect14 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect15 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect16 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect17 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect18 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect19 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect20 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField()
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField()
        Dim NumberDecimalSeparatorDisplayField2 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField()
        Dim NumberDecimalPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ctl_USR_IFO = New Common.Ctl_USR_IFO()
        Me.LBL_SHAINCD = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_KA_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_KA_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_BU_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_BU_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_SHAINKBN = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_SHAINRYAKU = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_EIGYO_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_SHAINNA = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_SHAINKANA = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_BIKO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_BIKO = New GrapeCity.Win.Buttons.GcLabel()
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.TXT_SHAINNA = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SHAINKANA = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.TXT_SHAINRYAKU = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.CMB_SHAINKBN = New Common.LibraryComboBox()
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton()
        Me.TXT_SHAINCD = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.TXT_EIGYO_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_KA_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BU_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SHAINNA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SHAINKANA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SHAINRYAKU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CMB_SHAINKBN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SHAINCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_EIGYO_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PNL_Header
        '
        Me.PNL_Header.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.PNL_Header.Controls.Add(Me.Ctl_MOD_IFO1)
        Me.PNL_Header.Controls.Add(Me.DSP_TITLE)
        Me.PNL_Header.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PNL_Header.Location = New System.Drawing.Point(0, 0)
        Me.PNL_Header.Name = "PNL_Header"
        Me.PNL_Header.Size = New System.Drawing.Size(1350, 35)
        Me.PNL_Header.TabIndex = 279
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(81, Byte), Integer))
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
        Me.DSP_TITLE.ShadowEffect = ShadowEffect11
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 34)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "社員マスタ"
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, True, System.Drawing.Color.Empty, -1, "F1 新規", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, True, System.Drawing.Color.Empty, -1, "F2 訂正", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, True, System.Drawing.Color.Empty, -1, "F3 削除", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, True, System.Drawing.Color.Empty, -1, "F4 参照", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 メニューへ", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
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
        'Ctl_USR_IFO
        '
        Me.Ctl_USR_IFO.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Ctl_USR_IFO.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Ctl_USR_IFO.Location = New System.Drawing.Point(0, 603)
        Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
        Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1350, 25)
        Me.Ctl_USR_IFO.TabIndex = 356
        Me.Ctl_USR_IFO.TabStop = False
        '
        'LBL_SHAINCD
        '
        Me.LBL_SHAINCD.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_SHAINCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHAINCD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHAINCD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SHAINCD.Location = New System.Drawing.Point(19, 65)
        Me.LBL_SHAINCD.Name = "LBL_SHAINCD"
        Me.LBL_SHAINCD.ShadowEffect = ShadowEffect12
        Me.LBL_SHAINCD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHAINCD.TabIndex = 358
        Me.LBL_SHAINCD.Text = "社員CD"
        Me.LBL_SHAINCD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHAINCD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_KA_CD
        '
        Me.LBL_KA_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_KA_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_KA_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_KA_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_KA_CD.Location = New System.Drawing.Point(19, 249)
        Me.LBL_KA_CD.Name = "LBL_KA_CD"
        Me.LBL_KA_CD.ShadowEffect = ShadowEffect13
        Me.LBL_KA_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_KA_CD.TabIndex = 363
        Me.LBL_KA_CD.Text = "課CD"
        Me.LBL_KA_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_KA_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_KA_CD
        '
        Me.TXT_KA_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_KA_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_KA_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_KA_CD.HighlightText = True
        Me.TXT_KA_CD.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.TXT_KA_CD.Location = New System.Drawing.Point(168, 249)
        Me.TXT_KA_CD.MaxLength = 4
        Me.TXT_KA_CD.Name = "TXT_KA_CD"
        Me.TXT_KA_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_KA_CD.Size = New System.Drawing.Size(126, 22)
        Me.TXT_KA_CD.TabIndex = 7
        Me.TXT_KA_CD.Text = "9999"
        '
        'LBL_BU_CD
        '
        Me.LBL_BU_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BU_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BU_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BU_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BU_CD.Location = New System.Drawing.Point(19, 226)
        Me.LBL_BU_CD.Name = "LBL_BU_CD"
        Me.LBL_BU_CD.ShadowEffect = ShadowEffect14
        Me.LBL_BU_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BU_CD.TabIndex = 362
        Me.LBL_BU_CD.Text = "部CD"
        Me.LBL_BU_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BU_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_BU_CD
        '
        Me.TXT_BU_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BU_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_BU_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BU_CD.HighlightText = True
        Me.TXT_BU_CD.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.TXT_BU_CD.Location = New System.Drawing.Point(168, 226)
        Me.TXT_BU_CD.MaxLength = 4
        Me.TXT_BU_CD.Name = "TXT_BU_CD"
        Me.TXT_BU_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BU_CD.Size = New System.Drawing.Size(126, 22)
        Me.TXT_BU_CD.TabIndex = 6
        Me.TXT_BU_CD.Text = "9999"
        '
        'LBL_SHAINKBN
        '
        Me.LBL_SHAINKBN.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SHAINKBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHAINKBN.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHAINKBN.Location = New System.Drawing.Point(19, 180)
        Me.LBL_SHAINKBN.Name = "LBL_SHAINKBN"
        Me.LBL_SHAINKBN.ShadowEffect = ShadowEffect15
        Me.LBL_SHAINKBN.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHAINKBN.TabIndex = 696
        Me.LBL_SHAINKBN.Text = "社員区分"
        Me.LBL_SHAINKBN.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHAINKBN.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_SHAINRYAKU
        '
        Me.LBL_SHAINRYAKU.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SHAINRYAKU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHAINRYAKU.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHAINRYAKU.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SHAINRYAKU.Location = New System.Drawing.Point(19, 157)
        Me.LBL_SHAINRYAKU.Name = "LBL_SHAINRYAKU"
        Me.LBL_SHAINRYAKU.ShadowEffect = ShadowEffect16
        Me.LBL_SHAINRYAKU.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHAINRYAKU.TabIndex = 708
        Me.LBL_SHAINRYAKU.Text = "社員名略称"
        Me.LBL_SHAINRYAKU.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHAINRYAKU.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_EIGYO_CD
        '
        Me.LBL_EIGYO_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_EIGYO_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_EIGYO_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_EIGYO_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_EIGYO_CD.Location = New System.Drawing.Point(19, 203)
        Me.LBL_EIGYO_CD.Name = "LBL_EIGYO_CD"
        Me.LBL_EIGYO_CD.ShadowEffect = ShadowEffect17
        Me.LBL_EIGYO_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_EIGYO_CD.TabIndex = 717
        Me.LBL_EIGYO_CD.Text = "営業所CD"
        Me.LBL_EIGYO_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_EIGYO_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_SHAINNA
        '
        Me.LBL_SHAINNA.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SHAINNA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHAINNA.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHAINNA.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SHAINNA.Location = New System.Drawing.Point(19, 111)
        Me.LBL_SHAINNA.Name = "LBL_SHAINNA"
        Me.LBL_SHAINNA.ShadowEffect = ShadowEffect18
        Me.LBL_SHAINNA.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHAINNA.TabIndex = 721
        Me.LBL_SHAINNA.Text = "社員名"
        Me.LBL_SHAINNA.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHAINNA.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_SHAINKANA
        '
        Me.LBL_SHAINKANA.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SHAINKANA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SHAINKANA.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SHAINKANA.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SHAINKANA.Location = New System.Drawing.Point(19, 134)
        Me.LBL_SHAINKANA.Name = "LBL_SHAINKANA"
        Me.LBL_SHAINKANA.ShadowEffect = ShadowEffect19
        Me.LBL_SHAINKANA.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SHAINKANA.TabIndex = 723
        Me.LBL_SHAINKANA.Text = "社員名カナ"
        Me.LBL_SHAINKANA.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SHAINKANA.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_BIKO
        '
        Me.TXT_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BIKO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BIKO.HighlightText = True
        Me.TXT_BIKO.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_BIKO.Location = New System.Drawing.Point(168, 295)
        Me.TXT_BIKO.MaxLength = 60
        Me.TXT_BIKO.Name = "TXT_BIKO"
        Me.TXT_BIKO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BIKO.Size = New System.Drawing.Size(614, 22)
        Me.TXT_BIKO.TabIndex = 8
        '
        'LBL_BIKO
        '
        Me.LBL_BIKO.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BIKO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BIKO.Location = New System.Drawing.Point(19, 295)
        Me.LBL_BIKO.Name = "LBL_BIKO"
        Me.LBL_BIKO.ShadowEffect = ShadowEffect20
        Me.LBL_BIKO.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BIKO.TabIndex = 770
        Me.LBL_BIKO.Text = "備考"
        Me.LBL_BIKO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BIKO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_SHAINNA
        '
        Me.TXT_SHAINNA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SHAINNA.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SHAINNA.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SHAINNA.HighlightText = True
        Me.TXT_SHAINNA.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_SHAINNA.Location = New System.Drawing.Point(168, 111)
        Me.TXT_SHAINNA.MaxLength = 50
        Me.TXT_SHAINNA.Name = "TXT_SHAINNA"
        Me.TXT_SHAINNA.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SHAINNA.Size = New System.Drawing.Size(614, 22)
        Me.TXT_SHAINNA.TabIndex = 1
        Me.TXT_SHAINNA.Text = "----5---10---15---20---25---30---35---40---45---50"
        '
        'TXT_SHAINKANA
        '
        Me.TXT_SHAINKANA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SHAINKANA.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SHAINKANA.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SHAINKANA.HighlightText = True
        Me.TXT_SHAINKANA.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_SHAINKANA.Location = New System.Drawing.Point(168, 134)
        Me.TXT_SHAINKANA.MaxLength = 60
        Me.TXT_SHAINKANA.Name = "TXT_SHAINKANA"
        Me.TXT_SHAINKANA.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SHAINKANA.Size = New System.Drawing.Size(614, 22)
        Me.TXT_SHAINKANA.TabIndex = 2
        '
        'TXT_SHAINRYAKU
        '
        Me.TXT_SHAINRYAKU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SHAINRYAKU.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SHAINRYAKU.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SHAINRYAKU.HighlightText = True
        Me.TXT_SHAINRYAKU.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_SHAINRYAKU.Location = New System.Drawing.Point(168, 157)
        Me.TXT_SHAINRYAKU.MaxLength = 40
        Me.TXT_SHAINRYAKU.Name = "TXT_SHAINRYAKU"
        Me.TXT_SHAINRYAKU.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SHAINRYAKU.Size = New System.Drawing.Size(409, 22)
        Me.TXT_SHAINRYAKU.TabIndex = 3
        '
        'CMB_SHAINKBN
        '
        Me.CMB_SHAINKBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CMB_SHAINKBN.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.CMB_SHAINKBN.Division = "218"
        Me.CMB_SHAINKBN.DropDown.AutoWidth = True
        Me.CMB_SHAINKBN.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        Me.CMB_SHAINKBN.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CMB_SHAINKBN.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.CMB_SHAINKBN.IsSystemLibrary = False
        Me.CMB_SHAINKBN.ListHeaderPane.Visible = False
        Me.CMB_SHAINKBN.Location = New System.Drawing.Point(168, 180)
        Me.CMB_SHAINKBN.Name = "CMB_SHAINKBN"
        Me.CMB_SHAINKBN.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.CMB_SHAINKBN.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.CMB_SHAINKBN.Size = New System.Drawing.Size(200, 22)
        Me.CMB_SHAINKBN.Spin.AllowSpin = False
        Me.CMB_SHAINKBN.Spin.SpinOnKeys = False
        Me.CMB_SHAINKBN.Spin.SpinOnWheel = False
        Me.CMB_SHAINKBN.TabIndex = 4
        Me.CMB_SHAINKBN.Text = "2：部署など社員でない場合"
        Me.CMB_SHAINKBN.Value = ""
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'TXT_SHAINCD
        '
        Me.TXT_SHAINCD.BackColor = System.Drawing.Color.White
        Me.TXT_SHAINCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SHAINCD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_SHAINCD.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.TXT_SHAINCD.DisabledForeColor = System.Drawing.SystemColors.WindowText
        NumberIntegerPartDisplayField2.GroupSeparator = Global.Microsoft.VisualBasic.ChrW(0)
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 3, 3, 0}
        NumberIntegerPartDisplayField2.MinDigits = 0
        Me.TXT_SHAINCD.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2, NumberDecimalSeparatorDisplayField2, NumberDecimalPartDisplayField2})
        Me.TXT_SHAINCD.DropDown.AllowDrop = False
        Me.TXT_SHAINCD.Fields.DecimalPart.MaxDigits = 0
        Me.TXT_SHAINCD.Fields.IntegerPart.GroupSeparator = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TXT_SHAINCD.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.TXT_SHAINCD.Fields.IntegerPart.MaxDigits = 5
        Me.TXT_SHAINCD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SHAINCD.HighlightText = True
        Me.TXT_SHAINCD.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_SHAINCD.Location = New System.Drawing.Point(168, 65)
        Me.TXT_SHAINCD.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        Me.TXT_SHAINCD.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.TXT_SHAINCD.Name = "TXT_SHAINCD"
        Me.TXT_SHAINCD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SHAINCD.Size = New System.Drawing.Size(126, 22)
        Me.TXT_SHAINCD.Spin.AllowSpin = False
        Me.TXT_SHAINCD.Spin.SpinOnKeys = False
        Me.TXT_SHAINCD.Spin.SpinOnWheel = False
        Me.TXT_SHAINCD.TabIndex = 0
        Me.TXT_SHAINCD.Value = New Decimal(New Integer() {99999, 0, 0, 0})
        '
        'TXT_EIGYO_CD
        '
        Me.TXT_EIGYO_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_EIGYO_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_EIGYO_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_EIGYO_CD.HighlightText = True
        Me.TXT_EIGYO_CD.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.TXT_EIGYO_CD.Location = New System.Drawing.Point(168, 203)
        Me.TXT_EIGYO_CD.MaxLength = 1
        Me.TXT_EIGYO_CD.Name = "TXT_EIGYO_CD"
        Me.TXT_EIGYO_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_EIGYO_CD.Size = New System.Drawing.Size(126, 22)
        Me.TXT_EIGYO_CD.TabIndex = 5
        Me.TXT_EIGYO_CD.Text = "9"
        '
        'frm_SYS_M202_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 678)
        Me.Controls.Add(Me.TXT_EIGYO_CD)
        Me.Controls.Add(Me.TXT_SHAINCD)
        Me.Controls.Add(Me.CMB_SHAINKBN)
        Me.Controls.Add(Me.TXT_SHAINRYAKU)
        Me.Controls.Add(Me.TXT_SHAINKANA)
        Me.Controls.Add(Me.TXT_SHAINNA)
        Me.Controls.Add(Me.TXT_BIKO)
        Me.Controls.Add(Me.LBL_BIKO)
        Me.Controls.Add(Me.LBL_SHAINKANA)
        Me.Controls.Add(Me.LBL_SHAINNA)
        Me.Controls.Add(Me.LBL_EIGYO_CD)
        Me.Controls.Add(Me.LBL_SHAINRYAKU)
        Me.Controls.Add(Me.TXT_BU_CD)
        Me.Controls.Add(Me.LBL_SHAINKBN)
        Me.Controls.Add(Me.LBL_KA_CD)
        Me.Controls.Add(Me.TXT_KA_CD)
        Me.Controls.Add(Me.LBL_BU_CD)
        Me.Controls.Add(Me.LBL_SHAINCD)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_SYS_M202_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "社員マスタ"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_KA_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BU_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SHAINNA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SHAINKANA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SHAINRYAKU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CMB_SHAINKBN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SHAINCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_EIGYO_CD, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents LBL_SHAINCD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_KA_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_KA_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_BU_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_BU_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_SHAINKBN As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_SHAINRYAKU As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_EIGYO_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_SHAINNA As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_SHAINKANA As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_BIKO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_BIKO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents Ime1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents TXT_SHAINNA As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SHAINKANA As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents TXT_SHAINRYAKU As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents CMB_SHAINKBN As Common.LibraryComboBox
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents TXT_SHAINCD As GrapeCity.Win.Editors.GcNumber
    Friend WithEvents TXT_EIGYO_CD As GrapeCity.Win.Editors.GcTextBox
End Class
