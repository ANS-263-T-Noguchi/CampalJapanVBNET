''****************************************************************************************************
''*
''* Summary         : 得意先マスタメンテナンス
''*
''* Create Date     : 2016/02/22
''* Author          : M.Oba
''*
''* Last Update     :
''* Updater         :
''* Updated Contents:
''*
''****************************************************************************************************
''****************************************************************************************************
''* Imports
''****************************************************************************************************


' ''' <summary>
' ''' 得意先マスタメンテナンス
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_KC_M002_I01

    '#Region "Member Variable"

    '    Private Enum D_RCV_LST_IDX As Integer
    '        TXT_得意先CD
    '        TXT_郵便番号
    '        TXT_担当者CD
    '        TXT_請求先CD
    '        TXT_仕入先CD
    '        TXT_支店CD
    '        TXT_課CD
    '        TXT_地区
    '    End Enum

    '    ''' <summary>
    '    ''' ストアド(表示用)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_PRG_ID As String = "Frm_KC_M002_I01"

    '    ''' <summary>
    '    ''' SQL
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_SQL As String = ""

    '    ''' <summary>
    '    ''' データテーブル
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_TBL As New DataTable()

    '    ''' <summary>
    '    ''' モード
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_MOD As String = ""

    '    ''' <summary>
    '    ''' キー保存
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_KEY As String() = Nothing

    '    ''' <summary>
    '    ''' 0:初回画面起動時 1:それ以外
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private S_FLG As Integer = 0

    '    ''' <summary>
    '    ''' バージョン
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_PRG_VER As String = "Ver.2015.09.28"

    '    ''' <summary>
    '    ''' データ保存
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_得意先CD_2 As String = ""
    '    Private D_請求先CD As String = ""

    '    ''' <summary>
    '    ''' 得意先と請求先重複チェックフラグ
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_INP_FLG As Boolean = True

    '    ''' <summary>
    '    ''' 得意先CD
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_TKCD As String = ""

    '    ''' <summary>
    '    ''' data changed flag (if data registered or updated, return True)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private P_Changed As Boolean = False

    '    ''' <summary>
    '    ''' TextChange
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_TXT_LFG As Boolean = True

    '#End Region

    '#Region "Constructor"

    '    ''' <summary>
    '    ''' Constructor
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub New()
    '        '
    '        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
    '        Utl_COM.P_FRM_WIT.show()
    '        '
    '        ' この呼び出しは Windows フォーム デザイナで必要です。
    '        InitializeComponent()
    '        '
    '        ' InitializeComponent() 呼び出しの後に初期化を追加します。
    '        '
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' Constructor
    '    ''' </summary>
    '    ''' <param name="P1">得意先CD</param>
    '    ''' <remarks></remarks>
    '    Public Sub New(ByVal P1 As String)
    '        '
    '        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
    '        Utl_COM.P_FRM_WIT.show()
    '        ' この呼び出しは Windows フォーム デザイナで必要です。
    '        InitializeComponent()
    '        '
    '        ' InitializeComponent() 呼び出しの後に初期化を追加します。
    '        '
    '        D_TKCD = P1
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Property"

    '    ''' <summary>
    '    ''' data changed flag (if data registered or updated, return True)
    '    ''' </summary>
    '    ''' <value></value>
    '    ''' <returns></returns>
    '    ''' <remarks></remarks>
    '    ReadOnly Property Changed As Boolean
    '        Get
    '            Return P_Changed
    '        End Get
    '    End Property

    '#End Region

    '#Region "Event Code (Common)"

    '    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '        Try
    '            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"
    '            Call FNC_PRG_INT()
    '            Call Utl_COM.AddCommonEvent(Me)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
    '        Try
    '            Utl_COM.P_FRM_WIT.Hide()
    '            Me.Show()
    '            Me.Activate()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Frm_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    '        Try
    '            Call FNC_PRG_END()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
    '        Dim D_CTL As Control = Nothing
    '        '
    '        Try
    '            'ファンクションキーに割り付けられた設定を無効化
    '            e.Handled = True
    '            '
    '            D_CTL = Me.ActiveControl
    '            'Select Case TypeName(D_CTL)
    '            '    Case "GcNumber", "GcCombo", "GcDate", "GcTextBox"
    '            '        Call TXT_Key_Leave(D_CTL, New System.EventArgs())
    '            'End Select
    '            '
    '            Select Case e.Key
    '                Case GrapeCity.Win.Bars.ButtonKeys.F1
    '                    Call FNC_F01()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F2
    '                    Call FNC_F02()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F3
    '                    Call FNC_F03()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F4
    '                    Call FNC_F04()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F5
    '                    Call FNC_F05()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F6
    '                    Call FNC_F06()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F7
    '                    Call FNC_F07()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F8
    '                    Call FNC_F08()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F9
    '                    Call FNC_F09()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F10
    '                    Call FNC_F10()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F11
    '                    Call FNC_F11()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F12
    '                    Call FNC_F12()
    '                Case Else
    '                    GoTo EXIT_SUB
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Public Sub TXT_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
    '    TXT_得意先CD.GotFocus, _
    '    TXT_請求先CD.GotFocus, _
    '    TXT_担当者CD.GotFocus, _
    '    TXT_郵便番号.GotFocus, _
    '    TXT_仕入先CD.GotFocus
    '        Try
    '            '検索ボタン制御
    '            FNC_BTN_CTL()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    '        Try
    '            Me.Refresh()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Event Code (individual)"

    '    Private Sub TXT_得意先名_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TXT_得意先名.TextChanged
    '        Try
    '            '
    '            TXT_得意先略称.Text = TXT_得意先名.Text
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    '    TXT_得意先CD.Leave, _
    '    TXT_請求先CD.Leave, _
    '    TXT_郵便番号.Leave, _
    '    TXT_担当者CD.Leave, _
    '    TXT_仕入先CD.Leave, _
    '    TXT_課CD.Leave, _
    '    TXT_地区区分_2.Leave
    '        Try
    '            Select Case sender.Name
    '                Case "TXT_得意先CD"
    '                    Call FNC_KEY_REF()
    '                    If D_INP_FLG Then
    '                        Call FNC_REF_201(1)
    '                    End If
    '                    '
    '                Case "TXT_請求先CD"
    '                    Call FNC_REF_002()
    '                    If D_INP_FLG Then
    '                        Call FNC_REF_201(2)
    '                    End If
    '                    '
    '                Case "TXT_郵便番号"
    '                    Call FNC_REF_003()
    '                    '
    '                Case "TXT_担当者CD"
    '                    Call FNC_REF_005()
    '                    '
    '                Case "TXT_仕入先CD"
    '                    '  Call FNC_REF_001()
    '                    '
    '                Case "TXT_課CD"
    '                    Call FNC_REF_006(1)
    '                    '
    '                Case "TXT_地区区分_2"
    '                    Call FNC_REF_006(2)
    '                Case Else
    '                    GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub CHK_請求チェック_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHK_請求チェック.GotFocus
    '        Try
    '            '
    '            CHK_請求チェック.BackColor = ConstantVariable.TextBoxGotFocus
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    Private Sub CHK_請求チェック_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHK_請求チェック.LostFocus
    '        Try
    '            CHK_請求チェック.BackColor = ConstantVariable.ButtonLostFocus
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    Private Sub CHK_請求チェック_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHK_請求チェック.CheckedChanged
    '        Try
    '            '入力制御
    '            FNC_INP_CTL()
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    Private Sub STT_MSG_PanelClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles STT_MSG.PanelClick
    '        Try
    '            If STT_MSG.Panels(0).Equals(e.StatusBarPanel) Then
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "FunctionKey Code"

    '    Protected Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal keyData As System.Windows.Forms.Keys) As Boolean
    '        Const WM_KEYDOWN As Integer = &H100
    '        Const WM_SYSKEYDOWN As Integer = &H104
    '        If ((msg.Msg = WM_KEYDOWN) OrElse (msg.Msg = WM_SYSKEYDOWN)) Then
    '            Select Case keyData
    '                'F10 が Window 標準の機能を捉えるので強制置換
    '                Case Keys.F10
    '                    Call FNC_F10()
    '                    Return True
    '            End Select
    '        End If
    '        Return MyBase.ProcessCmdKey(msg, keyData)
    '    End Function

    '    ''' <summary>
    '    ''' F1 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F01()
    '        Try
    '            Call FNC_SET_MOD("A")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '    End Sub

    '    ''' <summary>
    '    ''' F2 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F02()
    '        Try
    '            Call FNC_SET_MOD("U")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F3 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F03()
    '        Try
    '            Call FNC_SET_MOD("D")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F4 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F04()
    '        Try
    '            Call FNC_DSP_LST()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F5 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F05()
    '        Try
    '            Call FNC_MOV_REF("F")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F6 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F06()
    '        Try
    '            Call FNC_MOV_REF("P")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F7 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F07()
    '        Try
    '            Call FNC_MOV_REF("N")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F8 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F08()
    '        Try
    '            Call FNC_MOV_REF("L")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F9 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F09()
    '        Try
    '            Call FNC_CMD_EXC()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F10 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F10()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F11 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F11()
    '        Try
    '            Call FNC_DSP_FND()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F12 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_F12()
    '        Try
    '            If D_MOD.Equals("M") Then
    '                Me.Close()
    '            Else
    '                Call FNC_SET_MOD("M")
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Processing Code"



    '    ''' <summary>
    '    ''' プログラム初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_PRG_INT()
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            P_Changed = False
    '            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
    '            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                D_KEY(I) = ""
    '            Next I
    '            Call Utl_Err.FNC_FID_INT()
    '            '
    '            ImeMode = ImeMode.Off
    '            '
    '            Call Ctl_MOD_IFO1.FNC_SET_IFO()
    '            '
    '            TXT_得意先CD.Focus()
    '            Call Utl_COM.FNC_SCR_CLR(Me)
    '            Call FNC_INP_CTL()
    '            Call FNC_SCR_INT()
    '            Call FNC_SET_MOD("M")
    '            CHK_請求チェック.ForeColor = Color.Red
    '            'DSP_請求先名.BackColor = SystemColors.Info
    '            Ime1.SetReadingStringOutput(TXT_得意先名, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_得意先カナ, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 画面初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SCR_INT()
    '        Try
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Call Utl_COM.FNC_TXT_CLR(Me)
    '            Call Utl_COM.FNC_TITLE(DSP_TITLE, "得意先マスタメンテナンス")
    '            Call Ctl_USR_IFO.FNC_CLR_IFO()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 処理モードセット
    '    ''' </summary>
    '    ''' <param name="P1">モード</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SET_MOD(ByVal P1 As String)
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            D_MOD = P1
    '            '
    '            Call Utl_Err.FNC_ERR_INT()
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
    '            '
    '            'モード別処理
    '            Select Case P1
    '                Case "A"
    '                    'Call FNC_SCR_INT()
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(4).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(5).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(6).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(7).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(10).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                    '
    '                Case "U"
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(4).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(5).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(6).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(7).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(10).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    '
    '                Case "D"
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(4).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(5).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(6).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(7).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(10).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_EXC
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    '
    '                Case "M"
    '                    Call FNC_SCR_INT()
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(4).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(5).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(6).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(7).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(10).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_MUE
    '                    '
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                Case Else
    '                    GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '
    '            '検索ボタン制御
    '            If S_FLG = 1 Then
    '                FNC_BTN_CTL()
    '            Else
    '                S_FLG = 1
    '            End If
    '            TXT_得意先CD.Focus()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' プログラム終了
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_PRG_END()
    '        Try
    '            Call Utl_Err.FNC_ERR_INT()
    '            Call Utl_RDB.FNC_DPS_TBL(D_TBL)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 画面入力値検査
    '    ''' </summary>
    '    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_SCR_CHK() As Boolean
    '        Dim D_RTN As Boolean = True
    '        '
    '        Try
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            Call Utl_Err.FNC_ERR_INT()
    '            '
    '            'KEY空欄チェック
    '            If IsNothing(TXT_得意先CD.Value()) OrElse TXT_得意先CD.Text().Trim().Equals("") Then
    '                Call Utl_Err.FNC_ERR_ADD(TXT_得意先CD, LBL_得意先CD, CNS_COM.C_MSG_MST_INP)
    '                STT_MSG.Panels(1).Text = ""
    '                D_RTN = False
    '            End If
    '            '
    '            '必須チェック
    '            If Not D_MOD.Equals("D") Then
    '                'If TXT_郵便番号.Text.Equals("") Then
    '                '    Call Utl_Err.FNC_ERR_ADD(TXT_郵便番号, LBL_郵便番号, CNS_COM.C_MSG_MST_INP)
    '                '    STT_MSG.Panels(1).Text = ""
    '                '    D_RTN = False
    '                'End If
    '                '
    '                If TXT_得意先名.Text().Trim().Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_得意先名, LBL_得意先名, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If IsNothing(TXT_担当者CD.Value()) OrElse TXT_担当者CD.Text().Trim().Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_担当者CD, LBL_担当者, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If CMB_仕切書郵送区分.SelectedIndex = -1 Then
    '                    Call Utl_Err.FNC_ERR_ADD(CMB_仕切書郵送区分, LBL_仕切書郵送区分, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If CMB_会社区分.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(CMB_会社区分, LBL_会社区分, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If TXT_支店CD.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_支店CD, LBL_支店CD, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If TXT_課CD.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_課CD, LBL_課CD, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If TXT_地区区分_1.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_地区区分_1, LBL_地区区分1, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If TXT_地区区分_2.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_地区区分_2, LBL_地区区分2, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If TXT_請求先CD.Text.Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_請求先CD, LBL_請求先CD, CNS_COM.C_MSG_MST_INP)
    '                    STT_MSG.Panels(1).Text = ""
    '                    D_RTN = False
    '                End If
    '                '
    '                If CHK_請求チェック.Checked = True Then
    '                    If CMB_入金方法区分.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金方法区分, LBL_入金方法区分, CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    '
    '                    If CMB_請求締日_1.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_1, LBL_請求締日, "請求締日1を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    '
    '                    '入金予定月日は任意入力
    '                    'ただし、月と日両方入力されていない場合エラー
    '                    If CMB_入金予定月_1.Text.Equals("") AndAlso Not CMB_入金予定日_1.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定月_1, LBL_入金予定月, "入金予定月1を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    If Not CMB_入金予定月_1.Text.Equals("") AndAlso CMB_入金予定日_1.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定日_1, LBL_入金予定日, "入金予定日1を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    '
    '                    If CMB_入金予定月_2.Text.Equals("") AndAlso Not CMB_入金予定日_2.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定月_2, LBL_入金予定日, "入金予定月2を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    If Not CMB_入金予定月_2.Text.Equals("") AndAlso CMB_入金予定日_2.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定日_2, LBL_入金予定日, "入金予定日2を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    '
    '                    If CMB_入金予定月_3.Text.Equals("") AndAlso Not CMB_入金予定日_3.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定月_3, LBL_入金予定日, "入金予定月3を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    If Not CMB_入金予定月_3.Text.Equals("") AndAlso CMB_入金予定日_3.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_入金予定日_3, LBL_入金予定日, "入金予定日3を" & CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    '
    '                    If CMB_消費税算出区分.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_消費税算出区分, LBL_消費税算出区分, CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                    If CMB_消費税端数区分.Text.Equals("") Then
    '                        Call Utl_Err.FNC_ERR_ADD(CMB_消費税端数区分, LBL_消費税端数区分, CNS_COM.C_MSG_MST_INP)
    '                        STT_MSG.Panels(1).Text = ""
    '                        D_RTN = False
    '                    End If
    '                Else
    '                    If Len(TXT_得意先CD.Text) <> 0 AndAlso Len(TXT_請求先CD.Text) <> 0 AndAlso _
    '                       TXT_得意先CD.Text = TXT_請求先CD.Text Then
    '                        Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, "得意先と請求先が同じです！")
    '                        TXT_得意先CD.BackColor = ConstantVariable.ObjectError
    '                        TXT_請求先CD.BackColor = ConstantVariable.ObjectError
    '                        D_RTN = False
    '                    End If
    '                End If
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_SCR_CHK = D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' 実行
    '    ''' </summary>
    '    ''' <returns>True:成功 / False:失敗</returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_CMD_EXC() As Boolean
    '        Dim D_RTN As Boolean = False
    '        Dim D_MSG_RTN As DialogResult = Nothing
    '        Dim I As Integer = 0
    '        Dim D_ZIPCD As String = ""
    '        '
    '        Try
    '            '得意先と請求先重複チェックフラグ=False
    '            D_INP_FLG = False
    '            '
    '            If Not FNC_SCR_CHK() Then
    '                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '            If D_MOD.Equals("A") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
    '            ElseIf D_MOD.Equals("U") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
    '            ElseIf D_MOD.Equals("D") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
    '            End If
    '            If D_MSG_RTN.Equals(DialogResult.No) Then
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '            D_ZIPCD = Replace(TXT_郵便番号.Text, "-", "")
    '            '
    '            If Not D_MOD.Equals("D") Then
    '                '更新
    '                D_SQL = "SPC_M002_ACT1 " & _
    '                    Utl_COM.FNC_UPD_USR & "," & _
    '                    "'" & D_MOD & "'," & _
    '                    "'" & D_PRG_ID & "'," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先名) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先カナ) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先略称) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(D_ZIPCD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_住所_1) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_住所_2) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_TEL) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_FAX) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先担当者名) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_担当者CD) & "," & _
    '                    "'" & CMB_雑得意先区分.Value & "'," & _
    '                    "'" & (CMB_仕切書郵送区分.Value & "'," & _
    '                    "'" & CMB_会社区分.Value & "'," & _
    '                    IIf(CHK_仕入自動発生.Checked.Equals(True), 1, 2) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_仕入先CD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_支店CD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_課CD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_地区区分_1) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_地区区分_2) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_請求先CD) & "," & _
    '                    "'" & CMB_入金方法区分.Value & "'," & _
    '                    "'" & CMB_振込手数料負担.Value & "'," & _
    '                    "'" & CMB_請求締日_1.Value & "'," & _
    '                    "'" & CMB_請求締日_2.Value & "'," & _
    '                    "'" & CMB_請求締日_3.Value & "'," & _
    '                    "'" & CMB_入金予定月_1.Value & "'," & _
    '                    "'" & CMB_入金予定月_2.Value & "'," & _
    '                    "'" & CMB_入金予定月_3.Value & "'," & _
    '                    "'" & CMB_入金予定日_1.Value & "'," & _
    '                    "'" & CMB_入金予定日_2.Value & "'," & _
    '                    "'" & CMB_入金予定日_3.Value & "'," & _
    '                    "'" & CMB_入金予定日休日.Value & "'," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_信用限度額) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_現金払限度額) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_手形支払比率) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_手形サイト日数) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_補償額) & "," & _
    '                    "'" & CMB_消費税算出区分.Value & "'," & _
    '                    "'" & CMB_消費税端数区分.Value & "'," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_備考) & "," & _
    '                    IIf(CHK_請求チェック.Checked.Equals(True), 1, 2))
    '            Else
    '                '削除
    '                D_SQL = "EXECUTE SPC_M002_ACT2 " & _
    '                        Utl_COM.FNC_UPD_USR & "," & _
    '                        "'" & D_PRG_ID & "'," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_請求先CD) & "," & _
    '                        IIf(CHK_請求チェック.Checked.Equals(True), "1", "2")
    '            End If
    '            '
    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            '
    '            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
    '                Call Utl_Err.FNC_ERR_INT()
    '                For I = 0 To D_TBL.Rows.Count - 1 Step 1
    '                    Select Case D_TBL.Rows(I).Item("id")
    '                        Case "9999"
    '                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                        Case "5001"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_2, LBL_請求締日, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_2.Focus()
    '                        Case "5002"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_3, LBL_請求締日, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_3.Focus()
    '                        Case "4004"
    '                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_1.Focus()
    '                        Case "4001"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_2, LBL_請求締日, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_2.Focus()
    '                        Case "4002"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_3, LBL_請求締日, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_3.Focus()
    '                        Case "4003"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_請求締日_3, LBL_請求締日, D_TBL.Rows(I).Item("message"))
    '                            CMB_請求締日_3.Focus()
    '                        Case "3001"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_入金予定月_3, LBL_入金予定月, D_TBL.Rows(I).Item("message"))
    '                            CMB_入金予定月_3.Focus()
    '                        Case "3002"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_入金予定日_3, LBL_入金予定日, D_TBL.Rows(I).Item("message"))
    '                            CMB_入金予定日_3.Focus()
    '                        Case "2001"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_入金予定月_2, LBL_入金予定月, D_TBL.Rows(I).Item("message"))
    '                            CMB_入金予定月_2.Focus()
    '                        Case "2002"
    '                            Call Utl_Err.FNC_ERR_ADD(CMB_入金予定日_2, LBL_入金予定日, D_TBL.Rows(I).Item("message"))
    '                            CMB_入金予定日_2.Focus()
    '                        Case "1001"
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_請求先CD, LBL_請求先CD, D_TBL.Rows(I).Item("message"))
    '                            TXT_請求先CD.Focus()
    '                        Case "1005"
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_請求先CD, LBL_請求先CD, D_TBL.Rows(I).Item("message"))
    '                            TXT_請求先CD.Focus()
    '                        Case "1"
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_得意先CD, LBL_得意先CD, D_TBL.Rows(I).Item("message"))
    '                            TXT_得意先CD.Focus()
    '                        Case "2"
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_得意先CD, LBL_得意先CD, D_TBL.Rows(I).Item("message"))
    '                            TXT_得意先CD.Focus()
    '                        Case "3"
    '                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                            TXT_得意先CD.Focus()
    '                        Case "4"
    '                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                            TXT_得意先CD.Focus()
    '                        Case "5"
    '                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                            TXT_得意先CD.Focus()
    '                    End Select
    '                Next I
    '                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '                '
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '            '正常終了
    '            If D_MOD.Equals("A") Then
    '                Call FNC_SCR_INT()
    '                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                    D_KEY(I) = ""
    '                Next I
    '                '
    '            ElseIf D_MOD.Equals("U") Then
    '                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                    D_KEY(I) = ""
    '                Next I
    '                Call FNC_KEY_REF()
    '                '
    '            ElseIf D_MOD.Equals("D") Then
    '                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
    '                Call Ctl_USR_IFO.FNC_DEL_IFO()
    '            End If
    '            '
    '            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
    '            'Frm_Error.Hide()
    '            '
    '            TXT_得意先CD.Focus()
    '            TXT_得意先CD.SelectAll()
    '            '
    '            D_RTN = True
    '            D_INP_FLG = True
    '            P_Changed = True
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            D_TBL.Clear()
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_CMD_EXC = D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' 項目参照
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_DSP_LST()
    '        Dim D_FRM As Form = Nothing
    '        '
    '        Try
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Select Case ActiveControl.Name
    '                Case "TXT_得意先CD"
    '                    Call FNC_DSP_FND()
    '                    GoTo EXIT_SUB
    '                    '
    '                Case "TXT_郵便番号"
    '                    D_SQL = "EXECUTE SPC_M903_FND " & Utl_COM.FNC_UPD_USR & ","
    '                    '
    '                    D_FRM = New frm_KC_M903_F01(D_RCV_LST_IDX.TXT_郵便番号, D_SQL, False, Me.Name)
    '                    '
    '                Case "TXT_担当者CD"
    '                    D_SQL = "EXECUTE SPC_M202_FND " & Utl_COM.FNC_UPD_USR & ","
    '                    '
    '                    D_FRM = New frm_KC_M202_F01(D_RCV_LST_IDX.TXT_担当者CD, D_SQL, False, Me.Name)
    '                    '
    '                Case "TXT_請求先CD"
    '                    D_SQL = "EXECUTE SPC_M002_FND " & Utl_COM.FNC_UPD_USR & ","
    '                    '
    '                    D_FRM = New frm_KC_M002_F01(D_RCV_LST_IDX.TXT_請求先CD, D_SQL, False, Me.Name)
    '                    '
    '                Case "TXT_仕入先CD"
    '                    D_SQL = "EXECUTE SPC_M005_FND " & Utl_COM.FNC_UPD_USR & ","
    '                    '
    '                    'D_FRM = New frm_KC_M005_F01(D_RCV_LST_IDX.TXT_請求先CD, D_SQL, False, Me.Name)
    '                    '
    '                Case "TXT_課CD"
    '                    D_SQL = "EXECUTE SPC_M201_FND " & Utl_COM.FNC_UPD_USR & ",1,"
    '                    If TXT_支店CD.Text = "" Then
    '                        TXT_支店CD.Text = 1
    '                    End If
    '                    D_FRM = New frm_KC_M201_F01(D_RCV_LST_IDX.TXT_課CD, D_SQL, Me.Name, 1, TXT_支店CD.Text)
    '                    '
    '                Case "TXT_地区区分_1", "TXT_地区区分_2"
    '                    D_SQL = "EXECUTE SPC_M201_FND " & Utl_COM.FNC_UPD_USR & ",2,"
    '                    If TXT_支店CD.Text = "" Then
    '                        TXT_支店CD.Text = 1
    '                    End If
    '                    D_FRM = New frm_KC_M201_F01(D_RCV_LST_IDX.TXT_地区, D_SQL, Me.Name, 2, TXT_支店CD.Text)
    '                    '
    '                Case Else
    '                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
    '                    GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '
    '            If Not IsNothing(D_FRM) Then
    '                Me.Hide()
    '                D_FRM.ShowDialog(Me)
    '                D_FRM.Dispose()
    '                D_FRM = Nothing
    '                Me.Show()
    '                Me.Refresh()
    '                Me.Activate()
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 検索画面遷移
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_DSP_FND()
    '        Dim D_FRM As frm_KC_M002_F01 = Nothing
    '        '
    '        Try
    '            D_SQL = "EXECUTE SPC_M002_FND " & _
    '                    Utl_COM.FNC_UPD_USR & ","
    '            D_FRM = New frm_KC_M002_F01(D_RCV_LST_IDX.TXT_得意先CD, D_SQL, False, Me.Name)
    '            '
    '            Me.Hide()
    '            D_FRM.ShowDialog(Me)
    '            D_FRM.Dispose()
    '            D_FRM = Nothing
    '            Me.Show()
    '            Me.Refresh()
    '            Me.Activate()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 検索結果受取
    '    ''' </summary>
    '    ''' <param name="P1">参照インデｯクス</param>
    '    ''' <param name="P2">DataRow</param>
    '    ''' <remarks></remarks>
    '    Public Sub FNC_RCV_LST(ByVal P1 As Integer, ByVal P2 As DataRow)
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            If IsNothing(P2) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            Select Case P1
    '                Case D_RCV_LST_IDX.TXT_得意先CD
    '                    Call Utl_COM.FNC_SET_NUM(TXT_得意先CD, P2.Item("得意先CD"))
    '                    '
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                    Call FNC_KEY_REF()
    '                    '
    '                Case D_RCV_LST_IDX.TXT_担当者CD
    '                    TXT_担当者CD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), 0)
    '                    DSP_担当者名.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員名"), "")
    '                    '
    '                Case D_RCV_LST_IDX.TXT_郵便番号
    '                    TXT_郵便番号.Text = Utl_COM.FNC_CNV_NUL(P2.Item("郵便番号"), "")
    '                    TXT_住所_1.Text = Utl_COM.FNC_CNV_NUL(P2.Item("住所"), "")
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = TXT_郵便番号.Text()
    '                    '
    '                Case D_RCV_LST_IDX.TXT_請求先CD
    '                    TXT_請求先CD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("請求先CD"), 0)
    '                    DSP_請求先名.Text = Utl_COM.FNC_CNV_NUL(P2.Item("請求先名"), "")
    '                    '請求先情報設定処理
    '                    Call FNC_REF_301()
    '                    '
    '                Case D_RCV_LST_IDX.TXT_仕入先CD
    '                    TXT_仕入先CD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("仕入先CD"), "")
    '                    DSP_仕入先名.Text = Utl_COM.FNC_CNV_NUL(P2.Item("仕入先名"), "")
    '                    '
    '                Case D_RCV_LST_IDX.TXT_課CD
    '                    TXT_課CD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("課CD"), "")
    '                    DSP_地区_1.Text = Utl_COM.FNC_CNV_NUL(P2.Item("組織名"), "")
    '                    '
    '                Case D_RCV_LST_IDX.TXT_地区
    '                    TXT_地区区分_1.Text = Utl_COM.FNC_CNV_NUL(P2.Item("地区1CD"), "")
    '                    TXT_地区区分_2.Text = Utl_COM.FNC_CNV_NUL(P2.Item("地区2CD"), "")
    '                    DSP_地区_2.Text = Utl_COM.FNC_CNV_NUL(P2.Item("組織名"), "")
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' データセット
    '    ''' </summary>
    '    ''' <param name="P1">データテーブル</param>
    '    ''' <param name="P2">行インデックス</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
    '        Dim I As Integer = 0
    '        ''
    '        Try
    '            If IsNothing(P1) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '    '
    '            If P1.Rows.Count > 0 Then
    '                TXT_得意先CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TKCD"), "")
    '                TXT_得意先名.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME"), "")
    '                TXT_得意先カナ.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAMEKN"), "")
    '                TXT_得意先略称.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME_R"), "")
    '                TXT_郵便番号.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("UBIN_NO"), "")
    '                TXT_住所_1.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS1"), "")
    '                TXT_住所_2.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS2"), "")
    '                TXT_TEL.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TEL"), "")
    '                TXT_FAX.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("FAX"), "")
    '                TXT_得意先担当者名.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TKTN_NAME"), "")
    '                Utl_COM.FNC_SET_NUM(TXT_担当者CD, P1.Rows(P2).Item("TANCD"))
    '                DSP_担当者名.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHAINNA"), "")
    '                CMB_会社区分.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("KAISYA_CD"), "")
    '                If Utl_COM.FNC_CNV_NUL(P1.Rows(0).Item("SHIIRE_AUTO"), 0) = 1 Then
    '                    CHK_仕入自動発生.Checked = True
    '                Else
    '                    CHK_仕入自動発生.Checked = False
    '                End If
    '                TXT_仕入先CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHIIRE_CD"), "")
    '                DSP_仕入先名.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHIIRENAME"), "")
    '                CMB_雑得意先区分.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ZATU_KBN"), "")
    '                TXT_支店CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHITENCD"), "")
    '                TXT_課CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("KACD"), "")
    '                DSP_地区_1.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("KANAME"), "")
    '                TXT_地区区分_1.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("CHIKUCD1"), "")
    '                TXT_地区区分_2.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("CHIKUCD2"), "")
    '                DSP_地区_2.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TIKUNAME"), "")
    '                CMB_仕切書郵送区分.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("YUSO_KBN"), "")
    '                TXT_請求先CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SEIKYU_CD"), "")
    '                '
    '                '2013/05/14場所異動
    '                If TXT_得意先CD.Text.Equals(TXT_請求先CD.Text) Then
    '                    CHK_請求チェック.Checked = True
    '                Else
    '                    CHK_請求チェック.Checked = False
    '                    '
    '                    'CHK_請求チェック=Fになると初期化されてしまうため再度請求先コード入力
    '                    TXT_請求先CD.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SEIKYU_CD"), "")
    '                End If
    '                '項目の色チェンジ
    '                Call FNC_INP_CTL()
    '                '
    '                DSP_請求先名.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SEIKYUNAME"), "")
    '                CMB_入金方法区分.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NYUKIN_KBN"), "")
    '                CMB_振込手数料負担.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TESURYO_KBN"), "")
    '                CMB_請求締日_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN1"), "")
    '                CMB_請求締日_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN2"), "")
    '                CMB_請求締日_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN3"), "")
    '                CMB_入金予定月_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN1"), "")
    '                CMB_入金予定月_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN2"), "")
    '                CMB_入金予定月_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN3"), "")
    '                CMB_入金予定日_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN1"), "")
    '                CMB_入金予定日_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN2"), "")
    '                CMB_入金予定日_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN3"), "")
    '                CMB_入金予定日休日.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KYUKBN"), "")
    '                CMB_消費税算出区分.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_KBN"), "")
    '                CMB_消費税端数区分.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_HASUKBN"), "")
    '                Utl_COM.FNC_SET_NUM(TXT_信用限度額, Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TRUST_AMOUNT"), 0))
    '                Utl_COM.FNC_SET_NUM(TXT_現金払限度額, Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CASH_CELIG"), 0))
    '                Utl_COM.FNC_SET_NUM(TXT_手形支払比率, Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILLPAY_RATE"), 0))
    '                TXT_手形サイト日数.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILL_SITE"), "")
    '                Utl_COM.FNC_SET_NUM(TXT_補償額, Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HOSYO_AMOUNT"), 0))
    '                TXT_備考.Text = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BIKO"), "")
    '                '
    '                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
    '                If CInt(Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = False
    '                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
    '                    MessageBox.Show("得意先CD:" & TXT_得意先CD.Value & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
    '                Else
    '                    If D_MOD.Equals("M") Then
    '                        FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    End If
    '                    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
    '                End If

    '            Else
    '                '
    '                If Not D_MOD.Equals("A") Then
    '                    MessageBox.Show("得意先CD:" & TXT_得意先CD.Value & "は存在しません。", "確認", MessageBoxButtons.OK)
    '                    TXT_得意先CD.Focus()
    '                End If
    '                'Call FNC_SCR_INT()
    '                TXT_得意先CD.Text = D_KEY(D_RCV_LST_IDX.TXT_得意先CD)
    '            End If
    '            '
    '            D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_請求先CD) = TXT_請求先CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_担当者CD) = TXT_担当者CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = TXT_郵便番号.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_仕入先CD) = TXT_仕入先CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_課CD) = TXT_課CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_支店CD) = TXT_支店CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_地区) = TXT_地区区分_1.Text() + TXT_地区区分_2.Text()
    '            TXT_得意先CD.SelectAll()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' Key 参照
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_KEY_REF()
    '        Try
    '            If Not TXT_得意先CD.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_得意先CD)) Then
    '                D_SQL = "EXECUTE SPC_M002_INQ " & _
    '                         Utl_COM.FNC_UPD_USR & "," & _
    '                         Utl_RDB.FNC_SQL_VAL(TXT_得意先CD)
    '                '
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                Call FNC_SET_DAT(D_TBL, 0)
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' Move 参照
    '    ''' </summary>
    '    ''' <param name="P1">移動方向 (F:先頭 / P:前 / N:次 / L:末尾)</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_MOV_REF(ByVal P1 As String)
    '        Try
    '            TXT_得意先CD.Focus()
    '            '
    '            D_SQL = "EXECUTE SPC_M002_MOV " & _
    '                    Utl_COM.FNC_UPD_USR & "," & _
    '                    "'" & P1 & "'," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '                    "1"
    '            '
    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '            Call FNC_SET_DAT(D_TBL, 0)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：請求先CD、請求先支店CD)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_002()
    '        Try
    '            If Not D_KEY(D_RCV_LST_IDX.TXT_請求先CD).Equals(TXT_請求先CD.Text) Then
    '                If Not TXT_請求先CD.Text.Equals("") Then
    '                    D_SQL = "SPC_M003_INQ " & _
    '                            Utl_COM.FNC_UPD_USR & "," & _
    '                            Utl_RDB.FNC_SQL_VAL(TXT_請求先CD)
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                    '
    '                    If D_TBL.Rows.Count > 0 Then
    '                        With D_TBL.Rows(0)
    '                            DSP_請求先名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYUNAME"), "")
    '                        End With
    '                    Else
    '                        MsgBox("その請求先は存在しません！", vbExclamation, "確　認")
    '                        '
    '                        DSP_請求先名.Text = ""
    '                        '
    '                        TXT_請求先CD.Focus()
    '                        TXT_請求先CD.SelectAll()
    '                    End If
    '                End If
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：郵便番号)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_003()
    '        Try
    '            If Not TXT_郵便番号.Text.Equals(TXT_郵便番号.Tag) Then
    '                D_SQL = "SPC_M903_INQ " & _
    '                         Utl_COM.FNC_UPD_USR & "," & _
    '                         Replace(Utl_RDB.FNC_SQL_VAL(TXT_郵便番号), "-", "")
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                If D_TBL.Rows.Count > 0 Then
    '                    TXT_郵便番号.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ZIP_CD"), "")
    '                    TXT_住所_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ADRS"), "")
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = TXT_郵便番号.Text
    '                Else
    '                    TXT_住所_1.Text = ""
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = ""
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try

    '    End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：川島商事担当CD)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_005()
    '        Try
    '            If Not TXT_担当者CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_担当者CD)) Then
    '                If Not TXT_担当者CD.Text <> "" Then
    '                    D_SQL = "EXECUTE SPC_M203_INQ " & _
    '                           Utl_COM.FNC_UPD_USR & "," & _
    '                           Utl_RDB.FNC_SQL_VAL(TXT_担当者CD)
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                End If
    '                If D_TBL.Rows.Count > 0 Then
    '                    'TXT_担当者CD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHAINCD"), "")
    '                    DSP_担当者名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHAINNA"), "")
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_担当者CD) = TXT_担当者CD.Text
    '                Else
    '                    MsgBox("その営業担当者CDは登録されていません！", vbExclamation, "確　認")
    '                    TXT_担当者CD.Text = ""
    '                    DSP_担当者名.Text = ""
    '                    TXT_担当者CD.Focus()
    '                    TXT_担当者CD.SelectAll()
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_担当者CD) = ""
    '                End If
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：課名/地区名)
    '    ''' </summary>
    '    ''' <param name="P1">1:課 2:地区</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_006(ByVal P1 As Integer)
    '        Dim D_INQ As String = ""
    '        Try
    '            If Not (TXT_地区区分_1.Text + TXT_地区区分_2.Text).Equals(D_KEY(D_RCV_LST_IDX.TXT_地区)) OrElse _
    '               Not TXT_課CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_課CD)) Then
    '                Select Case P1
    '                    Case 1
    '                        D_INQ = "'3'"
    '                    Case 2
    '                        D_INQ = "'5'"
    '                End Select
    '                '
    '                If TXT_支店CD.Text = "" Then
    '                    MessageBox.Show("支店CDを入力してください。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
    '                    TXT_支店CD.Focus()
    '                End If
    '                D_SQL = "SPC_M201_INQ " & _
    '                        Utl_COM.FNC_UPD_USR & "," & _
    '                        D_INQ & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_支店CD) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_課CD) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_地区区分_1) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_地区区分_2)
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                If D_TBL.Rows.Count > 0 Then
    '                    Select Case P1
    '                        Case 1
    '                            TXT_課CD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BUCD"), "")
    '                            DSP_地区_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
    '                        Case 2
    '                            TXT_地区区分_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CHIKUCD1"), "")
    '                            TXT_地区区分_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CHIKUCD2"), "")
    '                            DSP_地区_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
    '                    End Select
    '                    '
    '                    D_KEY(D_RCV_LST_IDX.TXT_地区) = TXT_地区区分_1.Text + TXT_地区区分_2.Text
    '                    D_KEY(D_RCV_LST_IDX.TXT_課CD) = TXT_課CD.Text
    '                Else
    '                    Select Case P1
    '                        Case 1
    '                            TXT_課CD.Text = ""
    '                            DSP_地区_1.Text = ""
    '                            MsgBox("その課は存在しません！", vbExclamation, "確　認")
    '                            TXT_課CD.Focus()
    '                            TXT_課CD.SelectAll()
    '                        Case 2
    '                            TXT_地区区分_1.Text = ""
    '                            TXT_地区区分_2.Text = ""
    '                            DSP_地区_2.Text = ""
    '                            MsgBox("その地区は存在しません！", vbExclamation, "確　認")
    '                            TXT_地区区分_1.Focus()
    '                            TXT_地区区分_1.SelectAll()
    '                    End Select
    '                        '
    '                    D_KEY(D_RCV_LST_IDX.TXT_地区) = ""
    '                    D_KEY(D_RCV_LST_IDX.TXT_課CD) = ""
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 得意先と請求先一致チェック
    '    ''' </summary>
    '    ''' <param name="P1">1:得意先 2:請求先</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_201(ByVal P1 As Integer)
    '        Try
    '            If P1 = 1 Then
    '                '得意先から見た請求先参照処理
    '                If Not D_得意先CD_2.Equals(TXT_請求先CD.Text) Then
    '                    If CHK_請求チェック.Checked = False AndAlso TXT_得意先CD.Text.Equals(TXT_請求先CD.Text) Then
    '                        MsgBox("得意先と請求先が同じです！", vbExclamation, "確　認")
    '                        D_得意先CD_2 = TXT_請求先CD.Text
    '                        '
    '                        TXT_得意先CD.Focus()
    '                        TXT_得意先CD.SelectAll()
    '                    End If
    '                Else
    '                    D_得意先CD_2 = TXT_請求先CD.Text
    '                End If
    '            ElseIf P1 = 2 Then
    '                '請求先から見た得意先参照処理
    '                If Not D_請求先CD.Equals(TXT_請求先CD.Text) Then
    '                    If CHK_請求チェック.Checked = False AndAlso TXT_得意先CD.Text.Equals(TXT_請求先CD.Text) Then
    '                        MsgBox("得意先と請求先が同じです！", vbExclamation, "確　認")
    '                        D_請求先CD = TXT_請求先CD.Text
    '                        '
    '                        TXT_請求先CD.Text = ""
    '                        DSP_請求先名.Text = ""
    '                        TXT_請求先CD.Focus()
    '                        TXT_請求先CD.SelectAll()
    '                        '今回値として差分比較用に値をTagに設定
    '                        D_KEY(D_RCV_LST_IDX.TXT_請求先CD) = TXT_請求先CD.Text()
    '                    Else
    '                        '請求情報設定処理
    '                        Call FNC_REF_301()
    '                    End If
    '                Else
    '                    D_請求先CD = TXT_請求先CD.Text
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    '    End Sub

    '    ''' <summary>
    '    ''' 請求先情報取得＆設定処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_REF_301()
    '        Try
    '            If Not TXT_請求先CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_請求先CD)) Then
    '                D_SQL = "SPC_M003_INQ " & _
    '                        Utl_COM.FNC_UPD_USR & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_請求先CD)
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                If D_TBL.Rows.Count > 0 Then
    '                    '請求情報を設定
    '                    TXT_請求先CD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYU_CD"), "")
    '                    DSP_請求先名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYUNAME"), "")
    '                    CMB_入金方法区分.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KBN"), "")
    '                    CMB_振込手数料負担.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TESURYO_KBN"), "")
    '                    CMB_請求締日_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN1"), "")
    '                    CMB_請求締日_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN2"), "")
    '                    CMB_請求締日_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN3"), "")
    '                    CMB_入金予定月_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN1"), "")
    '                    CMB_入金予定月_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN2"), "")
    '                    CMB_入金予定月_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN3"), "")
    '                    CMB_入金予定日_1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN1"), "")
    '                    CMB_入金予定日_2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN2"), "")
    '                    CMB_入金予定日_3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN3"), "")
    '                    CMB_入金予定日休日.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KYUKBN"), "")
    '                    Utl_COM.FNC_SET_NUM(TXT_信用限度額, D_TBL.Rows(0).Item("TRUST_AMOUNT"))
    '                    Utl_COM.FNC_SET_NUM(TXT_現金払限度額, D_TBL.Rows(0).Item("CASH_CELIG"))
    '                    Utl_COM.FNC_SET_NUM(TXT_手形支払比率, D_TBL.Rows(0).Item("BILLPAY_RATE"))
    '                    Utl_COM.FNC_SET_NUM(TXT_補償額, D_TBL.Rows(0).Item("HOSYO_AMOUNT"))
    '                    TXT_手形サイト日数.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILL_SITE"), "")
    '                    CMB_消費税算出区分.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_KBN"), "")
    '                    CMB_消費税端数区分.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_HASUKBN"), "")
    '                    '今回値として差分比較用に値をTagに設定
    '                    D_KEY(D_RCV_LST_IDX.TXT_請求先CD) = TXT_請求先CD.Text
    '                    '
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                Else
    '                    '請求情報初期化
    '                    DSP_請求先名.Text = ""
    '                    CMB_入金方法区分.Value = ""
    '                    CMB_振込手数料負担.Value = ""
    '                    CMB_請求締日_1.Text = ""
    '                    CMB_請求締日_2.Text = ""
    '                    CMB_請求締日_3.Text = ""
    '                    CMB_入金予定月_1.Text = ""
    '                    CMB_入金予定月_2.Text = ""
    '                    CMB_入金予定月_3.Text = ""
    '                    CMB_入金予定日_1.Text = ""
    '                    CMB_入金予定日_2.Text = ""
    '                    CMB_入金予定日_3.Text = ""
    '                    CMB_入金予定日休日.Text = ""
    '                    TXT_信用限度額.Text = ""
    '                    TXT_現金払限度額.Text = ""
    '                    TXT_手形支払比率.Text = ""
    '                    TXT_補償額.Text = ""
    '                    CMB_消費税算出区分.Text = ""
    '                    CMB_消費税端数区分.Text = ""
    '                    '今回値として差分比較用に値をTagに設定
    '                    D_KEY(D_RCV_LST_IDX.TXT_請求先CD) = TXT_請求先CD.Text
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 請求先情報取得＆設定処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_INP_CTL()
    '        Dim INP_CTL1 As Boolean = False
    '        Dim INP_CTL2 As Boolean = False
    '        Try
    '            'チェックが入っている場合は支払情報入力可
    '            If CHK_請求チェック.Checked = True Then
    '                INP_CTL1 = False
    '                INP_CTL2 = True
    '            Else
    '                INP_CTL1 = True
    '                INP_CTL2 = False
    '            End If

    '            '入力制御
    '            TXT_請求先CD.Enabled = INP_CTL1
    '            'DSP_請求先名.Enabled = INP_CTL1
    '            '
    '            CMB_入金方法区分.Enabled = INP_CTL2
    '            CMB_振込手数料負担.Enabled = INP_CTL2
    '            CMB_請求締日_1.Enabled = INP_CTL2
    '            CMB_請求締日_2.Enabled = INP_CTL2
    '            CMB_請求締日_3.Enabled = INP_CTL2
    '            CMB_入金予定月_1.Enabled = INP_CTL2
    '            CMB_入金予定月_2.Enabled = INP_CTL2
    '            CMB_入金予定月_3.Enabled = INP_CTL2
    '            CMB_入金予定日_1.Enabled = INP_CTL2
    '            CMB_入金予定日_2.Enabled = INP_CTL2
    '            CMB_入金予定日_3.Enabled = INP_CTL2
    '            CMB_入金予定日休日.Enabled = INP_CTL2
    '            TXT_現金払限度額.Enabled = INP_CTL2
    '            TXT_手形支払比率.Enabled = INP_CTL2
    '            TXT_信用限度額.Enabled = INP_CTL2
    '            TXT_補償額.Enabled = INP_CTL2
    '            TXT_手形サイト日数.Enabled = INP_CTL2
    '            CMB_消費税算出区分.Enabled = INP_CTL2
    '            CMB_消費税端数区分.Enabled = INP_CTL2
    '            '
    '            '支払先CDセット
    '            If INP_CTL1 = False Then
    '                TXT_請求先CD.Text = TXT_得意先CD.Text
    '                DSP_請求先名.Text = TXT_得意先名.Text
    '            End If
    '            Me.Refresh()
    '            '支払情報クリア
    '            If INP_CTL2 = False Then
    '                'ｷｰ情報初期化
    '                TXT_請求先CD.Text = ""
    '                DSP_請求先名.Text = ""
    '                'コンボボックス初期値設定
    '                Utl_COM.FNC_CMB_SET(Me)
    '                '表示値クリア
    '                CMB_入金方法区分.Text = ""
    '                CMB_振込手数料負担.Text = ""
    '                CMB_請求締日_1.Text = ""
    '                CMB_請求締日_2.Text = ""
    '                CMB_請求締日_3.Text = ""
    '                CMB_入金予定月_1.Text = ""
    '                CMB_入金予定月_2.Text = ""
    '                CMB_入金予定月_3.Text = ""
    '                CMB_入金予定日_1.Text = ""
    '                CMB_入金予定日_2.Text = ""
    '                CMB_入金予定日_3.Text = ""
    '                CMB_入金予定日休日.Text = ""
    '                '
    '                TXT_現金払限度額.Text = ""
    '                TXT_手形支払比率.Text = ""
    '                TXT_信用限度額.Text = ""
    '                TXT_手形サイト日数.Text = ""
    '                TXT_補償額.Text = ""
    '            End If
    '            '
    '            '差分比較用に値をD_KEYに設定
    '            D_KEY(D_RCV_LST_IDX.TXT_請求先CD) = TXT_請求先CD.Text
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 検索ボタン制御
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_BTN_CTL()
    '        Try
    '            Select Case ActiveControl.Name
    '                Case "TXT_得意先CD"
    '                    If D_MOD = "A" Then
    '                        FNC_KEY.KeySets(0).Item(3).Enabled = False
    '                    Else
    '                        FNC_KEY.KeySets(0).Item(3).Enabled = True
    '                    End If
    '                Case "TXT_郵便番号", "TXT_担当者CD", "TXT_請求先CD", "TXT_仕入先CD", _
    '                     "TXT_支店CD", "TXT_課CD", "TXT_地区区分_1", "TXT_地区区分_2"
    '                    FNC_KEY.KeySets(0).Item(3).Enabled = True
    '                Case Else
    '                    FNC_KEY.KeySets(0).Item(3).Enabled = False
    '            End Select
    '        Catch ex As Exception

    '        End Try
    '    End Sub
    '#End Region

    Private Sub Ctl_USR_IFO_Load(sender As Object, e As EventArgs) Handles Ctl_USR_IFO.Load

    End Sub

    Private Sub LBL_得意先CD_Click(sender As Object, e As EventArgs) Handles LBL_TOKUI_CD.Click

    End Sub

    Private Sub LBL_得意先名_Click(sender As Object, e As EventArgs) Handles LBL_NAME.Click

    End Sub

    Private Sub LBL_得意先カナ_Click(sender As Object, e As EventArgs) Handles LBL_NAMEKN.Click

    End Sub

    Private Sub LBL_得意先略称_Click(sender As Object, e As EventArgs) Handles LBL_NAME_R.Click

    End Sub

    Private Sub LBL_郵便番号_Click(sender As Object, e As EventArgs) Handles LBL_ZIP_CD.Click

    End Sub

    Private Sub LBL_住所1_Click(sender As Object, e As EventArgs) Handles LBL_ADRS1.Click

    End Sub

    Private Sub LBL_住所2_Click(sender As Object, e As EventArgs) Handles LBL_ADRS2.Click

    End Sub

    Private Sub LBL_TEL_Click(sender As Object, e As EventArgs) Handles LBL_TEL.Click

    End Sub

    Private Sub LBL_得意先担当者名_Click(sender As Object, e As EventArgs) Handles LBL_TOKUI_TANNAME.Click

    End Sub

    Private Sub LBL_雑得意先区分_Click(sender As Object, e As EventArgs) Handles LBL_ZATU_KBN.Click

    End Sub

    Private Sub LBL_課CD_Click(sender As Object, e As EventArgs) Handles LBL_EIGYO_BUCD.Click

    End Sub

    Private Sub LBL_地区区分1_Click(sender As Object, e As EventArgs) Handles LBL_NAME_2.Click

    End Sub

    Private Sub LBL_地区区分2_Click(sender As Object, e As EventArgs) Handles LBL_NAMEKN_2.Click

    End Sub

    Private Sub LBL_仕切書郵送区分_Click(sender As Object, e As EventArgs) Handles LBL_GENERAL_CD.Click

    End Sub

    Private Sub CHK_請求チェック_CheckedChanged(sender As Object, e As EventArgs) Handles CHK_SEIKYU_CHECK.CheckedChanged

    End Sub

    Private Sub LBL_請求先CD_Click(sender As Object, e As EventArgs) Handles LBL_SEIKYU_CD.Click

    End Sub

    Private Sub LBL_入金方法区分_Click(sender As Object, e As EventArgs) Handles LBL_NYUKIN_KBN.Click

    End Sub

    Private Sub LBL_振込手数料負担_Click(sender As Object, e As EventArgs) Handles LBL_TRANSFER_RATE.Click

    End Sub

    Private Sub LBL_請求締日_Click(sender As Object, e As EventArgs) Handles LBL_SHIME_KBN.Click

    End Sub

    Private Sub LBL_信用限度額_Click(sender As Object, e As EventArgs) Handles LBL_TRUST_AMOUNT.Click

    End Sub

    Private Sub LBL_手形サイト日数_Click(sender As Object, e As EventArgs) Handles LBL_BILLPAY_RATE.Click

    End Sub

    Private Sub LBL_備考_Click(sender As Object, e As EventArgs) Handles LBL_BIKO.Click

    End Sub

    Private Sub LBL_仕入先CD_Click(sender As Object, e As EventArgs) Handles LBL_TOKUI_KBN.Click

    End Sub

    Private Sub LBL_仕入自動発生_Click(sender As Object, e As EventArgs) Handles LBL_SOFU_CD.Click

    End Sub

    Private Sub LBL_現金払限度額_Click(sender As Object, e As EventArgs) Handles LBL_CASH_CEILIG.Click

    End Sub

    Private Sub LBL_手形支払比率_Click(sender As Object, e As EventArgs) Handles LBL_FACTORING.Click

    End Sub

    Private Sub frm_KC_M002_I01_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LibraryComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CMB_GYOTAI_CD.SelectedIndexChanged

    End Sub

    Private Sub GcLabel11_Click(sender As Object, e As EventArgs) Handles LBL_GYOTAI_CD.Click

    End Sub
End Class