'****************************************************************************************************
'*
'* Summary         : 商品データ取込
'*
'* Create Date     : 2016/09/30
'* Author          : A263
'*
'* Last Update     : 2016/11/18
'* Updater         : ANS235
'* Updated Contents: 片側未取り込み時の不具合対応
'*
'* Last Update     : 2016/12/16
'* Updater         : ANS263
'* Updated Contents: 'をエスケープ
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
''' 商品データ取込
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M101_U01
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
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M104_U01"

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
    Private D_PRG_VER As String = "Ver.2016.12.16"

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
        CSV_ITEM_NAME = 5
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
            BTN_CSV1.Focus()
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

                'Case TXT_STOCK_BACD.Name
                '    Call SUB_REF_STOCK_BACD()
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
				Case Me.BTN_CSV1.Name, Me.BTN_CSV2.Name
					'CSV Book

					'ファイル選択
					Call Me.FNC_SELECT_FILE(D_Button.Name)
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
            'Call Me.FNC_SEARCH_TARGET()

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
            'Me.TXT_INVENTORY_DAY_FR.Value = D_DATE

            '--------------------------------------------------------
            '　CC_S101:コントロールCD  =   901(売掛年月) の
            '　コントロール値の年月の月末日を初期表示
            '--------------------------------------------------------
            '売掛年月の月末日を計算
            D_DATE = CDate(Format(Me.D_PC_S101.売掛処理年月, "yyyy/MM/") & "01").AddMonths(1).AddDays(-1)
            'Me.TXT_INVENTORY_DAY_TO.Value = D_DATE

            '-------------------------------------------
            ' 棚卸準備ファイル 参照
            '-------------------------------------------
            'Call Me.FNC_REF_CS_F502()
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
        'RemoveHandler TXT_STOCK_BACD.Leave, AddressOf TXT_Key_Leave
		RemoveHandler Me.BTN_CSV1.Click, AddressOf Me.BTN_Click
		RemoveHandler Me.BTN_CSV2.Click, AddressOf Me.BTN_Click
        '
    End Sub

    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        SUB_RMV_EVT()

        'AddHandler TXT_STOCK_BACD.Leave, AddressOf TXT_Key_Leave
		AddHandler Me.BTN_CSV1.Click, AddressOf Me.BTN_Click
		AddHandler Me.BTN_CSV2.Click, AddressOf Me.BTN_Click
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
            'Call SUB_MRS_INT(SHT_明細)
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
                BTN_CSV1.Focus()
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
                'Case TXT_STOCK_BACD.Name
                '    'CC_M010
                '    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD, D_SQL, False, Me.Name)
                '    '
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
                    'TXT_STOCK_BACD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    ''
                    'Call SUB_KEY_CLR()
                    'Call SUB_REF_STOCK_BACD()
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

#Region "CSV Item"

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
    ''' CSV 出力データ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_CSVData As Integer
        在庫報告入力表作成 = 0
    End Enum

    ''' <summary>
    ''' CSV 行区切り位置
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
    ''' CSV 入力規則パターン
    ''' </summary>
    ''' <remarks></remarks>
    Public Enum ENM_ValidationPattern As Integer
        すべての値
        '
        サイズ
        色
        品目区分
        '
    End Enum


    ''' <summary>
    ''' CSV 入力規則パラメータ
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
    ''' CSV レコード情報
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


#Region " CSVItemCode "

    ''' <summary>
    ''' CSV 読込データ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_ReadCSVData As Integer
        ヘッダー部 = 0
        ヘッダー部_セル名 = 1
        明細部 = 2
        明細部_列名 = 3
        構造 = 4
    End Enum

    ''' <summary>
    ''' CSV ヘッダー項目名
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
    ''' CSV 明細項目名
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' 最後は「CSV_行番号」を固定とする。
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
        CSV_行番号 = 9
    End Enum

    ''' <summary>
    ''' CSV 明細項目名ソート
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
    ''' CSV 構造項目名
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
    ''' CSV エラーデータ
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataSetのテーブル番号となる。
    ''' </remarks>
    Public Enum ENM_ErrorCSVData As Integer
        ''' <summary>
        ''' ENM_ErrorItemName1
        ''' CSV エラー項目名1と関連する。
        ''' </summary>
        ''' <remarks></remarks>
        パターン1 = 0
    End Enum

    ''' <summary>
    ''' CSV エラー項目名1
    ''' </summary>
    ''' <remarks>
    ''' 値が配列の要素番号
    ''' および DataColumnの列番号となる。
    ''' </remarks>
    Public Enum ENM_ErrorItemName1 As Integer
        CSV_行番号 = 0
        項目名 = 1
        エラー内容 = 2
        セル名 = 3
        並び順 = 4
    End Enum



#End Region


