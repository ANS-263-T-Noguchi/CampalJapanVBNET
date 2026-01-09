'****************************************************************************************************
'*
'* Summary         : 売上入金実績
'*
'* Create Date     : 2016/09/30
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
''' 売上入金実績
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UJ006_R01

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

	Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
		'
		Try
			'
	',	DATA_KBN						int				DEFAULT 0	--データ区分 110:売上(税込)、120:入金、
	'																--			 200:タイトル'内訳'
	'																--			 210:売上(税別)、220:粗利、230:原価、
	'																--			 240:入金
	'																--			 241:入金(振込)、242:入金(現金)、243:入金(手形)、244:入金(相殺)、245:入金(訂正)

			Select Case Val(Me.TXT_データ区分.Value)
				Case 110
				'/	売上(税込)
					TXT_データ区分名.Alignment = Section.TextAlignment.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 1
				Case 120
				'/	入金
					TXT_データ区分名.Alignment = Section.TextAlignment.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 2
				Case 200
				'/	タイトル'内訳'
					TXT_データ区分名.Alignment = Section.TextAlignment.Center
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 2
				Case 210, 220, 230
				'/	210:売上(税別)、220:粗利、230:原価、
					TXT_データ区分名.Alignment = Section.TextAlignment.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 1
				Case 240
				'/	240:入金
					TXT_データ区分名.Alignment = Section.TextAlignment.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 1
				Case 241, 242, 243, 244, 245
				'/	241:入金(振込)、242:入金(現金)、243:入金(手形)、244:入金(相殺)、245:入金(訂正)
					TXT_データ区分名.Alignment = Section.TextAlignment.Right
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Dash
					Line_DTL_B1.LineWeight = 1
				Case Else
					TXT_データ区分名.Alignment = Section.TextAlignment.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineWeight = 1
			End Select

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

#End Region

End Class
