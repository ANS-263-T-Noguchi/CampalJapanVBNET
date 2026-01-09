'****************************************************************************************************
'*
'* Summary         : 銀行マスタメンテナンス
'*
'* Create Date     : 2016/08/24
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


''' <summary>
''' 銀行マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M402_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_ACC_CD
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M401_I01"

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
    Dim D_KEY As String()

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.09.04"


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

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements IntCmnFrm.PRG_TITLE
    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL
    '
    Public Property ADD_FLG As Boolean Implements intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements intKenKbn.USE_FLG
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
                Case TXT_ACC_CD.Name
                    Call FNC_KEY_REF()
                    '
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
            Call FNC_SET_MOD("A")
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
            Call FNC_SET_MOD("U")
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
            Call FNC_DSP_LST()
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
            'Call FNC_MOV_REF("F")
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
            'Call FNC_MOV_REF("P")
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
            'Call FNC_MOV_REF("N")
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
            'Call FNC_MOV_REF("L")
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
            '            Call FNC_DSP_FND()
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

            'IMEの設定
            'Ime1.SetReadingStringOutput(TXT_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_BANK_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            'Ime1.SetReadingStringOutput(TXT_CUSTMOR_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_CUSTMOR_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            ''
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.TXT_ACC_CD.Focus()
            '
            Call Utl_COM.FNC_SCR_CLR(Me)


            'コンボボックス初期値設定
            Call SUB_INT_CMB()

            '
            'Call FNC_INP_CTL()
            Call FNC_SCR_INT()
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            Me.CMB_KARI_ACC_CD.IsSystemLibrary = True
            Me.CMB_KARI_EDA_UM.IsSystemLibrary = True
            Me.CMB_KARI_EDA_KBN.IsSystemLibrary = True
            Me.CMB_KARI_BMN_UM.IsSystemLibrary = True
            Me.CMB_KARI_BMN_KBN.IsSystemLibrary = True
            Me.CMB_KASHI_BMN_KBN.IsSystemLibrary = True
            Me.CMB_KASHI_BMN_UM.IsSystemLibrary = True
            Me.CMB_KASHI_EDA_KBN.IsSystemLibrary = True
            Me.CMB_KASHI_EDA_UM.IsSystemLibrary = True
            Me.CMB_KASHI_ACC_CD.IsSystemLibrary = True
            Me.CMB_TAX_BMN_UM.IsSystemLibrary = True
            Me.CMB_TAX_BMN_KBN.IsSystemLibrary = True
            Me.CMB_ACC_SYORI_KBN.IsSystemLibrary = True
            '    
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '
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

        '入力終了イベント
        '
        RemoveHandler TXT_ACC_CD.GotFocus, AddressOf TXT_GotFocus
        '
        RemoveHandler TXT_ACC_CD.Leave, AddressOf TXT_Key_Leave
        '
        RemoveHandler TXT_NAME.TextChanged, AddressOf TXT_NAME_TextChanged

    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        AddHandler TXT_ACC_CD.GotFocus, AddressOf TXT_GotFocus
        '
        AddHandler TXT_ACC_CD.Leave, AddressOf TXT_Key_Leave
        '
        AddHandler TXT_NAME.TextChanged, AddressOf TXT_NAME_TextChanged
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
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = False
                        .Item(1).Enabled = True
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
                        .Item(1).Enabled = False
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
                        .Item(1).Enabled = True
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
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(1).Enabled = True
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

            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '----------------------------------------------
            '
            Me.TXT_ACC_CD.Focus()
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

    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        '
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            'KEY空欄チェック
            If Utl_COM.FNC_CNV_NUL(TXT_ACC_CD.Text, "").Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_ACC_CD, LBL_ACC_CD, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            If TXT_NAME.Text.Trim().Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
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
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = Nothing
        '
        Try
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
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
                    '追加、更新
                    D_SQL = "SPC_CC_M402_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    D_SQL = D_SQL & _
                            Utl_RDB.FNC_SQL_VAL(TXT_ACC_CD.Text) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME_R) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ACC_KBN) & ","

                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ACC_DENNO) & "," ' 20160902
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KARI_ACC_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KARI_EDA_UM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_KARI_EDA_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KARI_EDA_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KARI_BMN_UM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_KARI_BMN_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KARI_BMN_KBN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KASHI_ACC_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KASHI_EDA_UM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_KASHI_EDA_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KASHI_EDA_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KASHI_BMN_UM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_KASHI_BMN_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_KASHI_BMN_KBN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TAX_BMN_UM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TAX_BMN_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TAX_BMN_KBN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_ACC_SYORI_KBN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO)
                    '
                Case "D"
                    '削除
                    D_SQL = "SPC_CC_M402_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & _
                            Utl_RDB.FNC_SQL_VAL(TXT_ACC_CD.Text)
                    '
            End Select
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '           
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        Case "9999"
                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '
                        Case "1"
                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            TXT_ACC_CD.Focus()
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
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT()  '20160904
                Call SUB_KEY_CLR()
                'Call FNC_KEY_REF() 20160904
                '
            ElseIf D_MOD.Equals("D") Then
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
            End If
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '            '
            TXT_ACC_CD.Focus() : TXT_ACC_CD.SelectAll()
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
                Case TXT_ACC_CD.Name
                    If D_MOD = "A" Then
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    Else
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    End If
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
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_FND()
        Dim D_FRM As frm_CC_M402_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CC_M402_FND1 " & _
                    Utl_COM.FNC_UPD_USR & ","
            D_FRM = New frm_CC_M402_F01(D_RCV_LST_IDX.TXT_ACC_CD, D_SQL, False, Me.Name)
            '
            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            '            '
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
                Case D_RCV_LST_IDX.TXT_ACC_CD
                    TXT_ACC_CD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("科目CD"), "")

                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()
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
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        ''
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            'エラー初期化
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            If P1.Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                With P1.Rows(P2)
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("ACC_NAME"), "")
                    TXT_NAME_R.Text = Utl_COM.FNC_CNV_NUL(.Item("ACC_NAME_R"), "")
                    TXT_ACC_KBN.Text = Utl_COM.FNC_CNV_NUL(.Item("ACC_KBN"), "")
                    TXT_ACC_DENNO.Text = Utl_COM.FNC_CNV_NUL(.Item("ACC_DENNO"), "") '20160902
                    '
                    CMB_KARI_ACC_CD._SetData(Utl_COM.FNC_CNV_NUL(.Item("KARI_ACC_CD"), ""))
                    '
                    CMB_KARI_EDA_UM._SetData(Utl_COM.FNC_CNV_NUL(.Item("KARI_EDA_UM"), ""))
                    TXT_KARI_EDA_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("KARI_EDA_CD"), "")
                    CMB_KARI_EDA_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("KARI_EDA_KBN"), ""))
                    '
                    CMB_KARI_BMN_UM._SetData(Utl_COM.FNC_CNV_NUL(.Item("KARI_BMN_UM"), ""))
                    CMB_KARI_BMN_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("KARI_BMN_KBN"), ""))
                    TXT_KARI_BMN_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("KARI_BMN_CD"), "")
                    '
                    CMB_KASHI_ACC_CD._SetData(Utl_COM.FNC_CNV_NUL(.Item("KASHI_ACC_CD"), ""))
                    '
                    CMB_KASHI_EDA_UM._SetData(Utl_COM.FNC_CNV_NUL(.Item("KASHI_EDA_UM"), ""))
                    TXT_KASHI_EDA_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("KASHI_EDA_CD"), "")
                    CMB_KASHI_EDA_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("KASHI_EDA_KBN"), ""))
                    '
                    CMB_KASHI_BMN_UM._SetData(Utl_COM.FNC_CNV_NUL(.Item("KASHI_BMN_UM"), ""))
                    TXT_KASHI_BMN_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("KASHI_BMN_CD"), "")
                    CMB_KASHI_BMN_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("KASHI_BMN_KBN"), ""))
                    '
                    CMB_TAX_BMN_UM._SetData(Utl_COM.FNC_CNV_NUL(.Item("TAX_BMN_UM"), ""))
                    TXT_TAX_BMN_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TAX_BMN_CD"), "")
                    CMB_TAX_BMN_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("TAX_BMN_KBN"), ""))
                    '
                    CMB_ACC_SYORI_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("ACC_SYORI_KBN"), ""))
                    '
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                End With
                '
                '- 共通 --------------------------------------------------------------------------------
                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                '---------------------------------------------------------------------------------------
                '
                '削除フラグ
                If CInt(Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    '
                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    'MessageBox.Show("ログインCD:" & TXT_USERCD.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                Else
                    If D_MOD.Equals("M") AndAlso ADD_FLG Then
                        FNC_KEY.KeySets(0).Item(1).Enabled = True
                    End If
                    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                End If
            Else
                If Not D_MOD.Equals("A") Then

                    MessageBox.Show("科目CD:" & TXT_ACC_CD.Text & "は存在しません。", "確認", MessageBoxButtons.OK)
                    Me.TXT_ACC_CD.Focus() : Me.TXT_ACC_CD.SelectAll()

                End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                'KEYを保存
                SUB_KEY_ADD(D_RCV_LST_IDX.TXT_ACC_CD, TXT_ACC_CD.Text)
                '
                Call FNC_SCR_INT()
                'KEYを呼び出し
                TXT_ACC_CD.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_ACC_CD), "").ToString
                '-----------------------------------------------------------------------------------------
            End If
            '
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_ACC_CD, TXT_ACC_CD.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            '
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_ACC_CD, TXT_ACC_CD.Text) Then
                If Not Me.TXT_ACC_CD.Text.Equals("") Then
                    D_SQL = "SPC_CC_M402_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_PRG_ID) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_ACC_CD) & ",1"
                    '
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    Call FNC_SET_DAT(D_TBL, 0)
                    '
                End If
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_BTN_CTL()
        Try
            Select Case ActiveControl.Name
                'Case TXT_BANK_CD.Name
                '    If D_MOD = "A" Then
                '        FNC_KEY.KeySets(0).Item(3).Enabled = False
                '    Else
                '        FNC_KEY.KeySets(0).Item(3).Enabled = True
                '    End If
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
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

#Region "名称変更処理"

    ''' <summary>
    ''' 名称変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TXT_NAME_TextChanged(sender As Object, e As EventArgs)
        Try
            If Me.TXT_NAME.Text.Length <= Me.TXT_NAME_R.MaxLength Then
                Me.TXT_NAME_R.Text = Me.TXT_NAME.Text
            Else
                Me.TXT_NAME_R.Text = Me.TXT_NAME.Text.Substring(0, Me.TXT_NAME_R.MaxLength)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
#End Region

End Class