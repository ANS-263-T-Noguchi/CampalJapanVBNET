<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CC_UJ003_R01
	Inherits GrapeCity.ActiveReports.SectionReport

	'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
	Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
		If disposing Then
		End If
		MyBase.Dispose(disposing)
	End Sub

	'メモ: 以下のプロシージャは ActiveReports デザイナーで必要です。
	'ActiveReports デザイナーを使用して変更できます。  
	'コード エディターを使って変更しないでください。
	Private WithEvents PageHeader As GrapeCity.ActiveReports.SectionReportModel.PageHeader
	Private WithEvents Detail As GrapeCity.ActiveReports.SectionReportModel.Detail
	Private WithEvents PageFooter As GrapeCity.ActiveReports.SectionReportModel.PageFooter
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rpt_CC_UJ003_R01))
		Me.TXT_page_title = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.LBL_sign11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.LBL_sign14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TXT_total_page = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.LBL_sign13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TXT_output_date = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_page_number = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_prg = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label5 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TXT_outputUser = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.GH2_TXT_得意先名 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_得意先名 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.GH3_TXT_データ区分名 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_商品分類CD名 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度全期計_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度12_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度11_売上金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度10_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度09_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度08_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度07_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度06_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度05_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度04_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度03_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度02_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_月度01_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Line_DTL_B1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line_DTL_T1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.DTL_Line_K1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.DTL_Line_K2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Label73 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label59 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TextBox50 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox18 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox19 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox20 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox21 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox22 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox23 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox24 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox25 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox26 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox27 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox28 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox29 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox30 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line6 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.CrossSectionLine1 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.TXT_データ区分 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label8 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Line4 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.CrossSectionLine15 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine14 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine13 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine12 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine11 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine10 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine9 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine8 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine7 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine6 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine5 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine4 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine3 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.CrossSectionLine2 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.Label1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.CrossSectionLine17 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.TXT_月度下期計_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.CrossSectionLine16 = New GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine()
		Me.TXT_月度上期計_金額 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.GH3_TXT_データ区分 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Line1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.GH2_TXT_データ区分 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.GF3_LIN1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.GF3_TXT_データ区分 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
		Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
		Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
		Me.ReportHeader1 = New GrapeCity.ActiveReports.SectionReportModel.ReportHeader()
		Me.ReportFooter1 = New GrapeCity.ActiveReports.SectionReportModel.ReportFooter()
		Me.GH2 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF2 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.GH1 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF1 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.GH3 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF3 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.TextBox1 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GH2_TXT_得意先名, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_得意先名, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GH3_TXT_データ区分名, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_商品分類CD名, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度全期計_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度12_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度11_売上金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度10_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度09_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度08_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度07_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度06_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度05_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度04_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度03_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度02_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度01_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label73, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label59, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox50, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox18, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox20, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox23, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox24, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox25, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox26, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox27, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox28, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_データ区分, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度下期計_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_月度上期計_金額, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GH3_TXT_データ区分, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GH2_TXT_データ区分, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.GF3_TXT_データ区分, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
		'
		'TXT_page_title
		'
		resources.ApplyResources(Me.TXT_page_title, "TXT_page_title")
		Me.TXT_page_title.Name = "TXT_page_title"
		'
		'LBL_sign11
		'
		resources.ApplyResources(Me.LBL_sign11, "LBL_sign11")
		Me.LBL_sign11.Name = "LBL_sign11"
		'
		'LBL_sign14
		'
		resources.ApplyResources(Me.LBL_sign14, "LBL_sign14")
		Me.LBL_sign14.Name = "LBL_sign14"
		'
		'TXT_total_page
		'
		resources.ApplyResources(Me.TXT_total_page, "TXT_total_page")
		Me.TXT_total_page.Name = "TXT_total_page"
		Me.TXT_total_page.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
		'
		'LBL_sign13
		'
		resources.ApplyResources(Me.LBL_sign13, "LBL_sign13")
		Me.LBL_sign13.Name = "LBL_sign13"
		'
		'TXT_output_date
		'
		resources.ApplyResources(Me.TXT_output_date, "TXT_output_date")
		Me.TXT_output_date.Name = "TXT_output_date"
		'
		'TXT_page_number
		'
		resources.ApplyResources(Me.TXT_page_number, "TXT_page_number")
		Me.TXT_page_number.Name = "TXT_page_number"
		Me.TXT_page_number.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.All
		Me.TXT_page_number.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
		'
		'TXT_prg
		'
		resources.ApplyResources(Me.TXT_prg, "TXT_prg")
		Me.TXT_prg.Name = "TXT_prg"
		'
		'Label5
		'
		resources.ApplyResources(Me.Label5, "Label5")
		Me.Label5.Name = "Label5"
		'
		'TXT_outputUser
		'
		resources.ApplyResources(Me.TXT_outputUser, "TXT_outputUser")
		Me.TXT_outputUser.Name = "TXT_outputUser"
		'
		'GH2_TXT_得意先名
		'
		Me.GH2_TXT_得意先名.CanGrow = False
		Me.GH2_TXT_得意先名.DataField = "集計CD名"
		resources.ApplyResources(Me.GH2_TXT_得意先名, "GH2_TXT_得意先名")
		Me.GH2_TXT_得意先名.MultiLine = False
		Me.GH2_TXT_得意先名.Name = "GH2_TXT_得意先名"
		Me.GH2_TXT_得意先名.ShrinkToFit = True
		'
		'TXT_得意先名
		'
		Me.TXT_得意先名.CanGrow = False
		Me.TXT_得意先名.DataField = "集計CD名"
		resources.ApplyResources(Me.TXT_得意先名, "TXT_得意先名")
		Me.TXT_得意先名.Name = "TXT_得意先名"
		Me.TXT_得意先名.Visible = False
		'
		'GH3_TXT_データ区分名
		'
		Me.GH3_TXT_データ区分名.CanGrow = False
		Me.GH3_TXT_データ区分名.DataField = "データ区分名"
		resources.ApplyResources(Me.GH3_TXT_データ区分名, "GH3_TXT_データ区分名")
		Me.GH3_TXT_データ区分名.MultiLine = False
		Me.GH3_TXT_データ区分名.Name = "GH3_TXT_データ区分名"
		Me.GH3_TXT_データ区分名.ShrinkToFit = True
		'
		'TXT_商品分類CD名
		'
		Me.TXT_商品分類CD名.CanGrow = False
		Me.TXT_商品分類CD名.DataField = "商品分類CD名"
		resources.ApplyResources(Me.TXT_商品分類CD名, "TXT_商品分類CD名")
		Me.TXT_商品分類CD名.MultiLine = False
		Me.TXT_商品分類CD名.Name = "TXT_商品分類CD名"
		Me.TXT_商品分類CD名.ShrinkToFit = True
		'
		'TXT_月度全期計_金額
		'
		Me.TXT_月度全期計_金額.CanGrow = False
		Me.TXT_月度全期計_金額.DataField = "月度全期計_金額"
		resources.ApplyResources(Me.TXT_月度全期計_金額, "TXT_月度全期計_金額")
		Me.TXT_月度全期計_金額.Name = "TXT_月度全期計_金額"
		'
		'TXT_月度12_金額
		'
		Me.TXT_月度12_金額.CanGrow = False
		Me.TXT_月度12_金額.DataField = "月度12_金額"
		resources.ApplyResources(Me.TXT_月度12_金額, "TXT_月度12_金額")
		Me.TXT_月度12_金額.Name = "TXT_月度12_金額"
		'
		'TXT_月度11_売上金額
		'
		Me.TXT_月度11_売上金額.CanGrow = False
		Me.TXT_月度11_売上金額.DataField = "月度11_金額"
		resources.ApplyResources(Me.TXT_月度11_売上金額, "TXT_月度11_売上金額")
		Me.TXT_月度11_売上金額.Name = "TXT_月度11_売上金額"
		'
		'TXT_月度10_金額
		'
		Me.TXT_月度10_金額.CanGrow = False
		Me.TXT_月度10_金額.DataField = "月度10_金額"
		resources.ApplyResources(Me.TXT_月度10_金額, "TXT_月度10_金額")
		Me.TXT_月度10_金額.Name = "TXT_月度10_金額"
		'
		'TXT_月度09_金額
		'
		Me.TXT_月度09_金額.CanGrow = False
		Me.TXT_月度09_金額.DataField = "月度09_金額"
		resources.ApplyResources(Me.TXT_月度09_金額, "TXT_月度09_金額")
		Me.TXT_月度09_金額.Name = "TXT_月度09_金額"
		'
		'TXT_月度08_金額
		'
		Me.TXT_月度08_金額.CanGrow = False
		Me.TXT_月度08_金額.DataField = "月度08_金額"
		resources.ApplyResources(Me.TXT_月度08_金額, "TXT_月度08_金額")
		Me.TXT_月度08_金額.Name = "TXT_月度08_金額"
		'
		'TXT_月度07_金額
		'
		Me.TXT_月度07_金額.CanGrow = False
		Me.TXT_月度07_金額.DataField = "月度07_金額"
		resources.ApplyResources(Me.TXT_月度07_金額, "TXT_月度07_金額")
		Me.TXT_月度07_金額.Name = "TXT_月度07_金額"
		'
		'TXT_月度06_金額
		'
		Me.TXT_月度06_金額.CanGrow = False
		Me.TXT_月度06_金額.DataField = "月度06_金額"
		resources.ApplyResources(Me.TXT_月度06_金額, "TXT_月度06_金額")
		Me.TXT_月度06_金額.Name = "TXT_月度06_金額"
		'
		'TXT_月度05_金額
		'
		Me.TXT_月度05_金額.CanGrow = False
		Me.TXT_月度05_金額.DataField = "月度05_金額"
		resources.ApplyResources(Me.TXT_月度05_金額, "TXT_月度05_金額")
		Me.TXT_月度05_金額.Name = "TXT_月度05_金額"
		'
		'TXT_月度04_金額
		'
		Me.TXT_月度04_金額.CanGrow = False
		Me.TXT_月度04_金額.DataField = "月度04_金額"
		resources.ApplyResources(Me.TXT_月度04_金額, "TXT_月度04_金額")
		Me.TXT_月度04_金額.Name = "TXT_月度04_金額"
		'
		'TXT_月度03_金額
		'
		Me.TXT_月度03_金額.CanGrow = False
		Me.TXT_月度03_金額.DataField = "月度03_金額"
		resources.ApplyResources(Me.TXT_月度03_金額, "TXT_月度03_金額")
		Me.TXT_月度03_金額.Name = "TXT_月度03_金額"
		'
		'TXT_月度02_金額
		'
		Me.TXT_月度02_金額.CanGrow = False
		Me.TXT_月度02_金額.DataField = "月度02_金額"
		resources.ApplyResources(Me.TXT_月度02_金額, "TXT_月度02_金額")
		Me.TXT_月度02_金額.Name = "TXT_月度02_金額"
		'
		'TXT_月度01_金額
		'
		Me.TXT_月度01_金額.CanGrow = False
		Me.TXT_月度01_金額.DataField = "月度01_金額"
		resources.ApplyResources(Me.TXT_月度01_金額, "TXT_月度01_金額")
		Me.TXT_月度01_金額.Name = "TXT_月度01_金額"
		'
		'Line_DTL_B1
		'
		resources.ApplyResources(Me.Line_DTL_B1, "Line_DTL_B1")
		Me.Line_DTL_B1.LineWeight = 1.0!
		Me.Line_DTL_B1.Name = "Line_DTL_B1"
		Me.Line_DTL_B1.X1 = 0.0!
		Me.Line_DTL_B1.X2 = 11.02362!
		Me.Line_DTL_B1.Y1 = 0.1574803!
		Me.Line_DTL_B1.Y2 = 0.1574803!
		'
		'Line_DTL_T1
		'
		resources.ApplyResources(Me.Line_DTL_T1, "Line_DTL_T1")
		Me.Line_DTL_T1.LineWeight = 1.0!
		Me.Line_DTL_T1.Name = "Line_DTL_T1"
		Me.Line_DTL_T1.Visible = False
		Me.Line_DTL_T1.X1 = 0.0!
		Me.Line_DTL_T1.X2 = 11.02362!
		Me.Line_DTL_T1.Y1 = 0.0!
		Me.Line_DTL_T1.Y2 = 0.0!
		'
		'DTL_Line_K1
		'
		Me.DTL_Line_K1.AnchorBottom = True
		resources.ApplyResources(Me.DTL_Line_K1, "DTL_Line_K1")
		Me.DTL_Line_K1.LineWeight = 1.0!
		Me.DTL_Line_K1.Name = "DTL_Line_K1"
		Me.DTL_Line_K1.X1 = 1.653543!
		Me.DTL_Line_K1.X2 = 1.653543!
		Me.DTL_Line_K1.Y1 = 0.00000002980232!
		Me.DTL_Line_K1.Y2 = 0.1574804!
		'
		'DTL_Line_K2
		'
		Me.DTL_Line_K2.AnchorBottom = True
		resources.ApplyResources(Me.DTL_Line_K2, "DTL_Line_K2")
		Me.DTL_Line_K2.LineWeight = 1.0!
		Me.DTL_Line_K2.Name = "DTL_Line_K2"
		Me.DTL_Line_K2.X1 = 2.047244!
		Me.DTL_Line_K2.X2 = 2.047244!
		Me.DTL_Line_K2.Y1 = 0.00000002980232!
		Me.DTL_Line_K2.Y2 = 0.1574804!
		'
		'Label73
		'
		resources.ApplyResources(Me.Label73, "Label73")
		Me.Label73.Name = "Label73"
		Me.Label73.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		'
		'Label59
		'
		resources.ApplyResources(Me.Label59, "Label59")
		Me.Label59.MultiLine = False
		Me.Label59.Name = "Label59"
		Me.Label59.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label59.ShrinkToFit = True
		'
		'TextBox50
		'
		Me.TextBox50.CanGrow = False
		Me.TextBox50.DataField = "売上基準日"
		resources.ApplyResources(Me.TextBox50, "TextBox50")
		Me.TextBox50.MultiLine = False
		Me.TextBox50.Name = "TextBox50"
		Me.TextBox50.ShrinkToFit = True
		'
		'TextBox18
		'
		Me.TextBox18.CanGrow = False
		Me.TextBox18.DataField = "月度12_年月"
		resources.ApplyResources(Me.TextBox18, "TextBox18")
		Me.TextBox18.Name = "TextBox18"
		'
		'TextBox19
		'
		Me.TextBox19.CanGrow = False
		Me.TextBox19.DataField = "月度11_年月"
		resources.ApplyResources(Me.TextBox19, "TextBox19")
		Me.TextBox19.Name = "TextBox19"
		'
		'TextBox20
		'
		Me.TextBox20.CanGrow = False
		Me.TextBox20.DataField = "月度10_年月"
		resources.ApplyResources(Me.TextBox20, "TextBox20")
		Me.TextBox20.Name = "TextBox20"
		'
		'TextBox21
		'
		Me.TextBox21.CanGrow = False
		Me.TextBox21.DataField = "月度09_年月"
		resources.ApplyResources(Me.TextBox21, "TextBox21")
		Me.TextBox21.Name = "TextBox21"
		'
		'TextBox22
		'
		Me.TextBox22.CanGrow = False
		Me.TextBox22.DataField = "月度08_年月"
		resources.ApplyResources(Me.TextBox22, "TextBox22")
		Me.TextBox22.Name = "TextBox22"
		'
		'TextBox23
		'
		Me.TextBox23.CanGrow = False
		Me.TextBox23.DataField = "月度07_年月"
		resources.ApplyResources(Me.TextBox23, "TextBox23")
		Me.TextBox23.Name = "TextBox23"
		'
		'TextBox24
		'
		Me.TextBox24.CanGrow = False
		Me.TextBox24.DataField = "月度06_年月"
		resources.ApplyResources(Me.TextBox24, "TextBox24")
		Me.TextBox24.Name = "TextBox24"
		'
		'TextBox25
		'
		Me.TextBox25.CanGrow = False
		Me.TextBox25.DataField = "月度05_年月"
		resources.ApplyResources(Me.TextBox25, "TextBox25")
		Me.TextBox25.Name = "TextBox25"
		'
		'TextBox26
		'
		Me.TextBox26.CanGrow = False
		Me.TextBox26.DataField = "月度04_年月"
		resources.ApplyResources(Me.TextBox26, "TextBox26")
		Me.TextBox26.Name = "TextBox26"
		'
		'TextBox27
		'
		Me.TextBox27.CanGrow = False
		Me.TextBox27.DataField = "月度03_年月"
		resources.ApplyResources(Me.TextBox27, "TextBox27")
		Me.TextBox27.Name = "TextBox27"
		'
		'TextBox28
		'
		Me.TextBox28.CanGrow = False
		Me.TextBox28.DataField = "月度02_年月"
		resources.ApplyResources(Me.TextBox28, "TextBox28")
		Me.TextBox28.Name = "TextBox28"
		'
		'TextBox29
		'
		Me.TextBox29.CanGrow = False
		Me.TextBox29.DataField = "月度01_年月"
		resources.ApplyResources(Me.TextBox29, "TextBox29")
		Me.TextBox29.Name = "TextBox29"
		'
		'TextBox30
		'
		Me.TextBox30.CanGrow = False
		Me.TextBox30.DataField = "月度01_年月"
		resources.ApplyResources(Me.TextBox30, "TextBox30")
		Me.TextBox30.Name = "TextBox30"
		'
		'Line5
		'
		resources.ApplyResources(Me.Line5, "Line5")
		Me.Line5.LineWeight = 1.0!
		Me.Line5.Name = "Line5"
		Me.Line5.X1 = 0.0!
		Me.Line5.X2 = 11.02362!
		Me.Line5.Y1 = 0.1968504!
		Me.Line5.Y2 = 0.1968504!
		'
		'Line6
		'
		resources.ApplyResources(Me.Line6, "Line6")
		Me.Line6.LineWeight = 1.0!
		Me.Line6.Name = "Line6"
		Me.Line6.X1 = 0.0!
		Me.Line6.X2 = 11.02362!
		Me.Line6.Y1 = 0.3937008!
		Me.Line6.Y2 = 0.3937008!
		'
		'CrossSectionLine1
		'
		Me.CrossSectionLine1.Bottom = 1.732283!
		resources.ApplyResources(Me.CrossSectionLine1, "CrossSectionLine1")
		Me.CrossSectionLine1.LineWeight = 1.0!
		Me.CrossSectionLine1.Name = "CrossSectionLine1"
		'
		'TXT_データ区分
		'
		Me.TXT_データ区分.CanGrow = False
		Me.TXT_データ区分.DataField = "データ区分"
		resources.ApplyResources(Me.TXT_データ区分, "TXT_データ区分")
		Me.TXT_データ区分.Name = "TXT_データ区分"
		Me.TXT_データ区分.Visible = False
		'
		'Label8
		'
		resources.ApplyResources(Me.Label8, "Label8")
		Me.Label8.Name = "Label8"
		Me.Label8.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		'
		'Line4
		'
		resources.ApplyResources(Me.Line4, "Line4")
		Me.Line4.LineWeight = 1.0!
		Me.Line4.Name = "Line4"
		Me.Line4.X1 = 0.0!
		Me.Line4.X2 = 11.02362!
		Me.Line4.Y1 = 0.0!
		Me.Line4.Y2 = 0.0!
		'
		'CrossSectionLine15
		'
		Me.CrossSectionLine15.Bottom = 0.0!
		resources.ApplyResources(Me.CrossSectionLine15, "CrossSectionLine15")
		Me.CrossSectionLine15.LineWeight = 1.0!
		Me.CrossSectionLine15.Name = "CrossSectionLine15"
		'
		'CrossSectionLine14
		'
		Me.CrossSectionLine14.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine14, "CrossSectionLine14")
		Me.CrossSectionLine14.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine14.LineWeight = 1.0!
		Me.CrossSectionLine14.Name = "CrossSectionLine14"
		'
		'CrossSectionLine13
		'
		Me.CrossSectionLine13.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine13, "CrossSectionLine13")
		Me.CrossSectionLine13.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine13.LineWeight = 1.0!
		Me.CrossSectionLine13.Name = "CrossSectionLine13"
		'
		'CrossSectionLine12
		'
		Me.CrossSectionLine12.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine12, "CrossSectionLine12")
		Me.CrossSectionLine12.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine12.LineWeight = 1.0!
		Me.CrossSectionLine12.Name = "CrossSectionLine12"
		'
		'CrossSectionLine11
		'
		Me.CrossSectionLine11.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine11, "CrossSectionLine11")
		Me.CrossSectionLine11.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine11.LineWeight = 1.0!
		Me.CrossSectionLine11.Name = "CrossSectionLine11"
		'
		'CrossSectionLine10
		'
		Me.CrossSectionLine10.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine10, "CrossSectionLine10")
		Me.CrossSectionLine10.LineWeight = 1.0!
		Me.CrossSectionLine10.Name = "CrossSectionLine10"
		'
		'CrossSectionLine9
		'
		Me.CrossSectionLine9.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine9, "CrossSectionLine9")
		Me.CrossSectionLine9.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine9.LineWeight = 1.0!
		Me.CrossSectionLine9.Name = "CrossSectionLine9"
		'
		'CrossSectionLine8
		'
		Me.CrossSectionLine8.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine8, "CrossSectionLine8")
		Me.CrossSectionLine8.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine8.LineWeight = 1.0!
		Me.CrossSectionLine8.Name = "CrossSectionLine8"
		'
		'CrossSectionLine7
		'
		Me.CrossSectionLine7.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine7, "CrossSectionLine7")
		Me.CrossSectionLine7.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine7.LineWeight = 1.0!
		Me.CrossSectionLine7.Name = "CrossSectionLine7"
		'
		'CrossSectionLine6
		'
		Me.CrossSectionLine6.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine6, "CrossSectionLine6")
		Me.CrossSectionLine6.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine6.LineWeight = 1.0!
		Me.CrossSectionLine6.Name = "CrossSectionLine6"
		'
		'CrossSectionLine5
		'
		Me.CrossSectionLine5.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine5, "CrossSectionLine5")
		Me.CrossSectionLine5.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine5.LineWeight = 1.0!
		Me.CrossSectionLine5.Name = "CrossSectionLine5"
		'
		'CrossSectionLine4
		'
		Me.CrossSectionLine4.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine4, "CrossSectionLine4")
		Me.CrossSectionLine4.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dash
		Me.CrossSectionLine4.LineWeight = 1.0!
		Me.CrossSectionLine4.Name = "CrossSectionLine4"
		'
		'CrossSectionLine3
		'
		Me.CrossSectionLine3.Bottom = 0.0!
		resources.ApplyResources(Me.CrossSectionLine3, "CrossSectionLine3")
		Me.CrossSectionLine3.LineWeight = 1.0!
		Me.CrossSectionLine3.Name = "CrossSectionLine3"
		'
		'CrossSectionLine2
		'
		Me.CrossSectionLine2.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine2, "CrossSectionLine2")
		Me.CrossSectionLine2.LineWeight = 1.0!
		Me.CrossSectionLine2.Name = "CrossSectionLine2"
		'
		'Label1
		'
		resources.ApplyResources(Me.Label1, "Label1")
		Me.Label1.Name = "Label1"
		Me.Label1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		'
		'CrossSectionLine17
		'
		Me.CrossSectionLine17.Bottom = 0.00000002980232!
		resources.ApplyResources(Me.CrossSectionLine17, "CrossSectionLine17")
		Me.CrossSectionLine17.LineWeight = 1.0!
		Me.CrossSectionLine17.Name = "CrossSectionLine17"
		'
		'TXT_月度下期計_金額
		'
		Me.TXT_月度下期計_金額.CanGrow = False
		Me.TXT_月度下期計_金額.DataField = "月度下期計_金額"
		resources.ApplyResources(Me.TXT_月度下期計_金額, "TXT_月度下期計_金額")
		Me.TXT_月度下期計_金額.Name = "TXT_月度下期計_金額"
		'
		'Label2
		'
		resources.ApplyResources(Me.Label2, "Label2")
		Me.Label2.Name = "Label2"
		Me.Label2.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		'
		'CrossSectionLine16
		'
		Me.CrossSectionLine16.Bottom = 0.0000001490116!
		resources.ApplyResources(Me.CrossSectionLine16, "CrossSectionLine16")
		Me.CrossSectionLine16.LineWeight = 1.0!
		Me.CrossSectionLine16.Name = "CrossSectionLine16"
		'
		'TXT_月度上期計_金額
		'
		Me.TXT_月度上期計_金額.CanGrow = False
		Me.TXT_月度上期計_金額.DataField = "月度上期計_金額"
		resources.ApplyResources(Me.TXT_月度上期計_金額, "TXT_月度上期計_金額")
		Me.TXT_月度上期計_金額.Name = "TXT_月度上期計_金額"
		'
		'GH3_TXT_データ区分
		'
		Me.GH3_TXT_データ区分.CanGrow = False
		Me.GH3_TXT_データ区分.DataField = "データ区分"
		resources.ApplyResources(Me.GH3_TXT_データ区分, "GH3_TXT_データ区分")
		Me.GH3_TXT_データ区分.Name = "GH3_TXT_データ区分"
		Me.GH3_TXT_データ区分.Visible = False
		'
		'Line1
		'
		Me.Line1.AnchorBottom = True
		resources.ApplyResources(Me.Line1, "Line1")
		Me.Line1.LineWeight = 1.0!
		Me.Line1.Name = "Line1"
		Me.Line1.X1 = 1.653543!
		Me.Line1.X2 = 1.653543!
		Me.Line1.Y1 = 0.1968504!
		Me.Line1.Y2 = 0.3937008!
		'
		'GH2_TXT_データ区分
		'
		Me.GH2_TXT_データ区分.CanGrow = False
		Me.GH2_TXT_データ区分.DataField = "データ区分"
		resources.ApplyResources(Me.GH2_TXT_データ区分, "GH2_TXT_データ区分")
		Me.GH2_TXT_データ区分.Name = "GH2_TXT_データ区分"
		Me.GH2_TXT_データ区分.Visible = False
		'
		'GF3_LIN1
		'
		resources.ApplyResources(Me.GF3_LIN1, "GF3_LIN1")
		Me.GF3_LIN1.LineWeight = 1.0!
		Me.GF3_LIN1.Name = "GF3_LIN1"
		Me.GF3_LIN1.Visible = False
		Me.GF3_LIN1.X1 = 1.653543!
		Me.GF3_LIN1.X2 = 11.02362!
		Me.GF3_LIN1.Y1 = 0.0!
		Me.GF3_LIN1.Y2 = 0.0!
		'
		'GF3_TXT_データ区分
		'
		Me.GF3_TXT_データ区分.CanGrow = False
		Me.GF3_TXT_データ区分.DataField = "データ区分"
		resources.ApplyResources(Me.GF3_TXT_データ区分, "GF3_TXT_データ区分")
		Me.GF3_TXT_データ区分.Name = "GF3_TXT_データ区分"
		Me.GF3_TXT_データ区分.Visible = False
		'
		'PageHeader
		'
		Me.PageHeader.CanGrow = False
		Me.PageHeader.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_page_title, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.Label5, Me.TXT_outputUser})
		Me.PageHeader.Height = 0.6530512!
		Me.PageHeader.Name = "PageHeader"
		'
		'Detail
		'
		Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_得意先名, Me.TXT_データ区分, Me.TXT_月度上期計_金額, Me.TXT_月度下期計_金額, Me.TXT_商品分類CD名, Me.TXT_月度全期計_金額, Me.TXT_月度12_金額, Me.TXT_月度11_売上金額, Me.TXT_月度10_金額, Me.TXT_月度09_金額, Me.TXT_月度08_金額, Me.TXT_月度07_金額, Me.TXT_月度06_金額, Me.TXT_月度05_金額, Me.TXT_月度04_金額, Me.TXT_月度03_金額, Me.TXT_月度02_金額, Me.TXT_月度01_金額, Me.Line_DTL_B1, Me.Line_DTL_T1, Me.DTL_Line_K1, Me.DTL_Line_K2})
		Me.Detail.Height = 0.1614173!
		Me.Detail.KeepTogether = True
		Me.Detail.Name = "Detail"
		'
		'PageFooter
		'
		Me.PageFooter.Height = 0.0!
		Me.PageFooter.Name = "PageFooter"
		'
		'ReportHeader1
		'
		Me.ReportHeader1.Height = 0.0!
		Me.ReportHeader1.Name = "ReportHeader1"
		'
		'ReportFooter1
		'
		Me.ReportFooter1.CanGrow = False
		Me.ReportFooter1.Height = 0.0!
		Me.ReportFooter1.Name = "ReportFooter1"
		Me.ReportFooter1.Visible = False
		'
		'GH2
		'
		Me.GH2.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.GH2_TXT_得意先名, Me.GH2_TXT_データ区分})
		Me.GH2.DataField = "集計CD"
		Me.GH2.GroupKeepTogether = GrapeCity.ActiveReports.SectionReportModel.GroupKeepTogether.All
		Me.GH2.Height = 0.1574804!
		Me.GH2.KeepTogether = True
		Me.GH2.Name = "GH2"
		Me.GH2.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
		Me.GH2.UnderlayNext = True
		'
		'GF2
		'
		Me.GF2.CanGrow = False
		Me.GF2.Height = 0.0!
		Me.GF2.KeepTogether = True
		Me.GF2.Name = "GF2"
		'
		'GH1
		'
		Me.GH1.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TextBox1, Me.Label2, Me.Label1, Me.Label73, Me.Label59, Me.TextBox50, Me.TextBox18, Me.TextBox19, Me.TextBox20, Me.TextBox21, Me.TextBox22, Me.TextBox23, Me.TextBox24, Me.TextBox25, Me.TextBox26, Me.TextBox27, Me.TextBox28, Me.TextBox29, Me.TextBox30, Me.CrossSectionLine2, Me.CrossSectionLine3, Me.CrossSectionLine4, Me.CrossSectionLine5, Me.CrossSectionLine6, Me.CrossSectionLine7, Me.CrossSectionLine8, Me.CrossSectionLine9, Me.CrossSectionLine10, Me.CrossSectionLine11, Me.CrossSectionLine12, Me.CrossSectionLine13, Me.CrossSectionLine14, Me.CrossSectionLine15, Me.Line6, Me.CrossSectionLine1, Me.Label8, Me.CrossSectionLine17, Me.Line5, Me.CrossSectionLine16, Me.Line1})
		Me.GH1.DataField = "売上基準日"
		Me.GH1.Height = 0.3938504!
		Me.GH1.Name = "GH1"
		Me.GH1.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
		Me.GH1.Tag = ""
		'
		'GF1
		'
		Me.GF1.CanGrow = False
		Me.GF1.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.Line4})
		Me.GF1.Height = 0.0!
		Me.GF1.KeepTogether = True
		Me.GF1.Name = "GF1"
		'
		'GH3
		'
		Me.GH3.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.GH3_TXT_データ区分名, Me.GH3_TXT_データ区分})
		Me.GH3.DataField = "データ区分"
		Me.GH3.GroupKeepTogether = GrapeCity.ActiveReports.SectionReportModel.GroupKeepTogether.All
		Me.GH3.Height = 0.1574804!
		Me.GH3.KeepTogether = True
		Me.GH3.Name = "GH3"
		Me.GH3.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
		Me.GH3.UnderlayNext = True
		'
		'GF3
		'
		Me.GF3.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.GF3_TXT_データ区分, Me.GF3_LIN1})
		Me.GF3.Height = 0.003937008!
		Me.GF3.KeepTogether = True
		Me.GF3.Name = "GF3"
		'
		'TextBox1
		'
		Me.TextBox1.CanGrow = False
		Me.TextBox1.DataField = "集計区分名"
		resources.ApplyResources(Me.TextBox1, "TextBox1")
		Me.TextBox1.Name = "TextBox1"
		'
		'rpt_CC_UJ003_R01
		'
		Me.MasterReport = False
		Me.PageSettings.DefaultPaperSize = False
		Me.PageSettings.Margins.Bottom = 0.08!
		Me.PageSettings.Margins.Left = 0.3149606!
		Me.PageSettings.Margins.Right = 0.0!
		Me.PageSettings.Margins.Top = 0.1181102!
		Me.PageSettings.Orientation = GrapeCity.ActiveReports.Document.Section.PageOrientation.Landscape
		Me.PageSettings.PaperHeight = 11.69291!
		Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
		Me.PageSettings.PaperWidth = 8.267716!
		Me.PrintWidth = 11.02362!
		Me.Sections.Add(Me.ReportHeader1)
		Me.Sections.Add(Me.PageHeader)
		Me.Sections.Add(Me.GH1)
		Me.Sections.Add(Me.GH2)
		Me.Sections.Add(Me.GH3)
		Me.Sections.Add(Me.Detail)
		Me.Sections.Add(Me.GF3)
		Me.Sections.Add(Me.GF2)
		Me.Sections.Add(Me.GF1)
		Me.Sections.Add(Me.PageFooter)
		Me.Sections.Add(Me.ReportFooter1)
		Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-style: normal; text-decoration: none; font-weight: normal; font-size: 10pt; " & _
			"color: Black; font-family: ""MS UI Gothic""; text-align: center; vertical-align: m" & _
			"iddle; ddo-char-set: 128", "Normal"))
		Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 16pt; font-weight: bold; font-family: ""MS UI Gothic""; ddo-char-set: 12" & _
			"8", "Heading1", "Normal"))
		Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 14pt; font-weight: bold; font-style: inherit; font-family: ""MS UI Goth" & _
			"ic""; ddo-char-set: 128", "Heading2", "Normal"))
		Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 13pt; font-weight: bold; ddo-char-set: 128", "Heading3", "Normal"))
		CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GH2_TXT_得意先名, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_得意先名, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GH3_TXT_データ区分名, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_商品分類CD名, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度全期計_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度12_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度11_売上金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度10_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度09_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度08_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度07_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度06_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度05_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度04_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度03_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度02_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度01_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label73, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label59, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox50, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox18, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox20, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox23, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox24, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox25, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox26, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox27, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox28, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_データ区分, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度下期計_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_月度上期計_金額, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GH3_TXT_データ区分, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GH2_TXT_データ区分, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.GF3_TXT_データ区分, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

