'****************************************************************************************************
'*
'* Summary         : 年齢表
'*
'* Create Date     : 2016/09/14
'* Author          : A263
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
''' 年齢表
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UJ008_R01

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

    Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
        Try
            '
          

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GF_売上NO_BeforePrint(sender As Object, e As EventArgs)
        
        Try

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GF_部門CD_BeforePrint(sender As Object, e As EventArgs)
        '
        Dim decVal1 As Decimal = 0
        Dim decVal2 As Decimal = 0
        Dim decVal3 As Decimal = 0
        '
        Try
            '


        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GF_売上日_BeforePrint(sender As Object, e As EventArgs)
        '
        Dim decVal1 As Decimal = 0
        Dim decVal2 As Decimal = 0
        Dim decVal3 As Decimal = 0
        '
        Try
            '


        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region


End Class
