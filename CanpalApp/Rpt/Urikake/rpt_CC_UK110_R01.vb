'****************************************************************************************************
'*
'* Summary         : 請求一覧表
'*
'* Create Date     : 2016/06/28
'* Author          : M.Togashi
'*
'* Last Update     :2023/08/09
'* Updater         :K.Kimura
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
''' 請求一覧表
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UK110_R01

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
    ''' フォーマット：数値
    ''' </summary>
    ''' <remarks></remarks>
    Private C_FMT_NUM As String = "##0"
    ' ''' <summary>
    ' ''' 明細最大値
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Const C_DTL_CNT As Integer = 39

#End Region

#Region "Member Variable"

    ' ''' <summary>
    ' ''' ストックコードカウント
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_STOCK_COUNT As Integer = 0

    ' ''' <summary>
    ' ''' 明細カウント
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_DTL_CNT As Integer = 1

    ' ''' <summary>
    ' ''' 
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Public P_MAX_CNT As Integer = 0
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

    Private Sub rpt_CC_UK110_R01_ReportStart(sender As Object, e As EventArgs) Handles Me.ReportStart
        Try

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub


    Private Sub rpt_CC_UK110_R01_ReportEnd(sender As Object, e As EventArgs) Handles Me.ReportEnd

    End Sub

#End Region

#Region "Format"

    Private Sub PageHeader_BeforePrint(sender As Object, e As EventArgs) Handles PageHeader.BeforePrint
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            'Me.TXT_SEIKYU_DAY.OutputFormat = C_FMT_DATE
            'Me.TXT_SEIKYU_DAY.Value = CDate(Me.TXT_SEIKYU_DAY.Value)
            'Me.LBL_DTL_TAX_RATE.OutputFormat = C_FMT_NUM
            'Me.LBL_DTL_TAX_RATE.Value = CInt(Me.LBL_DTL_TAX_RATE.Value)
            'Me.LBL_DTL_TAX_RATE_2.OutputFormat = C_FMT_NUM
            'Me.LBL_DTL_TAX_RATE_2.Value = CInt(Me.LBL_DTL_TAX_RATE_2.Value)
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    'Private Sub PageHeader_Format(sender As Object, e As EventArgs) Handles PageHeader.Format

    'End Sub
    Private Sub GroupHeader1_Format(sender As Object, e As EventArgs)
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            '
            '----------------------------------------
            ' 明細ラインの設定
            '----------------------------------------
            'D_STOCK_COUNT = 1
            'LIN_DTL.Visible = True
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            Me.TXT_ZENZAN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_NYUKIN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_BALANCE_CARRIED.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_HENPIN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX_SAGAKU.OutputFormat = C_FMT_PRICE
            Me.TXT_SEIKYU_AMOUNT.OutputFormat = C_FMT_PRICE
            '
            Me.TXT_DTL_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_TAX.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_2.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_TAX_2.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX_41.OutputFormat = C_FMT_PRICE
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            Me.TXT_ZENZAN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_NYUKIN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_BALANCE_CARRIED.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_HENPIN_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX_SAGAKU.OutputFormat = C_FMT_PRICE
            Me.TXT_SEIKYU_AMOUNT.OutputFormat = C_FMT_PRICE
            '
            Me.TXT_DTL_AMOUNT.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_TAX.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_2.OutputFormat = C_FMT_PRICE
            Me.TXT_DTL_AMOUNT_TAX_2.OutputFormat = C_FMT_PRICE
            Me.TXT_AMOUNT_TAX_41.OutputFormat = C_FMT_PRICE
            '
            '--------------------------------------------------------------------------------------------------------------------
            ' ブックマークの追加
            '--------------------------------------------------------------------------------------------------------------------
            'Me.Detail.AddBookmark(Me.TXT_page_title.Text)
            'Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & _
            '                      Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
            '                      Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text)
            'Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & _
            '                      Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
            '                      Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text & "\" & _
            '                      Me.TXT_STOCK_SOKO.Text & Space(1) & Me.TXT_STOCK_SOKO_NAME.Text)
            '--------------------------------------------------------------------------------------------------------------------
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub
    Private Sub GroupFooter1_Format(sender As Object, e As EventArgs)
        Try

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub PageFooter_Format(sender As Object, e As EventArgs) Handles PageFooter.Format
        Try

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

End Class