End Sub
	Private WithEvents TXT_page_title As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents LBL_sign11 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents LBL_sign14 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents TXT_total_page As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents LBL_sign13 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents TXT_output_date As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_page_number As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_prg As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents Label5 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents TXT_outputUser As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents ReportHeader1 As GrapeCity.ActiveReports.SectionReportModel.ReportHeader
	Private WithEvents ReportFooter1 As GrapeCity.ActiveReports.SectionReportModel.ReportFooter
	Private WithEvents GH2 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents GF2 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents GH2_TXT_得意先名 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents GH1 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
 Private WithEvents TXT_得意先名 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents GH3 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
 Private WithEvents GH3_TXT_データ区分名 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_商品分類CD名 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度全期計_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度12_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度11_売上金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度10_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度09_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度08_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度07_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度06_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度05_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度04_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度03_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度02_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度01_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Line_DTL_B1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line_DTL_T1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents GF1 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
 Private WithEvents DTL_Line_K1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents DTL_Line_K2 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Label73 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label59 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TextBox50 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox18 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox19 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox20 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox21 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox22 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox23 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox24 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox25 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox26 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox27 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox28 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox29 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox30 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line6 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents CrossSectionLine1 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents TXT_データ区分 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents CrossSectionLine2 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine3 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine4 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine5 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine6 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine7 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine8 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine9 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine10 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine11 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine12 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine13 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine14 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents CrossSectionLine15 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents Label8 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents CrossSectionLine17 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents Line4 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents TXT_月度下期計_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_月度上期計_金額 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label2 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents CrossSectionLine16 As GrapeCity.ActiveReports.SectionReportModel.CrossSectionLine
 Private WithEvents GH3_TXT_データ区分 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents GH2_TXT_データ区分 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Line1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents GF3_LIN1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents GF3 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
 Private WithEvents GF3_TXT_データ区分 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox1 As GrapeCity.ActiveReports.SectionReportModel.TextBox
End Class
