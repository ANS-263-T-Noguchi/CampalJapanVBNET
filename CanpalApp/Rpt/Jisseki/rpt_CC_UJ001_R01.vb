'****************************************************************************************************
'*
'* Summary         : 年間推移表
'*
'* Create Date     : 2016/09/22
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
''' 年間推移表
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UJ001_R01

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

	Private Sub GH_GRP_KEY2_BeforePrint(sender As Object, e As EventArgs) Handles GH_GRP_KEY2.BeforePrint
		Dim strKeyCD As String = GH_GRP_KEY2_GRP_KEY3_CD.Text.PadRight(10, "0")
		Dim sigWidth As Single = GrapeCity.ActiveReports.SectionReport.CmToInch(1.75) 'Me.GH_GRP_KEY2_GRP_KEY2名.Width
		Dim sigHeight As Single = Me.GH_GRP_KEY2_GRP_KEY2名.Height
		'
		Try
			If strKeyCD.Substring(1, 4) = "0000" Then
				Me.GH_GRP_KEY2_GRP_KEY2名.Size = New System.Drawing.SizeF(sigWidth * 2, sigHeight)
			Else
				Me.GH_GRP_KEY2_GRP_KEY2名.Size = New System.Drawing.SizeF(sigWidth, sigHeight)
			End If
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub GH_GRP_KEY3_BeforePrint(sender As Object, e As EventArgs) Handles GH_GRP_KEY3.BeforePrint
		Dim strKeyCD As String = GH_GRP_KEY3_GRP_KEY4_CD.Text.PadRight(10, "0")
		Dim sigWidth As Single = GrapeCity.ActiveReports.SectionReport.CmToInch(1.75) 'Me.GH_GRP_KEY3_GRP_KEY3名.Width
		Dim sigHeight As Single = Me.GH_GRP_KEY3_GRP_KEY3名.Height
		'
		Try
			If strKeyCD.Substring(1, 4) = "0000" Then
				Me.GH_GRP_KEY3_GRP_KEY3名.Size = New System.Drawing.SizeF(sigWidth * 2, sigHeight)
			Else
				Me.GH_GRP_KEY3_GRP_KEY3名.Size = New System.Drawing.SizeF(sigWidth, sigHeight)
			End If
		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub Detail_BeforePrint(sender As Object, e As EventArgs) Handles Detail.BeforePrint
		'
		Dim strKeyCD As String = Me.TXT_商品群CDグループ.Text.PadRight(10, "0")
		Dim blnVisivle As Boolean = True
		'
		Try
			'
			If strKeyCD.Substring(0, 1) = "9" Then
				blnVisivle = False
			End If
			'
			GRP_KEY4名.Visible = blnVisivle
			TXT_月度01_売上金額.Visible = blnVisivle
			TXT_月度02_売上金額.Visible = blnVisivle
			TXT_月度03_売上金額.Visible = blnVisivle
			TXT_月度04_売上金額.Visible = blnVisivle
			TXT_月度05_売上金額.Visible = blnVisivle
			TXT_月度06_売上金額.Visible = blnVisivle
			TXT_月度07_売上金額.Visible = blnVisivle
			TXT_月度08_売上金額.Visible = blnVisivle
			TXT_月度09_売上金額.Visible = blnVisivle
			TXT_月度10_売上金額.Visible = blnVisivle
			TXT_月度11_売上金額.Visible = blnVisivle
			TXT_月度12_売上金額.Visible = blnVisivle
			TXT_月度合計_売上金額.Visible = blnVisivle
			'
			Select Case Val(Me.TXT_データ区分.Value)
				Case 0
					Line_DTL_T1.Visible = False
					Line_DTL_B1.Left = TXT_月度01_売上金額.Left
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Dash
					'
					blnVisivle = (strKeyCD.Substring(0, 1) <> "9")
					DTL_Line_K1.Visible = blnVisivle
					'
					Select Case strKeyCD.Substring(1, 1)
						Case "0", "9"
							blnVisivle = False
						Case Else
							blnVisivle = True
					End Select
					DTL_Line_K2.Visible = blnVisivle
					'
					Select Case strKeyCD.Substring(2, 1)
						Case "0", "9"
							blnVisivle = False
						Case Else
							blnVisivle = True
					End Select
					DTL_Line_K3.Visible = blnVisivle

				Case 1
					Line_DTL_T1.Visible = True
					Line_DTL_T1.LineStyle = SectionReportModel.LineStyle.Solid
					Line_DTL_B1.LineStyle = SectionReportModel.LineStyle.Solid
					If strKeyCD.Substring(0, 1) = "9" Then
						Line_DTL_T1.Left = 0
						Line_DTL_B1.Left = 0
						DTL_Line_K1.Visible = False
						DTL_Line_K2.Visible = False
						DTL_Line_K3.Visible = False
					ElseIf strKeyCD.Substring(1, 1) = "9" Then
						Line_DTL_T1.Left = DTL_Line_K1.Left
						Line_DTL_B1.Left = 0
						DTL_Line_K1.Visible = False
						DTL_Line_K2.Visible = False
						DTL_Line_K3.Visible = False
					ElseIf strKeyCD.Substring(2, 1) = "9" Then
						Line_DTL_T1.Left = DTL_Line_K2.Left
						Line_DTL_B1.Left = DTL_Line_K1.Left
						DTL_Line_K1.Visible = True
						DTL_Line_K2.Visible = False
						DTL_Line_K3.Visible = False
					ElseIf strKeyCD.Substring(3, 4) = "9999" Then
						Line_DTL_T1.Left = DTL_Line_K3.Left
						Line_DTL_B1.Left = DTL_Line_K2.Left
						DTL_Line_K1.Visible = True
						DTL_Line_K2.Visible = True
						DTL_Line_K3.Visible = False
					End If
				Case Else
					Line_DTL_T1.Visible = False
					Line_DTL_B1.Visible = False
			End Select

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

#End Region



End Class