#Region "ファイル選択"

    '*********************************************************************************************************
    '*
    '*	処理概要：ファイル選択
    '*
	'*	引数	：1.ファンクション名
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 対象検索
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
	Private Function FNC_SELECT_FILE(ByVal P1 As String) As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'オープンファイルダイアログ
		Dim D_OpenFileDialog As OpenFileDialog = Nothing
		Dim D_TXT As GcTextBox = Nothing

		Try
			'初期化
			D_OpenFileDialog = New OpenFileDialog

			'ファイル選択
			With D_OpenFileDialog
				.DefaultExt = "csv"
				.Filter = "CSV Files (*.csv)|*.csv"
				.FilterIndex = 1
				.RestoreDirectory = True
				If D_OpenFileDialog.ShowDialog = System.Windows.Forms.DialogResult.OK Then
					Select Case P1
						Case Me.BTN_CSV1.Name
							D_TXT = Me.TXT_CSV1
						Case Me.BTN_CSV2.Name
							D_TXT = Me.TXT_CSV2
					End Select
					'
					D_TXT.Text = .FileName
					'フォーカス
					With D_TXT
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
        Dim D_Valid As Boolean = False

        Try
            '各値判定
            Select Case P1
                'Case Me.TXT_STOCK_BACD.Name
                '    D_Valid = Me.FNC_VALID_VALUE(P2, ENM_VLD_VAL_PTN.文字型, True)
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
    '*	処理概要：CSV 明細項目名ソート値取得
    '*
    '*	引数	：P_ItemName 対象項目名
    '*
    '*	戻り値	：取得値
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' CSV 明細項目名ソート値取得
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
		'エラーフラグ
        Dim D_ErrorFlag As Boolean = False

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

			If Me.CHK01.Checked = False And Me.CHK02.Checked = False Then
				Call Utl_Err.FNC_ERR_ADD(Me.CHK01, LBL_CSV1, "処理対象が選択されていません。")
				D_ErrorFlag = True
			End If

            If P1.Equals(ENM_SCR_CHK_PTN.実行) Then
				If CHK01.Checked Then
					If Me.TXT_CSV1.Text.Trim = "" _
					OrElse System.IO.File.Exists(Me.TXT_CSV1.Text) = False _
					Then
						Call Utl_Err.FNC_ERR_ADD(Me.TXT_CSV1, LBL_CSV1, "有効な取込ファイルを入力してください。")
						D_ErrorFlag = True
					End If
				End If
				If CHK02.Checked Then
					If Me.TXT_CSV2.Text.Trim = "" _
					OrElse System.IO.File.Exists(Me.TXT_CSV2.Text) = False _
					Then
						Call Utl_Err.FNC_ERR_ADD(Me.TXT_CSV2, LBL_CSV2, "有効な取込ファイルを入力してください。")
						D_ErrorFlag = True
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

		'***    変数の宣言
		'戻り値
		Dim D_Return As Boolean = False
		Dim D_ResultMessage As String = ""
		Dim D_MsgBoxStyle As MsgBoxStyle
		Dim strFileName As String = ""
		Dim strFileNameWkBase As String = My.Application.Info.DirectoryPath & "\Work"
		Dim strFileNameWk As String = ""
		Dim lngRecCnt As Long = 0
		Dim objDsData As System.Data.DataSet = New System.Data.DataSet
		Dim objDtData1 As System.Data.DataTable = Nothing
		Dim objDtData2 As System.Data.DataTable = Nothing
		Dim objDrData As System.Data.DataRow
		Dim strFlds() As String = Nothing
		Dim intFldsCnt As Integer = 0
		'
		Dim objFldVal As Object
		Dim strFldNm As String
		Dim strSql As String
		Dim strSql1 As String
		Dim strSql2 As String
		Dim strBSqlDat1() As System.Text.StringBuilder
		Dim strBSqlDat2() As System.Text.StringBuilder

		Try
			'ステータス表示
			Call Me.FNC_DISPLAY_STATUS("処理を開始しました。", True)

			'画面入力検査
			If Not Me.FNC_SCR_CHK(ENM_SCR_CHK_PTN.実行) Then
				Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
				Call Utl_Err.FNC_SHW_ERR(Me)
				Exit Try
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
				Call Me.FNC_DISPLAY_STATUS("CSVファイルを読込中です。", True)

				'
				If Not System.IO.Directory.Exists(strFileNameWkBase) Then
					System.IO.Directory.CreateDirectory(strFileNameWkBase)
				End If


				'商品マスタCSVの取り込み
				'
				strFileName = Me.TXT_CSV1.Text
				strFileNameWk = strFileNameWkBase & "\WK_" & Me.Name & System.IO.Path.GetFileNameWithoutExtension(strFileName) & "_" & Now.ToString("yyyyMMddHHmmss") & ".txt"
				'"商品CD"	,"サイズ"	,"色"	,"商品名"	,"サイズ名"	,"色名"	,"商品カナ"	,"商品略称"	,"伝票用品目名"	,"雑品目区分"	,"雑品目区分名"	,"製品区分"	,"製品区分名"	,"商品区分"	,"商品区分名"	,"在庫管理区分"	,"在庫管理区分名"	,"セット区分"	,"セット区分名"	,"原価解除区分"	,"原価解除区分名"	,"限度販売単価"	,"取引単位"	,"取引単価"	,"標準卸単価"	,"消費税区分"	,"消費税区分名"	,"消費税率1"	,"消費税率2開始日"	,"消費税率2"	,"仕入先CD"	,"仕入先名"	,"標準最小発注数量"	,"JICFS"	,"JANCD_6"	,"JANCD_13"	,"メーカ品番"	,"ブランド名"	,"メーカ規格1"	,"メーカ規格2"	,"メーカ分類CD"	,"カラ―呼称等"	,"小売単価"	,"単価構成数"	,"販売開始日"	,"販売停止日"	,"任意日付"	,"商品名2"	,"備考1"	,"備考2"	,"備考"	,"削除フラグ"	,"_sys_RowNum"
				strFlds = { _
						"商品CD", "サイズ", "色" _
						, "商品名", "サイズ名", "色名", "商品カナ", "商品略称", "伝票用品目名" _
						, "雑品目区分", "製品区分", "商品区分", "在庫管理区分", "セット区分", "原価解除区分" _
						, "限度販売単価", "取引単位", "取引単価", "標準卸単価" _
						, "消費税区分", "消費税率1", "消費税率2開始日", "消費税率2" _
						, "仕入先CD", "標準最小発注数量" _
						, "JICFS", "JANCD_6", "JANCD_13" _
						, "メーカ品番", "ブランド名" _
						, "メーカ規格1", "メーカ規格2", "メーカ分類CD", "カラ―呼称等" _
						, "小売単価", "単価構成数", "販売開始日", "販売停止日", "任意日付", "商品名2" _
						, "備考1", "備考2", "備考" _
						, "削除フラグ" _
						}
				intFldsCnt = strFlds.Length
				'
				strSql1 = ",0,'|'"
				For lngFldIdx As Long = 0 To intFldsCnt - 1
					strSql1 = strSql1 & ",'|'"
				Next lngFldIdx
				'
				If Me.CHK01.Checked Then
					'**	作業フォルダへの複製
					System.IO.File.Copy(strFileName, strFileNameWk, True)


					'**	ファイルの読込:Dataset
					objDsData = Nothing
					objDsData = New DataSet
					D_Return = Me.FNC_LOAD_CSV(objDsData, strFileNameWk)
					If D_Return = False Then
						'失敗
						Exit Try
					End If
					objDtData1 = objDsData.Tables(0).Copy
					'
					'*	列数のチェック
					For intIdx As Integer = 0 To strFlds.Length - 1
						If objDtData1.Columns.IndexOf(strFlds(intIdx)) < 0 Then
							D_Return = False
							D_MsgBoxStyle = MsgBoxStyle.Critical
							D_ResultMessage = Me.LBL_CSV1.Text & vbNewLine
							D_ResultMessage &= "このファイルはフォーマットが相違しています。" & System.Environment.NewLine
							D_ResultMessage &= "項目名:[" & strFlds(intIdx) & "]が、存在しません！" & System.Environment.NewLine
							Exit Try
						End If
					Next
					'
					'*	行数のチェック
					lngRecCnt = objDtData1.Rows.Count
					If lngRecCnt < 1 Then
						D_Return = False
						D_MsgBoxStyle = MsgBoxStyle.Critical
						D_ResultMessage = Me.LBL_CSV1.Text & vbNewLine _
										& "このファイルはデータが存在しません。"
						Exit Try
					End If

					'*	取込データの取得設定
					ReDim strBSqlDat1(intFldsCnt)
					For lngFldIdx As Long = 0 To intFldsCnt
						strBSqlDat1(lngFldIdx) = New System.Text.StringBuilder
					Next
					'
					For lngRowIdx As Long = 0 To lngRecCnt - 1
						objDrData = objDtData1.Rows(lngRowIdx)
						'
						'列
						strBSqlDat1(0).Append((lngRowIdx + 1).ToString & "|")
						For lngFldIdx As Long = 0 To intFldsCnt - 1
							'
							strFldNm = strFlds(lngFldIdx)
							'値を設定
							objFldVal = Utl_COM.FNC_CNV_NUL(objDrData.Item(strFldNm), "")
							'
							strBSqlDat1(lngFldIdx + 1).Append(CStr(objFldVal) & "|")
						Next lngFldIdx
					Next lngRowIdx
					'
					strSql1 = ""
					strSql1 &= "," & lngRecCnt.ToString
					For lngFldIdx As Long = 0 To intFldsCnt
						'
                        strSql1 &= "," & "'" & strBSqlDat1(lngFldIdx).ToString().Replace("'", "''") & "'" '20161216 a263
					Next lngFldIdx

					'*	作業ファイル削除
					System.IO.File.Delete(strFileNameWk)
				End If



				'商品カタログCSVの取り込み
				'
				strFileName = Me.TXT_CSV2.Text
				strFileNameWk = strFileNameWkBase & "\WK_" & Me.Name & System.IO.Path.GetFileNameWithoutExtension(strFileName) & "_" & Now.ToString("yyyyMMddHHmmss") & ".txt"
				'"商品CD	サイズ	カラー	項目区分	項目名称	項目値
				strFlds = { _
						"商品CD", "サイズ", "カラー", "項目区分", "項目値" _
						}
				intFldsCnt = strFlds.Length
				'
				strSql2 = ",0,'|'"
				For lngFldIdx As Long = 0 To intFldsCnt - 1
					strSql2 = strSql2 & ",'|'"
				Next lngFldIdx
				'
				If Me.CHK02.Checked Then
					'**	作業フォルダへの複製
					System.IO.File.Copy(strFileName, strFileNameWk, True)


					'**	ファイルの読込:Dataset
					objDsData = Nothing
					objDsData = New DataSet
					D_Return = Me.FNC_LOAD_CSV(objDsData, strFileNameWk)
					If D_Return = False Then
						'失敗
						Exit Try
					End If
					objDtData2 = objDsData.Tables(0).Copy
					'
					'*	列数のチェック
					For intIdx As Integer = 0 To strFlds.Length - 1
						If objDtData2.Columns.IndexOf(strFlds(intIdx)) < 0 Then
							D_Return = False
							D_MsgBoxStyle = MsgBoxStyle.Critical
							D_ResultMessage = Me.LBL_CSV2.Text & vbNewLine
							D_ResultMessage &= "このファイルはフォーマットが相違しています。" & System.Environment.NewLine
							D_ResultMessage &= "項目名:[" & strFlds(intIdx) & "]が、存在しません！" & System.Environment.NewLine
							Exit Try
						End If
					Next
					'
					'*	行数のチェック
					lngRecCnt = objDtData2.Rows.Count
					If lngRecCnt < 1 Then
						D_Return = False
						D_MsgBoxStyle = MsgBoxStyle.Critical
						D_ResultMessage = Me.LBL_CSV2.Text & vbNewLine _
										& "このファイルはデータが存在しません。"
						Exit Try
					End If

					'*	取込データの取得設定
					ReDim strBSqlDat2(intFldsCnt)
					For lngFldIdx As Long = 0 To intFldsCnt
						strBSqlDat2(lngFldIdx) = New System.Text.StringBuilder
					Next
					'
					For lngRowIdx As Long = 0 To lngRecCnt - 1
						objDrData = objDtData2.Rows(lngRowIdx)
						'
						'列
						strBSqlDat2(0).Append((lngRowIdx + 1).ToString & "|")
						For lngFldIdx As Long = 0 To intFldsCnt - 1
							'
							strFldNm = strFlds(lngFldIdx)
							'値を設定
							objFldVal = Utl_COM.FNC_CNV_NUL(objDrData.Item(strFldNm), "")
							'
							strBSqlDat2(lngFldIdx + 1).Append(CStr(objFldVal) & "|")
						Next lngFldIdx
					Next lngRowIdx
					'
					strSql2 = ""
					'strSql2 &= "," & lngRecCnt.ToString
					strSql2 &= "," & lngRecCnt.ToString
					For lngFldIdx As Long = 0 To intFldsCnt
						'
                        strSql2 = strSql2 & "," & "'" & strBSqlDat2(lngFldIdx).ToString().Replace("'", "''") & "'"  '20161216 a263
					Next lngFldIdx

					'*	作業ファイル削除
					System.IO.File.Delete(strFileNameWk)
				End If


				'***
				strSql = ""
				strSql = strSql & "SPC_CC_M101_U01_ACT1"
				strSql = strSql & " " & Utl_COM.FNC_UPD_USR
				strSql = strSql & "," & "'" & D_PRG_ID & "'"
				'
				'strSql = strSql & "," & strSql1
				strSql = strSql & " " & strSql1
				'strSql = strSql & "," & strSql2
				strSql = strSql & " " & strSql2


				'* データの更新/結果の参照
				'
				objDsData.Clear()
				objDsData = New DataSet
				Debug.Print(strSql)
				objDsData = Utl_RDB.FNC_GET_DAT(strSql)
				If objDsData.Tables(0).Rows.Count > 0 Then
					'
					D_ResultMessage = "取込処理はエラーの為、実行されませんでした。"
					'
					Call Utl_Err.FNC_ERR_INT()
					For lngRowIdx = 0 To objDsData.Tables(0).Rows.Count - 1 Step 1
						With objDsData.Tables(0).Rows(lngRowIdx)
							Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
						End With
					Next lngRowIdx
					'
					STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
					Call Utl_Err.FNC_SHW_ERR(Me)
					'
					'商品マスタCSVの取込エラーファイル作成
					If objDsData.Tables(1).Rows.Count > 0 Then
						strFileName = System.IO.Path.GetFileNameWithoutExtension(Me.TXT_CSV1.Text) & "エラー" & "_" & Now.ToString("yyyyMMddHHmmss") & ".csv"
						Call Common.UTL_RPT.FNC_SAV_CSV2("", objDsData.Tables(1), strFileName)
					End If
					'
					'商品カタログCSVの取込エラーファイル作成
					If objDsData.Tables(2).Rows.Count > 0 Then
						strFileName = System.IO.Path.GetFileNameWithoutExtension(Me.TXT_CSV2.Text) & "エラー" & "_" & Now.ToString("yyyyMMddHHmmss") & ".csv"
						Call Common.UTL_RPT.FNC_SAV_CSV2("", objDsData.Tables(2), strFileName)
					End If
					'
					Exit Try
				End If








			Catch ex As Exception
				D_MsgBoxStyle = MsgBoxStyle.Critical
				D_ResultMessage = "CSVファイル取込処理中に例外が発生しました。"
				'Call Utl_COM.FNC_ERR_RTN(ex)
				'Throw ex
			Finally

			End Try

			'ステータス表示
			Call Me.FNC_DISPLAY_STATUS("処理を終了しました。", True)

			If Not String.IsNullOrEmpty(D_ResultMessage) Then
				'結果メッセージを表示
				MsgBox(D_ResultMessage, D_MsgBoxStyle, "処理結果")
			Else
				MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
				STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
				'戻り値を設定
				D_Return = True
			End If



		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		Finally
			'ステータス表示
			Call Me.FNC_DISPLAY_STATUS(String.Empty, False)
			'解放
			Call Utl_RDB.FNC_DPS_DAT(objDsData)
			If IsNothing(objDtData1) = False Then
				objDtData1.Clear()
				objDtData1.Dispose()
				objDtData1 = Nothing
			End If
			If IsNothing(objDtData2) = False Then
				objDtData2.Clear()
				objDtData2.Dispose()
				objDtData2 = Nothing
			End If
		End Try



