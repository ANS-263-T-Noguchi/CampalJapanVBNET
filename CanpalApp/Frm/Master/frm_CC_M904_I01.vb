'****************************************************************************************************
'*
'* Summary         : カレンダーマスタメンテナンス
'*
'* Create Date     : 2016/03/28
'* Author          : M.Oba
'*
'* Last Update     : 2016/04/05
'* Updater         : M.Oba
'* Updated Contents: カレンダー日付の重複チェックを追加
'*
'* Last Update     : 2016/08/24
'* Updater         : M.Togashi
'* Updated Contents: カレンダー日付の正常な日付値チェックを追加
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports System.Windows.Forms
Imports System.Drawing
'****************************************************************************************************

''' <summary>
''' カレンダーマスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M904_I01

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_HIZUKE
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "Frm_CC_M904_I01"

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
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.09.04"

    ''' <summary>
    ''' 休日設定日
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TXT_DAY() = Nothing

    ''' <summary>
    ''' 休日入力可能数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DTL = 19

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '
        Call common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(common.CNS_COM.C_MSG_SCR_CAL)
        common.Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"
            Call FNC_PRG_INT()
            Call common.Utl_COM.AddCommonEvent(Me)
            '
            '明細休日設定日
            D_TXT_DAY = New Object() {
                New Object() {TXT_1_1, TXT_1_2, TXT_1_3, TXT_1_4, TXT_1_5, TXT_1_6, _
                              TXT_1_7, TXT_1_8, TXT_1_9, TXT_1_10, TXT_1_11, TXT_1_12, _
                              TXT_1_13, TXT_1_14, TXT_1_15, TXT_1_16, TXT_1_17, TXT_1_18, TXT_1_19, TXT_1_20}, _
                New Object() {TXT_2_1, TXT_2_2, TXT_2_3, TXT_2_4, TXT_2_5, TXT_2_6, _
                              TXT_2_7, TXT_2_8, TXT_2_9, TXT_2_10, TXT_2_11, TXT_2_12, _
                              TXT_2_13, TXT_2_14, TXT_2_15, TXT_2_16, TXT_2_17, TXT_2_18, TXT_2_19, TXT_2_20}, _
                New Object() {TXT_3_1, TXT_3_2, TXT_3_3, TXT_3_4, TXT_3_5, TXT_3_6, _
                              TXT_3_7, TXT_3_8, TXT_3_9, TXT_3_10, TXT_3_11, TXT_3_12, _
                              TXT_3_13, TXT_3_14, TXT_3_15, TXT_3_16, TXT_3_17, TXT_3_18, TXT_3_19, TXT_3_20}, _
                New Object() {TXT_4_1, TXT_4_2, TXT_4_3, TXT_4_4, TXT_4_5, TXT_4_6, _
                              TXT_4_7, TXT_4_8, TXT_4_9, TXT_4_10, TXT_4_11, TXT_4_12, _
                              TXT_4_13, TXT_4_14, TXT_4_15, TXT_4_16, TXT_4_17, TXT_4_18, TXT_4_19, TXT_4_20}, _
                New Object() {TXT_5_1, TXT_5_2, TXT_5_3, TXT_5_4, TXT_5_5, TXT_5_6, _
                              TXT_5_7, TXT_5_8, TXT_5_9, TXT_5_10, TXT_5_11, TXT_5_12, _
                              TXT_5_13, TXT_5_14, TXT_5_15, TXT_5_16, TXT_5_17, TXT_5_18, TXT_5_19, TXT_5_20}, _
                New Object() {TXT_6_1, TXT_6_2, TXT_6_3, TXT_6_4, TXT_6_5, TXT_6_6, _
                              TXT_6_7, TXT_6_8, TXT_6_9, TXT_6_10, TXT_6_11, TXT_6_12, _
                              TXT_6_13, TXT_6_14, TXT_6_15, TXT_6_16, TXT_6_17, TXT_6_18, TXT_6_19, TXT_6_20}, _
                New Object() {TXT_7_1, TXT_7_2, TXT_7_3, TXT_7_4, TXT_7_5, TXT_7_6, _
                              TXT_7_7, TXT_7_8, TXT_7_9, TXT_7_10, TXT_7_11, TXT_7_12, _
                              TXT_7_13, TXT_7_14, TXT_7_15, TXT_7_16, TXT_7_17, TXT_7_18, TXT_7_19, TXT_7_20}, _
                New Object() {TXT_8_1, TXT_8_2, TXT_8_3, TXT_8_4, TXT_8_5, TXT_8_6, _
                              TXT_8_7, TXT_8_8, TXT_8_9, TXT_8_10, TXT_8_11, TXT_8_12, _
                              TXT_8_13, TXT_8_14, TXT_8_15, TXT_8_16, TXT_8_17, TXT_8_18, TXT_8_19, TXT_8_20}, _
                New Object() {TXT_9_1, TXT_9_2, TXT_9_3, TXT_9_4, TXT_9_5, TXT_9_6, _
                              TXT_9_7, TXT_9_8, TXT_9_9, TXT_9_10, TXT_9_11, TXT_9_12, _
                              TXT_9_13, TXT_9_14, TXT_9_15, TXT_9_16, TXT_9_17, TXT_9_18, TXT_9_19, TXT_9_20}, _
                New Object() {TXT_10_1, TXT_10_2, TXT_10_3, TXT_10_4, TXT_10_5, TXT_10_6, _
                              TXT_10_7, TXT_10_8, TXT_10_9, TXT_10_10, TXT_10_11, TXT_10_12, _
                              TXT_10_13, TXT_10_14, TXT_10_15, TXT_10_16, TXT_10_17, TXT_10_18, TXT_10_19, TXT_10_20}, _
                New Object() {TXT_11_1, TXT_11_2, TXT_11_3, TXT_11_4, TXT_11_5, TXT_11_6, _
                              TXT_11_7, TXT_11_8, TXT_11_9, TXT_11_10, TXT_11_11, TXT_11_12, _
                              TXT_11_13, TXT_11_14, TXT_11_15, TXT_11_16, TXT_11_17, TXT_11_18, TXT_11_19, TXT_11_20}, _
                New Object() {TXT_12_1, TXT_12_2, TXT_12_3, TXT_12_4, TXT_12_5, TXT_12_6, _
                              TXT_12_7, TXT_12_8, TXT_12_9, TXT_12_10, TXT_12_11, TXT_12_12, _
                              TXT_12_13, TXT_12_14, TXT_12_15, TXT_12_16, TXT_12_17, TXT_12_18, TXT_12_19, TXT_12_20}
                }
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            common.Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            TXT_HIZUKE.Focus()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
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
                Case GrapeCity.Win.Bars.ButtonKeys.F6
                    Call FNC_F06()
                Case GrapeCity.Win.Bars.ButtonKeys.F7
                    Call FNC_F07()
                Case GrapeCity.Win.Bars.ButtonKeys.F8
                    Call FNC_F08()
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
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    Private Sub CMB_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
    '        Try
    '            If CType(sender, GrapeCity.Win.Editors.GcComboBox).SelectedIndex = -1 Then
    '                Call common.Utl_COM.FNC_CMB_SET(CType(sender, GrapeCity.Win.Editors.GcComboBox), CMB_祝祭日区分.Value)
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Me.Refresh()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (individual)"

    Private Sub STT_MSG_PanelClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles STT_MSG.PanelClick
        Try
            If STT_MSG.Panels(0).Equals(e.StatusBarPanel) Then
                Call common.Utl_Err.FNC_SHW_ERR(Me)
            End If
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    TXT_HIZUKE.Leave
        Try
            FNC_KEY_REF()
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

