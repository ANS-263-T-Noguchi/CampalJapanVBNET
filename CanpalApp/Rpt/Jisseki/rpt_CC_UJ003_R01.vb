'****************************************************************************************************
'*
'* Summary         : 得意先別
'*
'* Create Date     : 2016/09/27
'* Author          : A235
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
''' 得意先別
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UJ003_R01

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

	Private Sub rpt_DataInitialize(sender As Object, e As EventArgs) Handles Me.DataInitialize
		Try
			TXT_output_date.Value = Now.ToString("yyyy/MM/dd HH:mm:ss")
			TXT_outputUser.Value = Utl_COM.C_USR_NAM
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

#End Region

#Region "Event Code (Common)"

	Private Sub GH2_BeforePrint(sender As Object, e As EventArgs) Handles GH2.BeforePrint
		Dim blnVisible As Boolean = True
		'
		Try
			Select Case Val(GH2_TXT_データ区分.Value)
				Case 1, 2
					blnVisible = True
				Case Else
					blnVisible = False
			End Select
			'
			Me.GH2_TXT_得意先名.Visible = blnVisible
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub GH3_BeforePrint(sender As Object, e As EventArgs) Handles GH3.BeforePrint
		Dim blnVisible As Boolean = True
		'
		Try
			Select Case Val(GH3_TXT_データ区分.Value)
				Case 1, 2
					blnVisible = True
				Case Else
					blnVisible = False
			End Select
			'
			Me.GH3_TXT_データ区分名.Visible = blnVisible
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub GF3_BeforePrint(sender As Object, e As EventArgs) Handles GF3.BeforePrint
		Dim blnVisible As Boolean = True
		'
		Try
			Select Case Val(GF3_TXT_データ区分.Value)
				Case 1, 2
					blnVisible = True
				Case Else
					blnVisible = False
			End Select
			'
			Me.GF3_LIN1.Visible = blnVisible

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
		'
		Dim blnVisible As Boolean = True
		'
		Try
			'
			Select Case Val(TXT_データ区分.Value)
				Case 1, 2
					blnVisible = True
					Line_DTL_T1.Visible = False
					Line_DTL_B1.Left = DTL_Line_K2.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Dash

				Case Else
					blnVisible = False
					Select Case Val(TXT_データ区分.Value)
						Case 12, 91, 92
							Line_DTL_T1.Visible = False
						Case Else
							Line_DTL_T1.Visible = True
					End Select
					Line_DTL_B1.Left = 0
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid

			End Select
			'
			TXT_得意先名.Visible = Not blnVisible
			TXT_商品分類CD名.Visible = blnVisible
			DTL_Line_K1.Visible = blnVisible
			DTL_Line_K2.Visible = blnVisible

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

#End Region

End Class