EXIT_FUNCTION:
		FNC_CMD_EXC = D_Return
		Exit Function

	End Function






	'*****************************************************************************************
	'*
	'*	処理概要
	'*          CSV形式読込
	'*
	'*	引数	:2
	'*          :ByRef robjDataSet                  データセット
	'*          :ByVal vstrFullPathAndFileName      読込するフルパス指定のファイル名
	'*
	'*  戻り値  :成功 or 失敗
	'*
	'*****************************************************************************************
	Public Function FNC_LOAD_CSV(ByRef robjDataSet As System.Data.DataSet, ByVal vstrFullPathAndFileName As String) As Boolean

		'戻り値
		Dim blnReturn As Boolean = False
		'ディレクトリ名
		Dim strDirectoryName As String = System.IO.Path.GetDirectoryName(vstrFullPathAndFileName)
		'ファイル名
		Dim strFileName As String = System.IO.Path.GetFileName(vstrFullPathAndFileName)
		'コネクションストリング
		Dim strConnectionString As String = "DRIVER={Microsoft Text Driver (*.txt; *.csv)};Extensions=*;DefaultDir=" & strDirectoryName
		'
		'Dim strConnectionString As String = "DRIVER=Microsoft Access Text Driver (*.txt, *.csv);Extensions=*;DefaultDir=" & strDirectoryName
		'コマンドテキスト
		Dim strCommandText As String = "SELECT * FROM " & strFileName

		'コネクション
		Dim objConnection As New System.Data.Odbc.OdbcConnection()
		'コマンド
		Dim objCommand As New System.Data.Odbc.OdbcCommand()
		'データアダプタ
		Dim objDataAdapter As New System.Data.Odbc.OdbcDataAdapter()

		Try

			'コネクションストリング
			objConnection.ConnectionString = strConnectionString

			'コネクションの設定
			objCommand.Connection = objConnection

			'CSVファイルを読み込むSQL文の設定
			objCommand.CommandText = strCommandText

			'データを取得する 
			objDataAdapter.SelectCommand = objCommand
			objDataAdapter.Fill(robjDataSet)

			'戻り値を設定
			blnReturn = True
		Catch ex As Exception

			Call Utl_COM.FNC_ERR_RTN(ex)

		Finally

			If Not (objConnection Is Nothing) Then
				objConnection.Close()
				objConnection.Dispose()
				objConnection = Nothing
			End If

			If Not (objCommand Is Nothing) Then
				objCommand.Dispose()
				objCommand = Nothing
			End If

			If Not (objDataAdapter Is Nothing) Then
				objDataAdapter.Dispose()
				objDataAdapter = Nothing
			End If

		End Try

		'戻り値を返す
		Return blnReturn

	End Function



	'*********************************************************************************************************
	'*
	'*	処理概要：CSV読込処理
	'*
	'*	引数	：P_ReadFileFullPathFileName 読込ファイルフルパスファイル名
	'*			：P_ReadCSVData CSV 読込データ
	'*
	'*	戻り値	：True.正常 , False.異常
	'*
	'*********************************************************************************************************
	''' <summary>
	''' CSV読込処理
	''' </summary>
	''' <param name="P_ReadFileFullPathFileName">読込ファイルフルパスファイル名</param>
	''' <returns>True.正常 , False.異常</returns>
	''' <remarks></remarks>
	Private Function FNC_READ_CSV _
	( _
	 ByVal P_ReadFileFullPathFileName As String _
	) _
	As String

		'戻り値
		Dim D_Return As String = ""
		'ループカウンタ1

		'---------- ↓ファイル関連↓ ----------
		'ワークファイルフルパスファイル名
		Dim D_WorkFileFullPathFileName As String = String.Empty
		'---------- ↑ファイル関連↑ ----------

		'---------- ↓読込データ 処理用ワーク↓ ----------
		Dim L_gyono As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_HINCD As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SIZE As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_COLOR As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_NAME As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SIZE_NAME As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_COLOR_NAME As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_NAMEKN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_NAME_R As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_NAME_DEN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_ZATU_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SEIHIN_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_HIN_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_STOCK_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SET_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_COST_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_LIMIT_UNISY_PRICE As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TORIHIKI_UNIT As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TORI_UNIT_PRICE As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_OROSHI_UNIT_PRICE As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TAX_KBN As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TAX_KBNNAME As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TAX_RATE1 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TAX_RATE2_DAY As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_TAX_RATE2 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SHIIRE_CD As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_ORDER_MINUNIT As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_JICFS As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_JANCD_6 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_JANCD_13 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_MAKER_HINCD As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_BRANCD_NAME As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_MAKER_SIZE1 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_MAKER_SIZE2 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_MAKER_BUNCD As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_COLOR_KOSHO As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_RETAIL_UNIT As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_UNIT_CONFIG As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SALES_ST_DAY As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_SALES_STOP_DAY As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_ANY_DAY As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_NAME2 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_BIKO_1 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_BIKO_2 As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_BIKO As System.Text.StringBuilder = New System.Text.StringBuilder("")
		Dim L_DEL_FLG As System.Text.StringBuilder = New System.Text.StringBuilder("")

		'読込用データセット
		'Dim D_ReadDataSet As DataSet = Nothing
		''読込用データテーブル
		'Dim D_ReadDataTable As DataTable = Nothing
		''読込用データカラム
		'Dim D_ReadDataColumn As DataColumn = Nothing
		''読込用データロー
		'Dim D_ReadDataRow As DataRow = Nothing
		'---------- ↑読込データ 処理用ワーク↑ ----------

		'---------- ↓CSV 処理用ワーク↓ ----------

		'---------- ↑CSV 在庫報告書取込 読込設定↑ ----------

		'Dim L_SR As System.IO.StreamReader = New System.IO.StreamReader(P_ReadFileFullPathFileName)

		'Dim L_BUF As String = L_SR.ReadLine()
		Dim L_tfp As New FileIO.TextFieldParser(P_ReadFileFullPathFileName, System.Text.Encoding.GetEncoding(932))
		'フィールドが文字で区切られているとする
		'デフォルトでDelimitedなので、必要なし
		L_tfp.TextFieldType = FileIO.FieldType.Delimited
		'区切り文字を,とする
		L_tfp.Delimiters = New String() {","}
		'フィールドを"で囲み、改行文字、区切り文字を含めることができるか
		'デフォルトでtrueなので、必要なし
		L_tfp.HasFieldsEnclosedInQuotes = True
		'フィールドの前後からスペースを削除する
		'デフォルトでtrueなので、必要なし
		L_tfp.TrimWhiteSpace = True
		Dim L_IDX As Integer = 1
		L_tfp.ReadFields()
		While Not L_tfp.EndOfData
			'フィールドを読み込む
			Dim fields As String() = L_tfp.ReadFields()

			If fields.Length < 1 Then
				GoTo EXIT_FUNCTION
			End If
			L_gyono.Append(L_IDX.ToString & "|")
			L_HINCD.Append(Microsoft.VisualBasic.Right("000000" & fields(0), 6) & "|")
			L_SIZE.Append(If(IsNumeric(fields(1)), Microsoft.VisualBasic.Right("000000" & fields(1), 2), fields(1)) & "|")
			L_COLOR.Append(If(IsNumeric(fields(2)), Microsoft.VisualBasic.Right("000000" & fields(2), 2), fields(2)) & "|")

			L_NAME.Append(fields(3)).Append("|")
			L_SIZE_NAME.Append(fields(4)).Append("|")
			L_COLOR_NAME.Append(fields(5)).Append("|")
			L_NAMEKN.Append(fields(6)).Append("|")
			L_NAME_R.Append(fields(7)).Append("|")
			L_NAME_DEN.Append(fields(8)).Append("|")
			L_ZATU_KBN.Append(fields(9)).Append("|")
			L_SEIHIN_KBN.Append(fields(11)).Append("|")
			L_HIN_KBN.Append(fields(13)).Append("|")
			L_STOCK_KBN.Append(fields(15)).Append("|")
			L_SET_KBN.Append(fields(17)).Append("|")
			L_COST_KBN.Append(fields(19)).Append("|")
			L_LIMIT_UNISY_PRICE.Append(fields(21)).Append("|")
			L_TORIHIKI_UNIT.Append(fields(22)).Append("|")
			L_TORI_UNIT_PRICE.Append(fields(23)).Append("|")
			L_OROSHI_UNIT_PRICE.Append(fields(24)).Append("|")
			L_TAX_KBN.Append(fields(25)).Append("|")
			'L_TAX_KBNNAME.Append(fields(21)).Append("|")                      
			L_TAX_RATE1.Append(fields(27)).Append("|")
			L_TAX_RATE2_DAY.Append(fields(28)).Append("|")
			L_TAX_RATE2.Append(fields(29)).Append("|")
			L_SHIIRE_CD.Append(fields(30)).Append("|")
			L_ORDER_MINUNIT.Append(fields(32)).Append("|")
			L_JICFS.Append(fields(33)).Append("|")
			L_JANCD_6.Append(fields(34)).Append("|")
			L_JANCD_13.Append(fields(35)).Append("|")
			L_MAKER_HINCD.Append(fields(36)).Append("|")
			L_BRANCD_NAME.Append(fields(37)).Append("|")
			L_MAKER_SIZE1.Append(fields(38)).Append("|")
			L_MAKER_SIZE2.Append(fields(39)).Append("|")
			L_MAKER_BUNCD.Append(fields(40)).Append("|")
			L_COLOR_KOSHO.Append(fields(41)).Append("|")
			L_RETAIL_UNIT.Append(fields(42)).Append("|")
			L_UNIT_CONFIG.Append(fields(43)).Append("|")
			L_SALES_ST_DAY.Append(fields(44)).Append("|")
			L_SALES_STOP_DAY.Append(fields(45)).Append("|")
			L_ANY_DAY.Append(fields(46)).Append("|")
			L_NAME2.Append(fields(47)).Append("|")
			L_BIKO_1.Append(fields(48)).Append("|")
			L_BIKO_2.Append(fields(49)).Append("|")
			L_BIKO.Append(fields(50)).Append("|")
			L_DEL_FLG.Append(fields(51)).Append("|")

			L_IDX += 1
			'保存
			'csvRecords.Add(fields)
		End While

		'後始末
		L_tfp.Close()
		If L_IDX > 1 Then
			D_Return = Utl_RDB.FNC_SQL_VAL(L_gyono.ToString) & "," & _
			Utl_RDB.FNC_SQL_VAL(L_HINCD.ToString) & "," & _
			Utl_RDB.FNC_SQL_VAL(L_SIZE.ToString) & "," & _
			Utl_RDB.FNC_SQL_VAL(L_COLOR.ToString) & "," & _
			Utl_RDB.FNC_SQL_VAL(L_gyono.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_HINCD.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SIZE.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_COLOR.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_NAME.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SIZE_NAME.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_COLOR_NAME.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_NAMEKN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_NAME_R.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_NAME_DEN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_ZATU_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SEIHIN_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_HIN_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_STOCK_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SET_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_COST_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_LIMIT_UNISY_PRICE.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TORIHIKI_UNIT.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TORI_UNIT_PRICE.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_OROSHI_UNIT_PRICE.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TAX_KBN.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TAX_RATE1.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TAX_RATE2_DAY.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_TAX_RATE2.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SHIIRE_CD.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_ORDER_MINUNIT.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_JICFS.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_JANCD_6.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_JANCD_13.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_MAKER_HINCD.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_BRANCD_NAME.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_MAKER_SIZE1.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_MAKER_SIZE2.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_MAKER_BUNCD.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_COLOR_KOSHO.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_RETAIL_UNIT.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_UNIT_CONFIG.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SALES_ST_DAY.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_SALES_STOP_DAY.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_ANY_DAY.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_NAME2.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_BIKO_1.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_BIKO_2.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_BIKO.ToString) & "," & _
			  Utl_RDB.FNC_SQL_VAL(L_DEL_FLG.ToString)

		End If

