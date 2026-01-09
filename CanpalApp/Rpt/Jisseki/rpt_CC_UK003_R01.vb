'****************************************************************************************************
'*
'* Summary         : 商品売上日報
'*
'* Create Date     : 2016/09/06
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
''' 商品売上日報
''' </summary>
''' <remarks></remarks>
Public Class rpt_CC_UK003_R01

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
			With Me.TXT_SURYO
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_SALES_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_ORIGINAL_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_ARARI
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub


	Private Sub GF_HIN_KBN_BeforePrint(sender As Object, e As EventArgs) Handles GF_HIN_KBN.BeforePrint
		'
		Dim decVal1 As Decimal = 0
		Dim decVal2 As Decimal = 0
		Dim decVal3 As Decimal = 0
		'
		Try
			'
			With Me.TXT_GF_HIN_KBN_SURYO
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_HIN_KBN_SALES_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_HIN_KBN_ORIGINAL_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_HIN_KBN_ARARI
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			decVal1 = Val(Me.TXT_GF_HIN_KBN_ARARI.Value)
			decVal2 = Val(Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Value)
			decVal3 = 0
			'
			If decVal2 <> 0 Then
				decVal3 = System.Math.Floor((Me.TXT_GF_HIN_KBN_ARARI.Value * 10000.0) / Me.TXT_GF_HIN_KBN_SALES_AMOUNT.Value)
				decVal3 = decVal3 / 100.0
			End If
			Me.TXT_GF_HIN_KBN_ARARIRITU.Value = decVal3

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

	Private Sub GF_SALES_DAY_BeforePrint(sender As Object, e As EventArgs) Handles GF_SALES_DAY.BeforePrint
		'
		Dim decVal1 As Decimal = 0
		Dim decVal2 As Decimal = 0
		Dim decVal3 As Decimal = 0
		'
		Try
			'
			With Me.TXT_GF_SALES_DAY_SURYO
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_SALES_DAY_SALES_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_SALES_DAY_ORIGINAL_AMOUNT
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			With Me.TXT_GF_SALES_DAY_ARARI
				If Val(.Value) < 0 Then
					.ForeColor = Drawing.Color.Red
				Else
					.ForeColor = Drawing.Color.Black
				End If
			End With
			'
			decVal1 = Val(Me.TXT_GF_SALES_DAY_ARARI.Value)
			decVal2 = Val(Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Value)
			decVal3 = 0
			'
			If decVal2 <> 0 Then
				decVal3 = System.Math.Floor((Me.TXT_GF_SALES_DAY_ARARI.Value * 10000.0) / Me.TXT_GF_SALES_DAY_SALES_AMOUNT.Value)
				decVal3 = decVal3 / 100.0
			End If
			Me.TXT_GF_SALES_DAY_ARARIRITU.Value = decVal3

		Catch ex As Exception
			Utl_COM.FNC_ERR_RTN(ex)
		End Try
	End Sub

#End Region

Private Sub GF_HIN_KBN_Format(sender As Object, e As EventArgs) Handles GF_HIN_KBN.Format

End Sub
End Class
