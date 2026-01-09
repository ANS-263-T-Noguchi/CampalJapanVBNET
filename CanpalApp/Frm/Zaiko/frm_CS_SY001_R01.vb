'****************************************************************************************************
'*
'* Summary         : 出荷指示送信ファイル作成
'*
'* Create Date     : 2016/06/24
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
Imports System.Windows.Forms
Imports System.IO
Imports System.Drawing
Imports Common
Imports GrapeCity.Win.Editors

''' <summary>
''' 出荷指示送信ファイル作成
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_SY001_R01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "インターフェース"
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE

    Public Property ADD_FLG As Boolean Implements intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements intKenKbn.USE_FLG

#End Region

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_SYUKA_SOKO
        TXT_SYUKA_SOKO2
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_SY001_R01"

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
    Private D_PRG_VER As String = "Ver.2016.08.23"

    ' ''' <summary>
    ' ''' data changed flag (if data registered or updated, return True)
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private P_Changed As Boolean = False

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
            TXT_BATCH_NO_FR.Focus()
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
                'Case TXT_INPUT_TANCD.Name
                '    Call SUB_REF_INPUT_TANCD()
                Case TXT_SYUKA_SOKO.Name
                    Call SUB_REF_SYUKA_SOKO1()
                Case TXT_SYUKA_SOKO2.Name
                    Call SUB_REF_SYUKA_SOKO2()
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
            Utl_COM.FNC_SAV_PRT(Me)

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
            'CSV保存
            Call FNC_SAV_CSV()
            '
            Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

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
            '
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
            '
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
        '
        RemoveHandler Me.TXT_SYUKA_SOKO.Leave, AddressOf TXT_Key_Leave
        RemoveHandler Me.TXT_SYUKA_SOKO2.Leave, AddressOf TXT_Key_Leave
        '
    End Sub

    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        SUB_RMV_EVT()
        '
        AddHandler Me.TXT_SYUKA_SOKO.Leave, AddressOf TXT_Key_Leave
        AddHandler Me.TXT_SYUKA_SOKO2.Leave, AddressOf TXT_Key_Leave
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
            '  出荷日 = 翌営業日
            '-------------------------------------------
            '指定しないのでコメントアウト
            'Me.TXT_SYUKA_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(D_S001_001, 1)
            '-------------------------------------------
            '  出荷倉庫 = 3:渋沢倉庫を初期表示
            '-------------------------------------------
            '指定しないのでコメントアウト
            'TXT_SYUKA_SOKO.Text = "3"
            'Call SUB_REF_SYUKA_SOKO1()
            '-------------------------------------------
            '
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO2, TXT_SYUKA_SOKO2.Text)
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

    ''' <summary>
    ''' 処理モードセット
    ''' </summary>
    ''' <param name="P1">モード</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_MOD(ByVal P1 As String)
        Try
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("R")
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '----------------------------------------------
            '
            'フォーカス位置の初期化
            If P1 = "P" Then
                TXT_BATCH_NO_FR.Focus()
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
            '--------------------------------------
            'バッチNo
            '--------------------------------------
            If Not (TXT_BATCH_NO_FR.Text.Equals("")) AndAlso Not (TXT_BATCH_NO_TO.Text.Equals("")) Then
                If Val(TXT_BATCH_NO_FR.Text) > Val(TXT_BATCH_NO_TO.Text) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_BATCH_NO_FR, LBL_BATCH_NO, CNS_COM.C_MSG_ERR_TTL)
                    D_RTN = False
                End If
            End If

            '--------------------------------------
            ' 出荷指示No
            '--------------------------------------
            If Not (TXT_SYUKA_SIJI_NO_FR.Text.Equals("")) AndAlso Not (TXT_SYUKA_SIJI_NO_TO.Text.Equals("")) Then
                If TXT_SYUKA_SIJI_NO_FR.Text > TXT_SYUKA_SIJI_NO_TO.Text Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SIJI_NO_FR, LBL_SYUKA_SIJI_NO, CNS_COM.C_MSG_ERR_TTL)
                    D_RTN = False
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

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
                Case TXT_SYUKA_SOKO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                    '
                Case TXT_SYUKA_SOKO2.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO2, D_SQL, False, Me.Name)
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
            '
            Select Case P1
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SYUKA_SOKO1()
                    '
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO2
                    TXT_SYUKA_SOKO2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SYUKA_SOKO2()
                    '
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXE() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_STS As Boolean = False
        Dim D_MSG_RTN As DialogResult = DialogResult.No
        '
        Dim D_SET As New DataSet
        Dim D_TBL As New DataTable
        '
        Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing

        '
        Try
            'エラーチェック
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            Dim D_JNL As UTL_RPT = Nothing
            '
            '確認
            D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_SAV_PDF, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            '
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_SUB
            End If
            '
            '出力時のボタン制御
            FNC_KEY.Enabled = False
            'カーソル待機状態
            Cursor.Current = Cursors.WaitCursor
            '
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
            Call Utl_COM.P_FRM_WIT.show()
            '
            '------------------------------------------------------------------
            ' SQL指定
            '------------------------------------------------------------------
            D_SQL = "SPC_CS_SY001_RPT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BATCH_NO_FR) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BATCH_NO_TO) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SIJI_NO_FR) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SIJI_NO_TO) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO2)
            '
            '------------------------------------------------------------------
            ' データテーブル取得
            '------------------------------------------------------------------
            D_SET = Utl_RDB.FNC_GET_DAT(D_SQL)
            '
            D_TBL = D_SET.Tables(0)
            ' 
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            If D_TBL.Rows.Count > 0 Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(I)
                        Select Case .Item("id")
                            Case "9999" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_BATCH_NO_FR.Focus()
                                '
                            Case "1"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_BATCH_NO_FR, LBL_BATCH_NO, .Item("message"))
                                Me.TXT_BATCH_NO_FR.Focus()
                            Case "2"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_BATCH_NO_TO, LBL_BATCH_NO, .Item("message"))
                                Me.TXT_BATCH_NO_TO.Focus()
                                '
                            Case "3"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_SYUKA_DAY, LBL_SYUKA_DAY, .Item("message"))
                                Me.TXT_SYUKA_DAY.Focus()
                                '
                            Case "4"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_SYUKA_SIJI_NO_FR, LBL_SYUKA_SIJI_NO, .Item("message"))
                                Me.TXT_SYUKA_SIJI_NO_FR.Focus()
                            Case "5"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_SYUKA_SIJI_NO_TO, LBL_SYUKA_SIJI_NO, .Item("message"))
                                Me.TXT_SYUKA_SIJI_NO_TO.Focus()
                                '
                            Case "11"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, .Item("message"))
                                Me.TXT_SYUKA_SOKO.Focus()
                            Case "12"
                                Call Utl_Err.FNC_ERR_ADD(Me.TXT_SYUKA_SOKO2, LBL_SYUKA_SOKO2, .Item("message"))
                                Me.TXT_SYUKA_SOKO2.Focus()
                                '
                        End Select
                    End With
                Next I
                '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '------------------------------------------------------------------
            ' データのチェックを実施し、データが存在する場合、ファイルを出力
            '------------------------------------------------------------------
            '⇒共通へ移動。
            ''--------------------------------------------------------
            '' 出荷指示CSV
            ''--------------------------------------------------------
            'D_RPT_TBL = D_SET.Tables(1)
            'If D_RPT_TBL.Rows.Count > 0 Then
            '    '
            '    Call Me.FNC_SAV_CSV(D_SQL, D_RPT_TBL, "出荷指示送信ファイル")
            '    '
            '    D_STS = True
            '    '
            'End If
            'D_RPT_TBL.Clear()

            ''--------------------------------------------------------
            '' ピッキングリスト
            ''--------------------------------------------------------
            'D_RPT_TBL = D_SET.Tables(2)
            'If D_RPT_TBL.Rows.Count > 0 Then
            '    '
            '    '
            '    'ここにピッキングリスト出力追加
            '    '
            '    D_STS = True
            '    '
            'End If
            'D_RPT_TBL.Clear()
            ''--------------------------------------------------------
            '' 荷揃リスト
            ''--------------------------------------------------------
            'If D_SET.Tables(3).Rows.Count > 0 Then
            '    D_RPT_TBL = D_SET.Tables(3)
            '    '
            '    Call Me.FNC_SAV_LST(D_RPT_TBL)
            '    '
            '    D_STS = True
            '    '
            'End If
            'D_RPT_TBL.Clear()
            '
            '------------------------------------------------------------------
            ' データのチェックを実施し、データが存在する場合、ファイルを出力
            '------------------------------------------------------------------
            D_STS = Cls_RPT.FNC_EXE_PRT_RPT_SY001_R01(Me, D_SET)
            '
            If D_STS Then
                D_RTN = True
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
EXIT_FUNCTION:
        Catch ex As Exception
            D_RTN = False
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            '出力時のボタン制御とカーソルをデフォルトに
            Me.Cursor = Cursors.Default
            Me.FNC_KEY.Enabled = True
            '
            Call Utl_COM.P_FRM_WIT.Hide()
        End Try
        '
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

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

    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SAV_CSV()
        Call FNC_CMD_EXE()
