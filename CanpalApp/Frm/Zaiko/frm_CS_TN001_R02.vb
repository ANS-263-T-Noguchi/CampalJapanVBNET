'****************************************************************************************************
'*
'* Summary         : 在庫棚卸表作成
'*
'* Create Date     : 2016/08/01
'* Author          : M.Togashi
'*
'* Last Update     : 2021/12/07
'* Updater         : K.Kimura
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
''' 在庫棚卸表作成
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_TN001_R02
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
        TXT_STOCK_BACD_FR
        TXT_STOCK_BACD_TO
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_TN001_R02"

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
    Private D_PRG_VER As String = "Ver.2016.08.01"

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
                Case TXT_INVENTORY_DAY.Name, TXT_STOCK_BACD_FR.Name, TXT_STOCK_BACD_TO.Name
                    If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_INVENTORY_DAY, TXT_INVENTORY_DAY.Text) OrElse _
                       FNC_KEY_CHK(D_RCV_LST_IDX.TXT_STOCK_BACD_FR, TXT_STOCK_BACD_FR.Text) OrElse _
                       FNC_KEY_CHK(D_RCV_LST_IDX.TXT_STOCK_BACD_TO, TXT_STOCK_BACD_TO.Text) Then
                        Call FNC_REF_CS_F502()
                    End If
                    '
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
            '出力
            Call FNC_CMD_RPT()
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
            'CSV保存
            Call FNC_SAV_CSV()
            Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

            ''PDF保存
            'Call FNC_SAV_PDF()
            'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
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
            'CSV保存
            Call FNC_SAV_CSV()
            Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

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
            '棚卸ファイル 参照
            Call Me.FNC_REF_CS_F502()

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
        RemoveHandler Me.TXT_INVENTORY_DAY.Leave, AddressOf TXT_Key_Leave
        RemoveHandler Me.TXT_STOCK_BACD_FR.Leave, AddressOf TXT_Key_Leave
        RemoveHandler Me.TXT_STOCK_BACD_TO.Leave, AddressOf TXT_Key_Leave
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
        AddHandler Me.TXT_INVENTORY_DAY.Leave, AddressOf TXT_Key_Leave
        AddHandler Me.TXT_STOCK_BACD_FR.Leave, AddressOf TXT_Key_Leave
        AddHandler Me.TXT_STOCK_BACD_TO.Leave, AddressOf TXT_Key_Leave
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
            Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, D_PRG_VER)
            '-------------------------------------------
            ' 初期値セット
            '-------------------------------------------
            '
            '-------------------------------------------
            ' ラジオボタン初期化
            '-------------------------------------------
            '-------------------------------------------
            ' KEYセット
            '-------------------------------------------
            Call SUB_KEY_CLR()
            '-------------------------------------------
            ' 棚卸準備ファイル 参照
            '-------------------------------------------
            Call Me.FNC_REF_CS_F502()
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
            ''
            '------------------------------------------------------------------
            ' KEY空欄チェック
            '------------------------------------------------------------------
            If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_DAY.Value, Nothing)) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_DAY, LBL_INVENTORY_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If

            ''--------------------------------------
            ''日付チェック
            ''--------------------------------------
            ''If TXT_TARGET_DATE_FR.Value > TXT_TARGET_DATE_TO.Value Then
            ''    Call Utl_Err.FNC_ERR_ADD(TXT_TARGET_DATE_FR, LBL_TARGET_DATE, CNS_COM.C_MSG_ERR_TTL)
            ''    D_RTN = False
            ''End If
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
    ''' データの取得
    ''' </summary>
    ''' <remarks></remarks>
    Private Function FNC_GET_DAT() As DataTable
        Dim D_RTN_TBL As DataSet = Nothing
        FNC_GET_DAT = Nothing
        Try
            '------------------------------------------------------------------
            ' SQL指定
            '------------------------------------------------------------------
            D_SQL = "SPC_CS_TN001_R02 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_INVENTORY_DAY) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD_FR) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD_TO)
            '
            '------------------------------------------------------------------
            ' データテーブル取得
            '------------------------------------------------------------------
            D_RTN_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            If D_RTN_TBL.Tables.Count > 0 Then
                FNC_GET_DAT = D_RTN_TBL.Tables(0)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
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
                Case TXT_STOCK_BACD_FR.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD_FR, D_SQL, False, Me.Name)
                    '
                Case TXT_STOCK_BACD_TO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD_TO, D_SQL, False, Me.Name)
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
                Case D_RCV_LST_IDX.TXT_STOCK_BACD_FR
                    TXT_STOCK_BACD_FR.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_REF_CS_F502()
                Case D_RCV_LST_IDX.TXT_STOCK_BACD_TO
                    TXT_STOCK_BACD_TO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_REF_CS_F502()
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

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <param name="P1">出力先 1:RPT 2:PDF 3:CSV</param>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXE(ByVal P1 As Integer) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = DialogResult.No

        Dim CSV_DATE As String = Now.ToString("_yyyyMMddHHmmss")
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
            Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
            '
            '確認
            Select Case P1
                Case 1
                    D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_PRT_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                Case 2, 3
                    D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_SAV_PDF, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End Select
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
            D_RPT_TBL = FNC_GET_DAT()
            '
            If D_RPT_TBL.Rows.Count > 0 Then
                D_RPT = New rpt_CS_TN001_R02()
                'CType(D_RPT, rpt_CC_UK110_R01).P_MAX_CNT = D_RPT_TBL.Rows.Count
                '
                Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
                If D_PRT <> "" Then
                    D_RPT.Document.Printer.PrinterName = D_PRT
                End If
                '
                Select Case P1
                    Case 1
                        Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text & " プレビュー")
                    Case 2
                        Call UTL_RPT.FNC_SAV_PDF(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text)
                    Case 3
                        Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text & CSV_DATE)
                End Select
                '
                D_RTN = True
                '
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)

                '棚卸ファイル 参照
                Call SUB_KEY_CLR()
                Call Me.FNC_REF_CS_F502()

            End If
            '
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

    ''' <summary>
    ''' レポート出力
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_RPT()
        Call FNC_CMD_EXE(1)
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' PDF保存
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SAV_PDF()
        Call FNC_CMD_EXE(2)
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SAV_CSV()
        Call FNC_CMD_EXE(3)
