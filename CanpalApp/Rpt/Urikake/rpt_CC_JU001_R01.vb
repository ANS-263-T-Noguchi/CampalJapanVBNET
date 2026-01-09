'****************************************************************************************************
'*
'* Summary         : 受注チェックリスト
'*
'* Create Date     : 2016/04/07
'* Author          : M.Togashi
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports DataDynamics.ActiveReports
Imports GrapeCity.ActiveReports.Document.Section.Document
Imports GrapeCity.ActiveReports
Imports GrapeCity.ActiveReports.Document
Imports Common
'****************************************************************************************************
''' <summary>
''' 受注チェックリスト
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_JU001_R01

#Region "Member Const"
    ''' <summary>
    ''' フォーマット：金額
    ''' </summary>
    ''' <remarks></remarks>
    Private C_FMT_PRICE As String = "#,##0"
    ''' <summary>
    ''' フォーマット：日付項目
    ''' </summary>
    ''' <remarks></remarks>
    Private C_FMT_DATE As String = "yyyy/MM/dd"

    ''' <summary>
    ''' パラメータ：出荷日
    ''' </summary>
    ''' <remarks></remarks>
    Public P_SYUKA_DAY As Date?
    '
    ''' <summary>
    ''' パラメータ：受注日_FROM
    ''' </summary>
    ''' <remarks></remarks>
    Public P_JYUCYU_DAY_FR As Date?
    ''' <summary>
    ''' パラメータ：受注日_TO
    ''' </summary>
    ''' <remarks></remarks>
    Public P_JYUCYU_DAY_TO As Date?
    ''' <summary>
    ''' パラメータ：出荷日_FROM
    ''' </summary>
    ''' <remarks></remarks>
    Public P_SYUKA_DAY_FR As Date?
    ''' <summary>
    ''' パラメータ：出荷日_TO
    ''' </summary>
    ''' <remarks></remarks>
	Public P_SYUKA_DAY_TO As Date?
	''' <summary>
	''' パラメータ：売上日_FROM
	''' </summary>
	''' <remarks></remarks>
	Public P_URI_DAY_FR As Date?
	''' <summary>
	''' パラメータ：売上日_TO
	''' </summary>
	''' <remarks></remarks>
	Public P_URI_DAY_TO As Date?

    ''' <summary>
    ''' パラメータ：担当者CD
    ''' </summary>
    ''' <remarks></remarks>
    Public P_INPUT_TANCD As String = ""
    ''' <summary>
    ''' パラメータ：入力担当者名
    ''' </summary>
    ''' <remarks></remarks>
    Public P_INPUT_TANCD_NAME As String = ""
    ''' <summary>
    ''' パラメータ：出力区分
    ''' </summary>
    ''' <remarks></remarks>
    Public P_OUTPUT_KBN As Integer = 9
    ''' <summary>
    ''' パラメータ：出荷区分
    ''' </summary>
    ''' <remarks></remarks>
    Public P_STATUS_KBN As Integer = 9


#End Region

#Region "Member Variable"

    ''' <summary>
    ''' 数量合計値
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TTL_SURYO As Decimal = 0

    ''' <summary>
    ''' 金額合計値
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TTL_AMOUNT As Decimal = 0

#End Region

