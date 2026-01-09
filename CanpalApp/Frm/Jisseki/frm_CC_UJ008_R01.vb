'****************************************************************************************************
'*
'* Summary         : 年令表
'*
'* Create Date     : 2016/09/15
'* Author          : A263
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
Imports System.Drawing
Imports Common
Imports GrapeCity.Win.Editors
''' <summary>
''' 年令表
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_UJ008_R01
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
        TXT_INPUT_TANCD
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_UJ008_R01"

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
    Private D_PRG_VER As String = "Ver.2016.10.04"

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
            TXT_SIME_DAY.Focus()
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
            'Select Case sender.name
            '    Case Else
            '        GoTo EXIT_SUB

            'End Select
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
            'PDF保存
            Call FNC_SAV_PDF()
            Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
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
    End Sub

    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        SUB_RMV_EVT()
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
            Me.TXT_SIME_DAY.Value = D_S001_001
            '-------------------------------------------
            ' 初期値セット
            '-------------------------------------------
            '
            '-------------------------------------------
            ' ラジオボタン初期化
            '-------------------------------------------
            '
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
                TXT_SIME_DAY.Focus()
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
            If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SIME_DAY.Value, Nothing)) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_SIME_DAY, LBL_SIME_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If

            '--------------------------------------
            '日付チェック
            '--------------------------------------
            'If TXT_TARGET_DATE_FR.Value > TXT_TARGET_DATE_TO.Value Then
            '    Call Utl_Err.FNC_ERR_ADD(TXT_TARGET_DATE_FR, LBL_TARGET_DATE, CNS_COM.C_MSG_ERR_TTL)
            '    D_RTN = False
            'End If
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
            D_SQL = "[SPC_CC_UJ008_R01] " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SIME_DAY)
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
                D_RPT = New rpt_CC_UJ008_R01()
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
                        Call L_FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text & "_" & TXT_SIME_DAY.Text.Replace("/", ""))
                End Select
                '
                D_RTN = True
                '
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Private Sub L_FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                'MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MessageBox.Show("対象データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            '実際部分と照合して書く
            D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                '
                D_STM_WIT = New IO.StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                D_DAT_HED = ""
                For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                    Dim D_DAT_COL_NAME = D_RPT_TBL.Columns(I).Caption
                    Select Case D_DAT_COL_NAME
                        Case "Target_DAY"
                            D_DAT_COL_NAME = "指定日"
                        Case "eigyo_day_last_year"
                            D_DAT_COL_NAME = "昨年同月営業日数"
                        Case "Target_DAY_Count"
                            D_DAT_COL_NAME = "営業日数"
                        Case "day_1"
                            D_DAT_COL_NAME = "全社合計／売上日計"
                        Case "day_2"
                            D_DAT_COL_NAME = "全社合計／粗利日計"
                        Case "day_3"
                            D_DAT_COL_NAME = "全社粗利率日計"
                        Case "day_4"
                            D_DAT_COL_NAME = "全社前年売上日計"
                        Case "day_5"
                            D_DAT_COL_NAME = "全社前年粗利日計"
                        Case "day_6"
                            D_DAT_COL_NAME = "全社対前年比日計"
                        Case "day_7"
                            D_DAT_COL_NAME = "全社売上目標日計"
                        Case "day_8"
                            D_DAT_COL_NAME = "全社粗利目標日計"
                        Case "day_9"
                            D_DAT_COL_NAME = "全社目標比日計"

                        Case "day_1_410"
                            D_DAT_COL_NAME = "東京合計／売上日計"
                        Case "day_2_410"
                            D_DAT_COL_NAME = "東京合計／粗利日計"
                        Case "day_3_410"
                            D_DAT_COL_NAME = "東京粗利率日計"
                        Case "day_4_410"
                            D_DAT_COL_NAME = "東京前年売上日計"
                        Case "day_5_410"
                            D_DAT_COL_NAME = "東京前年粗利日計"
                        Case "day_6_410"
                            D_DAT_COL_NAME = "東京対前年比日計"
                        Case "day_7_410"
                            D_DAT_COL_NAME = "東京売上目標日計"
                        Case "day_8_410"
                            D_DAT_COL_NAME = "東京粗利目標日計"
                        Case "day_9_410"
                            D_DAT_COL_NAME = "東京目標比日計"

                        Case "day_1_610"
                            D_DAT_COL_NAME = "札幌合計／売上日計"
                        Case "day_2_610"
                            D_DAT_COL_NAME = "札幌合計／粗利日計"
                        Case "day_3_610"
                            D_DAT_COL_NAME = "札幌粗利率日計"
                        Case "day_4_610"
                            D_DAT_COL_NAME = "札幌前年売上日計"
                        Case "day_5_610"
                            D_DAT_COL_NAME = "札幌前年粗利日計"
                        Case "day_6_610"
                            D_DAT_COL_NAME = "札幌対前年比日計"
                        Case "day_7_610"
                            D_DAT_COL_NAME = "札幌売上目標日計"
                        Case "day_8_610"
                            D_DAT_COL_NAME = "札幌粗利目標日計"
                        Case "day_9_610"
                            D_DAT_COL_NAME = "札幌目標比日計"

                        Case "day_1_810"
                            D_DAT_COL_NAME = "大阪合計／売上日計"
                        Case "day_2_810"
                            D_DAT_COL_NAME = "大阪合計／粗利日計"
                        Case "day_3_810"
                            D_DAT_COL_NAME = "大阪粗利率日計"
                        Case "day_4_810"
                            D_DAT_COL_NAME = "大阪前年売上日計"
                        Case "day_5_810"
                            D_DAT_COL_NAME = "大阪前年粗利日計"
                        Case "day_6_810"
                            D_DAT_COL_NAME = "大阪対前年比日計"
                        Case "day_7_810"
                            D_DAT_COL_NAME = "大阪売上目標日計"
                        Case "day_8_810"
                            D_DAT_COL_NAME = "大阪粗利目標日計"
                        Case "day_9_810"
                            D_DAT_COL_NAME = "大阪目標比日計"


                        Case "day_1_m"
                            D_DAT_COL_NAME = "全社合計／売上月計"
                        Case "day_2_m"
                            D_DAT_COL_NAME = "全社合計／粗利月計"
                        Case "day_3_m"
                            D_DAT_COL_NAME = "全社粗利率月計"
                        Case "day_4_m"
                            D_DAT_COL_NAME = "全社前年売上月計"
                        Case "day_5_m"
                            D_DAT_COL_NAME = "全社前年粗利月計"
                        Case "day_6_m"
                            D_DAT_COL_NAME = "全社対前年比月計"
                        Case "day_7_m"
                            D_DAT_COL_NAME = "全社売上目標月計"
                        Case "day_8_m"
                            D_DAT_COL_NAME = "全社粗利目標月計"
                        Case "day_9_m"
                            D_DAT_COL_NAME = "全社目標比月計"

                        Case "day_1_410_m"
                            D_DAT_COL_NAME = "東京合計／売上月計"
                        Case "day_2_410_m"
                            D_DAT_COL_NAME = "東京合計／粗利月計"
                        Case "day_3_410_m"
                            D_DAT_COL_NAME = "東京粗利率月計"
                        Case "day_4_410_m"
                            D_DAT_COL_NAME = "東京前年売上月計"
                        Case "day_5_410_m"
                            D_DAT_COL_NAME = "東京前年粗利月計"
                        Case "day_6_410_m"
                            D_DAT_COL_NAME = "東京対前年比月計"
                        Case "day_7_410_m"
                            D_DAT_COL_NAME = "東京売上目標月計"
                        Case "day_8_410_m"
                            D_DAT_COL_NAME = "東京粗利目標月計"
                        Case "day_9_410_m"
                            D_DAT_COL_NAME = "東京目標比月計"

                        Case "day_1_610_m"
                            D_DAT_COL_NAME = "札幌合計／売上月計"
                        Case "day_2_610_m"
                            D_DAT_COL_NAME = "札幌合計／粗利月計"
                        Case "day_3_610_m"
                            D_DAT_COL_NAME = "札幌粗利率月計"
                        Case "day_4_610_m"
                            D_DAT_COL_NAME = "札幌前年売上月計"
                        Case "day_5_610_m"
                            D_DAT_COL_NAME = "札幌前年粗利月計"
                        Case "day_6_610_m"
                            D_DAT_COL_NAME = "札幌対前年比月計"
                        Case "day_7_610_m"
                            D_DAT_COL_NAME = "札幌売上目標月計"
                        Case "day_8_610_m"
                            D_DAT_COL_NAME = "札幌粗利目標月計"
                        Case "day_9_610_m"
                            D_DAT_COL_NAME = "札幌目標比月計"

                        Case "day_1_810_m"
                            D_DAT_COL_NAME = "大阪合計／売上月計"
                        Case "day_2_810_m"
                            D_DAT_COL_NAME = "大阪合計／粗利月計"
                        Case "day_3_810_m"
                            D_DAT_COL_NAME = "大阪粗利率月計"
                        Case "day_4_810_m"
                            D_DAT_COL_NAME = "大阪前年売上月計"
                        Case "day_5_810_m"
                            D_DAT_COL_NAME = "大阪前年粗利月計"
                        Case "day_6_810_m"
                            D_DAT_COL_NAME = "大阪対前年比月計"
                        Case "day_7_810_m"
                            D_DAT_COL_NAME = "大阪売上目標月計"
                        Case "day_8_810_m"
                            D_DAT_COL_NAME = "大阪粗利目標月計"
                        Case "day_9_810_m"
                            D_DAT_COL_NAME = "大阪目標比月計"


                        Case "day_1_y"
                            D_DAT_COL_NAME = "全社合計／売上年計"
                        Case "day_2_y"
                            D_DAT_COL_NAME = "全社合計／粗利年計"
                        Case "day_3_y"
                            D_DAT_COL_NAME = "全社粗利率年計"
                        Case "day_4_y"
                            D_DAT_COL_NAME = "全社前年売上年計"
                        Case "day_5_y"
                            D_DAT_COL_NAME = "全社前年粗利年計"
                        Case "day_6_y"
                            D_DAT_COL_NAME = "全社対前年比年計"
                        Case "day_7_y"
                            D_DAT_COL_NAME = "全社売上目標年計"
                        Case "day_8_y"
                            D_DAT_COL_NAME = "全社粗利目標年計"
                        Case "day_9_y"
                            D_DAT_COL_NAME = "全社目標比年計"

                        Case "day_1_410_y"
                            D_DAT_COL_NAME = "東京合計／売上年計"
                        Case "day_2_410_y"
                            D_DAT_COL_NAME = "東京合計／粗利年計"
                        Case "day_3_410_y"
                            D_DAT_COL_NAME = "東京粗利率年計"
                        Case "day_4_410_y"
                            D_DAT_COL_NAME = "東京前年売上年計"
                        Case "day_5_410_y"
                            D_DAT_COL_NAME = "東京前年粗利年計"
                        Case "day_6_410_y"
                            D_DAT_COL_NAME = "東京対前年比年計"
                        Case "day_7_410_y"
                            D_DAT_COL_NAME = "東京売上目標年計"
                        Case "day_8_410_y"
                            D_DAT_COL_NAME = "東京粗利目標年計"
                        Case "day_9_410_y"
                            D_DAT_COL_NAME = "東京目標比年計"

                        Case "day_1_610_y"
                            D_DAT_COL_NAME = "札幌合計／売上年計"
                        Case "day_2_610_y"
                            D_DAT_COL_NAME = "札幌合計／粗利年計"
                        Case "day_3_610_y"
                            D_DAT_COL_NAME = "札幌粗利率年計"
                        Case "day_4_610_y"
                            D_DAT_COL_NAME = "札幌前年売上年計"
                        Case "day_5_610_y"
                            D_DAT_COL_NAME = "札幌前年粗利年計"
                        Case "day_6_610_y"
                            D_DAT_COL_NAME = "札幌対前年比年計"
                        Case "day_7_610_y"
                            D_DAT_COL_NAME = "札幌売上目標年計"
                        Case "day_8_610_y"
                            D_DAT_COL_NAME = "札幌粗利目標年計"
                        Case "day_9_610_y"
                            D_DAT_COL_NAME = "札幌目標比年計"

                        Case "day_1_810_y"
                            D_DAT_COL_NAME = "大阪合計／売上年計"
                        Case "day_2_810_y"
                            D_DAT_COL_NAME = "大阪合計／粗利年計"
                        Case "day_3_810_y"
                            D_DAT_COL_NAME = "大阪粗利率年計"
                        Case "day_4_810_y"
                            D_DAT_COL_NAME = "大阪前年売上年計"
                        Case "day_5_810_y"
                            D_DAT_COL_NAME = "大阪前年粗利年計"
                        Case "day_6_810_y"
                            D_DAT_COL_NAME = "大阪対前年比年計"
                        Case "day_7_810_y"
                            D_DAT_COL_NAME = "大阪売上目標年計"
                        Case "day_8_810_y"
                            D_DAT_COL_NAME = "大阪粗利目標年計"
                        Case "day_9_810_y"
                            D_DAT_COL_NAME = "大阪目標比年計"
                    End Select

                    D_DAT_HED &= """" & D_DAT_COL_NAME & ""","
                Next
                ',を除く
                D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '
                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                        Select Case D_RPT_TBL.Columns(J).DataType.Name
                            Case "Byte", "Int16", "Int32", "Int64", "SByte", "UInt16", "UInt32", "UInt64", "Decimal", "Double", "Single"
                                D_DAT_DTL &= Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J), "0") & ","
                            Case "DateTime", "TimeSpan"
                                If IsDBNull(D_RPT_TBL.Rows(I).Item(J)) OrElse IsNothing(D_RPT_TBL.Rows(I).Item(J)) Then
                                    D_DAT_DTL &= """"","
                                Else
                                    D_DAT_DTL &= """" & Format(D_RPT_TBL.Rows(I).Item(J), "yyyy/MM/dd") & ""","
                                End If
                            Case "Byte[]"
                                '空で出力
                                D_DAT_DTL &= """"","
                            Case Else
                                D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
                        End Select
                    Next J
                    '
                    D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
                Next I
                '
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
                '
                OP1 = D_SAV_DLG.FileName.Trim
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            If Not IsNothing(D_STM_WIT) Then
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
            End If
            If Not IsNothing(D_RPT_TBL) Then
                D_RPT_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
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

End Class