EXIT_SUB:
        Exit Sub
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
    ''' CS_F501 棚卸準備ファイル 参照
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_CS_F502() As Boolean

        '戻り値
        Dim D_RTN As Boolean = False

        Try
            Dim D_IDX As Integer = 0
            'データテーブル
            Dim D_DataTable As DataTable

            'SQL文を設定
            Me.D_SQL = "SPC_CS_F502_INQ2 " &
                       Utl_RDB.FNC_SQL_VAL(Me.TXT_INVENTORY_DAY) & "," & _
                       Utl_RDB.FNC_SQL_VAL(Me.TXT_STOCK_BACD_FR) & "," & _
                       Utl_RDB.FNC_SQL_VAL(Me.TXT_STOCK_BACD_TO)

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
                        SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_DAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_DAY"), Nothing), "yy/MM/dd")
                        SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_NO"), Nothing)
                        '
                        If Not IsNothing(.Item("STOCK_BACD")) AndAlso Not IsDBNull(.Item("STOCK_BACD")) AndAlso Not .Item("STOCK_BACD").Equals("") Then
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD").Value = CInt(.Item("STOCK_BACD"))
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BA_NAME").Value = .Item("STOCK_BA_NAME")
                        Else
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BACD").Value = Nothing
                            SHT_明細.Rows(D_IDX).Item("DSP_STOCK_BA_NAME").Value = Nothing
                        End If
                        '
                        '
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_DAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("TORIKOMI_DAY"), Nothing), "yy/MM/dd")
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_USER").Value = .Item("TORIKOMI_USER")
                        SHT_明細.Rows(D_IDX).Item("DSP_TORIKOMI_USER_NAME").Value = .Item("TORIKOMI_USER_NAME")
                        ''
                        SHT_明細.Rows(D_IDX).Item("DSP_INVENTORY_UPDAY").Value = Format(Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_UPDAY"), Nothing), "yy/MM/dd")
                    End With
                Next
            End If

            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_INVENTORY_DAY, TXT_INVENTORY_DAY.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_STOCK_BACD_FR, TXT_STOCK_BACD_FR.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_STOCK_BACD_TO, TXT_STOCK_BACD_TO.Text)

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
        FNC_REF_CS_F502 = D_RTN
        Exit Function

    End Function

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


#End Region


End Class