<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_CS_SM003_I01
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_CS_SM003_I01))
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect4 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect5 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect6 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Me.PNL_Header = New GrapeCity.Win.Containers.GcContainer()
        Me.Ctl_MOD_IFO1 = New Common.Ctl_MOD_IFO()
        Me.DSP_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.STT_MSG = New System.Windows.Forms.StatusBar()
        Me.ERR = New System.Windows.Forms.StatusBarPanel()
        Me.MSG = New System.Windows.Forms.StatusBarPanel()
        Me.FNC_KEY = New GrapeCity.Win.Bars.GcClassicFunctionKey()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.DropDownButton9 = New GrapeCity.Win.Editors.DropDownButton()
        Me.DropDownButton8 = New GrapeCity.Win.Editors.DropDownButton()
        Me.LBL_SYUKA_SOKO = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_HIN_NAME = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_COLOR = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_SIZE = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_HINCD = New GrapeCity.Win.Buttons.GcLabel()
        Me.SHT_明細 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_商品別入庫照会1 = New CampalApp.tmp_商品別入庫照会()
        Me.TXT_HINCD = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_COLOR = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SIZE = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.DSP_SYUKA_SOKO_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_SYUKA_SOKO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_HIN_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSP_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.DSP_TITLE.Text = "商品別入庫待ち(引当順入力)"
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
        'DropDownButton9
        '
        Me.DropDownButton9.Name = "DropDownButton9"
        '
        'DropDownButton8
        '
        Me.DropDownButton8.Name = "DropDownButton8"
        '
        'LBL_SYUKA_SOKO
        '
        Me.LBL_SYUKA_SOKO.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SYUKA_SOKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SYUKA_SOKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SYUKA_SOKO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SYUKA_SOKO.Location = New System.Drawing.Point(19, 40)
        Me.LBL_SYUKA_SOKO.Name = "LBL_SYUKA_SOKO"
        Me.LBL_SYUKA_SOKO.ShadowEffect = ShadowEffect2
        Me.LBL_SYUKA_SOKO.Size = New System.Drawing.Size(148, 22)
        Me.LBL_SYUKA_SOKO.TabIndex = 1054
        Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
        Me.LBL_SYUKA_SOKO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SYUKA_SOKO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_HIN_NAME
        '
        Me.LBL_HIN_NAME.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_HIN_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_HIN_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_HIN_NAME.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_HIN_NAME.Location = New System.Drawing.Point(19, 86)
        Me.LBL_HIN_NAME.Name = "LBL_HIN_NAME"
        Me.LBL_HIN_NAME.ShadowEffect = ShadowEffect3
        Me.LBL_HIN_NAME.Size = New System.Drawing.Size(148, 22)
        Me.LBL_HIN_NAME.TabIndex = 1062
        Me.LBL_HIN_NAME.Text = "商品名"
        Me.LBL_HIN_NAME.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_HIN_NAME.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_COLOR
        '
        Me.LBL_COLOR.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_COLOR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_COLOR.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_COLOR.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_COLOR.Location = New System.Drawing.Point(360, 63)
        Me.LBL_COLOR.Name = "LBL_COLOR"
        Me.LBL_COLOR.ShadowEffect = ShadowEffect4
        Me.LBL_COLOR.Size = New System.Drawing.Size(74, 22)
        Me.LBL_COLOR.TabIndex = 1059
        Me.LBL_COLOR.Text = "色"
        Me.LBL_COLOR.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_COLOR.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_SIZE
        '
        Me.LBL_SIZE.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_SIZE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_SIZE.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_SIZE.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_SIZE.Location = New System.Drawing.Point(239, 63)
        Me.LBL_SIZE.Name = "LBL_SIZE"
        Me.LBL_SIZE.ShadowEffect = ShadowEffect5
        Me.LBL_SIZE.Size = New System.Drawing.Size(74, 22)
        Me.LBL_SIZE.TabIndex = 1058
        Me.LBL_SIZE.Text = "サイズ"
        Me.LBL_SIZE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_SIZE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_HINCD
        '
        Me.LBL_HINCD.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_HINCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_HINCD.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_HINCD.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_HINCD.Location = New System.Drawing.Point(19, 63)
        Me.LBL_HINCD.Name = "LBL_HINCD"
        Me.LBL_HINCD.ShadowEffect = ShadowEffect6
        Me.LBL_HINCD.Size = New System.Drawing.Size(148, 22)
        Me.LBL_HINCD.TabIndex = 1057
        Me.LBL_HINCD.Text = "商品CD"
        Me.LBL_HINCD.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_HINCD.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'SHT_明細
        '
        Me.SHT_明細.AllowClipboard = False
        Me.SHT_明細.AllowUserToAddRows = False
        Me.SHT_明細.AllowUserToDeleteRows = False
        Me.SHT_明細.AllowUserToResize = False
        Me.SHT_明細.AllowUserToZoom = False
        Me.SHT_明細.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SHT_明細.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SHT_明細.ClipboardCopyMode = GrapeCity.Win.MultiRow.ClipboardCopyMode.Disable
        Me.SHT_明細.FreezeLeftCellName = "DSP_NO"
        Me.SHT_明細.FreezeLines = New GrapeCity.Win.MultiRow.FreezeLines(New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.None, System.Drawing.Color.Black))
        Me.SHT_明細.HideSelection = True
        Me.SHT_明細.Location = New System.Drawing.Point(12, 111)
        Me.SHT_明細.Name = "SHT_明細"
        Me.SHT_明細.RowCount = 30
        Me.SHT_明細.Size = New System.Drawing.Size(1326, 502)
        Me.SHT_明細.SplitMode = GrapeCity.Win.MultiRow.SplitMode.None
        Me.SHT_明細.TabIndex = 5
        Me.SHT_明細.Template = Me.Tmp_商品別入庫照会1
        Me.SHT_明細.Text = "GcMultiRow1"
        '
        'TXT_HINCD
        '
        Me.TXT_HINCD.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_HINCD.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_HINCD.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_HINCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_HINCD.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_HINCD.ExitOnLastChar = True
        Me.TXT_HINCD.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_HINCD.Format = "9aA"
        Me.TXT_HINCD.HighlightText = True
        Me.TXT_HINCD.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_HINCD.Location = New System.Drawing.Point(168, 63)
        Me.TXT_HINCD.MaxLength = 6
        Me.TXT_HINCD.Name = "TXT_HINCD"
        Me.TXT_HINCD.Padding = New System.Windows.Forms.Padding(3, 1, 1, 1)
        Me.TXT_HINCD.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_HINCD.Size = New System.Drawing.Size(70, 22)
        Me.TXT_HINCD.TabIndex = 1
        Me.TXT_HINCD.Text = "999999"
        '
        'TXT_COLOR
        '
        Me.TXT_COLOR.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_COLOR.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_COLOR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_COLOR.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_COLOR.ExitOnLastChar = True
        Me.TXT_COLOR.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_COLOR.Format = "9aA"
        Me.TXT_COLOR.HighlightText = True
        Me.TXT_COLOR.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_COLOR.Location = New System.Drawing.Point(435, 63)
        Me.TXT_COLOR.MaxLength = 2
        Me.TXT_COLOR.Name = "TXT_COLOR"
        Me.TXT_COLOR.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_COLOR.Size = New System.Drawing.Size(45, 22)
        Me.TXT_COLOR.TabIndex = 3
        Me.TXT_COLOR.Text = "XX"
        '
        'TXT_SIZE
        '
        Me.TXT_SIZE.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_SIZE.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_SIZE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SIZE.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_SIZE.ExitOnLastChar = True
        Me.TXT_SIZE.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SIZE.Format = "9aA"
        Me.TXT_SIZE.HighlightText = True
        Me.TXT_SIZE.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_SIZE.Location = New System.Drawing.Point(314, 63)
        Me.TXT_SIZE.MaxLength = 2
        Me.TXT_SIZE.Name = "TXT_SIZE"
        Me.TXT_SIZE.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SIZE.Size = New System.Drawing.Size(45, 22)
        Me.TXT_SIZE.TabIndex = 2
        Me.TXT_SIZE.Text = "XX"
        '
        'DSP_SYUKA_SOKO_NAME
        '
        Me.DSP_SYUKA_SOKO_NAME.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.DSP_SYUKA_SOKO_NAME.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.DSP_SYUKA_SOKO_NAME.BackColor = System.Drawing.SystemColors.Info
        Me.DSP_SYUKA_SOKO_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DSP_SYUKA_SOKO_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.DSP_SYUKA_SOKO_NAME.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.DSP_SYUKA_SOKO_NAME.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.DSP_SYUKA_SOKO_NAME.Enabled = False
        Me.DSP_SYUKA_SOKO_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_SYUKA_SOKO_NAME.HighlightText = True
        Me.DSP_SYUKA_SOKO_NAME.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.DSP_SYUKA_SOKO_NAME.Location = New System.Drawing.Point(214, 40)
        Me.DSP_SYUKA_SOKO_NAME.MaxLength = 500
        Me.DSP_SYUKA_SOKO_NAME.Name = "DSP_SYUKA_SOKO_NAME"
        Me.DSP_SYUKA_SOKO_NAME.ReadOnly = True
        Me.DSP_SYUKA_SOKO_NAME.ReadOnlyBackColor = System.Drawing.SystemColors.Info
        Me.DSP_SYUKA_SOKO_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.DSP_SYUKA_SOKO_NAME.Size = New System.Drawing.Size(350, 22)
        Me.DSP_SYUKA_SOKO_NAME.TabIndex = 4
        Me.DSP_SYUKA_SOKO_NAME.TabStop = False
        Me.DSP_SYUKA_SOKO_NAME.Text = "----5---10---15---20---25---30---35---40---45---50---55---60"
        '
        'TXT_SYUKA_SOKO
        '
        Me.TXT_SYUKA_SOKO.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_SYUKA_SOKO.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_SYUKA_SOKO.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_SYUKA_SOKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_SYUKA_SOKO.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_SYUKA_SOKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_SYUKA_SOKO.Format = "aA9"
        Me.TXT_SYUKA_SOKO.HighlightText = True
        Me.TXT_SYUKA_SOKO.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_SYUKA_SOKO.Location = New System.Drawing.Point(168, 40)
        Me.TXT_SYUKA_SOKO.MaxLength = 3
        Me.TXT_SYUKA_SOKO.Name = "TXT_SYUKA_SOKO"
        Me.TXT_SYUKA_SOKO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_SYUKA_SOKO.Size = New System.Drawing.Size(45, 22)
        Me.TXT_SYUKA_SOKO.TabIndex = 0
        Me.TXT_SYUKA_SOKO.Text = "999"
        '
        'TXT_HIN_NAME
        '
        Me.TXT_HIN_NAME.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_HIN_NAME.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_HIN_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_HIN_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_HIN_NAME.DisabledBackColor = System.Drawing.SystemColors.Info
        Me.TXT_HIN_NAME.DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.TXT_HIN_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_HIN_NAME.HighlightText = True
        Me.TXT_HIN_NAME.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TXT_HIN_NAME.Location = New System.Drawing.Point(168, 86)
        Me.TXT_HIN_NAME.MaxLength = 60
        Me.TXT_HIN_NAME.Name = "TXT_HIN_NAME"
        Me.TXT_HIN_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_HIN_NAME.Size = New System.Drawing.Size(620, 22)
        Me.TXT_HIN_NAME.TabIndex = 4
        Me.TXT_HIN_NAME.Text = "----5---10---15---20---25---30---35---40---45---50---55---60"
        '
        'frm_CS_SM003_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 667)
        Me.Controls.Add(Me.TXT_HIN_NAME)
        Me.Controls.Add(Me.TXT_HINCD)
        Me.Controls.Add(Me.TXT_COLOR)
        Me.Controls.Add(Me.TXT_SIZE)
        Me.Controls.Add(Me.DSP_SYUKA_SOKO_NAME)
        Me.Controls.Add(Me.TXT_SYUKA_SOKO)
        Me.Controls.Add(Me.SHT_明細)
        Me.Controls.Add(Me.LBL_HIN_NAME)
        Me.Controls.Add(Me.LBL_COLOR)
        Me.Controls.Add(Me.LBL_SIZE)
        Me.Controls.Add(Me.LBL_HINCD)
        Me.Controls.Add(Me.LBL_SYUKA_SOKO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_CS_SM003_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "商品別入庫待ち(引当順入力)"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSP_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PNL_Header As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents Ctl_MOD_IFO1 As Common.Ctl_MOD_IFO
    Friend WithEvents DSP_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents STT_MSG As System.Windows.Forms.StatusBar
    Friend WithEvents ERR As System.Windows.Forms.StatusBarPanel
    Friend WithEvents MSG As System.Windows.Forms.StatusBarPanel
    Friend WithEvents FNC_KEY As GrapeCity.Win.Bars.GcClassicFunctionKey
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton9 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton8 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents LBL_SYUKA_SOKO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_HIN_NAME As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_COLOR As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_SIZE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_HINCD As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents SHT_明細 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents Tmp_商品別入庫照会1 As CampalApp.tmp_商品別入庫照会
    Friend WithEvents TXT_HINCD As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_COLOR As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SIZE As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_SYUKA_SOKO_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_SYUKA_SOKO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_HIN_NAME As GrapeCity.Win.Editors.GcTextBox
End Class
