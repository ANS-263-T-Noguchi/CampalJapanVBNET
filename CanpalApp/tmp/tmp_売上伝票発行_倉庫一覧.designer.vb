<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<Global.System.ComponentModel.ToolboxItem(True)> _
Partial Class tmp_売上伝票発行_倉庫一覧
    Inherits GrapeCity.Win.MultiRow.Template

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'MultiRow テンプレート デザイナで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは MultiRow テンプレート デザイナで必要です。
    'MultiRow テンプレート デザイナを使用して変更できます。 
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
		Dim CellStyle4 As GrapeCity.Win.MultiRow.CellStyle = New GrapeCity.Win.MultiRow.CellStyle()
		Dim Border4 As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
		Dim CellStyle5 As GrapeCity.Win.MultiRow.CellStyle = New GrapeCity.Win.MultiRow.CellStyle()
		Dim Border5 As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
		Dim CellStyle1 As GrapeCity.Win.MultiRow.CellStyle = New GrapeCity.Win.MultiRow.CellStyle()
		Dim Border1 As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
		Dim CellStyle2 As GrapeCity.Win.MultiRow.CellStyle = New GrapeCity.Win.MultiRow.CellStyle()
		Dim Border2 As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
		Dim CellStyle3 As GrapeCity.Win.MultiRow.CellStyle = New GrapeCity.Win.MultiRow.CellStyle()
		Dim Border3 As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
		Me.ColumnHeaderSection1 = New GrapeCity.Win.MultiRow.ColumnHeaderSection()
		Me.LBL_SYUKA_SOKO = New GrapeCity.Win.MultiRow.ColumnHeaderCell()
		Me.LBL_SELECT = New GrapeCity.Win.MultiRow.CheckBoxCell()
		Me.DSP_SYUKA_SOKO_NAME = New GrapeCity.Win.MultiRow.InputMan.GcTextBoxCell(False)
		Me.DSP_SYUKA_SOKO = New GrapeCity.Win.MultiRow.InputMan.GcTextBoxCell(False)
		Me.CHB_SELECT = New GrapeCity.Win.MultiRow.CheckBoxCell()
		'
		'Row
		'
		Me.Row.Cells.Add(Me.DSP_SYUKA_SOKO_NAME)
		Me.Row.Cells.Add(Me.DSP_SYUKA_SOKO)
		Me.Row.Cells.Add(Me.CHB_SELECT)
		Me.Row.Height = 21
		Me.Row.Width = 225
		'
		'ColumnHeaderSection1
		'
		Me.ColumnHeaderSection1.Cells.Add(Me.LBL_SYUKA_SOKO)
		Me.ColumnHeaderSection1.Cells.Add(Me.LBL_SELECT)
		Me.ColumnHeaderSection1.Height = 21
		Me.ColumnHeaderSection1.Name = "ColumnHeaderSection1"
		Me.ColumnHeaderSection1.Width = 225
		'
		'LBL_SYUKA_SOKO
		'
		Me.LBL_SYUKA_SOKO.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.LBL_SYUKA_SOKO.Location = New System.Drawing.Point(26, 0)
		Me.LBL_SYUKA_SOKO.Name = "LBL_SYUKA_SOKO"
		Me.LBL_SYUKA_SOKO.Size = New System.Drawing.Size(199, 21)
		CellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
		Border4.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		Border4.Right = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		CellStyle4.Border = Border4
		CellStyle4.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		CellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
		CellStyle4.TextAlign = GrapeCity.Win.MultiRow.MultiRowContentAlignment.MiddleLeft
		Me.LBL_SYUKA_SOKO.Style = CellStyle4
		Me.LBL_SYUKA_SOKO.TabIndex = 21
		Me.LBL_SYUKA_SOKO.Value = "出荷場所"
		'
		'LBL_SELECT
		'
		Me.LBL_SELECT.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.LBL_SELECT.Location = New System.Drawing.Point(0, 0)
		Me.LBL_SELECT.Name = "LBL_SELECT"
		Me.LBL_SELECT.Size = New System.Drawing.Size(26, 21)
		CellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(202, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(191, Byte), Integer))
		Border5.Outline = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		CellStyle5.Border = Border5
		CellStyle5.ImeMode = System.Windows.Forms.ImeMode.Off
		Me.LBL_SELECT.Style = CellStyle5
		Me.LBL_SELECT.TabIndex = 27
		'
		'DSP_SYUKA_SOKO_NAME
		'
		Me.DSP_SYUKA_SOKO_NAME.AutoComplete.CandidateListItemFont = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.DSP_SYUKA_SOKO_NAME.AutoComplete.HighlightStyle.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.DSP_SYUKA_SOKO_NAME.Ellipsis = GrapeCity.Win.Editors.EllipsisMode.EllipsisEnd
		Me.DSP_SYUKA_SOKO_NAME.Enabled = False
		Me.DSP_SYUKA_SOKO_NAME.HighlightText = True
		Me.DSP_SYUKA_SOKO_NAME.Location = New System.Drawing.Point(56, 0)
		Me.DSP_SYUKA_SOKO_NAME.Name = "DSP_SYUKA_SOKO_NAME"
		Me.DSP_SYUKA_SOKO_NAME.ReadOnly = True
		Me.DSP_SYUKA_SOKO_NAME.Size = New System.Drawing.Size(169, 21)
		CellStyle1.BackColor = System.Drawing.SystemColors.Info
		Border1.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		Border1.Right = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		CellStyle1.Border = Border1
		CellStyle1.DisabledBackColor = System.Drawing.SystemColors.Info
		CellStyle1.DisabledForeColor = System.Drawing.SystemColors.WindowText
		CellStyle1.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		CellStyle1.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
		Me.DSP_SYUKA_SOKO_NAME.Style = CellStyle1
		Me.DSP_SYUKA_SOKO_NAME.TabIndex = 24
		Me.DSP_SYUKA_SOKO_NAME.TabStop = False
		Me.DSP_SYUKA_SOKO_NAME.Value = "--------10--------20"
		'
		'DSP_SYUKA_SOKO
		'
		Me.DSP_SYUKA_SOKO.AutoComplete.CandidateListItemFont = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.DSP_SYUKA_SOKO.AutoComplete.HighlightStyle.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.DSP_SYUKA_SOKO.Enabled = False
		Me.DSP_SYUKA_SOKO.HighlightText = True
		Me.DSP_SYUKA_SOKO.Location = New System.Drawing.Point(26, 0)
		Me.DSP_SYUKA_SOKO.Name = "DSP_SYUKA_SOKO"
		Me.DSP_SYUKA_SOKO.ReadOnly = True
		Me.DSP_SYUKA_SOKO.Size = New System.Drawing.Size(30, 21)
		CellStyle2.BackColor = System.Drawing.SystemColors.Info
		Border2.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		Border2.Right = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Dotted, System.Drawing.Color.Black)
		CellStyle2.Border = Border2
		CellStyle2.DisabledBackColor = System.Drawing.SystemColors.Info
		CellStyle2.DisabledForeColor = System.Drawing.SystemColors.WindowText
		CellStyle2.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		CellStyle2.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
		CellStyle2.TextAlign = GrapeCity.Win.MultiRow.MultiRowContentAlignment.MiddleRight
		Me.DSP_SYUKA_SOKO.Style = CellStyle2
		Me.DSP_SYUKA_SOKO.TabIndex = 50
		Me.DSP_SYUKA_SOKO.TabStop = False
		Me.DSP_SYUKA_SOKO.Value = "999"
		'
		'CHB_SELECT
		'
		Me.CHB_SELECT.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CHB_SELECT.Location = New System.Drawing.Point(0, 0)
		Me.CHB_SELECT.Name = "CHB_SELECT"
		Me.CHB_SELECT.Size = New System.Drawing.Size(26, 21)
		Border3.Outline = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
		CellStyle3.Border = Border3
		CellStyle3.ImeMode = System.Windows.Forms.ImeMode.Off
		Me.CHB_SELECT.Style = CellStyle3
		Me.CHB_SELECT.TabIndex = 56
		'
		'tmp_売上伝票発行_倉庫一覧
		'
		Me.ColumnHeaders.AddRange(New GrapeCity.Win.MultiRow.ColumnHeaderSection() {Me.ColumnHeaderSection1})
		Me.Height = 42
		Me.Width = 225

End Sub
	Friend WithEvents DSP_SYUKA_SOKO_NAME As GrapeCity.Win.MultiRow.InputMan.GcTextBoxCell
	Friend WithEvents DSP_SYUKA_SOKO As GrapeCity.Win.MultiRow.InputMan.GcTextBoxCell
	Friend WithEvents CHB_SELECT As GrapeCity.Win.MultiRow.CheckBoxCell
	Friend WithEvents ColumnHeaderSection1 As GrapeCity.Win.MultiRow.ColumnHeaderSection
	Friend WithEvents LBL_SYUKA_SOKO As GrapeCity.Win.MultiRow.ColumnHeaderCell
	Friend WithEvents LBL_SELECT As GrapeCity.Win.MultiRow.CheckBoxCell
    



End Class
