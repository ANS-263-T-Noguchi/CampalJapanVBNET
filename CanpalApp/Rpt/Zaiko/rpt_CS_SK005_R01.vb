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
Public Class rpt_CS_SK005_R01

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
    Const C_DTL_CNT As Integer = 34

#End Region

#Region "Member Variable"

    ' ''' <summary>
    ' ''' ストックコードカウント
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_STOCK_COUNT As Integer = 0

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
            '
            '----------------------------------------
            ' 明細ラインの設定
            '----------------------------------------
            D_DTL_CNT = 0
            LIN_DTL.Visible = False
            Line1.Visible = True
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
         
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GroupHeader1_Format(sender As Object, e As EventArgs) Handles GroupHeader1.Format
        Try
            ''----------------------------------------
            '' outputフォーマットの設定
            ''----------------------------------------
            ''

            ''
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
        
            If FNC_CNT_DTL() Then
                Me.LIN_DTL.Visible = True
                Me.Line1.Visible = False
            Else
                Me.LIN_DTL.Visible = False
                Me.Line1.Visible = True
            End If
            If Val(Me.TXT_ROW_NUM.Text) = P_MAX_CNT Then
                Me.GroupFooter3.NewPage = SectionReportModel.NewPage.None
            End If

            '--------------------------------------------------------------------------------------------------------------------
            ' ブックマークの追加
            '--------------------------------------------------------------------------------------------------------------------
            Me.Detail.AddBookmark(Me.TXT_page_title.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & _
                                  Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
                                  Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text)
            '--------------------------------------------------------------------------------------------------------------------
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub


    Private Sub GroupFooter2_Format(sender As Object, e As EventArgs) Handles GroupFooter2.Format
        Try
            Call FNC_CNT_DTL()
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


    Private Function FNC_CNT_DTL() As Boolean
        Dim D_RTN As Boolean = False
        Try
            Me.D_DTL_CNT = Me.D_DTL_CNT + 1
            If Me.D_DTL_CNT = C_DTL_CNT Then
                Me.D_DTL_CNT = 0
                D_RTN = True
            Else
                D_RTN = False
            End If
        Catch ex As Exception
            Throw ex
        End Try
EXIT_FNC:
        Return D_RTN
    End Function



    Private Sub GroupFooter3_Format(sender As Object, e As EventArgs) Handles GroupFooter3.Format
        Me.D_DTL_CNT = 0
    End Sub
End Class