#Region "Constructor"

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Private Sub rpt_CC_JU001_R01_DataInitialize(sender As Object, e As EventArgs) Handles Me.DataInitialize
        Try
            TXT_output_date.Value = Now.ToString("yyyy/MM/dd HH:mm:ss")
            TXT_outputUser.Value = Utl_COM.C_USR_NAM
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub rpt_CC_JU001_R01_ReportStart(sender As Object, e As EventArgs) Handles Me.ReportStart
        Try
            '----------------------------------------
            ' 出力パラメータ表示
            '----------------------------------------
            If Not IsNothing(P_SYUKA_DAY) Then
                '①出庫日に入力がある場合
                LBL_JYUCYU_DAY.Value = "出荷日"
                TXT_JYUCYU_DAY_FR.Value = Format(P_SYUKA_DAY, C_FMT_DATE)
                LBL_JYUCYU_1.Visible = False
                TXT_JYUCYU_DAY_TO.Visible = False
                '
                LBL_SYUKA_DAY.Visible = False
				TXT_SYUKA_DAY_FR.Visible = False
                TXT_SYUKA_DAY_TO.Visible = False
				LBL_SYUKA_1.Visible = False
				'
				LBL_URI_DAY.Visible = False
				TXT_URI_DAY_FR.Visible = False
				LBL_URI_1.Visible = False
				TXT_URI_DAY_TO.Visible = False
                '
                TXT_INPUT_TANCD.Value = P_INPUT_TANCD
                TXT_INPUT_TANCD_NAME.Value = P_INPUT_TANCD_NAME
                '
                Select Case P_OUTPUT_KBN
                    Case 1
                        TXT_STATUS_KBN.Value = "未出力分"
                    Case 2
                        TXT_STATUS_KBN.Value = "再出力分"
                        '
                    Case Else
                        TXT_STATUS_KBN.Value = "全て"
                End Select
            Else
                TXT_JYUCYU_DAY_FR.Value = Format(P_JYUCYU_DAY_FR, C_FMT_DATE)
                TXT_JYUCYU_DAY_TO.Value = Format(P_JYUCYU_DAY_TO, C_FMT_DATE)
                TXT_SYUKA_DAY_FR.Value = Format(P_SYUKA_DAY_FR, C_FMT_DATE)
				TXT_SYUKA_DAY_TO.Value = Format(P_SYUKA_DAY_TO, C_FMT_DATE)
				TXT_URI_DAY_FR.Value = Format(P_URI_DAY_FR, C_FMT_DATE)
				TXT_URI_DAY_TO.Value = Format(P_URI_DAY_TO, C_FMT_DATE)
                '
                LBL_INPUT_TANCD.Visible = False
                TXT_INPUT_TANCD.Visible = False
                TXT_INPUT_TANCD_NAME.Visible = False
                '
                Select Case P_STATUS_KBN
                    Case 1
                        TXT_STATUS_KBN.Value = "未出荷分"
                    Case 2
                        TXT_STATUS_KBN.Value = "出荷分"
                        '
                    Case Else
                        TXT_STATUS_KBN.Value = "全て"
                End Select
                '
            End If
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub


    Private Sub rpt_CC_JU001_R01_ReportEnd(sender As Object, e As EventArgs) Handles Me.ReportEnd

    End Sub

#End Region

