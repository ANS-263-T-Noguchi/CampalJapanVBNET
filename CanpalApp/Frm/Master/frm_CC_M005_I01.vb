'****************************************************************************************************
'*
'* Summary         : 手配先マスタメンテナンス
'*
'* Create Date     : 2016/03/17
'* Author          : M.Oba
'*
'* Last Update     : 2016/03/26
'* Updater         : M.Oba
'* Updated Contents: ①銀行マスタの参照を追加
'*                 　②郵便番号の入力テキスト表記を修正
'*                 　③新規登録後に仕入先CDへのFocusを追加
'*                 　④Dock / Anchorのプロパティを修正
'*                 　⑤新規・更新登録時に銀行マスタの存在チェックを追加
'*
'* Last Update     : 2016/04/05
'* Updater         : M.Oba
'* Updated Contents: 入力必須項目を調整
'*
'* Last Update     : 2016/04/12
'* Updater         : M.Oba
'* Updated Contents: 郵便番号の参照を追加
'*                 　郵便番号の表記を修正
'*
'* Last Update     : 2016/08/22
'* Updater         : M.Togashi
'* Updated Contents: 口座番号の入力制限⇒数値７ケタに変更
'*                 　名称入力時、略称を自動入力処理追加
'*
'****************************************************************************************************
'****************************************************************************************************
''* Imports
Imports System.Windows.Forms
Imports System.Drawing
Imports Common
''****************************************************************************************************