EXIT_FUNCTION:
		FNC_READ_CSV = D_Return
		Exit Function

	End Function

	'*********************************************************************************************************
	'*
	'*	処理概要：CSV明細有効行検査
	'*
	'*	引数	：P_ReadCSVData CSV 読込データ
	'*			：P_ValidCSVData CSV 有効行データ
	'*
	'*	戻り値	：True.正常 , False.異常
	'*
	'*********************************************************************************************************
	''' <summary>
	''' CSV明細有効行検査
	''' </summary>
	''' <param name="P_ReadCSVData">CSV 読込データ</param>
	''' <param name="P_ValidCSVData">CSV 有効行データ</param>
	''' <returns>True.正常 , False.異常</returns>
	''' <remarks></remarks>
	Private Function FNC_CHECK_CSV_VALID _
	( _
	 ByVal P_ReadCSVData As DataSet _
	 , ByRef P_ValidCSVData() As DataRow _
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
			For D_Loop1 = 0 To P_ReadCSVData.Tables(ENM_ReadCSVData.明細部).Columns.Count - 1
				Select Case D_Loop1
					Case ENM_DetailItemName.NO _
					 , ENM_DetailItemName.CSV_行番号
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
				  , P_ReadCSVData.Tables(ENM_ReadCSVData.明細部).Columns(D_Loop1).ColumnName _
				 )
			Next

			'ソートを設定
			D_Sort = ENM_DetailItemName.CSV_行番号.ToString()

			'有効行データを設定
			P_ValidCSVData = P_ReadCSVData.Tables(ENM_ReadCSVData.明細部).Select(D_Filter, D_Sort)

			'フィルターを設定
			D_Filter = String.Empty

		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		Finally

		End Try

EXIT_FUNCTION:
		FNC_CHECK_CSV_VALID = D_Return
		Exit Function

	End Function

	'*********************************************************************************************************
	'*
	'*	処理概要：CSVヘッダー検査
	'*
	'*	引数	：P_ReadCSVData CSV 読込データ
	'*
	'*	戻り値	：True.正常 , False.異常
	'*
	'*********************************************************************************************************
	''' <summary>
	''' CSVヘッダー検査
	''' </summary>
	''' <param name="P_ReadCSVData">CSV 読込データ</param>
	''' <returns>True.正常 , False.異常</returns>
	''' <remarks></remarks>
	Private Function FNC_CHECK_CSV_HEADER _
	( _
	 ByVal P_ReadCSVData As DataSet _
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
		'CSV ヘッダー項目名
		Dim D_HeaderItemName As ENM_HeaderItemName
		'CSV 入力規則パターン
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
				D_ErrorControl = Me.TXT_CSV1
				D_ErrorLabel = Me.LBL_CSV1
				'エラーメッセージヘッドを設定
				D_ErrorMessageHead = ""

				'-------------------- ↓.NET側でのチェック↓ --------------------
				'アイテム数を設定
				D_ItemCount = System.Enum.GetValues(GetType(ENM_HeaderItemName)).Length
				'ループで各項目を一括処理
				For D_ItemIndex = 0 To D_ItemCount - 1
					'CSV ヘッダー項目名を設定
					D_HeaderItemName = D_ItemIndex

					'CSV入力規則検査
					ReDim D_Values(0)
					ReDim D_ErrorMessage(-1)
					D_Values(0) = P_ReadCSVData.Tables(ENM_ReadCSVData.ヘッダー部).Rows(0).Item(D_ItemIndex)
					If Not Me.FNC_CHECK_CSV_VALIDATION(D_ValidationPattern, D_Values(0), D_ErrorMessage) Then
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
				If P_ReadCSVData.Tables(ENM_ReadCSVData.明細部).Rows.Count.Equals(0) Then
					D_Values(0) = _
					 String.Format _
					 ( _
					  "{0}明細を読込出来ません。CSV列「{1}」、CSV行「{2}」以降が有効値か確認して下さい。" _
					  , D_ErrorMessageHead _
					  , P_ReadCSVData.Tables(ENM_ReadCSVData.構造).Rows(0).Item(ENM_DesignItemName.入力判定列名) _
					  , P_ReadCSVData.Tables(ENM_ReadCSVData.構造).Rows(0).Item(ENM_DesignItemName.明細行番号_開始) _
					 )
					Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabel, D_Values(0))
					'エラーフラグを設定
					D_ErrorFlag = True
				End If

				If P_ReadCSVData.Tables(ENM_ReadCSVData.明細部).Rows.Count.CompareTo(0) > 0 Then
					'明細行が有る場合

					'CSV明細有効行検査
					Call Me.FNC_CHECK_CSV_VALID(P_ReadCSVData, D_CheckDataRow)

					'CSV明細有効行判定
					ReDim D_Values(0)
					If D_CheckDataRow.Length.Equals(0) Then
						D_Values(0) = _
						String.Format _
						 ( _
						  "{0}明細に有効行がありません。CSV行「{1}」以降に有効値を入力して下さい。" _
						  , D_ErrorMessageHead _
						  , P_ReadCSVData.Tables(ENM_ReadCSVData.構造).Rows(0).Item(ENM_DesignItemName.明細行番号_開始) _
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
				D_StoredProcedureName = "SPC_CC_M104_U01_CHK01"
				'パラメータ数を設定
				D_ParameterCount = 3

				'パラメータ名を設定
				ReDim D_ParameterName(D_ParameterCount - 1)
				'D_ParameterName(0) = "@P_INVENTORY_NO"
				'D_ParameterName(1) = "@P_INVENTORY_DAY"
				'D_ParameterName(2) = "@P_STOCK_BACD"

				'パラメータ値を設定
				ReDim D_ParameterValue(D_ParameterCount - 1)
				With P_ReadCSVData.Tables(ENM_ReadCSVData.ヘッダー部).Rows(0)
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
				'Call Me.FNC_DISPLAY_ERROR(False, D_CheckDataTable, D_ErrorFlag)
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
		FNC_CHECK_CSV_HEADER = D_Return
		Exit Function

	End Function



	'*********************************************************************************************************
	'*
	'*	処理概要：CSV入力規則検査
	'*
	'*	引数	：P_ValidationPattern 入力規則パターン
	'*			：P_Value 値
	'*			：P_ErrorMessage エラーメッセージ
	'*
	'*	戻り値	：True.正常 , False.異常
	'*
	'*********************************************************************************************************
	''' <summary>
	''' CSV入力規則検査
	''' </summary>
	''' <param name="P_ValidationPattern">入力規則パターン</param>
	''' <param name="P_Value">値</param>
	''' <param name="P_ErrorMessage">エラーメッセージ</param>
	''' <returns>True.正常 , False.異常</returns>
	''' <remarks></remarks>
	Private Function FNC_CHECK_CSV_VALIDATION _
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
		'Dim D_Values() As String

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
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
				'Then
				'    If Not xlCommon.FNC_IsZenkakuHankaku(P_Value, False) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = "全て半角ではありません！"
				'        D_ErrorFlag = True
				'    End If
				'End If
				'-------------------- ↑半角判定↑ --------------------

				'-------------------- ↓スペース存在判定↓ --------------------
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'Then
				'    If xlCommon.FNC_IsInSpace(P_Value) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = "スペースが含まれています！"
				'        D_ErrorFlag = True
				'    End If
				'End If
				'-------------------- ↑スペース存在判定↑ --------------------

				'-------------------- ↓改行存在判定↓ --------------------
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'Then
				'    If xlCommon.FNC_IsInLineFeed(P_Value) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = "改行が含まれています！"
				'        D_ErrorFlag = True
				'    End If
				'End If
				'-------------------- ↑改行存在判定↑ --------------------

				If D_ErrorFlag Then
					'エラーが有る場合

					'下記の各検査は、上記の各検査が正常であるのが前提の為、この時点で異常終了とする。
					Exit Try
				End If

				'-------------------- ↓文字列長さ判定↓ --------------------
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.在庫場所CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.商品CD _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.サイズ _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.色 _
				'Then
				'    ReDim D_Values(0)
				'    Select Case P_ValidationPattern
				'        Case ENM_ValidationPattern.在庫場所CD
				'            D_Values(0) = "3"
				'        Case ENM_ValidationPattern.商品CD
				'            D_Values(0) = "6"
				'        Case ENM_ValidationPattern.サイズ
				'            D_Values(0) = "2"
				'        Case ENM_ValidationPattern.色
				'            D_Values(0) = "2"
				'    End Select
				'    If Not xlCommon.FNC_IsStringLength(P_Value, D_Values(0), False, xlCommon.ENM_Operator.以下) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("桁数が{0}桁以内ではありません！", D_Values(0))
				'        D_ErrorFlag = True
				'    End If
				'End If
				'-------------------- ↑文字列長さ判定↑ --------------------

				'-------------------- ↓数字型判定↓ --------------------
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
				'OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'Then
				'    If Not Decimal.TryParse(P_Value, Nothing) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = "数字型ではありません！"
				'        D_ErrorFlag = True
				'    Else
				'        '-------------------- ↓小数点桁数判定↓ --------------------
				'        If _
				'        P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'        Then
				'            ReDim D_Values(0)
				'            D_Values(0) = "4"
				'            If Not xlCommon.FNC_IsDecimalPointLength(P_Value, D_Values(0), xlCommon.ENM_Operator.以下) Then
				'                'エラー処理
				'                ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'                P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("小数点が{0}桁以内ではありません！", D_Values(0))
				'                D_ErrorFlag = True
				'            End If
				'        End If
				'        '-------------------- ↑小数点桁数判定↑ --------------------

				'        '-------------------- ↓数値範囲内判定↓ --------------------
				'        If _
				'        P_ValidationPattern = ENM_ValidationPattern.棚卸NO _
				'        OrElse P_ValidationPattern = ENM_ValidationPattern.各数量 _
				'        Then
				'            ReDim D_Values(1)
				'            Select Case P_ValidationPattern
				'                Case ENM_ValidationPattern.棚卸NO
				'                    D_Values(0) = "1"
				'                    D_Values(1) = Integer.MaxValue
				'                Case ENM_ValidationPattern.各数量
				'                    D_Values(0) = "-999999999.9999"
				'                    D_Values(1) = "999999999.9999"
				'            End Select
				'            If Not xlCommon.FNC_IsNumericRange(P_Value, D_Values(0), D_Values(1), False) Then
				'                'エラー処理
				'                ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'                P_ErrorMessage(P_ErrorMessage.Length - 1) = String.Format("{0}以上、{1}以下ではありません！", D_Values(0), D_Values(1))
				'                D_ErrorFlag = True
				'            End If
				'        End If
				'        '-------------------- ↑数値範囲内判定↑ --------------------
				'    End If
				'End If
				'-------------------- ↑数字型判定↑ --------------------

				'-------------------- ↓日付型判定↓ --------------------
				'If _
				'P_ValidationPattern = ENM_ValidationPattern.棚卸日 _
				'Then
				'    If Not Date.TryParse(P_Value, Nothing) Then
				'        'エラー処理
				'        ReDim Preserve P_ErrorMessage(P_ErrorMessage.Length)
				'        P_ErrorMessage(P_ErrorMessage.Length - 1) = "日付型ではありません！"
				'        D_ErrorFlag = True
				'    End If
				'End If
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
		FNC_CHECK_CSV_VALIDATION = D_Return
		Exit Function

	End Function

	''' <summary>
	''' 商品マスタ取込実施チェックボックス
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub CHK01_CheckedChanged(sender As Object, e As EventArgs) Handles CHK01.CheckedChanged

		If CHK01.Checked Then
			TXT_CSV1.Enabled = True
			BTN_CSV1.Enabled = True

		Else
			TXT_CSV1.Enabled = False
			TXT_CSV1.Text = ""
			BTN_CSV1.Enabled = False

		End If

	End Sub
	''' <summary>
	''' 商品カタログ取込実施チェックボックス
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub CHK02_CheckedChanged(sender As Object, e As EventArgs) Handles CHK02.CheckedChanged

		If CHK02.Checked Then
			TXT_CSV2.Enabled = True
			BTN_CSV2.Enabled = True

		Else
			TXT_CSV2.Enabled = False
			TXT_CSV2.Text = ""
			BTN_CSV2.Enabled = False

		End If

	End Sub

#End Region
End Class