#Region "Format"

   ' Private Sub PageHeader_Format(sender As Object, e As EventArgs) Handles PageHeader.Format
   '     Try
   '         '----------------------------------------
   '         ' outputフォーマットの設定
   '         '----------------------------------------
   '         TXT_JYUCYU_DAY.OutputFormat = C_FMT_DATE
   '         TXT_SYUKA_DAY.OutputFormat = C_FMT_DATE
   '         TXT_NOHIN_DAY.OutputFormat = C_FMT_DATE
   '         '
   '         If Me.TXT_RPT_TYPE.Text = "1" Then
   '             '----------------------------------------
   '             '受注入力チェックリストの場合
   '             '----------------------------------------
   '             Me.TXT_page_title.Text = "受注入力チェックリスト"
   '             '
   '             Me.LBL_SUB_JYUCYU_DAY.Text = "受注日"
   '             Me.LBL_JYUCYU_NO.Text = "受注No"
   '             Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
   '             Me.LBL_SAKI_SOKO.Text = ""
   '             '
   '             Me.LBL_CHUMON_NO.Visible = True
   '             Me.LBL_EIGYO_BU.Visible = True
   '             Me.LBL_TANCD.Visible = True
   '             Me.LBL_ROOT.Visible = True
   '             Me.LBL_TOKUI_CD.Visible = True
   '             Me.LBL_DTL_BIKO1.Visible = True
   '             Me.LBL_DTL_BIKO2.Visible = True
   '             Me.LBL_DTL_ORDERNO.Visible = True
   '             '
   '             Me.LBL_SAKI_SOKO.Visible = False
   '             '
   '             Me.LBL_JYUCHU_UNIT_PRICE.Visible = True
   '             Me.LBL_ORIGINAL_UNIT_PRICE.Visible = True
   '             '
   '             Me.LBL_COMPANY_COM.Visible = True
   '             '
   '         ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
   '             '----------------------------------------
   '             '移動指示入力チェックリストの場合
   '             '----------------------------------------
   '             Me.TXT_page_title.Text = "移動指示入力チェックリスト"
   '             '
   '             Me.LBL_SUB_JYUCYU_DAY.Text = "移動指示日"
   '             Me.LBL_JYUCYU_NO.Text = "移動指示No"
   '             Me.LBL_SYUKA_SOKO.Text = "払出場所"
   '             Me.LBL_SAKI_SOKO.Text = "受入場所"
   '             '
   '             Me.LBL_CHUMON_NO.Visible = False
   '             Me.LBL_EIGYO_BU.Visible = False
   '             Me.LBL_TANCD.Visible = False
   '             Me.LBL_ROOT.Visible = False
   '             Me.LBL_TOKUI_CD.Visible = False
   '             Me.LBL_DTL_BIKO1.Visible = False
   '             Me.LBL_DTL_BIKO2.Visible = False
   '             Me.LBL_DTL_ORDERNO.Visible = False
   '             '
   '             Me.LBL_SAKI_SOKO.Visible = True
   '             '
   '             Me.LBL_JYUCHU_UNIT_PRICE.Visible = False
   '             Me.LBL_ORIGINAL_UNIT_PRICE.Visible = False
   '             '
			'	Me.LBL_COMPANY_COM.Visible = False
			'	'
			'ElseIf Me.TXT_RPT_TYPE.Text = "3" Then
			'	'----------------------------------------
			'	'売上チェックリストの場合
			'	'----------------------------------------
			'	Me.TXT_page_title.Text = "売上入力チェックリスト"
			'	'
			'	Me.LBL_SUB_JYUCYU_DAY.Text = "売上日"
			'	Me.LBL_JYUCYU_NO.Text = "売上No"
			'	Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
			'	Me.LBL_SAKI_SOKO.Text = ""
			'	'
			'	Me.LBL_CHUMON_NO.Visible = True
			'	Me.LBL_EIGYO_BU.Visible = True
			'	Me.LBL_TANCD.Visible = True
			'	Me.LBL_ROOT.Visible = True
			'	Me.LBL_TOKUI_CD.Visible = True
			'	Me.LBL_DTL_BIKO1.Visible = True
			'	Me.LBL_DTL_BIKO2.Visible = True
			'	Me.LBL_DTL_ORDERNO.Visible = True
			'	'
			'	Me.LBL_SAKI_SOKO.Visible = False
			'	'
			'	Me.LBL_JYUCHU_UNIT_PRICE.Visible = True
			'	Me.LBL_ORIGINAL_UNIT_PRICE.Visible = True
			'	'
			'	Me.LBL_COMPANY_COM.Visible = True

   '         Else
   '             Me.TXT_page_title.Text = ""
   '         End If
   '     Catch ex As Exception
   '         Utl_COM.FNC_ERR_RTN(ex)

   '     End Try
   ' End Sub

	Private Sub GRP_RPT_TYPE_Format(sender As Object, e As EventArgs) Handles GRP_RPT_TYPE.Format
		Try
			'----------------------------------------
			' outputフォーマットの設定
			'----------------------------------------
			TXT_JYUCYU_DAY.OutputFormat = C_FMT_DATE
			TXT_SYUKA_DAY.OutputFormat = C_FMT_DATE
			TXT_NOHIN_DAY.OutputFormat = C_FMT_DATE
			'
			If Me.TXT_RPT_TYPE.Text = "1" Then
				'----------------------------------------
				'受注入力チェックリストの場合
				'----------------------------------------
				Me.TXT_page_title.Text = "受注入力チェックリスト"
				'
				Me.LBL_SUB_JYUCYU_DAY.Text = "受注日"
				Me.LBL_JYUCYU_NO.Text = "受注No"
				Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
				Me.LBL_SAKI_SOKO.Text = ""
				'
				Me.LBL_CHUMON_NO.Visible = True
				Me.LBL_EIGYO_BU.Visible = True
				Me.LBL_TANCD.Visible = True
				Me.LBL_ROOT.Visible = True
				Me.LBL_TOKUI_CD.Visible = True
				Me.LBL_DTL_BIKO1.Visible = True
				Me.LBL_DTL_BIKO2.Visible = True
				Me.LBL_DTL_ORDERNO.Visible = True
				'
				Me.LBL_SAKI_SOKO.Visible = False
				'
				Me.LBL_JYUCHU_UNIT_PRICE.Visible = True
				Me.LBL_ORIGINAL_UNIT_PRICE.Visible = True
				'
				Me.LBL_COMPANY_COM.Visible = True
				'
			ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
				'----------------------------------------
				'移動指示入力チェックリストの場合
				'----------------------------------------
				Me.TXT_page_title.Text = "移動指示入力チェックリスト"
				'
				Me.LBL_SUB_JYUCYU_DAY.Text = "移動指示日"
				Me.LBL_JYUCYU_NO.Text = "移動指示No"
				Me.LBL_SYUKA_SOKO.Text = "払出場所"
				Me.LBL_SAKI_SOKO.Text = "受入場所"
				'
				Me.LBL_CHUMON_NO.Visible = False
				Me.LBL_EIGYO_BU.Visible = False
				Me.LBL_TANCD.Visible = False
				Me.LBL_ROOT.Visible = False
				Me.LBL_TOKUI_CD.Visible = False
				Me.LBL_DTL_BIKO1.Visible = False
				Me.LBL_DTL_BIKO2.Visible = False
				Me.LBL_DTL_ORDERNO.Visible = False
				'
				Me.LBL_SAKI_SOKO.Visible = True
				'
				Me.LBL_JYUCHU_UNIT_PRICE.Visible = False
				Me.LBL_ORIGINAL_UNIT_PRICE.Visible = False
				'
				Me.LBL_COMPANY_COM.Visible = False
				'
			ElseIf Me.TXT_RPT_TYPE.Text = "3" Then
				'----------------------------------------
				'売上チェックリストの場合
				'----------------------------------------
				Me.TXT_page_title.Text = "売上入力チェックリスト"
				'
				Me.LBL_SUB_JYUCYU_DAY.Text = "売上日"
				Me.LBL_JYUCYU_NO.Text = "売上No"
				Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
				Me.LBL_SAKI_SOKO.Text = ""
				'
				Me.LBL_CHUMON_NO.Visible = True
				Me.LBL_EIGYO_BU.Visible = True
				Me.LBL_TANCD.Visible = True
				Me.LBL_ROOT.Visible = True
				Me.LBL_TOKUI_CD.Visible = True
				Me.LBL_DTL_BIKO1.Visible = True
				Me.LBL_DTL_BIKO2.Visible = True
				Me.LBL_DTL_ORDERNO.Visible = True
				'
				Me.LBL_SAKI_SOKO.Visible = False
				'
				Me.LBL_JYUCHU_UNIT_PRICE.Visible = True
				Me.LBL_ORIGINAL_UNIT_PRICE.Visible = True
				'
				Me.LBL_COMPANY_COM.Visible = True
            ElseIf Me.TXT_RPT_TYPE.Text = "4" Then
                '----------------------------------------
                '受注入力チェックリストの場合
                '----------------------------------------
                Me.TXT_page_title.Text = "入庫待ちチェックリスト"
                '
                Me.LBL_SUB_JYUCYU_DAY.Text = "受注日"
                Me.LBL_JYUCYU_NO.Text = "受注No"
                Me.LBL_SYUKA_SOKO.Text = "出荷倉庫"
                Me.LBL_SAKI_SOKO.Text = ""
                '
                Me.LBL_CHUMON_NO.Visible = True
                Me.LBL_EIGYO_BU.Visible = True
                Me.LBL_TANCD.Visible = True
                Me.LBL_ROOT.Visible = True
                Me.LBL_TOKUI_CD.Visible = True
                Me.LBL_DTL_BIKO1.Visible = True
                Me.LBL_DTL_BIKO2.Visible = True
                Me.LBL_DTL_ORDERNO.Visible = True
                '
                Me.LBL_SAKI_SOKO.Visible = False
                '
                Me.LBL_JYUCHU_UNIT_PRICE.Visible = True
                Me.LBL_ORIGINAL_UNIT_PRICE.Visible = True
                '
                Me.LBL_COMPANY_COM.Visible = True
                '
            Else
                Me.TXT_page_title.Text = ""
			End If
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)

		End Try
	End Sub


    Private Sub GroupHeader1_BeforePrint(sender As Object, e As EventArgs) Handles GroupHeader1.BeforePrint
        Try
            '----------------------------------------
            '合計行計算値初期化
            '----------------------------------------
            D_TTL_SURYO = 0
            D_TTL_AMOUNT = 0
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GRP_受注番号_Format(sender As Object, e As EventArgs) Handles GRP_受注番号.Format
        '
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_JYUCYU_DAY.OutputFormat = C_FMT_DATE
            TXT_SYUKA_DAY.OutputFormat = C_FMT_DATE
            TXT_NOHIN_DAY.OutputFormat = C_FMT_DATE
            '
            '----------------------------------------
            ' 表示非表示の調整
            '----------------------------------------
			If Me.TXT_RPT_TYPE_DTL.Value = "1" _
			OrElse Me.TXT_RPT_TYPE_DTL.Value = "3" _
			Then
				'----------------------------------------
				'受注入力チェックリスト、売上チェックリストの場合
				'----------------------------------------
				Me.TXT_CHUMON_NO.Visible = True
				Me.TXT_EIGYO_BU.Visible = True
				Me.TXT_EIGYO_BU_NAME.Visible = True
				Me.TXT_TANCD.Visible = True
				Me.TXT_TANCD_NAME.Visible = True
				Me.TXT_ROOT.Visible = True
				Me.TXT_TOKUI_CD.Visible = True
				Me.TXT_TOKUI_CD_2.Visible = True
				Me.TXT_TOKUI_NAME.Visible = True
				'
				Me.TXT_SAKI_SOKO.Visible = False
				Me.TXT_SAKI_SOKO_NAME.Visible = False
				'
			ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
				'----------------------------------------
				'移動指示入力チェックリストの場合
				'----------------------------------------
				Me.TXT_CHUMON_NO.Visible = False
				Me.TXT_EIGYO_BU.Visible = False
				Me.TXT_EIGYO_BU_NAME.Visible = False
				Me.TXT_TANCD.Visible = False
				Me.TXT_TANCD_NAME.Visible = False
				Me.TXT_ROOT.Visible = False
				Me.TXT_TOKUI_CD.Visible = False
				Me.TXT_TOKUI_CD_2.Visible = False
				Me.TXT_TOKUI_NAME.Visible = False
				'
				Me.TXT_SAKI_SOKO.Visible = True
				Me.TXT_SAKI_SOKO_NAME.Visible = True
				'
			End If
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
    End Sub


    Private Sub GRP_商品コード_Format(sender As Object, e As EventArgs) Handles GRP_商品コード.Format
        Try
            '----------------------------------------
            ' 1行目の場合、ラインを表示しない
            '----------------------------------------
            If TXT_DTL_NO.Value = 1 Then
                LIN_DTL.Visible = False
            Else
                LIN_DTL.Visible = True
            End If
            '----------------------------------------
            '合計行計算値初期化
            '----------------------------------------
            D_TTL_SURYO = D_TTL_SURYO + Me.TXT_DTL_SURYO.Value
            D_TTL_AMOUNT = D_TTL_AMOUNT + Me.TXT_DTL_AMOUNT.Value
            ''
            ''----------------------------------------
            '' outputフォーマットの設定
            ''----------------------------------------
            'TXT_DTL_SURYO.OutputFormat = C_FMT_PRICE
            'TXT_DTL_JYUCHU_UNIT_PRICE.OutputFormat = C_FMT_PRICE
            'TXT_DTL_ORIGINAL_UNIT_PRICE.OutputFormat = C_FMT_PRICE
            'TXT_DTL_AMOUNT.OutputFormat = C_FMT_PRICE
            '----------------------------------------
            ' 表示非表示の調整
            '----------------------------------------
			If Me.TXT_RPT_TYPE_DTL.Value = "1" _
			OrElse Me.TXT_RPT_TYPE_DTL.Value = "3" _
			Then
				'----------------------------------------
				'受注入力チェックリストの場合
				'----------------------------------------
				Me.TXT_CHUMON_NO.Visible = True
				Me.TXT_EIGYO_BU.Visible = True
				Me.TXT_EIGYO_BU_NAME.Visible = True
				Me.TXT_TANCD.Visible = True
				Me.TXT_TANCD_NAME.Visible = True
				Me.TXT_ROOT.Visible = True
				Me.TXT_TOKUI_CD.Visible = True
				Me.TXT_TOKUI_CD_2.Visible = True
				Me.TXT_TOKUI_NAME.Visible = True
				'
				Me.TXT_SAKI_SOKO.Visible = False
				Me.TXT_SAKI_SOKO_NAME.Visible = False
				'
				Me.TXT_DTL_JYUCHU_UNIT_PRICE.Visible = True
				Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Visible = True
				Me.TXT_DTL_AMOUNT.Visible = True
				'
				Me.TXT_COMPANY_COM.Visible = True

				If Val(Utl_COM.FNC_CNV_NUL(Me.TXT_SET_KBN.Text, "0")) = 1 Then
					'----------------------------------------
					' セット商品明細が存在する場合、
					' 商品を表示、セット品明細は表示。
					' 子商品の分割線を表示する
					'----------------------------------------
					Me.LIN_CHILD.Visible = True
					Me.Detail.Visible = True
				Else
					'----------------------------------------
					' セット商品明細が存在しない場合、
					' 商品を表示、セット品明細は表示しない。
					' 子商品の分割線は表示しない
					'----------------------------------------
					Me.LIN_CHILD.Visible = False
					Me.Detail.Visible = False
				End If

			ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
				'----------------------------------------
				'移動指示入力チェックリストの場合
				'----------------------------------------
				Me.TXT_CHUMON_NO.Visible = False
				Me.TXT_EIGYO_BU.Visible = False
				Me.TXT_EIGYO_BU_NAME.Visible = False
				Me.TXT_TANCD.Visible = False
				Me.TXT_TANCD_NAME.Visible = False
				Me.TXT_ROOT.Visible = False
				Me.TXT_TOKUI_CD.Visible = False
				Me.TXT_TOKUI_CD_2.Visible = False
				Me.TXT_TOKUI_NAME.Visible = False
				'
				Me.TXT_SAKI_SOKO.Visible = True
				Me.TXT_SAKI_SOKO_NAME.Visible = True
				'
				Me.TXT_DTL_JYUCHU_UNIT_PRICE.Visible = False
				Me.TXT_DTL_ORIGINAL_UNIT_PRICE.Visible = False
				Me.TXT_DTL_AMOUNT.Visible = False
				'
				Me.TXT_COMPANY_COM.Visible = False

				'----------------------------------------
				' セット商品明細表示
				'----------------------------------------
				Me.LIN_CHILD.Visible = False
				Me.Detail.Visible = False
				''
			End If
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
            '----------------------------------------
            ' ブックマークの追加
            '----------------------------------------
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & Me.TXT_ADD_USER.Text & Space(1) & Me.TXT_ADD_USER_NAME.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & Me.TXT_ADD_USER.Text & Space(1) & Me.TXT_ADD_USER_NAME.Text & "\" & Me.TXT_JYUCYU_DAY.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & Me.TXT_ADD_USER.Text & Space(1) & Me.TXT_ADD_USER_NAME.Text & "\" & Me.TXT_JYUCYU_DAY.Text & "\" & Me.TXT_JYUCYU_NO.Text)
            '----------------------------------------
            '
            '----------------------------------------
            '合計行計算値初期化
            '----------------------------------------
            'D_TTL_SURYO = D_TTL_SURYO + Me.TXT_DTL_SURYO.Value
            'D_TTL_AMOUNT = D_TTL_AMOUNT + Me.TXT_DTL_AMOUNT.Value
            '----------------------------------------
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub FOT_受注番号_Format(sender As Object, e As EventArgs) Handles FOT_受注番号.Format
        '
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_TTL_G_SURYO.OutputFormat = C_FMT_PRICE
            TXT_TTL_G_AMOUNT.OutputFormat = C_FMT_PRICE
            '
            '----------------------------------------
            ' 表示非表示の調整
            '----------------------------------------
            If Me.TXT_RPT_TYPE_DTL.Value = "1" Then
                '----------------------------------------
                '受注入力チェックリストの場合
                '----------------------------------------
                Me.TXT_TTL_G_AMOUNT.Visible = True
                '
            ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
                '----------------------------------------
                '移動指示入力チェックリストの場合
                '----------------------------------------
                Me.TXT_TTL_G_AMOUNT.Visible = False
				'
			ElseIf Me.TXT_RPT_TYPE_DTL.Value = "3" Then
				'----------------------------------------
				'売上チェックリストの場合
				'----------------------------------------
				Me.TXT_TTL_G_AMOUNT.Visible = True
				'
			End If
		Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GroupFooter1_BeforePrint(sender As Object, e As EventArgs) Handles GroupFooter1.BeforePrint
        Try
            '----------------------------------------
            '合計行に値を入力
            '----------------------------------------
            Me.TXT_TTL_SURYO.Value = D_TTL_SURYO
            Me.TXT_TTL_AMOUNT.Value = D_TTL_AMOUNT
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GroupFooter1_Format(sender As Object, e As EventArgs) Handles GroupFooter1.Format
        '
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_TTL_SURYO.OutputFormat = C_FMT_PRICE
            TXT_TTL_AMOUNT.OutputFormat = C_FMT_PRICE
            '----------------------------------------
            ' 表示非表示の調整
            '----------------------------------------
            If Me.TXT_RPT_TYPE_DTL.Value = "1" Then
                '----------------------------------------
                '受注入力チェックリストの場合
                '----------------------------------------
                Me.TXT_TTL_AMOUNT.Visible = True
                '
            ElseIf Me.TXT_RPT_TYPE.Value = "2" Then
                '----------------------------------------
                '移動指示入力チェックリストの場合
                '----------------------------------------
                Me.TXT_TTL_AMOUNT.Visible = False
				'
			ElseIf Me.TXT_RPT_TYPE_DTL.Value = "3" Then
				'----------------------------------------
				'売上入力チェックリストの場合
				'----------------------------------------
				Me.TXT_TTL_AMOUNT.Visible = True
				'

			End If
		Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

  
End Class
