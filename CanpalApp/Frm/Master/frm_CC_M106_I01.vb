'****************************************************************************************************
'*
'* Summary         : 販売単価掛け率マスタメンテナンス
'*
'* Create Date     : 2016/04/06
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
Imports System.Drawing
Imports Common
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.MultiRow
Imports GrapeCity.Win.MultiRow.InputMan

' ''' <summary>
' ''' 販売単価掛け率メンテナンス
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_M106_I01
    Implements Common.IntCmnFrm

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        ''' <summary>
        ''' 得意先区分
        ''' </summary>
        ''' <remarks></remarks>
        CMB_TOKUI_KBN
        ''' <summary>
        ''' 摘要開始日
        ''' </summary>
        ''' <remarks></remarks>
        TXT_APPLICATION_DAY
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M106_I01"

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
    ''' データテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TBL_LST As New DataTable()

    ''' <summary>
    ''' コンボテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_CMB As New DataTable

    ''' <summary>
    ''' モード
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MOD As String = ""

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_KEY As String()

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.10.19"

    ''' <summary>
    ''' 単価掛け率ラベル格納用変数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_LBL_RATE_OVER(5) As GrapeCity.Win.Buttons.GcLabel
    ''' <summary>
    ''' 単価掛け率テキスト格納用変数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TXT_RATE_OVER(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 単価掛率ラベル用変数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_LBL_TEXT(5) As String

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '
        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
        Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Property"

#End Region

#Region "インターフェース"
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = PRG_TITLE + Space(5) + D_PRG_VER + "(" + PRG_ID + ")"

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
        Dim D_CTL As Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
            Call SUB_RMV_EVT()

            '
            D_CTL = Me.ActiveControl
            'Select Case TypeName(D_CTL)
            '    Case "GcNumber", "GcCombo", "GcDate", "GcTextBox"
            '        Call TXT_Key_Leave(D_CTL, New System.EventArgs())
            'End Select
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
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Public Sub TXT_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            '検索ボタン制御
            'FNC_BTN_CTL()
            '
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

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            'FNC_KEY.KeySets(0).Item(3).Enabled = False
            '
            Select Case sender.Name
                Case CMB_TOKUI_KBN.Name, TXT_APPLICATION_DAY.Name
                    Call FNC_KEY_REF()
                    
                Case Else
                    GoTo EXIT_SUB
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
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F01()
        Try
            Call FNC_SET_MOD("U")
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
            Call FNC_SET_MOD("D")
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
            Call FNC_DSP_LST() '※参照項目がないのでコメントアウト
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
            Call FNC_CMD_EXC()
            '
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
            If D_MOD.Equals("M") Then
                Me.Close()
            Else
                Call FNC_SET_MOD("M")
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

#Region "Processing Code"

#Region "Init"
    ''' <summary>
    ''' プログラム初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_INT()
        Dim I As Integer = 0
        '
        Try
            Call SUB_KEY_CLR()
            '
            Call Utl_Err.FNC_FID_INT()
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.CMB_TOKUI_KBN.Focus()
            '
            '
            '項目クリア
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            'コンボボックス初期値設定
            Call Utl_COM.FNC_CMB_SET(Me)
            '
            '項目を変数にリンク
            D_LBL_RATE_OVER = {LBL_RATE_OVER_1, LBL_RATE_OVER_2, LBL_RATE_OVER_3, LBL_RATE_OVER_4, LBL_RATE_OVER_5, LBL_RATE_OVER_6}
            D_TXT_RATE_OVER = {TXT_RATE_OVER_1, TXT_RATE_OVER_2, TXT_RATE_OVER_3, TXT_RATE_OVER_4, TXT_RATE_OVER_5, TXT_RATE_OVER_6}
            'ラベルをセット
            Call SUB_SET_LBL_RATE_OVER()
            '
            '初期化
            Call FNC_SCR_INT()
            Call FNC_MRS_INT()
            '
            'モード設定
            Call FNC_SET_MOD("M")
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ''' <summary>
    ''' ハンドラ削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        Dim D_IDX As Integer = 0
        Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
            CMB_TOKUI_KBN, TXT_APPLICATION_DAY _
                    }

        '
        For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
            RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
            RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        Next
    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        Dim D_IDX As Integer = 0
        Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
            CMB_TOKUI_KBN, TXT_APPLICATION_DAY _
                        }
        '
        For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
            AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
            AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        Next
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            Call SUB_RMV_EVT()
            '
            Call Utl_Err.FNC_FID_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '            '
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
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT()
        Try
            Call SUB_SHT_CLR(SHT_明細)
            SHT_明細.RowCount = 0
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Mode Set"


    ''' <summary>
    ''' 処理モードセット
    ''' </summary>
    ''' <param name="P1">モード</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_MOD(ByVal P1 As String)
        Dim I As Integer = 0

        Try
            Call SUB_RMV_EVT()
            '
            D_MOD = P1
            '
            Call Utl_Err.FNC_ERR_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
            '            '
            'モード別処理
            Select Case P1
                Case "A"
                    Call FNC_SCR_INT()
                    Call FNC_MRS_INT()
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = False
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                    Call SUB_KEY_CLR()
                    '
                Case "U"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With

                    '
                Case "D"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(2).Enabled = False
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_EXC
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                Case "M"
                    '
                    Call FNC_SCR_INT()
                    Call FNC_MRS_INT()
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(2).Enabled = True
                        .Item(8).Enabled = False
                        .Item(10).Enabled = False
                        '
                        .Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    End With

                    Call SUB_KEY_CLR()
                    '
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            Me.CMB_TOKUI_KBN.Focus()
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

#End Region

#Region "Check"

    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        Dim D_IDX As Integer = 0
        '
        Try
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            '------------------------------------------------------------------
            'KEY空欄チェック
            '------------------------------------------------------------------
            If Not (CMB_TOKUI_KBN.SelectedIndex > -1) Then
                Call Utl_Err.FNC_ERR_ADD(CMB_TOKUI_KBN, LBL_TOKUI_KBN, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            '
            If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_APPLICATION_DAY.Value, Nothing)) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_APPLICATION_DAY, LBL_APPLICATION_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            '
            '------------------------------------------------------------------
            ' 新規・更新時必須入力チェック
            '------------------------------------------------------------------
            If Not D_MOD.Equals("D") Then
                '
                For D_IDX = 0 To D_TXT_RATE_OVER.Count - 1 Step 1
                    If Utl_COM.FNC_CNV_NUL(D_TXT_RATE_OVER(D_IDX).Value, 0) = 0 Then
                        Call Utl_Err.FNC_ERR_ADD(D_TXT_RATE_OVER(D_IDX), _
                                                 D_LBL_RATE_OVER(D_IDX), _
                                                 CNS_COM.C_MSG_MST_INP)
                        D_RTN = False
                    End If
                Next
                '
            End If
            '------------------------------------------------------------------
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

#End Region

#Region "Execute"

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = Nothing
        '
        Dim D_IDX As Integer = 0
        Dim D_CAT_GYONO As String = ""
        Dim D_CAT_TEXT As String = ""
        Dim D_CAT_BIKO As String = ""
        '
        Try
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
            '------------------------------------------------------------------
            ' 確認
            '------------------------------------------------------------------
            If D_MOD.Equals("A") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("U") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("D") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End If
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            Select Case Me.D_MOD
                Case "A", "U"
                    '-----------------------------------------------------------------------------------
                    '追加、更新
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CC_M106_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_3) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_4) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_5) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RATE_OVER_6) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO)

                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CC_M106_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY)

                    '-----------------------------------------------------------------------------------
                    '
            End Select
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            ' 
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        Case "9999" 'SQLエラー
                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            CMB_TOKUI_KBN.Focus()
                            '
                        Case "1", "1001"
                            Call Utl_Err.FNC_ERR_ADD(CMB_TOKUI_KBN, LBL_TOKUI_KBN, D_TBL.Rows(I).Item("message"))
                            CMB_TOKUI_KBN.Focus()
                            '
                        Case "2"
                            Call Utl_Err.FNC_ERR_ADD(TXT_APPLICATION_DAY, LBL_APPLICATION_DAY, D_TBL.Rows(I).Item("message"))
                            TXT_APPLICATION_DAY.Focus()
                            '
                        Case "11"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_1, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_1.Focus()
                        Case "12"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_2, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_2.Focus()
                        Case "13"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_3, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_3.Focus()
                        Case "14"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_4, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_4.Focus()
                        Case "15"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_5, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_5.Focus()
                        Case "16"
                            Call Utl_Err.FNC_ERR_ADD(TXT_RATE_OVER_6, LBL_RATE_OVER_1, D_TBL.Rows(I).Item("message"))
                            TXT_RATE_OVER_6.Focus()
                            '
                    End Select
                Next I
                '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call FNC_MRS_INT()
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT() '20160904
                Call FNC_MRS_INT() '20160904
                Call SUB_KEY_CLR()
                'Call FNC_KEY_REF()
                '
            ElseIf D_MOD.Equals("D") Then
                Call SUB_KEY_CLR()
                Call FNC_KEY_REF()
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
            End If
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '            '
            CMB_TOKUI_KBN.Focus() : CMB_TOKUI_KBN.SelectAll()
            '            '
            D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            D_TBL.Clear()
        End Try
        '
EXIT_FUNCTION:
        FNC_CMD_EXC = D_RTN
        Exit Function
    End Function


#End Region

#Region "Reference"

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
                Case TXT_APPLICATION_DAY.Name
                    D_SQL = "EXECUTE SPC_CC_M106_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M106_F01(D_RCV_LST_IDX.CMB_TOKUI_KBN, D_SQL, False, Me.Name)
                Case Else
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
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
                Case D_RCV_LST_IDX.CMB_TOKUI_KBN
                    Me.CMB_TOKUI_KBN.Text = P2(0)
                    CMB_TOKUI_KBN._SetData(Utl_COM.FNC_CNV_NUL(CMB_TOKUI_KBN.Text, "").ToString)
                    Me.TXT_APPLICATION_DAY.Value = Date.Parse(P2(2))
                    '
                    FNC_KEY_REF()
                    ' Utl_COM.FNC_CMB_SET(CMB_TOKUI_KBN)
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

#Region "DataSet"

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        Dim D_IDX As Integer = 0
        ''
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            If P1.Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                With P1.Rows(P2)
                    '
                    TXT_RATE_OVER_1.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_1"), Nothing)
                    TXT_RATE_OVER_2.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_2"), Nothing)
                    TXT_RATE_OVER_3.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_3"), Nothing)
                    TXT_RATE_OVER_4.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_4"), Nothing)
                    TXT_RATE_OVER_5.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_5"), Nothing)
                    TXT_RATE_OVER_6.Value = Utl_COM.FNC_CNV_NUL(.Item("RATE_OVER_6"), Nothing)
                    '
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                    '---------------------------------------------------------------------------------------
                    '
                    '削除フラグ
                    If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                        Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                        'MessageBox.Show("ログインCD:" & TXT_USERCD.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                    Else
                        Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                    End If
                End With
                '
            Else
                'If Not D_MOD.Equals("A") Then
                '    MessageBox.Show("得意先区分:" & CMB_TOKUI_KBN.Text & "開始日付:" & TXT_APPLICATION_DAY.Text & "の販売掛率は存在しません。", _
                '                    "確認", MessageBoxButtons.OK)
                '    Me.TXT_APPLICATION_DAY.Focus() : Me.TXT_APPLICATION_DAY.SelectAll()
                'End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                SUB_KEY_ADD(D_RCV_LST_IDX.CMB_TOKUI_KBN, CMB_TOKUI_KBN.Value)
                SUB_KEY_ADD(D_RCV_LST_IDX.TXT_APPLICATION_DAY, TXT_APPLICATION_DAY.Text)
                '
                Call FNC_SCR_INT()
                '
                'KEYを呼び出し
                CMB_TOKUI_KBN._SetData(Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.CMB_TOKUI_KBN), "").ToString)
                TXT_APPLICATION_DAY.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_APPLICATION_DAY), "").ToString
                '-----------------------------------------------------------------------------------------
            End If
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
    ''' データセット(MRS)
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_LST(ByRef P1 As DataTable)
        Dim I As Integer = 0
        Dim D_IDX As Integer = 0
        ''
        Try
            '----------------------------------------------
            ' 明細の描画を中断する
            '----------------------------------------------
            SHT_明細.SuspendLayout()
            '
            '----------------------------------------------
            ' 明細の初期化
            '----------------------------------------------
            Call FNC_MRS_INT()
            '
            '----------------------------------------------
            ' データが存在しない場合は終了
            '----------------------------------------------
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            '----------------------------------------------
            '- 行が存在する場合、データを明細に表示
            '----------------------------------------------
            If P1.Rows.Count > 0 Then
                '----------------------------------------------
                '- 行数をセット
                '----------------------------------------------
                SHT_明細.RowCount = P1.Rows.Count
                '
                '----------------------------------------------
                '- 明細をセット 
                '----------------------------------------------
                For I = 0 To P1.Rows.Count - 1 Step 1
                    With SHT_明細.Rows(I)
                        '------------------------------------------------------------------------------------------------------------------
                        '- 項目参照 
                        '------------------------------------------------------------------------------------------------------------------
                        .Cells("DSP_NO").Value = Val(I + 1)
                        '
                        .Cells("DSP_APPLICATION_DAY").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("APPLICATION_DAY"), Nothing)
                        '
                        .Cells("DSP_RATE_OVER_1").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_1"), Nothing)
                        .Cells("DSP_RATE_OVER_2").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_2"), Nothing)
                        .Cells("DSP_RATE_OVER_3").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_3"), Nothing)
                        .Cells("DSP_RATE_OVER_4").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_4"), Nothing)
                        .Cells("DSP_RATE_OVER_5").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_5"), Nothing)
                        .Cells("DSP_RATE_OVER_6").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("RATE_OVER_6"), Nothing)
                        .Cells("DSP_BIKO").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("BIKO"), Nothing)
                        '------------------------------------------------------------------------------------------------------------------
                    End With
                Next
                '
            Else
                '----------------------------------------------
                '行が存在しない場合、表示しない
                '----------------------------------------------
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '----------------------------------------------
            ' 明細の描画を再開する
            '----------------------------------------------
            SHT_明細.ResumeLayout()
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
            Call SUB_RMV_EVT()
            '----------------------------------------------
            ' KEYチェック
            '----------------------------------------------
            If FNC_KEY_CHK(D_RCV_LST_IDX.CMB_TOKUI_KBN, CMB_TOKUI_KBN.Value) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_APPLICATION_DAY, TXT_APPLICATION_DAY.Text) Then
                '
                '------------------------------------------------
                'エラー初期化
                '------------------------------------------------
                STT_MSG.Panels(0).Width = 0
                STT_MSG.Panels(1).Text = ""
                Call Utl_Err.FNC_ERR_INT()
                '
                '------------------------------------------------
                '区分が選択されている場合
                '------------------------------------------------
                If (CMB_TOKUI_KBN.SelectedIndex > -1) Then
                    '
                    '------------------------------------------------
                    '- 明細を取得する
                    '------------------------------------------------
                    'If Not (IsNothing(TXT_APPLICATION_DAY.Value)) Then
                    D_SQL = "SPC_CC_M106_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY)
                    '
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    Call FNC_SET_DAT(D_TBL, 0)
                    'End If

                    '------------------------------------------------
                    '- リストを取得する
                    '------------------------------------------------
                    D_SQL = "SPC_CC_M106_LST1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN)
                    '
                    D_TBL_LST = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    Call FNC_SET_LST(D_TBL_LST)

                End If
                '
            End If
            '
            '------------------------------------------------
            'KEYを保存
            '------------------------------------------------
            SUB_KEY_ADD(D_RCV_LST_IDX.CMB_TOKUI_KBN, CMB_TOKUI_KBN.Value)
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_APPLICATION_DAY, TXT_APPLICATION_DAY.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
            If Not D_TBL_LST Is Nothing Then
                D_TBL_LST.Clear()
            End If
            '
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "EnableControl"

    ' ''' <summary>
    ' ''' 検索ボタン制御
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub FNC_BTN_CTL()
    '    Try
    '        Select Case ActiveControl.Name
    '            '
    '            Case Else
    '                FNC_KEY.KeySets(0).Item(3).Enabled = False
    '        End Select
    '    Catch ex As Exception

    '    End Try
    'End Sub