''' <summary>
''' 手配先マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M005_I01

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_SHIIRE_CD
        TXT_BANK_CD
        TXT_CUSTMOR_CD
        TXT_ZIP_CD
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "Frm_CC_M005_I01"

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
    ''' データ保存
    ''' </summary>
    ''' <remarks></remarks>
    Private D_ACT_CTL As Object = Nothing

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '
        Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_SCR_CAL)
        Common.Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        Try
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Common.Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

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

    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Me.Refresh()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (individual)"

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    TXT_SHIIRE_CD.Leave, _
    TXT_BANK_CD.Leave, _
    TXT_ZIP_CD.Leave, _
    TXT_CUSTMOR_CD.Leave

        Try
            Select Case sender.Name
                '
                Case "TXT_SHIIRE_CD"
                    Call FNC_KEY_REF()
                    '
                Case "TXT_BANK_CD", "TXT_CUSTMOR_CD"
                    Call FNC_REF_BANK()
                    '
                Case "TXT_ZIP_CD"
                    Call FNC_REF_903()
                    '
                Case Else
                    GoTo EXIT_SUB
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

    '    Private Sub CHK_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
    '        CHK_SEIKYU_CHECK.GotFocus

    '        Try
    '            '
    '            CHK_SEIKYU_CHECK.BackColor = Common.ConstantVariable.TextBoxGotFocus
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    Private Sub CHK_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
    '        CHK_SEIKYU_CHECK.GotFocus

    '        Try
    '            CHK_SEIKYU_CHECK.BackColor = Common.ConstantVariable.ButtonLostFocus
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    Private Sub CHK_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
    '        CHK_SEIKYU_CHECK.CheckedChanged

    '        Try
    '            '入力制御
    '            Select Case CHK_SEIKYU_CHECK.Checked
    '                '
    '                Case True
    '                    Call FNC_CHK_CTL(0)
    '                    '
    '                Case Else
    '                    Call FNC_CHK_CTL(1)
    '                    '
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    Private Sub STT_MSG_PanelClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles STT_MSG.PanelClick
        Try
            If STT_MSG.Panels(0).Equals(e.StatusBarPanel) Then
                Call Common.Utl_Err.FNC_SHW_ERR(Me)
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_DSP_FND()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
            '
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
            '
            Call Common.Utl_Err.FNC_FID_INT()
            ImeMode = ImeMode.Off
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            TXT_SHIIRE_CD.Focus()
            Call Common.Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()
            Call FNC_SET_MOD("M")
            'CHK_SEIKYU_CHECK.ForeColor = Color.Red
            Ime1.SetReadingStringOutput(TXT_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>F
    Private Sub FNC_SCR_INT()
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Common.Utl_COM.FNC_TXT_CLR(Me)
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "手配先マスタ")
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            DSP_TITLE.ForeColor = Color.White
            PNL_Header.BackColor = Color.FromArgb(CType(208, Byte), CType(163, Byte), CType(106, Byte))
            '
            CMB_TAX_KBN.IsSystemLibrary = True
            CMB_PAY_KBN.IsSystemLibrary = True
            CMB_SHIME_KBN.IsSystemLibrary = True
            CMB_ACCOUNT_KBN.IsSystemLibrary = True
            CMB_TESURYO_KBN.IsSystemLibrary = True
            CMB_PAY_MMKBN.IsSystemLibrary = True
            CMB_PAY_HIKBN.IsSystemLibrary = True
            CMB_PAY_KYUKBN.IsSystemLibrary = True
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_Err.FNC_ERR_INT()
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
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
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
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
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
            '検索ボタン制御
            'If S_FLG = 1 Then
            '    FNC_BTN_CTL()
            'Else
            '    S_FLG = 1
            'End If
            TXT_SHIIRE_CD.Focus()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_Err.FNC_ERR_INT()
            Call Common.Utl_RDB.FNC_DPS_TBL(D_TBL)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_Err.FNC_ERR_INT()
            '
            '仕入先CD
            If TXT_SHIIRE_CD.Text().Trim().Equals("") Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_SHIIRE_CD, LBL_SHIIRE_CD, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
            If Not D_MOD.Equals("D") Then
                '
                '仕入先名
                If TXT_NAME.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '仕入先名カナ
                If TXT_NAMEKN.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAMEKN, LBL_NAMEKN, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                ''    
                '仕入先名略称
                If TXT_NAME_R.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME_R, LBL_NAME_R, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '郵便番号
                'If TXT_ZIP_CD.Text().Equals("___－____") Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_ZIP_CD, LBL_ZIP_CD, Common.CNS_COM.C_MSG_MST_INP)
                '    STT_MSG.Panels(1).Text = ""
                '    D_RTN = False
                'End If
                '
                '住所1
                'If TXT_ADRS1.Text().Trim().Equals("") Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_ADRS1, LBL_ADRS1, Common.CNS_COM.C_MSG_MST_INP)
                '    STT_MSG.Panels(1).Text = ""
                '    D_RTN = False
                'End If
                '
                'TEL
                'If TXT_TEL.Text().Trim().Equals("") Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_TEL, LBL_TEL, Common.CNS_COM.C_MSG_MST_INP)
                '    STT_MSG.Panels(1).Text = ""
                '    D_RTN = False
                'End If
                '
            End If
            '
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
        Dim D_ZIPCD As String = ""
        '
        Try
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = Common.CNS_COM.C_ERR_WID
                Call Common.Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
            If D_MOD.Equals("A") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("U") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("D") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End If
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            'If Not D_MOD.Equals("D") Then
            '更新
            D_SQL = "SPC_CC_M005_ACT1 " & _
                    Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_MOD & "'," & _
                    "'" & D_PRG_ID & "'," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME_R) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_ZIP_CD.Text.Equals("___-____"), Nothing, TXT_ZIP_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS1) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TEL) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_FAX) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TNTO_BUNAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TNTO_NAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_TAX_KBN.Text.Length < 2, Nothing, CMB_TAX_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_PAY_KBN.Text.Length < 2, Nothing, CMB_PAY_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BILL_SITE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_TESURYO_KBN.Text.Length < 2, Nothing, CMB_TESURYO_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_SHIME_KBN.Text.Length < 2, Nothing, CMB_SHIME_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_PAY_MMKBN.Text.Length < 2, Nothing, CMB_PAY_MMKBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_PAY_HIKBN.Text.Length < 2, Nothing, CMB_PAY_HIKBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_PAY_KYUKBN.Text.Length < 2, Nothing, CMB_PAY_KYUKBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BANK_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_CUSTMOR_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_ACCOUNT_KBN.Text.Length < 2, Nothing, CMB_ACCOUNT_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ACOUNT_NO) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ACOUNT_NAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_CASH_CEILIG) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BIKO)
            'Else
            ''削除
            'D_SQL = "SPC_CC_M902_ACT2 " & _
            '        Common.Utl_COM.FNC_UPD_USR & "," & _
            '        "'" & D_PRG_ID & "'," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_MEICD) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_KBN)
            'End If
            '
            D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            'エラーチェック
            If Common.Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                Call Common.Utl_Err.FNC_ERR_INT()
                '
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        '
                        Case 9999
                            Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '
                        Case 1
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_SHIIRE_CD, LBL_SHIIRE_CD, D_TBL.Rows(I).Item("message"))
                            TXT_SHIIRE_CD.Focus()
                            '
                        Case "2"
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_BANK_CD, LBL_BANK_CUSTMOR_CD, D_TBL.Rows(I).Item("message"))
                            TXT_BANK_CD.Focus()
                            '
                            'Case "3"
                            '    Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '    TXT_得意先CD.Focus()
                            'Case "4"
                            '    Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '    TXT_得意先CD.Focus()
                            'Case "5"
                            '    Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '    TXT_得意先CD.Focus()
                            '
                    End Select
                Next I
                '
                STT_MSG.Panels(0).Width = Common.CNS_COM.C_ERR_WID
                Call Common.Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                TXT_SHIIRE_CD.Focus()
                '
                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    D_KEY(I) = ""
                Next I
                '
            ElseIf D_MOD.Equals("U") Then

                Call FNC_SCR_INT() '20160904
                '
                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    D_KEY(I) = ""
                Next I
                '
                'Call FNC_KEY_REF() 20160904
                '
            ElseIf D_MOD.Equals("D") Then
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
                Call FNC_SCR_INT()
            End If
            '
            If D_MOD <> "A" Then
                MessageBox.Show(Common.CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
            STT_MSG.Panels(1).Text = Common.CNS_COM.C_MSG_CMD_CPT
            '
            TXT_SHIIRE_CD.SelectAll()
            '
            D_RTN = True
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
                '
                Case "TXT_SHIIRE_CD"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
                    '
                    '銀行マスタの作成後に追加
                Case "TXT_BANK_CD", "TXT_CUSTMOR_CD"
                    'D_SQL = "EXECUTE SPC_CC_M401_FND1 " & _
                    '        Common.Utl_COM.FNC_UPD_USR & ","
                    'D_FRM = New frm_CC_M005_F01(D_RCV_LST_IDX.TXT_SHIIRE_CD, D_SQL, False, Me.Name)

                    D_SQL = "EXECUTE SPC_CC_M401_FND1 " & _
                             Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M401_F01(D_RCV_LST_IDX.TXT_BANK_CD, D_SQL, False, Me.Name)
                    '
                Case Else
                    STT_MSG.Panels(1).Text = Common.CNS_COM.C_MSG_NOT_LST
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
        Dim D_FRM As frm_CC_M005_F01 = Nothing
        '
        Try
            Select Case ActiveControl.Name
                '
                Case "TXT_SHIIRE_CD"
                    D_SQL = "EXECUTE SPC_CC_M005_FND1 " & _
                            Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M005_F01(D_RCV_LST_IDX.TXT_SHIIRE_CD, D_SQL, False, Me.Name)
                    '
            End Select
            '
            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
                '
                Case D_RCV_LST_IDX.TXT_SHIIRE_CD
                    TXT_SHIIRE_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("仕入先CD"), "")
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_BANK_CD, D_RCV_LST_IDX.TXT_CUSTMOR_CD
                    TXT_BANK_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("銀行CD"), 0)
                    TXT_CUSTMOR_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("支店CD"), 0)
                    Call FNC_REF_BANK()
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
        '
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '    
            If P1.Rows.Count > 0 Then
                '
                TXT_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME"), "")
                TXT_NAMEKN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAMEKN"), "")
                TXT_NAME_R.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME_R"), "")
                TXT_ZIP_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ZIP_CD"), "")
                TXT_ADRS1.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS1"), "")
                TXT_ADRS2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS2"), "")
                TXT_TEL.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TEL"), "")
                TXT_FAX.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("FAX"), "")
                TXT_TNTO_BUNAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TNTO_BUNAME"), "")
                TXT_TNTO_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TNTO_NAME"), "")
                CMB_TAX_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TAX_KBN"), "")
                'TXT_SHIHARAI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHIHARAI_CD"), "")
                CMB_PAY_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PAY_KBN"), "")
                Common.Utl_COM.FNC_SET_NUM(TXT_BILL_SITE, Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BILL_SITE"), Nothing))
                CMB_TESURYO_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TESURYO_KBN"), "")
                CMB_SHIME_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SHIME_KBN"), "")
                CMB_PAY_MMKBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PAY_MMKBN"), "")
                CMB_PAY_HIKBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PAY_HIKBN"), "")
                CMB_PAY_KYUKBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PAY_KYUKBN"), "")
                TXT_BANK_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BANK_CD"), "")
                TXT_CUSTMOR_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("CUSTMOR_CD"), "")
                CMB_ACCOUNT_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ACCOUNT_KBN"), "")
                TXT_ACOUNT_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ACOUNT_NO"), "")
                TXT_ACOUNT_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ACOUNT_NAME"), "")
                Common.Utl_COM.FNC_SET_NUM(TXT_CASH_CEILIG, Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("CASH_CEILIG"), Nothing))
                TXT_BIKO.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BIKO"), "")
                DSP_BANK_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BANK_NAME"), "") '20160831
                DSP_CUSTMOR_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("CUSTMOR_NAME"), "") '20160831

                '
                'If CInt(Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
                '    FNC_KEY.KeySets(0).Item(1).Enabled = False
                '    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                '    MessageBox.Show("名称CD:" & TXT_MEICD.Value & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                'Else
                '
                If D_MOD.Equals("M") Then
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                End If
                '
                Call Ctl_USR_IFO.FNC_SET_IFO(D_TBL, 0)
                Call FNC_REF_BANK()
                'Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                'End If
                '
            Else
                'データなし
                If Not D_MOD.Equals("A") Then
                    'MessageBox.Show("名称CD:" & TXT_MEICD.Value & "は存在しません。", "確認", MessageBoxButtons.OK)
                    MessageBox.Show("対象となるデータは存在しません。", "確認", MessageBoxButtons.OK)
                    'TXT_MEICD.Focus()
                End If
                '
                'Call FNC_SCR_INT()
                'TXT_MEICD.Text = D_KEY(D_RCV_LST_IDX.TXT_MEICD)
            End If
            '
            D_KEY(D_RCV_LST_IDX.TXT_SHIIRE_CD) = TXT_SHIIRE_CD.Text
            TXT_SHIIRE_CD.SelectAll()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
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
            If (Not TXT_SHIIRE_CD.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_SHIIRE_CD))) _
                AndAlso (Not TXT_SHIIRE_CD.Text.Equals("")) Then
                '
                D_SQL = "EXECUTE SPC_CC_M005_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD)
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                Call FNC_SET_DAT(D_TBL, 0)
                '
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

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
    '                    Common.Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '                    "1"
    '            '
    '            D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)

    '            Call FNC_SET_DAT(D_TBL, 0)
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：銀行CD / 支店CD) ▼2016/03/26追加 銀行
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_BANK()
        Try
            If Not TXT_BANK_CD.Text.Equals("") Then
                D_SQL = "SPC_CC_M401_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(D_PRG_ID) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_BANK_CD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_CUSTMOR_CD)
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    DSP_BANK_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BANK_NAME"), "")
                    DSP_CUSTMOR_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CUSTMOR_NAME"), "")
                    '
                    'D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = TXT_郵便番号.Texts
                Else
                    'TXT_住所_1.Text = ""
                    'D_KEY(D_RCV_LST_IDX.TXT_郵便番号) = ""
                    If Not (TXT_BANK_CD.Text.Equals("")) AndAlso Not (TXT_CUSTMOR_CD.Text.Equals("")) Then
                        MessageBox.Show("その銀行データは登録されていません！", "確認", MessageBoxButtons.OK)
                    End If
                    DSP_BANK_NAME.Text = ""
                    DSP_CUSTMOR_NAME.Text = ""
                End If
                '
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try

    End Sub

    '▼2016/04/12追加　参照
    ''' <summary>
    ''' 項目参照(対象項目名：郵便番号)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_903()
        Try
            If Not TXT_ZIP_CD.Text.Equals(D_RCV_LST_IDX.TXT_ZIP_CD) Then
                D_SQL = "SPC_CC_M903_INQ1 " & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_ZIP_CD.Text)
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    TXT_ADRS1.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ADRS"), "")
                Else
                    TXT_ADRS1.Text = ""
                End If
                '
                D_KEY(D_RCV_LST_IDX.TXT_ZIP_CD) = TXT_ZIP_CD.Text
                '
            End If
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try

    End Sub
    '▲

#End Region

#Region "名称変更処理"
    ''' <summary>
    ''' 名称変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TXT_NAME_TextChanged(sender As Object, e As EventArgs) Handles TXT_NAME.TextChanged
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