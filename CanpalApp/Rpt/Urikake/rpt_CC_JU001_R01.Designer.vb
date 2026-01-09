<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class rpt_CC_JU001_R01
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
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(rpt_CC_JU001_R01))
        Me.PageHeader = New GrapeCity.ActiveReports.SectionReportModel.PageHeader()
        Me.Detail = New GrapeCity.ActiveReports.SectionReportModel.Detail()
        Me.TXT_DTL_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_RPT_TYPE_DTL = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox8 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox9 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox10 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox12 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox13 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox14 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_CHILD_STOCK_BACD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox16 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox17 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LIN_CHILD = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TextBox15 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SET_KBN = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_size = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_hnna = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_kbn = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_hncd = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox2 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox4 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox5 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox6 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox7 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_DTL_JYUCHU_UNIT_PRICE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LIN_DTL = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_denno = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.PageFooter = New GrapeCity.ActiveReports.SectionReportModel.PageFooter()
        Me.TXT_TTL_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TTL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.GRP_受注番号 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.TXT_TOKUI_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_nonyuna = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_JYUCYU_DAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_CHUMON_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SYUKA_DAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_JYUCYU_NO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TOKUI_CD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_NOHIN_DAY = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_EIGYO_BU_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TANCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TANCD_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_EIGYO_BU = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_ROOT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SYUKA_SOKO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SYUKA_SOKO_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line4 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_TOKUI_CD_2 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox21 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox22 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_ADD_USER = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_ADD_USER_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox29 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox30 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox1 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox3 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SAKI_SOKO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SAKI_SOKO_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox18 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TextBox19 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.FOT_受注番号 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.TXT_biko = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line2 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TextBox11 = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_COMPANY_COM = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Line6 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_TTL_G_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_TTL_G_SURYO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label6 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line5 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.GroupHeader1 = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.GroupFooter1 = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_入力ユーザ = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.入力ユーザー = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_RPT_TYPE = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.TXT_page_title = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign14 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_total_page = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_sign13 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_output_date = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_page_number = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_prg = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_CHUMON_NO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_JYUCYU_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign39 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign40 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_sign30 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_JYUCHU_UNIT_PRICE = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_AMOUNT = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_INPUT_TANCD = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_INPUT_TANCD = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_SYUKA_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_INPUT_TANCD_NAME = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.LBL_DTL_ORDERNO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line14 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.LBL_JYUCYU_1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_SYUKA_1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_SUB_JYUCYU_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_JYUCYU_NO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label11 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_ROOT = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_TANCD = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_EIGYO_BU = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_SYUKA_SOKO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label16 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_TOKUI_CD = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label18 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label19 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label20 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label21 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label22 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label24 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_ORIGINAL_UNIT_PRICE = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label25 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label26 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_DTL_BIKO1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_DTL_BIKO2 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label29 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_COMPANY_COM = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Line15 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line3 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.Line1 = New GrapeCity.ActiveReports.SectionReportModel.Line()
        Me.TXT_JYUCYU_DAY_FR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_JYUCYU_DAY_TO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SYUKA_DAY_FR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_SYUKA_DAY_TO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label4 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_STATUS_KBN = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label5 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_outputUser = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label7 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_SAKI_SOKO = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_RPT_TYPE = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.Label1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.Label3 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_URI_DAY = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.LBL_URI_1 = New GrapeCity.ActiveReports.SectionReportModel.Label()
        Me.TXT_URI_DAY_FR = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.TXT_URI_DAY_TO = New GrapeCity.ActiveReports.SectionReportModel.TextBox()
        Me.FOT_RPT_TYPE = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        Me.GRP_商品コード = New GrapeCity.ActiveReports.SectionReportModel.GroupHeader()
        Me.FOT_商品コード = New GrapeCity.ActiveReports.SectionReportModel.GroupFooter()
        CType(Me.TXT_DTL_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_RPT_TYPE_DTL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CHILD_STOCK_BACD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SET_KBN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_size, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_hnna, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_kbn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_hncd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_ORIGINAL_UNIT_PRICE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_DTL_JYUCHU_UNIT_PRICE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_denno, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TTL_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TTL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_nonyuna, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_CHUMON_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_JYUCYU_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_NOHIN_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_EIGYO_BU_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TANCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TANCD_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_EIGYO_BU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_ROOT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TOKUI_CD_2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_ADD_USER, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_ADD_USER_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SAKI_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SAKI_SOKO_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_biko, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_COMPANY_COM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TTL_G_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_TTL_G_SURYO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_CHUMON_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_sign30, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCHU_UNIT_PRICE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_AMOUNT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_INPUT_TANCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_INPUT_TANCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_INPUT_TANCD_NAME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_DTL_ORDERNO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCYU_1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SYUKA_1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SUB_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_JYUCYU_NO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_ROOT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_TANCD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_EIGYO_BU, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_TOKUI_CD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label20, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label22, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_ORIGINAL_UNIT_PRICE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_DTL_BIKO1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_DTL_BIKO2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label29, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_COMPANY_COM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_JYUCYU_DAY_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_JYUCYU_DAY_TO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_DAY_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_SYUKA_DAY_TO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_STATUS_KBN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_SAKI_SOKO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_RPT_TYPE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_URI_DAY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LBL_URI_1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_URI_DAY_FR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_URI_DAY_TO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'PageHeader
        '
        Me.PageHeader.Height = 0.0!
        Me.PageHeader.Name = "PageHeader"
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_DTL_NO, Me.TXT_RPT_TYPE_DTL, Me.TextBox8, Me.TextBox9, Me.TextBox10, Me.TextBox12, Me.TextBox13, Me.TextBox14, Me.TXT_CHILD_STOCK_BACD, Me.TextBox16, Me.TextBox17, Me.LIN_CHILD, Me.TextBox15, Me.TXT_SET_KBN})
        Me.Detail.Height = 0.1574803!
        Me.Detail.Name = "Detail"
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
        'TXT_RPT_TYPE_DTL
        '
        Me.TXT_RPT_TYPE_DTL.DataField = "RPT_TYPE"
        Me.TXT_RPT_TYPE_DTL.DistinctField = ""
        Me.TXT_RPT_TYPE_DTL.Height = 0.1574803!
        Me.TXT_RPT_TYPE_DTL.Left = 0.2362204!
        Me.TXT_RPT_TYPE_DTL.Name = "TXT_RPT_TYPE_DTL"
        Me.TXT_RPT_TYPE_DTL.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_RPT_TYPE_DTL.SummaryGroup = ""
        Me.TXT_RPT_TYPE_DTL.Text = "9"
        Me.TXT_RPT_TYPE_DTL.Top = 0.0!
        Me.TXT_RPT_TYPE_DTL.Visible = False
        Me.TXT_RPT_TYPE_DTL.Width = 0.2362205!
        '
        'TextBox8
        '
        Me.TextBox8.DataField = "CHILD_SIZE_NAME"
        Me.TextBox8.Height = 0.1574803!
        Me.TextBox8.Left = 4.834646!
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox8.Text = "--------10----16"
        Me.TextBox8.Top = 0.0!
        Me.TextBox8.Width = 0.944882!
        '
        'TextBox9
        '
        Me.TextBox9.DataField = "CHILD_NAME"
        Me.TextBox9.Height = 0.1574803!
        Me.TextBox9.Left = 2.708662!
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox9.Text = "--------10--------20--------30----36"
        Me.TextBox9.Top = 0.0!
        Me.TextBox9.Width = 2.125984!
        '
        'TextBox10
        '
        Me.TextBox10.DataField = "CHILD_SIZE"
        Me.TextBox10.Height = 0.1574803!
        Me.TextBox10.Left = 2.393701!
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox10.Text = "99"
        Me.TextBox10.Top = 0.0!
        Me.TextBox10.Width = 0.1574804!
        '
        'TextBox12
        '
        Me.TextBox12.DataField = "CHILD_HINCD"
        Me.TextBox12.Height = 0.1574803!
        Me.TextBox12.Left = 2.0!
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox12.Text = "999999"
        Me.TextBox12.Top = 0.0!
        Me.TextBox12.Width = 0.3937007!
        '
        'TextBox13
        '
        Me.TextBox13.DataField = "CHILD_COLOR"
        Me.TextBox13.Height = 0.1574803!
        Me.TextBox13.Left = 2.551182!
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox13.Text = "99"
        Me.TextBox13.Top = 0.0!
        Me.TextBox13.Width = 0.1574804!
        '
        'TextBox14
        '
        Me.TextBox14.DataField = "CHILD_COLOR_NAME"
        Me.TextBox14.Height = 0.1574803!
        Me.TextBox14.Left = 5.779529!
        Me.TextBox14.Name = "TextBox14"
        Me.TextBox14.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox14.Text = "--------10----16"
        Me.TextBox14.Top = 0.0!
        Me.TextBox14.Width = 0.944882!
        '
        'TXT_CHILD_STOCK_BACD
        '
        Me.TXT_CHILD_STOCK_BACD.DataField = "CHILD_STOCK_BACD"
        Me.TXT_CHILD_STOCK_BACD.DistinctField = ""
        Me.TXT_CHILD_STOCK_BACD.Height = 0.1574803!
        Me.TXT_CHILD_STOCK_BACD.Left = 1.0!
        Me.TXT_CHILD_STOCK_BACD.Name = "TXT_CHILD_STOCK_BACD"
        Me.TXT_CHILD_STOCK_BACD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_CHILD_STOCK_BACD.SummaryGroup = ""
        Me.TXT_CHILD_STOCK_BACD.Text = "99999"
        Me.TXT_CHILD_STOCK_BACD.Top = 0.0!
        Me.TXT_CHILD_STOCK_BACD.Width = 0.3149606!
        '
        'TextBox16
        '
        Me.TextBox16.DataField = "CHILD_STOCK_BANAME"
        Me.TextBox16.DistinctField = ""
        Me.TextBox16.Height = 0.1574803!
        Me.TextBox16.Left = 1.31496!
        Me.TextBox16.Name = "TextBox16"
        Me.TextBox16.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TextBox16.SummaryGroup = ""
        Me.TextBox16.Tag = ""
        Me.TextBox16.Text = "----5"
        Me.TextBox16.Top = 0.0!
        Me.TextBox16.Width = 0.6850395!
        '
        'TextBox17
        '
        Me.TextBox17.CanGrow = False
        Me.TextBox17.DataField = "CHILD_SURYO"
        Me.TextBox17.DistinctField = ""
        Me.TextBox17.Height = 0.1574803!
        Me.TextBox17.Left = 6.9!
        Me.TextBox17.Name = "TextBox17"
        Me.TextBox17.OutputFormat = resources.GetString("TextBox17.OutputFormat")
        Me.TextBox17.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TextBox17.SummaryGroup = ""
        Me.TextBox17.Text = "99,999"
        Me.TextBox17.Top = 0.0!
        Me.TextBox17.Width = 0.7086618!
        '
        'LIN_CHILD
        '
        Me.LIN_CHILD.Height = 0.0!
        Me.LIN_CHILD.Left = 1.0!
        Me.LIN_CHILD.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dot
        Me.LIN_CHILD.LineWeight = 1.0!
        Me.LIN_CHILD.Name = "LIN_CHILD"
        Me.LIN_CHILD.Top = 0.0!
        Me.LIN_CHILD.Width = 10.35256!
        Me.LIN_CHILD.X1 = 1.0!
        Me.LIN_CHILD.X2 = 11.35256!
        Me.LIN_CHILD.Y1 = 0.0!
        Me.LIN_CHILD.Y2 = 0.0!
        '
        'TextBox15
        '
        Me.TextBox15.DataField = "CHILD_SYUKA_DAY"
        Me.TextBox15.DistinctField = ""
        Me.TextBox15.Height = 0.1574803!
        Me.TextBox15.Left = 8.0!
        Me.TextBox15.Name = "TextBox15"
        Me.TextBox15.OutputFormat = resources.GetString("TextBox15.OutputFormat")
        Me.TextBox15.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TextBox15.SummaryGroup = ""
        Me.TextBox15.Text = "2016/12/31"
        Me.TextBox15.Top = 0.0!
        Me.TextBox15.Width = 0.6897641!
        '
        'TXT_SET_KBN
        '
        Me.TXT_SET_KBN.DataField = "CHILD_KBN"
        Me.TXT_SET_KBN.DistinctField = ""
        Me.TXT_SET_KBN.Height = 0.1574803!
        Me.TXT_SET_KBN.Left = 11.1!
        Me.TXT_SET_KBN.Name = "TXT_SET_KBN"
        Me.TXT_SET_KBN.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_SET_KBN.SummaryGroup = ""
        Me.TXT_SET_KBN.Text = "99"
        Me.TXT_SET_KBN.Top = 0.0!
        Me.TXT_SET_KBN.Visible = False
        Me.TXT_SET_KBN.Width = 0.2362205!
        '
        'TXT_size
        '
        Me.TXT_size.DataField = "DTL_SIZE_NAME"
        Me.TXT_size.Height = 0.1574803!
        Me.TXT_size.Left = 3.534646!
        Me.TXT_size.Name = "TXT_size"
        Me.TXT_size.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_size.Text = "--------10----16"
        Me.TXT_size.Top = 0.0!
        Me.TXT_size.Width = 0.9448818!
        '
        'TXT_hnna
        '
        Me.TXT_hnna.DataField = "DTL_NAME"
        Me.TXT_hnna.Height = 0.1574803!
        Me.TXT_hnna.Left = 1.408662!
        Me.TXT_hnna.Name = "TXT_hnna"
        Me.TXT_hnna.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_hnna.Text = "--------10--------20--------30----36"
        Me.TXT_hnna.Top = 0.0!
        Me.TXT_hnna.Width = 2.125984!
        '
        'TXT_kbn
        '
        Me.TXT_kbn.DataField = "DTL_SIZE"
        Me.TXT_kbn.Height = 0.1574803!
        Me.TXT_kbn.Left = 1.093701!
        Me.TXT_kbn.Name = "TXT_kbn"
        Me.TXT_kbn.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_kbn.Text = "99"
        Me.TXT_kbn.Top = 0.0!
        Me.TXT_kbn.Width = 0.1574804!
        '
        'TXT_hncd
        '
        Me.TXT_hncd.DataField = "DTL_HINCD"
        Me.TXT_hncd.Height = 0.1574803!
        Me.TXT_hncd.Left = 0.7!
        Me.TXT_hncd.Name = "TXT_hncd"
        Me.TXT_hncd.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_hncd.Text = "999999"
        Me.TXT_hncd.Top = 0.0!
        Me.TXT_hncd.Width = 0.3937007!
        '
        'TextBox2
        '
        Me.TextBox2.DataField = "DTL_COLOR"
        Me.TextBox2.Height = 0.1574803!
        Me.TextBox2.Left = 1.251182!
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox2.Text = "99"
        Me.TextBox2.Top = 0.0!
        Me.TextBox2.Width = 0.1574804!
        '
        'TextBox4
        '
        Me.TextBox4.DataField = "DTL_BIKO1"
        Me.TextBox4.Height = 0.1574803!
        Me.TextBox4.Left = 8.337795!
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox4.Text = "--------1012"
        Me.TextBox4.Top = 0.0!
        Me.TextBox4.Width = 2.712205!
        '
        'TextBox5
        '
        Me.TextBox5.DataField = "DTL_BIKO2"
        Me.TextBox5.Height = 0.1574803!
        Me.TextBox5.Left = 9.3!
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox5.Text = "--------1012"
        Me.TextBox5.Top = 0.0!
        Me.TextBox5.Width = 0.9622046!
        '
        'TextBox6
        '
        Me.TextBox6.DataField = "DTL_ORDER_NO"
        Me.TextBox6.Height = 0.1574803!
        Me.TextBox6.Left = 10.26221!
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox6.Text = "--------1012"
        Me.TextBox6.Top = 0.0!
        Me.TextBox6.Width = 1.137795!
        '
        'TextBox7
        '
        Me.TextBox7.DataField = "DTL_COLOR_NAME"
        Me.TextBox7.Height = 0.1574803!
        Me.TextBox7.Left = 4.479528!
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox7.Text = "--------10----16"
        Me.TextBox7.Top = 0.0!
        Me.TextBox7.Width = 0.944882!
        '
        'TXT_DTL_SURYO
        '
        Me.TXT_DTL_SURYO.CanGrow = False
        Me.TXT_DTL_SURYO.DataField = "DTL_SURYO"
        Me.TXT_DTL_SURYO.DistinctField = ""
        Me.TXT_DTL_SURYO.Height = 0.1574803!
        Me.TXT_DTL_SURYO.Left = 5.50315!
        Me.TXT_DTL_SURYO.Name = "TXT_DTL_SURYO"
        Me.TXT_DTL_SURYO.OutputFormat = resources.GetString("TXT_DTL_SURYO.OutputFormat")
        Me.TXT_DTL_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_SURYO.SummaryGroup = ""
        Me.TXT_DTL_SURYO.Text = "99,999"
        Me.TXT_DTL_SURYO.Top = 0.0!
        Me.TXT_DTL_SURYO.Width = 0.7086615!
        '
        'TXT_DTL_ORIGINAL_UNIT_PRICE
        '
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.CanGrow = False
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.DataField = "DTL_ORIGINAL_UNIT_PRICE"
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.DistinctField = ""
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Height = 0.1574803!
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Left = 6.920473!
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Name = "TXT_DTL_ORIGINAL_UNIT_PRICE"
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.OutputFormat = resources.GetString("TXT_DTL_ORIGINAL_UNIT_PRICE.OutputFormat")
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.SummaryGroup = ""
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Text = "99,999"
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Top = 0.0!
        Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Width = 0.7086615!
        '
        'TXT_DTL_AMOUNT
        '
        Me.TXT_DTL_AMOUNT.CanGrow = False
        Me.TXT_DTL_AMOUNT.DataField = "DTL_AMOUNT"
        Me.TXT_DTL_AMOUNT.DistinctField = ""
        Me.TXT_DTL_AMOUNT.Height = 0.1574803!
        Me.TXT_DTL_AMOUNT.Left = 7.629135!
        Me.TXT_DTL_AMOUNT.Name = "TXT_DTL_AMOUNT"
        Me.TXT_DTL_AMOUNT.OutputFormat = resources.GetString("TXT_DTL_AMOUNT.OutputFormat")
        Me.TXT_DTL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_AMOUNT.SummaryGroup = ""
        Me.TXT_DTL_AMOUNT.Text = "99,999"
        Me.TXT_DTL_AMOUNT.Top = 0.0!
        Me.TXT_DTL_AMOUNT.Width = 0.7086615!
        '
        'TXT_DTL_JYUCHU_UNIT_PRICE
        '
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.CanGrow = False
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.DataField = "DTL_JYUCHU_UNIT_PRICE"
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.DistinctField = ""
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Height = 0.1574803!
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Left = 6.211812!
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Name = "TXT_DTL_JYUCHU_UNIT_PRICE"
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.OutputFormat = resources.GetString("TXT_DTL_JYUCHU_UNIT_PRICE.OutputFormat")
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.SummaryGroup = ""
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Text = "99,999"
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Top = 0.0!
        Me.TXT_DTL_JYUCHU_UNIT_PRICE.Width = 0.7086615!
        '
        'LIN_DTL
        '
        Me.LIN_DTL.Height = 0.0!
        Me.LIN_DTL.Left = 0.7!
        Me.LIN_DTL.LineStyle = GrapeCity.ActiveReports.SectionReportModel.LineStyle.Dot
        Me.LIN_DTL.LineWeight = 1.0!
        Me.LIN_DTL.Name = "LIN_DTL"
        Me.LIN_DTL.Top = 0.0!
        Me.LIN_DTL.Width = 10.65256!
        Me.LIN_DTL.X1 = 0.7!
        Me.LIN_DTL.X2 = 11.35256!
        Me.LIN_DTL.Y1 = 0.0!
        Me.LIN_DTL.Y2 = 0.0!
        '
        'TXT_denno
        '
        Me.TXT_denno.DataField = "NONYU_CD"
        Me.TXT_denno.Height = 0.1574803!
        Me.TXT_denno.Left = 5.590551!
        Me.TXT_denno.Name = "TXT_denno"
        Me.TXT_denno.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_denno.Text = "99999"
        Me.TXT_denno.Top = 0.1574803!
        Me.TXT_denno.Width = 0.3543307!
        '
        'PageFooter
        '
        Me.PageFooter.Height = 0.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'TXT_TTL_SURYO
        '
        Me.TXT_TTL_SURYO.CanGrow = False
        Me.TXT_TTL_SURYO.DataField = "DTL_SURYO"
        Me.TXT_TTL_SURYO.DistinctField = ""
        Me.TXT_TTL_SURYO.Height = 0.1574803!
        Me.TXT_TTL_SURYO.Left = 5.118111!
        Me.TXT_TTL_SURYO.Name = "TXT_TTL_SURYO"
        Me.TXT_TTL_SURYO.OutputFormat = resources.GetString("TXT_TTL_SURYO.OutputFormat")
        Me.TXT_TTL_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_TTL_SURYO.SummaryGroup = ""
        Me.TXT_TTL_SURYO.Text = "99,999.99"
        Me.TXT_TTL_SURYO.Top = 0.0!
        Me.TXT_TTL_SURYO.Width = 1.102363!
        '
        'TXT_TTL_AMOUNT
        '
        Me.TXT_TTL_AMOUNT.CanGrow = False
        Me.TXT_TTL_AMOUNT.DataField = "DTL_AMOUNT"
        Me.TXT_TTL_AMOUNT.DistinctField = ""
        Me.TXT_TTL_AMOUNT.Height = 0.1574803!
        Me.TXT_TTL_AMOUNT.Left = 7.480316!
        Me.TXT_TTL_AMOUNT.Name = "TXT_TTL_AMOUNT"
        Me.TXT_TTL_AMOUNT.OutputFormat = resources.GetString("TXT_TTL_AMOUNT.OutputFormat")
        Me.TXT_TTL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_TTL_AMOUNT.SummaryGroup = ""
        Me.TXT_TTL_AMOUNT.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
        Me.TXT_TTL_AMOUNT.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.GrandTotal
        Me.TXT_TTL_AMOUNT.Text = "99,999.99"
        Me.TXT_TTL_AMOUNT.Top = 0.0!
        Me.TXT_TTL_AMOUNT.Width = 0.8661456!
        '
        'Label2
        '
        Me.Label2.Height = 0.1574803!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 0.0!
        Me.Label2.Name = "Label2"
        Me.Label2.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: middl" & _
    "e; ddo-char-set: 1"
        Me.Label2.Text = "合計"
        Me.Label2.Top = 0.0!
        Me.Label2.Width = 0.6299213!
        '
        'GRP_受注番号
        '
        Me.GRP_受注番号.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_TOKUI_NAME, Me.TXT_nonyuna, Me.TXT_JYUCYU_DAY, Me.TXT_CHUMON_NO, Me.TXT_SYUKA_DAY, Me.TXT_JYUCYU_NO, Me.TXT_TOKUI_CD, Me.TXT_denno, Me.TXT_NOHIN_DAY, Me.TXT_EIGYO_BU_NAME, Me.TXT_TANCD, Me.TXT_TANCD_NAME, Me.TXT_EIGYO_BU, Me.TXT_ROOT, Me.TXT_SYUKA_SOKO, Me.TXT_SYUKA_SOKO_NAME, Me.Line4, Me.TXT_TOKUI_CD_2, Me.TextBox21, Me.TextBox22, Me.TXT_ADD_USER, Me.TXT_ADD_USER_NAME, Me.TextBox29, Me.TextBox30, Me.TextBox1, Me.TextBox3, Me.TXT_SAKI_SOKO, Me.TXT_SAKI_SOKO_NAME, Me.TextBox18, Me.TextBox19})
        Me.GRP_受注番号.DataField = "JYUCYU_NO"
        Me.GRP_受注番号.GroupKeepTogether = GrapeCity.ActiveReports.SectionReportModel.GroupKeepTogether.All
        Me.GRP_受注番号.Height = 0.4933071!
        Me.GRP_受注番号.KeepTogether = True
        Me.GRP_受注番号.Name = "GRP_受注番号"
        Me.GRP_受注番号.Tag = ""
        '
        'TXT_TOKUI_NAME
        '
        Me.TXT_TOKUI_NAME.DataField = "TOKUI_NAME"
        Me.TXT_TOKUI_NAME.DistinctField = ""
        Me.TXT_TOKUI_NAME.Height = 0.1574803!
        Me.TXT_TOKUI_NAME.Left = 6.299213!
        Me.TXT_TOKUI_NAME.Name = "TXT_TOKUI_NAME"
        Me.TXT_TOKUI_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_NAME.SummaryGroup = ""
        Me.TXT_TOKUI_NAME.Text = "----------------------------30"
        Me.TXT_TOKUI_NAME.Top = 0.0!
        Me.TXT_TOKUI_NAME.Width = 1.771654!
        '
        'TXT_nonyuna
        '
        Me.TXT_nonyuna.DataField = "NONYU_NAME"
        Me.TXT_nonyuna.Height = 0.1574803!
        Me.TXT_nonyuna.Left = 6.299213!
        Me.TXT_nonyuna.Name = "TXT_nonyuna"
        Me.TXT_nonyuna.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_nonyuna.Text = "----------------------------30"
        Me.TXT_nonyuna.Top = 0.1574803!
        Me.TXT_nonyuna.Width = 1.771654!
        '
        'TXT_JYUCYU_DAY
        '
        Me.TXT_JYUCYU_DAY.DataField = "JYUCYU_DAY"
        Me.TXT_JYUCYU_DAY.DistinctField = ""
        Me.TXT_JYUCYU_DAY.Height = 0.1574803!
        Me.TXT_JYUCYU_DAY.Left = 0.0!
        Me.TXT_JYUCYU_DAY.Name = "TXT_JYUCYU_DAY"
        Me.TXT_JYUCYU_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_JYUCYU_DAY.SummaryGroup = ""
        Me.TXT_JYUCYU_DAY.Text = "2016/12/31"
        Me.TXT_JYUCYU_DAY.Top = 0.0!
        Me.TXT_JYUCYU_DAY.Width = 0.6897641!
        '
        'TXT_CHUMON_NO
        '
        Me.TXT_CHUMON_NO.DataField = "CHUMON_NO"
        Me.TXT_CHUMON_NO.DistinctField = ""
        Me.TXT_CHUMON_NO.Height = 0.1574803!
        Me.TXT_CHUMON_NO.Left = 1.338583!
        Me.TXT_CHUMON_NO.Name = "TXT_CHUMON_NO"
        Me.TXT_CHUMON_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_CHUMON_NO.SummaryGroup = ""
        Me.TXT_CHUMON_NO.Text = "-------8"
        Me.TXT_CHUMON_NO.Top = 0.0!
        Me.TXT_CHUMON_NO.Width = 0.7086613!
        '
        'TXT_SYUKA_DAY
        '
        Me.TXT_SYUKA_DAY.DataField = "SYUKA_DAY"
        Me.TXT_SYUKA_DAY.DistinctField = ""
        Me.TXT_SYUKA_DAY.Height = 0.1574803!
        Me.TXT_SYUKA_DAY.Left = 2.834646!
        Me.TXT_SYUKA_DAY.Name = "TXT_SYUKA_DAY"
        Me.TXT_SYUKA_DAY.OutputFormat = resources.GetString("TXT_SYUKA_DAY.OutputFormat")
        Me.TXT_SYUKA_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SYUKA_DAY.SummaryGroup = ""
        Me.TXT_SYUKA_DAY.Text = "2016/12/31"
        Me.TXT_SYUKA_DAY.Top = 0.3149607!
        Me.TXT_SYUKA_DAY.Width = 0.6897641!
        '
        'TXT_JYUCYU_NO
        '
        Me.TXT_JYUCYU_NO.DataField = "JYUCYU_NO"
        Me.TXT_JYUCYU_NO.DistinctField = ""
        Me.TXT_JYUCYU_NO.Height = 0.1574803!
        Me.TXT_JYUCYU_NO.Left = 0.7086615!
        Me.TXT_JYUCYU_NO.Name = "TXT_JYUCYU_NO"
        Me.TXT_JYUCYU_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_JYUCYU_NO.SummaryGroup = ""
        Me.TXT_JYUCYU_NO.Text = "29999999"
        Me.TXT_JYUCYU_NO.Top = 0.0!
        Me.TXT_JYUCYU_NO.Width = 0.6299213!
        '
        'TXT_TOKUI_CD
        '
        Me.TXT_TOKUI_CD.DataField = "TOKUI_CD"
        Me.TXT_TOKUI_CD.DistinctField = ""
        Me.TXT_TOKUI_CD.Height = 0.1574803!
        Me.TXT_TOKUI_CD.Left = 5.590551!
        Me.TXT_TOKUI_CD.Name = "TXT_TOKUI_CD"
        Me.TXT_TOKUI_CD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_CD.SummaryGroup = ""
        Me.TXT_TOKUI_CD.Text = "99999"
        Me.TXT_TOKUI_CD.Top = 0.0!
        Me.TXT_TOKUI_CD.Width = 0.3543307!
        '
        'TXT_NOHIN_DAY
        '
        Me.TXT_NOHIN_DAY.DataField = "NOHIN_DAY"
        Me.TXT_NOHIN_DAY.DistinctField = ""
        Me.TXT_NOHIN_DAY.Height = 0.1574803!
        Me.TXT_NOHIN_DAY.Left = 4.094489!
        Me.TXT_NOHIN_DAY.Name = "TXT_NOHIN_DAY"
        Me.TXT_NOHIN_DAY.OutputFormat = resources.GetString("TXT_NOHIN_DAY.OutputFormat")
        Me.TXT_NOHIN_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_NOHIN_DAY.SummaryGroup = ""
        Me.TXT_NOHIN_DAY.Text = "2016/12/31"
        Me.TXT_NOHIN_DAY.Top = 0.3149607!
        Me.TXT_NOHIN_DAY.Width = 0.6897641!
        '
        'TXT_EIGYO_BU_NAME
        '
        Me.TXT_EIGYO_BU_NAME.DataField = "EIGYO_BUCD_NAME"
        Me.TXT_EIGYO_BU_NAME.DistinctField = ""
        Me.TXT_EIGYO_BU_NAME.Height = 0.1574803!
        Me.TXT_EIGYO_BU_NAME.Left = 2.283465!
        Me.TXT_EIGYO_BU_NAME.Name = "TXT_EIGYO_BU_NAME"
        Me.TXT_EIGYO_BU_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_EIGYO_BU_NAME.SummaryGroup = ""
        Me.TXT_EIGYO_BU_NAME.Text = "-------8"
        Me.TXT_EIGYO_BU_NAME.Top = 0.0!
        Me.TXT_EIGYO_BU_NAME.Width = 0.5511814!
        '
        'TXT_TANCD
        '
        Me.TXT_TANCD.DataField = "TANCD"
        Me.TXT_TANCD.DistinctField = ""
        Me.TXT_TANCD.Height = 0.1574803!
        Me.TXT_TANCD.Left = 2.834646!
        Me.TXT_TANCD.Name = "TXT_TANCD"
        Me.TXT_TANCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TANCD.SummaryGroup = ""
        Me.TXT_TANCD.Text = "99999"
        Me.TXT_TANCD.Top = 0.0!
        Me.TXT_TANCD.Width = 0.3937009!
        '
        'TXT_TANCD_NAME
        '
        Me.TXT_TANCD_NAME.DataField = "TANCD_NAME"
        Me.TXT_TANCD_NAME.DistinctField = ""
        Me.TXT_TANCD_NAME.Height = 0.1574803!
        Me.TXT_TANCD_NAME.Left = 3.149606!
        Me.TXT_TANCD_NAME.Name = "TXT_TANCD_NAME"
        Me.TXT_TANCD_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TANCD_NAME.SummaryGroup = ""
        Me.TXT_TANCD_NAME.Text = "--------10----16"
        Me.TXT_TANCD_NAME.Top = 0.0!
        Me.TXT_TANCD_NAME.Width = 0.9448824!
        '
        'TXT_EIGYO_BU
        '
        Me.TXT_EIGYO_BU.DataField = "EIGYO_BUCD"
        Me.TXT_EIGYO_BU.DistinctField = ""
        Me.TXT_EIGYO_BU.Height = 0.1574803!
        Me.TXT_EIGYO_BU.Left = 2.047244!
        Me.TXT_EIGYO_BU.Name = "TXT_EIGYO_BU"
        Me.TXT_EIGYO_BU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_EIGYO_BU.SummaryGroup = ""
        Me.TXT_EIGYO_BU.Text = "999"
        Me.TXT_EIGYO_BU.Top = 0.0!
        Me.TXT_EIGYO_BU.Width = 0.2287425!
        '
        'TXT_ROOT
        '
        Me.TXT_ROOT.DataField = "ROOT_NO"
        Me.TXT_ROOT.DistinctField = ""
        Me.TXT_ROOT.Height = 0.1574803!
        Me.TXT_ROOT.Left = 4.8!
        Me.TXT_ROOT.Name = "TXT_ROOT"
        Me.TXT_ROOT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_ROOT.SummaryGroup = ""
        Me.TXT_ROOT.Text = "99"
        Me.TXT_ROOT.Top = 0.0!
        Me.TXT_ROOT.Width = 0.2362206!
        '
        'TXT_SYUKA_SOKO
        '
        Me.TXT_SYUKA_SOKO.DataField = "SYUKA_SOKO"
        Me.TXT_SYUKA_SOKO.DistinctField = ""
        Me.TXT_SYUKA_SOKO.Height = 0.1574803!
        Me.TXT_SYUKA_SOKO.Left = 0.7086616!
        Me.TXT_SYUKA_SOKO.Name = "TXT_SYUKA_SOKO"
        Me.TXT_SYUKA_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SYUKA_SOKO.SummaryGroup = ""
        Me.TXT_SYUKA_SOKO.Text = "99999"
        Me.TXT_SYUKA_SOKO.Top = 0.1574803!
        Me.TXT_SYUKA_SOKO.Width = 0.3149606!
        '
        'TXT_SYUKA_SOKO_NAME
        '
        Me.TXT_SYUKA_SOKO_NAME.DataField = "SYUKA_SOKO_NAME"
        Me.TXT_SYUKA_SOKO_NAME.DistinctField = ""
        Me.TXT_SYUKA_SOKO_NAME.Height = 0.1574803!
        Me.TXT_SYUKA_SOKO_NAME.Left = 1.023622!
        Me.TXT_SYUKA_SOKO_NAME.Name = "TXT_SYUKA_SOKO_NAME"
        Me.TXT_SYUKA_SOKO_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SYUKA_SOKO_NAME.SummaryGroup = ""
        Me.TXT_SYUKA_SOKO_NAME.Tag = ""
        Me.TXT_SYUKA_SOKO_NAME.Text = "--------10--------20"
        Me.TXT_SYUKA_SOKO_NAME.Top = 0.1574803!
        Me.TXT_SYUKA_SOKO_NAME.Width = 1.811024!
        '
        'Line4
        '
        Me.Line4.Height = 0.0!
        Me.Line4.Left = 0.7086615!
        Me.Line4.LineWeight = 1.0!
        Me.Line4.Name = "Line4"
        Me.Line4.Top = 0.472441!
        Me.Line4.Width = 10.65256!
        Me.Line4.X1 = 0.7086615!
        Me.Line4.X2 = 11.36122!
        Me.Line4.Y1 = 0.472441!
        Me.Line4.Y2 = 0.472441!
        '
        'TXT_TOKUI_CD_2
        '
        Me.TXT_TOKUI_CD_2.DataField = "TOKUI_CD_2"
        Me.TXT_TOKUI_CD_2.DistinctField = ""
        Me.TXT_TOKUI_CD_2.Height = 0.1574803!
        Me.TXT_TOKUI_CD_2.Left = 5.944882!
        Me.TXT_TOKUI_CD_2.Name = "TXT_TOKUI_CD_2"
        Me.TXT_TOKUI_CD_2.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_TOKUI_CD_2.SummaryGroup = ""
        Me.TXT_TOKUI_CD_2.Text = "9999"
        Me.TXT_TOKUI_CD_2.Top = 0.0!
        Me.TXT_TOKUI_CD_2.Width = 0.3543307!
        '
        'TextBox21
        '
        Me.TextBox21.DataField = "NONYU_CD_2"
        Me.TextBox21.Height = 0.1574803!
        Me.TextBox21.Left = 5.944882!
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
        Me.TextBox22.Left = 5.590551!
        Me.TextBox22.Name = "TextBox22"
        Me.TextBox22.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox22.Text = "03-9999-9999"
        Me.TextBox22.Top = 0.3149607!
        Me.TextBox22.Width = 0.7874008!
        '
        'TXT_ADD_USER
        '
        Me.TXT_ADD_USER.DataField = "ADD_USER"
        Me.TXT_ADD_USER.DistinctField = ""
        Me.TXT_ADD_USER.Height = 0.1574803!
        Me.TXT_ADD_USER.Left = 0.7086616!
        Me.TXT_ADD_USER.Name = "TXT_ADD_USER"
        Me.TXT_ADD_USER.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_ADD_USER.SummaryGroup = ""
        Me.TXT_ADD_USER.Text = "99999"
        Me.TXT_ADD_USER.Top = 0.3149607!
        Me.TXT_ADD_USER.Width = 0.3149606!
        '
        'TXT_ADD_USER_NAME
        '
        Me.TXT_ADD_USER_NAME.DataField = "ADD_USER_NAME"
        Me.TXT_ADD_USER_NAME.DistinctField = ""
        Me.TXT_ADD_USER_NAME.Height = 0.1574803!
        Me.TXT_ADD_USER_NAME.Left = 1.023622!
        Me.TXT_ADD_USER_NAME.Name = "TXT_ADD_USER_NAME"
        Me.TXT_ADD_USER_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_ADD_USER_NAME.SummaryGroup = ""
        Me.TXT_ADD_USER_NAME.Text = "--------10----16"
        Me.TXT_ADD_USER_NAME.Top = 0.3149607!
        Me.TXT_ADD_USER_NAME.Width = 1.811024!
        '
        'TextBox29
        '
        Me.TextBox29.DataField = "NONYU_ADRS1"
        Me.TextBox29.Height = 0.1574803!
        Me.TextBox29.Left = 8.070867!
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
        Me.TextBox30.Left = 8.070867!
        Me.TextBox30.Name = "TextBox30"
        Me.TextBox30.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox30.Text = "--------10--------20--------30--------40--------50"
        Me.TextBox30.Top = 0.3149607!
        Me.TextBox30.Width = 3.346457!
        '
        'TextBox1
        '
        Me.TextBox1.DataField = "NONYU_ZIPCD"
        Me.TextBox1.Height = 0.1574803!
        Me.TextBox1.Left = 8.267717!
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox1.Text = "999-9999"
        Me.TextBox1.Top = 0.0!
        Me.TextBox1.Width = 0.7874007!
        '
        'TextBox3
        '
        Me.TextBox3.Height = 0.1574803!
        Me.TextBox3.Left = 8.070867!
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TextBox3.Text = "〒"
        Me.TextBox3.Top = 0.0!
        Me.TextBox3.Width = 0.196851!
        '
        'TXT_SAKI_SOKO
        '
        Me.TXT_SAKI_SOKO.DataField = "SAKI_SOKO"
        Me.TXT_SAKI_SOKO.DistinctField = ""
        Me.TXT_SAKI_SOKO.Height = 0.1574803!
        Me.TXT_SAKI_SOKO.Left = 2.834646!
        Me.TXT_SAKI_SOKO.Name = "TXT_SAKI_SOKO"
        Me.TXT_SAKI_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SAKI_SOKO.SummaryGroup = ""
        Me.TXT_SAKI_SOKO.Text = "99999"
        Me.TXT_SAKI_SOKO.Top = 0.1574803!
        Me.TXT_SAKI_SOKO.Width = 0.3149606!
        '
        'TXT_SAKI_SOKO_NAME
        '
        Me.TXT_SAKI_SOKO_NAME.DataField = "SAKI_SOKO_NAME"
        Me.TXT_SAKI_SOKO_NAME.DistinctField = ""
        Me.TXT_SAKI_SOKO_NAME.Height = 0.1574803!
        Me.TXT_SAKI_SOKO_NAME.Left = 3.149606!
        Me.TXT_SAKI_SOKO_NAME.Name = "TXT_SAKI_SOKO_NAME"
        Me.TXT_SAKI_SOKO_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_SAKI_SOKO_NAME.SummaryGroup = ""
        Me.TXT_SAKI_SOKO_NAME.Text = "--------10--------20"
        Me.TXT_SAKI_SOKO_NAME.Top = 0.1574803!
        Me.TXT_SAKI_SOKO_NAME.Width = 1.811024!
        '
        'TextBox18
        '
        Me.TextBox18.DataField = "TORI_KBN"
        Me.TextBox18.DistinctField = ""
        Me.TextBox18.Height = 0.1574803!
        Me.TextBox18.Left = 4.1!
        Me.TextBox18.Name = "TextBox18"
        Me.TextBox18.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TextBox18.SummaryGroup = ""
        Me.TextBox18.Text = "99"
        Me.TextBox18.Top = 0.0!
        Me.TextBox18.Width = 0.2362206!
        '
        'TextBox19
        '
        Me.TextBox19.CanGrow = False
        Me.TextBox19.DataField = "BIKO"
        Me.TextBox19.DistinctField = ""
        Me.TextBox19.Height = 0.1574803!
        Me.TextBox19.Left = 9.281103!
        Me.TextBox19.MultiLine = False
        Me.TextBox19.Name = "TextBox19"
        Me.TextBox19.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; white-space: nowrap; ddo-char-set: 128; ddo-wrap-mode: nowrap"
        Me.TextBox19.SummaryGroup = ""
        Me.TextBox19.Text = "----------------------------30"
        Me.TextBox19.Top = -9.313226E-10!
        Me.TextBox19.Width = 2.146851!
        '
        'FOT_受注番号
        '
        Me.FOT_受注番号.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_biko, Me.Line2, Me.TextBox11, Me.TXT_COMPANY_COM, Me.Line6, Me.TXT_TTL_G_AMOUNT, Me.TXT_TTL_G_SURYO, Me.Label6, Me.Line5})
        Me.FOT_受注番号.Height = 0.335794!
        Me.FOT_受注番号.Name = "FOT_受注番号"
        '
        'TXT_biko
        '
        Me.TXT_biko.DataField = "BIKO1"
        Me.TXT_biko.Height = 0.1574803!
        Me.TXT_biko.Left = 0.6984252!
        Me.TXT_biko.Name = "TXT_biko"
        Me.TXT_biko.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical-align: middle" & _
    "; ddo-char-set: 128"
        Me.TXT_biko.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_biko.Top = 0.0!
        Me.TXT_biko.Width = 3.474804!
        '
        'Line2
        '
        Me.Line2.Height = 0.0!
        Me.Line2.Left = 0.001181096!
        Me.Line2.LineWeight = 3.0!
        Me.Line2.Name = "Line2"
        Me.Line2.Top = 0.3149606!
        Me.Line2.Width = 11.37362!
        Me.Line2.X1 = 0.001181096!
        Me.Line2.X2 = 11.3748!
        Me.Line2.Y1 = 0.3149606!
        Me.Line2.Y2 = 0.3149606!
        '
        'TextBox11
        '
        Me.TextBox11.DataField = "BIKO2"
        Me.TextBox11.Height = 0.1574803!
        Me.TextBox11.Left = 4.173229!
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
        Me.TXT_COMPANY_COM.Left = 7.874016!
        Me.TXT_COMPANY_COM.Name = "TXT_COMPANY_COM"
        Me.TXT_COMPANY_COM.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: left; vertical" & _
    "-align: middle; ddo-char-set: 128"
        Me.TXT_COMPANY_COM.SummaryGroup = ""
        Me.TXT_COMPANY_COM.Text = "--------10--------20--------30--------40--------50--------60"
        Me.TXT_COMPANY_COM.Top = 0.0!
        Me.TXT_COMPANY_COM.Width = 3.474804!
        '
        'Line6
        '
        Me.Line6.Height = 0.0!
        Me.Line6.Left = 0.7086615!
        Me.Line6.LineWeight = 1.0!
        Me.Line6.Name = "Line6"
        Me.Line6.Top = 0.0!
        Me.Line6.Width = 10.65256!
        Me.Line6.X1 = 0.7086615!
        Me.Line6.X2 = 11.36122!
        Me.Line6.Y1 = 0.0!
        Me.Line6.Y2 = 0.0!
        '
        'TXT_TTL_G_AMOUNT
        '
        Me.TXT_TTL_G_AMOUNT.CanGrow = False
        Me.TXT_TTL_G_AMOUNT.DataField = "DEN_AMOUNT"
        Me.TXT_TTL_G_AMOUNT.DistinctField = ""
        Me.TXT_TTL_G_AMOUNT.Height = 0.1574803!
        Me.TXT_TTL_G_AMOUNT.Left = 7.480319!
        Me.TXT_TTL_G_AMOUNT.Name = "TXT_TTL_G_AMOUNT"
        Me.TXT_TTL_G_AMOUNT.OutputFormat = resources.GetString("TXT_TTL_G_AMOUNT.OutputFormat")
        Me.TXT_TTL_G_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_TTL_G_AMOUNT.Text = "99,999.99"
        Me.TXT_TTL_G_AMOUNT.Top = 0.1574803!
        Me.TXT_TTL_G_AMOUNT.Width = 0.8661458!
        '
        'TXT_TTL_G_SURYO
        '
        Me.TXT_TTL_G_SURYO.CanGrow = False
        Me.TXT_TTL_G_SURYO.DataField = "DEN_SURYO"
        Me.TXT_TTL_G_SURYO.DistinctField = ""
        Me.TXT_TTL_G_SURYO.Height = 0.1574803!
        Me.TXT_TTL_G_SURYO.Left = 5.118111!
        Me.TXT_TTL_G_SURYO.Name = "TXT_TTL_G_SURYO"
        Me.TXT_TTL_G_SURYO.OutputFormat = resources.GetString("TXT_TTL_G_SURYO.OutputFormat")
        Me.TXT_TTL_G_SURYO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertica" & _
    "l-align: middle; ddo-char-set: 128"
        Me.TXT_TTL_G_SURYO.SummaryGroup = "GRP_受注番号"
        Me.TXT_TTL_G_SURYO.SummaryRunning = GrapeCity.ActiveReports.SectionReportModel.SummaryRunning.Group
        Me.TXT_TTL_G_SURYO.SummaryType = GrapeCity.ActiveReports.SectionReportModel.SummaryType.SubTotal
        Me.TXT_TTL_G_SURYO.Text = "99,999.99"
        Me.TXT_TTL_G_SURYO.Top = 0.1574803!
        Me.TXT_TTL_G_SURYO.Width = 1.102363!
        '
        'Label6
        '
        Me.Label6.Height = 0.1574803!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 0.0!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "font-family: ＭＳ ゴシック; font-size: 8.25pt; text-align: right; vertical-align: middl" & _
    "e; ddo-char-set: 1"
        Me.Label6.Text = "伝票計"
        Me.Label6.Top = 0.1574803!
        Me.Label6.Width = 0.6299213!
        '
        'Line5
        '
        Me.Line5.Height = 0.0!
        Me.Line5.Left = 0.7086615!
        Me.Line5.LineWeight = 1.0!
        Me.Line5.Name = "Line5"
        Me.Line5.Top = 0.167897!
        Me.Line5.Width = 10.65256!
        Me.Line5.X1 = 0.7086615!
        Me.Line5.X2 = 11.36122!
        Me.Line5.Y1 = 0.167897!
        Me.Line5.Y2 = 0.167897!
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Height = 0.0!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.Label2, Me.TXT_TTL_AMOUNT, Me.TXT_TTL_SURYO})
        Me.GroupFooter1.Height = 0.1574803!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'GRP_入力ユーザ
        '
        Me.GRP_入力ユーザ.DataField = "ADD_USER"
        Me.GRP_入力ユーザ.Height = 0.0!
        Me.GRP_入力ユーザ.Name = "GRP_入力ユーザ"
        '
        '入力ユーザー
        '
        Me.入力ユーザー.Height = 0.0!
        Me.入力ユーザー.Name = "入力ユーザー"
        '
        'GRP_RPT_TYPE
        '
        Me.GRP_RPT_TYPE.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_page_title, Me.LBL_sign11, Me.LBL_sign14, Me.TXT_total_page, Me.LBL_sign13, Me.TXT_output_date, Me.TXT_page_number, Me.TXT_prg, Me.LBL_CHUMON_NO, Me.LBL_JYUCYU_DAY, Me.LBL_sign39, Me.LBL_sign40, Me.LBL_sign30, Me.LBL_JYUCHU_UNIT_PRICE, Me.LBL_AMOUNT, Me.LBL_INPUT_TANCD, Me.TXT_INPUT_TANCD, Me.LBL_SYUKA_DAY, Me.TXT_INPUT_TANCD_NAME, Me.LBL_DTL_ORDERNO, Me.Line14, Me.LBL_JYUCYU_1, Me.LBL_SYUKA_1, Me.LBL_SUB_JYUCYU_DAY, Me.LBL_JYUCYU_NO, Me.Label11, Me.LBL_ROOT, Me.LBL_TANCD, Me.LBL_EIGYO_BU, Me.LBL_SYUKA_SOKO, Me.Label16, Me.LBL_TOKUI_CD, Me.Label18, Me.Label19, Me.Label20, Me.Label21, Me.Label22, Me.Label24, Me.LBL_ORIGINAL_UNIT_PRICE, Me.Label25, Me.Label26, Me.LBL_DTL_BIKO1, Me.LBL_DTL_BIKO2, Me.Label29, Me.LBL_COMPANY_COM, Me.Line15, Me.Line3, Me.Line1, Me.TXT_JYUCYU_DAY_FR, Me.TXT_JYUCYU_DAY_TO, Me.TXT_SYUKA_DAY_FR, Me.TXT_SYUKA_DAY_TO, Me.Label4, Me.TXT_STATUS_KBN, Me.Label5, Me.TXT_outputUser, Me.Label7, Me.LBL_SAKI_SOKO, Me.TXT_RPT_TYPE, Me.Label1, Me.Label3, Me.LBL_URI_DAY, Me.LBL_URI_1, Me.TXT_URI_DAY_FR, Me.TXT_URI_DAY_TO})
        Me.GRP_RPT_TYPE.DataField = "RPT_TYPE"
        Me.GRP_RPT_TYPE.Height = 1.596!
        Me.GRP_RPT_TYPE.KeepTogether = True
        Me.GRP_RPT_TYPE.Name = "GRP_RPT_TYPE"
        Me.GRP_RPT_TYPE.RepeatStyle = GrapeCity.ActiveReports.SectionReportModel.RepeatStyle.OnPageIncludeNoDetail
        '
        'TXT_page_title
        '
        Me.TXT_page_title.Height = 0.3019685!
        Me.TXT_page_title.HyperLink = Nothing
        Me.TXT_page_title.Left = 4.138143!
        Me.TXT_page_title.Name = "TXT_page_title"
        Me.TXT_page_title.Style = "font-family: ＭＳ ゴシック; font-size: 14.25pt; font-weight: bold; text-align: left; ve" & _
    "rtical-align: middle"
        Me.TXT_page_title.Text = "受注入力チェックリスト"
        Me.TXT_page_title.Top = 0.093!
        Me.TXT_page_title.Width = 2.739417!
        '
        'LBL_sign11
        '
        Me.LBL_sign11.Height = 0.1574803!
        Me.LBL_sign11.HyperLink = Nothing
        Me.LBL_sign11.Left = 9.338187!
        Me.LBL_sign11.Name = "LBL_sign11"
        Me.LBL_sign11.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign11.Text = "ページ"
        Me.LBL_sign11.Top = 0.093!
        Me.LBL_sign11.Width = 0.5881891!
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
        Me.LBL_sign14.Top = 0.093!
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
        Me.TXT_total_page.Top = 0.093!
        Me.TXT_total_page.Width = 0.3133821!
        '
        'LBL_sign13
        '
        Me.LBL_sign13.Height = 0.1574803!
        Me.LBL_sign13.HyperLink = Nothing
        Me.LBL_sign13.Left = 9.338187!
        Me.LBL_sign13.Name = "LBL_sign13"
        Me.LBL_sign13.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign13.Text = "印刷者"
        Me.LBL_sign13.Top = 0.2374882!
        Me.LBL_sign13.Width = 0.5881891!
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
        Me.TXT_output_date.Top = 0.3949685!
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
        Me.TXT_page_number.Top = 0.093!
        Me.TXT_page_number.Width = 0.3133821!
        '
        'TXT_prg
        '
        Me.TXT_prg.DataField = "出力プログラム"
        Me.TXT_prg.Height = 0.1574803!
        Me.TXT_prg.Left = 0.001181092!
        Me.TXT_prg.Name = "TXT_prg"
        Me.TXT_prg.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.TXT_prg.Text = "frm_CC_JU001_R01"
        Me.TXT_prg.Top = 0.093!
        Me.TXT_prg.Width = 1.198425!
        '
        'LBL_CHUMON_NO
        '
        Me.LBL_CHUMON_NO.Height = 0.1574803!
        Me.LBL_CHUMON_NO.HyperLink = Nothing
        Me.LBL_CHUMON_NO.Left = 1.338583!
        Me.LBL_CHUMON_NO.Name = "LBL_CHUMON_NO"
        Me.LBL_CHUMON_NO.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_CHUMON_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_CHUMON_NO.Text = "専用伝票NO"
        Me.LBL_CHUMON_NO.Top = 0.7878817!
        Me.LBL_CHUMON_NO.Width = 0.7086611!
        '
        'LBL_JYUCYU_DAY
        '
        Me.LBL_JYUCYU_DAY.Height = 0.1574803!
        Me.LBL_JYUCYU_DAY.HyperLink = Nothing
        Me.LBL_JYUCYU_DAY.Left = -0.00000001117587!
        Me.LBL_JYUCYU_DAY.Name = "LBL_JYUCYU_DAY"
        Me.LBL_JYUCYU_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_JYUCYU_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_JYUCYU_DAY.Text = "受注日"
        Me.LBL_JYUCYU_DAY.Top = 0.394181!
        Me.LBL_JYUCYU_DAY.Width = 0.6897641!
        '
        'LBL_sign39
        '
        Me.LBL_sign39.Height = 0.1574803!
        Me.LBL_sign39.HyperLink = Nothing
        Me.LBL_sign39.Left = 0.7086611!
        Me.LBL_sign39.Name = "LBL_sign39"
        Me.LBL_sign39.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign39.Text = "商品CD"
        Me.LBL_sign39.Top = 1.260323!
        Me.LBL_sign39.Width = 0.7874014!
        '
        'LBL_sign40
        '
        Me.LBL_sign40.Height = 0.1574803!
        Me.LBL_sign40.HyperLink = Nothing
        Me.LBL_sign40.Left = 1.417323!
        Me.LBL_sign40.Name = "LBL_sign40"
        Me.LBL_sign40.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.LBL_sign40.Text = "商品名"
        Me.LBL_sign40.Top = 1.260323!
        Me.LBL_sign40.Width = 2.125984!
        '
        'LBL_sign30
        '
        Me.LBL_sign30.Height = 0.1574803!
        Me.LBL_sign30.HyperLink = Nothing
        Me.LBL_sign30.Left = 5.51181!
        Me.LBL_sign30.Name = "LBL_sign30"
        Me.LBL_sign30.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-align: middle; " & _
    "ddo-char-set: 128"
        Me.LBL_sign30.Text = "数量"
        Me.LBL_sign30.Top = 1.260323!
        Me.LBL_sign30.Width = 0.7086618!
        '
        'LBL_JYUCHU_UNIT_PRICE
        '
        Me.LBL_JYUCHU_UNIT_PRICE.Height = 0.1574803!
        Me.LBL_JYUCHU_UNIT_PRICE.HyperLink = Nothing
        Me.LBL_JYUCHU_UNIT_PRICE.Left = 6.220472!
        Me.LBL_JYUCHU_UNIT_PRICE.Name = "LBL_JYUCHU_UNIT_PRICE"
        Me.LBL_JYUCHU_UNIT_PRICE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
    "lign: middle; ddo-char-set: 128"
        Me.LBL_JYUCHU_UNIT_PRICE.Text = "単価"
        Me.LBL_JYUCHU_UNIT_PRICE.Top = 1.260323!
        Me.LBL_JYUCHU_UNIT_PRICE.Width = 0.7086618!
        '
        'LBL_AMOUNT
        '
        Me.LBL_AMOUNT.Height = 0.1574803!
        Me.LBL_AMOUNT.HyperLink = Nothing
        Me.LBL_AMOUNT.Left = 7.637798!
        Me.LBL_AMOUNT.Name = "LBL_AMOUNT"
        Me.LBL_AMOUNT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
    "lign: middle; ddo-char-set: 128"
        Me.LBL_AMOUNT.Text = "金額"
        Me.LBL_AMOUNT.Top = 1.260323!
        Me.LBL_AMOUNT.Width = 0.7086618!
        '
        'LBL_INPUT_TANCD
        '
        Me.LBL_INPUT_TANCD.Height = 0.1574803!
        Me.LBL_INPUT_TANCD.HyperLink = Nothing
        Me.LBL_INPUT_TANCD.Left = 2.362205!
        Me.LBL_INPUT_TANCD.Name = "LBL_INPUT_TANCD"
        Me.LBL_INPUT_TANCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_INPUT_TANCD.Text = "入力担当者"
        Me.LBL_INPUT_TANCD.Top = 0.394181!
        Me.LBL_INPUT_TANCD.Width = 0.6602362!
        '
        'TXT_INPUT_TANCD
        '
        Me.TXT_INPUT_TANCD.DistinctField = ""
        Me.TXT_INPUT_TANCD.Height = 0.1574803!
        Me.TXT_INPUT_TANCD.Left = 3.022441!
        Me.TXT_INPUT_TANCD.Name = "TXT_INPUT_TANCD"
        Me.TXT_INPUT_TANCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
    "lign: middle; ddo-char-set: 128"
        Me.TXT_INPUT_TANCD.SummaryGroup = ""
        Me.TXT_INPUT_TANCD.Text = "999"
        Me.TXT_INPUT_TANCD.Top = 0.3949685!
        Me.TXT_INPUT_TANCD.Width = 0.2862206!
        '
        'LBL_SYUKA_DAY
        '
        Me.LBL_SYUKA_DAY.Height = 0.1574803!
        Me.LBL_SYUKA_DAY.HyperLink = Nothing
        Me.LBL_SYUKA_DAY.Left = 2.362205!
        Me.LBL_SYUKA_DAY.Name = "LBL_SYUKA_DAY"
        Me.LBL_SYUKA_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_SYUKA_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_DAY.Text = "出荷日"
        Me.LBL_SYUKA_DAY.Top = 0.394181!
        Me.LBL_SYUKA_DAY.Width = 0.6897641!
        '
        'TXT_INPUT_TANCD_NAME
        '
        Me.TXT_INPUT_TANCD_NAME.DistinctField = ""
        Me.TXT_INPUT_TANCD_NAME.Height = 0.1574803!
        Me.TXT_INPUT_TANCD_NAME.Left = 3.308661!
        Me.TXT_INPUT_TANCD_NAME.Name = "TXT_INPUT_TANCD_NAME"
        Me.TXT_INPUT_TANCD_NAME.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_INPUT_TANCD_NAME.SummaryGroup = ""
        Me.TXT_INPUT_TANCD_NAME.Text = "--------10"
        Me.TXT_INPUT_TANCD_NAME.Top = 0.3949685!
        Me.TXT_INPUT_TANCD_NAME.Width = 0.8736229!
        '
        'LBL_DTL_ORDERNO
        '
        Me.LBL_DTL_ORDERNO.DataField = "LBL_発注NO"
        Me.LBL_DTL_ORDERNO.Height = 0.1574803!
        Me.LBL_DTL_ORDERNO.HyperLink = Nothing
        Me.LBL_DTL_ORDERNO.Left = 10.26221!
        Me.LBL_DTL_ORDERNO.Name = "LBL_DTL_ORDERNO"
        Me.LBL_DTL_ORDERNO.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_DTL_ORDERNO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_DTL_ORDERNO.Text = "発注NO"
        Me.LBL_DTL_ORDERNO.Top = 1.260323!
        Me.LBL_DTL_ORDERNO.Width = 0.7145674!
        '
        'Line14
        '
        Me.Line14.Height = 0.0!
        Me.Line14.Left = 0.001181092!
        Me.Line14.LineWeight = 1.0!
        Me.Line14.Name = "Line14"
        Me.Line14.Top = 0.7800081!
        Me.Line14.Width = 11.37362!
        Me.Line14.X1 = 0.001181092!
        Me.Line14.X2 = 11.3748!
        Me.Line14.Y1 = 0.7800081!
        Me.Line14.Y2 = 0.7800081!
        '
        'LBL_JYUCYU_1
        '
        Me.LBL_JYUCYU_1.Height = 0.1574803!
        Me.LBL_JYUCYU_1.HyperLink = Nothing
        Me.LBL_JYUCYU_1.Left = 1.379528!
        Me.LBL_JYUCYU_1.Name = "LBL_JYUCYU_1"
        Me.LBL_JYUCYU_1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_JYUCYU_1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-" & _
    "align: middle; ddo-char-set: 128"
        Me.LBL_JYUCYU_1.Text = "～"
        Me.LBL_JYUCYU_1.Top = 0.3949685!
        Me.LBL_JYUCYU_1.Width = 0.2141731!
        '
        'LBL_SYUKA_1
        '
        Me.LBL_SYUKA_1.Height = 0.1574803!
        Me.LBL_SYUKA_1.HyperLink = Nothing
        Me.LBL_SYUKA_1.Left = 3.700788!
        Me.LBL_SYUKA_1.Name = "LBL_SYUKA_1"
        Me.LBL_SYUKA_1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_SYUKA_1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-" & _
    "align: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_1.Text = "～"
        Me.LBL_SYUKA_1.Top = 0.3941812!
        Me.LBL_SYUKA_1.Width = 0.2141731!
        '
        'LBL_SUB_JYUCYU_DAY
        '
        Me.LBL_SUB_JYUCYU_DAY.Height = 0.1574803!
        Me.LBL_SUB_JYUCYU_DAY.HyperLink = Nothing
        Me.LBL_SUB_JYUCYU_DAY.Left = -0.00000001117587!
        Me.LBL_SUB_JYUCYU_DAY.Name = "LBL_SUB_JYUCYU_DAY"
        Me.LBL_SUB_JYUCYU_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_SUB_JYUCYU_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SUB_JYUCYU_DAY.Text = "受注日"
        Me.LBL_SUB_JYUCYU_DAY.Top = 0.7878817!
        Me.LBL_SUB_JYUCYU_DAY.Width = 0.7874014!
        '
        'LBL_JYUCYU_NO
        '
        Me.LBL_JYUCYU_NO.Height = 0.1574803!
        Me.LBL_JYUCYU_NO.HyperLink = Nothing
        Me.LBL_JYUCYU_NO.Left = 0.7086618!
        Me.LBL_JYUCYU_NO.Name = "LBL_JYUCYU_NO"
        Me.LBL_JYUCYU_NO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_JYUCYU_NO.Text = "受注No"
        Me.LBL_JYUCYU_NO.Top = 0.7878817!
        Me.LBL_JYUCYU_NO.Width = 1.259843!
        '
        'Label11
        '
        Me.Label11.Height = 0.1574803!
        Me.Label11.HyperLink = Nothing
        Me.Label11.Left = 2.834646!
        Me.Label11.Name = "Label11"
        Me.Label11.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label11.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label11.Text = "出荷日"
        Me.Label11.Top = 1.102842!
        Me.Label11.Width = 0.7874014!
        '
        'LBL_ROOT
        '
        Me.LBL_ROOT.Height = 0.1574803!
        Me.LBL_ROOT.HyperLink = Nothing
        Me.LBL_ROOT.Left = 4.8!
        Me.LBL_ROOT.Name = "LBL_ROOT"
        Me.LBL_ROOT.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_ROOT.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_ROOT.Text = "ルート"
        Me.LBL_ROOT.Top = 0.8004802!
        Me.LBL_ROOT.Width = 0.6055115!
        '
        'LBL_TANCD
        '
        Me.LBL_TANCD.Height = 0.1574803!
        Me.LBL_TANCD.HyperLink = Nothing
        Me.LBL_TANCD.Left = 2.834646!
        Me.LBL_TANCD.Name = "LBL_TANCD"
        Me.LBL_TANCD.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_TANCD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_TANCD.Text = "営業担当者"
        Me.LBL_TANCD.Top = 0.7878817!
        Me.LBL_TANCD.Width = 0.7874014!
        '
        'LBL_EIGYO_BU
        '
        Me.LBL_EIGYO_BU.Height = 0.1574803!
        Me.LBL_EIGYO_BU.HyperLink = Nothing
        Me.LBL_EIGYO_BU.Left = 2.047244!
        Me.LBL_EIGYO_BU.Name = "LBL_EIGYO_BU"
        Me.LBL_EIGYO_BU.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_EIGYO_BU.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_EIGYO_BU.Text = "担当G"
        Me.LBL_EIGYO_BU.Top = 0.7878817!
        Me.LBL_EIGYO_BU.Width = 0.7086611!
        '
        'LBL_SYUKA_SOKO
        '
        Me.LBL_SYUKA_SOKO.Height = 0.1574803!
        Me.LBL_SYUKA_SOKO.HyperLink = Nothing
        Me.LBL_SYUKA_SOKO.Left = 0.7086618!
        Me.LBL_SYUKA_SOKO.Name = "LBL_SYUKA_SOKO"
        Me.LBL_SYUKA_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
        Me.LBL_SYUKA_SOKO.Top = 0.9453622!
        Me.LBL_SYUKA_SOKO.Width = 0.7874014!
        '
        'Label16
        '
        Me.Label16.Height = 0.1574803!
        Me.Label16.HyperLink = Nothing
        Me.Label16.Left = 4.094489!
        Me.Label16.Name = "Label16"
        Me.Label16.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label16.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label16.Text = "納品日"
        Me.Label16.Top = 1.102842!
        Me.Label16.Width = 0.7874014!
        '
        'LBL_TOKUI_CD
        '
        Me.LBL_TOKUI_CD.Height = 0.1574803!
        Me.LBL_TOKUI_CD.HyperLink = Nothing
        Me.LBL_TOKUI_CD.Left = 5.590551!
        Me.LBL_TOKUI_CD.Name = "LBL_TOKUI_CD"
        Me.LBL_TOKUI_CD.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_TOKUI_CD.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_TOKUI_CD.Text = "得意先"
        Me.LBL_TOKUI_CD.Top = 0.7878817!
        Me.LBL_TOKUI_CD.Width = 0.7874014!
        '
        'Label18
        '
        Me.Label18.Height = 0.1574803!
        Me.Label18.HyperLink = Nothing
        Me.Label18.Left = 5.590551!
        Me.Label18.Name = "Label18"
        Me.Label18.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label18.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label18.Text = "納入先"
        Me.Label18.Top = 0.9453622!
        Me.Label18.Width = 0.7874014!
        '
        'Label19
        '
        Me.Label19.Height = 0.1574803!
        Me.Label19.HyperLink = Nothing
        Me.Label19.Left = 8.070868!
        Me.Label19.Name = "Label19"
        Me.Label19.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label19.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label19.Text = "納入先住所１"
        Me.Label19.Top = 0.9453622!
        Me.Label19.Width = 1.193701!
        '
        'Label20
        '
        Me.Label20.Height = 0.1574803!
        Me.Label20.HyperLink = Nothing
        Me.Label20.Left = 8.070868!
        Me.Label20.Name = "Label20"
        Me.Label20.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label20.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label20.Text = "納入先住所２"
        Me.Label20.Top = 1.102842!
        Me.Label20.Width = 1.193701!
        '
        'Label21
        '
        Me.Label21.Height = 0.1574804!
        Me.Label21.HyperLink = Nothing
        Me.Label21.Left = 0.7086618!
        Me.Label21.Name = "Label21"
        Me.Label21.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label21.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label21.Text = "入力者"
        Me.Label21.Top = 1.102842!
        Me.Label21.Width = 1.508268!
        '
        'Label22
        '
        Me.Label22.Height = 0.1574802!
        Me.Label22.HyperLink = Nothing
        Me.Label22.Left = 5.590551!
        Me.Label22.Name = "Label22"
        Me.Label22.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label22.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label22.Text = "ＴＥＬ"
        Me.Label22.Top = 1.102842!
        Me.Label22.Width = 0.7874021!
        '
        'Label24
        '
        Me.Label24.Height = 0.1574803!
        Me.Label24.HyperLink = Nothing
        Me.Label24.Left = 0.7086611!
        Me.Label24.Name = "Label24"
        Me.Label24.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label24.Text = "メモ１"
        Me.Label24.Top = 1.417803!
        Me.Label24.Width = 0.7874014!
        '
        'LBL_ORIGINAL_UNIT_PRICE
        '
        Me.LBL_ORIGINAL_UNIT_PRICE.Height = 0.1574803!
        Me.LBL_ORIGINAL_UNIT_PRICE.HyperLink = Nothing
        Me.LBL_ORIGINAL_UNIT_PRICE.Left = 6.929134!
        Me.LBL_ORIGINAL_UNIT_PRICE.Name = "LBL_ORIGINAL_UNIT_PRICE"
        Me.LBL_ORIGINAL_UNIT_PRICE.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: right; vertical-a" & _
    "lign: middle; ddo-char-set: 128"
        Me.LBL_ORIGINAL_UNIT_PRICE.Text = "原単価"
        Me.LBL_ORIGINAL_UNIT_PRICE.Top = 1.260323!
        Me.LBL_ORIGINAL_UNIT_PRICE.Width = 0.7086618!
        '
        'Label25
        '
        Me.Label25.Height = 0.1574803!
        Me.Label25.HyperLink = Nothing
        Me.Label25.Left = 3.543307!
        Me.Label25.Name = "Label25"
        Me.Label25.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label25.Text = "サイズ名"
        Me.Label25.Top = 1.260323!
        Me.Label25.Width = 0.944882!
        '
        'Label26
        '
        Me.Label26.Height = 0.1574803!
        Me.Label26.HyperLink = Nothing
        Me.Label26.Left = 4.48819!
        Me.Label26.Name = "Label26"
        Me.Label26.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label26.Text = "色名"
        Me.Label26.Top = 1.260323!
        Me.Label26.Width = 0.944882!
        '
        'LBL_DTL_BIKO1
        '
        Me.LBL_DTL_BIKO1.Height = 0.1574803!
        Me.LBL_DTL_BIKO1.HyperLink = Nothing
        Me.LBL_DTL_BIKO1.Left = 8.346458!
        Me.LBL_DTL_BIKO1.Name = "LBL_DTL_BIKO1"
        Me.LBL_DTL_BIKO1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_DTL_BIKO1.Text = "備考１"
        Me.LBL_DTL_BIKO1.Top = 1.260323!
        Me.LBL_DTL_BIKO1.Width = 0.7476382!
        '
        'LBL_DTL_BIKO2
        '
        Me.LBL_DTL_BIKO2.Height = 0.1574803!
        Me.LBL_DTL_BIKO2.HyperLink = Nothing
        Me.LBL_DTL_BIKO2.Left = 9.3!
        Me.LBL_DTL_BIKO2.Name = "LBL_DTL_BIKO2"
        Me.LBL_DTL_BIKO2.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_DTL_BIKO2.Text = "備考２"
        Me.LBL_DTL_BIKO2.Top = 1.260323!
        Me.LBL_DTL_BIKO2.Width = 0.7476382!
        '
        'Label29
        '
        Me.Label29.Height = 0.1574803!
        Me.Label29.HyperLink = Nothing
        Me.Label29.Left = 4.173229!
        Me.Label29.Name = "Label29"
        Me.Label29.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label29.Text = "メモ２"
        Me.Label29.Top = 1.417803!
        Me.Label29.Width = 3.464567!
        '
        'LBL_COMPANY_COM
        '
        Me.LBL_COMPANY_COM.Height = 0.1574803!
        Me.LBL_COMPANY_COM.HyperLink = Nothing
        Me.LBL_COMPANY_COM.Left = 7.874014!
        Me.LBL_COMPANY_COM.Name = "LBL_COMPANY_COM"
        Me.LBL_COMPANY_COM.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_COMPANY_COM.Text = "社内連絡事項"
        Me.LBL_COMPANY_COM.Top = 1.417803!
        Me.LBL_COMPANY_COM.Width = 3.543308!
        '
        'Line15
        '
        Me.Line15.Height = 0.0!
        Me.Line15.Left = 0.7086618!
        Me.Line15.LineWeight = 1.0!
        Me.Line15.Name = "Line15"
        Me.Line15.Top = 1.260323!
        Me.Line15.Width = 10.67637!
        Me.Line15.X1 = 0.7086618!
        Me.Line15.X2 = 11.38503!
        Me.Line15.Y1 = 1.260323!
        Me.Line15.Y2 = 1.260323!
        '
        'Line3
        '
        Me.Line3.Height = 0.0!
        Me.Line3.Left = -0.00000001117587!
        Me.Line3.LineWeight = 3.0!
        Me.Line3.Name = "Line3"
        Me.Line3.Top = 1.575283!
        Me.Line3.Width = 11.37362!
        Me.Line3.X1 = -0.00000001117587!
        Me.Line3.X2 = 11.37362!
        Me.Line3.Y1 = 1.575283!
        Me.Line3.Y2 = 1.575283!
        '
        'Line1
        '
        Me.Line1.Height = 0.0!
        Me.Line1.Left = 0.7086618!
        Me.Line1.LineWeight = 1.0!
        Me.Line1.Name = "Line1"
        Me.Line1.Top = 1.417803!
        Me.Line1.Width = 10.67637!
        Me.Line1.X1 = 0.7086618!
        Me.Line1.X2 = 11.38503!
        Me.Line1.Y1 = 1.417803!
        Me.Line1.Y2 = 1.417803!
        '
        'TXT_JYUCYU_DAY_FR
        '
        Me.TXT_JYUCYU_DAY_FR.DistinctField = ""
        Me.TXT_JYUCYU_DAY_FR.Height = 0.1574803!
        Me.TXT_JYUCYU_DAY_FR.Left = 0.689764!
        Me.TXT_JYUCYU_DAY_FR.Name = "TXT_JYUCYU_DAY_FR"
        Me.TXT_JYUCYU_DAY_FR.OutputFormat = resources.GetString("TXT_JYUCYU_DAY_FR.OutputFormat")
        Me.TXT_JYUCYU_DAY_FR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_JYUCYU_DAY_FR.SummaryGroup = ""
        Me.TXT_JYUCYU_DAY_FR.Text = "yyyy/MM/dd"
        Me.TXT_JYUCYU_DAY_FR.Top = 0.3949685!
        Me.TXT_JYUCYU_DAY_FR.Width = 0.6897641!
        '
        'TXT_JYUCYU_DAY_TO
        '
        Me.TXT_JYUCYU_DAY_TO.DistinctField = ""
        Me.TXT_JYUCYU_DAY_TO.Height = 0.1574803!
        Me.TXT_JYUCYU_DAY_TO.Left = 1.593701!
        Me.TXT_JYUCYU_DAY_TO.Name = "TXT_JYUCYU_DAY_TO"
        Me.TXT_JYUCYU_DAY_TO.OutputFormat = resources.GetString("TXT_JYUCYU_DAY_TO.OutputFormat")
        Me.TXT_JYUCYU_DAY_TO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_JYUCYU_DAY_TO.SummaryGroup = ""
        Me.TXT_JYUCYU_DAY_TO.Text = "yyyy/MM/dd"
        Me.TXT_JYUCYU_DAY_TO.Top = 0.394181!
        Me.TXT_JYUCYU_DAY_TO.Width = 0.6897641!
        '
        'TXT_SYUKA_DAY_FR
        '
        Me.TXT_SYUKA_DAY_FR.DistinctField = ""
        Me.TXT_SYUKA_DAY_FR.Height = 0.1574803!
        Me.TXT_SYUKA_DAY_FR.Left = 3.051969!
        Me.TXT_SYUKA_DAY_FR.Name = "TXT_SYUKA_DAY_FR"
        Me.TXT_SYUKA_DAY_FR.OutputFormat = resources.GetString("TXT_SYUKA_DAY_FR.OutputFormat")
        Me.TXT_SYUKA_DAY_FR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_SYUKA_DAY_FR.SummaryGroup = ""
        Me.TXT_SYUKA_DAY_FR.Text = "yyyy/MM/dd"
        Me.TXT_SYUKA_DAY_FR.Top = 0.3941812!
        Me.TXT_SYUKA_DAY_FR.Width = 0.6897641!
        '
        'TXT_SYUKA_DAY_TO
        '
        Me.TXT_SYUKA_DAY_TO.DistinctField = ""
        Me.TXT_SYUKA_DAY_TO.Height = 0.1574803!
        Me.TXT_SYUKA_DAY_TO.Left = 3.955905!
        Me.TXT_SYUKA_DAY_TO.Name = "TXT_SYUKA_DAY_TO"
        Me.TXT_SYUKA_DAY_TO.OutputFormat = resources.GetString("TXT_SYUKA_DAY_TO.OutputFormat")
        Me.TXT_SYUKA_DAY_TO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_SYUKA_DAY_TO.SummaryGroup = ""
        Me.TXT_SYUKA_DAY_TO.Text = "yyyy/MM/dd"
        Me.TXT_SYUKA_DAY_TO.Top = 0.3933937!
        Me.TXT_SYUKA_DAY_TO.Width = 0.6897641!
        '
        'Label4
        '
        Me.Label4.Height = 0.1574803!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = -0.00000001117587!
        Me.Label4.Name = "Label4"
        Me.Label4.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label4.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label4.Text = "出力対象"
        Me.Label4.Top = 0.5516613!
        Me.Label4.Width = 0.6897641!
        '
        'TXT_STATUS_KBN
        '
        Me.TXT_STATUS_KBN.DistinctField = ""
        Me.TXT_STATUS_KBN.Height = 0.1574803!
        Me.TXT_STATUS_KBN.Left = 0.689764!
        Me.TXT_STATUS_KBN.Name = "TXT_STATUS_KBN"
        Me.TXT_STATUS_KBN.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_STATUS_KBN.SummaryGroup = ""
        Me.TXT_STATUS_KBN.Tag = ""
        Me.TXT_STATUS_KBN.Text = "--------10"
        Me.TXT_STATUS_KBN.Top = 0.5516613!
        Me.TXT_STATUS_KBN.Width = 0.8736229!
        '
        'Label5
        '
        Me.Label5.Height = 0.1574803!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 9.338187!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label5.Text = "印刷日時"
        Me.Label5.Top = 0.3949685!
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
        Me.TXT_outputUser.Top = 0.2374882!
        Me.TXT_outputUser.Width = 1.261024!
        '
        'Label7
        '
        Me.Label7.Height = 0.1574803!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 8.070868!
        Me.Label7.Name = "Label7"
        Me.Label7.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label7.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label7.Text = "納入先郵便番号"
        Me.Label7.Top = 0.7878817!
        Me.Label7.Width = 1.193701!
        '
        'LBL_SAKI_SOKO
        '
        Me.LBL_SAKI_SOKO.Height = 0.1574803!
        Me.LBL_SAKI_SOKO.HyperLink = Nothing
        Me.LBL_SAKI_SOKO.Left = 2.834646!
        Me.LBL_SAKI_SOKO.Name = "LBL_SAKI_SOKO"
        Me.LBL_SAKI_SOKO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_SAKI_SOKO.Text = "納入先倉庫"
        Me.LBL_SAKI_SOKO.Top = 0.9453622!
        Me.LBL_SAKI_SOKO.Width = 0.7874014!
        '
        'TXT_RPT_TYPE
        '
        Me.TXT_RPT_TYPE.DataField = "RPT_TYPE"
        Me.TXT_RPT_TYPE.DistinctField = ""
        Me.TXT_RPT_TYPE.Height = 0.1574803!
        Me.TXT_RPT_TYPE.Left = 1.181102!
        Me.TXT_RPT_TYPE.Name = "TXT_RPT_TYPE"
        Me.TXT_RPT_TYPE.Style = "background-color: Yellow; color: Black; font-family: ＭＳ ゴシック; font-size: 8.25pt; " & _
    "text-align: left; vertical-align: middle; ddo-char-set: 128"
        Me.TXT_RPT_TYPE.SummaryGroup = ""
        Me.TXT_RPT_TYPE.Text = "9"
        Me.TXT_RPT_TYPE.Top = 0.0792205!
        Me.TXT_RPT_TYPE.Visible = False
        Me.TXT_RPT_TYPE.Width = 0.2362205!
        '
        'Label1
        '
        Me.Label1.Height = 0.1574803!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 4.1!
        Me.Label1.Name = "Label1"
        Me.Label1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.Label1.Text = "取引区分"
        Me.Label1.Top = 0.8004802!
        Me.Label1.Width = 0.6055115!
        '
        'Label3
        '
        Me.Label3.Height = 0.1574803!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 9.281104!
        Me.Label3.Name = "Label3"
        Me.Label3.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.Label3.Style = "font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-align: middle; d" & _
    "do-char-set: 128"
        Me.Label3.Text = "指定事項"
        Me.Label3.Top = 0.7878817!
        Me.Label3.Width = 1.193701!
        '
        'LBL_URI_DAY
        '
        Me.LBL_URI_DAY.Height = 0.1574803!
        Me.LBL_URI_DAY.HyperLink = Nothing
        Me.LBL_URI_DAY.Left = 4.645669!
        Me.LBL_URI_DAY.Name = "LBL_URI_DAY"
        Me.LBL_URI_DAY.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_URI_DAY.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.LBL_URI_DAY.Text = "売上日"
        Me.LBL_URI_DAY.Top = 0.3949685!
        Me.LBL_URI_DAY.Width = 0.6897641!
        '
        'LBL_URI_1
        '
        Me.LBL_URI_1.Height = 0.1574803!
        Me.LBL_URI_1.HyperLink = Nothing
        Me.LBL_URI_1.Left = 6.025198!
        Me.LBL_URI_1.Name = "LBL_URI_1"
        Me.LBL_URI_1.Padding = New GrapeCity.ActiveReports.PaddingEx(1, 0, 0, 0)
        Me.LBL_URI_1.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: center; vertical-" & _
    "align: middle; ddo-char-set: 128"
        Me.LBL_URI_1.Text = "～"
        Me.LBL_URI_1.Top = 0.3957558!
        Me.LBL_URI_1.Width = 0.2141731!
        '
        'TXT_URI_DAY_FR
        '
        Me.TXT_URI_DAY_FR.DistinctField = ""
        Me.TXT_URI_DAY_FR.Height = 0.1574803!
        Me.TXT_URI_DAY_FR.Left = 5.335433!
        Me.TXT_URI_DAY_FR.Name = "TXT_URI_DAY_FR"
        Me.TXT_URI_DAY_FR.OutputFormat = resources.GetString("TXT_URI_DAY_FR.OutputFormat")
        Me.TXT_URI_DAY_FR.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_URI_DAY_FR.SummaryGroup = ""
        Me.TXT_URI_DAY_FR.Text = "yyyy/MM/dd"
        Me.TXT_URI_DAY_FR.Top = 0.3957558!
        Me.TXT_URI_DAY_FR.Width = 0.6897641!
        '
        'TXT_URI_DAY_TO
        '
        Me.TXT_URI_DAY_TO.DistinctField = ""
        Me.TXT_URI_DAY_TO.Height = 0.1574803!
        Me.TXT_URI_DAY_TO.Left = 6.23937!
        Me.TXT_URI_DAY_TO.Name = "TXT_URI_DAY_TO"
        Me.TXT_URI_DAY_TO.OutputFormat = resources.GetString("TXT_URI_DAY_TO.OutputFormat")
        Me.TXT_URI_DAY_TO.Style = "color: Black; font-family: ＭＳ ゴシック; font-size: 9pt; text-align: left; vertical-al" & _
    "ign: middle; ddo-char-set: 128"
        Me.TXT_URI_DAY_TO.SummaryGroup = ""
        Me.TXT_URI_DAY_TO.Text = "yyyy/MM/dd"
        Me.TXT_URI_DAY_TO.Top = 0.3949685!
        Me.TXT_URI_DAY_TO.Width = 0.6897641!
        '
        'FOT_RPT_TYPE
        '
        Me.FOT_RPT_TYPE.Height = 0.0!
        Me.FOT_RPT_TYPE.Name = "FOT_RPT_TYPE"
        Me.FOT_RPT_TYPE.NewPage = GrapeCity.ActiveReports.SectionReportModel.NewPage.After
        '
        'GRP_商品コード
        '
        Me.GRP_商品コード.Controls.AddRange(New GrapeCity.ActiveReports.SectionReportModel.ARControl() {Me.TXT_size, Me.TXT_hnna, Me.TXT_kbn, Me.TXT_hncd, Me.TextBox2, Me.TextBox4, Me.TextBox5, Me.TextBox6, Me.TextBox7, Me.TXT_DTL_SURYO, Me.TXT_DTL_ORIGINAL_UNIT_PRICE, Me.TXT_DTL_AMOUNT, Me.TXT_DTL_JYUCHU_UNIT_PRICE, Me.LIN_DTL})
        Me.GRP_商品コード.DataField = "JYUCYU_GYONO"
        Me.GRP_商品コード.Height = 0.1574803!
        Me.GRP_商品コード.Name = "GRP_商品コード"
        '
        'FOT_商品コード
        '
        Me.FOT_商品コード.Height = 0.0!
        Me.FOT_商品コード.Name = "FOT_商品コード"
        '
        'rpt_CC_JU001_R01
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
        Me.PrintWidth = 11.5063!
        Me.Sections.Add(Me.PageHeader)
        Me.Sections.Add(Me.GRP_RPT_TYPE)
        Me.Sections.Add(Me.GroupHeader1)
        Me.Sections.Add(Me.GRP_入力ユーザ)
        Me.Sections.Add(Me.GRP_受注番号)
        Me.Sections.Add(Me.GRP_商品コード)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.FOT_商品コード)
        Me.Sections.Add(Me.FOT_受注番号)
        Me.Sections.Add(Me.入力ユーザー)
        Me.Sections.Add(Me.GroupFooter1)
        Me.Sections.Add(Me.FOT_RPT_TYPE)
        Me.Sections.Add(Me.PageFooter)
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-style: normal; text-decoration: none; font-weight: normal; font-size: 10pt; " & _
            "color: Black; font-family: ""MS UI Gothic""; text-align: center; vertical-align: m" & _
            "iddle; ddo-char-set: 128", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 16pt; font-weight: bold; font-family: ""MS UI Gothic""; ddo-char-set: 12" & _
            "8", "Heading1", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 14pt; font-weight: bold; font-style: inherit; font-family: ""MS UI Goth" & _
            "ic""; ddo-char-set: 128", "Heading2", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-size: 13pt; font-weight: bold; ddo-char-set: 128", "Heading3", "Normal"))
        CType(Me.TXT_DTL_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_RPT_TYPE_DTL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CHILD_STOCK_BACD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SET_KBN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_size, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_hnna, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_kbn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_hncd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_ORIGINAL_UNIT_PRICE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_DTL_JYUCHU_UNIT_PRICE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_denno, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TTL_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TTL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_nonyuna, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_CHUMON_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_JYUCYU_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_NOHIN_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_EIGYO_BU_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TANCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TANCD_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_EIGYO_BU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_ROOT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_SOKO_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TOKUI_CD_2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox22, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_ADD_USER, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_ADD_USER_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox29, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox30, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SAKI_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SAKI_SOKO_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_biko, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_COMPANY_COM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TTL_G_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_TTL_G_SURYO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_page_title, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_total_page, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_output_date, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_page_number, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_prg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_CHUMON_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign39, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign40, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_sign30, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_JYUCHU_UNIT_PRICE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_AMOUNT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_INPUT_TANCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_INPUT_TANCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_INPUT_TANCD_NAME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_DTL_ORDERNO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_JYUCYU_1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SUB_JYUCYU_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_JYUCYU_NO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_ROOT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_TANCD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_EIGYO_BU, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SYUKA_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_TOKUI_CD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label20, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label22, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_ORIGINAL_UNIT_PRICE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_DTL_BIKO1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_DTL_BIKO2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label29, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_COMPANY_COM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_JYUCYU_DAY_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_JYUCYU_DAY_TO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_DAY_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_SYUKA_DAY_TO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_STATUS_KBN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_outputUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_SAKI_SOKO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_RPT_TYPE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_URI_DAY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LBL_URI_1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_URI_DAY_FR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_URI_DAY_TO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

End Sub
	Private WithEvents TXT_denno As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents GRP_受注番号 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents FOT_受注番号 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents TXT_TOKUI_CD As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TOKUI_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_nonyuna As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_JYUCYU_DAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_CHUMON_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents Line4 As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents TXT_SYUKA_DAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_JYUCYU_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_biko As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents Line2 As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents TXT_size As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_hnna As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_kbn As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_hncd As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox2 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_NOHIN_DAY As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox4 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox5 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox6 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox7 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_DTL_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_DTL_JYUCHU_UNIT_PRICE As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_DTL_ORIGINAL_UNIT_PRICE As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_DTL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_EIGYO_BU_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox11 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TANCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TANCD_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_EIGYO_BU As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_ROOT As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_SYUKA_SOKO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_SYUKA_SOKO_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TOKUI_CD_2 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox21 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox22 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_ADD_USER As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_ADD_USER_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_COMPANY_COM As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TTL_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TTL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents Label2 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents LIN_DTL As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents Line6 As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents TXT_DTL_NO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox29 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox30 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents GroupHeader1 As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents GroupFooter1 As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents GRP_入力ユーザ As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents 入力ユーザー As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents TXT_TTL_G_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_TTL_G_SURYO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents Label6 As GrapeCity.ActiveReports.SectionReportModel.Label
	Private WithEvents Line5 As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents TextBox1 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox3 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_SAKI_SOKO As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_SAKI_SOKO_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_RPT_TYPE_DTL As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents GRP_RPT_TYPE As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents FOT_RPT_TYPE As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents GRP_商品コード As GrapeCity.ActiveReports.SectionReportModel.GroupHeader
	Private WithEvents FOT_商品コード As GrapeCity.ActiveReports.SectionReportModel.GroupFooter
	Private WithEvents TextBox8 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox9 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox10 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox12 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox13 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox14 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_CHILD_STOCK_BACD As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox16 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox17 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents LIN_CHILD As GrapeCity.ActiveReports.SectionReportModel.Line
	Private WithEvents TextBox15 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox18 As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TXT_SET_KBN As GrapeCity.ActiveReports.SectionReportModel.TextBox
	Private WithEvents TextBox19 As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_page_title As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_sign11 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_sign14 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_total_page As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents LBL_sign13 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_output_date As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_page_number As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_prg As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents LBL_CHUMON_NO As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_JYUCYU_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_sign39 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_sign40 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_sign30 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_JYUCHU_UNIT_PRICE As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_AMOUNT As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_INPUT_TANCD As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_INPUT_TANCD As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents LBL_SYUKA_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_INPUT_TANCD_NAME As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents LBL_DTL_ORDERNO As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Line14 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents LBL_JYUCYU_1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_SYUKA_1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_SUB_JYUCYU_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_JYUCYU_NO As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label11 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_ROOT As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_TANCD As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_EIGYO_BU As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_SYUKA_SOKO As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label16 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_TOKUI_CD As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label18 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label19 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label20 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label21 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label22 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label24 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_ORIGINAL_UNIT_PRICE As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label25 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label26 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_DTL_BIKO1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_DTL_BIKO2 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label29 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_COMPANY_COM As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Line15 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line3 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents Line1 As GrapeCity.ActiveReports.SectionReportModel.Line
 Private WithEvents TXT_JYUCYU_DAY_FR As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_JYUCYU_DAY_TO As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_SYUKA_DAY_FR As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_SYUKA_DAY_TO As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label4 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_STATUS_KBN As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label5 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_outputUser As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label7 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_SAKI_SOKO As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_RPT_TYPE As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents Label1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents Label3 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_URI_DAY As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents LBL_URI_1 As GrapeCity.ActiveReports.SectionReportModel.Label
 Private WithEvents TXT_URI_DAY_FR As GrapeCity.ActiveReports.SectionReportModel.TextBox
 Private WithEvents TXT_URI_DAY_TO As GrapeCity.ActiveReports.SectionReportModel.TextBox
End Class