#End Region

#Region "End"

    ''' <summary>
    ''' プログラム終了
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_END()
        Try
            Call Utl_Err.FNC_ERR_INT()
            Call Utl_RDB.FNC_DPS_TBL(D_TBL)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#End Region

#Region "ラベル設定"
    ''' <summary>
    ''' ラベル設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SET_LBL_RATE_OVER()
        Dim D_IDX As Integer = 0
        '
        Try
            '----------------------------------------------------
            ' ラベル項目初期値設定
            '----------------------------------------------------
            D_LBL_TEXT = {"1:", "2:", "3:", "4:", "5:", "6:"}
            '
            '----------------------------------------------------
            ' 名称マスタから、504:価格グループを取得
            '----------------------------------------------------
            D_SQL = "EXECUTE SPC_M902_LST1 1,'504'"
            D_TBL = New DataTable
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            If D_TBL.Rows.Count > 0 Then
                For D_IDX = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(D_IDX)
                        D_LBL_TEXT(Val(.Item("code")) - 1) = Utl_COM.FNC_CNV_NUL(.Item("name"), "").ToString
                    End With
                Next
            Else
                '
            End If
            '
            '----------------------------------------------------
            ' ラベルに取得したデータを適用する
            '----------------------------------------------------
            For D_IDX = 0 To D_LBL_RATE_OVER.Count - 1 Step 1
                D_LBL_RATE_OVER(D_IDX).Text = D_LBL_TEXT(D_IDX)
                SHT_明細.ColumnHeaders.Item(0).Cells(D_LBL_RATE_OVER(D_IDX).Name).Value = D_LBL_TEXT(D_IDX)
            Next
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.Refresh()
        End Try
        '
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
    End Sub

#End Region

#Region "MultiRow"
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

    ''' <summary>
    ''' 明細ダブルクリック時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellContentDoubleClick(sender As Object, e As CellEventArgs) Handles SHT_明細.CellContentDoubleClick
        Try
            Call SUB_RMV_EVT()

            Dim D_APPLICATION_DAY As Object
            '
            '------------------------------------------------------------------------
            'DSP_APPLICATION_DAYを取得
            '------------------------------------------------------------------------
            D_APPLICATION_DAY = Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(e.RowIndex).Cells("DSP_APPLICATION_DAY").Value, Nothing)
            '
            If Not IsNothing(D_APPLICATION_DAY) Then
                '------------------------------------------------------------------------
                '適用開始日に、取得した日付を格納
                '------------------------------------------------------------------------
                Me.TXT_APPLICATION_DAY.Value = CDate(D_APPLICATION_DAY)
                '
                '------------------------------------------------------------------------
                ' KEYをクリアして、再読込
                '------------------------------------------------------------------------
                Call SUB_KEY_CLR()
                Call FNC_KEY_REF()
                '------------------------------------------------------------------------
            End If
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call SUB_ADD_EVT()
        End Try
    End Sub
End Class