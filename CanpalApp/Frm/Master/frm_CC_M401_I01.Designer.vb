<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CC_M401_I01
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
        Dim ShadowEffect10 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CC_M401_I01))
        Dim ShadowEffect11 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect12 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect13 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect14 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect15 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect16 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect17 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect18 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.Ctl_USR_IFO = New Common.Ctl_USR_IFO()
        Me.LBL_BANK_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_CUSTMOR_CD = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_CUSTMOR_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_CUSTMOR_NAMEKN = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_NAME_R = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_BANK_NAMEKN = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_BANK_NAME = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_CUSTMOR_NAME = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_BIKO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_BIKO = New GrapeCity.Win.Buttons.GcLabel()
        Me.Ime1 = New GrapeCity.Win.Editors.GcIme()
        Me.TXT_BANK_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_CUSTMOR_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_NAME_R = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.TXT_BANK_NAMEKN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_BANK_CD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_CUSTMOR_NAMEKN = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CUSTMOR_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BANK_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CUSTMOR_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_NAME_R, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BANK_NAMEKN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BANK_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CUSTMOR_NAMEKN, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.ShadowEffect = ShadowEffect10
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 34)
        Me.DSP_TITLE.TabIndex = 277
        Me.DSP_TITLE.Text = "銀行マスタ"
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
        'LBL_BANK_CD
        '
        Me.LBL_BANK_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_BANK_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BANK_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BANK_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BANK_CD.Location = New System.Drawing.Point(19, 54)
        Me.LBL_BANK_CD.Name = "LBL_BANK_CD"
        Me.LBL_BANK_CD.ShadowEffect = ShadowEffect11
        Me.LBL_BANK_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BANK_CD.TabIndex = 358
        Me.LBL_BANK_CD.Text = "銀行CD"
        Me.LBL_BANK_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BANK_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_CUSTMOR_CD
        '
        Me.LBL_CUSTMOR_CD.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_CUSTMOR_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_CUSTMOR_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_CUSTMOR_CD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_CUSTMOR_CD.Location = New System.Drawing.Point(19, 77)
        Me.LBL_CUSTMOR_CD.Name = "LBL_CUSTMOR_CD"
        Me.LBL_CUSTMOR_CD.ShadowEffect = ShadowEffect12
        Me.LBL_CUSTMOR_CD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_CUSTMOR_CD.TabIndex = 362
        Me.LBL_CUSTMOR_CD.Text = "支店CD"
        Me.LBL_CUSTMOR_CD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_CUSTMOR_CD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_CUSTMOR_CD
        '
        Me.TXT_CUSTMOR_CD.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_CUSTMOR_CD.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_CUSTMOR_CD.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_CUSTMOR_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_CUSTMOR_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_CUSTMOR_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_CUSTMOR_CD.Format = "9"
        Me.TXT_CUSTMOR_CD.HighlightText = True
        Me.TXT_CUSTMOR_CD.Location = New System.Drawing.Point(168, 77)
        Me.TXT_CUSTMOR_CD.MaxLength = 3
        Me.TXT_CUSTMOR_CD.Name = "TXT_CUSTMOR_CD"
        Me.TXT_CUSTMOR_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_CUSTMOR_CD.Size = New System.Drawing.Size(62, 22)
        Me.TXT_CUSTMOR_CD.TabIndex = 1
        Me.TXT_CUSTMOR_CD.Text = "999"
        '
        'LBL_CUSTMOR_NAMEKN
        '
        Me.LBL_CUSTMOR_NAMEKN.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_CUSTMOR_NAMEKN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_CUSTMOR_NAMEKN.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_CUSTMOR_NAMEKN.Location = New System.Drawing.Point(19, 191)
        Me.LBL_CUSTMOR_NAMEKN.Name = "LBL_CUSTMOR_NAMEKN"
        Me.LBL_CUSTMOR_NAMEKN.ShadowEffect = ShadowEffect13
        Me.LBL_CUSTMOR_NAMEKN.Size = New System.Drawing.Size(148, 22)
        Me.LBL_CUSTMOR_NAMEKN.TabIndex = 696
        Me.LBL_CUSTMOR_NAMEKN.Text = "支店名カナ"
        Me.LBL_CUSTMOR_NAMEKN.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_CUSTMOR_NAMEKN.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_NAME_R
        '
        Me.LBL_NAME_R.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_NAME_R.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_NAME_R.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_NAME_R.Location = New System.Drawing.Point(19, 214)
        Me.LBL_NAME_R.Name = "LBL_NAME_R"
        Me.LBL_NAME_R.ShadowEffect = ShadowEffect14
        Me.LBL_NAME_R.Size = New System.Drawing.Size(148, 22)
        Me.LBL_NAME_R.TabIndex = 701
        Me.LBL_NAME_R.Text = "銀行略称"
        Me.LBL_NAME_R.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_NAME_R.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_BANK_NAMEKN
        '
        Me.LBL_BANK_NAMEKN.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BANK_NAMEKN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BANK_NAMEKN.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BANK_NAMEKN.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BANK_NAMEKN.Location = New System.Drawing.Point(19, 168)
        Me.LBL_BANK_NAMEKN.Name = "LBL_BANK_NAMEKN"
        Me.LBL_BANK_NAMEKN.ShadowEffect = ShadowEffect15
        Me.LBL_BANK_NAMEKN.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BANK_NAMEKN.TabIndex = 708
        Me.LBL_BANK_NAMEKN.Text = "銀行名カナ"
        Me.LBL_BANK_NAMEKN.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BANK_NAMEKN.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_BANK_NAME
        '
        Me.LBL_BANK_NAME.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BANK_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BANK_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BANK_NAME.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BANK_NAME.Location = New System.Drawing.Point(19, 122)
        Me.LBL_BANK_NAME.Name = "LBL_BANK_NAME"
        Me.LBL_BANK_NAME.ShadowEffect = ShadowEffect16
        Me.LBL_BANK_NAME.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BANK_NAME.TabIndex = 721
        Me.LBL_BANK_NAME.Text = "銀行名"
        Me.LBL_BANK_NAME.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BANK_NAME.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_CUSTMOR_NAME
        '
        Me.LBL_CUSTMOR_NAME.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_CUSTMOR_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_CUSTMOR_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_CUSTMOR_NAME.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_CUSTMOR_NAME.Location = New System.Drawing.Point(19, 145)
        Me.LBL_CUSTMOR_NAME.Name = "LBL_CUSTMOR_NAME"
        Me.LBL_CUSTMOR_NAME.ShadowEffect = ShadowEffect17
        Me.LBL_CUSTMOR_NAME.Size = New System.Drawing.Size(148, 22)
        Me.LBL_CUSTMOR_NAME.TabIndex = 723
        Me.LBL_CUSTMOR_NAME.Text = "支店名"
        Me.LBL_CUSTMOR_NAME.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_CUSTMOR_NAME.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_BIKO
        '
        Me.TXT_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BIKO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BIKO.HighlightText = True
        Me.TXT_BIKO.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.TXT_BIKO.Location = New System.Drawing.Point(168, 257)
        Me.TXT_BIKO.MaxLength = 60
        Me.TXT_BIKO.Name = "TXT_BIKO"
        Me.TXT_BIKO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BIKO.Size = New System.Drawing.Size(614, 22)
        Me.TXT_BIKO.TabIndex = 7
        '
        'LBL_BIKO
        '
        Me.LBL_BIKO.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BIKO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BIKO.Location = New System.Drawing.Point(19, 257)
        Me.LBL_BIKO.Name = "LBL_BIKO"
        Me.LBL_BIKO.ShadowEffect = ShadowEffect18
        Me.LBL_BIKO.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BIKO.TabIndex = 770
        Me.LBL_BIKO.Text = "備考"
        Me.LBL_BIKO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BIKO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_BANK_NAME
        '
        Me.TXT_BANK_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BANK_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_BANK_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BANK_NAME.HighlightText = True
        Me.TXT_BANK_NAME.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_BANK_NAME.Location = New System.Drawing.Point(168, 122)
        Me.TXT_BANK_NAME.MaxLength = 60
        Me.TXT_BANK_NAME.Name = "TXT_BANK_NAME"
        Me.TXT_BANK_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BANK_NAME.Size = New System.Drawing.Size(614, 22)
        Me.TXT_BANK_NAME.TabIndex = 2
        Me.TXT_BANK_NAME.Text = "----5---10---15---20---25---30---35---40---45---50---55---60"
        '
        'TXT_CUSTMOR_NAME
        '
        Me.TXT_CUSTMOR_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_CUSTMOR_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_CUSTMOR_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_CUSTMOR_NAME.HighlightText = True
        Me.TXT_CUSTMOR_NAME.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_CUSTMOR_NAME.Location = New System.Drawing.Point(168, 145)
        Me.TXT_CUSTMOR_NAME.MaxLength = 60
        Me.TXT_CUSTMOR_NAME.Name = "TXT_CUSTMOR_NAME"
        Me.TXT_CUSTMOR_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_CUSTMOR_NAME.Size = New System.Drawing.Size(614, 22)
        Me.TXT_CUSTMOR_NAME.TabIndex = 3
        '
        'TXT_NAME_R
        '
        Me.TXT_NAME_R.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_NAME_R.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_NAME_R.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_NAME_R.HighlightText = True
        Me.TXT_NAME_R.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_NAME_R.Location = New System.Drawing.Point(168, 214)
        Me.TXT_NAME_R.MaxLength = 40
        Me.TXT_NAME_R.Name = "TXT_NAME_R"
        Me.TXT_NAME_R.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_NAME_R.Size = New System.Drawing.Size(407, 22)
        Me.TXT_NAME_R.TabIndex = 6
        '
        'TXT_BANK_NAMEKN
        '
        Me.TXT_BANK_NAMEKN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BANK_NAMEKN.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_BANK_NAMEKN.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BANK_NAMEKN.HighlightText = True
        Me.TXT_BANK_NAMEKN.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_BANK_NAMEKN.Location = New System.Drawing.Point(168, 168)
        Me.TXT_BANK_NAMEKN.MaxLength = 60
        Me.TXT_BANK_NAMEKN.Name = "TXT_BANK_NAMEKN"
        Me.TXT_BANK_NAMEKN.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BANK_NAMEKN.Size = New System.Drawing.Size(614, 22)
        Me.TXT_BANK_NAMEKN.TabIndex = 4
        '
        'TXT_BANK_CD
        '
        Me.TXT_BANK_CD.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_BANK_CD.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_BANK_CD.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_BANK_CD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BANK_CD.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_BANK_CD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BANK_CD.Format = "9"
        Me.TXT_BANK_CD.HighlightText = True
        Me.TXT_BANK_CD.Location = New System.Drawing.Point(168, 54)
        Me.TXT_BANK_CD.MaxLength = 4
        Me.TXT_BANK_CD.Name = "TXT_BANK_CD"
        Me.TXT_BANK_CD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BANK_CD.Size = New System.Drawing.Size(62, 22)
        Me.TXT_BANK_CD.TabIndex = 0
        Me.TXT_BANK_CD.Text = "9999"
        '
        'TXT_CUSTMOR_NAMEKN
        '
        Me.TXT_CUSTMOR_NAMEKN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_CUSTMOR_NAMEKN.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_CUSTMOR_NAMEKN.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_CUSTMOR_NAMEKN.HighlightText = True
        Me.TXT_CUSTMOR_NAMEKN.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_CUSTMOR_NAMEKN.Location = New System.Drawing.Point(168, 191)
        Me.TXT_CUSTMOR_NAMEKN.MaxLength = 60
        Me.TXT_CUSTMOR_NAMEKN.Name = "TXT_CUSTMOR_NAMEKN"
        Me.TXT_CUSTMOR_NAMEKN.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_CUSTMOR_NAMEKN.Size = New System.Drawing.Size(614, 22)
        Me.TXT_CUSTMOR_NAMEKN.TabIndex = 5
        '
        'frm_CC_M401_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 678)
        Me.Controls.Add(Me.TXT_CUSTMOR_NAMEKN)
        Me.Controls.Add(Me.TXT_BANK_NAMEKN)
        Me.Controls.Add(Me.TXT_NAME_R)
        Me.Controls.Add(Me.TXT_CUSTMOR_NAME)
        Me.Controls.Add(Me.TXT_BANK_NAME)
        Me.Controls.Add(Me.TXT_BANK_CD)
        Me.Controls.Add(Me.TXT_BIKO)
        Me.Controls.Add(Me.LBL_BIKO)
        Me.Controls.Add(Me.LBL_CUSTMOR_NAME)
        Me.Controls.Add(Me.LBL_BANK_NAME)
        Me.Controls.Add(Me.LBL_BANK_NAMEKN)
        Me.Controls.Add(Me.LBL_NAME_R)
        Me.Controls.Add(Me.TXT_CUSTMOR_CD)
        Me.Controls.Add(Me.LBL_CUSTMOR_NAMEKN)
        Me.Controls.Add(Me.LBL_CUSTMOR_CD)
        Me.Controls.Add(Me.LBL_BANK_CD)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CC_M401_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "銀行マスタ"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CUSTMOR_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BANK_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CUSTMOR_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_NAME_R, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BANK_NAMEKN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BANK_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CUSTMOR_NAMEKN, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents LBL_BANK_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_CUSTMOR_CD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_CUSTMOR_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_CUSTMOR_NAMEKN As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_NAME_R As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_BANK_NAMEKN As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_BANK_NAME As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_CUSTMOR_NAME As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_BIKO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_BIKO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents Ime1 As GrapeCity.Win.Editors.GcIme
    Friend WithEvents TXT_BANK_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_CUSTMOR_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_NAME_R As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents TXT_BANK_NAMEKN As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_BANK_CD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_CUSTMOR_NAMEKN As GrapeCity.Win.Editors.GcTextBox
End Class
