'_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/
'
'	処理概要：
'		Excelの列挙の代替
'		必要に応じて、追加していく。
'
'	編集方法：
'		①：Excel開発者用リファレンスやインターネット等から、必要なExcelの列挙を調査する。
'		②：必要なExcelの列挙を、下記の命名規則に従って記述する。既述先は、名前順になる様にする。
'
'	命名規則：
'		Excelの列挙にある場合
'			xlEnum_ + 列挙名
'			例：
'			Excel.XlFileFormatの場合
'			xlEnum_XlFileFormat
'
'		上記以外
'			xlEnum_+任意名
'
'_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

''' <summary>
''' Excelのカラーインデックス
''' </summary>
''' <remarks>
''' Excel.XlColorIndexの組込定数と
''' Excel.XlColorIndexの組込定数に存在しない56種類のカラーインデックス
''' </remarks>
Public Enum xlEnum_ColorIndex
	Automatic = -4105 '自動設定
	None = -4142 '色なし
	Black = 1 '黒
	White = 2 '白
	Red = 3	'赤
	LightGreen = 4 '明るい緑
	Blue = 5 '青
	Yellow = 6 '黄
	Pink = 7 'ピンク
	Cyan = 8 '水色
	DarkRed = 9	'濃い赤
	Green = 10 '緑
	DarkBlue = 11 '濃い青
	DarkYellow = 12	'濃い黄
	Purple = 13	'紫
	BlueGreen = 14 '青緑
	Gray25 = 15	'灰色25%
	Gray50 = 16	'灰色50%
	Gray = 17 'グレー
	Plum = 18 'プラム
	Ivory = 19 'アイボリー
	ThinCyan = 20 '薄い水色
	DarkPurple = 21	'濃い紫
	Coral = 22 'コーラル
	OceanBlue = 23 'オーシャンブルー
	IceBlue = 24 'アイスブルー
	DarkBlue_2 = 25	'濃い青
	Pink_2 = 26	'ピンク
	Yellow_2 = 27 '黄
	Cyan_2 = 28	'水色
	Purple_2 = 29 '紫
	DarkRed_2 = 30 '濃い赤
	BlueGreen_2 = 31 '青緑
	Blue_2 = 32	'青
	SkyBlue = 33 'スカイブルー
	ThinCyan_2 = 34	'薄い水色
	ThinGreen = 35 '薄い緑
	ThinYellow = 36	'薄い黄
	PaleBlue = 37 'ペールブルー
	Rose = 38 'ローズ
	Lavender = 39 'ラベンダー
	Beige = 40 'ベージュ
	ThinBlue = 41 '薄い青
	Aqua = 42 'アクア
	Lime = 43 'ライム
	Gold = 44 'ゴールド
	ThinOrange = 45	'薄いオレンジ
	Orange = 46	'オレンジ
	BlueGray = 47 'ブルーグレー
	Gray40 = 48	'灰色40%
	DarkBlueGreen = 49 '濃い青緑
	SeaGreen = 50 'シーグリーン
	DarkGreen = 51 '濃い緑
	Olive = 52 'オリーブ
	Brown = 53 '茶
	Plum_2 = 54	'プラム
	Indigo = 55	'インディゴ
	Gray80 = 56	'灰色80%
End Enum

''' <summary>
''' 取得する罫線を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlBordersIndex
	xlDiagonalDown = 5 '範囲内の各セルの左上隅から右下への罫線
	xlDiagonalUp = 6 '範囲内の各セルの左下隅から右上への罫線
	xlEdgeBottom = 9 '範囲内の下側の罫線
	xlEdgeLeft = 7 '範囲内の左端の罫線
	xlEdgeRight = 10 '範囲内の右端の罫線
	xlEdgeTop = 8 '範囲内の上側の罫線
	xlInsideHorizontal = 12	'範囲外の罫線を除く、範囲内のすべてのセルの水平罫線
	xlInsideVertical = 11 '範囲外の罫線を除く、範囲内のすべてのセルの垂直罫線
End Enum

''' <summary>
''' 範囲周辺の罫線の太さを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlBorderWeight
	xlHairline = 1 '細線 (最も細い罫線)
	xlMedium = -4138 '普通
	xlThick = 4	'太線 (最も太い罫線)
	xlThin = 2 '極細 
End Enum

''' <summary>
''' 罫線、フォント、塗りつぶしなどの選択した要素の色を指定します。
''' </summary>
''' <remarks>
''' Excel.XlColorIndexの組込定数のみ
''' </remarks>
Public Enum xlEnum_XlColorIndex
	xlColorIndexAutomatic = -4105 '自動設定
	xlColorIndexNone = -4142 '色なし
End Enum

''' <summary>
''' 移動する方向を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlDirection
	xlDown = -4121 '下へ
	xlToLeft = -4159 '左へ
	xlToRight = -4161 '右へ
	xlUp = -4162 '上へ
End Enum

''' <summary>
''' 検証中に表示されるメッセージ ボックスで使用されるアイコンを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlDVAlertStyle
	xlValidAlertInformation = 3 '情報アイコン
	xlValidAlertStop = 1 '中止アイコン
	xlValidAlertWarning = 2 '警告アイコン
End Enum

''' <summary>
''' 値と共に実行する検証テストの種類を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlDVType
	xlValidateCustom = 7 'データは、任意の式を使用して検証されます。
	xlValidateDate = 4 'データ値。
	xlValidateDecimal = 2 '数値。
	xlValidateInputOnly = 0	'ユーザーが値を変更した場合にのみ検証が行われます。
	xlValidateList = 3 '指定された一覧に値が存在する必要があります。
	xlValidateTextLength = 6 'テキストの長さ。
	xlValidateTime = 5 '時刻値。
	xlValidateWholeNumber = 1 '数値全体。
End Enum

''' <summary>
''' ブックを保存する場合のファイル形式を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlFileFormat
	xlAddIn = 18 'Microsoft Office Excel アドイン
	xlAddIn8 = 18 'Excel 2007 アドイン
	xlCSV = 6 'CSV
	xlCSVMac = 22 'Macintosh CSV
	xlCSVMSDOS = 24	'MSDOS CSV
	xlCSVWindows = 23 'Windows CSV
	xlCurrentPlatformText = -4158 '現在のプラットフォームのテキスト
	xlDBF2 = 7 'DBF2
	xlDBF3 = 8 'DBF3
	xlDBF4 = 11	'DBF4
	xlDIF = 9 'DIF
	xlExcel12 = 50 'Excel 12
	xlExcel2 = 16 'Excel 2
	xlExcel2FarEast = 27 'Excel2 FarEast
	xlExcel3 = 29 'Excel3
	xlExcel4 = 33 'Excel4
	xlExcel4Workbook = 35 'Excel4 ブック
	xlExcel5 = 39 'Excel5
	xlExcel7 = 39 'Excel7
	xlExcel8 = 56 'Excel8
	xlExcel9795 = 43 'Excel9795
	xlHtml = 44	'HTML 形式
	xlIntlAddIn = 26 'International Add-In
	xlIntlMacro = 25 'International Macro
	xlOpenXMLAddIn = 55	'XML アドインを開く
	xlOpenXMLTemplate = 54 'XML テンプレートを開く
	xlOpenXMLTemplateMacroEnabled = 53 'マクロを有効にした XML テンプレートを開く
	xlOpenXMLWorkbook = 51 'XML ブックを開く
	xlOpenXMLWorkbookMacroEnabled = 52 'マクロを有効にした XML ブックを開く
	xlSYLK = 2 'SYLK
	xlTemplate = 17	'テンプレート
	xlTemplate8 = 17 'テンプレート 8
	xlTextMac = 19 'Macintosh テキスト
	xlTextMSDOS = 21 'MSDOS テキスト
	xlTextPrinter = 36 'プリンタ テキスト
	xlTextWindows = 20 'Windows テキスト
	xlUnicodeText = 42 'Unicode テキスト
	xlWebArchive = 45 'Web アーカイブ
	xlWJ2WD1 = 14 'WJ2WD1
	xlWJ3 = 40 'WJ3
	xlWJ3FJ3 = 41 'WJ3FJ3
	xlWK1 = 5 'WK1
	xlWK1ALL = 31 'WK1ALL
	xlWK1FMT = 30 'WK1FMT
	xlWK3 = 15 'WK3
	xlWK3FM3 = 32 'WK3FM3
	xlWK4 = 38 'WK4
	xlWKS = 4 'ワークシート
	xlWorkbookDefault = 51 'ブックの既定
	xlWorkbookNormal = -4143 'ブックの標準
	xlWorks2FarEast = 28 'Works2 FarEast
	xlWQ1 = 34 'WQ1
	xlXMLSpreadsheet = 46 'XML スプレッドシート
End Enum

''' <summary>
''' 数式をセル内の値に対して比較するため、または xlBetween および xlNotBetween の場合 2 つの数式を比較するために使用する演算子を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlFormatConditionOperator
	xlBetween = 1 '間。2 つの数式が指定されている場合にのみ使用できます。
	xlEqual = 3	'等しい
	xlGreater = 5 '次の値より大きい
	xlGreaterEqual = 7 '以上
	xlLess = 6 '次の値より小さい
	xlLessEqual = 8	'以下
	xlNotBetween = 2 '次の値の間以外。2 つの数式が指定されている場合にのみ使用できます。
	xlNotEqual = 4 '等しくない
End Enum

''' <summary>
''' セル値または演算式のどちらを基に条件付き書式を設定するかを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlFormatConditionType
	xlAboveAverageCondition = 12 '平均以上の条件
	xlBlanksCondition = 10 '空白の条件
	xlCellValue = 1	'セルの値
	xlColorScale = 3 'カラー スケール
	xlCompareColumns = 18 '列の比較
	xlDatabar = 4 'データバー
	xlErrorsCondition = 16 'エラー条件
	xlExpression = 2 '演算
	XlIconSet = 6 'アイコン セット
	xlNoBlanksCondition = 13 '空白の条件なし
	xlNoErrorsCondition = 17 'エラー条件なし
	xlTextString = 9 'テキスト文字列
	xlTimePeriod = 11 '期間
	xlTop10 = 5	'上位の 10 の値
	xlUniqueValues = 8 '一意の値
End Enum

''' <summary>
''' オブジェクトの水平方向の配置を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlHAlign
	xlHAlignCenter = -4108 '中央揃え
	xlHAlignCenterAcrossSelection = 7 '選択肢の中央揃え
	xlHAlignDistributed = -4117	'均等割り付け
	xlHAlignFill = 5 'ページ幅に合わせる
	xlHAlignGeneral = 1	'データの種類に従って揃える
	xlHAlignJustify = -4130	'両端揃え
	xlHAlignLeft = -4131 '左揃え
	xlHAlignRight = -4152 '右揃え
End Enum

''' <summary>
''' 日本語入力規則の説明を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlIMEMode
	xlIMEModeAlpha = 8 '半角英数字
	xlIMEModeAlphaFull = 7 '全角英数字
	xlIMEModeDisable = 3 '無効
	xlIMEModeHangul = 10 'ハングル
	xlIMEModeHangulFull = 9	'全角ハングル
	xlIMEModeHiragana = 4 'ひらがな
	xlIMEModeKatakana = 5 'カタカナ
	xlIMEModeKatakanaHalf = 6 '半角カタカナ
	xlIMEModeNoControl = 0 'コントロールなし
	xlIMEModeOff = 2 'オフ (英語モード)
	xlIMEModeOn = 1 'モード オン
End Enum

''' <summary>
''' 輪郭の線の種類を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlLineStyle
	xlContinuous = 1 '実線
	xlDash = -4115 '破線
	xlDashDot = 4 '一点鎖線
	xlDashDotDot = 5 'ニ点鎖線
	xlDot = -4118 '点線
	xlDouble = -4119 '2 本線
	xlLineStyleNone = -4142	'線なし
	xlSlantDashDot = 13	'斜破線
End Enum

''' <summary>
''' ワークシートの改ページ位置を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPageBreak
	xlPageBreakAutomatic = -4105 'Excel が自動的に改ページを追加します。
	xlPageBreakManual = -4135 '改ページは手動で挿入されます。
	xlPageBreakNone = -4142	'ワークシートに改ページは挿入されません。
End Enum

''' <summary>
''' ワークシートを印刷する場合のページの方向を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPageOrientation
	xlLandscape = 2	'横モード
	xlPortrait = 1 '縦モード
End Enum

''' <summary>
''' 用紙のサイズを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPaperSize
	xlPaper10x14 = 16 '10 x 14 インチ
	xlPaper11x17 = 17 '11 x 17 インチ
	xlPaperA3 = 8 'A3 (297 mm x 420 mm)
	xlPaperA4 = 9 'A4 (210 mm x 297 mm)
	xlPaperA4Small = 10	'A4 スモール (210 mm x 297 mm)
	xlPaperA5 = 11 'A5 (148 mm x 210 mm)
	xlPaperB4 = 12 'B4 (250 mm x 354 mm)
	xlPaperB5 = 13 'A5 (148 mm x 210 mm)
	xlPaperCsheet = 24 'C サイズ シート
	xlPaperDsheet = 25 'D サイズ シート
	xlPaperEnvelope10 = 20 '封筒 #10 (4-1/8 x 9-1/2 インチ)
	xlPaperEnvelope11 = 21 '封筒 #11 (4-1/2 x 10-3/8 インチ)
	xlPaperEnvelope12 = 22 '封筒 #12 (4-1/2 x 11 インチ)
	xlPaperEnvelope14 = 23 '封筒 #14 (5 x 11-1/2 インチ)
	xlPaperEnvelope9 = 19 '封筒 #9 (3-7/8 x 8-7/2 インチ)
	xlPaperEnvelopeB4 = 33 '封筒 B4 (250 mm x 353 mm)
	xlPaperEnvelopeB5 = 34 '封筒 B5 (176 mm x 250 mm)
	xlPaperEnvelopeB6 = 35 '封筒 B6 (176 mm x 125 mm)
	xlPaperEnvelopeC3 = 29 '封筒 C3 (324 mm x 458 mm)
	xlPaperEnvelopeC4 = 30 '封筒 C4 (229 mm x 324 mm)
	xlPaperEnvelopeC5 = 28 '封筒 C5 (162 mm x 229 mm)
	xlPaperEnvelopeC6 = 31 '封筒 C6 (114 mm x 162 mm)
	xlPaperEnvelopeC65 = 32	'封筒 C65 (114 mm x 229 mm)
	xlPaperEnvelopeDL = 27 '封筒 DL (110 mm x 220 mm)
	xlPaperEnvelopeItaly = 36 '封筒 (110 mm x 230 mm)
	xlPaperEnvelopeMonarch = 37	'封筒 Monarch (3-7/8 x 7-1/2 インチ)
	xlPaperEnvelopePersonal = 38 '封筒 (3-5/8 x 6-1/2 インチ)
	xlPaperEsheet = 26 'E サイズ シート
	xlPaperExecutive = 7 'エグゼクティブ (7-1/2 x 10-1/2 インチ)
	xlPaperFanfoldLegalGerman = 41 'ドイツ リーガル複写紙 (8-1/2 x 13 インチ)
	xlPaperFanfoldStdGerman = 40 'ドイツ リーガル複写紙 (8-1/2 x 13 インチ)
	xlPaperFanfoldUS = 39 '米国標準複写紙 (14-7/8 x 11 インチ)
	xlPaperFolio = 14 'Folio (8-1/2 x 13 インチ)
	xlPaperLedger = 4 'Ledger (17 x 11 インチ)
	xlPaperLegal = 5 'リーガル (8-1/2 x 14 インチ)
	xlPaperLetter = 1 'レター (8-1/2 x 11 インチ)
	xlPaperLetterSmall = 2 'レター (小) (8-1/2 x 11 インチ)
	xlPaperNote = 18 'ノート (8-1/2 x 11 インチ)
	xlPaperQuarto = 15 '4 つ折版 (215 mm x 275 mm)
	xlPaperStatement = 6 'ステートメント (5-1/2 x 8-1/2 インチ)
	xlPaperTabloid = 3 'タブロイド (11 x 17 インチ)
	xlPaperUser = 256 'ユーザー定義
End Enum

''' <summary>
''' ワークシートの対象セルで数値データが計算される方法を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPasteSpecialOperation
	xlPasteSpecialOperationAdd = 2 'コピーしたデータは、対象セルの値に追加されます。
	xlPasteSpecialOperationDivide = 5 'コピーしたデータは、対象セルの値によって分割されます。
	xlPasteSpecialOperationMultiply = 4	'コピーしたデータには、対象セルの値が掛けられます。
	xlPasteSpecialOperationNone = -4142	'貼り付け操作で計算は行われません。
	xlPasteSpecialOperationSubtract = 3	'コピーしたデータは、対象セルの値が引かれます。
End Enum

''' <summary>
''' 貼り付ける部分を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPasteType
	xlPasteAll = -4104 'すべてを貼り付けます。
	xlPasteAllExceptBorders = 7	'輪郭以外のすべてを貼り付けます。
	xlPasteAllUsingSourceTheme = 13	'ソースのテーマを使用してすべてを貼り付けます。
	xlPasteColumnWidths = 8	'コピーした列の幅を貼り付けます。
	xlPasteComments = -4144	'コメントを貼り付けます。
	xlPasteFormats = -4122 'コピーしたソースの形式を貼り付けます。
	xlPasteFormulas = -4123	'数式を貼り付けます。
	xlPasteFormulasAndNumberFormats = 11 '数式と数値の書式を貼り付けます。
	xlPasteValidation = 6 '入力規則を貼り付けます。
	xlPasteValues = -4163 '値を貼り付けます。
	xlPasteValuesAndNumberFormats = 12 '値と数値の書式を貼り付けます。
End Enum

''' <summary>
''' グラフまたは内部オブジェクトの内部パターンを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlPattern
	xlPatternAutomatic = -4105 'Excel がパターンを制御します。
	xlPatternChecker = 9 'チェッカーボード
	xlPatternCrissCross = 16 '十字線
	xlPatternDown = -4121 '左上から右下までの濃い対角線
	xlPatternGray16 = 17 '16% 灰色
	xlPatternGray25 = -4124	'25% 灰色
	xlPatternGray50 = -4125	'50% 灰色
	xlPatternGray75 = -4126	'75% 灰色
	xlPatternGray8 = 18	'8% 灰色
	xlPatternGrid = 15 'グリッド
	xlPatternHorizontal = -4128	'濃い横線
	xlPatternLightDown = 13	'左上から右下までの明るい対角線
	xlPatternLightHorizontal = 11 '明るい横線
	xlPatternLightUp = 14 '左下から右上までの明るい対角線
	xlPatternLightVertical = 12	'明るい縦線
	xlPatternNone = -4142 'パターンなし
	xlPatternSemiGray75 = 10 '75% 濃いモアレ
	xlPatternSolid = 1 '純色
	xlPatternUp = -4162	'左下から右上までの濃い対角線
	xlPatternVertical = -4166 '濃い縦線
End Enum

''' <summary>
''' オブジェクトの垂直方向の配置を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlVAlign
	xlVAlignBottom = -4107 '下揃え
	xlVAlignCenter = -4108 '中央揃え
	xlVAlignDistributed = -4117	'均等割り付け
	xlVAlignJustify = -4130	'両端揃え
	xlVAlignTop = -4160	'上揃え
End Enum

''' <summary>
''' ウィンドウの状態を指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlWindowState
	xlMaximized = -4137	'最大化
	xlMinimized = -4140	'最小化
	xlNormal = -4143 '標準
End Enum

''' <summary>
''' ウィンドウを表示するビューを指定します。
''' </summary>
''' <remarks></remarks>
Public Enum xlEnum_XlWindowView
	xlNormalView = 1 '標準
	xlPageBreakPreview = 2 '改ページ プレビュー
	xlPageLayoutView = 3 'ページ レイアウト ビュー
End Enum
