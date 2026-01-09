'****************************************************************************************************
'*
'* Summary         : 棚卸データ取込
'*
'* Create Date     : 2016/07/25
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
Imports Common
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.Bars
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
Imports GrapeCity.Win.MultiRow.InputMan

''' <summary>
''' 棚卸データ取込
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_TN001_U01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "インターフェース"
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE

    Public Property ADD_FLG As Boolean Implements Common.intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements Common.intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements Common.intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements Common.intKenKbn.USE_FLG

#End Region


#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_INVENTORY_DAY
        TXT_STOCK_BACD
        TXT_INVENTORY_DAY_FR
        TXT_INVENTORY_DAY_TO
        '
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    'Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' エラーID Excel識別用
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_ErrorIDExcel As Integer = 5001

    ''' <summary>
    ''' Excel エラーメッセージヘッド
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_ExcelErrorMessageHead As String = "Excel："

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_TN001_U01"

    ''' <summary>
    ''' SQL
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SQL As String = ""

    ''' <summary>
    ''' データテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TBL As New DataTable()

    ''' <summary>
    ''' モード
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MOD As String = ""

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY As String() = Nothing

    ''' <summary>
    ''' 0:初回画面起動時 1:それ以外
    ''' </summary>
    ''' <remarks></remarks>
    Private S_FLG As Integer = 0

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.07.25"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?

    ''' <summary>
    ''' 項目リスト参照インデックス
    ''' </summary>
    ''' <remarks>
    ''' ※画面の項目名と合わせる。
    ''' </remarks>
    Public Enum ENM_RCV_LST_IDX As Integer

        ''' <summary>
        ''' 無し(固定)
        ''' </summary>
        ''' <remarks></remarks>
        None

        ''' <summary>
        ''' 在庫場所
        ''' </summary>
        ''' <remarks></remarks>
        TXT_STOCK_BACD

    End Enum

    ''' <summary>
    ''' 画面入力値検査パターン
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum ENM_SCR_CHK_PTN As Integer
        対象検索
        実行
    End Enum

    ''' <summary>
    ''' SQL Server エラー項目名
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' </remarks>
    Public Enum ENM_SqlErrorItemName As Integer
        id = 0
        message = 1
        row_NO = 2
        col_NO = 3
        row_IDX = 4
        Excel_ITEM_NAME = 5
    End Enum



#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        Try
            '待機画面を表示
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
            Utl_COM.P_FRM_WIT.show()
            InitializeComponent()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = PRG_TITLE + Space(5) + D_PRG_VER + "(" + PRG_ID + ")"

            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If
            '----------------------------------------------

            Call FNC_PRG_INT()
            Call Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            BTN_Excel_Book.Focus()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        Try
            Call FNC_PRG_END()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
        Dim D_CTL As System.Windows.Forms.Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
            '
            'キーチェンジイベント
            D_CTL = Me.ActiveControl
            '
            Select Case e.Key
                Case GrapeCity.Win.Bars.ButtonKeys.F1
                    Call FNC_F01()
                Case GrapeCity.Win.Bars.ButtonKeys.F2
                    Call FNC_F02()
                Case GrapeCity.Win.Bars.ButtonKeys.F3
                    Call FNC_F03()
                Case GrapeCity.Win.Bars.ButtonKeys.F4
                    Call FNC_F04()
                Case GrapeCity.Win.Bars.ButtonKeys.F5
                    Call FNC_F05()
                Case GrapeCity.Win.Bars.ButtonKeys.F9
                    Call FNC_F09()
                Case GrapeCity.Win.Bars.ButtonKeys.F10
                    Call FNC_F10()
                Case GrapeCity.Win.Bars.ButtonKeys.F11
                    Call FNC_F11()
                Case GrapeCity.Win.Bars.ButtonKeys.F12
                    Call FNC_F12()
                Case Else
                    GoTo EXIT_SUB
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Select Case sender.name

                Case TXT_STOCK_BACD.Name
                    Call SUB_REF_STOCK_BACD()
                Case Else
                    GoTo EXIT_SUB

            End Select

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        'ボタン
        Dim D_Button As Button = CType(sender, Button)

        Try
            Select Case D_Button.Name
                Case Me.BTN_Excel_Book.Name
                    'Excel Book

                    'ファイル選択
                    Call Me.FNC_SELECT_FILE()
            End Select

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_SUB:
        Exit Sub

    End Sub

    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Me.Refresh()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (individual)"

    Private Sub Frm_LocationChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.LocationChanged
        Try
            If Not IsNothing(Me.ActiveControl) Then
                Utl_COM.P_FRM_LCN = Me.Location()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub STT_MSG_PanelClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles STT_MSG.PanelClick
        Try
            If STT_MSG.Panels(0).Equals(e.StatusBarPanel) Then
                Call Utl_Err.FNC_SHW_ERR(Me)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 参照キーのコントロール:MultiRow以外
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TXT_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        '
        Try
            Call SUB_BTN_CTL()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 数値が変更されたら
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Number_TextChanging(ByVal sender As Object, ByVal e As GrapeCity.Win.Editors.TextChangingEventArgs)
        Try
            If e.Result = "" Then
                sender.Clear()
                sender.Value = Nothing
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
#End Region

#Region "FunctionKey Code"

    Protected Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal keyData As System.Windows.Forms.Keys) As Boolean
        Const WM_KEYDOWN As Integer = &H100
        Const WM_SYSKEYDOWN As Integer = &H104
        If ((msg.Msg = WM_KEYDOWN) OrElse (msg.Msg = WM_SYSKEYDOWN)) Then
            Select Case keyData
                'F10 が Window 標準の機能を捉えるので強制置換
                Case System.Windows.Forms.Keys.F10
                    Call FNC_F10()
                    Return True
            End Select
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_BTN_CTL()
        Try
            '    '対象コントロール(SUB_DSP_LST参照)
            '    Select Case ActiveControl.Name
            '        Case Me.TXT_OPENO開始.Name, TXT_OPENO終了.Name, TXT_管理NO開始.Name, TXT_管理NO終了.Name
            '            FNC_KEY.KeySets(0).Item(3).Enabled = True
            '            '
            '        Case Else
            '            FNC_KEY.KeySets(0).Item(3).Enabled = False
            '    End Select
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F01()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
    End Sub

    ''' <summary>
    ''' F2 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F02()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F3 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F03()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F4 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F04()
        Try
            Call SUB_DSP_LST()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F5 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F05()
        Try
            '対象検索処理
            Call Me.FNC_SEARCH_TARGET()

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F6 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F06()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F7 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F07()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F8 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F08()
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F9 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F09()
        Try
            '実行処理
            Call Me.FNC_CMD_EXC()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F10 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F10()
        Try

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F11 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F11()
        Try

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F12 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F12()
        Try
            '終了
            Me.Close()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Processing Code"

    ''' <summary>
    ''' プログラム初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_INT()
        Dim D_DATE As Date
        Try

            '--------------------------------------------------------
            ' 初期値を設定
            ' 処理日
            '--------------------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            '
            Call SUB_KEY_CLR()
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            ImeMode = System.Windows.Forms.ImeMode.Off
            '
            Call FNC_SET_MOD("P")
            Call Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()


            '--------------------------------------------------------
            '　CC_S101:コントロールCD  =   901(売掛年月) の
            '　コントロール値の年月の月末日を初期表示
            '--------------------------------------------------------
            D_DATE = CDate(Format(CDate(Me.D_PC_S101.棚卸処理年月), "yyyy/MM/") & "01")
            Me.TXT_INVENTORY_DAY_FR.Value = D_DATE

            '--------------------------------------------------------
            '　CC_S101:コントロールCD  =   901(売掛年月) の
            '　コントロール値の年月の月末日を初期表示
            '--------------------------------------------------------
            '売掛年月の月末日を計算
            D_DATE = CDate(Format(Me.D_PC_S101.売掛処理年月, "yyyy/MM/") & "01").AddMonths(1).AddDays(-1)
            Me.TXT_INVENTORY_DAY_TO.Value = D_DATE

            '-------------------------------------------
            ' 棚卸準備ファイル 参照
            '-------------------------------------------
            Call Me.FNC_REF_CS_F502()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)

        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' イベントの削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        RemoveHandler TXT_STOCK_BACD.Leave, AddressOf TXT_Key_Leave
        RemoveHandler Me.BTN_Excel_Book.Click, AddressOf Me.BTN_Click
        '
    End Sub

    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        SUB_RMV_EVT()

        AddHandler TXT_STOCK_BACD.Leave, AddressOf TXT_Key_Leave
        AddHandler Me.BTN_Excel_Book.Click, AddressOf Me.BTN_Click
        '
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            Call SUB_RMV_EVT()
            '
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            '
            '-------------------------------------------
            ' パラメータ前回値読込
            '-------------------------------------------
            'Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, D_PRG_VER)
            '-------------------------------------------
            ' 初期値セット
            '-------------------------------------------
            'MRS初期化
            Call SUB_MRS_INT()


            '-------------------------------------------
            ' コントロールマスタ参照
            '-------------------------------------------
            '棚卸エクセル空白行
            Me.D_PC_S101.棚卸エクセル空白行 = UTL_MST.FNC_REF_S001_006.ToString

            '棚卸処理年月
            Me.D_PC_S101.棚卸処理年月 = UTL_MST.FNC_REF_S001_903.ToString

            '売掛処理年月
            Me.D_PC_S101.売掛処理年月 = UTL_MST.FNC_REF_S001_901()


            ''-------------------------------------------
            '' 棚卸準備ファイル 参照
            ''-------------------------------------------
            'Call Me.FNC_REF_CS_F502()

            '-------------------------------------------
            ' KEYセット
            '-------------------------------------------
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub



    '*********************************************************************************************************
    '*
    '*  処理概要：画面初期化(MultiRow)
    '*
    '*  引数　　：なし
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 画面初期化(MultiRow)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT()
        Try
            '
            Call SUB_MRS_INT(SHT_明細)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*	処理概要：明細初期設定
    '*
    '*	引数	：1.マルチローシート
    '*
    '*	戻り値	：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 明細初期設定
    ''' </summary>
    ''' <param name="P1">マルチローシート</param>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT(ByVal P1 As GrapeCity.Win.MultiRow.GcMultiRow)

        'テンプレート
        'Dim D_Template As GrapeCity.Win.MultiRow.Template

        Try

            '明細初期化

            'シートのクリア
            Call SUB_SHT_CLR(P1)

            P1.RowCount = 0

            ''テンプレート個別設定
            'P1.SuspendLayout()
            'D_Template = P1.Template
            'With D_Template

            'End With
            'P1.Template = D_Template

            ''RowCount>0かつ、選択されているセルが存在する場合は現在のセルのクリア
            'If P1.RowCount <> 0 AndAlso Not IsNothing(P1.CurrentCell) Then P1.CurrentCell.Value = ""

            ''P1.ResumeLayout()


        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        Exit Sub

    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：テーブルクリア
    '*
    '*  引数　　：1.SHT名
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' MultiRow クリア
    ''' </summary>
    ''' <param name="P1">SHT名</param>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_CLR(P1 As GrapeCity.Win.MultiRow.GcMultiRow)
        With P1
            For D_ROW_IDX As Integer = 0 To .RowCount - 1
                For D_CEL_IDX As Integer = 0 To .Template.Row.Cells.Count - 1
                    If Not TypeOf .Template.Row.Cells(D_CEL_IDX) Is HeaderCell Then
                        .SetValue(D_ROW_IDX, D_CEL_IDX, Nothing)
                    End If
                Next
            Next
        End With
    End Sub



    ''' <summary>
    ''' 処理モードセット
    ''' </summary>
    ''' <param name="P1">モード</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_MOD(ByVal P1 As String)
        Try
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("R")

            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '----------------------------------------------

            '
            'フォーカス位置の初期化
            If P1 = "P" Then
                'TXT_INVENTORY_DAY_FR.Focus()
                BTN_Excel_Book.Focus()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' プログラム終了
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_END()
        Try
            Call Utl_Err.FNC_ERR_INT()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' 画面入力値検査
    '    ''' </summary>
    '    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_SCR_CHK() As Boolean
    '        Dim D_RTN As Boolean = True
    '        Dim D_CTL As System.Windows.Forms.Control = Nothing
    '        'Dim D_STS As Boolean = False
    '        '
    '        Try
    '            D_CTL = Me.ActiveControl
    '            Me.FNC_KEY.Focus()
    '            D_CTL.Focus()
    '            '------------------------------------------------------------------
    '            ' エラー初期化
    '            '------------------------------------------------------------------
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            Call Utl_Err.FNC_ERR_INT()
    '            '
    '            '------------------------------------------------------------------
    '            ' KEY空欄チェック
    '            '------------------------------------------------------------------
    '            If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_DAY_FR.Value, Nothing)) Then
    '                Call Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_DAY_FR, LBL_INVENTORY_DAY, CNS_COM.C_MSG_MST_INP)
    '                D_RTN = False
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_SCR_CHK = D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' データの取得
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Function FNC_GET_DAT() As DataTable
    '        Dim D_RTN_TBL As DataSet = Nothing
    '        FNC_GET_DAT = Nothing
    '        Try
    '            '------------------------------------------------------------------
    '            ' SQL指定
    '            '------------------------------------------------------------------
    '            D_SQL = "SPC_CS_SK001_RPT1 " & _
    '                    Utl_COM.FNC_UPD_USR & "," & _
    '                    "'" & D_PRG_ID & "',"
    '            '
    '            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_INVENTORY_DAY)
    '            '
    '            '------------------------------------------------------------------
    '            ' データテーブル取得
    '            '------------------------------------------------------------------
    '            D_RTN_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
    '            If D_RTN_TBL.Tables.Count > 0 Then
    '                FNC_GET_DAT = D_RTN_TBL.Tables(0)
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FUNCTION:
    '    End Function

    ''' <summary>
    ''' 項目参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DSP_LST()
        Dim D_FRM As Form = Nothing
        '
        Try
            STT_MSG.Panels(1).Text = ""
            Select Case ActiveControl.Name
                Case TXT_STOCK_BACD.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD, D_SQL, False, Me.Name)
                    '
                Case Else
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                    GoTo EXIT_SUB
            End Select
            '
            If Not IsNothing(D_FRM) Then
                'Me.Hide()
                D_FRM.ShowDialog(Me)
                D_FRM.Dispose()
                D_FRM = Nothing
                'Me.Show()
                Me.Refresh()
                Me.Activate()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 検索結果受取
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">DataRow</param>
    ''' <remarks></remarks>
    Public Sub FNC_RCV_LST(ByVal P1 As Integer, ByVal P2 As DataRow)
        Dim I As Integer = 0
        '
        Try
            If IsNothing(P2) Then
                GoTo EXIT_SUB
            End If


            Select Case P1
                Case D_RCV_LST_IDX.TXT_STOCK_BACD
                    TXT_STOCK_BACD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_STOCK_BACD()
                Case Else
                    GoTo EXIT_SUB
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' 実行
    '    ''' </summary>
    '    ''' <param name="P1">出力先 1:RPT 2:PDF 3:CSV</param>
    '    ''' <returns>True:成功 / False:失敗</returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_CMD_EXE(ByVal P1 As Integer) As Boolean
    '        Dim D_RTN As Boolean = False
    '        Dim D_MSG_RTN As DialogResult = DialogResult.No
    '        '
    '        Try
    '            ''エラーチェック
    '            'If Not FNC_SCR_CHK() Then
    '            '    STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
    '            '    Call Utl_Err.FNC_SHW_ERR(Me)
    '            '    GoTo EXIT_SUB
    '            'End If
    '            ''
    '            'Dim D_JNL As UTL_RPT = Nothing
    '            'Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
    '            ''
    '            ''確認
    '            'Select Case P1
    '            '    Case 1
    '            '        D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_PRT_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
    '            '    Case 2, 3
    '            '        D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_SAV_PDF, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
    '            'End Select
    '            ''
    '            'If D_MSG_RTN.Equals(DialogResult.No) Then
    '            '    GoTo EXIT_SUB
    '            'End If
    '            ''
    '            '出力時のボタン制御
    '            FNC_KEY.Enabled = False
    '            'カーソル待機状態
    '            Cursor.Current = Cursors.WaitCursor
    '            ''
    '            'Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
    '            'Call Utl_COM.P_FRM_WIT.show()
    '            ''
    '            'D_RPT_TBL = FNC_GET_DAT()
    '            ''
    '            'If D_RPT_TBL.Rows.Count > 0 Then
    '            '    D_RPT = New rpt_CS_SK001_R01()
    '            '    CType(D_RPT, rpt_CS_SK001_R01).P_MAX_CNT = D_RPT_TBL.Rows.Count
    '            '    '
    '            '    Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
    '            '    If D_PRT <> "" Then
    '            '        D_RPT.Document.Printer.PrinterName = D_PRT
    '            '    End If
    '            '    '
    '            '    Select Case P1
    '            '        Case 1
    '            '            Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text & " プレビュー")
    '            '            'Case 2
    '            '            '    Call UTL_RPT.FNC_SAV_PDF(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text)
    '            '            'Case 3
    '            '            '    Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text)
    '            '    End Select
    '            '    '
    '            '    D_RTN = True
    '            '    '
    '            'Else
    '            '    Call Utl_COM.P_FRM_WIT.Hide()
    '            '    MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            'End If
    '            '
    '        Catch ex As Exception
    '            D_RTN = False
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        Finally
    '            '出力時のボタン制御とカーソルをデフォルトに
    '            Me.Cursor = Cursors.Default
    '            Me.FNC_KEY.Enabled = True
    '            '
    '            Call Utl_COM.P_FRM_WIT.Hide()
    '        End Try
    '        '
    'EXIT_SUB:
    '        Return D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' レポート出力
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_CMD_RPT()
    '        Call FNC_CMD_EXE(1)
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' PDF保存
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SAV_PDF()
    '        Call FNC_CMD_EXE(2)
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' CSV保存
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SAV_CSV()
    '        Call FNC_CMD_EXE(3)
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


#End Region


#Region "KEYチェック"

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <param name="P1">ID</param>
    ''' <param name="P2">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD(ByVal P1 As Integer, ByVal P2 As String)
        D_KEY(P1) = P2
    End Sub

    ''' <summary>
    ''' キー変更チェック
    ''' </summary>
    ''' <param name="P1">ID</param>
    ''' <param name="P2">テキスト</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_CHK(ByVal P1 As Integer, ByVal P2 As String) As Boolean
        If D_KEY(P1).Equals(P2) Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' キーのクリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_CLR()
        Dim D_IDX As Integer = 0
        '
        '初期化
        ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length - 1)
        For D_IDX = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length - 1 Step 1
            D_KEY(D_IDX) = ""
        Next
        '
    End Sub

