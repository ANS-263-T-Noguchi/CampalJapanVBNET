'****************************************************************************************************
'*
'* Summary         : 収入モニタリスト
'*
'* Create Date     : 2016/01/18
'* Author          : A263
'*
'* Last Update      : 
'* Updater          : 
'* Updated Contents : 
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports DataDynamics.ActiveReports
Imports GrapeCity.ActiveReports.Document.Section.Document
Imports GrapeCity.Win.MultiRow
Imports Common
Imports System.Windows.Forms

'****************************************************************************************************

''' <summary>
''' 受注チェックリスト出力
''' </summary>
''' <remarks></remarks>
Public Class FrmDL010
    Implements Common.IntCmnFrm



#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_OPENO開始
        TXT_OPENO終了
        TXT_管理NO開始
        TXT_管理NO終了
        TXT_エラーのみ
    End Enum
    '
    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = Me.Name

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
    Private D_PRG_VER As String = "Ver.2016.01.18"

    ''' <summary>
    ''' data changed flag (if data registered or updated, return True)
    ''' </summary>
    ''' <remarks></remarks>
    Private P_Changed As Boolean = False

    ''' <summary>
    ''' ラジオボタンvalue
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TGT_VAL As Integer = 0    '出力対象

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
            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"

            Call SUB_INI_CMD()      ' SQLCOMMAND

            Call FNC_PRG_INT()
            Call Utl_COM.AddCommonEvent(Me)
            '
            'ラジオボックス初期化
            TXT_エラーのみ.Checked = True
            D_TGT_VAL = 1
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
            TXT_エラーのみ.Focus()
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
        Dim D_CTL As Windows.Forms.Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
            '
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

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    TXT_管理NO開始.Leave, _
    TXT_管理NO終了.Leave, _
    TXT_OPENO開始.Leave, _
    TXT_OPENO終了.Leave

        Try
            'Textが空のときは値を初期化
            If TXT_OPENO開始.Text.Equals("") Then
                TXT_OPENO開始.Value = 0
            End If
            '
            If TXT_OPENO終了.Text.Equals("") Then
                TXT_OPENO終了.Value = 99999
            End If
            '
            If TXT_管理NO開始.Text.Equals("") Then
                TXT_管理NO開始.Value = 0
            End If
            '
            If TXT_管理NO終了.Text.Equals("") Then
                TXT_管理NO終了.Value = 999999
            End If
            '
            '
            '入力値をチェック
            If Not FNC_SCR_CHK() Then
                'STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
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

    Private Sub RBN_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
    TXT_エラーのみ.CheckedChanged
        '
        Try
            '出力対象
            If TXT_エラーのみ.Checked Then
                D_TGT_VAL = 1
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
                Case Windows.Forms.Keys.F10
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
            '対象コントロール(SUB_DSP_LST参照)
            Select Case ActiveControl.Name
                Case Me.TXT_OPENO開始.Name, TXT_OPENO終了.Name, TXT_管理NO開始.Name, TXT_管理NO終了.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True
                    '
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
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
            ImeMode = Windows.Forms.ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            Call FNC_SET_MOD("P")
            Call Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()
            '
            Call SUB_ADD_EVT()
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

        RemoveHandler TXT_OPENO開始.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_OPENO終了.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_管理NO開始.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_管理NO終了.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_エラーのみ.GotFocus, AddressOf Me.TXT_GotFocus

        '入力終了イベント
        'RemoveHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave
        'RemoveHandler TXT_ACCCD.Leave, AddressOf Me.TXT_Key_Leave
        'AddHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave

    End Sub
    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()

        SUB_RMV_EVT()

        AddHandler TXT_OPENO開始.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_OPENO終了.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_管理NO開始.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_管理NO終了.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_エラーのみ.GotFocus, AddressOf Me.TXT_GotFocus

        '入力値変更イベント
        '入力終了イベント
        'AddHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave
        'AddHandler TXT_ACCCD.Leave, AddressOf Me.TXT_Key_Leave

    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            '
            '初期値セット
            'TXT_ユーザ指定_FR.Text = Utl_COM.C_USR_CD
            'TXT_ユーザ指定_TO.Text = Utl_COM.C_USR_CD
            'TXT_ステータス_FR.Text = 10
            'TXT_ステータス_TO.Text = 10
            'TXT_入力日_TO.Value = Today.ToString("yyyy/MM/dd")
            Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, D_PRG_VER)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            'フォーカス位置の初期化
            If P1 = "P" Then
                TXT_エラーのみ.Focus()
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
        '
        Try
            Call Utl_Err.FNC_ERR_INT()
            '
            If TXT_OPENO開始.Value > TXT_OPENO終了.Value Then
                Call Utl_Err.ErrorControlAdd(TXT_OPENO開始, "OPENO", "正しいOPENOの範囲をして下さい")
                D_RTN = False
            End If
            '
            If TXT_管理NO開始.Value > TXT_管理NO終了.Value Then
                Call Utl_Err.ErrorControlAdd(TXT_管理NO開始, "ステータス", "正しい管理NOの範囲をして下さい")
                D_RTN = False
            End If
            '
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
        Dim wDs As DataSet = Nothing
        FNC_GET_DAT = Nothing
        Try
            Me.SqlCommand.Parameters("@OPENO_ST").Value = Utl_COM.FNC_GET_DEC(Me.TXT_OPENO開始.Text)
            Me.SqlCommand.Parameters("@OPENO_ED").Value = Utl_COM.FNC_GET_DEC(Me.TXT_OPENO終了.Text)
            Me.SqlCommand.Parameters("@KANRINO_ST").Value = Utl_COM.FNC_GET_DEC(Me.TXT_管理NO開始.Text)
            Me.SqlCommand.Parameters("@KANRINO_ED").Value = Utl_COM.FNC_GET_DEC(Me.TXT_管理NO終了.Text)

            If Me.TXT_エラーのみ.Checked Then
                Me.SqlCommand.Parameters("@RUN_KBN").Value = 1
            Else
                Me.SqlCommand.Parameters("@RUN_KBN").Value = 0
            End If

            wDs = Utl_RDB.FNC_EXC_CMD(SqlCommand)
            If wDs.Tables.Count > 0 Then
                FNC_GET_DAT = wDs.Tables(0)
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
                'Case TXT_KANRINO
                'Call SUB_DSP_FND()
                'GoTo EXIT_SUB
                '    '
                Case TXT_OPENO開始.Name
                    D_FRM = New FRM_CODEHELPER(D_RCV_LST_IDX.TXT_OPENO開始, "SPC_MSOPE_REF", LBL_OPENO.Text)
                    CType(D_FRM, FRM_CODEHELPER).TITLE = LBL_OPENO.Text

                Case TXT_OPENO終了.Name
                    D_FRM = New FRM_CODEHELPER(D_RCV_LST_IDX.TXT_OPENO終了, "SPC_MSOPE_REF", LBL_OPENO.Text)
                    CType(D_FRM, FRM_CODEHELPER).TITLE = LBL_OPENO.Text

                Case TXT_管理NO開始.Name
                    D_FRM = New FRM_CODEHELPER(D_RCV_LST_IDX.TXT_管理NO開始, "SPC_DL010_TRMEI_REF", LBL_管理NO.Text)
                    CType(D_FRM, FRM_CODEHELPER).TITLE = LBL_管理NO.Text

                Case TXT_管理NO終了.Name
                    D_FRM = New FRM_CODEHELPER(D_RCV_LST_IDX.TXT_管理NO終了, "SPC_DL010_TRMEI_REF", LBL_管理NO.Text)
                    CType(D_FRM, FRM_CODEHELPER).TITLE = LBL_管理NO.Text

                    '
            End Select
            '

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
    ''' 出力
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_RPT()
        Dim D_MSG_RTN As DialogResult = Nothing
        '
        Try
            If FNC_SCR_CHK() = False Then
                Exit Sub
            End If

            Dim D_JNL As UTL_RPT = Nothing
            Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing

            D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_PRT_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_SUB
            End If
            '
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
            Call Utl_COM.P_FRM_WIT.show()

            D_RPT_TBL = FNC_GET_DAT()
            
            '
            If D_RPT_TBL.Rows.Count > 0 Then
                'D_JNL = New UTL_RPT()  
                D_RPT = New PR_DL010()
                '
                Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
                If D_PRT <> "" Then

                    D_RPT.Document.Printer.PrinterName = D_PRT
                End If
                '
                Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text & " プレビュー")
                '
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            Call Utl_COM.P_FRM_WIT.Hide()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' PDF保存
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SAV_PDF()
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim D_JNL As UTL_RPT = Nothing
        Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
        '
        Try
            '
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
            Call Utl_COM.P_FRM_WIT.show()

            D_RPT_TBL = FNC_GET_DAT()

            '
            If D_RPT_TBL.Rows.Count > 0 Then
                D_JNL = New UTL_RPT()
                D_RPT = New PR_DL010()
                '
                Call UTL_RPT.FNC_SAV_PDF(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text)
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            Call Utl_COM.P_FRM_WIT.Hide()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SAV_CSV()
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim D_JNL As UTL_RPT = Nothing
        Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
        '
        Try
            '
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
            Call Utl_COM.P_FRM_WIT.show()
            '
            D_RPT_TBL = FNC_GET_DAT()

            '
            '
            If D_RPT_TBL.Rows.Count > 0 Then
                D_JNL = New UTL_RPT()
                D_RPT = New PR_DL010()
                '
                Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text)
            Else
                Call Utl_COM.P_FRM_WIT.Hide()
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            Call Utl_COM.P_FRM_WIT.Hide()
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
                Case D_RCV_LST_IDX.TXT_OPENO開始
                    Utl_COM.FNC_SET_NUM(TXT_OPENO開始, P2.Item(0))

                Case D_RCV_LST_IDX.TXT_OPENO終了
                    Utl_COM.FNC_SET_NUM(TXT_OPENO終了, P2.Item(0))

                Case D_RCV_LST_IDX.TXT_管理NO開始
                    Utl_COM.FNC_SET_NUM(TXT_管理NO開始, P2.Item(0))

                Case D_RCV_LST_IDX.TXT_管理NO終了
                    Utl_COM.FNC_SET_NUM(TXT_管理NO終了, P2.Item(0))

            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


#Region "旧ソースより移行"
    'SQL
    Friend WithEvents SqlCommand As System.Data.SqlClient.SqlCommand

    Private Sub SUB_INI_CMD()

        Me.SqlCommand = New System.Data.SqlClient.SqlCommand

        Me.SqlCommand.CommandText = "dbo.[SPC_DL010_1_PRI]"
        Me.SqlCommand.CommandType = System.Data.CommandType.StoredProcedure
        'Me.SqlCommand.Connection = Me.SqlConnection
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@RETURN_VALUE", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.ReturnValue, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@OPENO_ST", System.Data.SqlDbType.VarChar, 5))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@OPENO_ED", System.Data.SqlDbType.VarChar, 5))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@KANRINO_ST", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@KANRINO_ED", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@RUN_KBN", System.Data.SqlDbType.TinyInt, 1))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@STATUS", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ERROR", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ROWCOUNT", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        Me.SqlCommand.Parameters.Add(New System.Data.SqlClient.SqlParameter("@MESSAGE", System.Data.SqlDbType.VarChar, 80, System.Data.ParameterDirection.Output, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))

    End Sub
    '

#End Region

#Region "インターフェース"

    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID

    Public Property PRG_TITLE As String Implements IntCmnFrm.PRG_TITLE
#End Region

End Class