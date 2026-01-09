'****************************************************************************************************
'*
'* Summary         : 請求書
'*
'* Create Date     : 2016/07/13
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
''' 請求書
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UK113_R01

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
    ''' <summary>
    ''' 明細最大値
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DTL_CNT As Integer = 34 '25

    ''' <summary>
    ''' 明細最大値
    ''' </summary>
    ''' <remarks></remarks>
    Const C_DTL_CNT_1 As Integer = 34 '25

    ''' <summary>
    ''' 明細最大値
    ''' </summary>
    ''' <remarks></remarks>
    Const C_DTL_CNT_2 As Integer = 45 '33
#End Region

#Region "Member Variable"

    ''' <summary>
    ''' 明細現在行チェック用
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DTL_CHK_ROW As Integer = 0

    ''' <summary>
    ''' 残高表示・計算用
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_残高 As Decimal = 0

#End Region

#Region "Constructor"

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Private Sub rpt_CC_JU001_R01_DataInitialize(sender As Object, e As EventArgs) Handles Me.DataInitialize
        Try
            'TXT_output_date.Value = Now.ToString("yyyy/MM/dd HH:mm:ss")
            'TXT_outputUser.Value = Utl_COM.C_USR_NAM

            Me.D_DTL_CNT = C_DTL_CNT_1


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

            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GroupHeader1_BeforePrint(sender As Object, e As EventArgs) Handles GroupHeader1.BeforePrint
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GroupHeader1_Format(sender As Object, e As EventArgs) Handles GroupHeader1.Format
        Try
            '----------------------------------------
            ' outputフォーマットの設定
            '----------------------------------------

            '----------------------------------------
            ' 明細ラインの設定
            '----------------------------------------

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub GRP_請求先_AfterPrint(sender As Object, e As EventArgs) Handles GRP_請求先.AfterPrint

    End Sub

    Private Sub GRP_請求先_Format(sender As Object, e As EventArgs) Handles GRP_請求先.Format
        Try

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try

    End Sub

	Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
		Try

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Dim D_URI_VIS As Boolean = True

	Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
		'
		Dim D_ROW_CNT As Integer = 0
		'
		Try
			Dim D_SEQ As Integer = 0
			Dim D_GYONO As Integer = 0
			'
			D_SEQ = Utl_COM.FNC_CNV_NUL(TXT_SEQ.Value, 0)
			D_GYONO = Utl_COM.FNC_CNV_NUL(TXT_GYONO.Value, 0)
			'
			Call SUB_VIS_DTL(True)
			'
			With Me.TXT_DTL_ZAN_AMOUNT
                If D_SEQ = 0 Then
                    '----------------------------------------
                    ' 請求書1行目：前回御請求金額表示
                    '----------------------------------------
                    '残高表示と計算
                    .Visible = True
                    D_残高 = Utl_COM.FNC_CNV_NUL(Me.TXT_ZEN_ZAN_AMOUNT.Value, 0)
                    .Value = Utl_COM.FNC_CNV_NUL(Me.TXT_ZEN_ZAN_AMOUNT.Value, 0)
                    '
                    'チェック変数に現在行を代入
                    D_DTL_CHK_ROW = Me.TXT_ROW_NUM.Value
                    '
                    Me.D_URI_VIS = True
                    '
                ElseIf D_SEQ = 10 And D_GYONO = 0 Then
                    '----------------------------------------
                    ' 請求書最終行：今回御請求金額表示
                    '----------------------------------------
                    '残高表示と計算
                    .Visible = True
                    .Value = Utl_COM.FNC_CNV_NUL(Me.TXT_ZAN_AMOUNT.Value, 0)
                    '
                    Me.D_URI_VIS = True
                    '
                    Me.D_DTL_CNT = C_DTL_CNT_1
                    '

                ElseIf D_SEQ = 7 Then
                    '----------------------------------------
                    ' 請求書繰越行(前ページより繰越)：
                    '----------------------------------------
                    '残高表示と計算
                    .Visible = False
                    '
                    Me.D_URI_VIS = True
                    '
                ElseIf D_SEQ = 8 Then
                    '----------------------------------------
                    ' 請求書繰越行(次ページへ繰越)：
                    '----------------------------------------
                    '残高表示と計算
                    .Visible = False
                    '
                    Me.D_URI_VIS = True
                    '
                ElseIf D_SEQ = 9 And D_GYONO = 9 Then
                    '残高表示と計算
                    .Visible = True
                    D_残高 = D_残高 _
                           + Utl_COM.FNC_CNV_NUL(Me.TXT_DTL_AMOUNT.Value, 0) _
                            + Utl_COM.FNC_CNV_NUL(Me.TXT_DTL_TAX_AMOUNT.Value, 0)
                    .Value = D_残高
                    Me.D_URI_VIS = True
                Else
                    '----------------------------------------
                    ' 明細表示
                    '----------------------------------------
                    If D_GYONO = 9 Then
                        '----------------------------------------
                        ' 受注合計行の場合 
                        '----------------------------------------
                        '残高表示と計算
                        .Visible = True
                        D_残高 = D_残高 _
                               + Utl_COM.FNC_CNV_NUL(Me.TXT_DTL_AMOUNT.Value, 0)
                        '+ Utl_COM.FNC_CNV_NUL(Me.TXT_DTL_TAX_AMOUNT.Value, 0)
                        .Value = D_残高
                        '
                        Me.D_URI_VIS = True
                        '
                    ElseIf D_GYONO > 100 Then
                        '----------------------------------------
                        ' 入金の場合
                        '----------------------------------------
                        '残高表示と計算
                        .Visible = True
                        D_残高 = D_残高 - Utl_COM.FNC_CNV_NUL(Me.TXT_DTL_NYUKIN_AMOUNT.Value, 0)
                        .Value = D_残高
                        '
                        Me.D_URI_VIS = True
                        '
                    Else
                        '----------------------------------------
                        ' その他（売上）の場合
                        '----------------------------------------
                        '残高表示
                        .Visible = False
						'
						If Me.D_URI_VIS Then
							'
							Me.D_URI_VIS = False
						Else
							Call SUB_VIS_DTL(False)
						End If
					End If
					'
				End If
			End With
            '
            With Me.TXT_DTL_TAX_AMOUNT
                If D_SEQ = 9 And D_GYONO = 9 Then
                    .Visible = True
                Else
                    .Visible = False
                End If
            End With

            '----------------------------------------
            ' 現在行の計算
            '----------------------------------------
            D_ROW_CNT = Me.TXT_ROW_NUM.Value - Me.D_DTL_CHK_ROW
			'
			'----------------------------------------
			' 明細　背景色の設定
			'----------------------------------------
			Select Case D_ROW_CNT Mod 4
				Case 0, 1
					Me.SHP_DTL_BKC.Visible = False
				Case 2, 3
					Me.SHP_DTL_BKC.Visible = True
			End Select

			'----------------------------------------
			' 最終行の場合の処理
			'----------------------------------------
			'行の下線は基本は表示しない
			Me.LIN_DTL.Visible = False

			'明細最終行の場合
			If D_ROW_CNT = D_DTL_CNT Then

				'行の下線を表示する
				Me.LIN_DTL.Visible = True

				'チェック用の変数に現在の行Noの次の行Noを代入
				D_DTL_CHK_ROW = Me.TXT_ROW_NUM.Value + 1

				Me.D_DTL_CNT = C_DTL_CNT_2
				'Me.GroupHeader3.Visible = True
			Else
				'Me.GroupHeader3.Visible = False
			End If
			'--------------------------------------------------------------------------------------------------------------------
			' ブックマークの追加
			'--------------------------------------------------------------------------------------------------------------------
			If D_SEQ = 0 Then
				Me.Detail.AddBookmark(Me.TXT_SEIKYU_DAY.Text)
				Me.Detail.AddBookmark(Me.TXT_SEIKYU_DAY.Text & "\" & Me.TextBox4.Text & Space(1) & Me.TXT_SEIKYU_NAME.Text)
			End If
            'Me.TXT_HED_ZAN_AMOUNT.Value = Val(D_残高)


            '20171228 備考１、備考２
            If TXT_BIKO2.Text.ToString().Trim.Length > 0 Then
                TXT_BIKO1.Width = 0.8
            Else
                TXT_BIKO1.Width = 1.7
            End If

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

    Private Sub SUB_VIS_DTL(ByVal P1 As Boolean)
        Me.TXT_DTL_DENPYO_DAY.Visible = P1
        Me.TXT_DTL_CHUMON_NO.Visible = P1
        Me.TXT_DTL_KBN_NAME.Visible = P1
        Me.TXT_DTL_DENPYO_NO.Visible = P1
    End Sub

#End Region

End Class