#End Region

#Region "確認メッセージ表示"
    ''' <summary>
    ''' 確認メッセージ表示
    ''' </summary>
    ''' <param name="P1">フォーカスするオブジェクト</param>
    ''' <param name="OP1">表示メッセージ</param>
    ''' <remarks></remarks>
    Private Sub SUB_MSG_DSP( _
                ByVal P1 As Object, _
                Optional ByVal OP1 As String = "")
        '----------------------------------------------------------------------
        ' 表示メッセージの入力がない場合、定数から、入力値を見直しを表示
        '----------------------------------------------------------------------
        If OP1.Equals("") Then OP1 = CNS_COM.C_MSG_ERR_TTL
        '----------------------------------------------------------------------
        '　メッセージボックスを表示
        '----------------------------------------------------------------------
        MessageBox.Show(OP1, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '----------------------------------------------------------------------
        ' オブジェクトがある場合、フォーカスする
        '----------------------------------------------------------------------
        If Not IsNothing(P1) Then
            P1.Focus() : P1.SelectAll()
        End If
    End Sub
#End Region

#Region "Excel Item"

    ''' <summary>
    ''' 有効値判定パターン
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum ENM_VLD_VAL_PTN As Integer
        数字型
        文字型
        日付型
    End Enum

    ''' <summary>
    ''' Excel 出力データ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_ExcelData As Integer
        在庫報告入力表作成 = 0
    End Enum

    ''' <summary>
    ''' Excel 行区切り位置
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号となる。
    ''' </remarks>
    Public Enum ENM_RowMark As Integer
        上層部_開始 = 0
        上層部_終了 = 1
        明細タイトル_開始 = 2
        明細タイトル_終了 = 3
        明細_開始 = 4
        明細_終了 = 5
        空行_開始 = 6
        空行_終了 = 7
        合計_開始 = 8
        合計_終了 = 9
        下層部_開始 = 10
        下層部_終了 = 11
    End Enum

    ''' <summary>
    ''' Excel 入力規則パターン
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum ENM_ValidationPattern As Integer
        すべての値
        '
        棚卸NO
        棚卸日
        在庫場所CD
        '
        商品CD
        サイズ
        色
        品目区分
        '
        各数量
        単価
    End Enum


    ''' <summary>
    ''' Excel 入力規則パラメータ
    ''' </summary>
    ''' <remarks></remarks>
    Private Structure T_ValidationParameter

        ''' <summary>
        ''' セル名
        ''' </summary>
        ''' <remarks>複数可能</remarks>
        Public CellName() As String

        ''' <summary>
        ''' 入力規則種類
        ''' </summary>
        ''' <remarks></remarks>
        Public XlDVType As xlEnum_XlDVType

        ''' <summary>
        ''' 入力規則エラースタイル
        ''' </summary>
        ''' <remarks></remarks>
        Public XlDVAlertStyle As xlEnum_XlDVAlertStyle

        ''' <summary>
        ''' 入力規則演算子
        ''' </summary>
        ''' <remarks></remarks>
        Public XlFormatConditionOperator As xlEnum_XlFormatConditionOperator

        ''' <summary>
        ''' オブジェクト式1
        ''' </summary>
        ''' <remarks></remarks>
        Public Formula1 As String

        ''' <summary>
        ''' オブジェクト式2
        ''' </summary>
        ''' <remarks></remarks>
        Public Formula2 As String

        ''' <summary>
        ''' 未入力無視フラグ
        ''' </summary>
        ''' <remarks></remarks>
        Public IgnoreBlank As Boolean

        ''' <summary>
        ''' 入力メッセージ表示フラグ
        ''' </summary>
        ''' <remarks></remarks>
        Public ShowInput As Boolean

        ''' <summary>
        ''' 入力メッセージタイトル
        ''' </summary>
        ''' <remarks></remarks>
        Public InputTitle As String

        ''' <summary>
        ''' 入力メッセージ
        ''' </summary>
        ''' <remarks></remarks>
        Public InputMessage As String

        ''' <summary>
        ''' エラーメッセージ表示フラグ
        ''' </summary>
        ''' <remarks></remarks>
        Public ShowError As Boolean

        ''' <summary>
        ''' エラーメッセージタイトル
        ''' </summary>
        ''' <remarks></remarks>
        Public ErrorTitle As String

        ''' <summary>
        ''' エラーメッセージ
        ''' </summary>
        ''' <remarks></remarks>
        Public ErrorMessage As String

        ''' <summary>
        ''' 日本語入力規則
        ''' </summary>
        ''' <remarks></remarks>
        Public XlIMEMode As xlEnum_XlIMEMode

    End Structure

    ''' <summary>
    ''' Excel レコード情報
    ''' </summary>
    ''' <remarks></remarks>
    Private Structure T_RecordInfo
        '
        Public 連番 As Integer
        Public 行番号_開始 As Integer
        Public 行番号_終了 As Integer
        '
        Public 品目区分 As String
    End Structure

    ''' <summary>
    ''' PC_S101 コントロールマスタ情報
    ''' </summary>
    ''' <remarks></remarks>
    Private Structure T_PC_S101

        Public 棚卸エクセル空白行 As String
        Public 棚卸処理年月 As String
        Public 売掛処理年月 As Date?

    End Structure

    ''' <summary>
    ''' PC_S101 コントロールマスタ情報
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PC_S101 As T_PC_S101

    ''' <summary>
    ''' 在庫場所支店コード
    ''' （固定値""）
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_在庫場所支店コード As String = ""


#End Region


#Region " ExcelItemCode "

    ''' <summary>
    ''' Excel 読込データ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_ReadExcelData As Integer
        ヘッダー部 = 0
        ヘッダー部_セル名 = 1
        明細部 = 2
        明細部_列名 = 3
        構造 = 4
    End Enum

    ''' <summary>
    ''' Excel ヘッダー項目名
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' </remarks>
    Public Enum ENM_HeaderItemName As Integer
        棚卸NO = 0
        棚卸日 = 1
        在庫場所CD = 2
        在庫場所名 = 3
    End Enum

    ''' <summary>
    ''' Excel 明細項目名
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' 最後は「Excel_行番号」を固定とする。
    ''' </remarks>
    Public Enum ENM_DetailItemName As Integer
        NO = 0
        商品CD = 1
        サイズ = 2
        色 = 3
        入庫数 = 4
        出庫数 = 5
        調整数 = 6
        在庫数 = 7
        単価 = 8
        Excel_行番号 = 9
    End Enum

    ''' <summary>
    ''' Excel 明細項目名ソート
    ''' </summary>
    ''' <remarks>
    ''' 値が並び順となる。
    ''' 列挙体「ENM_DetailItemName」から使用する項目を同名のまま設定する。
    ''' </remarks>
    Public Enum ENM_DetailItemNameSort As Integer
        NO = 0
        商品CD = 1
        サイズ = 2
        色 = 3
        入庫数 = 4
        出庫数 = 5
        調整数 = 6
        在庫数 = 7
        単価 = 8
        金額 = 9
    End Enum

    ''' <summary>
    ''' Excel 構造項目名
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' 項目名に「番号」が含まれると、その項目はDataColumnで「Decimal」型として作成する。
    ''' 項目名に「番号」が含まないと、その項目はDataColumnで「String」型として作成する。
    ''' </remarks>
    Public Enum ENM_DesignItemName As Integer
        入力判定列名 = 0
        入力判定列番号 = 1
        明細列名_開始 = 2
        明細列名_終了 = 3
        明細列番号_開始 = 4
        明細列番号_終了 = 5
        読込領域外列名_開始 = 6
        読込領域外列名_終了 = 7
        読込領域外列番号_開始 = 8
        読込領域外列番号_終了 = 9
        上層部行番号_開始 = 10
        上層部行番号_終了 = 11
        明細タイトル行番号_開始 = 12
        明細タイトル行番号_終了 = 13
        明細行番号_開始 = 14
        明細行番号_終了 = 15
        読込領域外行番号_開始 = 16
        読込領域外行番号_終了 = 17
    End Enum

    ''' <summary>
    ''' Excel エラーデータ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_ErrorExcelData As Integer
        ''' <summary>
        ''' ENM_ErrorItemName1
        ''' Excel エラー項目名1と関連する。
        ''' </summary>
        ''' <remarks></remarks>
        パターン1 = 0
    End Enum

    ''' <summary>
    ''' Excel エラー項目名1
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' </remarks>
    Public Enum ENM_ErrorItemName1 As Integer
        Excel_行番号 = 0
        項目名 = 1
        エラー内容 = 2
        セル名 = 3
        並び順 = 4
    End Enum



#End Region

#Region "倉庫マスタ参照"

    ''' <summary>
    ''' 出荷先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_STOCK_BACD()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_STOCK_BACD, TXT_STOCK_BACD.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                  Utl_COM.FNC_UPD_USR & "," & _
                                  Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD)
            If Not UTL_MST.FNC_REF_M010(TXT_STOCK_BACD, DSP_STOCK_BACD_NAME, D_SQL) Then
                'Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_STOCK_BACD, TXT_STOCK_BACD.Text)
        End If
    End Sub
#End Region

#Region "ファイル選択"

    '*********************************************************************************************************
    '*
    '*	処理概要：ファイル選択
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 対象検索
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SELECT_FILE() As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'オープンファイルダイアログ
        Dim D_OpenFileDialog As OpenFileDialog = Nothing

        Try
            '初期化
            D_OpenFileDialog = New OpenFileDialog

            'ファイル選択
            With D_OpenFileDialog
                .DefaultExt = "xls"
                .Filter = "Excel Files (*.xls;*.xlsx)|*.xls;*.xlsx"
                .FilterIndex = 1
                .RestoreDirectory = True
                If D_OpenFileDialog.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    Me.TXT_Excel_Book.Text = .FileName
                    'フォーカス
                    With Me.TXT_Excel_Book
                        If .CanSelect Then
                            .Select()
                        End If
                        If .CanFocus Then
                            .Focus()
                        End If
                    End With
                End If
            End With

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '解放
            If Not IsNothing(D_OpenFileDialog) Then
                D_OpenFileDialog.Dispose()
                D_OpenFileDialog = Nothing
            End If
        End Try

EXIT_FUNCTION:
        FNC_SELECT_FILE = D_Return
        Exit Function

    End Function

#End Region

#Region "ステータス表示"

    '*********************************************************************************************************
    '*
    '*	処理概要：ステータス表示
    '*
    '*	引数	：1.表示するメッセージ
    '*			：2.日時追記フラグ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' ステータス表示
    ''' </summary>
    ''' <param name="P1">表示するメッセージ</param>
    ''' <param name="P2">日時追記フラグ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_DISPLAY_STATUS(ByVal P1 As String, ByVal P2 As Boolean) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'メッセージ
        Dim D_Message As String = String.Empty

        Try
            'メッセージを設定
            If P2 Then
                D_Message = String.Format("{0} ⇒ ", Now.ToString("yyyy/MM/dd HH:mm:ss"))
            End If
            D_Message &= P1

            'ステータスを設定
            'Call Me.Ctl_USR_IFO.FNC_SET_IFO(D_Message)
            Me.STT_MSG.Panels(1).Text = D_Message

            '再描画
            'Me.Ctl_STS_IFO.Refresh()
            Me.STT_MSG.Refresh()

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_DISPLAY_STATUS = D_Return
        Exit Function

    End Function

#End Region


#Region "Specific function of this program only このプログラムのみの固有ファンクション"

    '*********************************************************************************************************
    '*
    '*	処理概要：有効値生成
    '*
    '*	引数	：P_Value 値
    '*			：P_Pattern 処理パターン
    '*			：P_IsTrim Trim処理実行判定
    '*
    '*	戻り値	：有効値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 有効値生成
    ''' </summary>
    ''' <param name="P_Value">値</param>
    ''' <param name="P_Pattern">処理パターン</param>
    ''' <param name="P_IsTrim">Trim処理実行判定</param>
    ''' <returns>有効値</returns>
    ''' <remarks></remarks>
    Private Function FNC_MAKE_VALID_VALUE _
    ( _
     ByVal P_Value As String _
     , ByVal P_Pattern As ENM_VLD_VAL_PTN _
     , ByVal P_IsTrim As Boolean _
    ) _
    As String

        '戻り値
        Dim D_Return As String = String.Empty

        Try

            '有効値作成
            Select Case P_Pattern
                Case ENM_VLD_VAL_PTN.数字型
                    D_Return = Utl_COM.FNC_CNV_NUL(P_Value, "0").ToString()
                Case ENM_VLD_VAL_PTN.文字型
                    D_Return = Utl_COM.FNC_CNV_NUL(P_Value, String.Empty).ToString()
                Case ENM_VLD_VAL_PTN.日付型
                    If Date.TryParse(P_Value, Nothing) Then
                        D_Return = P_Value
                    Else
                        D_Return = String.Empty
                    End If
            End Select

            'Trim処理
            If P_IsTrim Then
                D_Return = D_Return.Trim
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_MAKE_VALID_VALUE = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：有効値判定
    '*
    '*	引数	：P_Value 値
    '*			：P_Pattern 処理パターン
    '*			：P_IsTrim Trim処理実行判定
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 有効値判定
    ''' </summary>
    ''' <param name="P_Value">値</param>
    ''' <param name="P_Pattern">処理パターン</param>
    ''' <param name="P_IsTrim">Trim処理実行判定</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_VALID_VALUE _
    ( _
     ByVal P_Value As String _
     , ByVal P_Pattern As ENM_VLD_VAL_PTN _
     , ByVal P_IsTrim As Boolean _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        '値
        Dim D_Value As String
        '無効値
        Dim D_InvalidValues() As String = Nothing

        Try

            '値設定
            D_Value = Me.FNC_MAKE_VALID_VALUE(P_Value, P_Pattern, P_IsTrim)

            Select Case P_Pattern
                Case ENM_VLD_VAL_PTN.数字型
                    '無効値を設定
                    ReDim D_InvalidValues(1)
                    D_InvalidValues(0) = "0"
                    D_InvalidValues(1) = String.Empty
                Case ENM_VLD_VAL_PTN.文字型 _
                , ENM_VLD_VAL_PTN.日付型
                    '無効値を設定
                    ReDim D_InvalidValues(0)
                    D_InvalidValues(0) = String.Empty
            End Select

            '値判定
            If Not Array.IndexOf(D_InvalidValues, D_Value).Equals(-1) Then
                Exit Try
            End If

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_VALID_VALUE = D_Return
        Exit Function

    End Function


    '*********************************************************************************************************
    '*
    '*	処理概要：有効コード判定（コード1つ用）
    '*
    '*	引数	：1.処理パターン
    '*			：2.第1コード
    '*			：3.第2コード
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 有効コード判定（コード1つ用）
    ''' </summary>
    ''' <param name="P1">処理パターン</param>
    ''' <param name="P2">第1コード</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks>
    ''' コード2つ以外が発生した場合は、オーバーロードで対応予定。
    ''' </remarks>
    Private Function FNC_VALID_CODE(ByVal P1 As String, ByVal P2 As String) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        '各値判定
        Dim D_Valid As Boolean

        Try
            '各値判定
            Select Case P1
                Case Me.TXT_STOCK_BACD.Name
                    D_Valid = Me.FNC_VALID_VALUE(P2, ENM_VLD_VAL_PTN.文字型, True)
                Case Else
                    Exit Try
            End Select

            '値判定
            If Not (D_Valid) Then
                Exit Try
            End If

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_VALID_CODE = D_Return
        Exit Function

    End Function

    '    '*********************************************************************************************************
    '    '*
    '    '*	処理概要：有効コード判定（コード2つ用）
    '    '*
    '    '*	引数	：1.処理パターン
    '    '*			：2.第1コード
    '    '*			：3.第2コード
    '    '*
    '    '*	戻り値	：True.正常 , False.異常
    '    '*
    '    '*********************************************************************************************************
    '    ''' <summary>
    '    ''' 有効コード判定（コード2つ用）
    '    ''' </summary>
    '    ''' <param name="P1">処理パターン</param>
    '    ''' <param name="P2">第1コード</param>
    '    ''' <param name="P3">第2コード</param>
    '    ''' <returns>True.正常 , False.異常</returns>
    '    ''' <remarks>
    '    ''' コード2つ以外が発生した場合は、オーバーロードで対応予定。
    '    ''' </remarks>
    '    Private Function FNC_VALID_CODE _
    '    ( _
    '     ByVal P1 As String _
    '     , ByVal P2 As String _
    '     , ByVal P3 As String _
    '    ) _
    '    As Boolean

    '        '戻り値
    '        Dim D_Return As Boolean = False
    '        '各値判定
    '        Dim D_Valid(1) As Boolean

    '        Try
    '            '各値判定
    '            Select Case P1
    '                Case Me.TXT_在庫場所CD.Name
    '                    D_Valid(0) = Me.FNC_VALID_VALUE(P2, ENM_VLD_VAL_PTN.文字型, True)
    '                    D_Valid(1) = Me.FNC_VALID_VALUE(P3, ENM_VLD_VAL_PTN.文字型, True)
    '                Case Else
    '                    Exit Try
    '            End Select

    '            '値判定
    '            If _
    '            Not _
    '            ( _
    '             ( _
    '              D_Valid(0) _
    '              AndAlso Not D_Valid(1) _
    '             ) _
    '             OrElse _
    '             ( _
    '              D_Valid(0) _
    '              AndAlso D_Valid(1) _
    '             ) _
    '            ) _
    '            Then
    '                Exit Try
    '            End If

    '            '戻り値を設定
    '            D_Return = True

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try

    'EXIT_FUNCTION:
    '        FNC_VALID_CODE = D_Return
    '        Exit Function

    '    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：ストアドプロシージャのコマンド生成
    '*
    '*	引数	：1.ストアドプロシージャ名
    '*			：2.パラメータ数
    '*			：3.パラメータ名
    '*			：4.パラメータ値
    '*
    '*	戻り値	：生成値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' ストアドプロシージャのコマンド生成
    ''' </summary>
    ''' <param name="P1">ストアドプロシージャ名</param>
    ''' <param name="P2">パラメータ数</param>
    ''' <param name="P3">パラメータ名</param>
    ''' <param name="P4">パラメータ値</param>
    ''' <returns>生成値</returns>
    ''' <remarks></remarks>
    Private Function FNC_MAKE_STORED _
    ( _
     ByVal P1 As String _
     , ByVal P2 As Integer _
     , ByVal P3() As String _
     , ByVal P4() As String _
    ) _
    As String

        '戻り値
        Dim D_Return As String = String.Empty
        'ループカウンタ
        Dim D_Loop As Integer

        Try
            D_Return = P1
            For D_Loop = 0 To P2 - 1
                If D_Loop.Equals(0) Then
                    D_Return &= Space(1)
                ElseIf D_Loop.CompareTo(0) > 0 Then
                    D_Return &= ","
                End If
                D_Return &= String.Format("{0}", P4(D_Loop))
            Next

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_MAKE_STORED = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：文字列連結
    '*
    '*	引数	：P_String 文字列
    '*			：P_Delimiter 区切り文字
    '*
    '*	戻り値	：生成値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 文字列連結
    ''' </summary>
    ''' <param name="P_String">文字列</param>
    ''' <param name="P_Delimiter">区切り文字</param>
    ''' <returns>生成値</returns>
    ''' <remarks></remarks>
    Private Function FNC_JOIN_STRING _
    ( _
     ByVal P_String() As String _
     , ByVal P_Delimiter As String _
    ) _
    As String

        '戻り値
        Dim D_Return As String = String.Empty
        'ループカウンタ
        Dim D_Loop As Integer

        Try
            For D_Loop = 0 To P_String.Length - 1
                If D_Loop.CompareTo(0) > 0 Then
                    D_Return &= P_Delimiter
                End If
                D_Return &= P_String(D_Loop)
            Next

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_JOIN_STRING = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：SQL Server用値生成
    '*
    '*	引数	：P_Value 値
    '*			：P_Pattern 処理パターン
    '*			：P_IsTrim Trim処理実行判定
    '*
    '*	戻り値	：生成値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' SQL Server用値生成
    ''' </summary>
    ''' <param name="P_Value">値</param>
    ''' <param name="P_Pattern">処理パターン</param>
    ''' <param name="P_IsTrim">Trim処理実行判定</param>
    ''' <returns>生成値</returns>
    ''' <remarks></remarks>
    Private Function FNC_MAKE_SQL_VALUE _
    ( _
     ByVal P_Value As String _
     , ByVal P_Pattern As ENM_VLD_VAL_PTN _
     , ByVal P_IsTrim As Boolean _
    ) _
    As String

        '戻り値
        Dim D_Return As String = String.Empty
        '値
        Dim D_Value As String

        Try
            '値設定
            D_Value = Me.FNC_MAKE_VALID_VALUE(P_Value, P_Pattern, P_IsTrim)

            '処理パターン毎
            Select Case P_Pattern
                Case ENM_VLD_VAL_PTN.数字型
                    '処理無し
                Case ENM_VLD_VAL_PTN.文字型 _
                , ENM_VLD_VAL_PTN.日付型
                    D_Value = String.Format("'{0}'", D_Value.Replace("'", "''"))
            End Select

            '戻り値を設定
            D_Return = D_Value

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_MAKE_SQL_VALUE = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel 明細項目名ソート値取得
    '*
    '*	引数	：P_ItemName 対象項目名
    '*
    '*	戻り値	：取得値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel 明細項目名ソート値取得
    ''' </summary>
    ''' <param name="P_ItemName">対象項目名</param>
    ''' <returns>取得値</returns>
    ''' <remarks></remarks>
    Private Function FNC_GET_DetailItemNameSort _
    ( _
     ByVal P_ItemName As String _
    ) _
    As Integer

        '戻り値
        Dim D_Return As Integer = 0

        Try
            If System.Enum.GetNames(GetType(ENM_DetailItemNameSort)).Contains(P_ItemName) Then
                D_Return = CType(System.Enum.Parse(GetType(ENM_DetailItemNameSort), P_ItemName), ENM_DetailItemNameSort)
            Else
                D_Return = Integer.MaxValue
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_GET_DetailItemNameSort = D_Return
        Exit Function

    End Function

#End Region


#Region ""

    '*********************************************************************************************************
    '*
    '*	処理概要：画面入力値検査
    '*
    '*	引数	：1.処理パターン
    '*
    '*	戻り値	：Ture.正常、False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <param name="P1">処理パターン</param>
    ''' <returns>Ture.正常、False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK(ByVal P1 As ENM_SCR_CHK_PTN) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'エラーフラグ
        Dim D_ErrorFlag As Boolean = False
        'エラーメッセージ
        Dim D_ErrorMessage As String
        '値1
        Dim D_Values1() As String
        '値2
        Dim D_Values2() As String

        Try
            '▼ｺｰﾄﾞ変更後に即登録の場合、参照が行われていない為
            Dim D_ACT_CTR As Control
            D_ACT_CTR = Me.ActiveControl
            Call Me.Ctl_MOD_IFO1.Focus()
            D_ACT_CTR.Focus()
            '▲ｺｰﾄﾞ変更後に即登録の場合、参照が行われていない為
            '
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            Me.STT_MSG.Panels(0).Width = 0
            Me.STT_MSG.Panels(1).Text = String.Empty
            Call Utl_Err.FNC_ERR_INT()

            If P1.Equals(ENM_SCR_CHK_PTN.対象検索) Then
                '棚卸日_開始
                If IsNothing(Me.TXT_INVENTORY_DAY_FR.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(Me.TXT_INVENTORY_DAY_FR, LBL_INVENTORY_DAY, CNS_COM.C_MSG_MST_INP)
                    D_ErrorFlag = True
                End If
            End If

            If P1.Equals(ENM_SCR_CHK_PTN.対象検索) Then
                '棚卸日_終了
                If IsNothing(Me.TXT_INVENTORY_DAY_TO.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(Me.TXT_INVENTORY_DAY_TO, LBL_INVENTORY_DAY, CNS_COM.C_MSG_MST_INP)
                    D_ErrorFlag = True
                End If
            End If

            If P1.Equals(ENM_SCR_CHK_PTN.対象検索) Then
                If Not IsNothing(Me.TXT_INVENTORY_DAY_FR.Value) _
                    AndAlso Not IsNothing(Me.TXT_INVENTORY_DAY_TO.Value) _
                    AndAlso (Me.TXT_INVENTORY_DAY_FR.Value > Me.TXT_INVENTORY_DAY_TO.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(Me.TXT_INVENTORY_DAY_FR, LBL_INVENTORY_DAY, "開始が終了より未来です！")
                    D_ErrorFlag = True
                End If
            End If

            If P1.Equals(ENM_SCR_CHK_PTN.実行) Then
                '値1を設定
                ReDim D_Values1(0)
                '選択したファイルのファイル名を設定
                D_Values1(0) = Me.TXT_Excel_Book.Text
                'Excel Book 必須チェック
                If Not Me.FNC_VALID_VALUE(D_Values1(0), ENM_VLD_VAL_PTN.文字型, True) Then
                    Call Utl_Err.FNC_ERR_ADD(Nothing, LBL_Excel_Book, CNS_COM.C_MSG_MST_INP)
                    D_ErrorFlag = True
                Else
                    'Excel Book 存在チェック
                    If Not System.IO.File.Exists(D_Values1(0)) Then
                        Call Utl_Err.FNC_ERR_ADD(Nothing, LBL_Excel_Book, "存在しません！")
                        D_ErrorFlag = True
                    Else
                        '値1を設定
                        ReDim Preserve D_Values1(1)
                        '選択したファイルの拡張子を設定
                        D_Values1(1) = System.IO.Path.GetExtension(D_Values1(0))
                        '値2を設定
                        ReDim D_Values2(1)
                        'チェックする拡張子を設定
                        D_Values2(0) = ".xls"
                        D_Values2(1) = ".xlsx"
                        'Excel Book 拡張子チェック
                        If Array.IndexOf(D_Values2, D_Values1(1)).Equals(-1) Then
                            '指定以外の拡張子の場合
                            D_ErrorMessage = "拡張子が次の指定以外です！"
                            For D_Loop1 = 0 To D_Values2.Length - 1
                                If D_Loop1.CompareTo(0) > 0 Then
                                    D_ErrorMessage &= "、"
                                End If
                                D_ErrorMessage &= String.Format("「{0}」", D_Values2(D_Loop1))
                            Next
                            Call Utl_Err.FNC_ERR_ADD(Nothing, LBL_Excel_Book, D_ErrorMessage)
                            D_ErrorFlag = True
                        End If
                    End If
                End If
            End If
            '
            If Not D_ErrorFlag Then
                'エラーが無い場合
                D_Return = True
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_SCR_CHK = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：対象検索
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 対象検索
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SEARCH_TARGET() As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        '取得件数
        Dim D_GetCount As Integer

        Try
            '画面入力検査
            If Not Me.FNC_SCR_CHK(ENM_SCR_CHK_PTN.対象検索) Then
                Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                Exit Try
            End If
            '
            'PS_F502 棚卸帳簿明細ファイル 参照
            Call Me.FNC_REF_CS_F502(D_GetCount)

            If D_GetCount.Equals(0) Then
                '対象データ無しの場合
                MsgBox("対象データが存在しません！", MsgBoxStyle.Exclamation, "検索結果")
            End If
            '
            '戻り値を設定
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SEARCH_TARGET = D_Return
        Exit Function
    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：実行
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        '読込ファイルフルパスファイル名
        Dim D_ReadFileFullPathFileName As String
        'Excel読込データ
        Dim D_ReadExcelData As DataSet = Nothing
        'Excelエラーデータ
        Dim D_ErrorExcelData As DataSet = Nothing
        'Excel取込件数
        Dim D_ImportCount As Integer
        'Excelエラー可視フラグ（True：表示有効、False：表示無効）
        Dim D_ErrorVisibleFlag As Boolean = False
        'Excelエラー出力フラグ
        Dim D_ErrorOutputFlag() As Boolean = Nothing
        'フォルダブラウザダイアログ
        Dim D_FolderBrowserDialog As FolderBrowserDialog = Nothing
        'ファイル名
        Dim D_FileName As String = "在庫報告入力表"
        'フルパス名
        Dim D_FullPathName As String
        'フルパスファイル名
        Dim D_FullPathFileName As String
        '結果メッセージ
        Dim D_ResultMessage As String = Nothing
        'メッセージボックススタイル
        Dim D_MsgBoxStyle As MsgBoxStyle
        '置換文字列
        Dim D_ReplaceString As String = String.Empty

        Try
            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS("処理を開始しました。", True)

            '画面入力検査
            If Not Me.FNC_SCR_CHK(ENM_SCR_CHK_PTN.実行) Then
                Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If

            '確認メッセージ
            If MsgBoxResult.No = MsgBox("取込してよろしいですか？", _
                                        MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, _
                                        "取込確認" _
                                        ) Then
                Exit Try
            End If

            Try
                'ステータス表示
                Call Me.FNC_DISPLAY_STATUS("Excelファイルを読込中です。", True)

                '読込ファイルフルパスファイル名を設定
                D_ReadFileFullPathFileName = Me.TXT_Excel_Book.Text

                'Excel読込処理
                If _
                Not Me.FNC_READ_EXCEL _
                ( _
                 D_ReadFileFullPathFileName _
                 , D_ReadExcelData _
                ) _
                Then
                    '失敗した場合

                    'メッセージボックススタイルを設定
                    D_MsgBoxStyle = MsgBoxStyle.Critical

                    '結果メッセージを設定
                    D_ResultMessage = "Excelファイル読込中に例外が発生しました。"

                    '処理終了
                    Exit Try
                End If

                'ステータス表示
                Call Me.FNC_DISPLAY_STATUS("Excelファイル（ヘッダー）を検査中です。", True)

                'Excelヘッダー検査
                If _
                Not Me.FNC_CHECK_EXCEL_HEADER _
                ( _
                 D_ReadExcelData _
                ) _
                Then
                    ''失敗した場合
                    'STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                    'Call Utl_Err.FNC_SHW_ERR(Me)
                    '処理終了
                    Exit Try
                End If

                'ステータス表示
                Call Me.FNC_DISPLAY_STATUS("Excelファイル（明細）を検査中です。検査後、エラーが無い場合は、取込処理を実行します。", True)

                'Excel明細検査 ※取込処理を含む。
                If _
                Me.FNC_CHECK_EXCEL_DETAIL _
                ( _
                 D_ReadExcelData _
                 , D_ErrorExcelData _
                 , D_ImportCount _
                ) _
                Then
                    '成功した場合

                    'メッセージボックススタイルを設定
                    D_MsgBoxStyle = MsgBoxStyle.Information

                    '結果メッセージを設定
                    D_ResultMessage = String.Format("{0} 件取込しました。", D_ImportCount)
                Else
                    '失敗した場合

                    'Excelエラー出力フラグを設定
                    For D_Loop1 = 0 To D_ErrorExcelData.Tables.Count - 1
                        ReDim Preserve D_ErrorOutputFlag(D_Loop1)
                        If D_ErrorExcelData.Tables(D_Loop1).Rows.Count.CompareTo(0) > 0 Then
                            D_ErrorOutputFlag(D_Loop1) = True
                        End If
                    Next

                    'Excelエラー出力判定
                    If Not Array.IndexOf(D_ErrorOutputFlag, True).Equals(-1) Then
                        'エラー有りの場合

                        '保存先設定
                        D_FolderBrowserDialog = New FolderBrowserDialog
                        D_FolderBrowserDialog.Description = "保存先のフォルダを指定して下さい。"

                        'メッセージボックススタイルを設定
                        D_MsgBoxStyle = MsgBoxStyle.Information

                        'ステータス表示
                        Call Me.FNC_DISPLAY_STATUS("Excelエラーファイルを作成中です。", True)

                        If D_FolderBrowserDialog.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                            '保存する場合

                            'フルパス名を設定
                            D_FullPathName = D_FolderBrowserDialog.SelectedPath

                            With D_ReadExcelData.Tables(ENM_ReadExcelData.ヘッダー部).Rows(0)
                                'ファイル名を設定
                                D_FileName = _
                                 String.Format _
                                 ( _
                                  "{0}_{1}_{2}_{3}_エラー_{4}" _
                                  , D_FileName _
                                  , Date.Parse(.Item(ENM_HeaderItemName.棚卸日)).ToString("yyyyMMdd") _
                                  , .Item(ENM_HeaderItemName.在庫場所名) _
                                  , .Item(ENM_HeaderItemName.棚卸NO) _
                                  , Now.ToString("yyyyMMddHHmmss") _
                                 )
                            End With

                            '有効ファイル名生成
                            D_FileName = Utl_COM.FNC_MakeValidFileName(D_FileName, D_ReplaceString)

                            'ファイル名から空白を削除
                            D_FileName = D_FileName.Replace(" ", String.Empty).Replace("　", String.Empty)   '半角削除

                            D_FileName &= ".xls"

                            'フルパスファイル名を設定
                            D_FullPathFileName = String.Format("{0}\{1}", D_FullPathName, D_FileName)

                            'Excelエラー出力処理
                            If Me.FNC_OUTPUT_EXCEL_ERROR _
                            ( _
                             D_ReadFileFullPathFileName _
                             , D_ReadExcelData _
                             , D_ErrorExcelData _
                             , D_FullPathFileName _
                             , D_ErrorVisibleFlag _
                             , D_ErrorOutputFlag _
                            ) _
                            Then
                                '成功した場合

                                '結果メッセージを設定
                                D_ResultMessage = String.Format("{0} に、", D_FullPathName) & System.Environment.NewLine
                                D_ResultMessage &= String.Format("{0} を作成しました。", D_FileName)
                            Else
                                '失敗した場合

                                'メッセージボックススタイルを設定
                                D_MsgBoxStyle = MsgBoxStyle.Critical

                                '結果メッセージを設定
                                D_ResultMessage = "Excelエラーファイル作成中に例外が発生しました。"
                            End If
                        Else
                            '保存しない場合

                            '結果メッセージを設定
                            D_ResultMessage = "Excelエラーファイル作成をキャンセルしました。"
                        End If
                    End If
                End If

                'CS_F502 棚卸帳簿明細ファイル 参照
                Call Me.FNC_REF_CS_F502()

            Finally

            End Try

            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS("処理を終了しました。", True)

            If Not String.IsNullOrEmpty(D_ResultMessage) Then
                '結果メッセージを表示
                MsgBox(D_ResultMessage, D_MsgBoxStyle, "処理結果")
            End If

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS(String.Empty, False)
            '解放
            Call Utl_RDB.FNC_DPS_DAT(D_ReadExcelData)
            Call Utl_RDB.FNC_DPS_DAT(D_ErrorExcelData)
            If Not IsNothing(D_FolderBrowserDialog) Then
                D_FolderBrowserDialog.Dispose()
                D_FolderBrowserDialog = Nothing
            End If
        End Try

EXIT_FUNCTION:
        FNC_CMD_EXC = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：エラー表示
    '*
    '*	引数	：P_ResetErrorFlag エラーリセットフラグ
    '*			：P_DataTable データテーブル
    '*			：P_ErrorDisplayFlag エラー強制表示フラグ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' エラー表示
    ''' </summary>
    ''' <param name="P_ResetErrorFlag">エラーリセットフラグ</param>
    ''' <param name="P_DataTable">データテーブル</param>
    ''' <param name="P_ErrorDisplayFlag">エラー強制表示フラグ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_DISPLAY_ERROR _
    ( _
     ByVal P_ResetErrorFlag As Boolean _
     , ByVal P_DataTable As DataTable _
     , ByVal P_ErrorDisplayFlag As Boolean _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'エラーコントロール
        Dim D_ErrorControl As Control
        'エラーコントロール
        Dim D_ErrorLabel As Control
        'エラーメッセージヘッド
        Dim D_ErrorMessageHead As String
        'エラーID
        Dim D_ErrorID As Integer
        'エラーメッセージ
        Dim D_ErrorMessage As String
        'エラーマルチ行インデックス
        Dim D_ErrorMRowIndex As Integer
        'エラーセル列インデックス
        Dim D_ErrorCellColumnIndex As Integer
        'エラーセル行インデックス
        Dim D_ErrorCellRowIndex As Integer

        Try
            'エラーメッセージ処理
            If P_ResetErrorFlag Then
                Call Utl_Err.FNC_FID_INT()
            End If
            If Not IsNothing(P_DataTable) _
            AndAlso Not P_DataTable.Rows.Count.Equals(0) Then
                'エラーメッセージヘッドを設定
                D_ErrorMessageHead = C_ExcelErrorMessageHead
                For D_Loop = 0 To P_DataTable.Rows.Count - 1
                    D_ErrorID = P_DataTable.Rows(D_Loop).Item(ENM_SqlErrorItemName.id)
                    Select Case D_ErrorID
                        Case C_ErrorIDExcel
                            D_ErrorControl = Me.TXT_Excel_Book
                            D_ErrorLabel = Me.LBL_Excel_Book
                        Case Else
                            D_ErrorControl = Me.TXT_Excel_Book
                            D_ErrorLabel = Me.LBL_Excel_Book
                    End Select
                    D_ErrorMessage = P_DataTable.Rows(D_Loop).Item(ENM_SqlErrorItemName.message)
                    If D_ErrorID.Equals(C_ErrorIDExcel) Then
                        D_ErrorMessage = String.Format("{0}{1}", D_ErrorMessageHead, D_ErrorMessage)
                    End If
                    D_ErrorMRowIndex = P_DataTable.Rows(D_Loop).Item(ENM_SqlErrorItemName.row_NO)
                    D_ErrorCellColumnIndex = P_DataTable.Rows(D_Loop).Item(ENM_SqlErrorItemName.col_NO)
                    D_ErrorCellRowIndex = P_DataTable.Rows(D_Loop).Item(ENM_SqlErrorItemName.row_IDX)
                    Select Case True
                        Case TypeOf D_ErrorControl Is GrapeCity.Win.Editors.FieldsEditorControl
                            Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_ErrorMessage)
                        Case TypeOf D_ErrorControl Is GrapeCity.Win.Editors.EditBase
                            Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_ErrorMessage)
                    End Select
                Next
                'エラー強制表示フラグを設定
                P_ErrorDisplayFlag = True
            End If
            If P_ErrorDisplayFlag Then
                Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
            End If
            '
            '戻り値を設定
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_DISPLAY_ERROR = D_Return
        Exit Function
        '
    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel作業領域設定
    '*
    '*	引数	：P_ReadFileFullPathFileName 読込ファイルフルパスファイル名
    '*			：P_WorkFileFullPathFileName ワークファイルフルパスファイル名
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel作業領域設定
    ''' </summary>
    ''' <param name="P_ReadFileFullPathFileName">読込ファイルフルパスファイル名</param>
    ''' <param name="P_WorkFileFullPathFileName">ワークファイルフルパスファイル名</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SET_EXCEL_WORK_AREA _
    ( _
     ByVal P_ReadFileFullPathFileName As String _
     , ByRef P_WorkFileFullPathFileName As String _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'テンプレートファイルパス
        Dim D_TemplateFilePath As String = "Template\Excel" '共通定数として定義が決定ならば、そちらを設定する。
        'テンプレートファイルフルパス
        Dim D_TemplateFileFullPath As String = String.Format("{0}\{1}", My.Application.Info.DirectoryPath, D_TemplateFilePath)
        'ワークファイル名
        Dim D_WorkFileName As String = String.Format("Work_{0}.xls", Now.ToString("yyyyMMddHHmmssfffffff"))
        'ワークファイルフルパス
        Dim D_WorkFileFullPath As String = String.Format("{0}\Work", D_TemplateFileFullPath)
        'ワークファイルフルパスファイル名
        Dim D_WorkFileFullPathFileName As String = String.Format("{0}\{1}", D_WorkFileFullPath, D_WorkFileName)

        Try
            'テンプレートファイルフルパスの存在チェック
            If Not System.IO.Directory.Exists(D_TemplateFileFullPath) Then
                '存在無しの場合

                'テンプレートファイルフルパスを作成
                System.IO.Directory.CreateDirectory(D_TemplateFileFullPath)
            End If

            'ワークファイルフルパスの存在チェック
            If Not System.IO.Directory.Exists(D_WorkFileFullPath) Then
                '存在無しの場合

                'ワークファイルフルパスを作成
                System.IO.Directory.CreateDirectory(D_WorkFileFullPath)
            End If

            '読込ファイルをワークファイルとしてコピーする
            System.IO.File.Copy(P_ReadFileFullPathFileName, D_WorkFileFullPathFileName, True)

            'ワークファイルフルパスファイル名を設定
            P_WorkFileFullPathFileName = D_WorkFileFullPathFileName

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_SET_EXCEL_WORK_AREA = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel読込処理
    '*
    '*	引数	：P_ReadFileFullPathFileName 読込ファイルフルパスファイル名
    '*			：P_ReadExcelData Excel 読込データ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel読込処理
    ''' </summary>
    ''' <param name="P_ReadFileFullPathFileName">読込ファイルフルパスファイル名</param>
    ''' <param name="P_ReadExcelData">Excel 読込データ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_READ_EXCEL _
    ( _
     ByVal P_ReadFileFullPathFileName As String _
     , ByRef P_ReadExcelData As DataSet _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'ループカウンタ2
        Dim D_Loop2 As Integer
        '値
        Dim D_Values() As String

        '---------- ↓ファイル関連↓ ----------
        'ワークファイルフルパスファイル名
        Dim D_WorkFileFullPathFileName As String = String.Empty
        '---------- ↑ファイル関連↑ ----------

        '---------- ↓読込データ 処理用ワーク↓ ----------
        '読込用データセット
        Dim D_ReadDataSet As DataSet = Nothing
        '読込用データテーブル
        Dim D_ReadDataTable As DataTable = Nothing
        '読込用データカラム
        Dim D_ReadDataColumn As DataColumn = Nothing
        '読込用データロー
        Dim D_ReadDataRow As DataRow = Nothing
        '---------- ↑読込データ 処理用ワーク↑ ----------

        '---------- ↓Excel 処理用ワーク↓ ----------
        'Excel エラーフラグ（下記の処理で、例外が発生した場合、有効とする。）
        Dim xlErrorFlag As Boolean = False
        'Excel 定数値
        Dim xlConst() As Integer = Nothing
        'Excel アクティブシート番号
        Dim xlActiveSheetNo As Integer = 0
        'Excel アクティブ行番号
        Dim xlActiveRowNo As Integer = 0
        'Excel セル名
        Dim xlCellName As String = String.Empty
        'Excel セル値
        Dim xlCellValue As String = String.Empty
        'Excel セル範囲値取得用配列
        Dim xlCellRangeValue(,) As Object
        '---------- ↑Excel 処理用ワーク↑ ----------

        '---------- ↓Excel 在庫報告書取込 読込設定↓ ----------
        'ヘッダー項目名
        Dim xl1HeaderItemName() As String
        xl1HeaderItemName = System.Enum.GetNames(GetType(ENM_HeaderItemName))
        '明細項目名
        Dim xl1DetailItemName() As String
        xl1DetailItemName = System.Enum.GetNames(GetType(ENM_DetailItemName))
        '構造項目名
        Dim xl1DesignItemName() As String
        xl1DesignItemName = System.Enum.GetNames(GetType(ENM_DesignItemName))
        'ヘッダーセル名
        Dim xl1HeaderCellName(System.Enum.GetValues(GetType(ENM_HeaderItemName)).Length - 1) As String
        xl1HeaderCellName(ENM_HeaderItemName.棚卸NO) = "D2"
        xl1HeaderCellName(ENM_HeaderItemName.棚卸日) = "D3"
        xl1HeaderCellName(ENM_HeaderItemName.在庫場所CD) = "D4"
        xl1HeaderCellName(ENM_HeaderItemName.在庫場所名) = "E4"
        '列名
        Dim xl1ColumnName(System.Enum.GetValues(GetType(ENM_DetailItemName)).Length - 1) As String
        xl1ColumnName(ENM_DetailItemName.NO) = "A"
        xl1ColumnName(ENM_DetailItemName.商品CD) = "C"
        xl1ColumnName(ENM_DetailItemName.サイズ) = "D"
        xl1ColumnName(ENM_DetailItemName.色) = "E"
        xl1ColumnName(ENM_DetailItemName.入庫数) = "M"
        xl1ColumnName(ENM_DetailItemName.出庫数) = "N"
        xl1ColumnName(ENM_DetailItemName.調整数) = "O"
        xl1ColumnName(ENM_DetailItemName.在庫数) = "Q"
        xl1ColumnName(ENM_DetailItemName.単価) = "T"
        xl1ColumnName(ENM_DetailItemName.Excel_行番号) = String.Empty
        '列番号
        Dim xl1ColumnNo(System.Enum.GetValues(GetType(ENM_DetailItemName)).Length - 1) As Long
        '1シートあたりのヘッダーの行数
        Const xl1SheetHeaderRowCount As Integer = 8
        '明細タイトルの行数
        Const xl1DetailTitleRowCount As Integer = 2
        '入力判定列名
        Const xl1InputJudgeColumnName As String = "A"
        '入力開始行番号
        Dim xl1InputStartRowNo As Long = xl1SheetHeaderRowCount + 1
        '入力終了行番号
        Dim xl1InputEndRowNo As Long = 0
        '---------- ↑Excel 在庫報告書取込 読込設定↑ ----------

        Try
            'Excel作業領域設定
            If Not Me.FNC_SET_EXCEL_WORK_AREA _
            ( _
             P_ReadFileFullPathFileName _
             , D_WorkFileFullPathFileName _
            ) _
            Then
                '失敗した場合

                Exit Try
            End If

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓Excel読込処理↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

            'Excelのバージョンについて（バージョン：名前）
            '14.0：2010、12.0：2007、11.0：2003、10.0：2002、9.0：2000、8.0：97、7.0：95、5.0：5.0

            '「CreateObject("Excel.Application")」を用いた手法で実装する。

            'Excel 本体
            Dim xlApplication As Object = Nothing

            'COM オブジェクトの解放を保証するために Try ～ Finally を使用する
            Try

                'Excel 本体 起動
                xlApplication = CreateObject("Excel.Application")

                'Excel 本体 画面描画停止
                xlApplication.ScreenUpdating = False

                'Excel 本体 警告停止
                xlApplication.DisplayAlerts = False

                If Decimal.Parse(xlApplication.Version).CompareTo(10) >= 0 Then
                    'Excel 2002以降の場合

                    'Excel 本体 エラーチェック停止
                    xlApplication.ErrorCheckingOptions.BackgroundChecking = False
                End If

                'Excel ブックコレクション
                Dim xlBooks As Object = xlApplication.Workbooks

                Try

                    'Excel ブック
                    Dim xlBook As Object = xlBooks.Open(D_WorkFileFullPathFileName)

                    Try

                        'Excel シートコレクション
                        Dim xlSheets As Object = xlBook.Worksheets

                        Try

                            'Excel シート
                            Dim xlSheet As Object = Nothing

                            Try

                                'Excel セルコレクション
                                Dim xlCells As Object = Nothing

                                Try

                                    'Excel レンジ
                                    Dim xlRange As Object = Nothing

                                    Try

                                        '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓固有処理記述部↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

                                        'アクティブシート番号を設定
                                        xlActiveSheetNo = 1

                                        'Excel シートを設定
                                        xlSheet = xlSheets.Item(xlActiveSheetNo)

                                        'Excel セルコレクションを設定
                                        xlCells = xlSheet.Cells

                                        '現在のシートをアクティブにする
                                        xlSheet.Activate()

                                        '-------------------- ↓データ読込↓ --------------------
                                        'データセットをインスタンス化
                                        D_ReadDataSet = New DataSet

                                        'ヘッダー部
                                        With Nothing

                                            'データテーブルをインスタンス化
                                            D_ReadDataTable = New DataTable(ENM_ReadExcelData.ヘッダー部.ToString())

                                            '列設定
                                            For D_Loop1 = 0 To xl1HeaderItemName.Length - 1
                                                'データカラムをインスタンス化
                                                D_ReadDataColumn = New DataColumn(xl1HeaderItemName(D_Loop1), GetType(System.String))
                                                'データテーブルへ列を追加
                                                D_ReadDataTable.Columns.Add(D_ReadDataColumn)
                                            Next

                                            '行設定
                                            D_ReadDataRow = D_ReadDataTable.NewRow
                                            For D_Loop1 = 0 To xl1HeaderItemName.Length - 1
                                                '値取得
                                                xlCellName = xl1HeaderCellName(D_Loop1)
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlCellValue = xlRange.Value
                                                If String.IsNullOrEmpty(xlCellValue) Then
                                                    xlCellValue = String.Empty
                                                End If
                                                D_ReadDataRow.Item(D_Loop1) = xlCellValue
                                            Next
                                            'データテーブルへ行を追加
                                            D_ReadDataTable.Rows.Add(D_ReadDataRow)

                                            'データセットへテーブルを追加
                                            D_ReadDataSet.Tables.Add(D_ReadDataTable)

                                        End With

                                        'ヘッダー部_セル名
                                        With Nothing

                                            'データテーブルをインスタンス化
                                            D_ReadDataTable = New DataTable(ENM_ReadExcelData.ヘッダー部_セル名.ToString())

                                            '列設定
                                            For D_Loop1 = 0 To xl1HeaderItemName.Length - 1
                                                'データカラムをインスタンス化
                                                D_ReadDataColumn = New DataColumn(xl1HeaderItemName(D_Loop1), GetType(System.String))
                                                'データテーブルへ列を追加
                                                D_ReadDataTable.Columns.Add(D_ReadDataColumn)
                                            Next

                                            '行設定
                                            D_ReadDataRow = D_ReadDataTable.NewRow
                                            For D_Loop1 = 0 To xl1HeaderItemName.Length - 1
                                                '値設定
                                                D_ReadDataRow.Item(D_Loop1) = xl1HeaderCellName(D_Loop1)
                                            Next
                                            'データテーブルへ行を追加
                                            D_ReadDataTable.Rows.Add(D_ReadDataRow)

                                            'データセットへテーブルを追加
                                            D_ReadDataSet.Tables.Add(D_ReadDataTable)

                                        End With

                                        '明細部
                                        With Nothing

                                            'データテーブルをインスタンス化
                                            D_ReadDataTable = New DataTable(ENM_ReadExcelData.明細部.ToString())

                                            '列設定
                                            For D_Loop1 = 0 To xl1DetailItemName.Length - 1
                                                If Not D_Loop1.Equals(ENM_DetailItemName.Excel_行番号) Then
                                                    'データカラムをインスタンス化 String
                                                    D_ReadDataColumn = New DataColumn(xl1DetailItemName(D_Loop1), GetType(System.String))
                                                Else
                                                    'データカラムをインスタンス化 Decimal
                                                    D_ReadDataColumn = New DataColumn(xl1DetailItemName(D_Loop1), GetType(System.Decimal))
                                                End If
                                                'データテーブルに列を追加
                                                D_ReadDataTable.Columns.Add(D_ReadDataColumn)
                                                If Not D_Loop1.Equals(ENM_DetailItemName.Excel_行番号) Then
                                                    '列番号を設定
                                                    xlCellName = String.Format("{0}:{0}", xl1ColumnName(D_Loop1))
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xl1ColumnNo(D_Loop1) = xlRange.Column
                                                Else
                                                    '列番号を設定
                                                    xl1ColumnNo(D_Loop1) = 0
                                                End If
                                            Next

                                            '入力終了行番号を設定
                                            xlCellName = String.Format("{0}{1}", xl1InputJudgeColumnName, xlSheet.Rows.Count)
                                            xlRange = xlSheet.Range(xlCellName)
                                            xl1InputEndRowNo = xlRange.End(xlEnum_XlDirection.xlUp).Row()

                                            If xl1InputStartRowNo.CompareTo(xl1InputEndRowNo) <= 0 Then
                                                '入力開始行番号 <= 入力終了行番号の場合

                                                'セル範囲値取得
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}{1}:{2}{3}" _
                                                 , xl1ColumnName(LBound(xl1ColumnName, 1)) _
                                                 , xl1InputStartRowNo _
                                                 , xl1ColumnName(UBound(xl1ColumnName, 1) - 1) _
                                                 , xl1InputEndRowNo _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlCellRangeValue = xlRange.Value

                                                '行設定
                                                For D_Loop1 = 1 To UBound(xlCellRangeValue, 1)
                                                    '新規行
                                                    D_ReadDataRow = D_ReadDataTable.NewRow
                                                    For D_Loop2 = 0 To xl1ColumnNo.Length - 1
                                                        If Not D_Loop2.Equals(ENM_DetailItemName.Excel_行番号) Then
                                                            '値取得
                                                            xlCellValue = xlCellRangeValue(D_Loop1, xl1ColumnNo(D_Loop2))
                                                            If String.IsNullOrEmpty(xlCellValue) Then
                                                                xlCellValue = String.Empty
                                                            End If
                                                            D_ReadDataRow.Item(D_Loop2) = xlCellValue
                                                        Else
                                                            'Excel_行番号を設定
                                                            D_ReadDataRow.Item(D_Loop2) = xl1InputStartRowNo + D_Loop1 - 1
                                                        End If
                                                    Next
                                                    'データテーブルへ行を追加
                                                    D_ReadDataTable.Rows.Add(D_ReadDataRow)
                                                Next
                                            End If

                                            'データセットへテーブルを追加
                                            D_ReadDataSet.Tables.Add(D_ReadDataTable)

                                        End With

                                        '明細部_列名
                                        With Nothing

                                            'データテーブルをインスタンス化
                                            D_ReadDataTable = New DataTable(ENM_ReadExcelData.明細部_列名.ToString())

                                            '列設定
                                            For D_Loop1 = 0 To xl1DetailItemName.Length - 1
                                                'データカラムをインスタンス化
                                                D_ReadDataColumn = New DataColumn(xl1DetailItemName(D_Loop1), GetType(System.String))
                                                'データテーブルへ列を追加
                                                D_ReadDataTable.Columns.Add(D_ReadDataColumn)
                                            Next

                                            '行設定
                                            D_ReadDataRow = D_ReadDataTable.NewRow
                                            For D_Loop1 = 0 To xl1DetailItemName.Length - 1
                                                '値設定
                                                D_ReadDataRow.Item(D_Loop1) = xl1ColumnName(D_Loop1)
                                            Next
                                            'データテーブルへ行を追加
                                            D_ReadDataTable.Rows.Add(D_ReadDataRow)

                                            'データセットへテーブルを追加
                                            D_ReadDataSet.Tables.Add(D_ReadDataTable)

                                        End With

                                        '構造
                                        With Nothing

                                            '構造項目名
                                            Dim D_DesignItemName As ENM_DesignItemName

                                            'データテーブルをインスタンス化
                                            D_ReadDataTable = New DataTable(ENM_ReadExcelData.構造.ToString())

                                            '列設定
                                            For D_Loop1 = 0 To xl1DesignItemName.Length - 1
                                                D_DesignItemName = D_Loop1
                                                If D_DesignItemName.ToString.IndexOf("番号").CompareTo(0) >= 0 Then
                                                    'データカラムをインスタンス化 Decimal
                                                    D_ReadDataColumn = New DataColumn(xl1DesignItemName(D_Loop1), GetType(System.Decimal))
                                                Else
                                                    'データカラムをインスタンス化 String
                                                    D_ReadDataColumn = New DataColumn(xl1DesignItemName(D_Loop1), GetType(System.String))
                                                End If
                                                'データテーブルへ列を追加
                                                D_ReadDataTable.Columns.Add(D_ReadDataColumn)
                                            Next

                                            '行設定
                                            D_ReadDataRow = D_ReadDataTable.NewRow

                                            '入力判定列名
                                            D_ReadDataRow.Item(ENM_DesignItemName.入力判定列名) = xl1InputJudgeColumnName

                                            '入力判定列番号
                                            xlCellName = String.Format("{0}:{0}", D_ReadDataRow.Item(ENM_DesignItemName.入力判定列名))
                                            xlRange = xlSheet.Range(xlCellName)
                                            D_ReadDataRow.Item(ENM_DesignItemName.入力判定列番号) = xlRange.Column

                                            '明細列名_開始
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細列名_開始) = xl1ColumnName(LBound(xl1ColumnName, 1))

                                            '明細列名_終了
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細列名_終了) = xl1ColumnName(UBound(xl1ColumnName, 1) - 1)

                                            '明細列番号_開始
                                            xlCellName = String.Format("{0}:{0}", D_ReadDataRow.Item(ENM_DesignItemName.明細列名_開始))
                                            xlRange = xlSheet.Range(xlCellName)
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細列番号_開始) = xlRange.Column

                                            '明細列番号_終了
                                            xlCellName = String.Format("{0}:{0}", D_ReadDataRow.Item(ENM_DesignItemName.明細列名_終了))
                                            xlRange = xlSheet.Range(xlCellName)
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細列番号_終了) = xlRange.Column

                                            '読込領域外列名_開始
                                            ReDim D_Values(2)
                                            D_Values(0) = D_ReadDataRow.Item(ENM_DesignItemName.明細列番号_終了) + 1
                                            D_Values(1) = xlSheet.Columns.Count
                                            If Decimal.Parse(D_Values(0)).CompareTo(Decimal.Parse(D_Values(1))) <= 0 Then
                                                '([明細列番号_終了] + 1)が[Excel最終列]以内の場合
                                                D_Values(2) = D_Values(0)
                                            Else
                                                '上記以外の場合
                                                D_Values(2) = D_Values(1)
                                            End If
                                            xlCellName = xlSheet.Columns.Item(Decimal.Parse(D_Values(2))).Address(RowAbsolute:=False, ColumnAbsolute:=False)
                                            xlCellName = xlCellName.Substring(0, xlCellName.IndexOf(":"))
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列名_開始) = xlCellName

                                            '読込領域外列名_終了
                                            xlCellName = xlSheet.Columns.Item(xlSheet.Columns.Count).Address(RowAbsolute:=False, ColumnAbsolute:=False)
                                            xlCellName = xlCellName.Substring(0, xlCellName.IndexOf(":"))
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列名_終了) = xlCellName

                                            '読込領域外列番号_開始
                                            xlCellName = String.Format("{0}:{0}", D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列名_開始))
                                            xlRange = xlSheet.Range(xlCellName)
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列番号_開始) = xlRange.Column

                                            '読込領域外列番号_終了
                                            xlCellName = String.Format("{0}:{0}", D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列名_終了))
                                            xlRange = xlSheet.Range(xlCellName)
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外列番号_終了) = xlRange.Column

                                            '上層部行番号_開始
                                            D_ReadDataRow.Item(ENM_DesignItemName.上層部行番号_開始) = 1

                                            '上層部行番号_終了
                                            D_ReadDataRow.Item(ENM_DesignItemName.上層部行番号_終了) = xl1SheetHeaderRowCount - xl1DetailTitleRowCount

                                            '明細タイトル行番号_開始
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細タイトル行番号_開始) = D_ReadDataRow.Item(ENM_DesignItemName.上層部行番号_終了) + 1

                                            '明細タイトル行番号_終了
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細タイトル行番号_終了) = xl1SheetHeaderRowCount

                                            '明細行番号_開始
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細行番号_開始) = xl1InputStartRowNo

                                            '明細行番号_開始
                                            D_ReadDataRow.Item(ENM_DesignItemName.明細行番号_終了) = xl1InputEndRowNo

                                            '読込領域外行番号_開始
                                            ReDim D_Values(2)
                                            D_Values(0) = D_ReadDataRow.Item(ENM_DesignItemName.明細行番号_終了) + 1
                                            D_Values(1) = xlSheet.Rows.Count
                                            If Decimal.Parse(D_Values(0)).CompareTo(Decimal.Parse(D_Values(1))) <= 0 Then
                                                '([明細行番号_終了] + 1)が[Excel最終行]以内の場合
                                                D_Values(2) = D_Values(0)
                                            Else
                                                '上記以外の場合
                                                D_Values(2) = D_Values(1)
                                            End If
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外行番号_開始) = D_Values(2)

                                            '読込領域外行番号_終了
                                            D_ReadDataRow.Item(ENM_DesignItemName.読込領域外行番号_終了) = xlSheet.Rows.Count

                                            'データテーブルへ行を追加
                                            D_ReadDataTable.Rows.Add(D_ReadDataRow)

                                            'データセットへテーブルを追加
                                            D_ReadDataSet.Tables.Add(D_ReadDataTable)

                                        End With

                                        '読込データを設定
                                        P_ReadExcelData = D_ReadDataSet.Copy
                                        '-------------------- ↑データ読込↑ --------------------

                                        '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↑↑↑↑↑固有処理記述部↑↑↑↑↑ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

                                    Catch ex As Exception

                                        'Excel エラーフラグを有効にする
                                        xlErrorFlag = True

                                        'エラーを渡す
                                        Throw ex

                                    Finally

                                        If Not xlRange Is Nothing Then
                                            'Excel レンジ 解放
                                            System.Runtime.InteropServices.Marshal.ReleaseComObject(xlRange)
                                        End If

                                    End Try

                                Finally

                                    If Not xlCells Is Nothing Then
                                        'Excel セルコレクション 解放
                                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlCells)
                                    End If

                                End Try

                            Finally

                                If Not xlSheet Is Nothing Then
                                    'Excel シート 解放
                                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlSheet)
                                End If

                            End Try

                        Finally

                            If Not xlSheets Is Nothing Then
                                'Excel シートコレクション 解放
                                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlSheets)
                            End If

                        End Try

                    Finally

                        If Not xlBook Is Nothing Then
                            Try
                                'ブックを閉じる
                                xlBook.Close()
                            Finally
                                'Excel ブック 解放
                                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlBook)
                            End Try
                        End If

                    End Try

                Finally

                    If Not xlBooks Is Nothing Then
                        'Excel ブックコレクション 解放
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlBooks)
                    End If

                End Try

            Finally

                If Not xlApplication Is Nothing Then
                    Try
                        'Excel 本体 警告再開
                        xlApplication.DisplayAlerts = True

                        'Excel 本体 画面描画再開
                        xlApplication.ScreenUpdating = True

                        'Excel 本体 終了
                        xlApplication.Quit()
                    Finally
                        'Excel 本体 解放
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApplication)
                    End Try
                End If

            End Try

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↑↑↑↑↑Excel読込処理↑↑↑↑↑ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'ワークファイルの存在チェック
            If (System.IO.File.Exists(D_WorkFileFullPathFileName)) Then
                'ワークファイルを削除する
                System.IO.File.Delete(D_WorkFileFullPathFileName)
            End If
            '解放
            If Not IsNothing(D_ReadDataRow) Then
                D_ReadDataRow = Nothing
            End If
            If Not IsNothing(D_ReadDataColumn) Then
                D_ReadDataColumn.Dispose()
                D_ReadDataColumn = Nothing
            End If
            Call Utl_RDB.FNC_DPS_TBL(D_ReadDataTable)
            Call Utl_RDB.FNC_DPS_DAT(D_ReadDataSet)
        End Try

EXIT_FUNCTION:
        FNC_READ_EXCEL = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel明細有効行検査
    '*
    '*	引数	：P_ReadExcelData Excel 読込データ
    '*			：P_ValidExcelData Excel 有効行データ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel明細有効行検査
    ''' </summary>
    ''' <param name="P_ReadExcelData">Excel 読込データ</param>
    ''' <param name="P_ValidExcelData">Excel 有効行データ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_CHECK_EXCEL_VALID _
    ( _
     ByVal P_ReadExcelData As DataSet _
     , ByRef P_ValidExcelData() As DataRow _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'フィルター
        Dim D_Filter As String = Nothing
        'ソート
        Dim D_Sort As String = Nothing

        Try
            'フィルターを設定
            For D_Loop1 = 0 To P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Columns.Count - 1
                Select Case D_Loop1
                    Case ENM_DetailItemName.NO _
                     , ENM_DetailItemName.Excel_行番号
                        '対象外の列の場合
                        Continue For
                End Select
                '何らかの入力が有る条件を作成
                If Not String.IsNullOrEmpty(D_Filter) Then
                    D_Filter &= " OR "
                End If
                D_Filter &= _
                 String.Format _
                 ( _
                  "{0}<>''" _
                  , P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Columns(D_Loop1).ColumnName _
                 )
            Next

            'ソートを設定
            D_Sort = ENM_DetailItemName.Excel_行番号.ToString()

            '有効行データを設定
            P_ValidExcelData = P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Select(D_Filter, D_Sort)

            'フィルターを設定
            D_Filter = String.Empty

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally

        End Try

EXIT_FUNCTION:
        FNC_CHECK_EXCEL_VALID = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excelヘッダー検査
    '*
    '*	引数	：P_ReadExcelData Excel 読込データ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excelヘッダー検査
    ''' </summary>
    ''' <param name="P_ReadExcelData">Excel 読込データ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_CHECK_EXCEL_HEADER _
    ( _
     ByVal P_ReadExcelData As DataSet _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'エラーフラグ
        Dim D_ErrorFlag As Boolean = False
        'アイテムインデックス
        Dim D_ItemIndex As Integer
        'アイテム数
        Dim D_ItemCount As Integer
        'Excel ヘッダー項目名
        Dim D_HeaderItemName As ENM_HeaderItemName
        'Excel 入力規則パターン
        Dim D_ValidationPattern As ENM_ValidationPattern
        'ループカウンタ1
        Dim D_Loop1 As Integer
        '値
        Dim D_Values() As String
        'エラーコントロール
        Dim D_ErrorControl As Control
        'エラーコントロール
        Dim D_ErrorLabel As Control
        'エラーメッセージヘッド
        Dim D_ErrorMessageHead As String
        'エラーメッセージ
        Dim D_ErrorMessage() As String
        'ストアドプロシージャ名
        Dim D_StoredProcedureName As String
        'パラメータ数
        Dim D_ParameterCount As Integer
        'パラメータ名
        Dim D_ParameterName() As String
        'パラメータ値
        Dim D_ParameterValue() As String
        '検査用データテーブル
        Dim D_CheckDataTable As DataTable = Nothing
        '検査用データロー
        Dim D_CheckDataRow() As DataRow = Nothing

        Try

            Try

                'エラーコントロールを設定
                D_ErrorControl = Me.TXT_Excel_Book
                D_ErrorLabel = Me.LBL_Excel_Book
                'エラーメッセージヘッドを設定
                D_ErrorMessageHead = frm_CS_TN001_U01.C_ExcelErrorMessageHead

                '-------------------- ↓.NET側でのチェック↓ --------------------
                'アイテム数を設定
                D_ItemCount = System.Enum.GetValues(GetType(ENM_HeaderItemName)).Length
                'ループで各項目を一括処理
                For D_ItemIndex = 0 To D_ItemCount - 1
                    'Excel ヘッダー項目名を設定
                    D_HeaderItemName = D_ItemIndex
                    'Excel 入力規則パターンを設定
                    Select Case D_ItemIndex
                        Case ENM_HeaderItemName.棚卸NO
                            D_ValidationPattern = ENM_ValidationPattern.棚卸NO
                        Case ENM_HeaderItemName.棚卸日
                            D_ValidationPattern = ENM_ValidationPattern.棚卸日
                        Case ENM_HeaderItemName.在庫場所CD
                            D_ValidationPattern = ENM_ValidationPattern.在庫場所CD
                        Case Else
                            Continue For
                    End Select

                    'Excel入力規則検査
                    ReDim D_Values(0)
                    ReDim D_ErrorMessage(-1)
                    D_Values(0) = P_ReadExcelData.Tables(ENM_ReadExcelData.ヘッダー部).Rows(0).Item(D_ItemIndex)
                    If Not Me.FNC_CHECK_EXCEL_VALIDATION(D_ValidationPattern, D_Values(0), D_ErrorMessage) Then
                        For D_Loop1 = 0 To D_ErrorMessage.Length - 1
                            D_Values(0) = String.Format("{0}{1} ⇒ {2}", D_ErrorMessageHead, D_HeaderItemName.ToString(), D_ErrorMessage(D_Loop1))
                            Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_Values(0))
                        Next
                        'エラーフラグを設定
                        D_ErrorFlag = True
                    End If
                Next

                '明細読込判定
                ReDim D_Values(0)
                If P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Rows.Count.Equals(0) Then
                    D_Values(0) = _
                     String.Format _
                     ( _
                      "{0}明細を読込出来ません。Excel列「{1}」、Excel行「{2}」以降が有効値か確認して下さい。" _
                      , D_ErrorMessageHead _
                      , P_ReadExcelData.Tables(ENM_ReadExcelData.構造).Rows(0).Item(ENM_DesignItemName.入力判定列名) _
                      , P_ReadExcelData.Tables(ENM_ReadExcelData.構造).Rows(0).Item(ENM_DesignItemName.明細行番号_開始) _
                     )
                    Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_Values(0))
                    'エラーフラグを設定
                    D_ErrorFlag = True
                End If

                If P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Rows.Count.CompareTo(0) > 0 Then
                    '明細行が有る場合

                    'Excel明細有効行検査
                    Call Me.FNC_CHECK_EXCEL_VALID(P_ReadExcelData, D_CheckDataRow)

                    'Excel明細有効行判定
                    ReDim D_Values(0)
                    If D_CheckDataRow.Length.Equals(0) Then
                        D_Values(0) = _
                        String.Format _
                         ( _
                          "{0}明細に有効行がありません。Excel行「{1}」以降に有効値を入力して下さい。" _
                          , D_ErrorMessageHead _
                          , P_ReadExcelData.Tables(ENM_ReadExcelData.構造).Rows(0).Item(ENM_DesignItemName.明細行番号_開始) _
                         )
                        Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_Values(0))
                        'エラーフラグを設定
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑.NET側でのチェック↑ --------------------

                If D_ErrorFlag Then
                    'エラーが有る場合

                    '下記の各検査は、上記の各検査が正常であるのが前提の為、この時点で異常終了とする。
                    Exit Try
                End If

                '-------------------- ↓SQL Server側でのチェック↓ --------------------
                'ストアドプロシージャ名を設定
                D_StoredProcedureName = "SPC_CS_TN001_U01_CHK01"
                'パラメータ数を設定
                D_ParameterCount = 3

                'パラメータ名を設定
                ReDim D_ParameterName(D_ParameterCount - 1)
                'D_ParameterName(0) = "@P_INVENTORY_NO"
                'D_ParameterName(1) = "@P_INVENTORY_DAY"
                'D_ParameterName(2) = "@P_STOCK_BACD"

                'パラメータ値を設定
                ReDim D_ParameterValue(D_ParameterCount - 1)
                With P_ReadExcelData.Tables(ENM_ReadExcelData.ヘッダー部).Rows(0)
                    D_ParameterValue(0) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.棚卸NO), ENM_VLD_VAL_PTN.数字型, True)
                    D_ParameterValue(1) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.棚卸日), ENM_VLD_VAL_PTN.文字型, True)
                    D_ParameterValue(2) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.在庫場所CD), ENM_VLD_VAL_PTN.文字型, True)
                End With

                'SQL文を設定
                Me.D_SQL = Me.FNC_MAKE_STORED(D_StoredProcedureName, D_ParameterCount, D_ParameterName, D_ParameterValue)

                'データ取得
                D_CheckDataTable = Utl_RDB.FNC_GET_TBL(Me.D_SQL)

                If Not D_CheckDataTable.Rows.Count.Equals(0) Then
                    '異常終了

                    'エラーフラグを設定
                    D_ErrorFlag = True
                End If
                '-------------------- ↑SQL Server側でのチェック↑ --------------------
            Finally

            End Try

            If D_ErrorFlag Then
                'エラーが有る場合

                'エラー表示
                Call Me.FNC_DISPLAY_ERROR(False, D_CheckDataTable, D_ErrorFlag)
            Else
                'エラーが無い場合

                '戻り値を設定
                D_Return = True
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '解放
            If Not IsNothing(D_CheckDataRow) Then
                D_CheckDataRow = Nothing
            End If
            Call Utl_RDB.FNC_DPS_TBL(D_CheckDataTable)
        End Try

