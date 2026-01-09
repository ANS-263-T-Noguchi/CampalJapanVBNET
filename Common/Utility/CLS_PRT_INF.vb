'****************************************************************************************************
'*
'* Summary         : プリンター情報定義
'*
'* Create Date     : 2016/08/29
'* Author          : ANS235
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
Public Class CLS_PRT_INF



#Region "Member Variable"
	Private mPrinterName As String
	Private mPaperSourceKind As System.Drawing.Printing.PaperSourceKind
	Private mPaperSourceName As String
	Private mPaperKind As System.Drawing.Printing.PaperKind
	Private mPaperName As String
	Private mLandscape As Boolean
	Private mTopMargin As Decimal
	Private mBottomMargin As Decimal
	Private mLeftMargin As Decimal
	Private mRightMargin As Decimal
#End Region



#Region "Property"
	''' <summary>
	''' プリンタ名
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property PrinterName() As String
		Get
			Return Me.mPrinterName
		End Get
		Set(ByVal Value As String)
			Me.mPrinterName = Value
		End Set
	End Property

	''' <summary>
	''' 給紙方法
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property PaperSourceKind() As System.Drawing.Printing.PaperSourceKind
		Get
			Return Me.mPaperSourceKind
		End Get
		Set(ByVal Value As System.Drawing.Printing.PaperSourceKind)
			Me.mPaperSourceKind = Value
		End Set
	End Property

	''' <summary>
	''' 給紙方法名
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property PaperSourceName() As String
		Get
			Return Me.mPaperSourceName
		End Get
		Set(ByVal Value As String)
			Me.mPaperSourceName = Value
		End Set
	End Property

	''' <summary>
	''' 用紙サイズ
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property Paperkind() As System.Drawing.Printing.PaperKind
		Get
			Return Me.mPaperKind
		End Get
		Set(ByVal Value As System.Drawing.Printing.PaperKind)
			Me.mPaperKind = Value
		End Set
	End Property

	''' <summary>
	''' 用紙種類
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property PaperName() As String
		Get
			Return Me.mPaperName
		End Get
		Set(ByVal Value As String)
			Me.mPaperName = Value
		End Set
	End Property

	''' <summary>
	''' 用紙向き
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property Landscape() As Boolean
		Get
			Return Me.mLandscape
		End Get
		Set(ByVal Value As Boolean)
			Me.mLandscape = Value
		End Set
	End Property

	''' <summary>
	''' 余白上
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property TopMargin() As Decimal
		Get
			Return Me.mTopMargin
		End Get
		Set(ByVal Value As Decimal)
			Me.mTopMargin = Value
		End Set
	End Property

	''' <summary>
	''' 余白下
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property BottomMargin() As Decimal
		Get
			Return Me.mBottomMargin
		End Get
		Set(ByVal Value As Decimal)
			Me.mBottomMargin = Value
		End Set
	End Property

	''' <summary>
	''' 余白左
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property LeftMargin() As Decimal
		Get
			Return Me.mLeftMargin
		End Get
		Set(ByVal Value As Decimal)
			Me.mLeftMargin = Value
		End Set
	End Property

	''' <summary>
	''' 余白右
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property RightMargin() As Decimal
		Get
			Return Me.mRightMargin
		End Get
		Set(ByVal Value As Decimal)
			Me.mRightMargin = Value
		End Set
	End Property
#End Region


#Region "Constructor"

	''' <summary>
	''' コンストラクタ
	''' </summary>
	''' <remarks></remarks>
	Public Sub New()
		'
		Try
			'デフォルトプリンター情報設定
			Call DefaultPrinterPageSet()
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

#End Region


	''' <summary>
	''' デフォルトプリンター情報設定
	''' </summary>
	''' <remarks></remarks>
	Public Sub DefaultPrinterPageSet()
		'
		Dim objPrinter As New System.Drawing.Printing.PrinterSettings
		'
		Try
			If System.Drawing.Printing.PrinterSettings.InstalledPrinters.Count <= 0 Then
				Exit Try
			End If

			'プリンタ
			Me.PrinterName = objPrinter.DefaultPageSettings.PrinterSettings.PrinterName
			'給紙方法
			Me.mPaperSourcekind = objPrinter.DefaultPageSettings.PaperSource.Kind
			'給紙方法名
			Me.mPaperSourceName = objPrinter.DefaultPageSettings.PaperSource.SourceName
			'用紙サイズ
			Me.Paperkind = objPrinter.DefaultPageSettings.PaperSize.Kind
			'用紙種類
			Me.PaperName = objPrinter.DefaultPageSettings.PaperSize.PaperName
			'用紙向き
			Me.Landscape = objPrinter.DefaultPageSettings.Landscape
			'余白上
			Me.TopMargin = objPrinter.DefaultPageSettings.Margins.Top / 100.0
			'余白下
			Me.BottomMargin = objPrinter.DefaultPageSettings.Margins.Bottom / 100.0
			'余白左
			Me.LeftMargin = objPrinter.DefaultPageSettings.Margins.Left / 100.0
			'余白右
			Me.RightMargin = objPrinter.DefaultPageSettings.Margins.Right / 100.0
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
			objPrinter = Nothing
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

End Class

