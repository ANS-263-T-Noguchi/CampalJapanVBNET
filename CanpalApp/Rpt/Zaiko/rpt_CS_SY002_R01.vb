'****************************************************************************************************
'*
'* Summary         : 荷揃リスト
'*
'* Create Date     : 2016/06/24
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
''' 荷揃リスト
''' </summary>
''' <remarks></remarks>
Public Class rpt_CS_SY002_R01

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

#End Region

#Region "Member Variable"

    ''' <summary>
    ''' ラインの表示用
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_FLG_DTL_LIN As Boolean = False
#End Region

#Region "Constructor"

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Private Sub rpt_CS_SY002_R01_DataInitialize(sender As Object, e As EventArgs) Handles Me.DataInitialize
        Try
            TXT_output_date.Value = Now.ToString("yyyy/MM/dd HH:mm:ss")
            TXT_outputUser.Value = Utl_COM.C_USR_NAM
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub rpt_CS_SY002_R01_ReportStart(sender As Object, e As EventArgs) Handles Me.ReportStart
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_H_SYUKA_DAY.OutputFormat = C_FMT_DATE
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try

    End Sub

    Private Sub rpt_CS_SY002_R01_ReportEnd(sender As Object, e As EventArgs) Handles Me.ReportEnd

    End Sub
#End Region

#Region "Format"

    Private Sub PageHeader_Format(sender As Object, e As EventArgs) Handles PageHeader.Format
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_H_SYUKA_DAY.OutputFormat = C_FMT_DATE
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub


    Private Sub GRP_得意先_BeforePrint(sender As Object, e As EventArgs) Handles GRP_得意先.BeforePrint

    End Sub

    Private Sub GRP_得意先_Format(sender As Object, e As EventArgs) Handles GRP_得意先.Format
        Try
            Me.D_FLG_DTL_LIN = True
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
            If Me.D_FLG_DTL_LIN Then
                Me.D_FLG_DTL_LIN = False

                Me.LIN_DTL.LineStyle = SectionReportModel.LineStyle.Solid
            Else
                Me.LIN_DTL.LineStyle = SectionReportModel.LineStyle.Dot
            End If

            '----------------------------------------
            ' セット品の場合は、
            ' 子商品の場合、表示をずらす
            '----------------------------------------
            Call SUB_VIS_HIN(Val(Me.TXT_KBN.Value))
            '
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------
            TXT_DTL_SURYO.OutputFormat = C_FMT_PRICE

            '----------------------------------------
            ' ブックマークの追加
            '----------------------------------------
            Me.Detail.AddBookmark(Me.TXT_H_SYUKA_SOKO.Text & Space(1) & Me.TXT_H_SYUKA_SOKO_NAME.Text)
            Me.Detail.AddBookmark(Me.TXT_H_SYUKA_SOKO.Text & Space(1) & Me.TXT_H_SYUKA_SOKO_NAME.Text & "\" & _
                                  Me.TXT_DENPYO_NO.Text)
            Me.Detail.AddBookmark(Me.TXT_H_SYUKA_SOKO.Text & Space(1) & Me.TXT_H_SYUKA_SOKO_NAME.Text & "\" & _
                                  Me.TXT_DENPYO_NO.Text & "\" & _
                                  Me.TXT_TOKUI_CD.Text & Space(1) & Me.TXT_TOKUI_CD_2.Text & Space(1) & Me.TXT_TOKUI_NAME.Text)
            Select Case Val(Me.TXT_KBN.Value)
                Case 1
                    Me.Detail.AddBookmark(Me.TXT_H_SYUKA_SOKO.Text & Space(1) & Me.TXT_H_SYUKA_SOKO_NAME.Text & "\" & _
                                          Me.TXT_DENPYO_NO.Text & "\" & _
                                          Me.TXT_TOKUI_CD.Text & Space(1) & Me.TXT_TOKUI_CD_2.Text & Space(1) & Me.TXT_TOKUI_NAME.Text & "\" & _
                                          Me.TXT_HINCD.Text & Space(1) & Me.TXT_SIZE.Text & Space(1) & Me.TXT_COLOR.Text & Space(1) & _
                                          Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text _
                                          )
                Case 2
                    '
                Case Else
                    Me.Detail.AddBookmark(Me.TXT_H_SYUKA_SOKO.Text & Space(1) & Me.TXT_H_SYUKA_SOKO_NAME.Text & "\" & _
                                          Me.TXT_DENPYO_NO.Text & "\" & _
                                          Me.TXT_TOKUI_CD.Text & Space(1) & Me.TXT_TOKUI_CD_2.Text & Space(1) & Me.TXT_TOKUI_NAME.Text & "\" & _
                                          Me.TXT_HINCD.Text & Space(1) & Me.TXT_SIZE.Text & Space(1) & Me.TXT_COLOR.Text & Space(1) & _
                                          Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text _
                                          )
            End Select
            '----------------------------------------

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' 区分
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Sub SUB_VIS_HIN(ByVal P1 As Integer)
        Try
            Select Case P1
                Case 1
                    Call SUB_VIS_HIN_CLD(False)
                Case 2
                    Call SUB_VIS_HIN_CLD(True)
                Case Else
                    Call SUB_VIS_HIN_CLD(False)
            End Select
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="P1">子商品か否か
    ''' (t:セット品の子商品の場合 f:セット品でない場合か、あるいはセット品の親商品である場合)</param>
    ''' <remarks></remarks>
    Private Sub SUB_VIS_HIN_CLD(ByVal P1 As Boolean)
        Me.TXT_HINCD.Visible = Not (P1)
        Me.TXT_SIZE.Visible = Not (P1)
        Me.TXT_COLOR.Visible = Not (P1)
        '
        Me.TXT_HIN_NAME.Visible = Not (P1)
        Me.TXT_SIZE_NAME.Visible = Not (P1)
        Me.TXT_COLOR_NAME.Visible = Not (P1)
        '
        Me.TXT_HINCD_CHILD.Visible = P1
        Me.TXT_SIZE_CHILD.Visible = P1
        Me.TXT_COLOR_CHILD.Visible = P1
        '
        Me.TXT_HIN_NAME_CHILD.Visible = P1
        Me.TXT_SIZE_NAME_CHILD.Visible = P1
        Me.TXT_COLOR_NAME_CHILD.Visible = P1
    End Sub

#End Region

End Class