EXIT_FUNCTION:
        FNC_CHECK_EXCEL_HEADER = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel明細検査 ※取込処理を含む。
    '*
    '*	引数	：P_ReadExcelData Excel 読込データ
    '*			：P_ErrorExcelData Excel エラーデータ
    '*			：P_ImportCount Excel 取込件数
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel明細検査 ※取込処理を含む。
    ''' </summary>
    ''' <param name="P_ReadExcelData">Excel 読込データ</param>
    ''' <param name="P_ErrorExcelData">Excel エラーデータ</param>
    ''' <param name="P_ImportCount">Excel 取込件数</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_CHECK_EXCEL_DETAIL _
    ( _
     ByVal P_ReadExcelData As DataSet _
     , ByRef P_ErrorExcelData As DataSet _
     , ByRef P_ImportCount As Integer _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'エラーフラグ
        Dim D_ErrorFlag As Boolean = False
        '行エラーフラグ
        Dim D_RowErrorFlag As Boolean = False
        'アイテムインデックス
        Dim D_ItemIndex As Integer
        'アイテム数
        Dim D_ItemCount As Integer
        'Excel 明細項目名
        Dim D_DetailItemName As ENM_DetailItemName
        'Excel 入力規則パターン
        Dim D_ValidationPattern As ENM_ValidationPattern
        'Excel 行番号
        Dim D_ExcelRowNo As Decimal
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'ループカウンタ2
        Dim D_Loop2 As Integer
        '値
        Dim D_Values() As String
        'エラーコントロール
        Dim D_ErrorControl As Control
        'エラーメッセージヘッド
        Dim D_ErrorMessageHead As String
        'エラーメッセージ
        Dim D_ErrorMessage() As String
        'ストアドプロシージャ名
        Dim D_StoredProcedureName As String
        'パラメータ数
        Dim D_ParameterCount As Integer
        'パラメータ名
        Dim D_ParameterName() As String
        'パラメータ値
        Dim D_ParameterValue() As String
        'フィルター
        Dim D_Filter As String
        'ソート
        Dim D_Sort As String
        '更新用データセット
        Dim D_UpdateDataSet As DataSet = Nothing
        '更新用データテーブル
        Dim D_UpdateDataTable As DataTable = Nothing
        '検査用データテーブル
        Dim D_CheckDataTable As DataTable = Nothing
        '検査用データロー
        Dim D_CheckDataRow() As DataRow = Nothing
        'エラー用データセット
        Dim D_ErrorDataSet As DataSet = Nothing
        'エラー用データテーブル1
        Dim D_ErrorDataTable1 As DataTable = Nothing
        'エラー用データカラム
        Dim D_ErrorDataColumn As DataColumn = Nothing
        'エラー用データロー
        Dim D_ErrorDataRow As DataRow = Nothing
        'エラー項目名1
        Dim D_ErrorItemName1() As String = Nothing
        '有効データ
        Dim D_ValidData As DataTable = Nothing

        Try

            '-------------------- ↓エラー用データ構造作成↓ --------------------
            'データセットをインスタンス化
            D_ErrorDataSet = New DataSet

            'パターン1
            With Nothing

                'データテーブルをインスタンス化
                D_ErrorDataTable1 = New DataTable(ENM_ErrorExcelData.パターン1.ToString())

                'エラー項目名1を取得
                D_ErrorItemName1 = System.Enum.GetNames(GetType(ENM_ErrorItemName1))

                '列設定
                For D_Loop1 = 0 To D_ErrorItemName1.Length - 1
                    If D_Loop1.Equals(ENM_ErrorItemName1.Excel_行番号) _
                    OrElse D_Loop1.Equals(ENM_ErrorItemName1.並び順) Then
                        'データカラムをインスタンス化 Decimal
                        D_ErrorDataColumn = New DataColumn(D_ErrorItemName1(D_Loop1), GetType(System.Decimal))
                    Else
                        'データカラムをインスタンス化 String
                        D_ErrorDataColumn = New DataColumn(D_ErrorItemName1(D_Loop1), GetType(System.String))
                    End If
                    'データテーブルに列を追加
                    D_ErrorDataTable1.Columns.Add(D_ErrorDataColumn)
                Next

            End With
            '-------------------- ↑エラー用データ構造作成↑ --------------------

            'エラーコントロールを設定
            D_ErrorControl = Me.TXT_Excel_Book
            'エラーメッセージヘッドを設定
            D_ErrorMessageHead = frm_CS_TN001_U01.C_ExcelErrorMessageHead

            '有効データの構造作成
            D_ValidData = P_ReadExcelData.Tables(ENM_ReadExcelData.明細部).Clone

            'Excel明細有効行検査
            Call Me.FNC_CHECK_EXCEL_VALID(P_ReadExcelData, D_CheckDataRow)

            Try

                '-------------------- ↓.NET側でのチェック↓ --------------------
                For D_Loop1 = 0 To D_CheckDataRow.Length - 1

                    '行エラーフラグを初期化
                    D_RowErrorFlag = False

                    'Excel 行番号を設定
                    D_ExcelRowNo = D_CheckDataRow(D_Loop1).Item(ENM_DetailItemName.Excel_行番号)

                    'アイテム数を設定
                    D_ItemCount = System.Enum.GetValues(GetType(ENM_DetailItemName)).Length
                    'ループで各項目を一括処理
                    For D_ItemIndex = 0 To D_ItemCount - 1
                        'Excel 明細項目名を設定
                        D_DetailItemName = D_ItemIndex
                        'Excel 入力規則パターンを設定
                        Select Case D_ItemIndex

                            Case ENM_DetailItemName.商品CD
                                D_ValidationPattern = ENM_ValidationPattern.商品CD
                            Case ENM_DetailItemName.サイズ
                                D_ValidationPattern = ENM_ValidationPattern.サイズ
                            Case ENM_DetailItemName.色
                                D_ValidationPattern = ENM_ValidationPattern.色
                                '
                            Case ENM_DetailItemName.入庫数 _
                               , ENM_DetailItemName.出庫数 _
                               , ENM_DetailItemName.調整数 _
                               , ENM_DetailItemName.在庫数
                                D_ValidationPattern = ENM_ValidationPattern.各数量
                            Case Else
                                Continue For
                        End Select

                        'Excel入力規則検査
                        ReDim D_Values(0)
                        ReDim D_ErrorMessage(-1)
                        D_Values(0) = D_CheckDataRow(D_Loop1).Item(D_ItemIndex)
                        If Not Me.FNC_CHECK_EXCEL_VALIDATION(D_ValidationPattern, D_Values(0), D_ErrorMessage) Then
                            For D_Loop2 = 0 To D_ErrorMessage.Length - 1
                                '新規行
                                D_ErrorDataRow = D_ErrorDataTable1.NewRow
                                '各値設定
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) = D_ExcelRowNo
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名) = D_DetailItemName.ToString()
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.エラー内容) = D_ErrorMessage(D_Loop2)
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.セル名) = _
                                String.Format _
                                ( _
                                 "{0}{1}" _
                                 , P_ReadExcelData.Tables(ENM_ReadExcelData.明細部_列名).Rows(0).Item(D_DetailItemName) _
                                 , D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) _
                                )
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.並び順) = Me.FNC_GET_DetailItemNameSort(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名))
                                'データテーブルへ行を追加
                                D_ErrorDataTable1.Rows.Add(D_ErrorDataRow)
                            Next
                            'エラーフラグを設定
                            D_ErrorFlag = True
                            '行エラーフラグを設定
                            D_RowErrorFlag = True
                        End If
                    Next

                    With Nothing
                        '「品目CD」が未入力 AND 「LOT番号」 OR 「各数量」のいずれかに入力が有る場合
                        '「商品CD」が未入力 AND　「各数量」のいずれかに入力がある場合
                        Dim D_Result = _
                        From D_Item In D_CheckDataRow _
                        Where _
                        (D_Item.Item(ENM_DetailItemName.Excel_行番号).Equals(D_ExcelRowNo)) _
                        AndAlso (D_Item.Item(ENM_DetailItemName.商品CD).Equals(String.Empty)) _
                        AndAlso _
                        ( _
                                (Not D_Item.Item(ENM_DetailItemName.入庫数).Equals(String.Empty)) _
                         OrElse (Not D_Item.Item(ENM_DetailItemName.出庫数).Equals(String.Empty)) _
                         OrElse (Not D_Item.Item(ENM_DetailItemName.調整数).Equals(String.Empty)) _
                         OrElse (Not D_Item.Item(ENM_DetailItemName.在庫数).Equals(String.Empty)) _
                        )

                        If D_Result.Count.CompareTo(0) > 0 Then
                            '新規行
                            D_ErrorDataRow = D_ErrorDataTable1.NewRow
                            '各値設定
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) = D_ExcelRowNo
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名) = ENM_DetailItemName.商品CD.ToString()
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.エラー内容) = "未入力です！"
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.セル名) = _
                            String.Format _
                            ( _
                             "{0}{1}" _
                             , P_ReadExcelData.Tables(ENM_ReadExcelData.明細部_列名).Rows(0).Item(ENM_DetailItemName.商品CD) _
                             , D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) _
                            )
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.並び順) = Me.FNC_GET_DetailItemNameSort(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名))
                            'データテーブルへ行を追加
                            D_ErrorDataTable1.Rows.Add(D_ErrorDataRow)
                            'エラーフラグを設定
                            D_ErrorFlag = True
                            '行エラーフラグを設定
                            D_RowErrorFlag = True
                        End If
                    End With

                    With Nothing
                        '「在庫数」が未入力の場合
                        Dim D_Result = _
                        From D_Item In D_CheckDataRow _
                        Where _
                        (D_Item.Item(ENM_DetailItemName.Excel_行番号).Equals(D_ExcelRowNo)) _
                        AndAlso (D_Item.Item(ENM_DetailItemName.在庫数).Equals(String.Empty))

                        If D_Result.Count.CompareTo(0) > 0 Then
                            '新規行
                            D_ErrorDataRow = D_ErrorDataTable1.NewRow
                            '各値設定
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) = D_ExcelRowNo
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名) = ENM_DetailItemName.在庫数.ToString()
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.エラー内容) = "未入力です！"
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.セル名) = _
                            String.Format _
                            ( _
                             "{0}{1}" _
                             , P_ReadExcelData.Tables(ENM_ReadExcelData.明細部_列名).Rows(0).Item(ENM_DetailItemName.在庫数) _
                             , D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) _
                            )
                            D_ErrorDataRow.Item(ENM_ErrorItemName1.並び順) = Me.FNC_GET_DetailItemNameSort(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名))
                            'データテーブルへ行を追加
                            D_ErrorDataTable1.Rows.Add(D_ErrorDataRow)
                            'エラーフラグを設定
                            D_ErrorFlag = True
                            '行エラーフラグを設定
                            D_RowErrorFlag = True
                        End If
                    End With

                    If Not D_RowErrorFlag Then
                        '行エラーが無い場合

                        '有効データに追加
                        D_ValidData.Rows.Add(D_CheckDataRow(D_Loop1).ItemArray)
                    End If

                Next

                With Nothing
                    'グループ化データ1
                    '商品CDが「""」以外で、商品CD＋サイズ＋色でグループ化。
                    Dim D_GroupData1 = _
                     From D_Item In D_CheckDataRow _
                     Where (Not D_Item.Item(ENM_DetailItemName.商品CD).Equals(String.Empty)) _
                     Order By _
                         D_Item.Item(ENM_DetailItemName.商品CD) Ascending _
                     , D_Item.Item(ENM_DetailItemName.サイズ) Ascending _
                     , D_Item.Item(ENM_DetailItemName.色) Ascending _
                     Group By _
                     D_Code1 = D_Item.Item(ENM_DetailItemName.商品CD) _
                     , D_Code2 = D_Item.Item(ENM_DetailItemName.サイズ) _
                     , D_Code3 = D_Item.Item(ENM_DetailItemName.色) _
                     Into D_Group = Group

                    'グループ化データ1で重複検査
                    For D_Loop1 = 0 To D_GroupData1.Count - 1
                        If D_GroupData1.ElementAt(D_Loop1).D_Group.Count.CompareTo(1) > 0 Then
                            'グループ毎に複数レコードある場合

                            For D_Loop2 = 0 To D_GroupData1.ElementAt(D_Loop1).D_Group.Count - 1
                                '新規行
                                D_ErrorDataRow = D_ErrorDataTable1.NewRow
                                '各値設定
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) = D_GroupData1.ElementAt(D_Loop1).D_Group(D_Loop2).Item(ENM_DetailItemName.Excel_行番号)
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名) = String.Empty
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.エラー内容) = "同一の品目CDが複数存在します！"
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.セル名) = String.Empty
                                D_ErrorDataRow.Item(ENM_ErrorItemName1.並び順) = Me.FNC_GET_DetailItemNameSort(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名))
                                'データテーブルへ行を追加
                                D_ErrorDataTable1.Rows.Add(D_ErrorDataRow)
                                'エラーフラグを設定
                                D_ErrorFlag = True
                            Next
                        End If
                    Next
                End With
                '-------------------- ↑.NET側でのチェック↑ --------------------

                '-------------------- ↓SQL Server側でのチェック↓ --------------------
                'ストアドプロシージャ名を設定
                D_StoredProcedureName = "SPC_CS_TN001_U01"
                'パラメータ数を設定
                D_ParameterCount = 15 'ユーザー名部分パラメータが二つ
                'パラメータ名を設定
                ReDim D_ParameterName(D_ParameterCount - 1)
                D_ParameterName(0) = "@P_処理ユーザーCD"
                D_ParameterName(1) = "@P_処理プログラムID"
                '--
                D_ParameterName(2) = "@P_既存エラーフラグ"
                '--
                D_ParameterName(3) = "@P_棚卸NO"
                D_ParameterName(4) = "@P_棚卸日"
                D_ParameterName(5) = "@P_在庫場所CD"
                '--
                D_ParameterName(6) = "@PD1_件数"
                D_ParameterName(7) = "@PD1_行番号"
                D_ParameterName(8) = "@PD1_商品CD"
                D_ParameterName(9) = "@PD1_サイズ"
                D_ParameterName(10) = "@PD1_色"
                '--
                D_ParameterName(11) = "@PD1_申告入庫数"
                D_ParameterName(12) = "@PD1_申告出庫数"
                D_ParameterName(13) = "@PD1_申告調整数"
                D_ParameterName(14) = "@PD1_申告棚卸数"
                '
                'パラメータ値を設定
                ReDim D_ParameterValue(D_ParameterCount - 1)
                With P_ReadExcelData.Tables(ENM_ReadExcelData.ヘッダー部).Rows(0)
                    D_ParameterValue(0) = Utl_COM.FNC_UPD_USR
                    D_ParameterValue(1) = String.Format("'{0}'", Me.D_PRG_ID)
                    D_ParameterValue(2) = D_ErrorFlag
                    D_ParameterValue(3) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.棚卸NO), ENM_VLD_VAL_PTN.数字型, True)
                    D_ParameterValue(4) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.棚卸日), ENM_VLD_VAL_PTN.文字型, True)
                    D_ParameterValue(5) = Me.FNC_MAKE_SQL_VALUE(.Item(ENM_HeaderItemName.在庫場所CD), ENM_VLD_VAL_PTN.文字型, True)
                End With
                D_ParameterValue(6) = D_ValidData.Rows.Count
                For D_Loop1 = 0 To D_ValidData.Rows.Count - 1
                    With D_ValidData.Rows(D_Loop1)
                        D_ParameterValue(7) &= .Item(ENM_DetailItemName.Excel_行番号).ToString.PadRight(10)
                        '
                        D_ParameterValue(8) &= .Item(ENM_DetailItemName.商品CD).ToString.PadRight(6)
                        D_ParameterValue(9) &= .Item(ENM_DetailItemName.サイズ).ToString.PadRight(2)
                        D_ParameterValue(10) &= .Item(ENM_DetailItemName.色).ToString.PadRight(2)
                        '
                        D_ParameterValue(11) &= .Item(ENM_DetailItemName.入庫数).ToString.PadRight(15)
                        D_ParameterValue(12) &= .Item(ENM_DetailItemName.出庫数).ToString.PadRight(15)
                        D_ParameterValue(13) &= .Item(ENM_DetailItemName.調整数).ToString.PadRight(15)
                        D_ParameterValue(14) &= .Item(ENM_DetailItemName.在庫数).ToString.PadRight(15)
                    End With
                Next
                For D_Loop1 = 7 To 14 Step 1
                    D_ParameterValue(D_Loop1) = Me.FNC_MAKE_SQL_VALUE(D_ParameterValue(D_Loop1), ENM_VLD_VAL_PTN.文字型, False)
                Next

                'SQL文を設定
                Me.D_SQL = Me.FNC_MAKE_STORED(D_StoredProcedureName, D_ParameterCount, D_ParameterName, D_ParameterValue)

                'データ取込＆データ取得
                D_UpdateDataSet = Utl_RDB.FNC_GET_DAT(Me.D_SQL)

                '更新結果のテーブルをコピー
                D_UpdateDataTable = D_UpdateDataSet.Tables(0).Copy

                If Not D_UpdateDataTable.Rows.Count.Equals(0) Then
                    '異常終了

                    '検査用データテーブルの構造作成
                    D_CheckDataTable = D_UpdateDataTable.Clone

                    '行NOを「0」にフィルター。 = ウィンドウに表示するエラーにフィルター。
                    D_Filter = _
                    String.Format _
                    ( _
                     "{0}={1} AND {2}=0" _
                     , ENM_SqlErrorItemName.id.ToString() _
                     , frm_CS_TN001_U01.C_ErrorIDExcel _
                     , ENM_SqlErrorItemName.row_NO.ToString() _
                    )
                    D_Sort = ENM_SqlErrorItemName.row_NO.ToString()
                    D_CheckDataRow = D_UpdateDataTable.Select(D_Filter, D_Sort)
                    For D_Loop1 = 0 To D_CheckDataRow.Length - 1
                        'ウィンドウに表示するエラーが有る場合

                        '検査用データテーブルに追加
                        D_CheckDataTable.Rows.Add(D_CheckDataRow(D_Loop1).ItemArray)
                    Next

                    '行NOを「0」以外にフィルター。 = Excelエラーファイルに出力するエラーにフィルター。
                    D_Filter = _
                    String.Format _
                    ( _
                     "{0}={1} AND {2}<>0" _
                     , ENM_SqlErrorItemName.id.ToString() _
                     , frm_CS_TN001_U01.C_ErrorIDExcel _
                     , ENM_SqlErrorItemName.row_NO.ToString() _
                    )
                    D_Sort = ENM_SqlErrorItemName.row_NO.ToString()
                    D_CheckDataRow = D_UpdateDataTable.Select(D_Filter, D_Sort)
                    For D_Loop1 = 0 To D_CheckDataRow.Length - 1
                        'Excelエラーファイルに出力するエラーが有る場合

                        '新規行
                        D_ErrorDataRow = D_ErrorDataTable1.NewRow
                        '各値設定
                        D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) = D_CheckDataRow(D_Loop1).Item(ENM_SqlErrorItemName.row_NO)
                        D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名) = D_CheckDataRow(D_Loop1).Item(ENM_SqlErrorItemName.Excel_ITEM_NAME)
                        D_ErrorDataRow.Item(ENM_ErrorItemName1.エラー内容) = D_CheckDataRow(D_Loop1).Item(ENM_SqlErrorItemName.message)
                        D_ErrorDataRow.Item(ENM_ErrorItemName1.セル名) = _
                        String.Format _
                        ( _
                         "{0}{1}" _
                         , P_ReadExcelData.Tables(ENM_ReadExcelData.明細部_列名).Rows(0).Item(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名)) _
                         , D_ErrorDataRow.Item(ENM_ErrorItemName1.Excel_行番号) _
                        )
                        D_ErrorDataRow.Item(ENM_ErrorItemName1.並び順) = Me.FNC_GET_DetailItemNameSort(D_ErrorDataRow.Item(ENM_ErrorItemName1.項目名))
                        'データテーブルへ行を追加
                        D_ErrorDataTable1.Rows.Add(D_ErrorDataRow)
                    Next

                    'エラーフラグを設定
                    D_ErrorFlag = True
                End If
                '-------------------- ↑SQL Server側でのチェック↑ --------------------
            Finally

            End Try

            '-------------------- ↓エラー用データ構造作成↓ --------------------
            'データセットへテーブルを追加
            D_ErrorDataSet.Tables.Add(D_ErrorDataTable1)

            'エラーデータを設定
            P_ErrorExcelData = D_ErrorDataSet.Copy
            '-------------------- ↑エラー用データ構造作成↑ --------------------

            If D_ErrorFlag Then
                'エラーが有る場合

                '取込件数を設定
                P_ImportCount = 0

                'エラー表示
                Call Me.FNC_DISPLAY_ERROR(False, D_CheckDataTable, False)
            Else
                'エラーが無い場合

                '取込件数を設定
                P_ImportCount = D_ValidData.Rows.Count

                '戻り値を設定
                D_Return = True
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '解放
            Call Utl_RDB.FNC_DPS_DAT(D_UpdateDataSet)
            Call Utl_RDB.FNC_DPS_TBL(D_UpdateDataTable)
            If Not IsNothing(D_CheckDataRow) Then
                D_CheckDataRow = Nothing
            End If
            Call Utl_RDB.FNC_DPS_TBL(D_CheckDataTable)
            If Not IsNothing(D_ErrorDataRow) Then
                D_ErrorDataRow = Nothing
            End If
            If Not IsNothing(D_ErrorDataColumn) Then
                D_ErrorDataColumn.Dispose()
                D_ErrorDataColumn = Nothing
            End If
            Call Utl_RDB.FNC_DPS_TBL(D_ErrorDataTable1)
            Call Utl_RDB.FNC_DPS_DAT(D_ErrorDataSet)
            Call Utl_RDB.FNC_DPS_TBL(D_ValidData)
        End Try

