<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CS_SY002_R01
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
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(rpt_CS_SY002_R01))
        Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
        Me.LBL_TOKUI_CD = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_page_title = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_total_page = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_output_date = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_page_number = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_prg = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign39 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign40 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_SYUKA_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line14 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label18 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label19 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label21 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label24 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label25 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label26 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_COMPANY_COM = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line3 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_H_SYUKA_DAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label5 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_outputUser = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label3 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label4 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label7 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label8 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label6 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label9 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_H_SYUKA_SOKO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_H_SYUKA_SOKO_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label10 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TextBox4 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TextBox6 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line15 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Label12 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_INPUT_TANCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_INPUT_TANCD_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
        Me.TXT_SIZE_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HIN_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SIZE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HINCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox1 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LIN_DTL = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_SIZE_NAME_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HIN_NAME_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SIZE_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_HINCD_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COLOR_NAME_CHILD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_KBN = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
        Me.GRP_ルート = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.FOT_ルート = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_出荷日 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.FOT_出荷日 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_倉庫 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.FOT_倉庫 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_得意先 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.TXT_TOKUI_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TOKUI_CD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TOKUI_CD_2 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_nonyuna = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_denno = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox21 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox22 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox29 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox30 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox2 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox7 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox8 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.FOT_得意先 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.TXT_biko = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox11 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COMPANY_COM = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.GroupHeader1 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.GroupFooter1 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_伝票NO = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.TXT_DENPYO_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox3 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox5 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.FOT_伝票NO = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        CType(Me.LBL_TOKUI_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_COMPANY_COM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_H_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_H_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_H_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_INPUT_TANCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_INPUT_TANCD_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE_NAME_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HIN_NAME_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SIZE_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_HINCD_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COLOR_NAME_CHILD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_KBN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_CD_2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_nonyuna, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_denno, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_biko, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COMPANY_COM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DENPYO_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.LBL_TOKUI_CD, Me.TXT_page_title, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.LBL_sign39, Me.LBL_sign40, Me.LBL_SYUKA_DAY, Me.Line14, Me.Label18, Me.Label19, Me.Label21, Me.Label24, Me.Label25, Me.Label26, Me.LBL_COMPANY_COM, Me.Line3, Me.TXT_H_SYUKA_DAY, Me.Label5, Me.TXT_outputUser, Me.Label1, Me.Label3, Me.Label4, Me.Label7, Me.Label8, Me.Label2, Me.Label6, Me.Line1, Me.Label9, Me.TXT_H_SYUKA_SOKO, Me.TXT_H_SYUKA_SOKO_NAME, Me.Label10, Me.TextBox4, Me.Label11, Me.TextBox6, Me.Line15, Me.Label12, Me.Label13, Me.Label14})
        Me.PageHeader.Height = 1.58!
        Me.PageHeader.Name = "PageHeader"
        '
        'LBL_TOKUI_CD
        '
        Me.LBL_TOKUI_CD.DataField = ""
        Me.LBL_TOKUI_CD.Height = 0.1574803!
        Me.LBL_TOKUI_CD.HyperLink = Nothing
        Me.LBL_TOKUI_CD.Left = 0.0!
        Me.LBL_TOKUI_CD.Name = "LBL_TOKUI_CD"
        Me.LBL_TOKUI_CD.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_TOKUI_CD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_TOKUI_CD.Text = "得意先"
        Me.LBL_TOKUI_CD.Top = 0.7874017!
        Me.LBL_TOKUI_CD.Width = 0.7!
        '
        'TXT_page_title
        '
        Me.TXT_page_title.Height = 0.3019685!
        Me.TXT_page_title.HyperLink = Nothing
        Me.TXT_page_title.Left = 4.138143!
        Me.TXT_page_title.Name = "TXT_page_title"
        Me.TXT_page_title.Style = "font-family: ＭＳ ゴシック; font-size: 14.25pt; font-weight: bold; text-align: center; " & _
    "vertical-align: middle"
        Me.TXT_page_title.Text = "荷揃リスト"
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
        Me.TXT_prg.Text = Nothing
        Me.TXT_prg.Top = 0.09251969!
        Me.TXT_prg.Width = 1.198425!
        '
        'LBL_sign39
        '
        Me.LBL_sign39.Height = 0.1574803!
        Me.LBL_sign39.HyperLink = Nothing
        Me.LBL_sign39.Left = 0.6984324!
        Me.LBL_sign39.Name = "LBL_sign39"
        Me.LBL_sign39.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_sign39.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign39.Text = "商品CD"
        Me.LBL_sign39.Top = 1.259843!
        Me.LBL_sign39.Width = 0.7874016!
        '
        'LBL_sign40
        '
        Me.LBL_sign40.Height = 0.1574803!
        Me.LBL_sign40.HyperLink = Nothing
        Me.LBL_sign40.Left = 1.485834!
        Me.LBL_sign40.Name = "LBL_sign40"
        Me.LBL_sign40.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_sign40.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign40.Text = "商品名"
        Me.LBL_sign40.Top = 1.259843!
        Me.LBL_sign40.Width = 2.125984!
        '
        'LBL_SYUKA_DAY
        '
        Me.LBL_SYUKA_DAY.DataField = ""
        Me.LBL_SYUKA_DAY.Height = 0.1574803!
        Me.LBL_SYUKA_DAY.HyperLink = Nothing
        Me.LBL_SYUKA_DAY.Left = 0.0!
        Me.LBL_SYUKA_DAY.Name = "LBL_SYUKA_DAY"
        Me.LBL_SYUKA_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_SYUKA_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_DAY.Text = "出荷日"
        Me.LBL_SYUKA_DAY.Top = 0.4!
        Me.LBL_SYUKA_DAY.Width = 0.6897641!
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
        'Label18
        '
        Me.Label18.Height = 0.1574803!
        Me.Label18.HyperLink = Nothing
        Me.Label18.Left = 5.0!
        Me.Label18.Name = "Label18"
        Me.Label18.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label18.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label18.Text = "納品先名"
        Me.Label18.Top = 0.9448821!
        Me.Label18.Width = 1.3!
        '
        'Label19
        '
        Me.Label19.Height = 0.1574803!
        Me.Label19.HyperLink = Nothing
        Me.Label19.Left = 8.0!
        Me.Label19.Name = "Label19"
        Me.Label19.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label19.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label19.Text = "納品先住所"
        Me.Label19.Top = 0.9448821!
        Me.Label19.Width = 1.3!
        '
        'Label21
        '
        Me.Label21.Height = 0.1574804!
        Me.Label21.HyperLink = Nothing
        Me.Label21.Left = 10.0!
        Me.Label21.Name = "Label21"
        Me.Label21.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label21.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label21.Text = "入力者"
        Me.Label21.Top = 0.7874017!
        Me.Label21.Width = 1.374801!
        '
        'Label24
        '
        Me.Label24.Height = 0.1574803!
        Me.Label24.HyperLink = Nothing
        Me.Label24.Left = 0.6984324!
        Me.Label24.Name = "Label24"
        Me.Label24.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label24.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label24.Text = "備考"
        Me.Label24.Top = 1.417323!
        Me.Label24.Width = 4.801568!
        '
        'Label25
        '
        Me.Label25.Height = 0.1574803!
        Me.Label25.HyperLink = Nothing
        Me.Label25.Left = 3.611818!
        Me.Label25.Name = "Label25"
        Me.Label25.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label25.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label25.Text = "サイズ名"
        Me.Label25.Top = 1.259843!
        Me.Label25.Width = 0.9881824!
        '
        'Label26
        '
        Me.Label26.Height = 0.1574803!
        Me.Label26.HyperLink = Nothing
        Me.Label26.Left = 4.6!
        Me.Label26.Name = "Label26"
        Me.Label26.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label26.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label26.Text = "色名"
        Me.Label26.Top = 1.259843!
        Me.Label26.Width = 0.9000002!
        '
        'LBL_COMPANY_COM
        '
        Me.LBL_COMPANY_COM.DataField = ""
        Me.LBL_COMPANY_COM.Height = 0.1574803!
        Me.LBL_COMPANY_COM.HyperLink = Nothing
        Me.LBL_COMPANY_COM.Left = 7.900001!
        Me.LBL_COMPANY_COM.Name = "LBL_COMPANY_COM"
        Me.LBL_COMPANY_COM.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_COMPANY_COM.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_COMPANY_COM.Text = "社内連絡事項"
        Me.LBL_COMPANY_COM.Top = 1.417323!
        Me.LBL_COMPANY_COM.Width = 3.0!
        '
        'Line3
        '
        Me.Line3.Height = 0.0!
        Me.Line3.Left = 0.0!
        Me.Line3.LineWeight = 3.0!
        Me.Line3.Name = "Line3"
        Me.Line3.Top = 1.574803!
        Me.Line3.Width = 11.37362!
        Me.Line3.X1 = 0.0!
        Me.Line3.X2 = 11.37362!
        Me.Line3.Y1 = 1.574803!
        Me.Line3.Y2 = 1.574803!
        '
        'TXT_H_SYUKA_DAY
        '
        Me.TXT_H_SYUKA_DAY.DataField = "SYUKA_DAY"
        Me.TXT_H_SYUKA_DAY.DistinctField = ""
        Me.TXT_H_SYUKA_DAY.Height = 0.1574803!
        Me.TXT_H_SYUKA_DAY.Left = 0.7!
        Me.TXT_H_SYUKA_DAY.Name = "TXT_H_SYUKA_DAY"
        Me.TXT_H_SYUKA_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_H_SYUKA_DAY.SummaryGroup = ""
        Me.TXT_H_SYUKA_DAY.Text = "yyyy/MM/dd"
        Me.TXT_H_SYUKA_DAY.Top = 0.4!
        Me.TXT_H_SYUKA_DAY.Width = 0.6897641!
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
        'Label1
        '
        Me.Label1.Height = 0.1574803!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 0.7!
        Me.Label1.Name = "Label1"
        Me.Label1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label1.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label1.Text = "得意先名"
        Me.Label1.Top = 0.7874017!
        Me.Label1.Width = 4.801568!
        '
        'Label3
        '
        Me.Label3.Height = 0.1574803!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 5.0!
        Me.Label3.Name = "Label3"
        Me.Label3.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label3.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label3.Text = "納品先電話番号"
        Me.Label3.Top = 1.102362!
        Me.Label3.Width = 1.3!
        '
        'Label4
        '
        Me.Label4.Height = 0.1574804!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 7.0!
        Me.Label4.Name = "Label4"
        Me.Label4.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label4.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label4.Text = "伝票NO"
        Me.Label4.Top = 0.7874017!
        Me.Label4.Width = 1.0!
        '
        'Label7
        '
        Me.Label7.Height = 0.1574804!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 8.0!
        Me.Label7.Name = "Label7"
        Me.Label7.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label7.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label7.Text = "専伝NO"
        Me.Label7.Top = 0.7874017!
        Me.Label7.Width = 0.9999998!
        '
        'Label8
        '
        Me.Label8.Height = 0.1574804!
        Me.Label8.HyperLink = Nothing
        Me.Label8.Left = 9.0!
        Me.Label8.Name = "Label8"
        Me.Label8.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label8.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label8.Text = "出荷指示NO"
        Me.Label8.Top = 0.7874017!
        Me.Label8.Width = 0.9999998!
        '
        'Label2
        '
        Me.Label2.Height = 0.1574803!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 9.0!
        Me.Label2.Name = "Label2"
        Me.Label2.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label2.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-align: middle; " & _
    "ddo-char-set: 128"
        Me.Label2.Text = "品目計"
        Me.Label2.Top = 1.259843!
        Me.Label2.Width = 1.0!
        '
        'Label6
        '
        Me.Label6.Height = 0.1574803!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 10.0!
        Me.Label6.Name = "Label6"
        Me.Label6.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label6.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-align: middle; " & _
    "ddo-char-set: 128"
        Me.Label6.Text = "出庫数"
        Me.Label6.Top = 1.259843!
        Me.Label6.Width = 1.000001!
        '
        'Line1
        '
        Me.Line1.Height = 0.0!
        Me.Line1.Left = 0.7!
        Me.Line1.LineWeight = 1.0!
        Me.Line1.Name = "Line1"
        Me.Line1.Top = 1.417323!
        Me.Line1.Width = 10.67637!
        Me.Line1.X1 = 0.7!
        Me.Line1.X2 = 11.37637!
        Me.Line1.Y1 = 1.417323!
        Me.Line1.Y2 = 1.417323!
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
        'TXT_H_SYUKA_SOKO
        '
        Me.TXT_H_SYUKA_SOKO.DataField = "SYUKA_SOKO"
        Me.TXT_H_SYUKA_SOKO.DistinctField = ""
        Me.TXT_H_SYUKA_SOKO.Height = 0.1574803!
        Me.TXT_H_SYUKA_SOKO.Left = 0.6999998!
        Me.TXT_H_SYUKA_SOKO.Name = "TXT_H_SYUKA_SOKO"
        Me.TXT_H_SYUKA_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_H_SYUKA_SOKO.SummaryGroup = ""
        Me.TXT_H_SYUKA_SOKO.Tag = ""
        Me.TXT_H_SYUKA_SOKO.Text = "XXX"
        Me.TXT_H_SYUKA_SOKO.Top = 0.5574803!
        Me.TXT_H_SYUKA_SOKO.Width = 0.3000002!
        '
        'TXT_H_SYUKA_SOKO_NAME
        '
        Me.TXT_H_SYUKA_SOKO_NAME.DataField = "SYUKA_SOKO_NAME"
        Me.TXT_H_SYUKA_SOKO_NAME.DistinctField = ""
        Me.TXT_H_SYUKA_SOKO_NAME.Height = 0.1574803!
        Me.TXT_H_SYUKA_SOKO_NAME.Left = 2.079528!
        Me.TXT_H_SYUKA_SOKO_NAME.Name = "TXT_H_SYUKA_SOKO_NAME"
        Me.TXT_H_SYUKA_SOKO_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_H_SYUKA_SOKO_NAME.SummaryGroup = ""
        Me.TXT_H_SYUKA_SOKO_NAME.Tag = ""
        Me.TXT_H_SYUKA_SOKO_NAME.Text = "--------10"
        Me.TXT_H_SYUKA_SOKO_NAME.Top = 0.5574803!
        Me.TXT_H_SYUKA_SOKO_NAME.Width = 1.920472!
        '
        'Label10
        '
        Me.Label10.Height = 0.1574803!
        Me.Label10.HyperLink = Nothing
        Me.Label10.Left = 1.389764!
        Me.Label10.Name = "Label10"
        Me.Label10.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label10.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label10.Text = "倉庫名"
        Me.Label10.Top = 0.5574803!
        Me.Label10.Width = 0.6897641!
        '
        'TextBox4
        '
        Me.TextBox4.DataField = "ROOT_NO"
        Me.TextBox4.DistinctField = ""
        Me.TextBox4.Height = 0.1574803!
        Me.TextBox4.Left = 5.689764!
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TextBox4.SummaryGroup = ""
        Me.TextBox4.Tag = ""
        Me.TextBox4.Text = "99"
        Me.TextBox4.Top = 0.5574803!
        Me.TextBox4.Width = 0.3102354!
        '
        'Label11
        '
        Me.Label11.Height = 0.1574803!
        Me.Label11.HyperLink = Nothing
        Me.Label11.Left = 5.0!
        Me.Label11.Name = "Label11"
        Me.Label11.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label11.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label11.Text = "ルート"
        Me.Label11.Top = 0.5574803!
        Me.Label11.Width = 0.6897641!
        '
        'TextBox6
        '
        Me.TextBox6.DataField = "ROOT_NO_NAME"
        Me.TextBox6.DistinctField = ""
        Me.TextBox6.Height = 0.1574803!
        Me.TextBox6.Left = 6.0!
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TextBox6.SummaryGroup = ""
        Me.TextBox6.Tag = ""
        Me.TextBox6.Text = "--------10"
        Me.TextBox6.Top = 0.5574803!
        Me.TextBox6.Width = 1.920472!
        '
        'Line15
        '
        Me.Line15.Height = 0.0!
        Me.Line15.Left = 0.6984324!
        Me.Line15.LineWeight = 1.0!
        Me.Line15.Name = "Line15"
        Me.Line15.Top = 1.259843!
        Me.Line15.Width = 10.67637!
        Me.Line15.X1 = 0.6984324!
        Me.Line15.X2 = 11.3748!
        Me.Line15.Y1 = 1.259843!
        Me.Line15.Y2 = 1.259843!
        '
        'Label12
        '
        Me.Label12.Height = 0.1574803!
        Me.Label12.HyperLink = Nothing
        Me.Label12.Left = 5.519685!
        Me.Label12.Name = "Label12"
        Me.Label12.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label12.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label12.Text = "郵便番号"
        Me.Label12.Top = 0.7948819!
        Me.Label12.Width = 0.7897642!
        '
        'Label13
        '
        Me.Label13.Height = 0.1574803!
        Me.Label13.HyperLink = Nothing
        Me.Label13.Left = 6.316536!
        Me.Label13.Name = "Label13"
        Me.Label13.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label13.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label13.Text = "指定事項"
        Me.Label13.Top = 1.102362!
        Me.Label13.Width = 0.7897639!
        '
        'Label14
        '
        Me.Label14.Height = 0.1574803!
        Me.Label14.HyperLink = Nothing
        Me.Label14.Left = 0.7!
        Me.Label14.Name = "Label14"
        Me.Label14.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label14.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label14.Text = "納入日"
        Me.Label14.Top = 0.9507875!
        Me.Label14.Width = 0.7897639!
        '
        'TXT_INPUT_TANCD
        '
        Me.TXT_INPUT_TANCD.DataField = "ADD_USER"
        Me.TXT_INPUT_TANCD.DistinctField = ""
        Me.TXT_INPUT_TANCD.Height = 0.1574803!
        Me.TXT_INPUT_TANCD.Left = 10.01378!
        Me.TXT_INPUT_TANCD.Name = "TXT_INPUT_TANCD"
        Me.TXT_INPUT_TANCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 1"
        Me.TXT_INPUT_TANCD.SummaryGroup = ""
        Me.TXT_INPUT_TANCD.Text = "999"
        Me.TXT_INPUT_TANCD.Top = 0.0!
        Me.TXT_INPUT_TANCD.Width = 0.2862206!
        '
        'TXT_INPUT_TANCD_NAME
        '
        Me.TXT_INPUT_TANCD_NAME.DataField = "ADD_USER_NAME"
        Me.TXT_INPUT_TANCD_NAME.DistinctField = ""
        Me.TXT_INPUT_TANCD_NAME.Height = 0.1574803!
        Me.TXT_INPUT_TANCD_NAME.Left = 10.3!
        Me.TXT_INPUT_TANCD_NAME.Name = "TXT_INPUT_TANCD_NAME"
        Me.TXT_INPUT_TANCD_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 1"
        Me.TXT_INPUT_TANCD_NAME.SummaryGroup = ""
        Me.TXT_INPUT_TANCD_NAME.Text = "--------10"
        Me.TXT_INPUT_TANCD_NAME.Top = 0.0!
        Me.TXT_INPUT_TANCD_NAME.Width = 0.8736229!
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_SIZE_NAME, Me.TXT_HIN_NAME, Me.TXT_SIZE, Me.TXT_HINCD, Me.TXT_COLOR, Me.TXT_COLOR_NAME, Me.TXT_DTL_SURYO, Me.TXT_DTL_NO, Me.TextBox1, Me.LIN_DTL, Me.TXT_SIZE_NAME_CHILD, Me.TXT_HIN_NAME_CHILD, Me.TXT_SIZE_CHILD, Me.TXT_HINCD_CHILD, Me.TXT_COLOR_CHILD, Me.TXT_COLOR_NAME_CHILD, Me.TXT_KBN})
        Me.Detail.Height = 0.178!
        Me.Detail.Name = "Detail"
        '
        'TXT_SIZE_NAME
        '
        Me.TXT_SIZE_NAME.DataField = "SIZE_NAME"
        Me.TXT_SIZE_NAME.DistinctField = ""
        Me.TXT_SIZE_NAME.Height = 0.1574803!
        Me.TXT_SIZE_NAME.Left = 3.543307!
        Me.TXT_SIZE_NAME.Name = "TXT_SIZE_NAME"
        Me.TXT_SIZE_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE_NAME.SummaryGroup = ""
        Me.TXT_SIZE_NAME.Text = "--------10----16"
        Me.TXT_SIZE_NAME.Top = 0.0!
        Me.TXT_SIZE_NAME.Width = 0.9448818!
        '
        'TXT_HIN_NAME
        '
        Me.TXT_HIN_NAME.DataField = "HIN_NAME"
        Me.TXT_HIN_NAME.DistinctField = ""
        Me.TXT_HIN_NAME.Height = 0.1574803!
        Me.TXT_HIN_NAME.Left = 1.417323!
        Me.TXT_HIN_NAME.Name = "TXT_HIN_NAME"
        Me.TXT_HIN_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HIN_NAME.SummaryGroup = ""
        Me.TXT_HIN_NAME.Text = "--------10--------20--------30----36"
        Me.TXT_HIN_NAME.Top = 0.0!
        Me.TXT_HIN_NAME.Width = 2.125984!
        '
        'TXT_SIZE
        '
        Me.TXT_SIZE.DataField = "SIZE"
        Me.TXT_SIZE.DistinctField = ""
        Me.TXT_SIZE.Height = 0.1574803!
        Me.TXT_SIZE.Left = 1.102362!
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
        Me.TXT_HINCD.DataField = "HINCD"
        Me.TXT_HINCD.DistinctField = ""
        Me.TXT_HINCD.Height = 0.1574803!
        Me.TXT_HINCD.Left = 0.7086615!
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
        Me.TXT_COLOR.DataField = "COLOR"
        Me.TXT_COLOR.DistinctField = ""
        Me.TXT_COLOR.Height = 0.1574803!
        Me.TXT_COLOR.Left = 1.259843!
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
        Me.TXT_COLOR_NAME.DataField = "COLOR_NAME"
        Me.TXT_COLOR_NAME.DistinctField = ""
        Me.TXT_COLOR_NAME.Height = 0.1574803!
        Me.TXT_COLOR_NAME.Left = 4.488189!
        Me.TXT_COLOR_NAME.Name = "TXT_COLOR_NAME"
        Me.TXT_COLOR_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR_NAME.SummaryGroup = ""
        Me.TXT_COLOR_NAME.Text = "--------10----16"
        Me.TXT_COLOR_NAME.Top = 0.0!
        Me.TXT_COLOR_NAME.Width = 0.944882!
        '
        'TXT_DTL_SURYO
        '
        Me.TXT_DTL_SURYO.CanGrow = False
        Me.TXT_DTL_SURYO.DataField = "SURYO"
        Me.TXT_DTL_SURYO.DistinctField = ""
        Me.TXT_DTL_SURYO.Height = 0.1574803!
        Me.TXT_DTL_SURYO.Left = 10.0!
        Me.TXT_DTL_SURYO.Name = "TXT_DTL_SURYO"
        Me.TXT_DTL_SURYO.OutputFormat = resources.GetString("TXT_DTL_SURYO.OutputFormat")
        Me.TXT_DTL_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_SURYO.SummaryGroup = ""
        Me.TXT_DTL_SURYO.Text = "99,999.99"
        Me.TXT_DTL_SURYO.Top = 0.0!
        Me.TXT_DTL_SURYO.Width = 1.000001!
        '
        'TXT_DTL_NO
        '
        Me.TXT_DTL_NO.DataField = "JYUCYU_GYONO"
        Me.TXT_DTL_NO.DistinctField = ""
        Me.TXT_DTL_NO.Height = 0.1574803!
        Me.TXT_DTL_NO.Left = 0.0!
        Me.TXT_DTL_NO.Name = "TXT_DTL_NO"
        Me.TXT_DTL_NO.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_NO.SummaryGroup = ""
        Me.TXT_DTL_NO.Text = "99"
        Me.TXT_DTL_NO.Top = 0.0!
        Me.TXT_DTL_NO.Visible = False
        Me.TXT_DTL_NO.Width = 0.2362205!
        '
        'TextBox1
        '
        Me.TextBox1.CanGrow = False
        Me.TextBox1.DistinctField = ""
        Me.TextBox1.Height = 0.1574803!
        Me.TextBox1.Left = 9.0!
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.OutputFormat = resources.GetString("TextBox1.OutputFormat")
        Me.TextBox1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TextBox1.SummaryGroup = ""
        Me.TextBox1.Text = "99,999.99"
        Me.TextBox1.Top = 0.0!
        Me.TextBox1.Visible = False
        Me.TextBox1.Width = 1.0!
        '
        'LIN_DTL
        '
        Me.LIN_DTL.Height = 0.0!
        Me.LIN_DTL.Left = 0.7086615!
        Me.LIN_DTL.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dot
        Me.LIN_DTL.LineWeight = 1.0!
        Me.LIN_DTL.Name = "LIN_DTL"
        Me.LIN_DTL.Top = 0.0!
        Me.LIN_DTL.Width = 10.65256!
        Me.LIN_DTL.X1 = 0.7086615!
        Me.LIN_DTL.X2 = 11.36122!
        Me.LIN_DTL.Y1 = 0.0!
        Me.LIN_DTL.Y2 = 0.0!
        '
        'TXT_SIZE_NAME_CHILD
        '
        Me.TXT_SIZE_NAME_CHILD.DataField = "SIZE_NAME"
        Me.TXT_SIZE_NAME_CHILD.DistinctField = ""
        Me.TXT_SIZE_NAME_CHILD.Height = 0.1574803!
        Me.TXT_SIZE_NAME_CHILD.Left = 3.834645!
        Me.TXT_SIZE_NAME_CHILD.Name = "TXT_SIZE_NAME_CHILD"
        Me.TXT_SIZE_NAME_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE_NAME_CHILD.SummaryGroup = ""
        Me.TXT_SIZE_NAME_CHILD.Text = "--------10----16"
        Me.TXT_SIZE_NAME_CHILD.Top = 0.0!
        Me.TXT_SIZE_NAME_CHILD.Width = 0.944882!
        '
        'TXT_HIN_NAME_CHILD
        '
        Me.TXT_HIN_NAME_CHILD.DataField = "HIN_NAME"
        Me.TXT_HIN_NAME_CHILD.DistinctField = ""
        Me.TXT_HIN_NAME_CHILD.Height = 0.1574803!
        Me.TXT_HIN_NAME_CHILD.Left = 1.708661!
        Me.TXT_HIN_NAME_CHILD.Name = "TXT_HIN_NAME_CHILD"
        Me.TXT_HIN_NAME_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HIN_NAME_CHILD.SummaryGroup = ""
        Me.TXT_HIN_NAME_CHILD.Text = "--------10--------20--------30----36"
        Me.TXT_HIN_NAME_CHILD.Top = 0.0!
        Me.TXT_HIN_NAME_CHILD.Width = 2.125984!
        '
        'TXT_SIZE_CHILD
        '
        Me.TXT_SIZE_CHILD.DataField = "SIZE"
        Me.TXT_SIZE_CHILD.DistinctField = ""
        Me.TXT_SIZE_CHILD.Height = 0.1574803!
        Me.TXT_SIZE_CHILD.Left = 1.3937!
        Me.TXT_SIZE_CHILD.Name = "TXT_SIZE_CHILD"
        Me.TXT_SIZE_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SIZE_CHILD.SummaryGroup = ""
        Me.TXT_SIZE_CHILD.Text = "99"
        Me.TXT_SIZE_CHILD.Top = 0.0!
        Me.TXT_SIZE_CHILD.Width = 0.1574804!
        '
        'TXT_HINCD_CHILD
        '
        Me.TXT_HINCD_CHILD.DataField = "HINCD"
        Me.TXT_HINCD_CHILD.DistinctField = ""
        Me.TXT_HINCD_CHILD.Height = 0.1574803!
        Me.TXT_HINCD_CHILD.Left = 1.0!
        Me.TXT_HINCD_CHILD.Name = "TXT_HINCD_CHILD"
        Me.TXT_HINCD_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_HINCD_CHILD.SummaryGroup = ""
        Me.TXT_HINCD_CHILD.Text = "999999"
        Me.TXT_HINCD_CHILD.Top = 0.0!
        Me.TXT_HINCD_CHILD.Width = 0.3937007!
        '
        'TXT_COLOR_CHILD
        '
        Me.TXT_COLOR_CHILD.DataField = "COLOR"
        Me.TXT_COLOR_CHILD.DistinctField = ""
        Me.TXT_COLOR_CHILD.Height = 0.1574803!
        Me.TXT_COLOR_CHILD.Left = 1.551181!
        Me.TXT_COLOR_CHILD.Name = "TXT_COLOR_CHILD"
        Me.TXT_COLOR_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR_CHILD.SummaryGroup = ""
        Me.TXT_COLOR_CHILD.Text = "99"
        Me.TXT_COLOR_CHILD.Top = 0.0!
        Me.TXT_COLOR_CHILD.Width = 0.1574804!
        '
        'TXT_COLOR_NAME_CHILD
        '
        Me.TXT_COLOR_NAME_CHILD.DataField = "COLOR_NAME"
        Me.TXT_COLOR_NAME_CHILD.DistinctField = ""
        Me.TXT_COLOR_NAME_CHILD.Height = 0.1574803!
        Me.TXT_COLOR_NAME_CHILD.Left = 4.779528!
        Me.TXT_COLOR_NAME_CHILD.Name = "TXT_COLOR_NAME_CHILD"
        Me.TXT_COLOR_NAME_CHILD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COLOR_NAME_CHILD.SummaryGroup = ""
        Me.TXT_COLOR_NAME_CHILD.Text = "--------10----16"
        Me.TXT_COLOR_NAME_CHILD.Top = 0.0!
        Me.TXT_COLOR_NAME_CHILD.Width = 0.944882!
        '
        'TXT_KBN
        '
        Me.TXT_KBN.DataField = "KBN"
        Me.TXT_KBN.DistinctField = ""
        Me.TXT_KBN.Height = 0.1574803!
        Me.TXT_KBN.Left = 0.3000002!
        Me.TXT_KBN.Name = "TXT_KBN"
        Me.TXT_KBN.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_KBN.SummaryGroup = ""
        Me.TXT_KBN.Tag = ""
        Me.TXT_KBN.Text = "99"
        Me.TXT_KBN.Top = 0.0!
        Me.TXT_KBN.Visible = False
        Me.TXT_KBN.Width = 0.2362205!
        '
        'PageFooter
        '
        Me.PageFooter.Height = 0.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'GRP_ルート
        '
        Me.GRP_ルート.DataField = "ROOT_NO"
        Me.GRP_ルート.Height = 0.0!
        Me.GRP_ルート.Name = "GRP_ルート"
        '
        'FOT_ルート
        '
        Me.FOT_ルート.Height = 0.0!
        Me.FOT_ルート.Name = "FOT_ルート"
        Me.FOT_ルート.NewPage = GrapeCity.ActiveReports.SectionReportModel.NewPage.After
        '
        'GRP_出荷日
        '
        Me.GRP_出荷日.DataField = ""
        Me.GRP_出荷日.Height = 0.0!
        Me.GRP_出荷日.Name = "GRP_出荷日"
        '
        'FOT_出荷日
        '
        Me.FOT_出荷日.Height = 0.0!
        Me.FOT_出荷日.Name = "FOT_出荷日"
        '
        'GRP_倉庫
        '
        Me.GRP_倉庫.DataField = ""
        Me.GRP_倉庫.Height = 0.0!
        Me.GRP_倉庫.Name = "GRP_倉庫"
        '
        'FOT_倉庫
        '
        Me.FOT_倉庫.Height = 0.0!
        Me.FOT_倉庫.Name = "FOT_倉庫"
        '
        'GRP_得意先
        '
        Me.GRP_得意先.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_TOKUI_NAME, Me.TXT_TOKUI_CD, Me.TXT_TOKUI_CD_2, Me.TXT_nonyuna, Me.TXT_denno, Me.TextBox21, Me.TextBox22, Me.TextBox29, Me.TextBox30, Me.TextBox2, Me.TextBox7, Me.TextBox8})
        Me.GRP_得意先.DataField = "TOKUI_CD"
        Me.GRP_得意先.Height = 0.4724409!
        Me.GRP_得意先.Name = "GRP_得意先"
        Me.GRP_得意先.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPage
        '
        'TXT_TOKUI_NAME
        '
        Me.TXT_TOKUI_NAME.DataField = "TOKUI_NAME"
        Me.TXT_TOKUI_NAME.DistinctField = ""
        Me.TXT_TOKUI_NAME.Height = 0.1574803!
        Me.TXT_TOKUI_NAME.Left = 0.6999998!
        Me.TXT_TOKUI_NAME.Name = "TXT_TOKUI_NAME"
        Me.TXT_TOKUI_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_NAME.SummaryGroup = ""
        Me.TXT_TOKUI_NAME.Text = "----------------------------30----------------------------60"
        Me.TXT_TOKUI_NAME.Top = 0.0!
        Me.TXT_TOKUI_NAME.Width = 3.5!
        '
        'TXT_TOKUI_CD
        '
        Me.TXT_TOKUI_CD.DataField = "TOKUI_CD"
        Me.TXT_TOKUI_CD.DistinctField = ""
        Me.TXT_TOKUI_CD.Height = 0.1574803!
        Me.TXT_TOKUI_CD.Left = 0.0!
        Me.TXT_TOKUI_CD.Name = "TXT_TOKUI_CD"
        Me.TXT_TOKUI_CD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_CD.SummaryGroup = ""
        Me.TXT_TOKUI_CD.Text = "99999"
        Me.TXT_TOKUI_CD.Top = 0.0!
        Me.TXT_TOKUI_CD.Width = 0.3543307!
        '
        'TXT_TOKUI_CD_2
        '
        Me.TXT_TOKUI_CD_2.DataField = "TOKUI_CD_2"
        Me.TXT_TOKUI_CD_2.DistinctField = ""
        Me.TXT_TOKUI_CD_2.Height = 0.1574803!
        Me.TXT_TOKUI_CD_2.Left = 0.354331!
        Me.TXT_TOKUI_CD_2.Name = "TXT_TOKUI_CD_2"
        Me.TXT_TOKUI_CD_2.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_CD_2.SummaryGroup = ""
        Me.TXT_TOKUI_CD_2.Text = "9999"
        Me.TXT_TOKUI_CD_2.Top = 0.0!
        Me.TXT_TOKUI_CD_2.Width = 0.3543307!
        '
        'TXT_nonyuna
        '
        Me.TXT_nonyuna.DataField = "NONYU_NAME"
        Me.TXT_nonyuna.Height = 0.1574803!
        Me.TXT_nonyuna.Left = 5.708662!
        Me.TXT_nonyuna.Name = "TXT_nonyuna"
        Me.TXT_nonyuna.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_nonyuna.Text = "----------------------------30"
        Me.TXT_nonyuna.Top = 0.1574803!
        Me.TXT_nonyuna.Width = 2.291338!
        '
        'TXT_denno
        '
        Me.TXT_denno.DataField = "NONYU_CD"
        Me.TXT_denno.Height = 0.1574803!
        Me.TXT_denno.Left = 5.0!
        Me.TXT_denno.Name = "TXT_denno"
        Me.TXT_denno.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_denno.Text = "99999"
        Me.TXT_denno.Top = 0.1574803!
        Me.TXT_denno.Width = 0.3543307!
        '
        'TextBox21
        '
        Me.TextBox21.DataField = "NONYU_CD_2"
        Me.TextBox21.Height = 0.1574803!
        Me.TextBox21.Left = 5.354331!
        Me.TextBox21.Name = "TextBox21"
        Me.TextBox21.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox21.Text = "99999"
        Me.TextBox21.Top = 0.1574803!
        Me.TextBox21.Width = 0.3543307!
        '
        'TextBox22
        '
        Me.TextBox22.DataField = "NONYU_TEL"
        Me.TextBox22.Height = 0.1574803!
        Me.TextBox22.Left = 5.0!
        Me.TextBox22.Name = "TextBox22"
        Me.TextBox22.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox22.Text = "03-9999-9999"
        Me.TextBox22.Top = 0.3149606!
        Me.TextBox22.Width = 0.7874007!
        '
        'TextBox29
        '
        Me.TextBox29.DataField = "NONYU_ADRS1"
        Me.TextBox29.Height = 0.1574803!
        Me.TextBox29.Left = 8.0!
        Me.TextBox29.Name = "TextBox29"
        Me.TextBox29.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox29.Text = "--------10--------20--------30--------40--------50"
        Me.TextBox29.Top = 0.1574803!
        Me.TextBox29.Width = 3.346457!
        '
        'TextBox30
        '
        Me.TextBox30.DataField = "NONYU_ADRS2"
        Me.TextBox30.Height = 0.1574803!
        Me.TextBox30.Left = 8.0!
        Me.TextBox30.Name = "TextBox30"
        Me.TextBox30.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox30.Text = "--------10--------20--------30--------40--------50"
        Me.TextBox30.Top = 0.3149606!
        Me.TextBox30.Width = 3.346457!
        '
        'TextBox2
        '
        Me.TextBox2.DataField = "NONYU_ZIPCD"
        Me.TextBox2.Height = 0.1574803!
        Me.TextBox2.Left = 5.519685!
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox2.Text = "03-9999-9999"
        Me.TextBox2.Top = 0.0!
        Me.TextBox2.Width = 0.7874007!
        '
        'TextBox7
        '
        Me.TextBox7.DataField = "NOHIN_DAY"
        Me.TextBox7.Height = 0.1574803!
        Me.TextBox7.Left = 0.7133861!
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox7.Text = Nothing
        Me.TextBox7.Top = 0.1677165!
        Me.TextBox7.Width = 0.7874007!
        '
        'TextBox8
        '
        Me.TextBox8.DataField = "NONYU_SHITEI_JIKO"
        Me.TextBox8.Height = 0.1574803!
        Me.TextBox8.Left = 5.807087!
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox8.Text = "----------------------------30"
        Me.TextBox8.Top = 0.3137796!
        Me.TextBox8.Width = 2.177165!
        '
        'FOT_得意先
        '
        Me.FOT_得意先.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_biko, Me.TextBox11, Me.TXT_COMPANY_COM, Me.Line5})
        Me.FOT_得意先.Height = 0.178!
        Me.FOT_得意先.Name = "FOT_得意先"
        '
        'TXT_biko
        '
        Me.TXT_biko.DataField = "BIKO1"
        Me.TXT_biko.Height = 0.1574803!
        Me.TXT_biko.Left = 0.7!
        Me.TXT_biko.Name = "TXT_biko"
        Me.TXT_biko.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_biko.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_biko.Top = 0.0!
        Me.TXT_biko.Width = 3.474804!
        '
        'TextBox11
        '
        Me.TextBox11.DataField = "BIKO2"
        Me.TextBox11.Height = 0.1574803!
        Me.TextBox11.Left = 4.174804!
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox11.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TextBox11.Top = 0.0!
        Me.TextBox11.Width = 3.474804!
        '
        'TXT_COMPANY_COM
        '
        Me.TXT_COMPANY_COM.DataField = "COMPANY_COM"
        Me.TXT_COMPANY_COM.DistinctField = ""
        Me.TXT_COMPANY_COM.Height = 0.1574803!
        Me.TXT_COMPANY_COM.Left = 7.900001!
        Me.TXT_COMPANY_COM.Name = "TXT_COMPANY_COM"
        Me.TXT_COMPANY_COM.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COMPANY_COM.SummaryGroup = ""
        Me.TXT_COMPANY_COM.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_COMPANY_COM.Top = 0.0!
        Me.TXT_COMPANY_COM.Width = 3.474804!
        '
        'Line5
        '
        Me.Line5.Height = 0.0!
        Me.Line5.Left = 0.7086615!
        Me.Line5.LineWeight = 1.0!
        Me.Line5.Name = "Line5"
        Me.Line5.Top = 0.0!
        Me.Line5.Width = 10.65256!
        Me.Line5.X1 = 0.7086615!
        Me.Line5.X2 = 11.36122!
        Me.Line5.Y1 = 0.0!
        Me.Line5.Y2 = 0.0!
        '
        'Line2
        '
        Me.Line2.Height = 0.0!
        Me.Line2.Left = 0.0!
        Me.Line2.LineWeight = 3.0!
        Me.Line2.Name = "Line2"
        Me.Line2.Top = 0.0!
        Me.Line2.Width = 11.37362!
        Me.Line2.X1 = 0.0!
        Me.Line2.X2 = 11.37362!
        Me.Line2.Y1 = 0.0!
        Me.Line2.Y2 = 0.0!
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Height = 0.0!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Height = 0.0!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'GRP_伝票NO
        '
        Me.GRP_伝票NO.ColumnGroupKeepTogether = True
        Me.GRP_伝票NO.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_DENPYO_NO, Me.TXT_INPUT_TANCD, Me.TXT_INPUT_TANCD_NAME, Me.TextBox3, Me.TextBox5})
        Me.GRP_伝票NO.DataField = "DENPYO_NO"
        Me.GRP_伝票NO.Height = 0.1574803!
        Me.GRP_伝票NO.Name = "GRP_伝票NO"
        Me.GRP_伝票NO.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPage
        Me.GRP_伝票NO.UnderlayNext = True
        '
        'TXT_DENPYO_NO
        '
        Me.TXT_DENPYO_NO.DataField = "DENPYO_NO"
        Me.TXT_DENPYO_NO.DistinctField = ""
        Me.TXT_DENPYO_NO.Height = 0.1574803!
        Me.TXT_DENPYO_NO.Left = 7.0!
        Me.TXT_DENPYO_NO.Name = "TXT_DENPYO_NO"
        Me.TXT_DENPYO_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_DENPYO_NO.SummaryGroup = ""
        Me.TXT_DENPYO_NO.Text = "29999999"
        Me.TXT_DENPYO_NO.Top = 0.0!
        Me.TXT_DENPYO_NO.Width = 0.6299213!
        '
        'TextBox3
        '
        Me.TextBox3.DataField = "CHUMON_NO"
        Me.TextBox3.DistinctField = ""
        Me.TextBox3.Height = 0.1574803!
        Me.TextBox3.Left = 8.0!
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TextBox3.SummaryGroup = ""
        Me.TextBox3.Text = "29999999"
        Me.TextBox3.Top = 7.450581E-9!
        Me.TextBox3.Width = 0.6299213!
        '
        'TextBox5
        '
        Me.TextBox5.DataField = "SYUKA_SIJI_NO"
        Me.TextBox5.DistinctField = ""
        Me.TextBox5.Height = 0.1574803!
        Me.TextBox5.Left = 9.0!
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TextBox5.SummaryGroup = ""
        Me.TextBox5.Text = "29999999"
        Me.TextBox5.Top = 7.450581E-9!
        Me.TextBox5.Width = 0.6299213!
        '
        'FOT_伝票NO
        '
        Me.FOT_伝票NO.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.Line2})
        Me.FOT_伝票NO.Height = 0.01!
        Me.FOT_伝票NO.Name = "FOT_伝票NO"
        Me.FOT_伝票NO.Tag = ""
        '
        'rpt_CS_SY002_R01
        '
        Me.MasterReport = False
        Me.PageSettings.DefaultPaperSize = False
        Me.PageSettings.Margins.Bottom = 0.07874016!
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
        Me.Sections.Add(Me.GRP_倉庫)
        Me.Sections.Add(Me.GRP_出荷日)
        Me.Sections.Add(Me.GRP_ルート)
        Me.Sections.Add(Me.GRP_伝票NO)
        Me.Sections.Add(Me.GRP_得意先)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.FOT_得意先)
        Me.Sections.Add(Me.FOT_伝票NO)
        Me.Sections.Add(Me.FOT_ルート)
        Me.Sections.Add(Me.FOT_出荷日)
        Me.Sections.Add(Me.FOT_倉庫)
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
        CType(Me.LBL_TOKUI_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_COMPANY_COM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_H_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_H_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_H_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_INPUT_TANCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_INPUT_TANCD_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HIN_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HINCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE_NAME_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HIN_NAME_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SIZE_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_HINCD_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COLOR_NAME_CHILD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_KBN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_CD_2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_nonyuna, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_denno, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_biko, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COMPANY_COM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DENPYO_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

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
    Private WithEvents TXT_INPUT_TANCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LBL_SYUKA_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_INPUT_TANCD_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line3 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_SIZE_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HIN_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_SIZE As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HINCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COLOR As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line14 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents LBL_TOKUI_CD As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label18 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label19 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label21 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label24 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Line15 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Label25 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label26 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents LBL_COMPANY_COM As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_COLOR_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_DTL_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents LIN_DTL As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_DTL_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_H_SYUKA_DAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label5 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_outputUser As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label1 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Line1 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents Label3 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label4 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label7 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label8 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents GRP_ルート As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents FOT_ルート As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents GRP_出荷日 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents FOT_出荷日 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents GRP_倉庫 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents FOT_倉庫 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents GRP_得意先 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents FOT_得意先 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents TXT_TOKUI_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_TOKUI_CD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_TOKUI_CD_2 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line2 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TXT_nonyuna As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_denno As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox21 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox22 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox29 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox30 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_biko As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label2 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label6 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TextBox11 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COMPANY_COM As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox1 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label9 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TXT_H_SYUKA_SOKO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_H_SYUKA_SOKO_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label10 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TextBox4 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label11 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents GroupHeader1 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents GroupFooter1 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents GRP_伝票NO As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
    Private WithEvents FOT_伝票NO As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
    Private WithEvents TXT_DENPYO_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
    Private WithEvents TextBox3 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox5 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox6 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_SIZE_NAME_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HIN_NAME_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_SIZE_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_HINCD_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COLOR_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_COLOR_NAME_CHILD As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TXT_KBN As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents Label12 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label13 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents Label14 As GrapeCity.ActiveReports.SectionReportModel.Label
    Private WithEvents TextBox2 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox7 As GrapeCity.ActiveReports.SectionReportModel.TextBox
    Private WithEvents TextBox8 As GrapeCity.ActiveReports.SectionReportModel.TextBox
End Class
