
'****************************************************************************************************
'*
'* represents      : Common Const Variable
'*
'* create date     : 
'* author          : 
'*
'* last update     :
'* updater         :
'* updated contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports System.Drawing

''' <summary>
''' 共通定数
''' </summary>
''' <remarks></remarks>
Public Class CNS_COM

    ''' <summary>
    ''' バージョン情報
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared D_VER As String = "Ver. 2025/06/25"
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks>
    ''' ログインメニュータイトル
    ''' </remarks>
    Public Shared P_PRG_TITLE As String = "新基幹システム"
    ''' <summary>
    ''' 処理モードメッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_MOD_ADD_MSG As String = "追加処理中"
    Public Shared P_MOD_UPD_MSG As String = "修正処理中"
    Public Shared P_MOD_DEL_MSG As String = "削除処理中"
    Public Shared P_MOD_INQ_MSG As String = "参照処理中"
    Public Shared P_MOD_MNU_MSG As String = "処理を選択して下さい。"

    ''' <summary>
    ''' 処理メッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_MSG_ADD_EXC As String = "データの新規登録を行います。"
    Public Shared P_MSG_UPD_EXC As String = "データの修正登録を行います。"
    Public Shared P_MSG_DEL_EXC As String = "データの削除処理を行います。"
    Public Shared P_MSG_INQ_EXC As String = "データの参照処理を行います。"
    Public Shared P_MSG_FND_EXC As String = "データの一覧処理を行います。※一覧画面からのレコード選択が可能です。"
    Public Shared P_MSG_RCD_REG As String = "表示レコードを登録します。"
    Public Shared P_MSG_RCD_DEL As String = "表示レコードを削除します。"
    Public Shared P_MSG_FST_DISP As String = "先頭データを表示します。"
    Public Shared P_MSG_PRV_DISP As String = "前のレコードを表示します。"
    Public Shared P_MSG_NXT_DISP As String = "次のレコードを表示します。"
    Public Shared P_MSG_LST_DISP As String = "最終レコードを表示します。"
    Public Shared P_MSG_MNU_RTN As String = "画面を閉じてメニューへ戻ります。"
    Public Shared P_MSG_EXC_TBC As String = "処理を中止します。"
    Public Shared C_MSG_SCR_CAL As String = "画面呼出中"

    ''' <summary>
    ''' パラーメータ保存場所
    ''' </summary>
    ''' <remarks>参照設定に System.configuration 追加</remarks>
    Public Shared P_LOCAL As String = System.AppDomain.CurrentDomain.BaseDirectory & "\PARAMETER\"
    'Public Shared P_LOCAL As String = System.Configuration.ConfigurationManager.AppSettings("PARAMETER")

    ''' <summary>
    ''' パラメータ保存ファイルの拡張子
    ''' </summary>
    ''' 
    ''' <remarks></remarks>
    Public Shared P_PRM_EXT As String = ".PRM"

    ''' <summary>
    ''' 格納ﾃﾞｲﾚｸﾄﾘ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_DIR_LST As String = "_▼Parameter\List"
    Public Shared C_DIR_FND As String = "_▼Parameter\Find"
    Public Shared C_DIR_RPT As String = "_▼Parameter\Report"
    Public Shared C_DIR_INP As String = "_▼Parameter\Input"
    Public Shared C_DIR_CSV As String = "_▼Work\Csv"
    Public Shared C_DIR_PDF As String = "_▼Work\Pdf"
    Public Shared C_DIR_XLS As String = "_▼Work\Excel"
    Public Shared C_DIR_FNB As String = "_▼Work\FNB"
    Public Shared C_DIR_IMG As String = "_▼Work\Img"

    ''' <summary>
    ''' 拡張子
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_FIL_PRM_EXN As String = ".ini" 'ﾊﾟﾗﾒｰﾀﾌｧｲﾙ
    Public Shared C_FIL_CSV_EXN As String = ".csv" 'CSVﾀﾞﾝﾛｰﾄﾞﾌｧｲﾙ
    Public Shared C_FIL_PDF_EXN As String = ".pdf" 'PDFﾀﾞﾝﾛｰﾄﾞﾌｧｲﾙ
    Public Shared C_FIL_FNB_EXN As String = ".txt" 'FBﾌｧｲﾙ
    Public Shared C_FIL_XLS_EXN As String = ".xls" 'EXCEL(97)ﾀﾞﾝﾛｰﾄﾞﾌｧｲﾙ
    Public Shared C_FIL_XLSX_EXN As String = ".xlsx" 'EXCEL(2003)ﾀﾞﾝﾛｰﾄﾞﾌｧｲﾙ

    ''' <summary>
    ''' 処理モードメッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_MOD_ADD_MSG As String = "新  規"
    Public Shared C_MOD_UPD_MSG As String = "修  正"
    Public Shared C_MOD_DEL_MSG As String = "削  除"
    Public Shared C_MOD_FND_MSG As String = "検  索"
    Public Shared C_MOD_RPT_MSG As String = "出  力"
    Public Shared C_MOD_MNU_MSG As String = "処理を選択して下さい"
    Public Shared C_MOD_BAC_MSG As String = "更  新"
    Public Shared C_MOD_INQ_MSG As String = "参照"
    '2016/08/11追加 赤電
    Public Shared C_MOD_UPD_RED_MSG As String = "赤　伝"


    ''' <summary>
    ''' 処理モード配色
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_MOD_ADD_CLR As Color = Color.Blue 'Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(192, Byte))
    Public Shared C_MOD_UPD_CLR As Color = Color.Yellow 'Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(192, Byte))
    Public Shared C_MOD_DEL_CLR As Color = Color.Red '  Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    Public Shared C_MOD_FND_CLR As Color = Color.Green 'Color.FromArgb(CType(156, Byte), CType(168, Byte), CType(210, Byte))

    Public Shared C_MOD_ADD_TXT_CLR As Color = Color.White 'Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(192, Byte))
    Public Shared C_MOD_UPD_TXT_CLR As Color = Color.Red   'Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(192, Byte))
    Public Shared C_MOD_DEL_TXT_CLR As Color = Color.White    '  Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    Public Shared C_MOD_FND_TXT_CLR As Color = Color.White  'Color.FromArgb(CType(156, Byte), CType(168, Byte), CType(210, Byte))

    Public Shared C_MOD_TXT_CLR As Color = SystemColors.WindowText
    Public Shared C_MOD_RPT_CLR As Color = Color.White
    Public Shared C_MOD_MNU_CLR As Color = Color.White
    Public Shared C_MOD_BAC_CLR As Color = Color.White
    Public Shared C_MOD_INQ_CLR As Color = Color.FromArgb(CType(230, Byte), CType(213, Byte), CType(215, Byte))
    Public Shared C_MOD_RPT_TXT_CLR As Color = Color.Black
    Public Shared C_MOD_MNU_TXT_CLR As Color = Color.Black
    Public Shared C_MOD_BAC_TXT_CLR As Color = Color.Black
    Public Shared C_MOD_INQ_TXT_CLR As Color = Color.Black

    ''' <summary>
    ''' メッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_MSG_SRC_WIT As String = "暫くお待ち下さい。"
    Public Shared C_MSG_SRC_RST As String = "結果件数："
    'Public Shared C_MSG_ADD_APT As String = "登録してよろしいですか？"
    Public Shared C_MSG_ADD_APT As String = "この内容で登録しますか？"
    Public Shared C_MSG_DEL_APT As String = "本当に削除してよろしいですか?"
    Public Shared C_MSG_BAC_APT As String = "本当に更新してよろしいですか?"
    Public Shared C_MSG_UNL_APT As String = "本当に解除してよろしいですか?"
    Public Shared C_MSG_PRT_APT As String = "印刷してよろしいですか?"
    Public Shared C_MSG_SAV_PDF As String = "保存してよろしいですか?"
    Public Shared C_MSG_NOT_LST As String = "この項目は参照出来ません。"
    Public Shared C_MSG_MST_INP As String = "入力してください。"
    Public Shared C_MSG_ERR_TTL As String = "入力値を見直してください。"
    Public Shared C_MSG_SRC_NOT As String = "該当情報がありませんでした。"
    Public Shared C_MSG_SRC_NUT As String = "以下に検索結果を表示します。"
    Public Shared C_MSG_NOT_OUT_DAT As String = "出力対象データがありませんでした。"
    Public Shared C_MSG_CMD_CPT As String = "正常に終了しました。"
    Public Shared C_MSG_END_OUT As String = "正常に出力されました。"
    Public Shared C_MSG_OUT_DAT As String = "出力データ抽出中..."
    Public Shared C_MSG_FND_DAT As String = "検索データ抽出中..."
    Public Shared C_MSG_OUT_RPT As String = "印刷準備中..."
    Public Shared C_MSG_OUT_PRV As String = "プレビュー準備中..."
    Public Shared C_MSG_OUT_EXC As String = "印刷中..."
    Public Shared C_MSG_KEY_DEF As String = "呼出キーと更新キーが異なります！" 'ｷｰ値ｱﾝﾏｯﾁ

    'Excelファイル用
    ''' <summary>
    ''' エクセルファイル作成中メッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_MSG_OUT_XLS As String = "EXCELファイル作成中" '
    ''' <summary>
    ''' エクセルファイル読込中メッセージ
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_MSG_IMP_XLS As String = "EXCELファイル読込中" '


    ''' <summary>
    ''' 処理ボタン
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_BTN_MSG_REG As String = "F9 登録"
    Public Shared C_BTN_MSG_EXC As String = "F9 実行"
    Public Shared C_BTN_MSG_RPT As String = "F9 出力"
    Public Shared C_BTN_MSG_STOCK As String = "F10 在庫照会"
    Public Shared C_BTN_MSG_RTN As String = "F12 戻る"
    Public Shared C_BTN_MSG_MUE As String = "F12 メニュー"
    'Public Shared C_BTN_MSG_REG As String = "F9 登録"
    'Public Shared C_BTN_MSG_EXC As String = "F9 実行"
    'Public Shared C_BTN_MSG_RPT As String = "F9 出力"
    'Public Shared C_BTN_MSG_RTN As String = "F12 戻る"
    'Public Shared C_BTN_MSG_MUE As String = "F12 メニュー"

    ''' <summary>
    ''' エラー発生時マーク表示幅
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_ERR_WID As Integer = 20

    ''' <summary>
    ''' 検索表示デフォルト件数
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_FND_CNT As Integer = 50

    ''' <summary>
    ''' 検索画面ファイル出力件数値
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_OUTPUT_COUNT As Integer = 9999999

    ''' <summary>
    ''' 更新情報配色(背景)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_BAK_ACT_CLR As Color = SystemColors.Info
    Public Shared C_BAK_DEL_CLR As Color = Color.Red

    ''' <summary>
    ''' 更新情報配色(フォント)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_FNT_ACT_CLR As Color = Color.Black
    Public Shared C_FNT_DEL_CLR As Color = Color.White


    ''' <summary>
    ''' 検索結果配色
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_LST_NOT_CLR As Color = Color.Red
    Public Shared C_LST_GET_CLR As Color = Color.RoyalBlue
    Public Shared C_LST_NTL_CLR As Color = Color.Black

End Class
