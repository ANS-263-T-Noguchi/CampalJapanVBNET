'****************************************************************************************************
'*
'* Summary         : デッドストック表
'*
'* Create Date     : 2016/05/25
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
''' デッドストック表
''' </summary>
''' <remarks></remarks>
Public Class rpt_CS_SK001_R01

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
    ''' 明細最大値
    ''' </summary>
    ''' <remarks></remarks>
    Const C_DTL_CNT As Integer = 39

#End Region

#Region "Member Variable"

    ''' <summary>
    ''' ストックコードカウント
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STOCK_COUNT As Integer = 0

    ''' <summary>
    ''' 明細カウント
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DTL_CNT As Integer = 1

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Public P_MAX_CNT As Integer = 0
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
          
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub


    Private Sub rpt_CC_JU001_R01_ReportEnd(sender As Object, e As EventArgs) Handles Me.ReportEnd

    End Sub

#End Region

#Region "Format"

    Private Sub PageHeader_BeforePrint(sender As Object, e As EventArgs) Handles PageHeader.BeforePrint
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            Me.TXT_TARGET_DATE_FR.OutputFormat = C_FMT_DATE
            Me.TXT_TARGET_DATE_FR.Value = CDate(Me.TXT_TARGET_DATE_FR.Value)
            Me.TXT_TARGET_DATE_TO.OutputFormat = C_FMT_DATE
            Me.TXT_TARGET_DATE_TO.Value = CDate(Me.TXT_TARGET_DATE_TO.Value)
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GroupHeader1_Format(sender As Object, e As EventArgs) Handles GroupHeader1.Format
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            '
            '----------------------------------------
            ' 明細ラインの設定
            '----------------------------------------
            D_STOCK_COUNT = 1
            LIN_DTL.Visible = True
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            Me.TXT_DTL_SURYO.OutputFormat = C_FMT_PRICE
            '
            '----------------------------------------
            ' 明細ラインの設定
            '----------------------------------------
            If CInt(Me.TXT_ROW_NUM.Value) = P_MAX_CNT Then
                '----------------------------------------
                ' 最終行の場合
                '----------------------------------------
                Me.LIN_DTL.Visible = False
                Me.Line5.Visible = True
            Else
                If D_DTL_CNT < C_DTL_CNT Then
                    '----------------------------------------
                    ' ページ最終行でない場合
                    '----------------------------------------
                    Me.Line5.Visible = False
                    '
                    If D_STOCK_COUNT = CInt(Me.TXT_STOCK_SOKO_COUNT.Value) Then
                        Me.LIN_DTL.Visible = False
                    Else
                        Me.LIN_DTL.Visible = True
                    End If
                    D_DTL_CNT = D_DTL_CNT + 1
                Else
                    '----------------------------------------
                    ' ページ最終行の場合
                    '----------------------------------------
                    Me.LIN_DTL.Visible = False
                    Me.Line5.Visible = True
                    D_DTL_CNT = 1
                End If
                '
                D_STOCK_COUNT = D_STOCK_COUNT + 1
            End If

            '
            '--------------------------------------------------------------------------------------------------------------------
            ' ブックマークの追加
            '--------------------------------------------------------------------------------------------------------------------
            Me.Detail.AddBookmark(Me.TXT_page_title.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & _
                                  Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
                                  Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & _
                                  Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
                                  Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text & "\" & _
                                  Me.TXT_STOCK_SOKO.Text & Space(1) & Me.TXT_STOCK_SOKO_NAME.Text)
            '--------------------------------------------------------------------------------------------------------------------
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub
    Private Sub GroupFooter1_Format(sender As Object, e As EventArgs) Handles GroupFooter1.Format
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