#Region "FunctionKey Code"

    Protected Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal keyData As System.Windows.Forms.Keys) As Boolean
        Const WM_KEYDOWN As Integer = &H100
        Const WM_SYSKEYDOWN As Integer = &H104
        If ((msg.Msg = WM_KEYDOWN) OrElse (msg.Msg = WM_SYSKEYDOWN)) Then
            Select Case keyData
                'F10 が Window 標準の機能を捉えるので強制置換
                Case Keys.F10
                    Call FNC_F10()
                    Return True
            End Select
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F01()
        Try
            Call FNC_SET_MOD("A")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_SET_MOD("U")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_SET_MOD("D")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_DSP_LST()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_MOV_REF("F")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_MOV_REF("P")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_MOV_REF("N")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_MOV_REF("L")
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_CMD_EXC()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_DSP_FND()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            If D_MOD.Equals("M") Then
                Me.Close()
            Else
                Call FNC_SET_MOD("M")
            End If
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
        Dim I As Integer = 0
        '
        Try
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
            '
            Call FNC_SET_MOD("M")
            Call common.Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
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
            Call common.Utl_COM.FNC_TXT_CLR(Me)
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "カレンダーマスタ")
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            DSP_TITLE.ForeColor = Color.White
            PNL_Header.BackColor = Color.FromArgb(CType(208, Byte), CType(163, Byte), CType(106, Byte))
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
        Dim I As Integer = 0
        '
        Try
            D_MOD = P1
            '
            Call common.Utl_Err.FNC_ERR_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
            '
            'モード別処理
            Select Case P1
                Case "A"
                    'Call FNC_SCR_INT()
                    FNC_KEY.KeySets(0).Item(0).Enabled = False
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                    'FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = False
                    'FNC_KEY.KeySets(0).Item(5).Enabled = False
                    'FNC_KEY.KeySets(0).Item(6).Enabled = False
                    'FNC_KEY.KeySets(0).Item(7).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                Case "U"
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                Case "D"
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = False
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_EXC
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                Case "M"
                    Call FNC_SCR_INT()
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                    'FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = False
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_MUE
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            TXT_HIZUKE.Focus()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call common.Utl_Err.FNC_ERR_INT()
            Call common.Utl_RDB.FNC_DPS_TBL(D_TBL)
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
        Dim D_CHK_STS As Boolean = True '日付チェック用’2016/08/24追加
        '
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call common.Utl_Err.FNC_ERR_INT()
            '
            'KEY項目チェック
            If IsNothing(TXT_HIZUKE.Value) Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_HIZUKE, LBL_HIZUKE, Common.CNS_COM.C_MSG_MST_INP)
                D_RTN = False
                '
                '▼2016/08/24追加
                D_CHK_STS = False '日付チェックを行わないようにする（エラー回避用）
                '▲2016/08/24追加
                '
            End If
            '▼2016/04/05追加　重複
            '日付重複チェック
            Dim D_DAY_DHK As Object = Nothing
            Dim D_DAY_DHK_LIST(19) As Object
            Dim D_STR_DATE As String = "" '2016/08/24追加
            '月
            For j As Integer = 0 To 11
                '
                '日
                For i As Integer = 0 To 19
                    '
                    D_DAY_DHK = D_TXT_DAY(j)(i) '日付を格納
                    '
                    '
                    If IsNothing(D_DAY_DHK.value) Then '日付が登録されていない場合は処理を飛ばす
                        Exit For
                    End If
                    '
                    '▼2016/08/24追加
                    '日付かどうかのチェック
                    If D_CHK_STS Then
                        D_STR_DATE = TXT_HIZUKE.Text & "/" & (j + 1).ToString & "/" & D_DAY_DHK.Text
                        If Not IsDate(D_STR_DATE) Then
                            Call Common.Utl_Err.FNC_ERR_ADD(D_TXT_DAY(j)(i), LBL_HOLLIDAY_KBN, "有効な日付ではありません")
                            D_RTN = False
                        End If
                    End If
                    '▲2016/08/24追加

                    If D_DAY_DHK_LIST.Contains(D_DAY_DHK.value) Then
                        Call Common.Utl_Err.FNC_ERR_ADD(D_TXT_DAY(j)(i), LBL_HOLLIDAY_KBN, "休日設定の日付が重複しています")
                        D_RTN = False
                    Else
                        D_DAY_DHK_LIST(i) = D_DAY_DHK.value
                        D_DAY_DHK = Nothing
                    End If
                    '
                Next
                '
                ReDim D_DAY_DHK_LIST(19)
            Next
            '▲
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim I As Integer = 0
        Dim D_DAY As String = ""
        '
        Try
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = common.CNS_COM.C_ERR_WID
                Call common.Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
            If D_MOD.Equals("A") Then
                D_MSG_RTN = MessageBox.Show(common.CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("U") Then
                D_MSG_RTN = MessageBox.Show(common.CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("D") Then
                D_MSG_RTN = MessageBox.Show(common.CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End If
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            '更新
            D_SQL = "EXECUTE SPC_CC_M904_ACT1 " & _
                    Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "'," & _
                    Common.Utl_COM.FNC_CNV_NUL(Microsoft.VisualBasic.Left(Format(TXT_HIZUKE.Value, "yyyy/MM/dd"), 4), "''") & ","
            '
            For J As Integer = 0 To D_DTL
                D_DAY = ""
                '
                For I = 0 To D_TXT_DAY.GetUpperBound(0) Step 1
                    D_DAY &= common.Utl_COM.FNC_BYT_DAT(Format(common.Utl_COM.FNC_CNV_NUL(D_TXT_DAY(I)(J).Value, 0), "00"), 2)
                Next
                '
                If J = D_DTL Then
                    D_SQL &= D_DAY
                Else
                    D_SQL &= D_DAY & ","
                End If
            Next
            '
            'Debug.WriteLine(D_SQL)
            D_TBL = common.Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            If D_TBL.Rows.Count > 0 Then
                Call common.Utl_Err.FNC_ERR_INT()
                '    '
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    '
                    Select Case D_TBL.Rows(I).Item("id")
                        Case "9999"
                            Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '
                        Case "1"
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_HIZUKE, LBL_HIZUKE, D_TBL.Rows(I).Item("message"))
                            TXT_HIZUKE.Focus()
                            '
                    End Select
                Next I
                '
                STT_MSG.Panels(0).Width = common.CNS_COM.C_ERR_WID
                Call common.Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '正常終了

            Call FNC_SCR_INT() '20160904
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
            '
            'Call FNC_KEY_REF() '20160904
            '
            MessageBox.Show(Common.CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = common.CNS_COM.C_MSG_CMD_CPT
            TXT_HIZUKE.Focus()
            TXT_HIZUKE.SelectAll()
            '
            D_RTN = True
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            D_TBL.Clear()
        End Try
        '
EXIT_FUNCTION:
        FNC_CMD_EXC = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 項目参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_LST()
        Dim D_FRM As Form = Nothing
        '
        Try
            STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                Case "TXT_HIZUKE"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
                    '
                Case Else
                    STT_MSG.Panels(1).Text = common.CNS_COM.C_MSG_NOT_LST
                    GoTo EXIT_SUB
                    '
            End Select
            '
            If Not IsNothing(D_FRM) Then
                Me.Hide()
                D_FRM.ShowDialog(Me)
                D_FRM.Dispose()
                D_FRM = Nothing
                Me.Show()
                Me.Refresh()
                Me.Activate()
            End If
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_FND()
        Dim D_FRM As frm_CC_M904_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CC_M904_FND1 " & _
                    Common.Utl_COM.FNC_UPD_USR & ","
            '
            Me.Hide()
            D_FRM = New frm_CC_M904_F01(D_RCV_LST_IDX.TXT_HIZUKE, D_SQL, False)
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            '
        Catch ex As Exception
            Call common.Utl_COM.FNC_ERR_RTN(ex)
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
                Case D_RCV_LST_IDX.TXT_HIZUKE
                    'TXT_HIZUKE.Text = P2.Item("日付")
                    TXT_HIZUKE.Value = CDate(P2.Item("日付"))
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    Call FNC_KEY_REF()
                    '
            End Select
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        Dim D_ROW As Integer = 0
        Dim D_CNT As Integer = 0
        Dim D_ROW_COUNT As Integer = 0
        '
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            If P1.Rows.Count > 0 Then
                Call Common.Utl_COM.FNC_SET_DTT(TXT_HIZUKE, (P1.Rows(P2).Item("HIDUKE")))
                'TXT_HIZUKE.Text = common.Utl_COM.FNC_SET_WAREKI(P1.Rows(P2).Item("HIDUKE"))
                '
                D_ROW_COUNT = P1.Rows.Count
                '
                Call FNC_DTL_CLR()
                '
                For J = 0 To D_ROW_COUNT - 1 Step 1
                    '
                    If Not D_ROW.Equals((Integer.Parse(Common.Utl_COM.FNC_CNV_NUL(P1.Rows(J).Item("HIDUKE_M"), "1"))) - 1) Then
                        D_CNT = 0
                    End If
                    '
                    D_ROW = (Integer.Parse(Common.Utl_COM.FNC_CNV_NUL(P1.Rows(J).Item("HIDUKE_M"), "1"))) - 1
                    '
                    If Not (Common.Utl_COM.FNC_CNV_NUL(P1.Rows(J).Item("HIDUKE_D"), "0")).Equals("0") Then
                        D_TXT_DAY(D_ROW)(D_CNT).Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(J).Item("HIDUKE_D"), "0")
                    End If
                    '
                    D_CNT += 1
                    '
                Next
                '
                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                '
            Else
                D_KEY(D_RCV_LST_IDX.TXT_HIZUKE) = TXT_HIZUKE.Text()
                '
                Call FNC_SCR_INT()
                '
                TXT_HIZUKE.Text = D_KEY(D_RCV_LST_IDX.TXT_HIZUKE)
            End If
            '
            D_KEY(D_RCV_LST_IDX.TXT_HIZUKE) = TXT_HIZUKE.Text()
            TXT_HIZUKE.SelectAll()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_REF()
        Try
            If Not TXT_HIZUKE.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_HIZUKE)) _
                AndAlso (IsNumeric(TXT_HIZUKE.Text) = True) Then
                D_SQL = "EXECUTE SPC_CC_M904_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                         D_PRG_ID & "," & _
                        Common.Utl_COM.FNC_CNV_NUL(Microsoft.VisualBasic.Left(Format(TXT_HIZUKE.Value, "yyyy/MM/dd"), 4), "''")
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                Call FNC_SET_DAT(D_TBL, 0)
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Move 参照
    ''' </summary>
    ''' <param name="P1">移動方向 (F:先頭 / P:前 / N:次 / L:末尾)</param>
    ''' <remarks></remarks>
    Private Sub FNC_MOV_REF(ByVal P1 As String)
        Try
            'TXT_HIZUKE.Focus()
            ''
            'D_SQL = "EXECUTE SPC_M904_MOV " & _
            '        Common.Utl_COM.FNC_UPD_USR & "," & _
            '        "'" & P1 & "'," & _
            '        Common.Utl_COM.FNC_CNV_NUL(Microsoft.VisualBasic.Left(Format(TXT_HIZUKE.Value, "yyyy/MM/dd"), 4), "''")
            ''
            'D_TBL = common.Utl_RDB.FNC_GET_TBL(D_SQL)

            'Call FNC_SET_DAT(D_TBL, 0)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 明細情報クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DTL_CLR()
        Try
            For I = 0 To D_TXT_DAY.GetUpperBound(0) Step 1
                For J = 0 To D_TXT_DAY(I).GetUpperBound(0) Step 1
                    D_TXT_DAY(I)(J).Text = ""
                Next
            Next
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

End Class