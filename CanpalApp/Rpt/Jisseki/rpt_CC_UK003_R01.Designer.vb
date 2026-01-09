<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CC_UK003_R01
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
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(rpt_CC_UK003_R01))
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
		Me.Label59 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label63 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label65 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label66 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label67 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label68 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label69 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label70 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Label73 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TextBox2 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TextBox1 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label3 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TextBox34 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox3 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
		Me.TextBox50 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
		Me.TextBox51 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_SALES_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_ORIGINAL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox7 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_ARARI = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TextBox9 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
		Me.ReportHeader1 = New GrapeCity.ActiveReports.SectionReportModel.ReportHeader()
		Me.ReportFooter1 = New GrapeCity.ActiveReports.SectionReportModel.ReportFooter()
		Me.GH_HIN_KBN = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF_HIN_KBN = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.TXT_GF_HIN_KBN_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_HIN_KBN_ARARI = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_HIN_KBN_ARARIRITU = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.GH_HINCD = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF_HINCD = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.GH_SALES_DAY = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
		Me.GF_SALES_DAY = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
		Me.TXT_GF_SALES_DAY_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_SALES_DAY_ARARI = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.TXT_GF_SALES_DAY_ARARIRITU = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.TextBox4 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
		Me.Label4 = New GrapeCity.ActiveReports.SectionReportModel.Label()
		Me.Line1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line3 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line4 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
		Me.Line6 = New GrapeCity.ActiveReports.SectionReportModel.Line()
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
		CType(Me.Label59, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label63, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label65, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label66, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label67, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label68, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label69, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label70, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label73, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox34, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox50, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox51, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_ARARI, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox9, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_HIN_KBN_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_HIN_KBN_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_HIN_KBN_ARARI, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_HIN_KBN_ARARIRITU, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_SALES_DAY_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_SALES_DAY_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_SALES_DAY_ARARI, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TXT_GF_SALES_DAY_ARARIRITU, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
		'
		'TXT_page_title
		'
		Me.TXT_page_title.Height = 0.3019685!
		Me.TXT_page_title.HyperLink = Nothing
		Me.TXT_page_title.Left = 0.01968503!
		Me.TXT_page_title.Name = "TXT_page_title"
		Me.TXT_page_title.Style = "font-family: ＭＳ ゴシック; font-size: 14.25pt; font-weight: bold; text-align: center; " & _
	"vertical-align: middle"
		Me.TXT_page_title.Text = "商品売上日報"
		Me.TXT_page_title.Top = 0.0!
		Me.TXT_page_title.Width = 7.480315!
		'
		'LBL_sign11
		'
		Me.LBL_sign11.Height = 0.1574803!
		Me.LBL_sign11.HyperLink = Nothing
		Me.LBL_sign11.Left = 5.463386!
		Me.LBL_sign11.Name = "LBL_sign11"
		Me.LBL_sign11.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
	"do-char-set: 128"
		Me.LBL_sign11.Text = "ページ"
		Me.LBL_sign11.Top = 0.07874016!
		Me.LBL_sign11.Width = 0.5881891!
		'
		'LBL_sign14
		'
		Me.LBL_sign14.Height = 0.1574803!
		Me.LBL_sign14.HyperLink = Nothing
		Me.LBL_sign14.Left = 6.552367!
		Me.LBL_sign14.Name = "LBL_sign14"
		Me.LBL_sign14.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
	" ddo-char-set: 128"
		Me.LBL_sign14.Text = "/"
		Me.LBL_sign14.Top = 0.07874016!
		Me.LBL_sign14.Width = 0.1770833!
		'
		'TXT_total_page
		'
		Me.TXT_total_page.Height = 0.1574803!
		Me.TXT_total_page.Left = 6.729528!
		Me.TXT_total_page.Name = "TXT_total_page"
		Me.TXT_total_page.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
	"do-char-set: 128"
		Me.TXT_total_page.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
		Me.TXT_total_page.Text = "999"
		Me.TXT_total_page.Top = 0.07874016!
		Me.TXT_total_page.Width = 0.3133821!
		'
		'LBL_sign13
		'
		Me.LBL_sign13.Height = 0.1574803!
		Me.LBL_sign13.HyperLink = Nothing
		Me.LBL_sign13.Left = 5.463386!
		Me.LBL_sign13.Name = "LBL_sign13"
		Me.LBL_sign13.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
	"do-char-set: 128"
		Me.LBL_sign13.Text = "印刷者"
		Me.LBL_sign13.Top = 0.2362205!
		Me.LBL_sign13.Width = 0.5881891!
		'
		'TXT_output_date
		'
		Me.TXT_output_date.DistinctField = ""
		Me.TXT_output_date.Height = 0.1574803!
		Me.TXT_output_date.Left = 6.238978!
		Me.TXT_output_date.Name = "TXT_output_date"
		Me.TXT_output_date.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; ddo-char-set: 128"
		Me.TXT_output_date.SummaryGroup = ""
		Me.TXT_output_date.Text = "2015/08/12 11:25:36"
		Me.TXT_output_date.Top = 0.3937008!
		Me.TXT_output_date.Width = 1.261024!
		'
		'TXT_page_number
		'
		Me.TXT_page_number.Height = 0.1574803!
		Me.TXT_page_number.Left = 6.238978!
		Me.TXT_page_number.Name = "TXT_page_number"
		Me.TXT_page_number.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-align: middle; " & _
	"ddo-char-set: 128"
		Me.TXT_page_number.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.All
		Me.TXT_page_number.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
		Me.TXT_page_number.Text = "999"
		Me.TXT_page_number.Top = 0.07874016!
		Me.TXT_page_number.Width = 0.3133821!
		'
		'TXT_prg
		'
		Me.TXT_prg.DataField = "出力プログラム"
		Me.TXT_prg.Height = 0.1574803!
		Me.TXT_prg.Left = 0.01889753!
		Me.TXT_prg.Name = "TXT_prg"
		Me.TXT_prg.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
	"do-char-set: 128"
		Me.TXT_prg.Text = "frm_CC_UK003_R01"
		Me.TXT_prg.Top = 0.07755906!
		Me.TXT_prg.Width = 1.198425!
		'
		'Label5
		'
		Me.Label5.Height = 0.1574803!
		Me.Label5.HyperLink = Nothing
		Me.Label5.Left = 5.463386!
		Me.Label5.Name = "Label5"
		Me.Label5.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
	"do-char-set: 128"
		Me.Label5.Text = "印刷日時"
		Me.Label5.Top = 0.3937008!
		Me.Label5.Width = 0.5881891!
		'
		'TXT_outputUser
		'
		Me.TXT_outputUser.DistinctField = ""
		Me.TXT_outputUser.Height = 0.1574803!
		Me.TXT_outputUser.Left = 6.238978!
		Me.TXT_outputUser.Name = "TXT_outputUser"
		Me.TXT_outputUser.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; ddo-char-set: 128"
		Me.TXT_outputUser.SummaryGroup = ""
		Me.TXT_outputUser.Text = "XXXXXXXX"
		Me.TXT_outputUser.Top = 0.2362205!
		Me.TXT_outputUser.Width = 1.261024!
		'
		'Label59
		'
		Me.Label59.Height = 0.1968504!
		Me.Label59.HyperLink = Nothing
		Me.Label59.Left = 0.01968504!
		Me.Label59.MultiLine = False
		Me.Label59.Name = "Label59"
		Me.Label59.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label59.ShrinkToFit = True
		Me.Label59.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; white-space: nowrap; ddo-char-set: 128; ddo-shrink-to-fit: true; dd" & _
	"o-wrap-mode: nowrap"
		Me.Label59.Text = "売上日"
		Me.Label59.Top = 0.5905512!
		Me.Label59.Width = 0.4744093!
		'
		'Label63
		'
		Me.Label63.Height = 0.1968504!
		Me.Label63.HyperLink = Nothing
		Me.Label63.Left = 0.01968504!
		Me.Label63.Name = "Label63"
		Me.Label63.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label63.ShrinkToFit = True
		Me.Label63.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: center; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label63.Text = "区分"
		Me.Label63.Top = 0.7874016!
		Me.Label63.Width = 0.3149606!
		'
		'Label65
		'
		Me.Label65.Height = 0.1968504!
		Me.Label65.HyperLink = Nothing
		Me.Label65.Left = 3.779528!
		Me.Label65.Name = "Label65"
		Me.Label65.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label65.ShrinkToFit = True
		Me.Label65.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label65.Text = "数量"
		Me.Label65.Top = 0.7874016!
		Me.Label65.Width = 0.6299213!
		'
		'Label66
		'
		Me.Label66.Height = 0.1968504!
		Me.Label66.HyperLink = Nothing
		Me.Label66.Left = 4.409449!
		Me.Label66.Name = "Label66"
		Me.Label66.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label66.ShrinkToFit = True
		Me.Label66.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label66.Text = "単価"
		Me.Label66.Top = 0.7874016!
		Me.Label66.Width = 0.6299213!
		'
		'Label67
		'
		Me.Label67.Height = 0.1968504!
		Me.Label67.HyperLink = Nothing
		Me.Label67.Left = 5.03937!
		Me.Label67.Name = "Label67"
		Me.Label67.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label67.ShrinkToFit = True
		Me.Label67.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; text-justify: auto; vertical-align: middle; ddo-char-set: 1; ddo-shri" & _
	"nk-to-fit: true"
		Me.Label67.Text = "売上"
		Me.Label67.Top = 0.7874016!
		Me.Label67.Width = 0.6299213!
		'
		'Label68
		'
		Me.Label68.Height = 0.1968504!
		Me.Label68.HyperLink = Nothing
		Me.Label68.Left = 6.377953!
		Me.Label68.Name = "Label68"
		Me.Label68.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label68.ShrinkToFit = True
		Me.Label68.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; text-justify: auto; vertical-align: middle; ddo-char-set: 1; ddo-shri" & _
	"nk-to-fit: true"
		Me.Label68.Text = "粗利"
		Me.Label68.Top = 0.7874016!
		Me.Label68.Width = 0.7086614!
		'
		'Label69
		'
		Me.Label69.Height = 0.1968504!
		Me.Label69.HyperLink = Nothing
		Me.Label69.Left = 5.748032!
		Me.Label69.Name = "Label69"
		Me.Label69.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label69.ShrinkToFit = True
		Me.Label69.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label69.Text = "原価"
		Me.Label69.Top = 0.7874016!
		Me.Label69.Width = 0.6299213!
		'
		'Label70
		'
		Me.Label70.Height = 0.1968504!
		Me.Label70.HyperLink = Nothing
		Me.Label70.Left = 3.149606!
		Me.Label70.Name = "Label70"
		Me.Label70.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label70.ShrinkToFit = True
		Me.Label70.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: left; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label70.Text = "伝票番号"
		Me.Label70.Top = 0.7874016!
		Me.Label70.Width = 0.5511811!
		'
		'Label73
		'
		Me.Label73.Height = 0.1968504!
		Me.Label73.HyperLink = Nothing
		Me.Label73.Left = 7.086614!
		Me.Label73.Name = "Label73"
		Me.Label73.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label73.ShrinkToFit = True
		Me.Label73.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: right; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label73.Text = "利率"
		Me.Label73.Top = 0.7874016!
		Me.Label73.Width = 0.472441!
		'
		'TextBox2
		'
		Me.TextBox2.CanGrow = False
		Me.TextBox2.DataField = "HIN_KBN"
		Me.TextBox2.DistinctField = ""
		Me.TextBox2.Height = 0.1968504!
		Me.TextBox2.Left = 0.01968504!
		Me.TextBox2.Name = "TextBox2"
		Me.TextBox2.OutputFormat = resources.GetString("TextBox2.OutputFormat")
		Me.TextBox2.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TextBox2.SummaryGroup = ""
		Me.TextBox2.Text = "999"
		Me.TextBox2.Top = 0.0!
		Me.TextBox2.Width = 0.3149606!
		'
		'Label2
		'
		Me.Label2.Height = 0.1968504!
		Me.Label2.HyperLink = Nothing
		Me.Label2.Left = 0.3937007!
		Me.Label2.Name = "Label2"
		Me.Label2.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label2.ShrinkToFit = True
		Me.Label2.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: left; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label2.Text = "商品コード"
		Me.Label2.Top = 0.7874016!
		Me.Label2.Width = 0.7086614!
		'
		'TextBox1
		'
		Me.TextBox1.CanGrow = False
		Me.TextBox1.DataField = "HINCD"
		Me.TextBox1.DistinctField = ""
		Me.TextBox1.Height = 0.1968504!
		Me.TextBox1.Left = 0.3937008!
		Me.TextBox1.Name = "TextBox1"
		Me.TextBox1.OutputFormat = resources.GetString("TextBox1.OutputFormat")
		Me.TextBox1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; ddo-char-set: 128"
		Me.TextBox1.SummaryGroup = ""
		Me.TextBox1.Text = "9999999999"
		Me.TextBox1.Top = 0.0!
		Me.TextBox1.Width = 0.7086614!
		'
		'Label3
		'
		Me.Label3.Height = 0.1968504!
		Me.Label3.HyperLink = Nothing
		Me.Label3.Left = 1.181102!
		Me.Label3.Name = "Label3"
		Me.Label3.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label3.ShrinkToFit = True
		Me.Label3.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; font-weight: normal; text-ali" & _
	"gn: left; vertical-align: middle; ddo-char-set: 1; ddo-shrink-to-fit: true"
		Me.Label3.Text = "商品名"
		Me.Label3.Top = 0.7874016!
		Me.Label3.Width = 1.889764!
		'
		'TextBox34
		'
		Me.TextBox34.CanGrow = False
		Me.TextBox34.DataField = "HINCD_NAME"
		Me.TextBox34.DistinctField = ""
		Me.TextBox34.Height = 0.1968504!
		Me.TextBox34.Left = 1.181102!
		Me.TextBox34.MultiLine = False
		Me.TextBox34.Name = "TextBox34"
		Me.TextBox34.OutputFormat = resources.GetString("TextBox34.OutputFormat")
		Me.TextBox34.ShrinkToFit = True
		Me.TextBox34.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; white-space: nowrap; ddo-char-set: 128; ddo-shrink-to-fit: true; dd" & _
	"o-wrap-mode: nowrap"
		Me.TextBox34.SummaryGroup = ""
		Me.TextBox34.Text = "XXXXXXXXX1XXXXXXXXX2XXXXXXXXX3XXXXXXXXX4XXXXXXXXX5XXXXXXXXX6"
		Me.TextBox34.Top = 0.1968504!
		Me.TextBox34.Width = 1.889764!
		'
		'TextBox3
		'
		Me.TextBox3.CanGrow = False
		Me.TextBox3.DataField = "HIN_KBN_NAME"
		Me.TextBox3.DistinctField = ""
		Me.TextBox3.Height = 0.1968504!
		Me.TextBox3.Left = 0.3937008!
		Me.TextBox3.MultiLine = False
		Me.TextBox3.Name = "TextBox3"
		Me.TextBox3.OutputFormat = resources.GetString("TextBox3.OutputFormat")
		Me.TextBox3.ShrinkToFit = True
		Me.TextBox3.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; white-space: nowrap; ddo-char-set: 128; ddo-shrink-to-fit: true; dd" & _
	"o-wrap-mode: nowrap"
		Me.TextBox3.SummaryGroup = ""
		Me.TextBox3.Text = "XXXXXXXXX1"
		Me.TextBox3.Top = 0.0!
		Me.TextBox3.Width = 1.475984!
		'
		'PageHeader
		'
		Me.PageHeader.CanGrow = False
		Me.PageHeader.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.Label3, Me.Label2, Me.TXT_page_title, Me.Label73, Me.Label69, Me.Label68, Me.Label70, Me.Label67, Me.Label66, Me.Label65, Me.Label63, Me.Label59, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.Label5, Me.TXT_outputUser, Me.TextBox50, Me.Line5, Me.Line6})
		Me.PageHeader.Height = 0.992126!
		Me.PageHeader.Name = "PageHeader"
		'
		'TextBox50
		'
		Me.TextBox50.CanGrow = False
		Me.TextBox50.DataField = "SALES_DAY"
		Me.TextBox50.DistinctField = ""
		Me.TextBox50.Height = 0.1968504!
		Me.TextBox50.Left = 0.4940944!
		Me.TextBox50.MultiLine = False
		Me.TextBox50.Name = "TextBox50"
		Me.TextBox50.OutputFormat = resources.GetString("TextBox50.OutputFormat")
		Me.TextBox50.ShrinkToFit = True
		Me.TextBox50.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; white-space: nowrap; ddo-char-set: 128; ddo-shrink-to-fit: true; dd" & _
	"o-wrap-mode: nowrap"
		Me.TextBox50.SummaryGroup = ""
		Me.TextBox50.Text = "9999/12/31"
		Me.TextBox50.Top = 0.5905512!
		Me.TextBox50.Width = 1.475985!
		'
		'Detail
		'
		Me.Detail.CanGrow = False
		Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TextBox51, Me.TXT_SURYO, Me.TXT_SALES_AMOUNT, Me.TXT_ORIGINAL_AMOUNT, Me.TextBox7, Me.TXT_ARARI, Me.TextBox9})
		Me.Detail.Height = 0.1968504!
		Me.Detail.KeepTogether = True
		Me.Detail.Name = "Detail"
		'
		'TextBox51
		'
		Me.TextBox51.CanGrow = False
		Me.TextBox51.DataField = "SALES_NO"
		Me.TextBox51.DistinctField = ""
		Me.TextBox51.Height = 0.1968504!
		Me.TextBox51.Left = 3.149606!
		Me.TextBox51.Name = "TextBox51"
		Me.TextBox51.OutputFormat = resources.GetString("TextBox51.OutputFormat")
		Me.TextBox51.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TextBox51.SummaryGroup = ""
		Me.TextBox51.Text = "99999999"
		Me.TextBox51.Top = 0.0!
		Me.TextBox51.Width = 0.5511811!
		'
		'TXT_SURYO
		'
		Me.TXT_SURYO.CanGrow = False
		Me.TXT_SURYO.DataField = "SURYO"
		Me.TXT_SURYO.DistinctField = ""
		Me.TXT_SURYO.Height = 0.1968504!
		Me.TXT_SURYO.Left = 3.779528!
		Me.TXT_SURYO.Name = "TXT_SURYO"
		Me.TXT_SURYO.OutputFormat = resources.GetString("TXT_SURYO.OutputFormat")
		Me.TXT_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_SURYO.SummaryGroup = ""
		Me.TXT_SURYO.Text = "9,999,999"
		Me.TXT_SURYO.Top = 0.0!
		Me.TXT_SURYO.Width = 0.6299213!
		'
		'TXT_SALES_AMOUNT
		'
		Me.TXT_SALES_AMOUNT.CanGrow = False
		Me.TXT_SALES_AMOUNT.DataField = "SALES_AMOUNT"
		Me.TXT_SALES_AMOUNT.DistinctField = ""
		Me.TXT_SALES_AMOUNT.Height = 0.1968504!
		Me.TXT_SALES_AMOUNT.Left = 5.03937!
		Me.TXT_SALES_AMOUNT.Name = "TXT_SALES_AMOUNT"
		Me.TXT_SALES_AMOUNT.OutputFormat = resources.GetString("TXT_SALES_AMOUNT.OutputFormat")
		Me.TXT_SALES_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_SALES_AMOUNT.SummaryGroup = ""
		Me.TXT_SALES_AMOUNT.Text = "99,999,999"
		Me.TXT_SALES_AMOUNT.Top = 0.0!
		Me.TXT_SALES_AMOUNT.Width = 0.7086614!
		'
		'TXT_ORIGINAL_AMOUNT
		'
		Me.TXT_ORIGINAL_AMOUNT.CanGrow = False
		Me.TXT_ORIGINAL_AMOUNT.DataField = "ORIGINAL_AMOUNT"
		Me.TXT_ORIGINAL_AMOUNT.DistinctField = ""
		Me.TXT_ORIGINAL_AMOUNT.Height = 0.1968504!
		Me.TXT_ORIGINAL_AMOUNT.Left = 5.748032!
		Me.TXT_ORIGINAL_AMOUNT.Name = "TXT_ORIGINAL_AMOUNT"
		Me.TXT_ORIGINAL_AMOUNT.OutputFormat = resources.GetString("TXT_ORIGINAL_AMOUNT.OutputFormat")
		Me.TXT_ORIGINAL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_ORIGINAL_AMOUNT.SummaryGroup = ""
		Me.TXT_ORIGINAL_AMOUNT.Text = "9,999,999"
		Me.TXT_ORIGINAL_AMOUNT.Top = 0.0!
		Me.TXT_ORIGINAL_AMOUNT.Width = 0.6299213!
		'
		'TextBox7
		'
		Me.TextBox7.CanGrow = False
		Me.TextBox7.DataField = "SALES_UNIT_PRICE"
		Me.TextBox7.DistinctField = ""
		Me.TextBox7.Height = 0.1968504!
		Me.TextBox7.Left = 4.409449!
		Me.TextBox7.Name = "TextBox7"
		Me.TextBox7.OutputFormat = resources.GetString("TextBox7.OutputFormat")
		Me.TextBox7.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TextBox7.SummaryGroup = ""
		Me.TextBox7.Text = "9,999,999"
		Me.TextBox7.Top = 0.0!
		Me.TextBox7.Width = 0.6299213!
		'
		'TXT_ARARI
		'
		Me.TXT_ARARI.CanGrow = False
		Me.TXT_ARARI.DataField = "ARARI"
		Me.TXT_ARARI.DistinctField = ""
		Me.TXT_ARARI.Height = 0.1968504!
		Me.TXT_ARARI.Left = 6.377953!
		Me.TXT_ARARI.Name = "TXT_ARARI"
		Me.TXT_ARARI.OutputFormat = resources.GetString("TXT_ARARI.OutputFormat")
		Me.TXT_ARARI.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_ARARI.SummaryGroup = ""
		Me.TXT_ARARI.Tag = ""
		Me.TXT_ARARI.Text = "9,999,999"
		Me.TXT_ARARI.Top = 0.0!
		Me.TXT_ARARI.Width = 0.7086614!
		'
		'TextBox9
		'
		Me.TextBox9.CanGrow = False
		Me.TextBox9.DataField = "ARARIRITU"
		Me.TextBox9.DistinctField = ""
		Me.TextBox9.Height = 0.1968504!
		Me.TextBox9.Left = 7.086614!
		Me.TextBox9.Name = "TextBox9"
		Me.TextBox9.OutputFormat = resources.GetString("TextBox9.OutputFormat")
		Me.TextBox9.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TextBox9.SummaryGroup = ""
		Me.TextBox9.Text = "999.99%"
		Me.TextBox9.Top = 0.0!
		Me.TextBox9.Width = 0.472441!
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
		'GH_HIN_KBN
		'
		Me.GH_HIN_KBN.CanGrow = False
		Me.GH_HIN_KBN.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TextBox2, Me.TextBox3})
		Me.GH_HIN_KBN.DataField = "HIN_KBN"
		Me.GH_HIN_KBN.GroupKeepTogether = GrapeCity.ActiveReports.SectionReportModel.GroupKeepTogether.FirstDetail
		Me.GH_HIN_KBN.Height = 0.1968504!
		Me.GH_HIN_KBN.KeepTogether = True
		Me.GH_HIN_KBN.Name = "GH_HIN_KBN"
		Me.GH_HIN_KBN.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
		'
		'GF_HIN_KBN
		'
		Me.GF_HIN_KBN.CanGrow = False
		Me.GF_HIN_KBN.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_GF_HIN_KBN_SURYO, Me.TXT_GF_HIN_KBN_SALES_AMOUNT, Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT, Me.TXT_GF_HIN_KBN_ARARI, Me.TXT_GF_HIN_KBN_ARARIRITU, Me.TextBox4, Me.Label4, Me.Line1, Me.Line2})
		Me.GF_HIN_KBN.Height = 0.3937008!
		Me.GF_HIN_KBN.KeepTogether = True
		Me.GF_HIN_KBN.Name = "GF_HIN_KBN"
		'
		'TXT_GF_HIN_KBN_SURYO
		'
		Me.TXT_GF_HIN_KBN_SURYO.CanGrow = False
		Me.TXT_GF_HIN_KBN_SURYO.DataField = "SURYO"
		Me.TXT_GF_HIN_KBN_SURYO.DistinctField = ""
		Me.TXT_GF_HIN_KBN_SURYO.Height = 0.1968504!
		Me.TXT_GF_HIN_KBN_SURYO.Left = 3.779528!
		Me.TXT_GF_HIN_KBN_SURYO.Name = "TXT_GF_HIN_KBN_SURYO"
		Me.TXT_GF_HIN_KBN_SURYO.OutputFormat = resources.GetString("TXT_GF_HIN_KBN_SURYO.OutputFormat")
		Me.TXT_GF_HIN_KBN_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_HIN_KBN_SURYO.SummaryGroup = "GH_HIN_KBN"
		Me.TXT_GF_HIN_KBN_SURYO.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_HIN_KBN_SURYO.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_HIN_KBN_SURYO.Text = "9,999,999"
		Me.TXT_GF_HIN_KBN_SURYO.Top = 0.0!
		Me.TXT_GF_HIN_KBN_SURYO.Width = 0.6299213!
		'
		'TXT_GF_HIN_KBN_SALES_AMOUNT
		'
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.CanGrow = False
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.DataField = "SALES_AMOUNT"
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.DistinctField = ""
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Height = 0.1968504!
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Left = 5.039371!
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Name = "TXT_GF_HIN_KBN_SALES_AMOUNT"
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.OutputFormat = resources.GetString("TXT_GF_HIN_KBN_SALES_AMOUNT.OutputFormat")
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.SummaryGroup = "GH_HIN_KBN"
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Text = "99,999,999"
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Top = 0.0!
		Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Width = 0.7086611!
		'
		'TXT_GF_HIN_KBN_ORIGINAL_AMOUNT
		'
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.CanGrow = False
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.DataField = "ORIGINAL_AMOUNT"
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.DistinctField = ""
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Height = 0.1968504!
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Left = 5.748033!
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Name = "TXT_GF_HIN_KBN_ORIGINAL_AMOUNT"
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.OutputFormat = resources.GetString("TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.OutputFormat")
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.SummaryGroup = "GH_HIN_KBN"
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Text = "9,999,999"
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Top = 0.0!
		Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT.Width = 0.6299213!
		'
		'TXT_GF_HIN_KBN_ARARI
		'
		Me.TXT_GF_HIN_KBN_ARARI.CanGrow = False
		Me.TXT_GF_HIN_KBN_ARARI.DataField = "ARARI"
		Me.TXT_GF_HIN_KBN_ARARI.DistinctField = ""
		Me.TXT_GF_HIN_KBN_ARARI.Height = 0.1968504!
		Me.TXT_GF_HIN_KBN_ARARI.Left = 6.377953!
		Me.TXT_GF_HIN_KBN_ARARI.Name = "TXT_GF_HIN_KBN_ARARI"
		Me.TXT_GF_HIN_KBN_ARARI.OutputFormat = resources.GetString("TXT_GF_HIN_KBN_ARARI.OutputFormat")
		Me.TXT_GF_HIN_KBN_ARARI.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_HIN_KBN_ARARI.SummaryGroup = "GH_HIN_KBN"
		Me.TXT_GF_HIN_KBN_ARARI.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_HIN_KBN_ARARI.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_HIN_KBN_ARARI.Tag = ""
		Me.TXT_GF_HIN_KBN_ARARI.Text = "9,999,999"
		Me.TXT_GF_HIN_KBN_ARARI.Top = 0.0!
		Me.TXT_GF_HIN_KBN_ARARI.Width = 0.7086611!
		'
		'TXT_GF_HIN_KBN_ARARIRITU
		'
		Me.TXT_GF_HIN_KBN_ARARIRITU.CanGrow = False
		Me.TXT_GF_HIN_KBN_ARARIRITU.DistinctField = ""
		Me.TXT_GF_HIN_KBN_ARARIRITU.Height = 0.1968504!
		Me.TXT_GF_HIN_KBN_ARARIRITU.Left = 7.086611!
		Me.TXT_GF_HIN_KBN_ARARIRITU.Name = "TXT_GF_HIN_KBN_ARARIRITU"
		Me.TXT_GF_HIN_KBN_ARARIRITU.OutputFormat = resources.GetString("TXT_GF_HIN_KBN_ARARIRITU.OutputFormat")
		Me.TXT_GF_HIN_KBN_ARARIRITU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_HIN_KBN_ARARIRITU.SummaryGroup = ""
		Me.TXT_GF_HIN_KBN_ARARIRITU.Text = "999.99%"
		Me.TXT_GF_HIN_KBN_ARARIRITU.Top = 0.0!
		Me.TXT_GF_HIN_KBN_ARARIRITU.Width = 0.472441!
		'
		'GH_HINCD
		'
		Me.GH_HINCD.CanGrow = False
		Me.GH_HINCD.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TextBox1, Me.TextBox34})
		Me.GH_HINCD.DataField = "HINCD"
		Me.GH_HINCD.Height = 0.3937008!
		Me.GH_HINCD.KeepTogether = True
		Me.GH_HINCD.Name = "GH_HINCD"
		Me.GH_HINCD.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
		'
		'GF_HINCD
		'
		Me.GF_HINCD.CanGrow = False
		Me.GF_HINCD.Height = 0.1968504!
		Me.GF_HINCD.KeepTogether = True
		Me.GF_HINCD.Name = "GF_HINCD"
		'
		'GH_SALES_DAY
		'
		Me.GH_SALES_DAY.CanGrow = False
		Me.GH_SALES_DAY.DataField = "SALES_DAY"
		Me.GH_SALES_DAY.Height = 0.0!
		Me.GH_SALES_DAY.Name = "GH_SALES_DAY"
		Me.GH_SALES_DAY.Tag = ""
		'
		'GF_SALES_DAY
		'
		Me.GF_SALES_DAY.CanGrow = False
		Me.GF_SALES_DAY.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_GF_SALES_DAY_SURYO, Me.TXT_GF_SALES_DAY_SALES_AMOUNT, Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT, Me.TXT_GF_SALES_DAY_ARARI, Me.TXT_GF_SALES_DAY_ARARIRITU, Me.Label1, Me.Line3, Me.Line4})
		Me.GF_SALES_DAY.Height = 0.1968504!
		Me.GF_SALES_DAY.Name = "GF_SALES_DAY"
		'
		'TXT_GF_SALES_DAY_SURYO
		'
		Me.TXT_GF_SALES_DAY_SURYO.CanGrow = False
		Me.TXT_GF_SALES_DAY_SURYO.DataField = "SURYO"
		Me.TXT_GF_SALES_DAY_SURYO.DistinctField = ""
		Me.TXT_GF_SALES_DAY_SURYO.Height = 0.1968504!
		Me.TXT_GF_SALES_DAY_SURYO.Left = 3.779532!
		Me.TXT_GF_SALES_DAY_SURYO.Name = "TXT_GF_SALES_DAY_SURYO"
		Me.TXT_GF_SALES_DAY_SURYO.OutputFormat = resources.GetString("TXT_GF_SALES_DAY_SURYO.OutputFormat")
		Me.TXT_GF_SALES_DAY_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_SALES_DAY_SURYO.SummaryGroup = "GH_SALES_DAY"
		Me.TXT_GF_SALES_DAY_SURYO.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_SALES_DAY_SURYO.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_SALES_DAY_SURYO.Text = "9,999,999"
		Me.TXT_GF_SALES_DAY_SURYO.Top = 0.0!
		Me.TXT_GF_SALES_DAY_SURYO.Width = 0.6299213!
		'
		'TXT_GF_SALES_DAY_SALES_AMOUNT
		'
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.CanGrow = False
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.DataField = "SALES_AMOUNT"
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.DistinctField = ""
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Height = 0.1968504!
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Left = 5.039374!
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Name = "TXT_GF_SALES_DAY_SALES_AMOUNT"
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.OutputFormat = resources.GetString("TXT_GF_SALES_DAY_SALES_AMOUNT.OutputFormat")
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.SummaryGroup = "GH_SALES_DAY"
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Text = "99,999,999"
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Top = 0.0!
		Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Width = 0.7086611!
		'
		'TXT_GF_SALES_DAY_ORIGINAL_AMOUNT
		'
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.CanGrow = False
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.DataField = "ORIGINAL_AMOUNT"
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.DistinctField = ""
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Height = 0.1968504!
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Left = 5.748036!
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Name = "TXT_GF_SALES_DAY_ORIGINAL_AMOUNT"
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.OutputFormat = resources.GetString("TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.OutputFormat")
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.SummaryGroup = "GH_SALES_DAY"
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Tag = ""
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Text = "9,999,999"
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Top = 0.0!
		Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT.Width = 0.6299213!
		'
		'TXT_GF_SALES_DAY_ARARI
		'
		Me.TXT_GF_SALES_DAY_ARARI.CanGrow = False
		Me.TXT_GF_SALES_DAY_ARARI.DataField = "ARARI"
		Me.TXT_GF_SALES_DAY_ARARI.DistinctField = ""
		Me.TXT_GF_SALES_DAY_ARARI.Height = 0.1968504!
		Me.TXT_GF_SALES_DAY_ARARI.Left = 6.377956!
		Me.TXT_GF_SALES_DAY_ARARI.Name = "TXT_GF_SALES_DAY_ARARI"
		Me.TXT_GF_SALES_DAY_ARARI.OutputFormat = resources.GetString("TXT_GF_SALES_DAY_ARARI.OutputFormat")
		Me.TXT_GF_SALES_DAY_ARARI.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_SALES_DAY_ARARI.SummaryGroup = "GH_SALES_DAY"
		Me.TXT_GF_SALES_DAY_ARARI.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
		Me.TXT_GF_SALES_DAY_ARARI.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
		Me.TXT_GF_SALES_DAY_ARARI.Tag = ""
		Me.TXT_GF_SALES_DAY_ARARI.Text = "9,999,999"
		Me.TXT_GF_SALES_DAY_ARARI.Top = 0.0!
		Me.TXT_GF_SALES_DAY_ARARI.Width = 0.7086611!
		'
		'TXT_GF_SALES_DAY_ARARIRITU
		'
		Me.TXT_GF_SALES_DAY_ARARIRITU.CanGrow = False
		Me.TXT_GF_SALES_DAY_ARARIRITU.DistinctField = ""
		Me.TXT_GF_SALES_DAY_ARARIRITU.Height = 0.1968504!
		Me.TXT_GF_SALES_DAY_ARARIRITU.Left = 7.086615!
		Me.TXT_GF_SALES_DAY_ARARIRITU.Name = "TXT_GF_SALES_DAY_ARARIRITU"
		Me.TXT_GF_SALES_DAY_ARARIRITU.OutputFormat = resources.GetString("TXT_GF_SALES_DAY_ARARIRITU.OutputFormat")
		Me.TXT_GF_SALES_DAY_ARARIRITU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TXT_GF_SALES_DAY_ARARIRITU.SummaryGroup = ""
		Me.TXT_GF_SALES_DAY_ARARIRITU.Text = "999.99%"
		Me.TXT_GF_SALES_DAY_ARARIRITU.Top = 0.0!
		Me.TXT_GF_SALES_DAY_ARARIRITU.Width = 0.472441!
		'
		'Label1
		'
		Me.Label1.Height = 0.1968504!
		Me.Label1.HyperLink = Nothing
		Me.Label1.Left = 0.01968503!
		Me.Label1.Name = "Label1"
		Me.Label1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label1.ShrinkToFit = True
		Me.Label1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; ddo-char-set: 128; ddo-shrink-to-fit: true"
		Me.Label1.Text = "総計"
		Me.Label1.Top = 0.0!
		Me.Label1.Width = 0.3149606!
		'
		'TextBox4
		'
		Me.TextBox4.CanGrow = False
		Me.TextBox4.DataField = "HIN_KBN"
		Me.TextBox4.DistinctField = ""
		Me.TextBox4.Height = 0.1968504!
		Me.TextBox4.Left = 0.01968503!
		Me.TextBox4.Name = "TextBox4"
		Me.TextBox4.OutputFormat = resources.GetString("TextBox4.OutputFormat")
		Me.TextBox4.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
	"lign: middle; ddo-char-set: 128"
		Me.TextBox4.SummaryGroup = ""
		Me.TextBox4.Text = "999"
		Me.TextBox4.Top = 0.0!
		Me.TextBox4.Width = 0.3149606!
		'
		'Label4
		'
		Me.Label4.Height = 0.1968504!
		Me.Label4.HyperLink = Nothing
		Me.Label4.Left = 0.3346457!
		Me.Label4.Name = "Label4"
		Me.Label4.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
		Me.Label4.ShrinkToFit = True
		Me.Label4.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
	"ign: middle; ddo-char-set: 128; ddo-shrink-to-fit: true"
		Me.Label4.Text = "集計"
		Me.Label4.Top = 0.0!
		Me.Label4.Width = 0.3149606!
		'
		'Line1
		'
		Me.Line1.Height = 0.0!
		Me.Line1.Left = 0.01968503!
		Me.Line1.LineWeight = 1.0!
		Me.Line1.Name = "Line1"
		Me.Line1.Top = 0.1968504!
		Me.Line1.Width = 7.539371!
		Me.Line1.X1 = 0.01968503!
		Me.Line1.X2 = 7.559055!
		Me.Line1.Y1 = 0.1968504!
		Me.Line1.Y2 = 0.1968504!
		'
		'Line2
		'
		Me.Line2.Height = 0.0!
		Me.Line2.Left = 0.01968504!
		Me.Line2.LineWeight = 1.0!
		Me.Line2.Name = "Line2"
		Me.Line2.Top = 0.0!
		Me.Line2.Width = 7.53937!
		Me.Line2.X1 = 0.01968504!
		Me.Line2.X2 = 7.559055!
		Me.Line2.Y1 = 0.0!
		Me.Line2.Y2 = 0.0!
		'
		'Line3
		'
		Me.Line3.Height = 0.0!
		Me.Line3.Left = 0.01968504!
		Me.Line3.LineWeight = 2.0!
		Me.Line3.Name = "Line3"
		Me.Line3.Top = 0.1968504!
		Me.Line3.Width = 7.53937!
		Me.Line3.X1 = 0.01968504!
		Me.Line3.X2 = 7.559055!
		Me.Line3.Y1 = 0.1968504!
		Me.Line3.Y2 = 0.1968504!
		'
		'Line4
		'
		Me.Line4.Height = 0.0!
		Me.Line4.Left = 0.01968504!
		Me.Line4.LineWeight = 2.0!
		Me.Line4.Name = "Line4"
		Me.Line4.Top = 0.0!
		Me.Line4.Width = 7.53937!
		Me.Line4.X1 = 0.01968504!
		Me.Line4.X2 = 7.559055!
		Me.Line4.Y1 = 0.0!
		Me.Line4.Y2 = 0.0!
		'
		'Line5
		'
		Me.Line5.Height = 0.0!
		Me.Line5.Left = 0.01968504!
		Me.Line5.LineWeight = 2.0!
		Me.Line5.Name = "Line5"
		Me.Line5.Top = 0.7874016!
		Me.Line5.Width = 7.65748!
		Me.Line5.X1 = 0.01968504!
		Me.Line5.X2 = 7.677166!
		Me.Line5.Y1 = 0.7874016!
		Me.Line5.Y2 = 0.7874016!
		'
		'Line6
		'
		Me.Line6.Height = 0.0!
		Me.Line6.Left = 0.01968504!
		Me.Line6.LineWeight = 2.0!
		Me.Line6.Name = "Line6"
		Me.Line6.Top = 0.984252!
		Me.Line6.Width = 7.53937!
		Me.Line6.X1 = 0.01968504!
		Me.Line6.X2 = 7.559055!
		Me.Line6.Y1 = 0.984252!
		Me.Line6.Y2 = 0.984252!
		'
		'rpt_CC_UK003_R01
		'
		Me.MasterReport = False
		Me.PageSettings.DefaultPaperSize = False
		Me.PageSettings.Margins.Bottom = 0.08!
		Me.PageSettings.Margins.Left = 0.2755905!
		Me.PageSettings.Margins.Right = 0.0!
		Me.PageSettings.Margins.Top = 0.1181102!
		Me.PageSettings.Orientation = GrapeCity.ActiveReports.Document.Section.PageOrientation.Portrait
		Me.PageSettings.PaperHeight = 11.69291!
		Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
		Me.PageSettings.PaperWidth = 8.267716!
		Me.PrintWidth = 7.637795!
		Me.Sections.Add(Me.ReportHeader1)
		Me.Sections.Add(Me.PageHeader)
		Me.Sections.Add(Me.GH_SALES_DAY)
		Me.Sections.Add(Me.GH_HIN_KBN)
		Me.Sections.Add(Me.GH_HINCD)
		Me.Sections.Add(Me.Detail)
		Me.Sections.Add(Me.GF_HINCD)
		Me.Sections.Add(Me.GF_HIN_KBN)
		Me.Sections.Add(Me.GF_SALES_DAY)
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
		CType(Me.Label59, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label63, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label65, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label66, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label67, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label68, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label69, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label70, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label73, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox34, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox50, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox51, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_ARARI, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox9, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_HIN_KBN_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_HIN_KBN_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_HIN_KBN_ARARI, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_HIN_KBN_ARARIRITU, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_SALES_DAY_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_SALES_DAY_SALES_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_SALES_DAY_ARARI, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TXT_GF_SALES_DAY_ARARIRITU, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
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
	Private WithEvents Label73 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label69 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label68 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label67 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label66 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label65 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label63 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label59 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents ReportHeader1 As GrapeCity.ActiveReports.SectionReportModel.ReportHeader
	Private WithEvents ReportFooter1 As GrapeCity.ActiveReports.SectionReportModel.ReportFooter
	Private WithEvents GH_HIN_KBN As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents TextBox2 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents GF_HIN_KBN As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents Label2 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Label3 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents TextBox1 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox34 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox3 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox50 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox51 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents GH_HINCD As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
 Private WithEvents GF_HINCD As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
 Private WithEvents Label70 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_SALES_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_ORIGINAL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox7 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_ARARI As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox9 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents GF_SALES_DAY As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
 Private WithEvents GH_SALES_DAY As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
 Private WithEvents TXT_GF_HIN_KBN_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_HIN_KBN_SALES_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_HIN_KBN_ORIGINAL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_HIN_KBN_ARARI As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_HIN_KBN_ARARIRITU As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_SALES_DAY_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_SALES_DAY_SALES_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_SALES_DAY_ORIGINAL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_SALES_DAY_ARARI As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_GF_SALES_DAY_ARARIRITU As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TextBox4 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label4 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line6 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line2 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line3 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line4 As GrapeCity.ActiveReports.SectionReportModel.Line
End Class
