'****************************************************************************************************
'*
'* Summary         : プリンター関連処理
'*
'* Create Date     : 2016/09/01
'* Author          : ANS235
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports GrapeCity.ActiveReports
Imports System.Drawing.Printing
Imports System.IO

''' <summary>
''' 出力処理
''' </summary>
''' <remarks></remarks>
Public Class UTL_PRT



	''' <summary>
	''' プリンターのチェック
	''' </summary>
	''' <param name="P1">プリンター名</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function CheckPrinter(ByVal P1 As String) As Boolean
		'
		Dim blnReturn As Boolean = False
		Dim objPrinter As New System.Drawing.Printing.PrinterSettings
		'
		Try
			blnReturn = False

			If System.Drawing.Printing.PrinterSettings.InstalledPrinters.Count <= 0 Then
				Exit Try
			End If
			objPrinter.PrinterName = P1
			blnReturn = objPrinter.IsValid

		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)

		Finally
			objPrinter = Nothing
		End Try
		Return blnReturn
	End Function



	' ''' <summary>
	' ''' プリンターの設定ダイアログを表示する
	' ''' </summary>
	' ''' <param name="rClsRepInfo">レポート印刷設定情報</param>
	' ''' <returns></returns>
	' ''' <remarks></remarks>
	'Public Shared Function DisplayPrinter _
	'( _
	'    ByRef rClsRepInfo As Common.CLS_PRT_INF _
	') As Boolean

	'    Dim blnReturn As Boolean = False
	'    Dim objDialog As New System.Windows.Forms.PageSetupDialog
	'    Dim objResult As System.Windows.Forms.DialogResult
	'    Dim PaperSize As System.Drawing.Printing.PaperSize
	'    Dim PaperSource As System.Drawing.Printing.PaperSource
	'    Dim intCnt As Integer
	'    Dim decOffset As Decimal
	'    Dim blnRetry As Boolean = False
	'    Dim strPrnNameDefault As String = ""

	'    Try
	'        'ページ設定ダイアログ (最初は通常使用するプリンタを表示する)
	'        objDialog.PrinterSettings = New System.Drawing.Printing.PrinterSettings
	'        objDialog.PageSettings = New System.Drawing.Printing.PageSettings
	'        objDialog.AllowMargins = True
	'        objDialog.AllowOrientation = True
	'        objDialog.AllowPaper = True
	'        objDialog.AllowPrinter = True
	'        objDialog.Document = New PrintDocument
	'        strPrnNameDefault = objDialog.Document.PrinterSettings.PrinterName

	'        If rClsRepInfo Is Nothing Then
	'            rClsRepInfo = New Common.CLS_PRT_INF
	'        End If


	'        Dim objPrinterDialog As New System.Windows.Forms.PrintDialog
	'        objPrinterDialog.AllowCurrentPage = False
	'        objPrinterDialog.AllowPrintToFile = False
	'        objPrinterDialog.AllowSelection = False
	'        objPrinterDialog.AllowSomePages = False
	'        objPrinterDialog.PrinterSettings = New System.Drawing.Printing.PrinterSettings
	'        objPrinterDialog.PrinterSettings.PrinterName = rClsRepInfo.PrinterName
	'        objPrinterDialog.PrinterSettings.DefaultPageSettings

	'        objPrinterDialog.UseEXDialog = True
	'        objPrinterDialog.ShowDialog()
	'        Exit Try

	'        'プリンターのチェックが正常の時
	'        If UTL_PRT.CheckPrinter(rClsRepInfo.PrinterName) = True Then
	'            '
	'            Call UTL_PRT.SetDefaultPrinter(rClsRepInfo.PrinterName)
	'            'プリンター
	'            objDialog.PrinterSettings.PrinterName = rClsRepInfo.PrinterName
	'            objDialog.PageSettings.PrinterSettings.PrinterName = rClsRepInfo.PrinterName


	'            objDialog.Document.PrinterSettings.PrinterName = rClsRepInfo.PrinterName
	'            objDialog.Document.DefaultPageSettings.PrinterSettings.PrinterName = rClsRepInfo.PrinterName
	'        End If

	'        '給紙方法
	'        Select Case rClsRepInfo.PaperSourceKind
	'            Case PaperSourceKind.Custom
	'            '/  カスタムの時
	'                With objDialog.PageSettings.PrinterSettings
	'                    For intCnt = .PaperSources.Count - 1 To 0 Step -1
	'                        PaperSource = .PaperSources(intCnt)
	'                        If PaperSource.SourceName = rClsRepInfo.PaperSourceName Then
	'                            'objDialog.PrinterSettings.DefaultPageSettings.PaperSource = PaperSource
	'                            objDialog.PageSettings.PaperSource = PaperSource
	'                            'objDialog.Document.DefaultPageSettings.PaperSource = PaperSource
	'                            Exit For
	'                        End If
	'                    Next
	'                End With

	'            Case Else
	'            '/  上記以外
	'                With objDialog.PageSettings.PrinterSettings
	'                'With objDialog.PrinterSettings
	'                    For intCnt = 0 To .PaperSources.Count - 1
	'                        PaperSource = .PaperSources(intCnt)
	'                        If PaperSource.Kind = rClsRepInfo.PaperSourceKind Then
	'                            'objDialog.PrinterSettings.DefaultPageSettings.PaperSource = PaperSource
	'                            objDialog.PageSettings.PaperSource = PaperSource
	'                            'objDialog.Document.DefaultPageSettings.PaperSource = PaperSource
	'                            Exit For
	'                        End If
	'                    Next
	'                End With


	'        End Select


	'        ''用紙サイズ（設定できない時は、デフォルトとなる。）
	'        '        With objDialog.PageSettings.PrinterSettings
	'        '        'With objDialog.PrinterSettings
	'        '            For intCnt = 0 To .PaperSizes.Count - 1
	'        '                PaperSize = .PaperSizes(intCnt)
	'        '                Debug.Print(PaperSize.RawKind & ":" & PaperSize.Kind & ":" & PaperSize.PaperName)
	'        '            Next
	'        '        End With

	'        Select Case rClsRepInfo.Paperkind
	'            Case System.Drawing.Printing.PaperKind.Custom
	'            '/  カスタムの時
	'                With objDialog.PageSettings.PrinterSettings
	'                'With objDialog.PrinterSettings
	'                    'For intCnt = .PaperSizes.Count - 1 To 0 Step -1
	'                    For intCnt = 0 To .PaperSizes.Count - 1
	'                        PaperSize = .PaperSizes(intCnt)
	'                        If PaperSize.PaperName = rClsRepInfo.PaperName Then
	'                            'objDialog.PrinterSettings.DefaultPageSettings.PaperSize = PaperSize
	'                            objDialog.PageSettings.PaperSize = PaperSize
	'                            'objDialog.PageSettings.PaperSize = New System.Drawing.Printing.PaperSize(PaperSize.PaperName, PaperSize.Height, PaperSize.Width)
	'                            'objDialog.PageSettings.PaperSize.RawKind = 2
	'                            'objDialog.Document.DefaultPageSettings.PaperSize = PaperSize
	'                            Exit For
	'                        End If
	'                    Next
	'                End With

	'            Case Else
	'            '/  上記以外
	'                With objDialog.PageSettings.PrinterSettings
	'                'With objDialog.PrinterSettings
	'                    For intCnt = 0 To .PaperSizes.Count - 1
	'                        PaperSize = .PaperSizes(intCnt)
	'                        If PaperSize.Kind = rClsRepInfo.Paperkind Then
	'                            'objDialog.PrinterSettings.DefaultPageSettings.PaperSize = PaperSize
	'                            objDialog.PageSettings.PaperSize = PaperSize
	'                            'objDialog.Document.DefaultPageSettings.PaperSize = PaperSize
	'                            Exit For
	'                        End If
	'                    Next
	'                End With

	'        End Select

	'        '用紙向き
	'        objDialog.PageSettings.Landscape = rClsRepInfo.Landscape

	'        decOffset = 2.54 * 100
	'        'decOffset = 100
	'        '余白上
	'        objDialog.PageSettings.Margins.Top = rClsRepInfo.TopMargin * decOffset
	'        '余白下
	'        objDialog.PageSettings.Margins.Bottom = rClsRepInfo.BottomMargin * decOffset
	'        '余白左
	'        objDialog.PageSettings.Margins.Left = rClsRepInfo.LeftMargin * decOffset
	'        '余白右
	'        objDialog.PageSettings.Margins.Right = rClsRepInfo.RightMargin * decOffset

	'        'ダイアログの表示
	'        objResult = objDialog.ShowDialog

	'        'ダイアログの結果がキャンセルの時
	'        If objResult = System.Windows.Forms.DialogResult.Cancel Then
	'            Exit Try
	'        End If

	'        ''
	'        'If rClsRepInfo.PrinterName <> objDialog.PrinterSettings.PrinterName _
	'        'OrElse rClsRepInfo.PaperSourceKind <> objDialog.PageSettings.PaperSource.Kind _
	'        'OrElse rClsRepInfo.PaperSourceName <> objDialog.PageSettings.PaperSource.SourceName _
	'        'If objDialog.PageSettings.PaperSize.RawKind = 0 _
	'        'Then
	'        '    blnRetry = True
	'        'End If

	'        'プリンター
	'        rClsRepInfo.PrinterName = objDialog.PrinterSettings.PrinterName
	'        'rClsRepInfo.PrinterName = objDialog.PageSettings.PrinterSettings.PrinterName
	'        '給紙方法
	'        rClsRepInfo.PaperSourceKind = objDialog.PageSettings.PaperSource.Kind
	'        '給紙方法名
	'        rClsRepInfo.PaperSourceName = ""
	'        If rClsRepInfo.PaperSourceKind = PaperSourceKind.Custom Then
	'            rClsRepInfo.PaperSourceName = objDialog.PageSettings.PaperSource.SourceName
	'        End If
	'        '用紙サイズ
	'        rClsRepInfo.Paperkind = objDialog.PageSettings.PaperSize.Kind
	'        'rClsRepInfo.Paperkind = objDialog.PrinterSettings.DefaultPageSettings.PaperSize.Kind
	'        '用紙種類
	'        If rClsRepInfo.Paperkind = System.Drawing.Printing.PaperKind.Custom Then
	'            '用紙サイズがカスタムの時
	'            rClsRepInfo.PaperName = objDialog.PageSettings.PaperSize.PaperName
	'            'rClsRepInfo.PaperName = objDialog.PrinterSettings.DefaultPageSettings.PaperSize.PaperName
	'        Else
	'            '用紙サイズがカスタム以外の時
	'            rClsRepInfo.PaperName = ""
	'        End If
	'        '用紙向き
	'        rClsRepInfo.Landscape = objDialog.PageSettings.Landscape
	'        '余白上
	'        rClsRepInfo.TopMargin = System.Convert.ToDecimal(objDialog.PageSettings.Margins.Top) / 100.0
	'        '余白下
	'        rClsRepInfo.BottomMargin = System.Convert.ToDecimal(objDialog.PageSettings.Margins.Bottom) / 100.0
	'        '余白左
	'        rClsRepInfo.LeftMargin = System.Convert.ToDecimal(objDialog.PageSettings.Margins.Left) / 100.0
	'        '余白右
	'        rClsRepInfo.RightMargin = System.Convert.ToDecimal(objDialog.PageSettings.Margins.Right) / 100.0

	'        'Debug.WriteLine(rClsRepInfo.PrinterName)
	'        'Debug.WriteLine(rClsRepInfo.Paperkind.ToString())
	'        'Debug.WriteLine(rClsRepInfo.PaperName)
	'        'Debug.WriteLine(IIf(rClsRepInfo.Landscape, "横", "縦"))
	'        'Debug.WriteLine(rClsRepInfo.TopMargin.ToString())
	'        'Debug.WriteLine(rClsRepInfo.BottomMargin.ToString())
	'        'Debug.WriteLine(rClsRepInfo.LeftMargin.ToString())
	'        'Debug.WriteLine(rClsRepInfo.RightMargin.ToString())

	'        ''
	'        'If blnRetry Then
	'        '    blnReturn = UTL_PRT.DisplayPrinter(rClsRepInfo)
	'        '    Exit Try
	'        'End If

	'        '
	'        blnReturn = True
	'    Catch ex As Exception
	'        Call UTL_COM.FNC_ERR_RTN(ex)

	'    Finally
	'        If Not (objDialog Is Nothing) Then
	'            objDialog.Dispose()
	'        End If
	'        objDialog = Nothing
	'        '
	'        objResult = Nothing
	'        '
	'        Try
	'            Call UTL_PRT.SetDefaultPrinter(strPrnNameDefault)
	'        Catch ex As Exception
	'        End Try
	'    End Try

	'    Return blnReturn
	'End Function


	 ''' <summary>
	 ''' プリンターの設定ダイアログを表示する
	 ''' </summary>
	 ''' <param name="rClsRepInfo">レポート印刷設定情報</param>
	 ''' <returns></returns>
	 ''' <remarks></remarks>
	Public Shared Function DisplayPrinter _
	( _
		ByRef rClsRepInfo As Common.CLS_PRT_INF _
	) As Boolean

		Dim blnReturn As Boolean = False
		'Dim objDialog As New System.Windows.Forms.PageSetupDialog
		Dim objDialog As New System.Windows.Forms.PrintDialog
		Dim objResult As System.Windows.Forms.DialogResult
		Dim PaperSize As System.Drawing.Printing.PaperSize
		Dim PaperSource As System.Drawing.Printing.PaperSource
		Dim intCnt As Integer
		Dim decOffset As Decimal = 0
		Dim blnRetry As Boolean = False
		Dim strPrnNameDefault As String = ""
		Dim objPrinterSettings As System.Drawing.Printing.PrinterSettings
		Dim objPageSettings As System.Drawing.Printing.PageSettings

		Try
			''ページ設定ダイアログ 
			'objDialog.PrinterSettings = New System.Drawing.Printing.PrinterSettings
			'objDialog.PageSettings = New System.Drawing.Printing.PageSettings
			'objDialog.AllowMargins = True
			'objDialog.AllowOrientation = True
			'objDialog.AllowPaper = True
			'objDialog.AllowPrinter = True
			'objDialog.Document = New PrintDocument
			'strPrnNameDefault = objDialog.Document.PrinterSettings.PrinterName
			'objPrinterSettings = objDialog.Document.PrinterSettings
			'objPageSettings = objDialog.Document.DefaultPageSettings

			'印刷設定ダイアログ (最初は通常使用するプリンタを表示する)
			objDialog.AllowCurrentPage = False
			objDialog.AllowPrintToFile = False
			objDialog.AllowSelection = False
			objDialog.AllowSomePages = False
			objDialog.PrintToFile = False
			objDialog.ShowHelp = False
			objDialog.UseEXDialog = False
			objDialog.PrinterSettings = New System.Drawing.Printing.PrinterSettings
			objDialog.Document = New PrintDocument
			strPrnNameDefault = objDialog.Document.PrinterSettings.PrinterName
			'
			objPrinterSettings = objDialog.Document.PrinterSettings
			objPageSettings = objDialog.Document.DefaultPageSettings




			If rClsRepInfo Is Nothing Then
				rClsRepInfo = New Common.CLS_PRT_INF
			End If


			objPrinterSettings.PrinterName = rClsRepInfo.PrinterName

			'プリンターのチェックが正常の時
			If UTL_PRT.CheckPrinter(rClsRepInfo.PrinterName) = True Then
				'
				'Call UTL_PRT.SetDefaultPrinter(rClsRepInfo.PrinterName)
				'プリンター
				objPrinterSettings.PrinterName = rClsRepInfo.PrinterName
			End If

			'給紙方法
			Select Case rClsRepInfo.PaperSourceKind
				Case PaperSourceKind.Custom
				'/  カスタムの時
					With objDialog.PrinterSettings
						For intCnt = .PaperSources.Count - 1 To 0 Step -1
							PaperSource = .PaperSources(intCnt)
							If PaperSource.SourceName = rClsRepInfo.PaperSourceName Then
								objPageSettings.PaperSource = PaperSource
								Exit For
							End If
						Next
					End With

				Case Else
				'/  上記以外
					With objDialog.PrinterSettings
						For intCnt = 0 To .PaperSources.Count - 1
							PaperSource = .PaperSources(intCnt)
							If PaperSource.Kind = rClsRepInfo.PaperSourceKind Then
								objPageSettings.PaperSource = PaperSource
								Exit For
							End If
						Next
					End With
			End Select

			Select Case rClsRepInfo.Paperkind
				Case System.Drawing.Printing.PaperKind.Custom
				'/  カスタムの時
					With objDialog.PrinterSettings
						For intCnt = .PaperSizes.Count - 1 To 0 Step -1
							PaperSize = .PaperSizes(intCnt)
							If PaperSize.PaperName = rClsRepInfo.PaperName Then
								objPageSettings.PaperSize = PaperSize
								Exit For
							End If
						Next
					End With

				Case Else
				'/  上記以外
					With objDialog.PrinterSettings
						For intCnt = 0 To .PaperSizes.Count - 1
							PaperSize = .PaperSizes(intCnt)
							If PaperSize.Kind = rClsRepInfo.Paperkind Then
								objPageSettings.PaperSize = PaperSize
								Exit For
							End If
						Next
					End With

			End Select

			'用紙向き
			objPageSettings.Landscape = rClsRepInfo.Landscape

			'decOffset = 2.54 * 100
			''decOffset = 100
			''余白上
			'objPageSettings.Margins.Top = rClsRepInfo.TopMargin * decOffset
			''余白下
			'objPageSettings.Margins.Bottom = rClsRepInfo.BottomMargin * decOffset
			''余白左
			'objPageSettings.Margins.Left = rClsRepInfo.LeftMargin * decOffset
			''余白右
			'objPageSettings.Margins.Right = rClsRepInfo.RightMargin * decOffset

			'ダイアログの表示
			objResult = objDialog.ShowDialog

			'ダイアログの結果がキャンセルの時
			If objResult = System.Windows.Forms.DialogResult.Cancel Then
				Exit Try
			End If

			''
			'If rClsRepInfo.PrinterName <> objDialog.PrinterSettings.PrinterName _
			'OrElse rClsRepInfo.PaperSourceKind <> objDialog.PageSettings.PaperSource.Kind _
			'OrElse rClsRepInfo.PaperSourceName <> objDialog.PageSettings.PaperSource.SourceName _
			'If objDialog.PageSettings.PaperSize.RawKind = 0 _
			'Then
			'    blnRetry = True
			'End If


			objPrinterSettings = objDialog.Document.PrinterSettings
			objPageSettings = objDialog.Document.DefaultPageSettings

			'プリンター
			rClsRepInfo.PrinterName = objPrinterSettings.PrinterName

			'給紙方法
			rClsRepInfo.PaperSourceKind = objPageSettings.PaperSource.Kind
			'給紙方法名
			rClsRepInfo.PaperSourceName = ""
			If rClsRepInfo.PaperSourceKind = PaperSourceKind.Custom Then
				rClsRepInfo.PaperSourceName = objPageSettings.PaperSource.SourceName
			End If
			'用紙サイズ
			rClsRepInfo.Paperkind = objPrinterSettings.DefaultPageSettings.PaperSize.Kind
			'用紙種類
			If rClsRepInfo.Paperkind = System.Drawing.Printing.PaperKind.Custom Then
				'用紙サイズがカスタムの時
				rClsRepInfo.PaperName = objPageSettings.PaperSize.PaperName
			Else
				'用紙サイズがカスタム以外の時
				rClsRepInfo.PaperName = ""
			End If
			'用紙向き
			rClsRepInfo.Landscape = objPageSettings.Landscape
			''余白上
			'rClsRepInfo.TopMargin = System.Convert.ToDecimal(objPageSettings.Margins.Top) / 100.0
			''余白下
			'rClsRepInfo.BottomMargin = System.Convert.ToDecimal(objPageSettings.Margins.Bottom) / 100.0
			''余白左
			'rClsRepInfo.LeftMargin = System.Convert.ToDecimal(objPageSettings.Margins.Left) / 100.0
			''余白右
			'rClsRepInfo.RightMargin = System.Convert.ToDecimal(objPageSettings.Margins.Right) / 100.0

			Debug.WriteLine(rClsRepInfo.PrinterName)
			Debug.WriteLine(rClsRepInfo.PaperSourceKind.ToString())
			Debug.WriteLine(rClsRepInfo.PaperSourceName)
			Debug.WriteLine(rClsRepInfo.Paperkind.ToString())
			Debug.WriteLine(rClsRepInfo.PaperName)
			Debug.WriteLine(IIf(rClsRepInfo.Landscape, "横", "縦"))
			Debug.WriteLine(rClsRepInfo.TopMargin.ToString())
			Debug.WriteLine(rClsRepInfo.BottomMargin.ToString())
			Debug.WriteLine(rClsRepInfo.LeftMargin.ToString())
			Debug.WriteLine(rClsRepInfo.RightMargin.ToString())

			''
			'If blnRetry Then
			'    blnReturn = UTL_PRT.DisplayPrinter(rClsRepInfo)
			'    Exit Try
			'End If

			'
			blnReturn = True
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)

		Finally
			If Not (objDialog Is Nothing) Then
				objDialog.Dispose()
			End If
			objDialog = Nothing
			'
			objResult = Nothing
			'
			Try
				Call UTL_PRT.SetDefaultPrinter(strPrnNameDefault)
			Catch ex As Exception
			End Try
		End Try

		Return blnReturn
	End Function



	''' <summary>
	''' レポートの設定処理
	''' </summary>
	''' <param name="rReport">ActiveReport</param>
	''' <param name="rClsRepInfo">プリンター設定情報クラス</param>
	''' <returns>Boolean True:成功,False:失敗
	''' </returns>
	''' <remarks></remarks>
	Public Shared Function SetReport _
	( _
		ByVal rReport As GrapeCity.ActiveReports.SectionReport _
		, ByRef rClsRepInfo As Common.CLS_PRT_INF _
	) As Boolean
		Dim blnReturn As Boolean = False

		Try
			'プリンター
			rReport.Document.Printer.PrinterName = rClsRepInfo.PrinterName

			'給紙方法
			rReport.PageSettings.DefaultPaperSource = False
			rReport.PageSettings.PaperSource = rClsRepInfo.PaperSourceKind
			'給紙方法名
			If rClsRepInfo.PaperSourceName <> "" Then
				rReport.PageSettings.PaperSourceName = rClsRepInfo.PaperSourceName
			Else
				rReport.PageSettings.PaperSourceName = ""
			End If
			'用紙サイズ 
			'rReport.Document.Printer.PaperKind = rClsRepInfo.Paperkind
			rReport.PageSettings.PaperKind = rClsRepInfo.Paperkind
			'用紙種類
			If rClsRepInfo.PaperName <> "" Then
				rReport.PageSettings.PaperName = rClsRepInfo.PaperName
			Else
				rReport.PageSettings.PaperName = ""
			End If
			'用紙向き
			rReport.Document.Printer.Landscape = rClsRepInfo.Landscape

			'余白上
			rReport.PageSettings.Margins.Top = rClsRepInfo.TopMargin
			'余白下
			rReport.PageSettings.Margins.Bottom = rClsRepInfo.BottomMargin
			'余白左
			rReport.PageSettings.Margins.Left = rClsRepInfo.LeftMargin
			'余白右
			rReport.PageSettings.Margins.Right = rClsRepInfo.RightMargin
			'
			blnReturn = True
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)

		End Try

		Return blnReturn
	End Function

	''' <summary>
	''' レポートプリンター情報への設定
	''' </summary>
	''' <param name="rClsRepInfo"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function SetReportPrinterInfo( _
		ByRef rClsRepInfo As Common.CLS_PRT_INF _
	) As Boolean
		'
		Dim blnReturn As Boolean = False
		Dim objPrinter As New System.Drawing.Printing.PrinterSettings
		'
		Try
			'プリンタ
			rClsRepInfo.PrinterName = objPrinter.DefaultPageSettings.PrinterSettings.PrinterName
			'給紙方法
			rClsRepInfo.PaperSourceKind = objPrinter.DefaultPageSettings.PaperSource.Kind
			'給紙方法名
			rClsRepInfo.PaperSourceName = objPrinter.DefaultPageSettings.PaperSource.SourceName
			'用紙サイズ
			rClsRepInfo.Paperkind = objPrinter.DefaultPageSettings.PaperSize.Kind
			'用紙種類
			rClsRepInfo.PaperName = objPrinter.DefaultPageSettings.PaperSize.PaperName
			'用紙向き
			rClsRepInfo.Landscape = objPrinter.DefaultPageSettings.Landscape
			'余白上
			rClsRepInfo.TopMargin = objPrinter.DefaultPageSettings.Margins.Top / 100.0
			'余白下
			rClsRepInfo.BottomMargin = objPrinter.DefaultPageSettings.Margins.Bottom / 100.0
			'余白左
			rClsRepInfo.LeftMargin = objPrinter.DefaultPageSettings.Margins.Left / 100.0
			'余白右
			rClsRepInfo.RightMargin = objPrinter.DefaultPageSettings.Margins.Right / 100.0
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
			objPrinter = Nothing
		End Try

		Return blnReturn
	End Function


	''' <summary>
	''' レポートプリンター情報への設定
	''' </summary>
	''' <param name="rClsRepInfo"></param>
	''' <param name="rReport"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function SetReportPrinterInfo( _
		ByRef rClsRepInfo As Common.CLS_PRT_INF _
		, ByVal rReport As GrapeCity.ActiveReports.SectionReport _
	) As Boolean
		'
		Dim blnReturn As Boolean = False
		'
		Try
			'
			If rClsRepInfo Is Nothing Then
				rClsRepInfo = New Common.CLS_PRT_INF
			End If
			'
			If rReport Is Nothing Then
				Exit Try
			End If
			'
			'給紙方法
			rClsRepInfo.PaperSourceKind = rReport.PageSettings.PaperSource
			'給紙方法名
			rClsRepInfo.PaperName = ""
			If rReport.PageSettings.PaperSourceName <> "" Then
				rClsRepInfo.PaperName = rReport.PageSettings.PaperSourceName
			End If
			'用紙サイズ 
			'rClsRepInfo.Paperkind = rReport.Document.Printer.PaperKind
			rClsRepInfo.Paperkind = rReport.PageSettings.PaperKind
			'用紙種類
			rClsRepInfo.PaperName = ""
			If rReport.PageSettings.PaperName <> "" Then
				rClsRepInfo.PaperName = rReport.PageSettings.PaperName
			End If
			'用紙向き
			Select Case rReport.PageSettings.Orientation
				Case Document.Section.PageOrientation.Landscape
					rClsRepInfo.Landscape = True
				Case Document.Section.PageOrientation.Portrait
					rClsRepInfo.Landscape = False
				Case Else
					rClsRepInfo.Landscape = rReport.Document.Printer.Landscape
			End Select
			'余白上
			rClsRepInfo.TopMargin = rReport.PageSettings.Margins.Top
			'余白下
			rClsRepInfo.BottomMargin = rReport.PageSettings.Margins.Bottom
			'余白左
			rClsRepInfo.LeftMargin = rReport.PageSettings.Margins.Left
			'余白右
			rClsRepInfo.RightMargin = rReport.PageSettings.Margins.Right
			'
			blnReturn = True
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
		End Try

		Return blnReturn
	End Function



	''' <summary>
	''' レポートプリンター情報の保存
	''' </summary>
	''' <param name="rClsRepInfo">レポートプリンター情報</param>
	''' <param name="vstrFileName">ファイル名(拡張除く)</param>
	''' <returns>Boolean True:成功,False	:失敗</returns>
	''' <remarks></remarks>
	Public Shared Function SavePrintParameter( _
		ByRef rClsRepInfo As Common.CLS_PRT_INF _
		, ByVal vstrFileName As String _
	) As Boolean
		'
		Dim blnReturn As Boolean = False
		Dim strFullPathFileName As String
		'
		Try
			'strFullPathFileName = CNS_COM.P_LOCAL & "\PRINTER\" & System.IO.Path.GetFileNameWithoutExtension(vstrFileName) & ".xml"
			strFullPathFileName = System.Windows.Forms.Application.StartupPath & "\PRT\PRTSET_" & System.IO.Path.GetFileNameWithoutExtension(vstrFileName) & ".xml"
			If Not System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(strFullPathFileName)) Then
				System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(strFullPathFileName))
			End If
			If System.IO.File.Exists(strFullPathFileName) Then
				System.IO.File.Delete(strFullPathFileName)
			End If
			Dim writer As New System.IO.StreamWriter(strFullPathFileName)
			Dim xmlSerial As New System.Xml.Serialization.XmlSerializer(rClsRepInfo.GetType())
			xmlSerial.Serialize(writer, rClsRepInfo)
			writer.Close()
			'
			blnReturn = True
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
		End Try
		'
		Return blnReturn
	End Function

	''' <summary>
	''' レポートプリンター情報の読込
	''' </summary>
	''' <param name="rClsRepInfo">レポートプリンター情報</param>
	''' <param name="vstrFileName">ファイル名(拡張除く)</param>
	''' <returns>Boolean True:成功,False	:失敗</returns>
	''' <remarks></remarks>
	Public Shared Function LoadPrintParameter( _
		ByRef rClsRepInfo As Common.CLS_PRT_INF _
		, ByVal vstrFileName As String _
	) As Boolean
		'
		Dim blnReturn As Boolean = False
		Dim strFullPathFileName As String
		'
		Try
			'strFullPathFileName = CNS_COM.P_LOCAL & "\PRINTER\" & System.IO.Path.GetFileNameWithoutExtension(vstrFileName) & ".xml"
			strFullPathFileName = System.Windows.Forms.Application.StartupPath & "\PRT\PRTSET_" & System.IO.Path.GetFileNameWithoutExtension(vstrFileName) & ".xml"
			If Not System.IO.File.Exists(strFullPathFileName) Then
				Exit Try
			End If
			Dim reader As New System.IO.StreamReader(strFullPathFileName)
			Dim xmlSerial As New System.Xml.Serialization.XmlSerializer(rClsRepInfo.GetType())
			rClsRepInfo = CType(xmlSerial.Deserialize(reader), Common.CLS_PRT_INF)
			reader.Close()
			'
			blnReturn = True
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
		End Try
		'
		Return blnReturn
	End Function


	''' <summary>
	''' 「通常使うプリンタ」に設定する
	''' </summary>
	''' <param name="vprinterName">プリンタ名</param>
	''' <returns>True:成功,False	:失敗</returns>
	''' <remarks></remarks>
	Public Shared Function SetDefaultPrinter(ByVal vprinterName As String) As Boolean
		'
		Dim blnReturn As Boolean = False
		Dim wshNetworkType As Type = Type.GetTypeFromProgID("WScript.Network")
		Dim wshNetwork As Object = Activator.CreateInstance(wshNetworkType)

		'
		Try
			'
			If vprinterName = "" Then
				Exit Try
			End If

			'SetDefaultPrinterメソッドを呼び出す
			wshNetworkType.InvokeMember( _
				"SetDefaultPrinter" _
				, System.Reflection.BindingFlags.InvokeMethod _
				, Nothing _
				, wshNetwork _
				, New Object() {vprinterName} _
			)
			'
			blnReturn = True
		Catch ex As Exception
			Call UTL_COM.FNC_ERR_RTN(ex)
		Finally
		End Try
		'
		Return blnReturn
	End Function
End Class
