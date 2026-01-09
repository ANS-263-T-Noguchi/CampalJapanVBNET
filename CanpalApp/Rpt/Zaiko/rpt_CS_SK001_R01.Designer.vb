<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CS_SK001_R01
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
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(rpt_CS_SK001_R01))
        Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
        Me.TXT_page_title = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_total_page = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_output_date = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_page_number = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_prg = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_JYUCYU_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign39 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign40 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_STOCK_SU = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line14 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.LBL_JYUCYU_1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label25 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label26 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_TARGET_DATE_FR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TARGET_DATE_TO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label5 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_outputUser = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_SYUKA_SOKO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line3 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
        Me.TXT_DTL_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_STOCK_SOKO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_STOCK_SOKO_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LIN_DTL = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_STOCK_SOKO_COUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_SIZE_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HIN_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SIZE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HINCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
        Me.GroupHeader1 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.Line2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.GroupFooter1 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.TXT_ROW_NUM = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_STOCK_SU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCYU_1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TARGET_DATE_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TARGET_DATE_TO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_STOCK_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_STOCK_SOKO_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_STOCK_SOKO_COUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_ROW_NUM, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_page_title, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.LBL_JYUCYU_DAY, Me.LBL_sign39, Me.LBL_sign40, Me.LBL_STOCK_SU, Me.Line14, Me.LBL_JYUCYU_1, Me.Label25, Me.Label26, Me.TXT_TARGET_DATE_FR, Me.TXT_TARGET_DATE_TO, Me.Label5, Me.TXT_outputUser, Me.LBL_SYUKA_SOKO, Me.Line3})
        Me.PageHeader.Height = 1.016944!
        Me.PageHeader.Name = "PageHeader"
        '
        'TXT_page_title
        '
        Me.TXT_page_title.Height = 0.3019685!
        Me.TXT_page_title.HyperLink = Nothing
        Me.TXT_page_title.Left = 4.138143!
        Me.TXT_page_title.Name = "TXT_page_title"
        Me.TXT_page_title.Style = "font-family: ＭＳ ゴシック; font-size: 14.25pt; font-weight: bold; text-align: left; ve" & _
    "rtical-align: middle"
        Me.TXT_page_title.Text = "デッドストック表"
        Me.TXT_page_title.Top = 0.09251969!
        Me.TXT_page_title.Width = 2.739417!
        '
        'LBL_sign11
        '
        Me.LBL_sign11.Height = 0.1574803!
        Me.LBL_sign11.HyperLink = Nothing
        Me.LBL_sign11.Left = 9.33819!
        Me.LBL_sign11.Name = "LBL_sign11"
        Me.LBL_sign11.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign11.Text = "ページ"
        Me.LBL_sign11.Top = 0.09251969!
        Me.LBL_sign11.Width = 0.5881892!
        '
        'LBL_sign14
        '
        Me.LBL_sign14.Height = 0.1574803!
        Me.LBL_sign14.HyperLink = Nothing
        Me.LBL_sign14.Left = 10.42717!
        Me.LBL_sign14.Name = "LBL_sign14"
        Me.LBL_sign14.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.LBL_sign14.Text = "/"
        Me.LBL_sign14.Top = 0.09251969!
        Me.LBL_sign14.Width = 0.1770833!
        '
        'TXT_total_page
        '
        Me.TXT_total_page.Height = 0.1574803!
        Me.TXT_total_page.Left = 10.60433!
        Me.TXT_total_page.Name = "TXT_total_page"
        Me.TXT_total_page.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.TXT_total_page.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
        Me.TXT_total_page.Text = "999"
        Me.TXT_total_page.Top = 0.09251969!
        Me.TXT_total_page.Width = 0.3133821!
        '
        'LBL_sign13
        '
        Me.LBL_sign13.Height = 0.1574803!
        Me.LBL_sign13.HyperLink = Nothing
        Me.LBL_sign13.Left = 9.33819!
        Me.LBL_sign13.Name = "LBL_sign13"
        Me.LBL_sign13.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign13.Text = "印刷者"
        Me.LBL_sign13.Top = 0.2370079!
        Me.LBL_sign13.Width = 0.5881892!
        '
        'TXT_output_date
        '
        Me.TXT_output_date.DistinctField = ""
        Me.TXT_output_date.Height = 0.1574803!
        Me.TXT_output_date.Left = 10.11378!
        Me.TXT_output_date.Name = "TXT_output_date"
        Me.TXT_output_date.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_output_date.SummaryGroup = ""
        Me.TXT_output_date.Text = "2015/08/12 11:25:36"
        Me.TXT_output_date.Top = 0.3944882!
        Me.TXT_output_date.Width = 1.261024!
        '
        'TXT_page_number
        '
        Me.TXT_page_number.Height = 0.1574803!
        Me.TXT_page_number.Left = 10.11378!
        Me.TXT_page_number.Name = "TXT_page_number"
        Me.TXT_page_number.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-align: middle; " & _
    "ddo-char-set: 128"
        Me.TXT_page_number.SummaryGroup = "GroupHeader1"
        Me.TXT_page_number.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.All
        Me.TXT_page_number.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.PageCount
        Me.TXT_page_number.Text = "999"
        Me.TXT_page_number.Top = 0.09251969!
        Me.TXT_page_number.Width = 0.3133821!
        '
        'TXT_prg
        '
        Me.TXT_prg.DataField = "出力プログラム"
        Me.TXT_prg.Height = 0.1574803!
        Me.TXT_prg.Left = 0.001181102!
        Me.TXT_prg.Name = "TXT_prg"
        Me.TXT_prg.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.TXT_prg.Text = "frm_CC_SK001_R01"
        Me.TXT_prg.Top = 0.09251969!
        Me.TXT_prg.Width = 1.198425!
        '
        'LBL_JYUCYU_DAY
        '
        Me.LBL_JYUCYU_DAY.DataField = ""
        Me.LBL_JYUCYU_DAY.Height = 0.1574803!
        Me.LBL_JYUCYU_DAY.HyperLink = Nothing
        Me.LBL_JYUCYU_DAY.Left = 0.0!
        Me.LBL_JYUCYU_DAY.Name = "LBL_JYUCYU_DAY"
        Me.LBL_JYUCYU_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_JYUCYU_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_JYUCYU_DAY.Text = "期間"
        Me.LBL_JYUCYU_DAY.Top = 0.5511811!
        Me.LBL_JYUCYU_DAY.Width = 0.6897641!
        '
        'LBL_sign39
        '
        Me.LBL_sign39.Height = 0.1574803!
        Me.LBL_sign39.HyperLink = Nothing
        Me.LBL_sign39.Left = 0.0!
        Me.LBL_sign39.Name = "LBL_sign39"
        Me.LBL_sign39.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign39.Text = "商品CD"
        Me.LBL_sign39.Top = 0.8!
        Me.LBL_sign39.Width = 0.7874016!
        '
        'LBL_sign40
        '
        Me.LBL_sign40.Height = 0.1574803!
        Me.LBL_sign40.HyperLink = Nothing
        Me.LBL_sign40.Left = 0.8!
        Me.LBL_sign40.Name = "LBL_sign40"
        Me.LBL_sign40.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign40.Text = "商品名"
        Me.LBL_sign40.Top = 0.8!
        Me.LBL_sign40.Width = 2.2!
        '
        'LBL_STOCK_SU
        '
        Me.LBL_STOCK_SU.DataField = ""
        Me.LBL_STOCK_SU.Height = 0.1574803!
        Me.LBL_STOCK_SU.HyperLink = Nothing
        Me.LBL_STOCK_SU.Left = 9.5!
        Me.LBL_STOCK_SU.Name = "LBL_STOCK_SU"
        Me.LBL_STOCK_SU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
    "lign: middle; ddo-char-set: 128"
        Me.LBL_STOCK_SU.Text = "在庫数量"
        Me.LBL_STOCK_SU.Top = 0.8!
        Me.LBL_STOCK_SU.Width = 0.9999999!
        '
        'Line14
        '
        Me.Line14.Height = 0.0!
        Me.Line14.Left = 0.001181102!
        Me.Line14.LineWeight = 1.0!
        Me.Line14.Name = "Line14"
        Me.Line14.Top = 0.7795276!
        Me.Line14.Width = 11.37362!
        Me.Line14.X1 = 0.001181102!
        Me.Line14.X2 = 11.3748!
        Me.Line14.Y1 = 0.7795276!
        Me.Line14.Y2 = 0.7795276!
        '
        'LBL_JYUCYU_1
        '
        Me.LBL_JYUCYU_1.DataField = ""
        Me.LBL_JYUCYU_1.Height = 0.1574803!
        Me.LBL_JYUCYU_1.HyperLink = Nothing
        Me.LBL_JYUCYU_1.Left = 1.4!
        Me.LBL_JYUCYU_1.Name = "LBL_JYUCYU_1"
        Me.LBL_JYUCYU_1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_JYUCYU_1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-" & _
    "align: middle; ddo-char-set: 128"
        Me.LBL_JYUCYU_1.Text = "～"
        Me.LBL_JYUCYU_1.Top = 0.5511811!
        Me.LBL_JYUCYU_1.Width = 0.2141731!
        '
        'Label25
        '
        Me.Label25.Height = 0.1574803!
        Me.Label25.HyperLink = Nothing
        Me.Label25.Left = 4.6!
        Me.Label25.Name = "Label25"
        Me.Label25.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label25.Text = "サイズ名"
        Me.Label25.Top = 0.8!
        Me.Label25.Width = 0.9999999!
        '
        'Label26
        '
        Me.Label26.Height = 0.1574803!
        Me.Label26.HyperLink = Nothing
        Me.Label26.Left = 5.6!
        Me.Label26.Name = "Label26"
        Me.Label26.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label26.Text = "色名"
        Me.Label26.Top = 0.8!
        Me.Label26.Width = 1.0!
        '
        'TXT_TARGET_DATE_FR
        '
        Me.TXT_TARGET_DATE_FR.CanGrow = False
        Me.TXT_TARGET_DATE_FR.DataField = "TARGET_DATE_FR"
        Me.TXT_TARGET_DATE_FR.DistinctField = ""
        Me.TXT_TARGET_DATE_FR.Height = 0.1574803!
        Me.TXT_TARGET_DATE_FR.Left = 0.689764!
        Me.TXT_TARGET_DATE_FR.Name = "TXT_TARGET_DATE_FR"
        Me.TXT_TARGET_DATE_FR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_TARGET_DATE_FR.SummaryGroup = ""
        Me.TXT_TARGET_DATE_FR.Text = "yyyy/MM/dd"
        Me.TXT_TARGET_DATE_FR.Top = 0.5511811!
        Me.TXT_TARGET_DATE_FR.Width = 0.7102361!
        '
        'TXT_TARGET_DATE_TO
        '
        Me.TXT_TARGET_DATE_TO.CanGrow = False
        Me.TXT_TARGET_DATE_TO.DataField = "TARGET_DATE_TO"
        Me.TXT_TARGET_DATE_TO.DistinctField = ""
        Me.TXT_TARGET_DATE_TO.Height = 0.1574803!
        Me.TXT_TARGET_DATE_TO.Left = 1.6!
        Me.TXT_TARGET_DATE_TO.Name = "TXT_TARGET_DATE_TO"
        Me.TXT_TARGET_DATE_TO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_TARGET_DATE_TO.SummaryGroup = ""
        Me.TXT_TARGET_DATE_TO.Text = "yyyy/MM/dd"
        Me.TXT_TARGET_DATE_TO.Top = 0.5511811!
        Me.TXT_TARGET_DATE_TO.Width = 0.7102361!
        '
        'Label5
        '
        Me.Label5.Height = 0.1574803!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 9.33819!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label5.Text = "印刷日時"
        Me.Label5.Top = 0.3944882!
        Me.Label5.Width = 0.5881891!
        '
        'TXT_outputUser
        '
        Me.TXT_outputUser.DistinctField = ""
        Me.TXT_outputUser.Height = 0.1574803!
        Me.TXT_outputUser.Left = 10.11378!
        Me.TXT_outputUser.Name = "TXT_outputUser"
        Me.TXT_outputUser.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_outputUser.SummaryGroup = ""
        Me.TXT_outputUser.Text = "XXXXXXXX"
        Me.TXT_outputUser.Top = 0.2370079!
        Me.TXT_outputUser.Width = 1.261024!
        '
        'LBL_SYUKA_SOKO
        '
        Me.LBL_SYUKA_SOKO.Height = 0.1574803!
        Me.LBL_SYUKA_SOKO.HyperLink = Nothing
        Me.LBL_SYUKA_SOKO.Left = 7.0!
        Me.LBL_SYUKA_SOKO.Name = "LBL_SYUKA_SOKO"
        Me.LBL_SYUKA_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_SOKO.Text = "在庫場所"
        Me.LBL_SYUKA_SOKO.Top = 0.8!
        Me.LBL_SYUKA_SOKO.Width = 1.000001!
        '
        'Line3
        '
        Me.Line3.Height = 0.0!
        Me.Line3.Left = 0.0!
        Me.Line3.LineWeight = 1.0!
        Me.Line3.Name = "Line3"
        Me.Line3.Top = 1.01!
        Me.Line3.Visible = False
        Me.Line3.Width = 11.365!
        Me.Line3.X1 = 0.0!
        Me.Line3.X2 = 11.365!
        Me.Line3.Y1 = 1.01!
        Me.Line3.Y2 = 1.01!
        '
        'Detail
        '
        Me.Detail.CanGrow = False
        Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_DTL_SURYO, Me.TXT_STOCK_SOKO, Me.TXT_STOCK_SOKO_NAME, Me.LIN_DTL, Me.TXT_STOCK_SOKO_COUNT, Me.Line5, Me.TXT_ROW_NUM})
        Me.Detail.Height = 0.1769444!
        Me.Detail.Name = "Detail"
        '
        'TXT_DTL_SURYO
        '
        Me.TXT_DTL_SURYO.CanGrow = False
        Me.TXT_DTL_SURYO.DataField = "STOCK_SU"
        Me.TXT_DTL_SURYO.DistinctField = ""
        Me.TXT_DTL_SURYO.Height = 0.1574803!
        Me.TXT_DTL_SURYO.Left = 9.5!
        Me.TXT_DTL_SURYO.Name = "TXT_DTL_SURYO"
        Me.TXT_DTL_SURYO.OutputFormat = resources.GetString("TXT_DTL_SURYO.OutputFormat")
        Me.TXT_DTL_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_SURYO.SummaryGroup = ""
        Me.TXT_DTL_SURYO.Text = "99,999"
        Me.TXT_DTL_SURYO.Top = 0.0!
        Me.TXT_DTL_SURYO.Width = 0.9999999!
        '
        'TXT_STOCK_SOKO
        '
        Me.TXT_STOCK_SOKO.CanGrow = False
        Me.TXT_STOCK_SOKO.DataField = "STOCK_SOKO"
        Me.TXT_STOCK_SOKO.DistinctField = ""
        Me.TXT_STOCK_SOKO.Height = 0.1574803!
        Me.TXT_STOCK_SOKO.Left = 7.0!
        Me.TXT_STOCK_SOKO.Name = "TXT_STOCK_SOKO"
        Me.TXT_STOCK_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_STOCK_SOKO.SummaryGroup = ""
        Me.TXT_STOCK_SOKO.Text = "99999"
        Me.TXT_STOCK_SOKO.Top = 0.0!
        Me.TXT_STOCK_SOKO.Width = 0.3149606!
        '
        'TXT_STOCK_SOKO_NAME
        '
        Me.TXT_STOCK_SOKO_NAME.CanGrow = False
        Me.TXT_STOCK_SOKO_NAME.DataField = "STOCK_SOKO_NAME"
        Me.TXT_STOCK_SOKO_NAME.DistinctField = ""
        Me.TXT_STOCK_SOKO_NAME.Height = 0.1574803!
        Me.TXT_STOCK_SOKO_NAME.Left = 7.314961!
        Me.TXT_STOCK_SOKO_NAME.Name = "TXT_STOCK_SOKO_NAME"
        Me.TXT_STOCK_SOKO_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_STOCK_SOKO_NAME.SummaryGroup = ""
        Me.TXT_STOCK_SOKO_NAME.Tag = ""
        Me.TXT_STOCK_SOKO_NAME.Text = "--------10--------20"
        Me.TXT_STOCK_SOKO_NAME.Top = 0.0!
        Me.TXT_STOCK_SOKO_NAME.Width = 1.68504!
        '
        'LIN_DTL
        '
        Me.LIN_DTL.Height = 0.0!
        Me.LIN_DTL.Left = 7.0!
        Me.LIN_DTL.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dot
        Me.LIN_DTL.LineWeight = 1.0!
        Me.LIN_DTL.Name = "LIN_DTL"
        Me.LIN_DTL.Top = 0.17!
        Me.LIN_DTL.Width = 4.375!
        Me.LIN_DTL.X1 = 7.0!
        Me.LIN_DTL.X2 = 11.375!
        Me.LIN_DTL.Y1 = 0.17!
        Me.LIN_DTL.Y2 = 0.17!
        '
        'TXT_STOCK_SOKO_COUNT
        '
        Me.TXT_STOCK_SOKO_COUNT.DataField = "_sys_stock_count"
        Me.TXT_STOCK_SOKO_COUNT.DistinctField = ""
        Me.TXT_STOCK_SOKO_COUNT.Height = 0.1574803!
        Me.TXT_STOCK_SOKO_COUNT.Left = 0.8000002!
        Me.TXT_STOCK_SOKO_COUNT.Name = "TXT_STOCK_SOKO_COUNT"
        Me.TXT_STOCK_SOKO_COUNT.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_STOCK_SOKO_COUNT.SummaryGroup = ""
        Me.TXT_STOCK_SOKO_COUNT.Text = "9"
        Me.TXT_STOCK_SOKO_COUNT.Top = 0.0!
        Me.TXT_STOCK_SOKO_COUNT.Visible = False
        Me.TXT_STOCK_SOKO_COUNT.Width = 0.2362205!
        '
        'Line5
        '
        Me.Line5.Height = 0.0!
        Me.Line5.Left = 0.0!
        Me.Line5.LineWeight = 1.0!
        Me.Line5.Name = "Line5"
        Me.Line5.Top = 0.17!
        Me.Line5.Visible = False
        Me.Line5.Width = 11.375!
        Me.Line5.X1 = 0.0!
        Me.Line5.X2 = 11.375!
        Me.Line5.Y1 = 0.17!
        Me.Line5.Y2 = 0.17!
        '
        'TXT_SIZE_NAME
        '
        Me.TXT_SIZE_NAME.CanGrow = False
        Me.TXT_SIZE_NAME.DataField = "SIZE_NAME"
        Me.TXT_SIZE_NAME.DistinctField = ""
        Me.TXT_SIZE_NAME.Height = 0.1574803!
        Me.TXT_SIZE_NAME.Left = 4.6!
        Me.TXT_SIZE_NAME.Name = "TXT_SIZE_NAME"
        Me.TXT_SIZE_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE_NAME.SummaryGroup = ""
        Me.TXT_SIZE_NAME.Text = "--------10----16"
        Me.TXT_SIZE_NAME.Top = 0.0!
        Me.TXT_SIZE_NAME.Width = 0.9999999!
        '
        'TXT_HIN_NAME
        '
        Me.TXT_HIN_NAME.CanGrow = False
        Me.TXT_HIN_NAME.DataField = "HIN_NAME"
        Me.TXT_HIN_NAME.DistinctField = ""
        Me.TXT_HIN_NAME.Height = 0.1574803!
        Me.TXT_HIN_NAME.Left = 0.8!
        Me.TXT_HIN_NAME.Name = "TXT_HIN_NAME"
        Me.TXT_HIN_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HIN_NAME.SummaryGroup = ""
        Me.TXT_HIN_NAME.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_HIN_NAME.Top = 0.0!
        Me.TXT_HIN_NAME.Width = 3.8!
        '
        'TXT_SIZE
        '
        Me.TXT_SIZE.CanGrow = False
        Me.TXT_SIZE.DataField = "SIZE"
        Me.TXT_SIZE.DistinctField = ""
        Me.TXT_SIZE.Height = 0.1574803!
        Me.TXT_SIZE.Left = 0.3937005!
        Me.TXT_SIZE.Name = "TXT_SIZE"
        Me.TXT_SIZE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE.SummaryGroup = ""
        Me.TXT_SIZE.Text = "99"
        Me.TXT_SIZE.Top = 0.0!
        Me.TXT_SIZE.Width = 0.1574804!
        '
        'TXT_HINCD
        '
        Me.TXT_HINCD.CanGrow = False
        Me.TXT_HINCD.DataField = "HINCD"
        Me.TXT_HINCD.DistinctField = ""
        Me.TXT_HINCD.Height = 0.1574803!
        Me.TXT_HINCD.Left = 0.0!
        Me.TXT_HINCD.Name = "TXT_HINCD"
        Me.TXT_HINCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HINCD.SummaryGroup = ""
        Me.TXT_HINCD.Text = "999999"
        Me.TXT_HINCD.Top = 0.0!
        Me.TXT_HINCD.Width = 0.3937007!
        '
        'TXT_COLOR
        '
        Me.TXT_COLOR.CanGrow = False
        Me.TXT_COLOR.DataField = "COLOR"
        Me.TXT_COLOR.DistinctField = ""
        Me.TXT_COLOR.Height = 0.1574803!
        Me.TXT_COLOR.Left = 0.5511815!
        Me.TXT_COLOR.Name = "TXT_COLOR"
        Me.TXT_COLOR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR.SummaryGroup = ""
        Me.TXT_COLOR.Text = "99"
        Me.TXT_COLOR.Top = 0.0!
        Me.TXT_COLOR.Width = 0.1574804!
        '
        'TXT_COLOR_NAME
        '
        Me.TXT_COLOR_NAME.CanGrow = False
        Me.TXT_COLOR_NAME.DataField = "COLOR_NAME"
        Me.TXT_COLOR_NAME.DistinctField = ""
        Me.TXT_COLOR_NAME.Height = 0.1574803!
        Me.TXT_COLOR_NAME.Left = 5.6!
        Me.TXT_COLOR_NAME.Name = "TXT_COLOR_NAME"
        Me.TXT_COLOR_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR_NAME.SummaryGroup = ""
        Me.TXT_COLOR_NAME.Text = "--------10----16"
        Me.TXT_COLOR_NAME.Top = 0.0!
        Me.TXT_COLOR_NAME.Width = 1.0!
        '
        'PageFooter
        '
        Me.PageFooter.Height = 0.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'GroupHeader1
        '
        Me.GroupHeader1.CanGrow = False
        Me.GroupHeader1.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_SIZE_NAME, Me.TXT_HIN_NAME, Me.TXT_SIZE, Me.TXT_HINCD, Me.TXT_COLOR, Me.TXT_COLOR_NAME, Me.Line2})
        Me.GroupHeader1.DataField = "_sys_hincd"
        Me.GroupHeader1.Height = 0.17!
        Me.GroupHeader1.Name = "GroupHeader1"
        Me.GroupHeader1.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPage
        Me.GroupHeader1.UnderlayNext = True
        '
        'Line2
        '
        Me.Line2.Height = 0.0!
        Me.Line2.Left = 0.0!
        Me.Line2.LineWeight = 1.0!
        Me.Line2.Name = "Line2"
        Me.Line2.Top = 0.0!
        Me.Line2.Width = 11.375!
        Me.Line2.X1 = 0.0!
        Me.Line2.X2 = 11.375!
        Me.Line2.Y1 = 0.0!
        Me.Line2.Y2 = 0.0!
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Height = 0.0!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'TXT_ROW_NUM
        '
        Me.TXT_ROW_NUM.DataField = "_sys_RowNum"
        Me.TXT_ROW_NUM.DistinctField = ""
        Me.TXT_ROW_NUM.Height = 0.1574803!
        Me.TXT_ROW_NUM.Left = 0.4!
        Me.TXT_ROW_NUM.Name = "TXT_ROW_NUM"
        Me.TXT_ROW_NUM.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_ROW_NUM.SummaryGroup = ""
        Me.TXT_ROW_NUM.Text = "9"
        Me.TXT_ROW_NUM.Top = 0.0!
        Me.TXT_ROW_NUM.Visible = False
        Me.TXT_ROW_NUM.Width = 0.2362205!
        '
        'rpt_CS_SK001_R01
        '
        Me.PageSettings.DefaultPaperSize = False
        Me.MasterReport = False
        Me.PageSettings.Margins.Bottom = 0.08!
        Me.PageSettings.Margins.Left = 0.1574803!
        Me.PageSettings.Margins.Right = 0.0!
        Me.PageSettings.Margins.Top = 0.1181102!
        Me.PageSettings.Orientation = GrapeCity.ActiveReports.Document.Section.PageOrientation.Landscape
        Me.PageSettings.PaperHeight = 11.69291!
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.PageSettings.PaperWidth = 8.267716!
        Me.PrintWidth = 11.5063!
        Me.Sections.Add(Me.PageHeader)
        Me.Sections.Add(Me.GroupHeader1)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.GroupFooter1)
        Me.Sections.Add(Me.PageFooter)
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
        CType(Me.LBL_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_STOCK_SU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_JYUCYU_1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TARGET_DATE_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TARGET_DATE_TO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_STOCK_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_STOCK_SOKO_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_STOCK_SOKO_COUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_ROW_NUM, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Private WithEvents TXT_page_number As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_sign14 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_total_page As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_page_title As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign13 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign11 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_output_date As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_prg As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_JYUCYU_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign39 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign40 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_STOCK_SU As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_SIZE_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HIN_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_SIZE As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HINCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COLOR As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line14 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents LBL_JYUCYU_1 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label25 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label26 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_COLOR_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_DTL_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LIN_DTL As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_TARGET_DATE_FR As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_TARGET_DATE_TO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label5 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_outputUser As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents GroupHeader1 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents GroupFooter1 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents LBL_SYUKA_SOKO As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_STOCK_SOKO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_STOCK_SOKO_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line3 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_STOCK_SOKO_COUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line2 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_ROW_NUM As GrapeCity.ActiveReports.SectionReportModel.TextBox
End Class
