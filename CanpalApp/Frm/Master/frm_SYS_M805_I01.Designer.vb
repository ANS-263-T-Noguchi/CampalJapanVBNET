<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_SYS_M805_I01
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_SYS_M805_I01))
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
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
        Me.LBL_PRG_NO = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_PRG_ID = New GrapeCity.Win.Buttons.GcLabel()
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.LBL_BIKO = New GrapeCity.Win.Buttons.GcLabel()
        Me.TXT_BIKO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_PRG_NO = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_PRG_ID = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_PRG_NAME = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_PRG_NAME = New GrapeCity.Win.Buttons.GcLabel()
        Me.SHT_明細 = New GrapeCity.Win.MultiRow.GcMultiRow()
        Me.Tmp_権限別利用設定マスタ1 = New CampalApp.tmp_権限別利用設定マスタ()
        Me.PNL_Header.SuspendLayout()
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_PRG_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_PRG_ID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_PRG_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PNL_Header.Size = New System.Drawing.Size(1350, 42)
        Me.PNL_Header.TabIndex = 279
        '
        'Ctl_MOD_IFO1
        '
        Me.Ctl_MOD_IFO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Ctl_MOD_IFO1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Ctl_MOD_IFO1.Location = New System.Drawing.Point(586, 0)
        Me.Ctl_MOD_IFO1.Name = "Ctl_MOD_IFO1"
        Me.Ctl_MOD_IFO1.Size = New System.Drawing.Size(764, 42)
        Me.Ctl_MOD_IFO1.TabIndex = 278
        Me.Ctl_MOD_IFO1.TabStop = False
        '
        'DSP_TITLE
        '
        Me.DSP_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.DSP_TITLE.Dock = System.Windows.Forms.DockStyle.Left
        Me.DSP_TITLE.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.DSP_TITLE.Location = New System.Drawing.Point(0, 0)
        Me.DSP_TITLE.Name = "DSP_TITLE"
        Me.DSP_TITLE.ShadowEffect = ShadowEffect1
        Me.DSP_TITLE.Size = New System.Drawing.Size(462, 42)
        Me.DSP_TITLE.TabIndex = 0
        Me.DSP_TITLE.Text = "プログラムマスタメンテナンス"
        Me.DSP_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.DSP_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'STT_MSG
        '
        Me.STT_MSG.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.STT_MSG.Location = New System.Drawing.Point(0, 712)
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
        Me.FNC_KEY.KeySets.Add("Default", New GrapeCity.Win.Bars.KeySet(New GrapeCity.Win.Bars.KeyItem() {New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 0, False, System.Drawing.Color.Empty, -1, "", "F1"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 1, False, System.Drawing.Color.Empty, -1, "", "F2"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 2, False, System.Drawing.Color.Empty, -1, "", "F3"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 3, False, System.Drawing.Color.Empty, -1, "", "F4"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 4, False, System.Drawing.Color.Empty, -1, "", "F5"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 5, False, System.Drawing.Color.Empty, -1, "", "F6"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 6, False, System.Drawing.Color.Empty, -1, "", "F7"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 7, False, System.Drawing.Color.Empty, -1, "", "F8"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 8, True, System.Drawing.Color.Empty, -1, "F9 実行", "F9"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 9, False, System.Drawing.Color.Empty, -1, "", "F10"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 10, False, System.Drawing.Color.Empty, -1, "", "F11"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 11, True, System.Drawing.Color.Empty, -1, "F12 メニューへ", "F12"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 12, True, System.Drawing.Color.Empty, -1, "Home", "Home"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 13, True, System.Drawing.Color.Empty, -1, "End", "End"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 14, True, System.Drawing.Color.Empty, -1, "Page Up", "Page Up"), New GrapeCity.Win.Bars.KeyItem(System.Drawing.Color.Empty, 15, True, System.Drawing.Color.Empty, -1, "Page Down", "Page Down")}))
        Me.FNC_KEY.StyleSets.Add("XPThemeStyleSet1", New GrapeCity.Win.Bars.XPThemeStyleSet(GrapeCity.Win.Bars.AlignHorizontal.Center, GrapeCity.Win.Bars.AlignVertical.Middle, System.Drawing.SystemColors.Control, New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte)), System.Drawing.SystemColors.ControlText, GrapeCity.Win.Bars.ImagePosition.Left, 2, New GrapeCity.Win.Common.Margins(1, 1, 1, 1), GrapeCity.Win.Common.TextEffect.Flat, False, New GrapeCity.Win.Common.Bevel(System.Drawing.SystemColors.Control, 0, 25, -25), System.Windows.Forms.BorderStyle.Fixed3D))
        Me.FNC_KEY.ActiveKeySet = "Default"
        Me.FNC_KEY.ActiveStyleSet = "XPThemeStyleSet1"
        Me.FNC_KEY.ColumnGroups = "4|4|4"
        Me.FNC_KEY.Location = New System.Drawing.Point(0, 680)
        Me.FNC_KEY.Name = "FNC_KEY"
        Me.FNC_KEY.Size = New System.Drawing.Size(1350, 32)
        Me.FNC_KEY.TabIndex = 6
        Me.FNC_KEY.TabStop = False
        '
        'Ctl_USR_IFO
        '
        Me.Ctl_USR_IFO.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Ctl_USR_IFO.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Ctl_USR_IFO.Location = New System.Drawing.Point(0, 653)
        Me.Ctl_USR_IFO.Name = "Ctl_USR_IFO"
        Me.Ctl_USR_IFO.Size = New System.Drawing.Size(1350, 27)
        Me.Ctl_USR_IFO.TabIndex = 5
        Me.Ctl_USR_IFO.TabStop = False
        '
        'LBL_PRG_NO
        '
        Me.LBL_PRG_NO.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_PRG_NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_PRG_NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_PRG_NO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_PRG_NO.Location = New System.Drawing.Point(19, 58)
        Me.LBL_PRG_NO.Name = "LBL_PRG_NO"
        Me.LBL_PRG_NO.ShadowEffect = ShadowEffect2
        Me.LBL_PRG_NO.Size = New System.Drawing.Size(148, 22)
        Me.LBL_PRG_NO.TabIndex = 358
        Me.LBL_PRG_NO.Text = "プログラムNO"
        Me.LBL_PRG_NO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_PRG_NO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_PRG_ID
        '
        Me.LBL_PRG_ID.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_PRG_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_PRG_ID.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_PRG_ID.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_PRG_ID.Location = New System.Drawing.Point(19, 89)
        Me.LBL_PRG_ID.Name = "LBL_PRG_ID"
        Me.LBL_PRG_ID.ShadowEffect = ShadowEffect3
        Me.LBL_PRG_ID.Size = New System.Drawing.Size(148, 22)
        Me.LBL_PRG_ID.TabIndex = 362
        Me.LBL_PRG_ID.Text = "プログラムID"
        Me.LBL_PRG_ID.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_PRG_ID.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'LBL_BIKO
        '
        Me.LBL_BIKO.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_BIKO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_BIKO.Location = New System.Drawing.Point(19, 138)
        Me.LBL_BIKO.Name = "LBL_BIKO"
        Me.LBL_BIKO.ShadowEffect = ShadowEffect4
        Me.LBL_BIKO.Size = New System.Drawing.Size(148, 22)
        Me.LBL_BIKO.TabIndex = 834
        Me.LBL_BIKO.Text = "備考"
        Me.LBL_BIKO.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_BIKO.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
        '
        'TXT_BIKO
        '
        Me.TXT_BIKO.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_BIKO.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_BIKO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_BIKO.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_BIKO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_BIKO.HighlightText = True
        Me.TXT_BIKO.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.TXT_BIKO.Location = New System.Drawing.Point(168, 135)
        Me.TXT_BIKO.MaxLength = 100
        Me.TXT_BIKO.Name = "TXT_BIKO"
        Me.TXT_BIKO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_BIKO.Size = New System.Drawing.Size(156, 22)
        Me.TXT_BIKO.TabIndex = 3
        '
        'TXT_PRG_NO
        '
        Me.TXT_PRG_NO.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_PRG_NO.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_PRG_NO.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_PRG_NO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_PRG_NO.ContentAlignment = System.Drawing.ContentAlignment.MiddleRight
        Me.TXT_PRG_NO.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_PRG_NO.Format = "99999"
        Me.TXT_PRG_NO.HighlightText = True
        Me.TXT_PRG_NO.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_PRG_NO.Location = New System.Drawing.Point(168, 58)
        Me.TXT_PRG_NO.MaxLength = 5
        Me.TXT_PRG_NO.Name = "TXT_PRG_NO"
        Me.TXT_PRG_NO.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_PRG_NO.Size = New System.Drawing.Size(62, 22)
        Me.TXT_PRG_NO.TabIndex = 0
        Me.TXT_PRG_NO.Text = "99999"
        '
        'TXT_PRG_ID
        '
        Me.TXT_PRG_ID.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_PRG_ID.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_PRG_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_PRG_ID.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_PRG_ID.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_PRG_ID.Format = "Aa9_-"
        Me.TXT_PRG_ID.HighlightText = True
        Me.TXT_PRG_ID.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.TXT_PRG_ID.Location = New System.Drawing.Point(168, 89)
        Me.TXT_PRG_ID.MaxLength = 50
        Me.TXT_PRG_ID.Name = "TXT_PRG_ID"
        Me.TXT_PRG_ID.Padding = New System.Windows.Forms.Padding(3, 1, 1, 1)
        Me.TXT_PRG_ID.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_PRG_ID.Size = New System.Drawing.Size(62, 22)
        Me.TXT_PRG_ID.TabIndex = 1
        Me.TXT_PRG_ID.Text = "----5---10---15---20---25---30---35---40---45---50"
        '
        'TXT_PRG_NAME
        '
        Me.TXT_PRG_NAME.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_PRG_NAME.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_PRG_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_PRG_NAME.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_PRG_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TXT_PRG_NAME.HighlightText = True
        Me.TXT_PRG_NAME.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.TXT_PRG_NAME.Location = New System.Drawing.Point(168, 112)
        Me.TXT_PRG_NAME.MaxLength = 50
        Me.TXT_PRG_NAME.Name = "TXT_PRG_NAME"
        Me.TXT_PRG_NAME.Padding = New System.Windows.Forms.Padding(3, 1, 1, 1)
        Me.TXT_PRG_NAME.SingleBorderColor = System.Drawing.SystemColors.ActiveCaption
        Me.TXT_PRG_NAME.Size = New System.Drawing.Size(62, 22)
        Me.TXT_PRG_NAME.TabIndex = 2
        Me.TXT_PRG_NAME.Text = "----5---10---15---20---25---30---35---40---45---50"
        '
        'LBL_PRG_NAME
        '
        Me.LBL_PRG_NAME.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
        Me.LBL_PRG_NAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_PRG_NAME.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_PRG_NAME.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LBL_PRG_NAME.Location = New System.Drawing.Point(19, 112)
        Me.LBL_PRG_NAME.Name = "LBL_PRG_NAME"
        Me.LBL_PRG_NAME.ShadowEffect = ShadowEffect5
        Me.LBL_PRG_NAME.Size = New System.Drawing.Size(148, 22)
        Me.LBL_PRG_NAME.TabIndex = 836
        Me.LBL_PRG_NAME.Text = "プログラム名"
        Me.LBL_PRG_NAME.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
        Me.LBL_PRG_NAME.TextVAlign = GrapeCity.Win.Common.TextVAlign.Bottom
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
        Me.SHT_明細.FreezeLeftCellName = "DSP_NO"
        Me.SHT_明細.HideSelection = True
        Me.SHT_明細.Location = New System.Drawing.Point(19, 163)
        Me.SHT_明細.Name = "SHT_明細"
        Me.SHT_明細.RowCount = 10
        Me.SHT_明細.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.SHT_明細.Size = New System.Drawing.Size(1312, 484)
        Me.SHT_明細.SplitMode = GrapeCity.Win.MultiRow.SplitMode.None
        Me.SHT_明細.TabIndex = 1071
        Me.SHT_明細.Template = Me.Tmp_権限別利用設定マスタ1
        Me.SHT_明細.Text = "GcMultiRow1"
        '
        'frm_SYS_M805_I01
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 730)
        Me.Controls.Add(Me.SHT_明細)
        Me.Controls.Add(Me.TXT_PRG_NAME)
        Me.Controls.Add(Me.LBL_PRG_NAME)
        Me.Controls.Add(Me.TXT_PRG_ID)
        Me.Controls.Add(Me.TXT_PRG_NO)
        Me.Controls.Add(Me.TXT_BIKO)
        Me.Controls.Add(Me.LBL_BIKO)
        Me.Controls.Add(Me.LBL_PRG_ID)
        Me.Controls.Add(Me.LBL_PRG_NO)
        Me.Controls.Add(Me.Ctl_USR_IFO)
        Me.Controls.Add(Me.FNC_KEY)
        Me.Controls.Add(Me.STT_MSG)
        Me.Controls.Add(Me.PNL_Header)
        Me.KeyPreview = True
        Me.Name = "frm_SYS_M805_I01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "プログラムマスタメンテナンス"
        Me.PNL_Header.ResumeLayout(False)
        CType(Me.ERR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_BIKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_PRG_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_PRG_ID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_PRG_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SHT_明細, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents LBL_PRG_NO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents LBL_PRG_ID As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_BIKO As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_BIKO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_PRG_NO As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_PRG_ID As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_PRG_NAME As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents LBL_PRG_NAME As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents SHT_明細 As GrapeCity.Win.MultiRow.GcMultiRow
    Friend WithEvents Tmp_権限別利用設定マスタ1 As CampalApp.tmp_権限別利用設定マスタ
End Class