EXIT_FUNCTION:
        FNC_CHECK_EXCEL_DETAIL = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel入力規則検査
    '*
    '*	引数	：P_ValidationPattern 入力規則パターン
    '*			：P_Value 値
    '*			：P_ErrorMessage エラーメッセージ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel入力規則検査
    ''' </summary>
    ''' <param name="P_ValidationPattern">入力規則パターン</param>
    ''' <param name="P_Value">値</param>
    ''' <param name="P_ErrorMessage">エラーメッセージ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_CHECK_EXCEL_VALIDATION _
    ( _
     ByVal P_ValidationPattern As ENM_ValidationPattern _
     , ByVal P_Value As String _
     , ByRef P_ErrorMessage() As String _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'エラーフラグ
        Dim D_ErrorFlag As Boolean = False
        '値
        Dim D_Values() As String

        Try
            Try
                '-------------------- ↓未入力判定↓ --------------------
                If String.IsNullOrEmpty(P_Value) Then
                    '当メソッドは、あくまで入力規則検査（入力値に対して検査）の為、未入力は正常とする。

                    '正常終了
                    Exit Try
                End If
                '-------------------- ↑未入力判定↑ --------------------

                '-------------------- ↓半角判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
                OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
                OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
                OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
                OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
                Then
                    If Not xlCommon.FNC_IsZenkakuHankaku(P_Value, False) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = "全て半角ではありません！"
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑半角判定↑ --------------------

                '-------------------- ↓スペース存在判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
                OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
                OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
                Then
                    If xlCommon.FNC_IsInSpace(P_Value) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = "スペースが含まれています！"
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑スペース存在判定↑ --------------------

                '-------------------- ↓改行存在判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
                OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
                OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
                OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
                OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
                Then
                    If xlCommon.FNC_IsInLineFeed(P_Value) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = "改行が含まれています！"
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑改行存在判定↑ --------------------

                If D_ErrorFlag Then
                    'エラーが有る場合

                    '下記の各検査は、上記の各検査が正常であるのが前提の為、この時点で異常終了とする。
                    Exit Try
                End If

                '-------------------- ↓文字列長さ判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
                OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
                OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
                Then
                    ReDim D_Values(0)
                    Select Case P_ValidationPattern
                        Case ENM_ValidationPattern.在庫場所CD
                            D_Values(0) = "3"
                        Case ENM_ValidationPattern.商品CD
                            D_Values(0) = "6"
                        Case ENM_ValidationPattern.サイズ
                            D_Values(0) = "2"
                        Case ENM_ValidationPattern.色
                            D_Values(0) = "2"
                    End Select
                    If Not xlCommon.FNC_IsStringLength(P_Value, D_Values(0), False, xlCommon.ENM_Operator.以下) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("桁数が{0}桁以内ではありません！", D_Values(0))
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑文字列長さ判定↑ --------------------

                '-------------------- ↓数字型判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
                OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
                Then
                    If Not Decimal.TryParse(P_Value, Nothing) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = "数字型ではありません！"
                        D_ErrorFlag = True
                    Else
                        '-------------------- ↓小数点桁数判定↓ --------------------
                        If _
                        P_ValidationPattern = ENM_ValidationPattern.各数量 _
                        Then
                            ReDim D_Values(0)
                            D_Values(0) = "4"
                            If Not xlCommon.FNC_IsDecimalPointLength(P_Value, D_Values(0), xlCommon.ENM_Operator.以下) Then
                                'エラー処理
                                ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                                P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("小数点が{0}桁以内ではありません！", D_Values(0))
                                D_ErrorFlag = True
                            End If
                        End If
                        '-------------------- ↑小数点桁数判定↑ --------------------

                        '-------------------- ↓数値範囲内判定↓ --------------------
                        If _
                        P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
                        OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
                        Then
                            ReDim D_Values(1)
                            Select Case P_ValidationPattern
                                Case ENM_ValidationPattern.棚卸NO
                                    D_Values(0) = "1"
                                    D_Values(1) = Integer.MaxValue
                                Case ENM_ValidationPattern.各数量
                                    D_Values(0) = "-999999999.9999"
                                    D_Values(1) = "999999999.9999"
                            End Select
                            If Not xlCommon.FNC_IsNumericRange(P_Value, D_Values(0), D_Values(1), False) Then
                                'エラー処理
                                ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                                P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("{0}以上、{1}以下ではありません！", D_Values(0), D_Values(1))
                                D_ErrorFlag = True
                            End If
                        End If
                        '-------------------- ↑数値範囲内判定↑ --------------------
                    End If
                End If
                '-------------------- ↑数字型判定↑ --------------------

                '-------------------- ↓日付型判定↓ --------------------
                If _
                P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
                Then
                    If Not Date.TryParse(P_Value, Nothing) Then
                        'エラー処理
                        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
                        P_ErrorMessage(P_ErrorMessage.Length - 1) = "日付型ではありません！"
                        D_ErrorFlag = True
                    End If
                End If
                '-------------------- ↑日付型判定↑ --------------------
            Finally

            End Try

            If Not D_ErrorFlag Then
                'エラーが無い場合

                '戻り値を設定
                D_Return = True
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_CHECK_EXCEL_VALIDATION = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：Excelエラー出力処理
    '*
    '*	引数	：P_ReadFileFullPathFileName 読込ファイルフルパスファイル名
    '*			：P_ReadExcelData Excel 読込データ
    '*			：P_ErrorExcelData Excel エラーデータ
    '*			：P_FullPathFileName フルパスファイル名
    '*			：P_ErrorVisibleFlag エラー可視フラグ（True：表示有効、False：表示無効）
    '*			：P_ErrorOutputFlag エラー出力フラグ（要素数は、エラーパターン数による。）
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excelエラー出力処理
    ''' </summary>
    ''' <param name="P_ReadFileFullPathFileName">読込ファイルフルパスファイル名</param>
    ''' <param name="P_ReadExcelData">Excel 読込データ</param>
    ''' <param name="P_ErrorExcelData">Excel エラーデータ</param>
    ''' <param name="P_FullPathFileName">フルパスファイル名</param>
    ''' <param name="P_ErrorVisibleFlag">エラー可視フラグ（True：表示有効、False：表示無効）</param>
    ''' <param name="P_ErrorOutputFlag">エラー出力フラグ（要素数は、エラーパターン数による。）</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_OUTPUT_EXCEL_ERROR _
    ( _
     ByVal P_ReadFileFullPathFileName As String _
     , ByVal P_ReadExcelData As DataSet _
     , ByVal P_ErrorExcelData As DataSet _
     , ByVal P_FullPathFileName As String _
     , ByVal P_ErrorVisibleFlag As Boolean _
     , ByVal P_ErrorOutputFlag() As Boolean _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        'Dim D_Loop1 As Integer
        'ループカウンタ2
        'Dim D_Loop2 As Integer
        '値
        Dim D_Values() As String

        '---------- ↓ファイル関連↓ ----------
        'ワークファイルフルパスファイル名
        Dim D_WorkFileFullPathFileName As String = String.Empty
        '---------- ↑ファイル関連↑ ----------

        '---------- ↓Data 処理用ワーク↓ ----------
        'グループインデックス
        Dim D_GroupIndex As Integer = 0
        '列インデックス
        Dim D_ColumnIndex As Integer = 0
        '行インデックス
        Dim D_RowIndex As Integer = 0
        '---------- ↑Data 処理用ワーク↑ ----------

        '---------- ↓Excel 処理用ワーク↓ ----------
        'Excel エラーフラグ（下記の処理で、例外が発生した場合、有効とする。）
        Dim xlErrorFlag As Boolean = False
        'Excel 定数値
        Dim xlConst() As Integer = Nothing
        'Excel アクティブシート番号
        Dim xlActiveSheetNo As Integer = 0
        'Excel アクティブ行番号
        Dim xlActiveRowNo As Integer = 0
        'Excel セル名
        Dim xlCellName As String = String.Empty
        'Excel セルに使用する式
        Dim xlCellEquation As String = String.Empty
        'Excel セル値
        Dim xlCellValue As String = String.Empty
        'Excel 表示倍率自動調整最小値
        Const xlAutoZoomMin As Decimal = 70
        'Excel 表示倍率自動調整最大値
        Const xlAutoZoomMax As Decimal = 100
        '作成日時
        Dim xlCreateDate As String = String.Format("エラー作成日時 {0}", Now.ToString("yyyy/MM/dd HH:mm:ss"))
        '---------- ↑Excel 処理用ワーク↑ ----------

        '---------- ↓Excel エラーパターン1 Excel行データ↓ ----------
        'Excel_行番号毎データ
        'Excel_行番号でグループ化。
        Dim xl1RowNoGroupData = _
         From D_Item In P_ErrorExcelData.Tables(ENM_ErrorExcelData.パターン1).Rows _
         Order By _
         CType(D_Item, DataRow).Item(ENM_ErrorItemName1.Excel_行番号) Ascending _
         , CType(D_Item, DataRow).Item(ENM_ErrorItemName1.並び順) Ascending _
         Group By _
         D_Code1 = CType(D_Item, DataRow).Item(ENM_ErrorItemName1.Excel_行番号) _
         Into D_Group = Group
        'エラー最大数
        Dim xl1ErrorMaxCount As Integer = _
        ( _
         From D_Item In xl1RowNoGroupData _
         Select D_Item.D_Group.Count _
        ) _
        .Max
        '---------- ↑Excel エラーパターン1 Excel行データ↑ ----------

        '---------- ↓Excel エラーパターン1 外観設定↓ ----------
        '読込領域とエラー領域の間の列名
        Dim xl1BetweenColumnName(0) As String
        'エラー列名（要素1：エラー数、要素2以降：エラー内容。）
        Dim xl1ErrorColumnName(xl1ErrorMaxCount) As String
        '標準フォント名
        Const xl1StandardFontName As String = "ＭＳ ゴシック"
        '標準フォントサイズ
        Const xl1StandardFontSize As Decimal = 10.0
        '垂直方向
        Const xl1VerticalAlignment As xlEnum_XlVAlign = xlEnum_XlVAlign.xlVAlignCenter
        '背景色 エラータイトル
        Const xl1BackColorErrorTitle As xlEnum_ColorIndex = xlEnum_ColorIndex.Rose
        'ウィンドウ枠固定セル名（「""」以外：そのセル名で設定、「""」：設定しない）
        Dim xl1FixCellName As String = String.Format("F{0}", 9)
        'ホームポジションセル名（「ウィンドウ枠固定セル名」を設定した場合はそのセル名。以外は、「"A1"」とする。）
        Dim xl1HomeCellName As String = IIf(Not xl1FixCellName.Equals(String.Empty), xl1FixCellName, "A1")
        '---------- ↑Excel エラーパターン1 外観設定↑ ----------

        Try
            'Excel作業領域設定
            If Not Me.FNC_SET_EXCEL_WORK_AREA _
            ( _
             P_ReadFileFullPathFileName _
             , D_WorkFileFullPathFileName _
            ) _
            Then
                '失敗した場合

                Exit Try
            End If

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓Excel読込処理↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

            'Excelのバージョンについて（バージョン：名前）
            '14.0：2010、12.0：2007、11.0：2003、10.0：2002、9.0：2000、8.0：97、7.0：95、5.0：5.0

            '「CreateObject("Excel.Application")」を用いた手法で実装する。

            'Excel 本体
            Dim xlApplication As Object = Nothing

            'COM オブジェクトの解放を保証するために Try ～ Finally を使用する
            Try

                'Excel 本体 起動
                xlApplication = CreateObject("Excel.Application")

                'Excel 本体 画面描画停止
                xlApplication.ScreenUpdating = False

                'Excel 本体 警告停止
                xlApplication.DisplayAlerts = False

                If Decimal.Parse(xlApplication.Version).CompareTo(10) >= 0 Then
                    'Excel 2002以降の場合

                    'Excel 本体 エラーチェック停止
                    xlApplication.ErrorCheckingOptions.BackgroundChecking = False
                End If

                'Excel ブックコレクション
                Dim xlBooks As Object = xlApplication.Workbooks

                Try

                    'Excel ブック
                    Dim xlBook As Object = xlBooks.Open(D_WorkFileFullPathFileName)

                    Try

                        'Excel シートコレクション
                        Dim xlSheets As Object = xlBook.Worksheets

                        Try

                            'Excel シート
                            Dim xlSheet As Object = Nothing

                            Try

                                'Excel セルコレクション
                                Dim xlCells As Object = Nothing

                                Try

                                    'Excel レンジ
                                    Dim xlRange As Object = Nothing

                                    Try

                                        '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓固有処理記述部↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

                                        '-------------------- ↓エラーパターン1↓ --------------------
                                        If P_ErrorOutputFlag(ENM_ErrorExcelData.パターン1) Then

                                            With P_ReadExcelData.Tables(ENM_ReadExcelData.構造).Rows(0)

                                                '-------------------- ↓シート全体設定（主に外観、書式）↓ --------------------
                                                'ブックの保護解除
                                                xlBook.Unprotect()

                                                'アクティブシート番号を設定
                                                xlActiveSheetNo = 1

                                                'Excel シートを設定
                                                xlSheet = xlSheets.Item(xlActiveSheetNo)

                                                'シートの保護解除
                                                xlSheet.Unprotect()

                                                'Excel セルコレクションを設定
                                                xlCells = xlSheet.Cells

                                                '現在のシートをアクティブにする
                                                xlSheet.Activate()

                                                For D_ColumnIndex = 0 To xl1BetweenColumnName.Length - 1
                                                    '読込領域とエラー領域の間の列名を設定
                                                    ReDim D_Values(2)
                                                    D_Values(0) = .Item(ENM_DesignItemName.読込領域外列番号_開始) + D_ColumnIndex
                                                    D_Values(1) = .Item(ENM_DesignItemName.読込領域外列番号_終了)
                                                    If Decimal.Parse(D_Values(0)).CompareTo(Decimal.Parse(D_Values(1))) <= 0 Then
                                                        '([読込領域外列番号_開始] + [設定する列])が[読込領域外列番号_終了]以内の場合
                                                        D_Values(2) = D_Values(0)
                                                    Else
                                                        '上記以外の場合
                                                        D_Values(2) = D_Values(1)
                                                    End If
                                                    xl1BetweenColumnName(D_ColumnIndex) = _
                                                    xlSheet.Columns.Item(Decimal.Parse(D_Values(2))) _
                                                    .Address(RowAbsolute:=False, ColumnAbsolute:=False)
                                                    xl1BetweenColumnName(D_ColumnIndex) = _
                                                    xl1BetweenColumnName(D_ColumnIndex) _
                                                    .Substring(0, xl1BetweenColumnName(D_ColumnIndex).IndexOf(":"))
                                                Next

                                                For D_ColumnIndex = 0 To xl1ErrorColumnName.Length - 1
                                                    'エラー列名を設定
                                                    ReDim D_Values(2)
                                                    D_Values(0) = .Item(ENM_DesignItemName.読込領域外列番号_開始) + xl1BetweenColumnName.Length + D_ColumnIndex
                                                    D_Values(1) = .Item(ENM_DesignItemName.読込領域外列番号_終了)
                                                    If Decimal.Parse(D_Values(0)).CompareTo(Decimal.Parse(D_Values(1))) <= 0 Then
                                                        '([読込領域外列番号_開始] + [読込領域とエラー領域の間の列数] + [設定する列])が[読込領域外列番号_終了]以内の場合
                                                        D_Values(2) = D_Values(0)
                                                    Else
                                                        '上記以外の場合
                                                        D_Values(2) = D_Values(1)
                                                    End If
                                                    xl1ErrorColumnName(D_ColumnIndex) = _
                                                    xlSheet.Columns.Item(Decimal.Parse(D_Values(2))) _
                                                    .Address(RowAbsolute:=False, ColumnAbsolute:=False)
                                                    xl1ErrorColumnName(D_ColumnIndex) = _
                                                    xl1ErrorColumnName(D_ColumnIndex) _
                                                    .Substring(0, xl1ErrorColumnName(D_ColumnIndex).IndexOf(":"))
                                                Next

                                                '読込領域外を削除
                                                'エラー情報を追記する上で、読込領域外に存在するかもしれないゴミを処分する。

                                                '列を削除
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}:{1}" _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_開始) _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Delete()

                                                '行を削除
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}:{1}" _
                                                 , .Item(ENM_DesignItemName.読込領域外行番号_開始) _
                                                 , .Item(ENM_DesignItemName.読込領域外行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Delete()

                                                '全体 セルのフォント
                                                xlCells.Font.Name = xl1StandardFontName
                                                xlCells.Font.Size = xl1StandardFontSize

                                                '全体 セルの垂直方向
                                                xlCells.VerticalAlignment = xl1VerticalAlignment

                                                For D_ColumnIndex = 0 To xl1BetweenColumnName.Length - 1
                                                    '列 読込領域とエラー領域の間の列 外観、書式
                                                    xlCellName = String.Format("{0}:{0}", xl1BetweenColumnName(D_ColumnIndex))
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.ColumnWidth = 1
                                                Next

                                                '列 エラー数 外観、書式
                                                xlCellName = String.Format("{0}:{0}", xl1ErrorColumnName(0))
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.ColumnWidth = 9
                                                xlRange.NumberFormatLocal = "0"

                                                For D_ColumnIndex = 1 To xl1ErrorColumnName.Length - 1
                                                    '列 エラー内容 外観、書式
                                                    xlCellName = String.Format("{0}:{0}", xl1ErrorColumnName(D_ColumnIndex))
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.ColumnWidth = 41
                                                    xlRange.NumberFormatLocal = "@"
                                                Next
                                                '-------------------- ↑シート全体設定（主に外観、書式）↑ --------------------

                                                '-------------------- ↓ページ設定↓ --------------------
                                                '要素1：上層部行番号_開始
                                                '要素2：明細タイトル行番号_終了
                                                ReDim D_Values(1)
                                                D_Values(0) = .Item(ENM_DesignItemName.上層部行番号_開始)
                                                D_Values(1) = .Item(ENM_DesignItemName.明細タイトル行番号_終了)

                                                With xlSheet.PageSetup
                                                    '用紙サイズ = A4
                                                    .PaperSize = xlEnum_XlPaperSize.xlPaperA4
                                                    '印刷の向き = 横
                                                    .Orientation = xlEnum_XlPageOrientation.xlLandscape
                                                    '行のタイトル
                                                    .PrintTitleRows = String.Format("${0}:${1}", D_Values(0), D_Values(1))
                                                    '左余白（センチ単位）
                                                    .LeftMargin = xlApplication.CentimetersToPoints(1)
                                                    '右余白（センチ単位）
                                                    .RightMargin = xlApplication.CentimetersToPoints(0.5)
                                                    '上余白（センチ単位）
                                                    .TopMargin = xlApplication.CentimetersToPoints(1)
                                                    '下余白（センチ単位）
                                                    .BottomMargin = xlApplication.CentimetersToPoints(0.5)
                                                    'ヘッダー余白（センチ単位）
                                                    .HeaderMargin = xlApplication.CentimetersToPoints(0.5)
                                                    'フッター余白（センチ単位）
                                                    .FooterMargin = xlApplication.CentimetersToPoints(0.5)
                                                    '拡大/縮小
                                                    .Zoom = False
                                                    '縦のページ数
                                                    xlSheet.PageSetup.FitToPagesTall = False
                                                    '横のページ数
                                                    xlSheet.PageSetup.FitToPagesWide = 1
                                                End With
                                                '-------------------- ↑ページ設定↑ --------------------

                                                '-------------------- ↓シート毎のヘッダー設定↓ --------------------
                                                '行 上層部（読込領域外部分） 外観、書式
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}{1}:{2}{3}" _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_開始) _
                                                 , .Item(ENM_DesignItemName.上層部行番号_開始) _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_終了) _
                                                 , .Item(ENM_DesignItemName.上層部行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.NumberFormatLocal = "@"
                                                xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignGeneral

                                                '行 明細タイトル（読込領域外部分） 外観、書式
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}{1}:{2}{3}" _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_開始) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_開始) _
                                                 , .Item(ENM_DesignItemName.読込領域外列名_終了) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.NumberFormatLocal = "@"
                                                xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignCenter

                                                '行 明細タイトル セルの結合
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                 "{0}{2}:{1}{2}" _
                                                 , xl1ErrorColumnName(LBound(xl1ErrorColumnName)) _
                                                 , xl1ErrorColumnName(UBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_終了 - 1) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.MergeCells = True

                                                'エラー作成日時
                                                xlCellName = String.Format("{0}{1}", xl1ErrorColumnName(0), .Item(ENM_DesignItemName.上層部行番号_終了) - 4)
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Value = xlCreateDate

                                                '列 エラータイトル
                                                xlCellName = String.Format("{0}{1}", xl1ErrorColumnName(0), .Item(ENM_DesignItemName.明細タイトル行番号_終了) - 1)
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Value = "エラー"

                                                '列 エラー数
                                                xlCellName = String.Format("{0}{1}", xl1ErrorColumnName(0), .Item(ENM_DesignItemName.明細タイトル行番号_終了))
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Value = "エラー数"

                                                For D_ColumnIndex = 1 To xl1ErrorColumnName.Length - 1
                                                    '列 エラー内容
                                                    xlCellName = String.Format("{0}{1}", xl1ErrorColumnName(D_ColumnIndex), .Item(ENM_DesignItemName.明細タイトル行番号_終了))
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = String.Format("エラー内容{0}", D_ColumnIndex)
                                                Next
                                                '-------------------- ↑シート毎のヘッダー設定↑ --------------------

                                                '-------------------- ↓シート毎の明細設定↓ --------------------
                                                'Excel_行番号毎に処理
                                                For D_GroupIndex = 0 To xl1RowNoGroupData.Count - 1

                                                    With xl1RowNoGroupData.ElementAt(D_GroupIndex)

                                                        'エラー数
                                                        xlCellName = _
                                                        String.Format _
                                                        ( _
                                                         "{0}{1}" _
                                                         , xl1ErrorColumnName(0) _
                                                         , .D_Code1 _
                                                        )
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = .D_Group.Count

                                                    End With

                                                    For D_RowIndex = 0 To xl1RowNoGroupData.ElementAt(D_GroupIndex).D_Group.Count - 1

                                                        With CType(xl1RowNoGroupData.ElementAt(D_GroupIndex).D_Group.ElementAt(D_RowIndex), DataRow)

                                                            '各エラー内容
                                                            xlCellName = _
                                                            String.Format _
                                                            ( _
                                                             "{0}{1}" _
                                                             , xl1ErrorColumnName(D_RowIndex + 1) _
                                                             , .Item(ENM_ErrorItemName1.Excel_行番号) _
                                                            )
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            ReDim D_Values(1)
                                                            D_Values(0) = .Item(ENM_ErrorItemName1.項目名)
                                                            D_Values(1) = .Item(ENM_ErrorItemName1.エラー内容)
                                                            If Not String.IsNullOrEmpty(D_Values(0)) Then
                                                                xlCellValue = String.Format("{0} ⇒ {1}", D_Values(0), D_Values(1))
                                                            Else
                                                                xlCellValue = D_Values(1)
                                                            End If
                                                            xlRange.Value = xlCellValue

                                                        End With

                                                    Next

                                                Next
                                                '-------------------- ↑シート毎の明細設定↑ --------------------

                                                '-------------------- ↓シート毎のフッター設定↓ --------------------
                                                '無し
                                                '-------------------- ↑シート毎のフッター設定↑ --------------------

                                                '-------------------- ↓シート全体設定（主に装飾関連）↓ --------------------
                                                'エラー領域 全体罫線
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                "{0}{1}:{2}{3}" _
                                                 , xl1ErrorColumnName(LBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_開始) _
                                                 , xl1ErrorColumnName(UBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Borders.LineStyle = xlEnum_XlLineStyle.xlContinuous
                                                xlRange.Borders.Weight = xlEnum_XlBorderWeight.xlThin

                                                '行 明細 内側水平罫線
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                "{0}{1}:{2}{3}" _
                                                 , xl1ErrorColumnName(LBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細行番号_開始) _
                                                 , xl1ErrorColumnName(UBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Borders.Item(xlEnum_XlBordersIndex.xlInsideHorizontal).LineStyle = xlEnum_XlLineStyle.xlContinuous
                                                xlRange.Borders.Item(xlEnum_XlBordersIndex.xlInsideHorizontal).Weight = xlEnum_XlBorderWeight.xlHairline

                                                '行 明細タイトル 背景色
                                                xlCellName = _
                                                String.Format _
                                                ( _
                                                "{0}{1}:{2}{3}" _
                                                 , xl1ErrorColumnName(LBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_開始) _
                                                 , xl1ErrorColumnName(UBound(xl1ErrorColumnName)) _
                                                 , .Item(ENM_DesignItemName.明細タイトル行番号_終了) _
                                                )
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Interior.ColorIndex = xl1BackColorErrorTitle

                                                '表示倍率自動調整（データがある一番左上と一番右下の範囲から）
                                                xlRange = xlSheet.UsedRange()
                                                xlRange.Select()
                                                xlApplication.WindowState = xlEnum_XlWindowState.xlMaximized
                                                xlApplication.ActiveWindow.Zoom = True
                                                If Decimal.Parse(xlApplication.ActiveWindow.Zoom).CompareTo(xlAutoZoomMin) < 0 Then
                                                    '表示倍率が指定最小値に満たない場合は、指定最小値にする。
                                                    xlApplication.ActiveWindow.Zoom = xlAutoZoomMin
                                                ElseIf Decimal.Parse(xlApplication.ActiveWindow.Zoom).CompareTo(xlAutoZoomMax) > 0 Then
                                                    '表示倍率が指定最大値を超える場合は、指定最大値にする。
                                                    xlApplication.ActiveWindow.Zoom = xlAutoZoomMax
                                                End If

                                                'ウィンドウ枠の固定解除
                                                If xlApplication.ActiveWindow.FreezePanes Then
                                                    xlApplication.ActiveWindow.FreezePanes = False
                                                End If
                                                'ウィンドウ枠の固定
                                                If Not xl1FixCellName.Equals(String.Empty) Then
                                                    xlCellName = xl1FixCellName
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Activate()
                                                    xlApplication.ActiveWindow.FreezePanes = True
                                                End If

                                                'ホームポジションに移動
                                                xlCellName = xl1HomeCellName
                                                xlRange = xlSheet.Range(xlCellName)
                                                xlRange.Select()

                                                'シートの保護
                                                xlSheet.Protect()

                                                'ブックの保護
                                                '構造：True、ウィンドウ：False
                                                xlBook.Protect(Structure:=True, Windows:=False)
                                                '-------------------- ↑シート全体設定（主に装飾関連）↑ --------------------

                                            End With

                                        End If
                                        '-------------------- ↑エラーパターン1↑ --------------------

                                        '-------------------- ↓共通↓ --------------------
                                        'アクティブシートを設定
                                        xlSheet = xlSheets.Item(1)
                                        '最初のシートをアクティブにする
                                        xlSheet.Activate()

                                        'Excelエラー保存判定
                                        If Not P_FullPathFileName.Equals(String.Empty) Then
                                            'フルパスファイル名を指定した場合

                                            'Excel ブック 保存
                                            '「SaveAs」の第2引数について（定数の値：定数の名前：定数の説明）
                                            '-4143：xlWorkbookNormal：ブックの標準
                                            '56：xlExcel8：Excel 2007以降で、Excel 97-2003 (.xls) 形式で保存する場合
                                            '43：xlExcel9795：Excel 2003以前の場合
                                            ReDim xlConst(0)
                                            If Decimal.Parse(xlApplication.Version).CompareTo(12) < 0 Then
                                                'Excel 2003以前の場合
                                                xlConst(0) = xlEnum_XlFileFormat.xlExcel9795
                                            Else
                                                'Excel 2007以降の場合
                                                xlConst(0) = xlEnum_XlFileFormat.xlExcel8
                                            End If
                                            xlBook.SaveAs(P_FullPathFileName, xlConst(0))
                                        End If

                                        'Excelエラー表示判定
                                        If P_ErrorVisibleFlag Then
                                            '有効の場合

                                            'Excelエラーを表示する
                                            xlApplication.Visible = True
                                        End If
                                        '-------------------- ↑共通↑ --------------------

                                        '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↑↑↑↑↑固有処理記述部↑↑↑↑↑ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

                                    Catch ex As Exception

                                        'Excel エラーフラグを有効にする
                                        xlErrorFlag = True

                                        'エラーを渡す
                                        Throw ex

                                    Finally

                                        If Not xlRange Is Nothing Then
                                            'Excel レンジ 解放
                                            System.Runtime.InteropServices.Marshal.ReleaseComObject(xlRange)
                                        End If

                                    End Try

                                Finally

                                    If Not xlCells Is Nothing Then
                                        'Excel セルコレクション 解放
                                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlCells)
                                    End If

                                End Try

                            Finally

                                If Not xlSheet Is Nothing Then
                                    'Excel シート 解放
                                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlSheet)
                                End If

                            End Try

                        Finally

                            If Not xlSheets Is Nothing Then
                                'Excel シートコレクション 解放
                                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlSheets)
                            End If

                        End Try

                    Finally

                        If Not xlBook Is Nothing Then
                            Try
                                If Not P_ErrorVisibleFlag _
                                OrElse xlErrorFlag Then
                                    'Excelエラーを表示しない場合
                                    'または Excelエラー作成中に失敗した場合

                                    'ブックを閉じる
                                    xlBook.Close()
                                End If
                            Finally
                                'Excel ブック 解放
                                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlBook)
                            End Try
                        End If

                    End Try

                Finally

                    If Not xlBooks Is Nothing Then
                        'Excel ブックコレクション 解放
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlBooks)
                    End If

                End Try

            Finally

                If Not xlApplication Is Nothing Then
                    Try
                        'Excel 本体 警告再開
                        xlApplication.DisplayAlerts = True

                        'Excel 本体 画面描画再開
                        xlApplication.ScreenUpdating = True

                        If Not P_ErrorVisibleFlag _
                        OrElse xlErrorFlag Then
                            'Excelエラーを表示しない場合
                            'または Excelエラー作成中に失敗した場合

                            'Excel 本体 終了
                            xlApplication.Quit()
                        End If
                    Finally
                        'Excel 本体 解放
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApplication)
                    End Try
                End If

            End Try

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↑↑↑↑↑Excel読込処理↑↑↑↑↑ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'ワークファイルの存在チェック
            If (System.IO.File.Exists(D_WorkFileFullPathFileName)) Then
                'ワークファイルを削除する
                System.IO.File.Delete(D_WorkFileFullPathFileName)
            End If
        End Try

EXIT_FUNCTION:
        FNC_OUTPUT_EXCEL_ERROR = D_Return
        Exit Function

    End Function

#End Region

#Region ""

    '*********************************************************************************************************
    '*
    '*	処理概要：CS_F502 棚卸帳簿明細ファイル 参照
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' PS_F502 棚卸帳簿明細ファイル 参照
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_CS_F502() As Boolean

        '戻り値
        Dim D_Return As Boolean = False

        Try
            'CS_F502 棚卸帳簿明細ファイル 参照
            Call Me.FNC_REF_CS_F502(Nothing)

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'Call Utl_RDB.FNC_DPS_TBL(D_DataTable)
        End Try

EXIT_FUNCTION:
        FNC_REF_CS_F502 = D_Return
        Exit Function
    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：CS_F502 棚卸帳簿明細ファイル 参照
    '*
    '*	引数	：P_GetCount 取得件数
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' CS_F502 棚卸帳簿明細ファイル 参照
    ''' </summary>
    ''' <param name="P_GetCount">取得件数</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_CS_F502(ByRef P_GetCount As Integer) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'データテーブル
        Dim D_DataTable As DataTable
        'ストアドプロシージャ名
        Dim D_StoredProcedureName As String
        'パラメータ数
        Dim D_ParameterCount As Integer
        'パラメータ名
        Dim D_ParameterName() As String
        'パラメータ値
        Dim D_ParameterValue() As String

        Try
            '取得件数を初期化
            P_GetCount = 0

            'ストアドプロシージャ名を設定
            D_StoredProcedureName = "SPC_CS_F502_INQ1"
            'パラメータ数を設定
            D_ParameterCount = 3
            ''パラメータ名を設定
            ReDim D_ParameterName(D_ParameterCount - 1)
            'パラメータ値を設定
            ReDim D_ParameterValue(D_ParameterCount - 1)
            D_ParameterValue(0) = Utl_RDB.FNC_SQL_VAL(Me.TXT_INVENTORY_DAY_FR)
            D_ParameterValue(1) = Utl_RDB.FNC_SQL_VAL(Me.TXT_INVENTORY_DAY_TO)
            D_ParameterValue(2) = Utl_RDB.FNC_SQL_VAL(Me.TXT_STOCK_BACD)


            'SQL文を設定
            Me.D_SQL = Me.FNC_MAKE_STORED(D_StoredProcedureName, D_ParameterCount, D_ParameterName, D_ParameterValue)

            'データ取得
            D_DataTable = Utl_RDB.FNC_GET_TBL(Me.D_SQL)

            '取得件数を設定
            P_GetCount = D_DataTable.Rows.Count

            'レイアウトロジック中断
            Me.SHT_明細.SuspendLayout()
            '
            If IsNothing(D_DataTable) OrElse D_DataTable.Rows.Count = 0 Then
                'データがない場合
                Me.SHT_明細.RowCount = 0

                'シートのクリア
                Call SUB_SHT_CLR(Me.SHT_明細)
            Else
                'データが存在する場合
                Me.SHT_明細.RowCount = D_DataTable.Rows.Count
                '
                'シートの初期化
                Call SUB_SHT_CLR(Me.SHT_明細)
                '
                For D_IDX = 0 To D_DataTable.Rows.Count - 1 Step 1
                    With D_DataTable.Rows(D_IDX)
                        SHT_明細.Rows(D_IDX).Item("DSP_NO").Value = .Item("ROW_NUM")
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_NO").Value = .Item("INVENTORY_NO")
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD").Value = CInt(Utl_COM.FNC_CNV_NUL(.Item("STOCK_BACD"), ""))

                        SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD_NAME").Value = .Item("STOCK_BA_NAME")
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_DAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_DAY"), Nothing), "yy/MM/dd")
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_DAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("TORIKOMI_DAY"), Nothing), "yy/MM/dd")
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_USER").Value = CInt(Utl_COM.FNC_CNV_NUL(.Item("TORIKOMI_USER"), ""))
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_USER_NAME").Value = .Item("TORIKOMI_USER_NAME")
                        ''
                    End With
                Next
            End If

            '戻り値を設定
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'Call Utl_RDB.FNC_DPS_TBL(D_DataTable)
            'レイアウトロジック再開
            SHT_明細.ResumeLayout()
        End Try

EXIT_FUNCTION:
        FNC_REF_CS_F502 = D_Return
        Exit Function

    End Function
#End Region
End Class