EXIT_SUB:
        Exit Sub
    End Sub


#End Region

#Region "出荷倉庫参照"

    ''' <summary>
    ''' 出荷先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_SYUKA_SOKO1()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                  Utl_COM.FNC_UPD_USR & "," & _
                                  Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO)
            If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_SOKO, DSP_SYUKA_SOKO_NAME, D_SQL) Then
                'Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
            '
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
        End If
    End Sub

    ''' <summary>
    ''' 出荷先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_SYUKA_SOKO2()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO2, TXT_SYUKA_SOKO2.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                  Utl_COM.FNC_UPD_USR & "," & _
                                  Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO2)
            If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_SOKO2, DSP_SYUKA_SOKO_NAME2, D_SQL) Then
                'Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
            '
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO2, TXT_SYUKA_SOKO2.Text)
        End If
    End Sub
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

#Region "CSV出力"

    '    ''' <summary>
    '    ''' CSV保存
    '    ''' </summary>
    '    ''' <param name="P1">データ用 SQL</param>
    '    ''' <param name="OP1">帳票タイトル</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv")
    '        Dim D_RPT_TBL As DataTable = P2
    '        Dim D_SAV_DLG As New SaveFileDialog()
    '        Dim D_DAT_DTL As String = ""
    '        Dim D_DAT_HED As String = ""
    '        Dim D_STM_WIT As StreamWriter = Nothing
    '        Dim I As Integer = 0
    '        Dim J As Integer = 0
    '        '
    '        Dim D_PRE_SYUKA_SOKO As String = ""
    '        Dim D_PRE_SYUKA_DAY As String = ""
    '        '
    '        Try
    '            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
    '                'データ無し
    '                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            I = 0

    '            For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
    '                '
    '                '----------------------------------------------------
    '                ' １行目の場合は、比較用変数に倉庫コードを格納
    '                '----------------------------------------------------
    '                If I = 0 Then
    '                    D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString
    '                    D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
    '                End If
    '                '
    '                '書出用文字列の初期化
    '                D_DAT_DTL = ""
    '                '
    '                '--------------------------------------------------------------
    '                ' 一行目、あるいは倉庫コード・出荷日が違う場合
    '                ' 新しくファイルの設定を実行
    '                '--------------------------------------------------------------
    '                If I = 0 OrElse _
    '                   Not (D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString) OrElse _
    '                   Not (D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString) Then
    '                    '
    '                    D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString
    '                    D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
    '                    '
    '                    If I > 0 Then
    '                        D_STM_WIT.Close()
    '                        D_STM_WIT = Nothing
    '                    End If
    '                    '
    '                    D_SAV_DLG = New SaveFileDialog()
    '                    '
    '                    'ファイル名を指定
    '                    '初期値：パラメータ_(倉庫コード)_(倉庫名)_yyyyMMdd(出荷日).csv
    '                    D_SAV_DLG.FileName = OP1 & "_" & _
    '                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString & "_" & _
    '                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO_NAME"), 0).ToString & "_" & _
    '                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
    '                    '
    '                    If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
    '                        D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
    '                    End If
    '                    '
    '                    '初期値はデスクトップディレクトリ
    '                    D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
    '                    '
    '                    '実際部分と照合して書く
    '                    D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
    '                    D_SAV_DLG.FilterIndex = 1
    '                    D_SAV_DLG.Title = "保存先のファイルを選択してください"
    '                    D_SAV_DLG.RestoreDirectory = True
    '                    D_SAV_DLG.OverwritePrompt = True
    '                    D_SAV_DLG.CheckPathExists = True
    '                    '
    '                    If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
    '                        '
    '                        '新しいストリームの設定を実行
    '                        D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
    '                        '
    '                    Else
    '                        'キャンセルした場合、保存を中断し、
    '                        '出力処理を中断する
    '                        MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                        GoTo EXIT_FUNC
    '                        '
    '                    End If
    '                End If
    '                '
    '                '----------------------------------------------------
    '                ' 出力データの作成
    '                '----------------------------------------------------
    '                For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
    '                    If D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_SOKO") OrElse _
    '                       D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_SOKO_NAME") OrElse _
    '                       D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_DAY") Then
    '                        '
    '                        ' 出力対象でないカラム名の場合出力しない
    '                        ' この場合、ファイル名用の倉庫コード・倉庫名・出荷日
    '                        '
    '                    Else
    '                        Select Case D_RPT_TBL.Columns(J).DataType.Name
    '                            Case "Byte", "Int16", "Int32", "Int64", "SByte", "UInt16", "UInt32", "UInt64", "Decimal", "Double", "Single"
    '                                D_DAT_DTL &= Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J), "0") & ","
    '                            Case "DateTime", "TimeSpan"
    '                                If IsDBNull(D_RPT_TBL.Rows(I).Item(J)) OrElse IsNothing(D_RPT_TBL.Rows(I).Item(J)) Then
    '                                    D_DAT_DTL &= """"","
    '                                Else
    '                                    D_DAT_DTL &= """" & Format(D_RPT_TBL.Rows(I).Item(J), "yyyy/MM/dd") & ""","
    '                                End If
    '                            Case "Byte[]"
    '                                '空で出力
    '                                D_DAT_DTL &= """"","
    '                            Case Else
    '                                D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
    '                        End Select
    '                    End If
    '                Next J
    '                '
    '                '----------------------------------------------------
    '                ' ファイルに、明細を書き出しする
    '                '----------------------------------------------------
    '                D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
    '            Next I
    '            '
    '            MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            '
    'EXIT_FUNC:
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        Finally
    '            If Not IsNothing(D_STM_WIT) Then
    '                D_STM_WIT.Close()
    '                D_STM_WIT = Nothing
    '            End If
    '            If Not IsNothing(D_RPT_TBL) Then
    '                D_RPT_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub
