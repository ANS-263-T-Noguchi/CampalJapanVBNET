<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CS_TN001_R02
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
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(rpt_CS_TN001_R02))
        Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
        Me.TXT_page_title = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_total_page = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_output_date = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_page_number = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_prg = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line14 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label5 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_outputUser = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_SYUKA_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label9 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_H_STOCK_BACD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_H_STOCK_BACD_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label8 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_H_INVENTORY_DAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label10 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_H_INVENTORY_UPDAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_H_INVENTORY_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign39 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign40 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label25 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label26 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line3 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
        Me.SHP_DTL_BKC = New GrapeCity.ActiveReports.SectionReportModel.Shape()
        Me.TXT_HIN_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SIZE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HINCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SIZE_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_帳簿入庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_帳簿出庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_帳簿調整数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_帳簿在庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_申告入庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_申告出庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_申告調整数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_申告在庫数 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_LOSS_SU = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_前月末在庫 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_AVERAGE_UNIT_PRICE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_LOSS_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line6 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line7 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line8 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line9 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line10 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line11 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line12 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line13 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line15 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line16 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line17 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line18 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line19 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line20 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line36 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line37 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
        Me.LBL_前月末在庫 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_入庫数 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_ロス数 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_出庫数 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_在庫数 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_調整数 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_納品日 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line4 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.GroupHeader1 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.Label2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label3 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line21 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line22 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line23 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line24 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line25 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line26 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line27 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line30 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line32 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line33 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line34 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label4 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label6 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line28 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line31 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line29 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line35 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label7 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.GroupFooter1 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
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
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_H_STOCK_BACD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_H_STOCK_BACD_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_H_INVENTORY_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_H_INVENTORY_UPDAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_H_INVENTORY_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_帳簿入庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_帳簿出庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_帳簿調整数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_帳簿在庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_申告入庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_申告出庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_申告調整数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_申告在庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_LOSS_SU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_前月末在庫, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_AVERAGE_UNIT_PRICE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_LOSS_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_前月末在庫, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_入庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_ロス数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_出庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_在庫数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_調整数, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_納品日, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_page_title, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.Line14, Me.Label5, Me.TXT_outputUser, Me.LBL_SYUKA_DAY, Me.Label9, Me.TXT_H_STOCK_BACD, Me.TXT_H_STOCK_BACD_NAME, Me.Label8, Me.LBL_H_INVENTORY_DAY, Me.Label10, Me.LBL_H_INVENTORY_UPDAY, Me.LBL_H_INVENTORY_NO})
        Me.PageHeader.Height = 0.78!
        Me.PageHeader.Name = "PageHeader"
        '
        'TXT_page_title
        '
        Me.TXT_page_title.Height = 0.3019685!
        Me.TXT_page_title.HyperLink = Nothing
        Me.TXT_page_title.Left = 4.0!
        Me.TXT_page_title.Name = "TXT_page_title"
        Me.TXT_page_title.Style = "font-family: ＭＳ ゴシック; font-size: 14.25pt; font-weight: bold; text-align: center; " & _
    "vertical-align: middle"
        Me.TXT_page_title.Text = "在庫棚卸表"
        Me.TXT_page_title.Top = 0.093!
        Me.TXT_page_title.Width = 3.500001!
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
        'Line14
        '
        Me.Line14.Height = 0.0!
        Me.Line14.Left = 0.0!
        Me.Line14.LineWeight = 1.0!
        Me.Line14.Name = "Line14"
        Me.Line14.Top = 0.7795276!
        Me.Line14.Width = 11.3748!
        Me.Line14.X1 = 0.0!
        Me.Line14.X2 = 11.3748!
        Me.Line14.Y1 = 0.7795276!
        Me.Line14.Y2 = 0.7795276!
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
        'LBL_SYUKA_DAY
        '
        Me.LBL_SYUKA_DAY.Height = 0.1574803!
        Me.LBL_SYUKA_DAY.HyperLink = Nothing
        Me.LBL_SYUKA_DAY.Left = 0.0!
        Me.LBL_SYUKA_DAY.Name = "LBL_SYUKA_DAY"
        Me.LBL_SYUKA_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_SYUKA_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_DAY.Text = "棚卸NO"
        Me.LBL_SYUKA_DAY.Top = 0.4!
        Me.LBL_SYUKA_DAY.Width = 0.6897641!
        '
        'Label9
        '
        Me.Label9.Height = 0.1574803!
        Me.Label9.HyperLink = Nothing
        Me.Label9.Left = 0.0!
        Me.Label9.Name = "Label9"
        Me.Label9.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label9.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label9.Text = "倉庫"
        Me.Label9.Top = 0.5574803!
        Me.Label9.Width = 0.6897641!
        '
        'TXT_H_STOCK_BACD
        '
        Me.TXT_H_STOCK_BACD.DataField = "STOCK_BACD"
        Me.TXT_H_STOCK_BACD.DistinctField = ""
        Me.TXT_H_STOCK_BACD.Height = 0.1574803!
        Me.TXT_H_STOCK_BACD.Left = 0.6999998!
        Me.TXT_H_STOCK_BACD.Name = "TXT_H_STOCK_BACD"
        Me.TXT_H_STOCK_BACD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_H_STOCK_BACD.SummaryGroup = ""
        Me.TXT_H_STOCK_BACD.Tag = ""
        Me.TXT_H_STOCK_BACD.Text = "XXX"
        Me.TXT_H_STOCK_BACD.Top = 0.5574803!
        Me.TXT_H_STOCK_BACD.Width = 0.3000002!
        '
        'TXT_H_STOCK_BACD_NAME
        '
        Me.TXT_H_STOCK_BACD_NAME.DataField = "STOCK_BA_NAME"
        Me.TXT_H_STOCK_BACD_NAME.DistinctField = ""
        Me.TXT_H_STOCK_BACD_NAME.Height = 0.1574803!
        Me.TXT_H_STOCK_BACD_NAME.Left = 1.0!
        Me.TXT_H_STOCK_BACD_NAME.Name = "TXT_H_STOCK_BACD_NAME"
        Me.TXT_H_STOCK_BACD_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_H_STOCK_BACD_NAME.SummaryGroup = ""
        Me.TXT_H_STOCK_BACD_NAME.Tag = ""
        Me.TXT_H_STOCK_BACD_NAME.Text = "--------10"
        Me.TXT_H_STOCK_BACD_NAME.Top = 0.5574803!
        Me.TXT_H_STOCK_BACD_NAME.Width = 1.920472!
        '
        'Label8
        '
        Me.Label8.Height = 0.1574803!
        Me.Label8.HyperLink = Nothing
        Me.Label8.Left = 3.55!
        Me.Label8.Name = "Label8"
        Me.Label8.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label8.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label8.Text = "棚卸日"
        Me.Label8.Top = 0.5574803!
        Me.Label8.Width = 0.6897641!
        '
        'LBL_H_INVENTORY_DAY
        '
        Me.LBL_H_INVENTORY_DAY.DataField = "INVENTORY_DAY"
        Me.LBL_H_INVENTORY_DAY.DistinctField = ""
        Me.LBL_H_INVENTORY_DAY.Height = 0.1574803!
        Me.LBL_H_INVENTORY_DAY.Left = 4.239764!
        Me.LBL_H_INVENTORY_DAY.Name = "LBL_H_INVENTORY_DAY"
        Me.LBL_H_INVENTORY_DAY.OutputFormat = resources.GetString("LBL_H_INVENTORY_DAY.OutputFormat")
        Me.LBL_H_INVENTORY_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_H_INVENTORY_DAY.SummaryGroup = ""
        Me.LBL_H_INVENTORY_DAY.Text = "yy/MM/dd"
        Me.LBL_H_INVENTORY_DAY.Top = 0.5574803!
        Me.LBL_H_INVENTORY_DAY.Width = 0.6897641!
        '
        'Label10
        '
        Me.Label10.Height = 0.157!
        Me.Label10.HyperLink = Nothing
        Me.Label10.Left = 6.4!
        Me.Label10.Name = "Label10"
        Me.Label10.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label10.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label10.Text = "棚卸確定更新日"
        Me.Label10.Top = 0.5574803!
        Me.Label10.Width = 1.035!
        '
        'LBL_H_INVENTORY_UPDAY
        '
        Me.LBL_H_INVENTORY_UPDAY.DataField = "INVENTORY_UPDAY"
        Me.LBL_H_INVENTORY_UPDAY.DistinctField = ""
        Me.LBL_H_INVENTORY_UPDAY.Height = 0.1574803!
        Me.LBL_H_INVENTORY_UPDAY.Left = 7.435!
        Me.LBL_H_INVENTORY_UPDAY.Name = "LBL_H_INVENTORY_UPDAY"
        Me.LBL_H_INVENTORY_UPDAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_H_INVENTORY_UPDAY.SummaryGroup = ""
        Me.LBL_H_INVENTORY_UPDAY.Text = "yy/MM/dd"
        Me.LBL_H_INVENTORY_UPDAY.Top = 0.5574803!
        Me.LBL_H_INVENTORY_UPDAY.Width = 0.6897641!
        '
        'LBL_H_INVENTORY_NO
        '
        Me.LBL_H_INVENTORY_NO.DataField = "INVENTORY_NO"
        Me.LBL_H_INVENTORY_NO.DistinctField = ""
        Me.LBL_H_INVENTORY_NO.Height = 0.1574803!
        Me.LBL_H_INVENTORY_NO.Left = 0.6999998!
        Me.LBL_H_INVENTORY_NO.Name = "LBL_H_INVENTORY_NO"
        Me.LBL_H_INVENTORY_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_H_INVENTORY_NO.SummaryGroup = ""
        Me.LBL_H_INVENTORY_NO.Tag = ""
        Me.LBL_H_INVENTORY_NO.Text = "99999"
        Me.LBL_H_INVENTORY_NO.Top = 0.4!
        Me.LBL_H_INVENTORY_NO.Width = 0.7000003!
        '
        'LBL_sign39
        '
        Me.LBL_sign39.Height = 0.1875!
        Me.LBL_sign39.HyperLink = Nothing
        Me.LBL_sign39.Left = 0.3!
        Me.LBL_sign39.Name = "LBL_sign39"
        Me.LBL_sign39.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.LBL_sign39.Text = "商品CD"
        Me.LBL_sign39.Top = 0.2!
        Me.LBL_sign39.Width = 0.5!
        '
        'LBL_sign40
        '
        Me.LBL_sign40.Height = 0.1875!
        Me.LBL_sign40.HyperLink = Nothing
        Me.LBL_sign40.Left = 1.4!
        Me.LBL_sign40.Name = "LBL_sign40"
        Me.LBL_sign40.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.LBL_sign40.Text = "商品名"
        Me.LBL_sign40.Top = 0.2!
        Me.LBL_sign40.Width = 4.3!
        '
        'Label25
        '
        Me.Label25.Height = 0.1875!
        Me.Label25.HyperLink = Nothing
        Me.Label25.Left = 1.4!
        Me.Label25.Name = "Label25"
        Me.Label25.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.Label25.Text = "サイズ名"
        Me.Label25.Top = 0.2!
        Me.Label25.Visible = False
        Me.Label25.Width = 2.15!
        '
        'Label26
        '
        Me.Label26.Height = 0.188!
        Me.Label26.HyperLink = Nothing
        Me.Label26.Left = 3.55!
        Me.Label26.Name = "Label26"
        Me.Label26.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.Label26.Text = "色名"
        Me.Label26.Top = 0.2!
        Me.Label26.Visible = False
        Me.Label26.Width = 2.15!
        '
        'Line3
        '
        Me.Line3.Height = 0.0!
        Me.Line3.Left = 0.0!
        Me.Line3.LineWeight = 1.0!
        Me.Line3.Name = "Line3"
        Me.Line3.Top = 0.407!
        Me.Line3.Width = 11.375!
        Me.Line3.X1 = 0.0!
        Me.Line3.X2 = 11.375!
        Me.Line3.Y1 = 0.407!
        Me.Line3.Y2 = 0.407!
        '
        'Detail
        '
        Me.Detail.CanGrow = False
        Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.SHP_DTL_BKC, Me.TXT_HIN_NAME, Me.TXT_SIZE, Me.TXT_HINCD, Me.TXT_COLOR, Me.TXT_SIZE_NAME, Me.TXT_COLOR_NAME, Me.TXT_帳簿入庫数, Me.TXT_帳簿出庫数, Me.TXT_帳簿調整数, Me.TXT_帳簿在庫数, Me.TXT_申告入庫数, Me.TXT_申告出庫数, Me.TXT_申告調整数, Me.TXT_申告在庫数, Me.TXT_LOSS_SU, Me.TXT_前月末在庫, Me.Line1, Me.TXT_AVERAGE_UNIT_PRICE, Me.TXT_LOSS_AMOUNT, Me.Line6, Me.Line7, Me.Line8, Me.Line9, Me.Line10, Me.Line11, Me.Line12, Me.Line13, Me.Line15, Me.Line16, Me.Line17, Me.Line18, Me.Line19, Me.Line20, Me.Line36, Me.Line37, Me.TXT_NO, Me.Line5})
        Me.Detail.Height = 0.407!
        Me.Detail.Name = "Detail"
        '
        'SHP_DTL_BKC
        '
        Me.SHP_DTL_BKC.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.SHP_DTL_BKC.Height = 0.188!
        Me.SHP_DTL_BKC.Left = 0.3!
        Me.SHP_DTL_BKC.LineColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.SHP_DTL_BKC.LineWeight = 0.0!
        Me.SHP_DTL_BKC.Name = "SHP_DTL_BKC"
        Me.SHP_DTL_BKC.RoundingRadius = New GrapeCity.ActiveReports.Controls.CornersRadius(10.0!, Nothing, Nothing, Nothing, Nothing)
        Me.SHP_DTL_BKC.Top = 0.0!
        Me.SHP_DTL_BKC.Width = 8.9!
        '
        'TXT_HIN_NAME
        '
        Me.TXT_HIN_NAME.CanGrow = False
        Me.TXT_HIN_NAME.DataField = "HIN_NAME"
        Me.TXT_HIN_NAME.DistinctField = ""
        Me.TXT_HIN_NAME.Height = 0.1875!
        Me.TXT_HIN_NAME.Left = 1.4!
        Me.TXT_HIN_NAME.Name = "TXT_HIN_NAME"
        Me.TXT_HIN_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HIN_NAME.SummaryGroup = ""
        Me.TXT_HIN_NAME.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_HIN_NAME.Top = 0.0!
        Me.TXT_HIN_NAME.Width = 3.7!
        '
        'TXT_SIZE
        '
        Me.TXT_SIZE.CanGrow = False
        Me.TXT_SIZE.DataField = "SIZE"
        Me.TXT_SIZE.DistinctField = ""
        Me.TXT_SIZE.Height = 0.1875!
        Me.TXT_SIZE.Left = 0.85!
        Me.TXT_SIZE.Name = "TXT_SIZE"
        Me.TXT_SIZE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE.SummaryGroup = ""
        Me.TXT_SIZE.Text = "99"
        Me.TXT_SIZE.Top = 0.0!
        Me.TXT_SIZE.Width = 0.2!
        '
        'TXT_HINCD
        '
        Me.TXT_HINCD.CanGrow = False
        Me.TXT_HINCD.DataField = "HINCD"
        Me.TXT_HINCD.DistinctField = ""
        Me.TXT_HINCD.Height = 0.1875!
        Me.TXT_HINCD.Left = 0.35!
        Me.TXT_HINCD.Name = "TXT_HINCD"
        Me.TXT_HINCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HINCD.SummaryGroup = ""
        Me.TXT_HINCD.Text = "999999"
        Me.TXT_HINCD.Top = 0.0!
        Me.TXT_HINCD.Width = 0.4!
        '
        'TXT_COLOR
        '
        Me.TXT_COLOR.CanGrow = False
        Me.TXT_COLOR.DataField = "COLOR"
        Me.TXT_COLOR.DistinctField = ""
        Me.TXT_COLOR.Height = 0.1875!
        Me.TXT_COLOR.Left = 1.15!
        Me.TXT_COLOR.Name = "TXT_COLOR"
        Me.TXT_COLOR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR.SummaryGroup = ""
        Me.TXT_COLOR.Text = "99"
        Me.TXT_COLOR.Top = 0.0!
        Me.TXT_COLOR.Width = 0.2!
        '
        'TXT_SIZE_NAME
        '
        Me.TXT_SIZE_NAME.CanGrow = False
        Me.TXT_SIZE_NAME.DataField = "SIZE_NAME"
        Me.TXT_SIZE_NAME.DistinctField = ""
        Me.TXT_SIZE_NAME.Height = 0.1875!
        Me.TXT_SIZE_NAME.Left = 1.4!
        Me.TXT_SIZE_NAME.Name = "TXT_SIZE_NAME"
        Me.TXT_SIZE_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE_NAME.SummaryGroup = ""
        Me.TXT_SIZE_NAME.Text = "--------10----16"
        Me.TXT_SIZE_NAME.Top = 0.2!
        Me.TXT_SIZE_NAME.Width = 0.9999999!
        '
        'TXT_COLOR_NAME
        '
        Me.TXT_COLOR_NAME.CanGrow = False
        Me.TXT_COLOR_NAME.DataField = "COLOR_NAME"
        Me.TXT_COLOR_NAME.DistinctField = ""
        Me.TXT_COLOR_NAME.Height = 0.1875!
        Me.TXT_COLOR_NAME.Left = 3.55!
        Me.TXT_COLOR_NAME.Name = "TXT_COLOR_NAME"
        Me.TXT_COLOR_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR_NAME.SummaryGroup = ""
        Me.TXT_COLOR_NAME.Text = "--------10----16"
        Me.TXT_COLOR_NAME.Top = 0.2!
        Me.TXT_COLOR_NAME.Width = 1.0!
        '
        'TXT_帳簿入庫数
        '
        Me.TXT_帳簿入庫数.DataField = "NYUKO_SU"
        Me.TXT_帳簿入庫数.Height = 0.1875!
        Me.TXT_帳簿入庫数.Left = 6.4!
        Me.TXT_帳簿入庫数.MultiLine = False
        Me.TXT_帳簿入庫数.Name = "TXT_帳簿入庫数"
        Me.TXT_帳簿入庫数.OutputFormat = resources.GetString("TXT_帳簿入庫数.OutputFormat")
        Me.TXT_帳簿入庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_帳簿入庫数.Text = "-9,999,999"
        Me.TXT_帳簿入庫数.Top = 0.0!
        Me.TXT_帳簿入庫数.Width = 0.6999998!
        '
        'TXT_帳簿出庫数
        '
        Me.TXT_帳簿出庫数.DataField = "SYUKO_SU"
        Me.TXT_帳簿出庫数.Height = 0.1875!
        Me.TXT_帳簿出庫数.Left = 7.1!
        Me.TXT_帳簿出庫数.MultiLine = False
        Me.TXT_帳簿出庫数.Name = "TXT_帳簿出庫数"
        Me.TXT_帳簿出庫数.OutputFormat = resources.GetString("TXT_帳簿出庫数.OutputFormat")
        Me.TXT_帳簿出庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_帳簿出庫数.Text = "-9,999,999"
        Me.TXT_帳簿出庫数.Top = 0.0!
        Me.TXT_帳簿出庫数.Width = 0.6999998!
        '
        'TXT_帳簿調整数
        '
        Me.TXT_帳簿調整数.DataField = "CYOSEI_SU"
        Me.TXT_帳簿調整数.Height = 0.1875!
        Me.TXT_帳簿調整数.Left = 7.8!
        Me.TXT_帳簿調整数.MultiLine = False
        Me.TXT_帳簿調整数.Name = "TXT_帳簿調整数"
        Me.TXT_帳簿調整数.OutputFormat = resources.GetString("TXT_帳簿調整数.OutputFormat")
        Me.TXT_帳簿調整数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_帳簿調整数.Text = "-9,999,999"
        Me.TXT_帳簿調整数.Top = 0.0!
        Me.TXT_帳簿調整数.Width = 0.6999998!
        '
        'TXT_帳簿在庫数
        '
        Me.TXT_帳簿在庫数.DataField = "STOCK_SU"
        Me.TXT_帳簿在庫数.Height = 0.1875!
        Me.TXT_帳簿在庫数.Left = 8.5!
        Me.TXT_帳簿在庫数.MultiLine = False
        Me.TXT_帳簿在庫数.Name = "TXT_帳簿在庫数"
        Me.TXT_帳簿在庫数.OutputFormat = resources.GetString("TXT_帳簿在庫数.OutputFormat")
        Me.TXT_帳簿在庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_帳簿在庫数.Text = "-9,999,999"
        Me.TXT_帳簿在庫数.Top = 0.0!
        Me.TXT_帳簿在庫数.Width = 0.6999998!
        '
        'TXT_申告入庫数
        '
        Me.TXT_申告入庫数.DataField = "S_NYUKO_SU"
        Me.TXT_申告入庫数.Height = 0.1875!
        Me.TXT_申告入庫数.Left = 6.4!
        Me.TXT_申告入庫数.MultiLine = False
        Me.TXT_申告入庫数.Name = "TXT_申告入庫数"
        Me.TXT_申告入庫数.OutputFormat = resources.GetString("TXT_申告入庫数.OutputFormat")
        Me.TXT_申告入庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_申告入庫数.Text = "-9,999,999"
        Me.TXT_申告入庫数.Top = 0.2!
        Me.TXT_申告入庫数.Width = 0.6999998!
        '
        'TXT_申告出庫数
        '
        Me.TXT_申告出庫数.DataField = "S_SYUKO_SU"
        Me.TXT_申告出庫数.Height = 0.1875!
        Me.TXT_申告出庫数.Left = 7.1!
        Me.TXT_申告出庫数.MultiLine = False
        Me.TXT_申告出庫数.Name = "TXT_申告出庫数"
        Me.TXT_申告出庫数.OutputFormat = resources.GetString("TXT_申告出庫数.OutputFormat")
        Me.TXT_申告出庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_申告出庫数.Text = "-9,999,999"
        Me.TXT_申告出庫数.Top = 0.2!
        Me.TXT_申告出庫数.Width = 0.6999998!
        '
        'TXT_申告調整数
        '
        Me.TXT_申告調整数.DataField = "S_CYOSEI_SU"
        Me.TXT_申告調整数.Height = 0.1875!
        Me.TXT_申告調整数.Left = 7.8!
        Me.TXT_申告調整数.MultiLine = False
        Me.TXT_申告調整数.Name = "TXT_申告調整数"
        Me.TXT_申告調整数.OutputFormat = resources.GetString("TXT_申告調整数.OutputFormat")
        Me.TXT_申告調整数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_申告調整数.Text = "-9,999,999"
        Me.TXT_申告調整数.Top = 0.2!
        Me.TXT_申告調整数.Width = 0.6999998!
        '
        'TXT_申告在庫数
        '
        Me.TXT_申告在庫数.DataField = "INVENTORY_SU"
        Me.TXT_申告在庫数.Height = 0.1875!
        Me.TXT_申告在庫数.Left = 8.5!
        Me.TXT_申告在庫数.MultiLine = False
        Me.TXT_申告在庫数.Name = "TXT_申告在庫数"
        Me.TXT_申告在庫数.OutputFormat = resources.GetString("TXT_申告在庫数.OutputFormat")
        Me.TXT_申告在庫数.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_申告在庫数.Text = "-9,999,999"
        Me.TXT_申告在庫数.Top = 0.2!
        Me.TXT_申告在庫数.Width = 0.6999998!
        '
        'TXT_LOSS_SU
        '
        Me.TXT_LOSS_SU.DataField = "LOSS_SU"
        Me.TXT_LOSS_SU.DistinctField = ""
        Me.TXT_LOSS_SU.Height = 0.1875!
        Me.TXT_LOSS_SU.Left = 9.200001!
        Me.TXT_LOSS_SU.MultiLine = False
        Me.TXT_LOSS_SU.Name = "TXT_LOSS_SU"
        Me.TXT_LOSS_SU.OutputFormat = resources.GetString("TXT_LOSS_SU.OutputFormat")
        Me.TXT_LOSS_SU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: bottom; ddo-char-set: 128"
        Me.TXT_LOSS_SU.SummaryGroup = ""
        Me.TXT_LOSS_SU.Text = "-9,999,999"
        Me.TXT_LOSS_SU.Top = 0.0!
        Me.TXT_LOSS_SU.Width = 0.6999998!
        '
        'TXT_前月末在庫
        '
        Me.TXT_前月末在庫.DataField = "ZENKAI_STOCK_SU"
        Me.TXT_前月末在庫.Height = 0.1875!
        Me.TXT_前月末在庫.Left = 5.7!
        Me.TXT_前月末在庫.MultiLine = False
        Me.TXT_前月末在庫.Name = "TXT_前月末在庫"
        Me.TXT_前月末在庫.OutputFormat = resources.GetString("TXT_前月末在庫.OutputFormat")
        Me.TXT_前月末在庫.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: botto" & _
    "m; ddo-char-set: 128"
        Me.TXT_前月末在庫.Text = "-9,999,999"
        Me.TXT_前月末在庫.Top = 0.0!
        Me.TXT_前月末在庫.Width = 0.6999998!
        '
        'Line1
        '
        Me.Line1.Height = 0.0!
        Me.Line1.Left = 6.4!
        Me.Line1.LineWeight = 0.5!
        Me.Line1.Name = "Line1"
        Me.Line1.Top = 0.2!
        Me.Line1.Visible = False
        Me.Line1.Width = 2.8!
        Me.Line1.X1 = 6.4!
        Me.Line1.X2 = 9.2!
        Me.Line1.Y1 = 0.2!
        Me.Line1.Y2 = 0.2!
        '
        'TXT_AVERAGE_UNIT_PRICE
        '
        Me.TXT_AVERAGE_UNIT_PRICE.DataField = "AVERAGE_UNIT_PRICE"
        Me.TXT_AVERAGE_UNIT_PRICE.DistinctField = ""
        Me.TXT_AVERAGE_UNIT_PRICE.Height = 0.1875!
        Me.TXT_AVERAGE_UNIT_PRICE.Left = 9.900001!
        Me.TXT_AVERAGE_UNIT_PRICE.MultiLine = False
        Me.TXT_AVERAGE_UNIT_PRICE.Name = "TXT_AVERAGE_UNIT_PRICE"
        Me.TXT_AVERAGE_UNIT_PRICE.OutputFormat = resources.GetString("TXT_AVERAGE_UNIT_PRICE.OutputFormat")
        Me.TXT_AVERAGE_UNIT_PRICE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: bottom; ddo-char-set: 128"
        Me.TXT_AVERAGE_UNIT_PRICE.SummaryGroup = ""
        Me.TXT_AVERAGE_UNIT_PRICE.Text = "-9,999,999"
        Me.TXT_AVERAGE_UNIT_PRICE.Top = 0.0!
        Me.TXT_AVERAGE_UNIT_PRICE.Width = 0.7!
        '
        'TXT_LOSS_AMOUNT
        '
        Me.TXT_LOSS_AMOUNT.DataField = "LOSS_AMOUNT"
        Me.TXT_LOSS_AMOUNT.DistinctField = ""
        Me.TXT_LOSS_AMOUNT.Height = 0.1875!
        Me.TXT_LOSS_AMOUNT.Left = 10.6!
        Me.TXT_LOSS_AMOUNT.MultiLine = False
        Me.TXT_LOSS_AMOUNT.Name = "TXT_LOSS_AMOUNT"
        Me.TXT_LOSS_AMOUNT.OutputFormat = resources.GetString("TXT_LOSS_AMOUNT.OutputFormat")
        Me.TXT_LOSS_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: bottom; ddo-char-set: 128"
        Me.TXT_LOSS_AMOUNT.SummaryGroup = ""
        Me.TXT_LOSS_AMOUNT.Text = "-9,999,999"
        Me.TXT_LOSS_AMOUNT.Top = 0.0!
        Me.TXT_LOSS_AMOUNT.Width = 0.7749996!
        '
        'Line6
        '
        Me.Line6.AnchorBottom = True
        Me.Line6.Height = 0.407!
        Me.Line6.Left = 0.0!
        Me.Line6.LineWeight = 1.0!
        Me.Line6.Name = "Line6"
        Me.Line6.Top = 0.0!
        Me.Line6.Width = 0.0001907349!
        Me.Line6.X1 = 0.0001907349!
        Me.Line6.X2 = 0.0!
        Me.Line6.Y1 = 0.0!
        Me.Line6.Y2 = 0.407!
        '
        'Line7
        '
        Me.Line7.AnchorBottom = True
        Me.Line7.Height = 0.407!
        Me.Line7.Left = 0.2998095!
        Me.Line7.LineWeight = 1.0!
        Me.Line7.Name = "Line7"
        Me.Line7.Top = 0.0!
        Me.Line7.Width = 0.0001907051!
        Me.Line7.X1 = 0.3000002!
        Me.Line7.X2 = 0.2998095!
        Me.Line7.Y1 = 0.0!
        Me.Line7.Y2 = 0.407!
        '
        'Line8
        '
        Me.Line8.AnchorBottom = True
        Me.Line8.Height = 0.407!
        Me.Line8.Left = 0.7998094!
        Me.Line8.LineWeight = 1.0!
        Me.Line8.Name = "Line8"
        Me.Line8.Top = 0.0!
        Me.Line8.Width = 0.0001906157!
        Me.Line8.X1 = 0.8!
        Me.Line8.X2 = 0.7998094!
        Me.Line8.Y1 = 0.0!
        Me.Line8.Y2 = 0.407!
        '
        'Line9
        '
        Me.Line9.AnchorBottom = True
        Me.Line9.Height = 0.407!
        Me.Line9.Left = 1.09981!
        Me.Line9.LineWeight = 1.0!
        Me.Line9.Name = "Line9"
        Me.Line9.Top = 0.0!
        Me.Line9.Width = 0.0001900196!
        Me.Line9.X1 = 1.1!
        Me.Line9.X2 = 1.09981!
        Me.Line9.Y1 = 0.0!
        Me.Line9.Y2 = 0.407!
        '
        'Line10
        '
        Me.Line10.AnchorBottom = True
        Me.Line10.Height = 0.407!
        Me.Line10.Left = 1.39981!
        Me.Line10.LineWeight = 1.0!
        Me.Line10.Name = "Line10"
        Me.Line10.Top = 0.0!
        Me.Line10.Width = 0.0001900196!
        Me.Line10.X1 = 1.4!
        Me.Line10.X2 = 1.39981!
        Me.Line10.Y1 = 0.0!
        Me.Line10.Y2 = 0.407!
        '
        'Line11
        '
        Me.Line11.AnchorBottom = True
        Me.Line11.Height = 0.407!
        Me.Line11.Left = 10.59981!
        Me.Line11.LineWeight = 1.0!
        Me.Line11.Name = "Line11"
        Me.Line11.Top = 0.0!
        Me.Line11.Width = 0.0001907349!
        Me.Line11.X1 = 10.6!
        Me.Line11.X2 = 10.59981!
        Me.Line11.Y1 = 0.0!
        Me.Line11.Y2 = 0.407!
        '
        'Line12
        '
        Me.Line12.AnchorBottom = True
        Me.Line12.Height = 0.407!
        Me.Line12.Left = 6.399809!
        Me.Line12.LineWeight = 1.0!
        Me.Line12.Name = "Line12"
        Me.Line12.Top = 0.0!
        Me.Line12.Width = 0.0001912117!
        Me.Line12.X1 = 6.4!
        Me.Line12.X2 = 6.399809!
        Me.Line12.Y1 = 0.0!
        Me.Line12.Y2 = 0.407!
        '
        'Line13
        '
        Me.Line13.AnchorBottom = True
        Me.Line13.Height = 0.407!
        Me.Line13.Left = 7.09981!
        Me.Line13.LineWeight = 1.0!
        Me.Line13.Name = "Line13"
        Me.Line13.Top = 0.0!
        Me.Line13.Width = 0.0001897812!
        Me.Line13.X1 = 7.1!
        Me.Line13.X2 = 7.09981!
        Me.Line13.Y1 = 0.0!
        Me.Line13.Y2 = 0.407!
        '
        'Line15
        '
        Me.Line15.AnchorBottom = True
        Me.Line15.Height = 0.407!
        Me.Line15.Left = 7.799809!
        Me.Line15.LineWeight = 1.0!
        Me.Line15.Name = "Line15"
        Me.Line15.Top = 0.0!
        Me.Line15.Width = 0.0001912117!
        Me.Line15.X1 = 7.8!
        Me.Line15.X2 = 7.799809!
        Me.Line15.Y1 = 0.0!
        Me.Line15.Y2 = 0.407!
        '
        'Line16
        '
        Me.Line16.AnchorBottom = True
        Me.Line16.Height = 0.407!
        Me.Line16.Left = 8.499809!
        Me.Line16.LineWeight = 1.0!
        Me.Line16.Name = "Line16"
        Me.Line16.Top = 0.0!
        Me.Line16.Width = 0.0001907349!
        Me.Line16.X1 = 8.5!
        Me.Line16.X2 = 8.499809!
        Me.Line16.Y1 = 0.0!
        Me.Line16.Y2 = 0.407!
        '
        'Line17
        '
        Me.Line17.AnchorBottom = True
        Me.Line17.Height = 0.407!
        Me.Line17.Left = 9.19981!
        Me.Line17.LineWeight = 1.0!
        Me.Line17.Name = "Line17"
        Me.Line17.Top = 0.0!
        Me.Line17.Width = 0.0001907349!
        Me.Line17.X1 = 9.200001!
        Me.Line17.X2 = 9.19981!
        Me.Line17.Y1 = 0.0!
        Me.Line17.Y2 = 0.407!
        '
        'Line18
        '
        Me.Line18.AnchorBottom = True
        Me.Line18.Height = 0.407!
        Me.Line18.Left = 9.89981!
        Me.Line18.LineWeight = 1.0!
        Me.Line18.Name = "Line18"
        Me.Line18.Top = 0.0!
        Me.Line18.Width = 0.0001907349!
        Me.Line18.X1 = 9.900001!
        Me.Line18.X2 = 9.89981!
        Me.Line18.Y1 = 0.0!
        Me.Line18.Y2 = 0.407!
        '
        'Line19
        '
        Me.Line19.AnchorBottom = True
        Me.Line19.Height = 0.407!
        Me.Line19.Left = 5.69981!
        Me.Line19.LineWeight = 1.0!
        Me.Line19.Name = "Line19"
        Me.Line19.Top = 0.0!
        Me.Line19.Width = 0.0001897812!
        Me.Line19.X1 = 5.7!
        Me.Line19.X2 = 5.69981!
        Me.Line19.Y1 = 0.0!
        Me.Line19.Y2 = 0.407!
        '
        'Line20
        '
        Me.Line20.AnchorBottom = True
        Me.Line20.Height = 0.407!
        Me.Line20.Left = 11.375!
        Me.Line20.LineWeight = 1.0!
        Me.Line20.Name = "Line20"
        Me.Line20.Top = 0.0!
        Me.Line20.Width = 0.0!
        Me.Line20.X1 = 11.375!
        Me.Line20.X2 = 11.375!
        Me.Line20.Y1 = 0.0!
        Me.Line20.Y2 = 0.407!
        '
        'Line36
        '
        Me.Line36.AnchorBottom = True
        Me.Line36.Height = 0.2104723!
        Me.Line36.Left = 3.55!
        Me.Line36.LineWeight = 1.0!
        Me.Line36.Name = "Line36"
        Me.Line36.Top = 0.2!
        Me.Line36.Visible = False
        Me.Line36.Width = 0.0!
        Me.Line36.X1 = 3.55!
        Me.Line36.X2 = 3.55!
        Me.Line36.Y1 = 0.2!
        Me.Line36.Y2 = 0.4104723!
        '
        'Line37
        '
        Me.Line37.Height = 0.0!
        Me.Line37.Left = 1.4!
        Me.Line37.LineWeight = 0.5!
        Me.Line37.Name = "Line37"
        Me.Line37.Top = 0.2!
        Me.Line37.Visible = False
        Me.Line37.Width = 4.3!
        Me.Line37.X1 = 1.4!
        Me.Line37.X2 = 5.7!
        Me.Line37.Y1 = 0.2!
        Me.Line37.Y2 = 0.2!
        '
        'TXT_NO
        '
        Me.TXT_NO.DataField = "DTL_NO"
        Me.TXT_NO.DistinctField = ""
        Me.TXT_NO.Height = 0.1875!
        Me.TXT_NO.Left = 0.0!
        Me.TXT_NO.Name = "TXT_NO"
        Me.TXT_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_NO.Text = "9999"
        Me.TXT_NO.Top = 0.0!
        Me.TXT_NO.Width = 0.3!
        '
        'Line5
        '
        Me.Line5.AnchorBottom = True
        Me.Line5.Height = 0.0!
        Me.Line5.Left = 0.0!
        Me.Line5.LineWeight = 1.0!
        Me.Line5.Name = "Line5"
        Me.Line5.Top = 0.407!
        Me.Line5.Width = 11.375!
        Me.Line5.X1 = 0.0!
        Me.Line5.X2 = 11.375!
        Me.Line5.Y1 = 0.407!
        Me.Line5.Y2 = 0.407!
        '
        'PageFooter
        '
        Me.PageFooter.Height = 0.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'LBL_前月末在庫
        '
        Me.LBL_前月末在庫.Height = 0.1875!
        Me.LBL_前月末在庫.HyperLink = Nothing
        Me.LBL_前月末在庫.Left = 5.7!
        Me.LBL_前月末在庫.Name = "LBL_前月末在庫"
        Me.LBL_前月末在庫.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.LBL_前月末在庫.Text = "棚卸日在庫"
        Me.LBL_前月末在庫.Top = 0.2!
        Me.LBL_前月末在庫.Width = 0.6999998!
        '
        'LBL_入庫数
        '
        Me.LBL_入庫数.Height = 0.1875!
        Me.LBL_入庫数.HyperLink = Nothing
        Me.LBL_入庫数.Left = 6.4!
        Me.LBL_入庫数.Name = "LBL_入庫数"
        Me.LBL_入庫数.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.LBL_入庫数.Text = "入庫数"
        Me.LBL_入庫数.Top = 0.2!
        Me.LBL_入庫数.Width = 0.7000003!
        '
        'LBL_ロス数
        '
        Me.LBL_ロス数.Height = 0.3875!
        Me.LBL_ロス数.HyperLink = Nothing
        Me.LBL_ロス数.Left = 9.200001!
        Me.LBL_ロス数.Name = "LBL_ロス数"
        Me.LBL_ロス数.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 1"
        Me.LBL_ロス数.Text = "ロス数"
        Me.LBL_ロス数.Top = 0.0!
        Me.LBL_ロス数.Width = 0.7000008!
        '
        'Label1
        '
        Me.Label1.Height = 0.1875!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 6.4!
        Me.Label1.Name = "Label1"
        Me.Label1.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.Label1.Text = "上段:帳簿数　下段:申告数・実棚数"
        Me.Label1.Top = 0.0!
        Me.Label1.Width = 2.800001!
        '
        'LBL_出庫数
        '
        Me.LBL_出庫数.Height = 0.1875!
        Me.LBL_出庫数.HyperLink = Nothing
        Me.LBL_出庫数.Left = 7.1!
        Me.LBL_出庫数.Name = "LBL_出庫数"
        Me.LBL_出庫数.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.LBL_出庫数.Text = "出庫数"
        Me.LBL_出庫数.Top = 0.2!
        Me.LBL_出庫数.Width = 0.7000003!
        '
        'LBL_在庫数
        '
        Me.LBL_在庫数.Height = 0.1875!
        Me.LBL_在庫数.HyperLink = Nothing
        Me.LBL_在庫数.Left = 8.500001!
        Me.LBL_在庫数.Name = "LBL_在庫数"
        Me.LBL_在庫数.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.LBL_在庫数.Text = "在庫数"
        Me.LBL_在庫数.Top = 0.2!
        Me.LBL_在庫数.Width = 0.7000003!
        '
        'LBL_調整数
        '
        Me.LBL_調整数.Height = 0.1875!
        Me.LBL_調整数.HyperLink = Nothing
        Me.LBL_調整数.Left = 7.800001!
        Me.LBL_調整数.Name = "LBL_調整数"
        Me.LBL_調整数.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.LBL_調整数.Text = "調整数"
        Me.LBL_調整数.Top = 0.2!
        Me.LBL_調整数.Width = 0.7000003!
        '
        'TXT_納品日
        '
        Me.TXT_納品日.DataField = "ZENKAIMATU"
        Me.TXT_納品日.Height = 0.1875!
        Me.TXT_納品日.Left = 5.7!
        Me.TXT_納品日.Name = "TXT_納品日"
        Me.TXT_納品日.OutputFormat = resources.GetString("TXT_納品日.OutputFormat")
        Me.TXT_納品日.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: bottom;" & _
    " ddo-char-set: 1"
        Me.TXT_納品日.Text = "yy/MM/dd"
        Me.TXT_納品日.Top = 0.0!
        Me.TXT_納品日.Width = 0.6999998!
        '
        'Line4
        '
        Me.Line4.Height = 0.0!
        Me.Line4.Left = 6.4!
        Me.Line4.LineWeight = 0.5!
        Me.Line4.Name = "Line4"
        Me.Line4.Top = 0.2!
        Me.Line4.Width = 2.800001!
        Me.Line4.X1 = 6.4!
        Me.Line4.X2 = 9.200001!
        Me.Line4.Y1 = 0.2!
        Me.Line4.Y2 = 0.2!
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.LBL_前月末在庫, Me.LBL_入庫数, Me.LBL_ロス数, Me.Label1, Me.LBL_出庫数, Me.LBL_在庫数, Me.LBL_調整数, Me.TXT_納品日, Me.Line4, Me.LBL_sign40, Me.LBL_sign39, Me.Label25, Me.Label26, Me.Label2, Me.Label3, Me.Line2, Me.Line21, Me.Line22, Me.Line23, Me.Line24, Me.Line25, Me.Line26, Me.Line27, Me.Line30, Me.Line32, Me.Line33, Me.Line34, Me.Label4, Me.Label6, Me.Line28, Me.Line31, Me.Line29, Me.Line35, Me.Label7, Me.Line3})
        Me.GroupHeader1.DataField = "INVENTORY_NO"
        Me.GroupHeader1.Height = 0.407!
        Me.GroupHeader1.Name = "GroupHeader1"
        Me.GroupHeader1.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPage
        '
        'Label2
        '
        Me.Label2.Height = 0.3875!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 9.900001!
        Me.Label2.Name = "Label2"
        Me.Label2.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 1"
        Me.Label2.Text = "原単価"
        Me.Label2.Top = 0.0!
        Me.Label2.Width = 0.6999997!
        '
        'Label3
        '
        Me.Label3.Height = 0.3875!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 10.6!
        Me.Label3.Name = "Label3"
        Me.Label3.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 1"
        Me.Label3.Text = "ロス金額"
        Me.Label3.Top = 0.0!
        Me.Label3.Width = 0.7749996!
        '
        'Line2
        '
        Me.Line2.AnchorBottom = True
        Me.Line2.Height = 0.4!
        Me.Line2.Left = 0.0!
        Me.Line2.LineWeight = 1.0!
        Me.Line2.Name = "Line2"
        Me.Line2.Top = 0.0!
        Me.Line2.Width = 0.00019072!
        Me.Line2.X1 = 0.00019072!
        Me.Line2.X2 = 0.0!
        Me.Line2.Y1 = 0.0!
        Me.Line2.Y2 = 0.4!
        '
        'Line21
        '
        Me.Line21.AnchorBottom = True
        Me.Line21.Height = 0.407!
        Me.Line21.Left = 11.375!
        Me.Line21.LineWeight = 1.0!
        Me.Line21.Name = "Line21"
        Me.Line21.Top = 0.0!
        Me.Line21.Width = 0.0!
        Me.Line21.X1 = 11.375!
        Me.Line21.X2 = 11.375!
        Me.Line21.Y1 = 0.0!
        Me.Line21.Y2 = 0.407!
        '
        'Line22
        '
        Me.Line22.AnchorBottom = True
        Me.Line22.Height = 0.407!
        Me.Line22.Left = 10.6!
        Me.Line22.LineWeight = 1.0!
        Me.Line22.Name = "Line22"
        Me.Line22.Top = 0.0!
        Me.Line22.Width = 0.0!
        Me.Line22.X1 = 10.6!
        Me.Line22.X2 = 10.6!
        Me.Line22.Y1 = 0.0!
        Me.Line22.Y2 = 0.407!
        '
        'Line23
        '
        Me.Line23.AnchorBottom = True
        Me.Line23.Height = 0.407!
        Me.Line23.Left = 9.900001!
        Me.Line23.LineWeight = 1.0!
        Me.Line23.Name = "Line23"
        Me.Line23.Top = 0.0!
        Me.Line23.Width = 0.0!
        Me.Line23.X1 = 9.900001!
        Me.Line23.X2 = 9.900001!
        Me.Line23.Y1 = 0.0!
        Me.Line23.Y2 = 0.407!
        '
        'Line24
        '
        Me.Line24.AnchorBottom = True
        Me.Line24.Height = 0.407!
        Me.Line24.Left = 9.200001!
        Me.Line24.LineWeight = 1.0!
        Me.Line24.Name = "Line24"
        Me.Line24.Top = 0.0!
        Me.Line24.Width = 0.0!
        Me.Line24.X1 = 9.200001!
        Me.Line24.X2 = 9.200001!
        Me.Line24.Y1 = 0.0!
        Me.Line24.Y2 = 0.407!
        '
        'Line25
        '
        Me.Line25.AnchorBottom = True
        Me.Line25.Height = 0.407!
        Me.Line25.Left = 6.4!
        Me.Line25.LineWeight = 1.0!
        Me.Line25.Name = "Line25"
        Me.Line25.Top = 0.0!
        Me.Line25.Width = 0.0!
        Me.Line25.X1 = 6.4!
        Me.Line25.X2 = 6.4!
        Me.Line25.Y1 = 0.0!
        Me.Line25.Y2 = 0.407!
        '
        'Line26
        '
        Me.Line26.AnchorBottom = True
        Me.Line26.Height = 0.407!
        Me.Line26.Left = 5.7!
        Me.Line26.LineWeight = 1.0!
        Me.Line26.Name = "Line26"
        Me.Line26.Top = 0.0!
        Me.Line26.Width = 0.0!
        Me.Line26.X1 = 5.7!
        Me.Line26.X2 = 5.7!
        Me.Line26.Y1 = 0.0!
        Me.Line26.Y2 = 0.407!
        '
        'Line27
        '
        Me.Line27.AnchorBottom = True
        Me.Line27.Height = 0.407!
        Me.Line27.Left = 1.4!
        Me.Line27.LineWeight = 1.0!
        Me.Line27.Name = "Line27"
        Me.Line27.Top = 0.0!
        Me.Line27.Width = 0.0!
        Me.Line27.X1 = 1.4!
        Me.Line27.X2 = 1.4!
        Me.Line27.Y1 = 0.0!
        Me.Line27.Y2 = 0.407!
        '
        'Line30
        '
        Me.Line30.AnchorBottom = True
        Me.Line30.Height = 0.407!
        Me.Line30.Left = 0.3000002!
        Me.Line30.LineWeight = 1.0!
        Me.Line30.Name = "Line30"
        Me.Line30.Top = 0.0!
        Me.Line30.Width = 0.0!
        Me.Line30.X1 = 0.3000002!
        Me.Line30.X2 = 0.3000002!
        Me.Line30.Y1 = 0.0!
        Me.Line30.Y2 = 0.407!
        '
        'Line32
        '
        Me.Line32.AnchorBottom = True
        Me.Line32.Height = 0.2104722!
        Me.Line32.Left = 7.1!
        Me.Line32.LineWeight = 1.0!
        Me.Line32.Name = "Line32"
        Me.Line32.Top = 0.2!
        Me.Line32.Width = 0.0!
        Me.Line32.X1 = 7.1!
        Me.Line32.X2 = 7.1!
        Me.Line32.Y1 = 0.2!
        Me.Line32.Y2 = 0.4104722!
        '
        'Line33
        '
        Me.Line33.AnchorBottom = True
        Me.Line33.Height = 0.2104722!
        Me.Line33.Left = 7.8!
        Me.Line33.LineWeight = 1.0!
        Me.Line33.Name = "Line33"
        Me.Line33.Top = 0.2!
        Me.Line33.Width = 0.0!
        Me.Line33.X1 = 7.8!
        Me.Line33.X2 = 7.8!
        Me.Line33.Y1 = 0.2!
        Me.Line33.Y2 = 0.4104722!
        '
        'Line34
        '
        Me.Line34.AnchorBottom = True
        Me.Line34.Height = 0.2104722!
        Me.Line34.Left = 8.5!
        Me.Line34.LineWeight = 1.0!
        Me.Line34.Name = "Line34"
        Me.Line34.Top = 0.2!
        Me.Line34.Width = 0.0!
        Me.Line34.X1 = 8.5!
        Me.Line34.X2 = 8.5!
        Me.Line34.Y1 = 0.2!
        Me.Line34.Y2 = 0.4104722!
        '
        'Label4
        '
        Me.Label4.Height = 0.1875!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 0.8!
        Me.Label4.Name = "Label4"
        Me.Label4.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.Label4.Text = "ｻｲｽﾞ"
        Me.Label4.Top = 0.2!
        Me.Label4.Width = 0.3!
        '
        'Label6
        '
        Me.Label6.Height = 0.1875!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 1.1!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.Label6.Text = "色"
        Me.Label6.Top = 0.2!
        Me.Label6.Width = 0.3!
        '
        'Line28
        '
        Me.Line28.AnchorBottom = True
        Me.Line28.Height = 0.407!
        Me.Line28.Left = 1.1!
        Me.Line28.LineWeight = 1.0!
        Me.Line28.Name = "Line28"
        Me.Line28.Top = 0.0!
        Me.Line28.Width = 0.0!
        Me.Line28.X1 = 1.1!
        Me.Line28.X2 = 1.1!
        Me.Line28.Y1 = 0.0!
        Me.Line28.Y2 = 0.407!
        '
        'Line31
        '
        Me.Line31.AnchorBottom = True
        Me.Line31.Height = 0.407!
        Me.Line31.Left = 0.8!
        Me.Line31.LineWeight = 1.0!
        Me.Line31.Name = "Line31"
        Me.Line31.Top = 0.0!
        Me.Line31.Width = 0.0!
        Me.Line31.X1 = 0.8!
        Me.Line31.X2 = 0.8!
        Me.Line31.Y1 = 0.0!
        Me.Line31.Y2 = 0.407!
        '
        'Line29
        '
        Me.Line29.AnchorBottom = True
        Me.Line29.Height = 0.2104723!
        Me.Line29.Left = 3.55!
        Me.Line29.LineWeight = 1.0!
        Me.Line29.Name = "Line29"
        Me.Line29.Top = 0.2!
        Me.Line29.Visible = False
        Me.Line29.Width = 0.0!
        Me.Line29.X1 = 3.55!
        Me.Line29.X2 = 3.55!
        Me.Line29.Y1 = 0.2!
        Me.Line29.Y2 = 0.4104723!
        '
        'Line35
        '
        Me.Line35.Height = 0.0!
        Me.Line35.Left = 1.4!
        Me.Line35.LineWeight = 0.5!
        Me.Line35.Name = "Line35"
        Me.Line35.Top = 0.2!
        Me.Line35.Visible = False
        Me.Line35.Width = 4.3!
        Me.Line35.X1 = 1.4!
        Me.Line35.X2 = 5.7!
        Me.Line35.Y1 = 0.2!
        Me.Line35.Y2 = 0.2!
        '
        'Label7
        '
        Me.Label7.Height = 0.1875!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 0.0!
        Me.Label7.Name = "Label7"
        Me.Label7.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-align: middle;" & _
    " ddo-char-set: 128"
        Me.Label7.Text = "NO"
        Me.Label7.Top = 0.2!
        Me.Label7.Width = 0.3!
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Height = 0.0!
        Me.GroupFooter1.Name = "GroupFooter1"
        Me.GroupFooter1.NewPage = GrapeCity.ActiveReports.SectionReportModel.NewPage.After
        '
        'rpt_CS_TN001_R02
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
        Me.PrintWidth = 11.506!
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
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_H_STOCK_BACD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_H_STOCK_BACD_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_H_INVENTORY_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_H_INVENTORY_UPDAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_H_INVENTORY_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_帳簿入庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_帳簿出庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_帳簿調整数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_帳簿在庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_申告入庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_申告出庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_申告調整数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_申告在庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_LOSS_SU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_前月末在庫, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_AVERAGE_UNIT_PRICE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_LOSS_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_前月末在庫, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_入庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_ロス数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_出庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_在庫数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_調整数, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_納品日, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Private WithEvents TXT_page_number As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_sign14 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_total_page As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_page_title As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign13 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign11 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_output_date As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_prg As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_sign39 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_sign40 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_SIZE_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HIN_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_SIZE As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HINCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COLOR As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line14 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Label25 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label26 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_COLOR_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label5 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_outputUser As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line3 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_帳簿入庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_帳簿出庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_帳簿調整数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_帳簿在庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_申告入庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_申告出庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_申告調整数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_申告在庫数 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_LOSS_SU As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_前月末在庫 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line1 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents LBL_前月末在庫 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_入庫数 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_ロス数 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label1 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_出庫数 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_在庫数 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_調整数 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_納品日 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line4 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents GroupHeader1 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents GroupFooter1 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents SHP_DTL_BKC As GrapeCity.ActiveReports.SectionReportModel.Shape
    Private WithEvents Label2 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label3 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_AVERAGE_UNIT_PRICE As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_LOSS_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line6 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line7 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line8 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line9 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line10 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line11 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line12 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line13 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line15 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line16 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line17 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line18 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line19 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line20 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line2 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line21 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line22 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line23 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line24 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line25 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line26 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line27 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line28 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line30 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line31 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line32 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line33 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line34 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line36 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line37 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Label4 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label6 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Line29 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Line35 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label7 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_SYUKA_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label9 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_H_STOCK_BACD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_H_STOCK_BACD_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label8 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_H_INVENTORY_DAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label10 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_H_INVENTORY_UPDAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_H_INVENTORY_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
End Class
