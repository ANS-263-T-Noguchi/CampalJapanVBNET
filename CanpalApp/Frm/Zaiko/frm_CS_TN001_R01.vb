'****************************************************************************************************
'*
'* Summary         : 在庫報告入力表作成
'*
'* Create Date     : 2016/07/21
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
''' 在庫報告入力表作成
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_TN001_R01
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
        '
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_TN001_R01"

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
    Private D_PRG_VER As String = "Ver.2016.07.29"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?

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
            TXT_INVENTORY_DAY.Focus()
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
            '            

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
            '出力処理
            Call Me.FNC_RPT_EXC()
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
            Dim D_DATE As Date

            '売掛年月の月末日を計算
            D_DATE = CDate(Format(Me.D_PC_S101.売掛処理年月, "yyyy/MM/") & "01").AddMonths(1).AddDays(-1)

            Me.TXT_INVENTORY_DAY.Value = D_DATE

            'CS_F501 棚卸準備ファイル 参照
            Call Me.FNC_REF_CS_F501()
            '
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


            '-------------------------------------------
            ' 棚卸準備ファイル 参照
            '-------------------------------------------
            Call Me.FNC_REF_CS_F501()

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
                TXT_INVENTORY_DAY.Focus()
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

    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        Dim D_CTL As System.Windows.Forms.Control = Nothing
        'Dim D_STS As Boolean = False
        '
        Try
            D_CTL = Me.ActiveControl
            Me.FNC_KEY.Focus()
            D_CTL.Focus()
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            '------------------------------------------------------------------
            ' KEY空欄チェック
            '------------------------------------------------------------------
            If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_DAY.Value, Nothing)) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_DAY, LBL_INVENTORY_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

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

#Region "Execute Process"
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
    Private Function FNC_RPT_EXC() As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'ストアドプロシージャ名
        Dim D_StoredProcedureName As String
        'パラメータ数
        Dim D_ParameterCount As Integer
        'パラメータ名
        Dim D_ParameterName() As String
        'パラメータ値
        Dim D_ParameterValue() As String
        'データセット
        Dim D_DataSet As DataSet = Nothing
        'データテーブル
        Dim D_DataTable As DataTable = Nothing
        'Excel可視フラグ（True：表示有効、False：表示無効）
        Dim D_VisibleFlag As Boolean = True ' 2017/01/17 A263 False
        'Excel出力フラグ（要素0：在庫報告入力表作成）
        Dim D_OutputFlag() As Boolean = {False}
        'Excel セル入力規則使用フラグ（True：有効、False：無効）
        Dim D_UseCellValidationFlag As Boolean = True
        'Excel作成ファイル名
        Dim D_CreateFileName(-1) As String
        'フォルダブラウザダイアログ
        Dim D_FolderBrowserDialog As FolderBrowserDialog = Nothing
        'フルパス名
        Dim D_FullPathName As String
        '結果メッセージ
        Dim D_ResultMessage As String
        'メッセージボックススタイル
        Dim D_MsgBoxStyle As MsgBoxStyle

        Try
            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS("処理を開始しました。", True)

            '画面入力検査
            If Not Me.FNC_SCR_CHK() Then
                Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If

            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS(CNS_COM.C_MSG_OUT_DAT, True)

            '出力時のボタン制御
            FNC_KEY.Enabled = False
            'カーソル待機状態
            Cursor.Current = Cursors.WaitCursor
            '
            'ストアドプロシージャ名を設定
            D_StoredProcedureName = "SPC_CS_TN001_R01 "

            'SQL文を設定
            Me.D_SQL = D_StoredProcedureName & _
                      Utl_COM.FNC_UPD_USR & "," & _
                      Utl_RDB.FNC_SQL_VAL(String.Format("{0}", Me.D_PRG_ID)) & "," & _
                      Utl_RDB.FNC_SQL_VAL(Me.TXT_INVENTORY_DAY) & "," & _
                      Utl_RDB.FNC_SQL_VAL(Me.TXT_STOCK_BACD)

            'データ取得
            D_DataSet = Utl_RDB.FNC_GET_DAT(Me.D_SQL)

            '更新結果のテーブルをコピー
            D_DataTable = D_DataSet.Tables(0).Copy

            If Not D_DataTable.Rows.Count.Equals(0) Then
                '異常終了

                'エラー表示
                Call Me.FNC_DISPLAY_ERROR(D_DataTable)

                '処理終了
                Exit Try
            End If

            '更新結果のテーブルを削除（Excel出力に必要なテーブルだけにする。）
            D_DataSet.Tables.RemoveAt(0)

            'Excel出力フラグを設定
            If D_DataSet.Tables(ENM_ExcelData.在庫報告入力表作成).Rows.Count.CompareTo(0) > 0 Then
                D_OutputFlag(ENM_ExcelData.在庫報告入力表作成) = True
            End If

            'カーソル状態
            Cursor.Current = Cursors.Default

            'Excel出力判定
            If Not Array.IndexOf(D_OutputFlag, True).Equals(-1) Then
                '対象データ有りの場合

                '保存先設定
                D_FolderBrowserDialog = New FolderBrowserDialog
                D_FolderBrowserDialog.Description = "保存先のフォルダを指定して下さい。"

                'メッセージボックススタイルを設定
                D_MsgBoxStyle = MsgBoxStyle.Information

                'ステータス表示
                Call Me.FNC_DISPLAY_STATUS(CNS_COM.C_MSG_OUT_XLS, True)

                If D_FolderBrowserDialog.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    '保存する場合
                    '
                    'カーソル待機状態
                    Cursor.Current = Cursors.WaitCursor
                    '
                    'フルパス名を設定
                    D_FullPathName = D_FolderBrowserDialog.SelectedPath

                    'Excel出力処理
                    If _
                    Me.FNC_OUTPUT_EXCEL _
                    ( _
                       D_DataSet _
                     , D_FullPathName _
                     , D_VisibleFlag _
                     , D_OutputFlag _
                     , D_UseCellValidationFlag _
                     , D_CreateFileName _
                    ) _
                    Then
                        '成功した場合

                        '結果メッセージを設定
                        D_ResultMessage = String.Format("{0} に、", D_FullPathName) & System.Environment.NewLine
                        D_ResultMessage &= String.Format("以下の{0}ファイルを作成しました。", D_CreateFileName.Length) & System.Environment.NewLine
                        D_ResultMessage &= System.Environment.NewLine
                        For D_Loop1 = 0 To D_CreateFileName.Length - 1
                            D_ResultMessage &= D_CreateFileName(D_Loop1)
                            If Not D_Loop1.Equals(D_CreateFileName.Length - 1) Then
                                '最後の作成ファイル名以外
                                D_ResultMessage &= System.Environment.NewLine
                            End If
                        Next
                    Else
                        '失敗した場合

                        'メッセージボックススタイルを設定
                        D_MsgBoxStyle = MsgBoxStyle.Critical

                        '結果メッセージを設定
                        D_ResultMessage = "Excelファイル作成中に例外が発生しました。"
                    End If
                Else
                    '保存しない場合

                    '在庫報告入力表情報のテーブルを削除（キャンセルに必要なテーブルだけにする。）
                    D_DataSet.Tables.RemoveAt(0)

                    'ストアドプロシージャ名を設定
                    D_StoredProcedureName = "SPC_CS_TN001_R01_UPD01"
                    'パラメータ数を設定
                    D_ParameterCount = 5
                    'パラメータ名を設定
                    ReDim D_ParameterName(D_ParameterCount - 1)
                    'パラメータ値を設定
                    ReDim D_ParameterValue(D_ParameterCount - 1)
                    D_ParameterValue(0) = Utl_COM.FNC_UPD_USR
                    D_ParameterValue(1) = String.Format("'{0}'", Me.D_PRG_ID)
                    D_ParameterValue(2) = D_DataSet.Tables(0).Rows(0).Item("inventory_jno")
                    If Not Integer.Parse(D_DataSet.Tables(0).Rows(0).Item("inventory_no").ToString()).Equals(-1) Then
                        '「PS_F501 棚卸準備」、「PS_F502 棚卸帳簿明細」の両方に自動採番された場合
                        D_ParameterValue(3) = D_DataSet.Tables(0).Rows.Count
                        For D_Loop1 = 0 To D_DataSet.Tables(0).Rows.Count - 1
                            D_ParameterValue(4) &= D_DataSet.Tables(0).Rows(D_Loop1).Item("inventory_no").ToString.PadRight(10)
                        Next
                    Else
                        '「PS_F501 棚卸準備」だけに自動採番された場合
                        D_ParameterValue(3) = "0"
                        D_ParameterValue(4) = String.Empty
                    End If
                    For D_Loop1 = 4 To 4
                        D_ParameterValue(D_Loop1) = Me.FNC_MAKE_SQL_VALUE(D_ParameterValue(D_Loop1), ENM_VLD_VAL_PTN.文字型, False)
                    Next

                    'SQL文を設定
                    Me.D_SQL = Me.FNC_MAKE_STORED(D_StoredProcedureName, D_ParameterCount, D_ParameterName, D_ParameterValue)

                    'データ取得
                    D_DataSet = Utl_RDB.FNC_GET_DAT(Me.D_SQL)

                    '更新結果のテーブルをコピー
                    D_DataTable = D_DataSet.Tables(0).Copy

                    If Not D_DataTable.Rows.Count.Equals(0) Then
                        '異常終了

                        'エラー表示
                        Call Me.FNC_DISPLAY_ERROR(D_DataTable)
                    End If

                    '結果メッセージを設定
                    D_ResultMessage = "処理をキャンセルしました。" & System.Environment.NewLine
                    D_ResultMessage &= System.Environment.NewLine
                    D_ResultMessage &= "今回の実行で、「棚卸準備」と「棚卸帳簿明細」に" & System.Environment.NewLine
                    D_ResultMessage &= "新規追加となったデータは、物理削除されました。"
                End If
            Else
                '対象データ無しの場合

                'メッセージボックススタイルを設定
                D_MsgBoxStyle = MsgBoxStyle.Exclamation

                '結果メッセージを設定
                D_ResultMessage = "対象データが存在しません！"
            End If

            'PS_F501 棚卸準備ファイル 参照
            Call Me.FNC_REF_CS_F501()

            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS("処理を終了しました。", True)

            '結果メッセージを表示
            MsgBox(D_ResultMessage, D_MsgBoxStyle, "処理結果")

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'ステータス表示
            Call Me.FNC_DISPLAY_STATUS(String.Empty, False)
            FNC_KEY.Enabled = True
            Cursor.Current = Cursors.Default
            '
            '解放
            Call Utl_RDB.FNC_DPS_DAT(D_DataSet)
            Call Utl_RDB.FNC_DPS_TBL(D_DataTable)
            If Not IsNothing(D_FolderBrowserDialog) Then
                D_FolderBrowserDialog.Dispose()
                D_FolderBrowserDialog = Nothing
            End If
        End Try

EXIT_FUNCTION:
        FNC_RPT_EXC = D_Return
        Exit Function

    End Function

    '*********************************************************************************************************
    '*
    '*	処理概要：エラー表示
    '*
    '*	引数	：P_DataTable データテーブル
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' エラー表示
    ''' </summary>
    ''' <param name="P_DataTable">データテーブル</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_DISPLAY_ERROR(ByVal P_DataTable As DataTable) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'エラーコントロール
        Dim D_ErrorControl As Control
        'エラーラベルコントロール
        Dim D_ErrorLabelControl As GrapeCity.Win.Buttons.GcLabel
        'エラーID
        Dim D_ErrorID As Integer
        'エラーメッセージ
        Dim D_ErrorMessage As String
        ''エラーマルチ行インデックス
        'Dim D_ErrorMRowIndex As Integer
        ''エラーセル列インデックス
        'Dim D_ErrorCellColumnIndex As Integer
        ''エラーセル行インデックス
        'Dim D_ErrorCellRowIndex As Integer

        Try
            'エラーメッセージ処理
            Call Utl_Err.FNC_FID_INT()
            For D_Loop = 0 To P_DataTable.Rows.Count - 1
                D_ErrorID = P_DataTable.Rows(D_Loop).Item("id")
                Select Case D_ErrorID
                    Case 9999, 1001
                        D_ErrorControl = Me.TXT_INVENTORY_DAY
                        D_ErrorLabelControl = Me.LBL_INVENTORY_DAY
                    Case 1002, 1003, 1004
                        D_ErrorControl = Me.TXT_STOCK_BACD
                        D_ErrorLabelControl = Me.LBL_STOCK_BACD
                    Case Else
                        D_ErrorControl = Me.TXT_INVENTORY_DAY
                        D_ErrorLabelControl = Nothing
                End Select
                D_ErrorMessage = P_DataTable.Rows(D_Loop).Item("message")
                'D_ErrorMRowIndex = P_DataTable.Rows(D_Loop).Item("行NO")
                'D_ErrorCellColumnIndex = P_DataTable.Rows(D_Loop).Item("列NO")
                'D_ErrorCellRowIndex = P_DataTable.Rows(D_Loop).Item("行IDX")
                Select Case True
                    Case TypeOf D_ErrorControl Is GrapeCity.Win.Editors.FieldsEditorControl
                        Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, D_ErrorLabelControl, D_ErrorMessage)
                    Case TypeOf D_ErrorControl Is GrapeCity.Win.MultiRow.GcMultiRow
                        '    Call Me.D_ERR.FNC_ERR_ADD_MRS(D_ErrorControl, D_ErrorMRowIndex, D_ErrorCellColumnIndex, D_ErrorCellRowIndex, D_ErrorMessage)
                        Call Utl_Err.FNC_ERR_ADD(D_ErrorControl, Nothing, D_ErrorMessage)
                End Select
            Next
            Me.STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            Call Utl_Err.FNC_SHW_ERR(Me)

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_DISPLAY_ERROR = D_Return
        Exit Function

    End Function
#End Region

#Region " Excel Process "

#Region " Excel出力処理 "

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel出力処理
    '*
    '*	引数	：P_DataSet データセット
    '*			：P_FullPathName フルパス名
    '*			：P_VisibleFlag 可視フラグ（True：表示有効、False：表示無効）
    '*			：P_OutputFlag 出力フラグ（要素0：在庫報告入力表作成）
    '*			：P_UseCellEquationFlag セル入力規則使用フラグ（True：有効、False：無効）
    '*			：P_CreateFileName 作成ファイル名
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel出力処理
    ''' </summary>
    ''' <param name="P_DataSet">データセット</param>
    ''' <param name="P_FullPathName">フルパス名</param>
    ''' <param name="P_VisibleFlag">可視フラグ（True：表示有効、False：表示無効）</param>
    ''' <param name="P_OutputFlag">出力フラグ（要素0：在庫報告入力表作成）</param>
    ''' <param name="P_UseCellValidationFlag">セル入力規則使用フラグ（True：有効、False：無効）</param>
    ''' <param name="P_CreateFileName">作成ファイル名</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_OUTPUT_EXCEL _
    ( _
       ByVal P_DataSet As DataSet _
     , ByVal P_FullPathName As String _
     , ByVal P_VisibleFlag As Boolean _
     , ByVal P_OutputFlag() As Boolean _
     , ByVal P_UseCellValidationFlag As Boolean _
     , ByRef P_CreateFileName() As String _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'ループカウンタ1
        Dim D_Loop1 As Integer
        'ループカウンタ2
        ' Dim D_Loop2 As Integer
        '値
        Dim D_Values() As String
        'ファイル名
        Dim D_FileName As String
        '置換文字列
        Dim D_ReplaceString As String = String.Empty

        '---------- ↓ファイル関連↓ ----------
        'テンプレートファイル使用フラグ（下記の処理で、テンプレートフルパスファイル名が存在した場合、有効とする。）
        Dim D_UseTemplateFileFlag As Boolean = False
        'テンプレートファイルパス
        Dim D_TemplateFilePath As String = "Template\Excel" '共通定数として定義が決定ならば、そちらを設定する。
        'テンプレートファイル名
        Dim D_TemplateFileName As String = "Template_MSゴシック_10pt.xls" '共通定数として定義が決定ならば、そちらを設定する。
        'テンプレートファイルフルパス
        Dim D_TemplateFileFullPath As String = String.Format("{0}\{1}", My.Application.Info.DirectoryPath, D_TemplateFilePath)
        'テンプレートファイルフルパスファイル名
        Dim D_TemplateFileFullPathFileName As String = String.Format("{0}\{1}", D_TemplateFileFullPath, D_TemplateFileName)
        'ワークファイル名
        Dim D_WorkFileName As String = String.Format("Work_{0}.xls", Now.ToString("yyyyMMddHHmmssfffffff"))
        'ワークファイルフルパス
        Dim D_WorkFileFullPath As String = String.Format("{0}\Work", D_TemplateFileFullPath)
        'ワークファイルフルパスファイル名
        Dim D_WorkFileFullPathFileName As String = String.Format("{0}\{1}", D_WorkFileFullPath, D_WorkFileName)
        '---------- ↑ファイル関連↑ ----------

        '---------- ↓DataSet 処理用ワーク↓ ----------
        'DataSet テーブルインデックス
        Dim dsTableIndex As Integer = 0
        'DataSet 列インデックス
        Dim dsColumnIndex As Integer = 0
        'DataSet 行インデックス
        Dim dsRowIndex As Integer = 0
        '---------- ↑DataSet 処理用ワーク↑ ----------

        '---------- ↓Excel 処理用ワーク↓ ----------
        'Excel エラーフラグ（下記の処理で、例外が発生した場合、有効とする。）
        Dim xlErrorFlag As Boolean = False
        'Excel 定数値
        Dim xlConst() As Integer = Nothing
        'Excel アクティブシート番号
        Dim xlActiveSheetNo As Integer = 0
        'Excel アクティブ行番号
        Dim xlActiveRowNo As Integer = 0
        'Excel 追加行数
        Dim xlAddRowCount As Integer = 0
        'Excel セル名
        Dim xlCellName As String = String.Empty
        'Excel セルに使用する式
        Dim xlCellEquation As String = String.Empty
        'Excel セル値
        Dim xlCellValue As String = String.Empty
        'Excel セル入力規則
        Dim xlCellValidation As String = String.Empty
        'Excel 入力規則パラメータ
        Dim D_ValidationParameter As T_ValidationParameter = Nothing
        'Excel 表示倍率自動調整最小値
        Const xlAutoZoomMin As Decimal = 70
        'Excel 表示倍率自動調整最大値
        Const xlAutoZoomMax As Decimal = 100
        '対象年月日
        Dim xlTargetDate As Date = Date.Parse(Format(Me.TXT_INVENTORY_DAY.Value, "yyyy/MM/dd").ToString)
        '対象年月日前月末日
        Dim xlTargetDate1MonthAgoLastDay As Date = Date.Parse(Format(xlTargetDate, "yyyy/MM/01").ToString).AddDays(-1)
        '作成日時
        Dim xlCreateDate As String = String.Format("作成日時 {0}", Now.ToString("yyyy/MM/dd HH:mm:ss"))
        '---------- ↑Excel 処理用ワーク↑ ----------

        '---------- ↓Excel 在庫報告入力表作成 外観設定↓ ----------
        'ファイル名
        Const xl1FileName As String = "在庫報告入力表"
        'シート名（31桁以内）
        Const xl1SheetName As String = "12在庫報告入力表"
        '標準フォント名
        Const xl1StandardFontName As String = "ＭＳ ゴシック"
        '標準フォントサイズ
        Const xl1StandardFontSize As Decimal = 10.0
        '垂直方向
        Const xl1VerticalAlignment As xlEnum_XlVAlign = xlEnum_XlVAlign.xlVAlignCenter
        '1シートあたりの空の行数
        Dim xl1SheetEmptyRowCount As Integer
        If Integer.TryParse(Me.D_PC_S101.棚卸エクセル空白行, Nothing) Then
            xl1SheetEmptyRowCount = Integer.Parse(Me.D_PC_S101.棚卸エクセル空白行)
        Else
            xl1SheetEmptyRowCount = 0
        End If
        '1シートあたりのヘッダーの行数
        Const xl1SheetHeaderRowCount As Integer = 8
        '明細タイトルの行数
        Const xl1DetailTitleRowCount As Integer = 2
        '1明細あたりの行数
        Const xl1DetailRowCount As Integer = 1
        '1シートあたりのフッターの行数
        Const xl1SheetFooterRowCount As Integer = 1
        '合計の行数
        Const xl1SumRowCount As Integer = 1
        '背景色 明細タイトル
        Const xl1BackColorDetailTitle As xlEnum_ColorIndex = xlEnum_ColorIndex.PaleBlue
        '背景色 システムデータ
        Const xl1BackColorSystemData As xlEnum_ColorIndex = xlEnum_ColorIndex.Beige

        '背景色 システムデータ
        Const xl1BackColorCalculateData As xlEnum_ColorIndex = xlEnum_ColorIndex.Ivory

        'フォント色 ラベル4
        Const xl1FontColorLabel4 As xlEnum_ColorIndex = xlEnum_ColorIndex.Red
        '1シートあたりの明細の行数
        Dim xl1SheetDetailRowCount As Integer = 0
        '行区切り位置
        Dim xl1RowMark(System.Enum.GetValues(GetType(ENM_RowMark)).Length - 1) As Integer
        xl1RowMark(ENM_RowMark.上層部_開始) = 1
        xl1RowMark(ENM_RowMark.上層部_終了) = xl1SheetHeaderRowCount - xl1DetailTitleRowCount
        xl1RowMark(ENM_RowMark.明細タイトル_開始) = xl1RowMark(ENM_RowMark.上層部_終了) + 1
        xl1RowMark(ENM_RowMark.明細タイトル_終了) = xl1SheetHeaderRowCount
        xl1RowMark(ENM_RowMark.明細_開始) = xl1SheetHeaderRowCount + 1
        'ウィンドウ枠固定セル名（「""」以外：そのセル名で設定、「""」：設定しない）
        Dim xl1FixCellName As String = String.Format("L{0}", xl1RowMark(ENM_RowMark.明細_開始))
        'ホームポジションセル名（「ウィンドウ枠固定セル名」を設定した場合はそのセル名。以外は、「"A1"」とする。）
        Dim xl1HomeCellName As String = IIf(Not xl1FixCellName.Equals(String.Empty), xl1FixCellName, "A1")
        'ラベルタイトル
        Const xl1LabelTitle As String = xl1FileName
        'ラベル1
        Const xl1Label1 As String = "棚卸NO"
        'ラベル2
        Const xl1Label2 As String = "棚卸日"
        'ラベル3
        Const xl1Label3 As String = "在庫場所"
        'ラベル4
        Const xl1Label4 As String = "★このエクセルシートに記載のない商品CDの在庫がありましたら最終行より商品CD・倉庫記入欄に入力をお願い致します。"
        'レコード情報
        Dim xl1RecordInfo(-1) As T_RecordInfo
        'レコード情報フィルター
        Dim xl1RecordInfoFilter(-1) As T_RecordInfo
        'レコード数
        Dim xl1RecordCount As Integer = 0
        '---------- ↑Excel 在庫報告入力表作成 外観設定↑ ----------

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

            'テンプレートファイルの存在チェック
            If System.IO.File.Exists(D_TemplateFileFullPathFileName) Then
                '存在有りの場合

                'テンプレートファイルをワークファイルとしてコピーする
                System.IO.File.Copy(D_TemplateFileFullPathFileName, D_WorkFileFullPathFileName, True)
                'テンプレートファイル使用フラグを有効に
                D_UseTemplateFileFlag = True
            End If

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓Excel出力処理↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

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
                    Dim xlBook As Object = Nothing

                    If D_UseTemplateFileFlag Then
                        'テンプレートファイル使用フラグが有効の場合

                        xlBook = xlBooks.Open(D_WorkFileFullPathFileName)
                    Else
                        'テンプレートファイル使用フラグが無効の場合

                        xlBook = xlBooks.Add()
                    End If

                    Try

                        'Excel シートコレクション
                        Dim xlSheets As Object = xlBook.Worksheets

                        Try

                            'Excel シート
                            Dim xlSheet As Object = Nothing

                            For xlActiveSheetNo = xlSheets.Count To 1 Step -1

                                'Excel シートを設定
                                xlSheet = xlSheets(xlActiveSheetNo)

                                If Not xlActiveSheetNo.Equals(1) Then
                                    '最初のシート以外の場合

                                    'シートを削除する
                                    xlSheet.Delete()

                                End If

                            Next

                            Try

                                'Excel セルコレクション
                                Dim xlCells As Object = Nothing

                                Try

                                    'Excel レンジ
                                    Dim xlRange As Object = Nothing

                                    Try

                                        '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↓↓↓↓↓固有処理記述部↓↓↓↓↓ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

                                        '-------------------- ↓在庫報告入力表作成↓ --------------------
                                        If P_OutputFlag(ENM_ExcelData.在庫報告入力表作成) Then

                                            dsTableIndex = ENM_ExcelData.在庫報告入力表作成
                                            With P_DataSet.Tables(dsTableIndex)

                                                'データ終了までループ
                                                For dsRowIndex = 0 To .Rows.Count - 1

                                                    '-------------------- ↓ページ毎開始行フラグが有効の場合↓ --------------------
                                                    If .Rows(dsRowIndex).Item("page_start_FLG") Then

                                                        '-------------------- ↓シート全体設定（主に外観、書式）↓ --------------------
                                                        'レコード情報を初期化
                                                        ReDim xl1RecordInfo(-1)

                                                        'レコード情報フィルターを初期化
                                                        ReDim xl1RecordInfoFilter(-1)

                                                        'レコード数を初期化
                                                        xl1RecordCount = 0

                                                        'ブックの保護解除
                                                        xlBook.Unprotect()

                                                        'シートの保護解除
                                                        xlSheet.Unprotect()

                                                        'シートの追加
                                                        xlSheets.Add(After:=xlSheets.Item(xlSheets.Count))
                                                        '最新のシート以外を削除する
                                                        For xlActiveSheetNo = 1 To xlSheets.Count - 1
                                                            'Excel シートを設定
                                                            xlSheet = xlSheets(1)
                                                            'シートを削除する
                                                            xlSheet.Delete()
                                                        Next

                                                        'アクティブシート番号を設定
                                                        xlActiveSheetNo = 1

                                                        'アクティブ行番号を初期化
                                                        xlActiveRowNo = 0

                                                        'Excel シートを設定
                                                        xlSheet = xlSheets.Item(xlActiveSheetNo)

                                                        'Excel セルコレクションを設定
                                                        xlCells = xlSheet.Cells

                                                        '現在のシートをアクティブにする
                                                        xlSheet.Activate()

                                                        'シート名を設定
                                                        xlSheet.Name = xl1SheetName

                                                        '全体 セルのフォント
                                                        xlCells.Font.Name = xl1StandardFontName
                                                        xlCells.Font.Size = xl1StandardFontSize

                                                        '全体 セルの垂直方向
                                                        xlCells.VerticalAlignment = xl1VerticalAlignment

                                                        '列A NO 外観、書式
                                                        xlCellName = "A:A"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 3
                                                        xlRange.NumberFormatLocal = "0"

                                                        '列B 商品区分 外観、書式
                                                        xlCellName = "B:B"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 7.75
                                                        'xlRange.NumberFormatLocal = "@"
                                                        xlRange.NumberFormatLocal = "0"

                                                        '列C 商品CD 外観、書式
                                                        xlCellName = "C:C"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 11
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列D サイズ 外観、書式
                                                        xlCellName = "D:D"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 6
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列E 色 外観、書式
                                                        xlCellName = "E:E"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 6
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列F 品名 外観、書式
                                                        xlCellName = "F:F"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 28.25
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列G 予備 外観、書式
                                                        xlCellName = "G:G"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 6.75
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列H サイズ名 外観、書式
                                                        xlCellName = "H:H"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 12
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列I 色名 外観、書式
                                                        xlCellName = "I:I"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 13.25
                                                        xlRange.NumberFormatLocal = "@"

                                                        '列J,K 予備 外観、書式
                                                        xlCellName = "J:K"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 2.38
                                                        xlRange.NumberFormatLocal = "@"

                                                        ''列 単位 外観、書式
                                                        'xlCellName = "E:E"
                                                        'xlRange = xlSheet.Range(xlCellName)
                                                        'xlRange.ColumnWidth = 7
                                                        'xlRange.NumberFormatLocal = "@"
                                                        'xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignCenter

                                                        ''列 計算区分 外観、書式
                                                        'xlCellName = "F:F"
                                                        'xlRange = xlSheet.Range(xlCellName)
                                                        'xlRange.ColumnWidth = 11
                                                        'xlRange.NumberFormatLocal = "@"
                                                        'xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignCenter

                                                        '列L～S 各数量 外観、書式
                                                        xlCellName = "L:S"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 10
                                                        xlRange.NumberFormatLocal = "#,##0;[赤]-#,##0"


                                                        '列T 各数量 外観、書式
                                                        xlCellName = "T:T"
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.ColumnWidth = 15
                                                        xlRange.NumberFormatLocal = "#,##0;[赤]-#,##0"

                                                        '-------------------- ↑シート全体設定（主に外観、書式）↑ --------------------

                                                        '-------------------- ↓ページ設定↓ --------------------
                                                        With xlSheet.PageSetup
                                                            '用紙サイズ = A4
                                                            .PaperSize = xlEnum_XlPaperSize.xlPaperA4
                                                            '印刷の向き = 横
                                                            .Orientation = xlEnum_XlPageOrientation.xlLandscape
                                                            '行のタイトル
                                                            .PrintTitleRows = String.Format("${0}:${1}", xl1RowMark(ENM_RowMark.上層部_開始), xl1RowMark(ENM_RowMark.明細タイトル_終了))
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
                                                        '行 上層部 外観、書式
                                                        xlCellName = String.Format("{0}:{1}", _
                                                                                   xl1RowMark(ENM_RowMark.上層部_開始), _
                                                                                   xl1RowMark(ENM_RowMark.上層部_終了) _
                                                                                   )
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.NumberFormatLocal = "@"
                                                        xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignGeneral

                                                        '行 上層部 セルの結合:タイトル
                                                        xlCellName = String.Format("H{0}:N{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True

                                                        '行 明細タイトル 外観、書式
                                                        xlCellName = String.Format("{0}:{1}", xl1RowMark(ENM_RowMark.明細タイトル_開始), xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.NumberFormatLocal = "@"
                                                        xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignCenter

                                                        '行 明細タイトル セルの結合
                                                        xlCellName = String.Format("M{0}:P{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1, xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True

                                                        '------------------------------------------------------------------------
                                                        ' 明細ヘッダ
                                                        '------------------------------------------------------------------------
                                                        'ラベル:タイトル
                                                        xlCellName = String.Format("H{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xl1LabelTitle
                                                        xlRange.HorizontalAlignment = xlEnum_XlHAlign.xlHAlignCenter

                                                        'ラベル1
                                                        xlCellName = String.Format("A{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xl1Label1

                                                        '棚卸NO
                                                        xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = .Rows(dsRowIndex).Item("Inventory_no")

                                                        'ラベル2
                                                        xlCellName = String.Format("A{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 3)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xl1Label2

                                                        '棚卸日
                                                        xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 3)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xlTargetDate.ToString("yyyy/MM/dd")

                                                        'ラベル3
                                                        xlCellName = String.Format("A{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 2)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xl1Label3

                                                        '在庫場所CD
                                                        xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 2)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = .Rows(dsRowIndex).Item("STOCK_BACD")

                                                        '在庫場所名
                                                        xlCellName = String.Format("E{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 2)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = .Rows(dsRowIndex).Item("STOCK_BA_NAME")

                                                        'ラベル4
                                                        xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xl1Label4
                                                        xlRange.Font.ColorIndex = xl1FontColorLabel4

                                                        '作成日時
                                                        xlCellName = String.Format("S{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = xlCreateDate

                                                        '------------------------------------------------------------------------
                                                        ' 列タイトル
                                                        '------------------------------------------------------------------------
                                                        '列A 明細タイトル
                                                        xlCellName = String.Format("A{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "NO"

                                                        '列B 明細タイトル
                                                        xlCellName = String.Format("B{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "商品区分"

                                                        '列C 明細タイトル
                                                        xlCellName = String.Format("C{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "商品CD"

                                                        '列D 明細タイトル  
                                                        xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "サイズ"

                                                        '列E 明細タイトル
                                                        xlCellName = String.Format("E{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "色"

                                                        '列F 明細タイトル
                                                        xlCellName = String.Format("F{0}:G{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True
                                                        xlCellName = String.Format("F{0}:G{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True
                                                        '
                                                        xlCellName = String.Format("F{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "商品名"


                                                        '列H 明細タイトル
                                                        xlCellName = String.Format("H{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "サイズ名"

                                                        '列I 明細タイトル
                                                        xlCellName = String.Format("I{0}:K{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True
                                                        xlCellName = String.Format("I{0}:K{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.MergeCells = True
                                                        '
                                                        xlCellName = String.Format("I{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "色名"

                                                        '列L 明細タイトル
                                                        xlCellName = String.Format("L{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = Format(Utl_COM.FNC_CNV_NUL(.Rows(dsRowIndex).Item("PRE_INVENTORY_DAY"), Nothing), "yyyy/MM/dd").ToString

                                                        '列L 明細タイトル
                                                        xlCellName = String.Format("L{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "前回棚卸日"

                                                        '列M-P 明細タイトル
                                                        xlCellName = String.Format("M{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "倉庫記入欄"

                                                        '列M 明細タイトル
                                                        xlCellName = String.Format("M{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "入庫数"

                                                        '列N 明細タイトル
                                                        xlCellName = String.Format("N{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "出庫数"

                                                        '列O 明細タイトル
                                                        xlCellName = String.Format("O{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "調整数"

                                                        '列P 明細タイトル
                                                        xlCellName = String.Format("P{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "帳簿在庫数"

                                                        '列Q 明細タイトル
                                                        xlCellName = String.Format("Q{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "倉庫記入欄"

                                                        '列Q 明細タイトル
                                                        xlCellName = String.Format("Q{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "実在庫数"

                                                        '列R 明細タイトル
                                                        xlCellName = String.Format("R{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "ロス数"

                                                        '列S 明細タイトル
                                                        xlCellName = String.Format("S{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了) - 1)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        'xlRange.Value = Format(Utl_COM.FNC_CNV_NUL(.Rows(dsRowIndex).Item("INVENTORY_DAY"), Nothing), "yyyy/MM/dd").ToString
                                                        xlRange.Value = Format(Utl_COM.FNC_CNV_NUL(.Rows(dsRowIndex).Item("SYUKA_DAY"), Nothing), "yyyy/MM/dd").ToString  '20160906

                                                        '列S 明細タイトル
                                                        xlCellName = String.Format("S{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "出荷指示数"

                                                        '列T 明細タイトル
                                                        xlCellName = String.Format("T{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Value = "原単価"

                                                        '-------------------- ↑シート毎のヘッダー設定↑ --------------------

                                                        'アクティブ行番号を設定
                                                        xlActiveRowNo += xl1RowMark(ENM_RowMark.明細タイトル_終了)

                                                    End If
                                                    '-------------------- ↑ページ毎開始行フラグが有効の場合↑ --------------------

                                                    '-------------------- ↓シート毎の明細設定↓ --------------------

                                                    '追加行数に1明細あたりの行数を設定
                                                    xlAddRowCount = xl1DetailRowCount

                                                    'アクティブ行番号に追加行数を追加
                                                    xlActiveRowNo += xlAddRowCount

                                                    'レコード数をインクリメント
                                                    xl1RecordCount += 1

                                                    'レコード情報をリサイズ
                                                    ReDim Preserve xl1RecordInfo(xl1RecordCount - 1)

                                                    '各情報を設定
                                                    xl1RecordInfo(xl1RecordCount - 1).連番 = xl1RecordCount
                                                    xl1RecordInfo(xl1RecordCount - 1).行番号_開始 = xlActiveRowNo - (xlAddRowCount - 1)
                                                    xl1RecordInfo(xl1RecordCount - 1).行番号_終了 = xlActiveRowNo
                                                    'xl1RecordInfo(xl1RecordCount - 1).品目区分 = .Rows(dsRowIndex).Item("HN_KBN")   '品目区分

                                                    '列A NO
                                                    xlCellName = String.Format("A{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = String.Format("=ROW()-{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))

                                                    '列B 商品区分
                                                    xlCellName = String.Format("B{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("HIN_KBN").ToString

                                                    '列C 商品CD
                                                    xlCellName = String.Format("C{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("HINCD")

                                                    '列D サイズ
                                                    xlCellName = String.Format("D{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("SIZE")

                                                    '列E 色
                                                    xlCellName = String.Format("E{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("COLOR")

                                                    '列F 商品名
                                                    xlCellName = String.Format("F{0}:G{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.MergeCells = True
                                                    '
                                                    xlRange.VerticalAlignment = xlEnum_XlVAlign.xlVAlignBottom
                                                    xlCellName = String.Format("F{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("HN_NAME")

                                                    '列H サイズ名
                                                    xlCellName = String.Format("H{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("SIZE_NAME")

                                                    ''列I 色名

                                                    xlCellName = String.Format("I{0}:K{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.MergeCells = True
                                                    '
                                                    xlCellName = String.Format("I{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("COLOR_NAME")

                                                    '列L 前回棚卸在庫数
                                                    xlCellName = String.Format("L{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("ZENGETU_STOCK_SU")

                                                    '列M 入庫数
                                                    xlCellName = String.Format("M{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("NYUKO_SU")

                                                    '列N 出庫数
                                                    xlCellName = String.Format("N{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("SYUKO_SU")

                                                    '列O 調整数
                                                    xlCellName = String.Format("O{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("CYOSEI_SU")

                                                    '列P 帳簿在庫数
                                                    xlCellName = String.Format("P{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("STOCK_SU")

                                                    '列O 実在庫数
                                                    'xlCellName = String.Format("M{0}", xlActiveRowNo)
                                                    'xlRange = xlSheet.Range(xlCellName)
                                                    'xlRange.Value = .Rows(dsRowIndex).Item("")

                                                    '列M～O,Q 各数量入力規則の設定--ここから------------------------------------------------------------------------------
                                                    For D_Loop1 = 1 To 4
                                                        '列名を設定
                                                        ReDim D_Values(0)
                                                        Select Case D_Loop1
                                                            Case 1
                                                                D_Values(0) = "M" '入庫数
                                                            Case 2
                                                                D_Values(0) = "N" '出庫数
                                                            Case 3
                                                                D_Values(0) = "O" '調整数
                                                            Case 4
                                                                D_Values(0) = "Q" '実在庫数
                                                        End Select

                                                        '入力規則
                                                        xlCellName = String.Format("{0}{1}", _
                                                                                   D_Values(0), _
                                                                                   xlActiveRowNo)
                                                        ReDim D_ValidationParameter.CellName(0)

                                                        'セットするセル名
                                                        D_ValidationParameter.CellName(0) = xlCellName

                                                        '入力規則生成
                                                        Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.各数量, D_ValidationParameter)

                                                        'セットするセルの設定
                                                        xlRange = xlSheet.Range(xlCellName)

                                                        '入力規則セット
                                                        Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.各数量, D_ValidationParameter, xlRange)

                                                    Next
                                                    '列M～O,Q 各数量入力規則の設定--ここまで------------------------------------------------------------------------------

                                                    '列R ロス数
                                                    xlCellName = String.Format("R{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = String.Format("= P{0}-Q{0}", xlActiveRowNo) 'ロス数 = 実在庫 - 帳簿在庫

                                                    ''列N 金額
                                                    'xlCellName = String.Format("N{0}", xlActiveRowNo)
                                                    'xlRange = xlSheet.Range(xlCellName)
                                                    'xlRange.Value = String.Format("=IF(F{0}=""0"",ROUNDDOWN((L{0} * M{0}),0),IF(F{0}=""1"",ROUNDDOWN((G{0} * L{0} * M{0}),0),IF(F{0}=""2"",ROUNDDOWN((L{0} * M{0}),0),"""")))", xlActiveRowNo)


                                                    '列S 出荷指示数
                                                    xlCellName = String.Format("S{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("SYUKA_SU")

                                                    '列T 原単価
                                                    xlCellName = String.Format("T{0}", xlActiveRowNo)
                                                    xlRange = xlSheet.Range(xlCellName)
                                                    xlRange.Value = .Rows(dsRowIndex).Item("AVERAGE_UNIT_PRICE")

                                                    '-------------------- ↑シート毎の明細設定↑ --------------------

                                                    '-------------------- ↓ページ毎終了行フラグが有効の場合↓ --------------------
                                                    If .Rows(dsRowIndex).Item("page_end_FLG") Then

                                                        '1シートあたりの明細の行数を設定
                                                        xl1SheetDetailRowCount = xlActiveRowNo - xl1RowMark(ENM_RowMark.明細タイトル_終了)

                                                        '行区切り位置を設定
                                                        xl1RowMark(ENM_RowMark.明細_終了) = xl1RowMark(ENM_RowMark.明細_開始) + xl1SheetDetailRowCount - 1
                                                        xl1RowMark(ENM_RowMark.空行_開始) = xl1RowMark(ENM_RowMark.明細_終了)
                                                        xl1RowMark(ENM_RowMark.空行_終了) = xl1RowMark(ENM_RowMark.空行_開始)
                                                        If xl1SheetEmptyRowCount.CompareTo(0) > 0 Then
                                                            '空行を作成する場合

                                                            xl1RowMark(ENM_RowMark.空行_開始) += 1
                                                            xl1RowMark(ENM_RowMark.空行_終了) += xl1SheetEmptyRowCount
                                                        End If

                                                        '-------------------- ↓シート毎の空行設定↓ --------------------
                                                        If xl1SheetEmptyRowCount.CompareTo(0) > 0 Then
                                                            '空行を作成する場合

                                                            '列A NO
                                                            xlCellName = String.Format("A{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            xlRange.Value = String.Format("=ROW()-{0}", xl1RowMark(ENM_RowMark.明細タイトル_終了))

                                                            If xl1SheetEmptyRowCount.CompareTo(1) > 0 Then
                                                                '空行が複数行ある場合

                                                                '指定範囲をコピー
                                                                xlCellName = String.Format("A{0}:T{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                                xlRange = xlSheet.Range(xlCellName)
                                                                xlRange.Copy()

                                                                '指定先にペースト
                                                                xlCellName = String.Format("A{0}:T{1}", _
                                                                                           xl1RowMark(ENM_RowMark.空行_開始) + 1, _
                                                                                           xl1RowMark(ENM_RowMark.空行_終了))
                                                                xlRange = xlSheet.Range(xlCellName)
                                                                xlRange.PasteSpecial(xlEnum_XlPasteType.xlPasteAll)
                                                            End If
                                                        End If
                                                        '-------------------- ↑シート毎の空行設定↑ --------------------

                                                        '行区切り位置を設定
                                                        xl1RowMark(ENM_RowMark.合計_開始) = xl1RowMark(ENM_RowMark.空行_終了) + 1
                                                        xl1RowMark(ENM_RowMark.合計_終了) = xl1RowMark(ENM_RowMark.合計_開始) + xl1SumRowCount - 1
                                                        xl1RowMark(ENM_RowMark.下層部_開始) = xl1RowMark(ENM_RowMark.合計_終了) + 1
                                                        xl1RowMark(ENM_RowMark.下層部_終了) = xl1RowMark(ENM_RowMark.下層部_開始) + xl1SheetFooterRowCount - 1

                                                        '-------------------- ↓シート毎のフッター設定↓ --------------------
                                                        '無し
                                                        '-------------------- ↑シート毎のフッター設定↑ --------------------

                                                        '-------------------- ↓シート全体設定（主に装飾関連）↓ --------------------
                                                        If xl1SheetEmptyRowCount.CompareTo(0) > 0 Then
                                                            '空行を作成する場合
                                                            'このIF内、空行の範囲を対象とする。

                                                            '列B 商品区分

                                                            xlCellName = String.Format("B{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.品目区分, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.品目区分, D_ValidationParameter, xlRange)

                                                            '列C 商品CD
                                                            xlCellName = String.Format("C{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.商品CD, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.商品CD, D_ValidationParameter, xlRange)

                                                            '列D サイズ
                                                            xlCellName = String.Format("D{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.サイズ, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.サイズ, D_ValidationParameter, xlRange)

                                                            '列E 色
                                                            xlCellName = String.Format("E{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.色, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.色, D_ValidationParameter, xlRange)

                                                            '列F 商品名
                                                            xlCellName = String.Format("F{0}:G{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            xlRange.MergeCells = True
                                                            '
                                                            xlCellName = String.Format("F{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter, xlRange)

                                                            '列H サイズ名
                                                            xlCellName = String.Format("H{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter, xlRange)

                                                            '列I 色名
                                                            xlCellName = String.Format("I{0}:K{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            xlRange.MergeCells = True
                                                            '
                                                            xlCellName = String.Format("I{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                            ReDim D_ValidationParameter.CellName(0)
                                                            D_ValidationParameter.CellName(0) = xlCellName
                                                            Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter)
                                                            xlRange = xlSheet.Range(xlCellName)
                                                            Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.すべての値, D_ValidationParameter, xlRange)

                                                            '列M～O,Q 各数量 -----------------------------------------------------------------------------
                                                            For D_Loop1 = 1 To 4
                                                                '列名を設定
                                                                ReDim D_Values(0)
                                                                Select Case D_Loop1
                                                                    Case 1
                                                                        D_Values(0) = "M" '入庫数
                                                                    Case 2
                                                                        D_Values(0) = "N" '出庫数
                                                                    Case 3
                                                                        D_Values(0) = "O" '調整数
                                                                    Case 4
                                                                        D_Values(0) = "Q" '実在庫数
                                                                End Select

                                                                '入力規則
                                                                xlCellName = String.Format("{0}{1}", _
                                                                                           D_Values(0), _
                                                                                           xl1RowMark(ENM_RowMark.空行_開始))
                                                                ReDim D_ValidationParameter.CellName(0)
                                                                D_ValidationParameter.CellName(0) = xlCellName
                                                                Call Me.FNC_MAKE_EXCEL_VALIDATION(ENM_ValidationPattern.各数量, D_ValidationParameter)
                                                                xlRange = xlSheet.Range(xlCellName)
                                                                Call Me.FNC_SET_EXCEL_VALIDATION(ENM_ValidationPattern.各数量, D_ValidationParameter, xlRange)
                                                            Next
                                                            '列M～O,Q 各数量 -----------------------------------------------------------------------------

                                                            If xl1SheetEmptyRowCount.CompareTo(1) > 0 Then
                                                                '空行が複数行ある場合

                                                                '上記で設定した入力規則をコピー＆ペーストする。
                                                                '飛び石の範囲の場合は、連続した範囲で複数に分ける。

                                                                '指定範囲をコピー
                                                                xlCellName = String.Format("A{0}:T{0}", xl1RowMark(ENM_RowMark.空行_開始))
                                                                xlRange = xlSheet.Range(xlCellName)
                                                                xlRange.Copy()

                                                                '指定先にペースト
                                                                xlCellName = String.Format("A{0}:T{1}", xl1RowMark(ENM_RowMark.空行_開始) + 1, xl1RowMark(ENM_RowMark.空行_終了))
                                                                xlRange = xlSheet.Range(xlCellName)
                                                                xlRange.PasteSpecial(xlEnum_XlPasteType.xlPasteAll)

                                                                '個別設定
                                                                Dim xlCellIndex As Integer
                                                                For xlCellIndex = xl1RowMark(ENM_RowMark.空行_開始) To xl1RowMark(ENM_RowMark.合計_終了) - 1 Step 1
                                                                    ''列N 金額
                                                                    'xlCellName = String.Format("N{0}", xlCellIndex)
                                                                    'xlRange = xlSheet.Range(xlCellName)
                                                                    'xlRange.Value = String.Format("=IF(F{0}=""0"",ROUNDDOWN((L{0} * M{0}),0),IF(F{0}=""1"",ROUNDDOWN((G{0} * L{0} * M{0}),0),IF(F{0}=""2"",ROUNDDOWN((L{0} * M{0}),0),"""")))", xlCellIndex)


                                                                    '列R ロス数
                                                                    xlCellName = String.Format("R{0}", xlCellIndex)
                                                                    xlRange = xlSheet.Range(xlCellName)
                                                                    xlRange.Value = String.Format("= P{0}-Q{0}", xlCellIndex) 'ロス数 = 実在庫 - 帳簿在庫
                                                                Next
                                                            End If
                                                        End If

                                                        'タイトル 全体罫線
                                                        xlCellName = String.Format("H{0}:N{0}", xl1RowMark(ENM_RowMark.上層部_終了) - 4)
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Borders.LineStyle = xlEnum_XlLineStyle.xlDouble
                                                        xlRange.Borders.Weight = xlEnum_XlBorderWeight.xlThick

                                                        '大枠 全体罫線
                                                        xlCellName = String.Format("A{0}:T{1}", _
                                                                                   xl1RowMark(ENM_RowMark.明細タイトル_開始), _
                                                                                   xl1RowMark(ENM_RowMark.空行_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Borders.LineStyle = xlEnum_XlLineStyle.xlContinuous
                                                        xlRange.Borders.Weight = xlEnum_XlBorderWeight.xlThin

                                                        '行 明細タイトル 内側水平罫線無し
                                                        xlCellName = String.Format("A{0}:L{1},Q{0}:T{1}", _
                                                                                   xl1RowMark(ENM_RowMark.明細タイトル_開始), _
                                                                                   xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Borders.Item(xlEnum_XlBordersIndex.xlInsideHorizontal).LineStyle = xlEnum_XlLineStyle.xlLineStyleNone

                                                        '行 明細 内側水平罫線
                                                        xlCellName = String.Format("A{0}:T{1}", xl1RowMark(ENM_RowMark.明細_開始), xl1RowMark(ENM_RowMark.空行_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Borders.Item(xlEnum_XlBordersIndex.xlInsideHorizontal).LineStyle = xlEnum_XlLineStyle.xlContinuous
                                                        xlRange.Borders.Item(xlEnum_XlBordersIndex.xlInsideHorizontal).Weight = xlEnum_XlBorderWeight.xlHairline

                                                        '行 明細タイトル 背景色
                                                        xlCellName = String.Format("A{0}:T{1}", xl1RowMark(ENM_RowMark.明細タイトル_開始), xl1RowMark(ENM_RowMark.明細タイトル_終了))
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Interior.ColorIndex = xl1BackColorDetailTitle

                                                        'システムデータ 背景色
                                                        xlCellName = _
                                                        String.Format _
                                                        ( _
                                                         "A{0}:A{1}, B{0}:L{2}, P{0}:P{1}, S{0}:T{1}" _
                                                         , xl1RowMark(ENM_RowMark.明細_開始) _
                                                         , xl1RowMark(ENM_RowMark.空行_終了) _
                                                         , xl1RowMark(ENM_RowMark.明細_終了) _
                                                        )
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Interior.ColorIndex = xl1BackColorSystemData


                                                        'システムデータ 背景色
                                                        xlCellName = _
                                                        String.Format _
                                                        ( _
                                                         " R{0}:R{1}" _
                                                         , xl1RowMark(ENM_RowMark.明細_開始) _
                                                         , xl1RowMark(ENM_RowMark.空行_終了) _
                                                         , xl1RowMark(ENM_RowMark.明細_終了) _
                                                        )
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        xlRange.Interior.ColorIndex = xl1BackColorCalculateData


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

                                                        '全体 ロック無効
                                                        xlCells.Locked = False

                                                        'システム設定領域 ロック有効

                                                        xlCellName = _
                                                          String.Format _
                                                          ( _
                                                           "A{0}:L{1}, A{2}:L{3}, A{4}:A{5}, P{4}:P{5}, R{4}:T{5}" _
                                                           , xl1RowMark(ENM_RowMark.上層部_開始) _
                                                           , xl1RowMark(ENM_RowMark.明細タイトル_終了) _
                                                           , xl1RowMark(ENM_RowMark.明細_開始) _
                                                           , xl1RowMark(ENM_RowMark.明細_終了) _
                                                           , xl1RowMark(ENM_RowMark.空行_開始) _
                                                           , xl1RowMark(ENM_RowMark.空行_終了) _
                                                          )
                                                        xlRange = xlSheet.Range(xlCellName)
                                                        'xlRange.Locked = True

                                                        'シートの保護
                                                        xlSheet.Protect()

                                                        'ブックの保護
                                                        '構造：True、ウィンドウ：False
                                                        xlBook.Protect(Structure:=True, Windows:=False)
                                                        '-------------------- ↑シート全体設定（主に装飾関連）↑ --------------------

                                                        '-------------------- ↓共通↓ --------------------
                                                        'アクティブシートを設定
                                                        xlSheet = xlSheets.Item(1)
                                                        '最初のシートをアクティブにする
                                                        xlSheet.Activate()

                                                        'ファイル名を設定
                                                        D_FileName = _
                                                         String.Format _
                                                         ( _
                                                          "{0}_{1}_{2}_{3}" _
                                                          , xl1FileName _
                                                          , xlTargetDate.ToString("yyyyMMdd") _
                                                          , .Rows(dsRowIndex).Item("Inventory_no") _
                                                          , .Rows(dsRowIndex).Item("STOCK_BA_NAME") _
                                                         )


                                                        '有効ファイル名生成
                                                        D_FileName = Utl_COM.FNC_MakeValidFileName(D_FileName, D_ReplaceString)

                                                        'ファイル名から空白を削除
                                                        D_FileName = D_FileName.Replace(" ", String.Empty).Replace("　", String.Empty)   '半角削除

                                                        D_FileName &= ".xls"

                                                        '作成ファイル名を設定
                                                        ReDim Preserve P_CreateFileName(P_CreateFileName.Length)
                                                        P_CreateFileName(P_CreateFileName.Length - 1) = D_FileName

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
                                                        xlBook.SaveAs _
                                                        ( _
                                                         String.Format("{0}\{1}", P_FullPathName, P_CreateFileName(P_CreateFileName.Length - 1)) _
                                                         , xlConst(0) _
                                                        )
                                                        '-------------------- ↑共通↑ --------------------

                                                    End If
                                                    '-------------------- ↑ページ毎終了行フラグが有効の場合↑ --------------------

                                                Next

                                            End With

                                        End If
                                        '-------------------- ↑在庫報告入力表作成↑ --------------------

                                        '-------------------- ↓共通↓ --------------------
                                        'Excel表示判定
                                        If P_VisibleFlag Then
                                            '有効の場合

                                            For D_Loop1 = 0 To P_CreateFileName.Length - 1
                                                xlBooks.Open(String.Format("{0}\{1}", P_FullPathName, P_CreateFileName(D_Loop1)))
                                            Next

                                            'Excelを表示する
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
                                If Not P_VisibleFlag _
                                OrElse xlErrorFlag Then
                                    'Excelを表示しない場合
                                    'または Excel作成中に失敗した場合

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

                        If Not P_VisibleFlag _
                        OrElse xlErrorFlag Then
                            'Excelを表示しない場合
                            'または Excel作成中に失敗した場合

                            'Excel 本体 終了
                            xlApplication.Quit()
                        End If
                    Finally
                        'Excel 本体 解放
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApplication)
                    End Try
                End If

            End Try

            '_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/ ↑↑↑↑↑Excel出力処理↑↑↑↑↑ _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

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
            If Not IsNothing(D_ValidationParameter) Then
                D_ValidationParameter = Nothing
            End If
            If Not IsNothing(xl1RecordInfo) Then
                xl1RecordInfo = Nothing
            End If
            If Not IsNothing(xl1RecordInfoFilter) Then
                xl1RecordInfoFilter = Nothing
            End If
        End Try

EXIT_FUNCTION:
        FNC_OUTPUT_EXCEL = D_Return
        Exit Function

    End Function


#End Region

#Region " Excel入力規則生成 "

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel入力規則生成
    '*
    '*	引数	：P_ValidationPattern 入力規則パターン
    '*			：P_ValidationParameter 入力規則パラメータ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel入力規則生成
    ''' </summary>
    ''' <param name="P_ValidationPattern">入力規則パターン</param>
    ''' <param name="P_ValidationParameter">入力規則パラメータ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_MAKE_EXCEL_VALIDATION(ByVal P_ValidationPattern As ENM_ValidationPattern, _
                                               ByRef P_ValidationParameter As T_ValidationParameter _
                                               ) As Boolean
        '戻り値
        Dim D_Return As Boolean = False
        '入力メッセージタイトル
        Const D_InputTitle As String = "入力方法 ⇒ 以下の条件に合致する値を入力して下さい。"
        'エラーメッセージタイトル
        Const D_ErrorTitle As String = "入力エラー ⇒ 以下の条件に合致する値を入力して下さい。"
        '
        Try
            With P_ValidationParameter
                '共通初期化

                '入力規則種類
                'すべての値
                .XlDVType = xlEnum_XlDVType.xlValidateInputOnly

                '入力規則エラースタイル
                '中止アイコン
                .XlDVAlertStyle = xlEnum_XlDVAlertStyle.xlValidAlertStop

                '入力規則演算子
                '次の値の間
                .XlFormatConditionOperator = xlEnum_XlFormatConditionOperator.xlBetween

                'オブジェクト式1
                .Formula1 = Nothing

                'オブジェクト式2
                .Formula2 = Nothing

                '未入力無視フラグ
                .IgnoreBlank = True

                '入力メッセージ表示フラグ
                .ShowInput = True

                '入力メッセージタイトル
                .InputTitle = Nothing

                '入力メッセージ
                .InputMessage = Nothing

                'エラーメッセージ表示フラグ
                .ShowError = True

                'エラーメッセージタイトル
                .ErrorTitle = Nothing

                'エラーメッセージ
                .ErrorMessage = Nothing

                '日本語入力規則
                'コントロールなし
                .XlIMEMode = xlEnum_XlIMEMode.xlIMEModeNoControl

                '共通設定
                Select Case P_ValidationPattern

                    Case ENM_ValidationPattern.すべての値

                        '入力メッセージタイトル
                        .InputTitle = D_InputTitle

                        '入力メッセージ
                        .InputMessage = "すべての値"

                    Case ENM_ValidationPattern.商品CD _
                       , ENM_ValidationPattern.サイズ _
                       , ENM_ValidationPattern.色 _
                       , ENM_ValidationPattern.品目区分 _
                       , ENM_ValidationPattern.各数量 _
                       , ENM_ValidationPattern.単価

                        '入力規則種類

                        '任意式
                        .XlDVType = xlEnum_XlDVType.xlValidateCustom

                        '入力メッセージタイトル
                        .InputTitle = D_InputTitle

                        'エラーメッセージタイトル
                        .ErrorTitle = D_ErrorTitle

                        '日本語入力規則
                        '無効
                        .XlIMEMode = xlEnum_XlIMEMode.xlIMEModeDisable

                End Select

                '個別設定
                Select Case P_ValidationPattern

                    Case ENM_ValidationPattern.商品CD

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format("=AND(LEN({0})=LENB({0})," & _
                                            "LEN({0})<=6," & _
                                            "ISERROR(FIND("" "",{0}))," & _
                                            "ISERROR(FIND(""　"",{0}))," & _
                                            "ISERROR(FIND(CHAR(10),{0}))" & _
                                        ")" _
                                       , .CellName(0))
                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "6桁以内" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage

                    Case ENM_ValidationPattern.サイズ

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format("=AND(LEN({0})=LENB({0})," & _
                                            "LEN({0})<=2," & _
                                            "ISERROR(FIND("" "",{0}))," & _
                                            "ISERROR(FIND(""　"",{0}))," & _
                                            "ISERROR(FIND(CHAR(10),{0}))" & _
                                        ")" _
                                       , .CellName(0))

                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "2桁以内" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage

                    Case ENM_ValidationPattern.色

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format("=AND(LEN({0})=LENB({0})," & _
                                            "LEN({0})<=2," & _
                                            "ISERROR(FIND("" "",{0}))," & _
                                            "ISERROR(FIND(""　"",{0}))," & _
                                            "ISERROR(FIND(CHAR(10),{0}))" & _
                                        ")" _
                                       , .CellName(0))
                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "2桁以内" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage


                    Case ENM_ValidationPattern.品目区分

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format _
                         ( _
                           "=AND(LEN({0})=LENB({0})," & _
                                "ISNUMBER({0})," & _
                                "{0}>=0," & _
                                "{0}<=999," & _
                                "ISERROR(FIND("" "",{0}))," & _
                                "ISERROR(FIND(""　"",{0}))," & _
                                "ISERROR(FIND(CHAR(10),{0}))" & _
                                ")" _
                                , .CellName(0) _
                         )

                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "数字" & System.Environment.NewLine
                        .InputMessage &= "整数のみ" & System.Environment.NewLine
                        .InputMessage &= "0以上" & System.Environment.NewLine
                        .InputMessage &= "999以下" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage

                    Case ENM_ValidationPattern.各数量

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format _
                         ( _
                          "=AND(LEN({0})=LENB({0})," & _
                                "ISNUMBER({0})," & _
                                "{0}>=-999999999," & _
                                "{0}<=999999999," & _
                                "ISERROR(FIND("" "",{0}))," & _
                                "ISERROR(FIND(""　"",{0}))," & _
                                "ISERROR(FIND(CHAR(10),{0}))" & _
                                ")" _
                          , .CellName(0) _
                         )

                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "数字" & System.Environment.NewLine
                        .InputMessage &= "整数のみ" & System.Environment.NewLine
                        .InputMessage &= "-99999999以上" & System.Environment.NewLine
                        .InputMessage &= "999999999以下" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage
                    Case ENM_ValidationPattern.単価

                        'オブジェクト式1
                        .Formula1 = _
                         String.Format _
                         ( _
                          "=AND(LEN({0})=LENB({0}),ISNUMBER({0}),{0}-ROUNDDOWN({0},2)=0,{0}>=-999999999.99,{0}<=999999999.99,ISERROR(FIND("" "",{0})),ISERROR(FIND(""　"",{0})),ISERROR(FIND(CHAR(10),{0})))" _
                          , .CellName(0) _
                         )

                        '入力メッセージ
                        .InputMessage = "半角" & System.Environment.NewLine
                        .InputMessage &= "数字" & System.Environment.NewLine
                        .InputMessage &= "小数点2桁以内" & System.Environment.NewLine
                        .InputMessage &= "-999999999.99以上" & System.Environment.NewLine
                        .InputMessage &= "999999999.99以下" & System.Environment.NewLine
                        .InputMessage &= "スペース入力禁止" & System.Environment.NewLine
                        .InputMessage &= "改行入力禁止"

                        'エラーメッセージ
                        .ErrorMessage = .InputMessage



                End Select

            End With

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_MAKE_EXCEL_VALIDATION = D_Return
        Exit Function

    End Function

#End Region

#Region " Excel入力規則設定 "

    '*********************************************************************************************************
    '*
    '*	処理概要：Excel入力規則設定
    '*
    '*	引数	：P_ValidationPattern 入力規則パターン
    '*			：P_ValidationParameter 入力規則パラメータ
    '*			：P_xlRange Excel レンジ
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' Excel入力規則設定
    ''' </summary>
    ''' <param name="P_ValidationPattern">入力規則パターン</param>
    ''' <param name="P_ValidationParameter">入力規則パラメータ</param>
    ''' <param name="P_xlRange">Excel レンジ</param>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SET_EXCEL_VALIDATION(ByVal P_ValidationPattern As ENM_ValidationPattern, _
                                              ByVal P_ValidationParameter As T_ValidationParameter, _
                                              ByRef P_xlRange As Object _
                                              ) As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        '
        Try
            With P_ValidationParameter
                '
                P_xlRange.Validation.Delete()
                '
                '個別設定
                Select Case P_ValidationPattern
                    Case ENM_ValidationPattern.すべての値
                        P_xlRange.Validation.Add(Type:=.XlDVType, AlertStyle:=.XlDVAlertStyle)
                    Case ENM_ValidationPattern.商品CD, _
                         ENM_ValidationPattern.サイズ, _
                         ENM_ValidationPattern.色, _
                         ENM_ValidationPattern.品目区分, _
                         ENM_ValidationPattern.各数量, _
                         ENM_ValidationPattern.単価
                        P_xlRange.Validation.Add(Type:=.XlDVType, AlertStyle:=.XlDVAlertStyle, Formula1:=.Formula1)
                End Select
                '
                P_xlRange.Validation.IgnoreBlank = .IgnoreBlank
                P_xlRange.Validation.ShowInput = .ShowInput
                P_xlRange.Validation.InputTitle = .InputTitle
                P_xlRange.Validation.InputMessage = .InputMessage
                P_xlRange.Validation.ShowError = .ShowError
                P_xlRange.Validation.ErrorTitle = .ErrorTitle
                P_xlRange.Validation.ErrorMessage = .ErrorMessage
                P_xlRange.Validation.IMEMode = .XlIMEMode
                '
            End With
            '
            '戻り値を設定
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_SET_EXCEL_VALIDATION = D_Return
        Exit Function

    End Function

#End Region

#End Region

#Region " ステータス表示 "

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

            ''ステータスを設定
            'Call Me.Ctl_MOD_IFO1.FNC_SET_IFO(D_Message)
            Me.STT_MSG.Panels(1).Text = D_Message

            ''再描画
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

#Region " 固有機能 "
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
    Private Function FNC_MAKE_VALID_VALUE(ByVal P_Value As String, ByVal P_Pattern As ENM_VLD_VAL_PTN, ByVal P_IsTrim As Boolean) As String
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
            '
            'Trim処理
            If P_IsTrim Then
                D_Return = D_Return.Trim
            End If
            '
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
    Private Function FNC_VALID_VALUE(ByVal P_Value As String, ByVal P_Pattern As ENM_VLD_VAL_PTN, ByVal P_IsTrim As Boolean) As Boolean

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
    '    Private Function FNC_VALID_CODE(ByVal P1 As String, ByVal P2 As String, ByVal P3 As String) As Boolean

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
    '            If Not ((D_Valid(0) AndAlso Not D_Valid(1)) OrElse _
    '                    (D_Valid(0) AndAlso D_Valid(1))) Then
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
        Dim D_RTN As String = String.Empty

        Try
            'ループカウンタ
            Dim D_Loop As Integer
            '
            D_RTN = P1
            For D_Loop = 0 To P2 - 1
                If D_Loop.Equals(0) Then
                    D_RTN &= Space(1)
                ElseIf D_Loop.CompareTo(0) > 0 Then
                    D_RTN &= ","
                End If
                'D_RTN &= String.Format("{0}={1}", P3(D_Loop), P4(D_Loop))
                D_RTN &= String.Format("{1}", P3(D_Loop), P4(D_Loop))
            Next

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_FUNCTION:
        FNC_MAKE_STORED = D_RTN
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
    Private Function FNC_MAKE_SQL_VALUE(ByVal P_Value As String, ByVal P_Pattern As ENM_VLD_VAL_PTN, ByVal P_IsTrim As Boolean) As String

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
#End Region

#Region " 棚卸準備ファイル "

    '*********************************************************************************************************
    '*
    '*	処理概要：KS_F501 棚卸準備ファイル 参照
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' KS_F501 棚卸準備ファイル 参照
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_CS_F501() As Boolean

        '戻り値
        Dim D_RTN As Boolean = False

        Try
            Dim D_IDX As Integer = 0
            'データテーブル
            Dim D_DataTable As DataTable

            'SQL文を設定
            Me.D_SQL = "SPC_CS_F501_INQ1"

            'データ取得
            D_DataTable = Utl_RDB.FNC_GET_TBL(Me.D_SQL)

            'レイアウトロジック中断
            Me.SHT_明細.SuspendLayout()
            '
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
                        If Not IsDBNull(.Item("INVENTORY_DAY")) Then
                            SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_DAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_DAY"), Nothing), "yy/MM/dd")
                        End If
                        '
                        If Not IsNothing(.Item("STOCK_BACD")) AndAlso Not IsDBNull(.Item("STOCK_BACD")) AndAlso Not .Item("STOCK_BACD").Equals("") Then
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD").Value = CInt(.Item("STOCK_BACD"))
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BA_NAME").Value = .Item("STOCK_BA_NAME")
                        Else
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD").Value = Nothing
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BA_NAME").Value = Nothing
                        End If
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_ADD_USER").Value = .Item("ADD_USER")
                        SHT_明細.Rows(D_IDX).Item("DSP_ADD_USER_NAME").Value = .Item("ADD_USER_NAME")
                        ''
                    End With
                Next
            End If

            '戻り値を設定
            D_RTN = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'Call Utl_RDB.FNC_DPS_TBL(D_DataTable)
            'レイアウトロジック再開
            Me.SHT_明細.ResumeLayout()
        End Try

EXIT_FUNCTION:
        FNC_REF_CS_F501 = D_RTN
        Exit Function

    End Function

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

End Class