#End Region


#Region "荷揃リスト出力"

    ' ''' <summary>
    ' ''' 荷揃リスト出力
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub FNC_SAV_LST(P1 As DataTable)
    '    Dim D_RPT_TBL As DataTable = P1
    '    Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
    '    '
    '    D_RPT = New rpt_CS_SY002_R01
    '    '
    '    Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
    '    If D_PRT <> "" Then
    '        D_RPT.Document.Printer.PrinterName = D_PRT
    '    End If
    '    '
    '    Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text & " プレビュー")
    '    '
    '    D_RPT_TBL.Clear()
    '    '
    'End Sub
    '    ''' <summary>
    '    ''' 荷揃リスト出力
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SAV_LST(ByRef P1 As DataTable)
    '        Dim D_RPT_TBL As DataTable
    '        'Dim D_RPT As rpt_CS_SY002_R01
    '        '
    '        Dim D_PRE_SOKO As String = ""
    '        Dim D_SOKO As String = ""
    '        '
    '        Dim D_FIL_NAM As String = ""
    '        '
    '        Dim dt As DataTable
    '        Dim r As DataRow
    '        'データセットの初期設定
    '        dt = P1.Clone
    '        '
    '        For Each rowSource As DataRow In P1.Select()
    '            '
    '            '現行の出庫倉庫コードを取得
    '            D_SOKO = rowSource.Item("SYUKA_SOKO").ToString

    '            'ファイル名を取得
    '            'ファイル名(倉庫コード_倉庫名_現在時刻)
    '            D_FIL_NAM = Me.DSP_TITLE.Text & _
    '                          Utl_COM.FNC_CNV_NUL(rowSource.Item("SYUKA_SOKO"), "") & "_" & _
    '                          Utl_COM.FNC_CNV_NUL(rowSource.Item("SYUKA_SOKO_NAME"), "") & "_" & _
    '                          Format(Now, "yyyyMMddHHmmss")
    '            '
    '            '--------------------------------------------------------
    '            ' 1行目でない場合、
    '            ' あるいは、前行の出庫倉庫コードと、
    '            ' 現在の行の出庫倉庫コードに相違がある場合
    '            '--------------------------------------------------------
    '            If Not (D_PRE_SOKO.Equals("")) AndAlso Not (D_SOKO.Equals(D_PRE_SOKO)) Then
    '                '
    '                'プリントテーブルに、コピーした行を追加
    '                D_RPT_TBL = dt

    '                '
    '                'リストを出力する
    '                Call Me.FNC_RPT_LST(D_RPT_TBL, D_FIL_NAM)
    '                '
    '                'テーブルのクリア
    '                D_RPT_TBL.Clear()
    '                '
    '            End If
    '            '
    '            '現在の行の出庫倉庫コードを格納
    '            D_PRE_SOKO = D_SOKO
    '            '
    '            '--------------------------------------------------------
    '            ' データテーブルのコピー
    '            '--------------------------------------------------------
    '            r = dt.NewRow
    '            For n As Integer = 0 To rowSource.ItemArray.Length - 1
    '                r(n) = rowSource(n)
    '            Next
    '            dt.Rows.Add(r)
    '            '--------------------------------------------------------
    '        Next
    '        'プリントテーブルに、コピーした行を追加
    '        D_RPT_TBL = dt
    '        '
    '        'リストを出力する
    '        Call Me.FNC_RPT_LST(D_RPT_TBL, D_FIL_NAM)

    '        D_RPT_TBL.Clear()
    '        '
    '    End Sub


    '    Private Sub FNC_RPT_LST(ByRef P1 As DataTable, ByVal P2 As String)
    '        Dim D_RPT As rpt_CS_SY002_R01
    '        Dim D_PRT_TTL As String = ""
    '        '
    '        If IsNothing(P1) Then
    '            Exit Sub
    '        End If
    '        '
    '        D_RPT = New rpt_CS_SY002_R01
    '        '
    '        Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
    '        If D_PRT <> "" Then
    '            D_RPT.Document.Printer.PrinterName = D_PRT
    '        End If

    '        D_PRT_TTL = P2
    '        '
    '        'Call UTL_RPT.FNC_SET_RPT(D_RPT, P1, Me.DSP_TITLE.Text & " プレビュー")
    '        Call UTL_RPT.FNC_SET_RPT(D_RPT, P1, D_PRT_TTL)
    'EXIT_SUB:
    '    End Sub

#End Region


End Class