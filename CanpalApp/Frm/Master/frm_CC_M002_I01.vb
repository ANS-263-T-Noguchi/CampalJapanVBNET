'****************************************************************************************************
'*
'* Summary         : 得意先マスタメンテナンス
'*
'* Create Date     : 2016/03/14
'* Author          : M.Oba
'*
'* Last Update     : 2016/3/22
'* Updater         : M.Oba
'* Updated Contents: ①テキストのプロパティを修正(Dock、Ancor、AcceptCrLF、AcceptTabChar)
'*                 　②比率の入力テキストをマスクテキストに変更(テキスト入力時に「％」を表示するため)
'*                 　③ストアド実行時、CMBのValueの代わりにTextを取得するように修正(キー参照時に、CMBの値を保持するため)
'*                 　④送付先CDの参照を追加
'*
'* Last Update     : 2016/4/12
'* Updater         : M.Oba
'* Updated Contents: 郵便番号のフォーマットを修正
'*                 　住所と送付先CDの必須入力を任意入力に変更
'*                 　送付先CDの表記を修正
'*                 　郵便番号の参照を追加
'*
'* Last Update     : 2016/06/18
'* Updater         : M.Togashi
'* Updated Contents: 請求書入金口座の追加・更新・参照に対応
'*
'* Last Update     : 2016/08/23
'* Updater         : M.Togashi
'* Updated Contents: 請求先不具合の対応
'*                 　名称入力時、略称自動入力処理追加
'*
'* Last Update     : 2016/10/25
'* Updater         : ANS235
'* Updated Contents: 請求先宛名項目追加対応
'*
'* Last Update     : 2017/2/3
'* Updater         : ANS263
'* Updated Contents: 郵便番号から移動するときに住所を上書きしていた。
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports System.Windows.Forms
Imports System.Drawing
Imports Common
'****************************************************************************************************

''' <summary>
''' 得意先マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M002_I01

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_TOKUI_CD
        TXT_TOKUI_CD_2
        TXT_TANCD
        TXT_SOFU_CD
        TXT_SOFU_CD_2
        TXT_SEIKYU_CD
        TXT_SEIKYU_CD_2
        TXT_ZIP_CD
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M002_I01"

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
    Private D_PRG_VER As String = "Ver.2017.02.03"

    ''' <summary>
    ''' データ保存
    ''' </summary>
    ''' <remarks></remarks>
    Private D_ACT_CTL As Object = Nothing

    '    ''' <summary>
    '    ''' 得意先と請求先重複チェックフラグ
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_INP_FLG As Boolean = True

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
    TXT_TOKUI_CD.Leave, _
    TXT_TOKUI_CD_2.Leave, _
    TXT_SEIKYU_CD.Leave, _
    TXT_SEIKYU_CD_2.Leave, _
    TXT_TANCD.Leave, _
    TXT_ZIP_CD.Leave, _
    TXT_SOFU_CD.Leave, _
    TXT_SOFU_CD_2.Leave

        Try
            Select Case sender.Name
                '
                Case "TXT_TOKUI_CD_2", "TXT_TOKUI_CD"
                    Call FNC_TXT_CTL()
                    Call FNC_KEY_REF()
                    '
                Case "TXT_TANCD"
                    Call FNC_REF_TAN()
                    '
                Case "TXT_SOFU_CD", "TXT_SOFU_CD_2"
                    Call FNC_REF_SOF()
                    '
                Case "TXT_SEIKYU_CD_2", "TXT_SEIKYU_CD"
                    Call FNC_REF_SEI()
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

    Private Sub CHK_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
        CHK_SEIKYU_CHECK.GotFocus

        Try
            '
            CHK_SEIKYU_CHECK.BackColor = Common.ConstantVariable.TextBoxGotFocus
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

    Private Sub CHK_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
        CHK_SEIKYU_CHECK.GotFocus

        Try
            CHK_SEIKYU_CHECK.BackColor = Common.ConstantVariable.ButtonLostFocus
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

    Private Sub CHK_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _
        CHK_SEIKYU_CHECK.CheckedChanged

        Try
            '入力制御
            Select Case CHK_SEIKYU_CHECK.Checked
                '
                Case True
                    Call FNC_CHK_CTL(0)
                    '
                    '
                Case Else
                    Call FNC_CHK_CTL(1)
                    '
            End Select

            '▼2016/08/23追加
            '
            'If Not IsNothing(D_KEY) Then
            '    '請求書情報表示
            '    'キークリア
            '    D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD) = ""
            '    D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD_2) = ""
            '    '
            '    Call FNC_REF_SEI()
            'End If
            '▲2016/08/23追加
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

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
            'P_Changed = False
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
            TXT_TOKUI_CD.Focus()
            Call Common.Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_CHK_CTL(1)

            'Call SUB_INT_CMB()

            Call FNC_SCR_INT()
            Call FNC_SET_MOD("M")
            CHK_SEIKYU_CHECK.ForeColor = Color.Red
            Ime1.SetReadingStringOutput(TXT_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            Ime1.SetReadingStringOutput(TXT_NAME_2, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_NAMEKN_2, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' コンボボックス設定
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_INT_CMB()
    '        Try
    '            'Call Utl_COM.FNC_CMB_SET(Me)
    '            Me.CMB_ZATU_KBN.IsSystemLibrary = True
    '            'Me.CMB_SET_KBN.IsSystemLibrary = True
    '            'Me.CMB_STOCK_KBN.IsSystemLibrary = True
    '            'Me.CMB_COST_KBN.IsSystemLibrary = True
    '            'Me.CMB_SEIHIN_KBN.IsSystemLibrary = True

    '            Me.CMB_TAX_KBN.IsSystemLibrary = True
    '            'Me.CMB_TAX_RATE1.IsSystemLibrary = True
    '            'Me.CMB_TAX_RATE2.IsSystemLibrary = True
    '            ''
    '            'CMB_HIN_KBN.SQL = "SPC_CC_M110_LST1"
    '            '
    '            cmb()
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            '
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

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
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "得意先マスタ")
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            DSP_TITLE.ForeColor = Color.White
            PNL_Header.BackColor = Color.FromArgb(CType(208, Byte), CType(163, Byte), CType(106, Byte))
            ''
            'CMB_EIGYO_BUCD.Enabled = True
            'CMB_ZATU_KBN.Enabled = True
            'CMB_TOKUI_KBN.Enabled = True
            'CMB_GYOSYU_CD.Enabled = True
            'CMB_GYOTAI_CD.Enabled = True
            'CMB_GENERAL_CD.Enabled = True
            'CMB_TAX_KBN.Enabled = True
            'CMB_SEIKYU_KBN.Enabled = True
            'CMB_SHIME_KBN.Enabled = True
            'CMB_SENPO_SHIME_KBN.Enabled = True
            'CMB_NYUKIN_KBN.Enabled = True
            'CMB_FACTORING.Enabled = True
            'CMB_NYUKIN_KYUKBN.Enabled = True
            'CMB_TESURYO_KBN.Enabled = True
            'CMB_NYUKIN_MKBN1.Enabled = True
            'CMB_NYUKIN_DKBN1.Enabled = True
            'CMB_NYUKIN_MKBN2.Enabled = True
            'CMB_NYUKIN_DKBN2.Enabled = True
            'CMB_NYUKIN_BANK.Enabled = True
            '          '
            CMB_EIGYO_BUCD.IsSystemLibrary = True
            CMB_ZATU_KBN.IsSystemLibrary = True
            CMB_TOKUI_KBN.IsSystemLibrary = True
            CMB_GYOSYU_CD.IsSystemLibrary = True
            CMB_GYOTAI_CD.IsSystemLibrary = True
            CMB_GENERAL_CD.IsSystemLibrary = True
            CMB_TAX_KBN.IsSystemLibrary = True
            CMB_SEIKYU_KBN.IsSystemLibrary = True
            CMB_SHIME_KBN.IsSystemLibrary = True
            CMB_SENPO_SHIME_KBN.IsSystemLibrary = True
            CMB_NYUKIN_KBN.IsSystemLibrary = True
            CMB_FACTORING.IsSystemLibrary = True
            CMB_NYUKIN_KYUKBN.IsSystemLibrary = True
            CMB_TESURYO_KBN.IsSystemLibrary = True
            CMB_NYUKIN_MKBN1.IsSystemLibrary = True
            CMB_NYUKIN_DKBN1.IsSystemLibrary = True
            CMB_NYUKIN_MKBN2.IsSystemLibrary = True
            CMB_NYUKIN_DKBN2.IsSystemLibrary = True
            CMB_NYUKIN_BANK.IsSystemLibrary = True

            'CMB_EIGYO_BUCD.Enabled = False
            'CMB_ZATU_KBN.Enabled = False
            'CMB_TOKUI_KBN.Enabled = False
            'CMB_GYOSYU_CD.Enabled = False
            'CMB_GYOTAI_CD.Enabled = False
            'CMB_GENERAL_CD.Enabled = False
            'CMB_TAX_KBN.Enabled = False
            'CMB_SEIKYU_KBN.Enabled = False
            'CMB_SHIME_KBN.Enabled = False
            'CMB_SENPO_SHIME_KBN.Enabled = False
            'CMB_NYUKIN_KBN.Enabled = False
            'CMB_FACTORING.Enabled = False
            'CMB_NYUKIN_KYUKBN.Enabled = False
            'CMB_TESURYO_KBN.Enabled = False
            'CMB_NYUKIN_MKBN1.Enabled = False
            'CMB_NYUKIN_DKBN1.Enabled = False
            'CMB_NYUKIN_MKBN2.Enabled = False
            'CMB_NYUKIN_DKBN2.Enabled = False
            'CMB_NYUKIN_BANK.Enabled = False
            '
            '手形サイト
            CMB_BILL_SITE.Items.Clear()
            CMB_BILL_SITE.Items.Add("1: 60日")
            CMB_BILL_SITE.Items.Add("2: 90日")
            CMB_BILL_SITE.Items.Add("3: 120日")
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
            TXT_TOKUI_CD.Focus()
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
            '得意先CD
            If TXT_TOKUI_CD.Text().Trim().Equals("") Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
            If Not D_MOD.Equals("D") Then
                '
                '得意先名
                If TXT_NAME.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '得意先名
                If TXT_NAMEKN.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAMEKN, LBL_NAMEKN, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '    
                '得意先名略称
                If TXT_NAME_R.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME_R, LBL_NAME_R, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '郵便番号
                If TXT_ZIP_CD.Text().Trim().ToString.Length <= 1 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME_R, LBL_NAME_R, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '住所1    ▼2016/04/12削除　入力チェック
                'If TXT_ADRS1.Text().Trim().Equals("") Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_ADRS1, LBL_ADRS1, Common.CNS_COM.C_MSG_MST_INP)
                '    STT_MSG.Panels(1).Text = ""
                '    D_RTN = False
                'End If
                '
                '標準送付先CD
                'If TXT_SOFU_CD.Text().Trim().Equals("") Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_SOFU_CD, LBL_SOFU_CD, Common.CNS_COM.C_MSG_MST_INP)
                '    STT_MSG.Panels(1).Text = ""
                '    D_RTN = False
                'End If
                '
                '得意先CD = 請求先CDの場合
                If CHK_SEIKYU_CHECK.Checked Then
                    '
                    '請求先CD
                    'If TXT_SEIKYU_CD.Text().Trim().Equals("") Then
                    '    Call Common.Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_CD, LBL_SEIKYU_CD, Common.CNS_COM.C_MSG_MST_INP)
                    '    STT_MSG.Panels(1).Text = ""
                    '    D_RTN = False
                    'End If
                    '▲
                End If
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
            '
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
            '
            '▼2016/03/18修正　ComboBoxバリュー
            D_SQL = "SPC_CC_M002_ACT1 " & _
                    Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_MOD & "'," & _
                    "'" & D_PRG_ID & "'," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_TOKUI_CD_2.Equals(""), 0, TXT_TOKUI_CD_2)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME_R) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME_2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN_2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_ZIP_CD.Text.Equals("___-____"), Nothing, TXT_ZIP_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS1) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TEL) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_FAX) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_TANNAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EIGYO_BUCD.Text.Length < 3, Nothing, CMB_EIGYO_BUCD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_TANCD.Text.Equals(""), 0, TXT_TANCD)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SOFU_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_SOFU_CD_2.Text.Equals(""), 0, TXT_SOFU_CD_2)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_ZATU_KBN.Text.Length < 3, Nothing, CMB_ZATU_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_TOKUI_KBN.Text.Length < 3, Nothing, CMB_TOKUI_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_GYOSYU_CD.Text.Length < 3, Nothing, CMB_GYOSYU_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_GYOTAI_CD.Text.Length < 3, Nothing, CMB_GYOTAI_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_SEIKYU_CD_2.Text.Equals(""), 0, TXT_SEIKYU_CD_2)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_ATENA) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_GENERAL_CD.Text.Length < 3, Nothing, CMB_GENERAL_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_TAX_KBN.Text.Length < 3, Nothing, CMB_TAX_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_SEIKYU_KBN.Text.Length < 3, Nothing, CMB_SEIKYU_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_SHIME_KBN.Text.Length < 3, Nothing, CMB_SHIME_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_SENPO_SHIME_KBN.Text.Length < 3, Nothing, CMB_SENPO_SHIME_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_KBN.Text.Length < 3, Nothing, CMB_NYUKIN_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_FACTORING.Text.Length < 3, Nothing, CMB_FACTORING.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_CASH_CEILIG) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_KYUKBN.Text.Length < 3, Nothing, CMB_NYUKIN_KYUKBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_TESURYO_KBN.Text.Length < 3, Nothing, CMB_TESURYO_KBN.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TRANSFER_RATE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_MKBN1.Text.Length < 3, Nothing, CMB_NYUKIN_MKBN1.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_DKBN1.Text.Length < 3, Nothing, CMB_NYUKIN_DKBN1.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BILLPAY_RATE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_MKBN2.Text.Length < 3, Nothing, CMB_NYUKIN_MKBN2.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_DKBN2.Text.Length < 3, Nothing, CMB_NYUKIN_DKBN2.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_BILL_SITE.Text = "", Nothing, CMB_BILL_SITE.Value)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TRUST_AMOUNT) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_NYUKIN_BANK.Text = "", Nothing, CMB_NYUKIN_BANK.Value)) & "," & _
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
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, D_TBL.Rows(I).Item("message"))
                            TXT_TOKUI_CD.SelectAll()
                            '
                        Case "2"
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_CD, LBL_SEIKYU_CD, D_TBL.Rows(I).Item("message"))
                            TXT_SEIKYU_CD.SelectAll()
                            '
                        Case "3"
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_SOFU_CD, LBL_SOFU_CD, D_TBL.Rows(I).Item("message"))
                            TXT_SOFU_CD.SelectAll()
                            '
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
            TXT_TOKUI_CD.Focus()
            TXT_TOKUI_CD.SelectAll()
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
                Case "TXT_TOKUI_CD", "TXT_TOKUI_CD_2"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
                    '
                Case "TXT_TANCD"
                    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_TANCD, D_SQL, False, Me.Name)
                    '    
                Case "TXT_SOFU_CD", "TXT_SOFU_CD_2"
                    D_SQL = "EXECUTE SPC_CC_M004_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M004_F01(D_RCV_LST_IDX.TXT_SOFU_CD, D_SQL, False, Me.Name)
                    '
                Case "TXT_SEIKYU_CD", "TXT_SEIKYU_CD_2"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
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
        Dim D_FRM As frm_CC_M002_F01 = Nothing
        '
        Try
            Select Case ActiveControl.Name
                '
                Case "TXT_TOKUI_CD", "TXT_TOKUI_CD_2"
                    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & _
                            Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_TOKUI_CD, D_SQL, False, Me.Name)
                    '
                Case "TXT_SEIKYU_CD", "TXT_SEIKYU_CD_2"
                    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & _
                            Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_SEIKYU_CD, D_SQL, False, Me.Name)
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
                Case D_RCV_LST_IDX.TXT_TOKUI_CD
                    TXT_TOKUI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先CD"), "")
                    TXT_TOKUI_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先支店CD"), "")
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_SEIKYU_CD
                    TXT_SEIKYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先CD"), "")
                    TXT_SEIKYU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先支店CD"), "")
                    Call FNC_REF_SEI()
                    '
                Case D_RCV_LST_IDX.TXT_TANCD
                    TXT_TANCD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), 0)
                    DSP_SHAINNA.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("社員名"), "")
                    '
                Case D_RCV_LST_IDX.TXT_SOFU_CD
                    TXT_SOFU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先CD"), 0)
                    TXT_SOFU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先支店CD"), 0)
                    'DSP_SHAINNA.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先名"), "")
                    Call FNC_REF_SOF()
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
                '得意先情報
                TXT_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME"), "")
                TXT_NAMEKN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAMEKN"), "")
                TXT_NAME_R.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME_R"), "")
                TXT_NAME_2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME_2"), "")
                TXT_NAMEKN_2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAMEKN_2"), "")
                TXT_ZIP_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ZIP_CD"), "")
                TXT_ADRS1.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS1"), "")
                TXT_ADRS2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS2"), "")
                TXT_TEL.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TEL"), "")
                TXT_FAX.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("FAX"), "")
                TXT_TOKUI_TANNAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TOKUI_TANNAME"), "")
                CMB_EIGYO_BUCD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EIGYO_BUCD"), "")
                TXT_TANCD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TANCD"), "")
                TXT_SOFU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SOFU_CD"), "")
                TXT_SOFU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SOFU_CD_2"), "")
                CMB_ZATU_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ZATU_KBN"), "")
                CMB_TOKUI_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TOKUI_KBN"), "")
                CMB_GYOSYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("GYOSYU_CD"), "")
                CMB_GYOTAI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("GYOTAI_CD"), "")
                TXT_BIKO.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BIKO"), "")
                TXT_SEIKYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYU_CD"), "")
                TXT_SEIKYU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYU_CD_2"), "")
                TXT_SEIKYU_ATENA.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SEIKYU_ATENA"), "")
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
                Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                Call FNC_REF_TAN()
                Call FNC_REF_SEI()
                Call FNC_REF_SOF()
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
            D_KEY(D_RCV_LST_IDX.TXT_TOKUI_CD) = TXT_TOKUI_CD.Text
            D_KEY(D_RCV_LST_IDX.TXT_TOKUI_CD_2) = TXT_TOKUI_CD_2.Text
            TXT_TOKUI_CD.SelectAll()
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
            If (Not TXT_TOKUI_CD.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_TOKUI_CD)) OrElse (Not TXT_TOKUI_CD_2.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_TOKUI_CD_2)))) _
                AndAlso (Not TXT_TOKUI_CD.Text.Equals("")) Then
                D_SQL = "EXECUTE SPC_CC_M002_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(0)                          '0:得意先M、1:請求先M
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
    ''' 項目参照(Leaveイベント：請求先CD)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_SEI()
        Try
            If (Not TXT_SEIKYU_CD.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD)) OrElse (Not TXT_SEIKYU_CD_2.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD_2)))) _
                AndAlso (Not TXT_SEIKYU_CD.Text.Equals("")) Then
                '
                D_SQL = "EXECUTE SPC_CC_M002_INQ1 " & _
                        Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & "," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," & _
                        Common.Utl_RDB.FNC_SQL_VAL(1)                           '0:得意先M、1:請求先M
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    'DSP_SEIKYU_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    'CMB_GENERAL_CD.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENERAL_CD"), "")
                    'CMB_TAX_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_KBN"), "")
                    'CMB_SEIKYU_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYU_KBN"), "")
                    'CMB_SHIME_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN"), "")
                    'CMB_SENPO_SHIME_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SENPO_SHIME_KBN"), "")
                    'CMB_NYUKIN_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KBN"), "")
                    'CMB_FACTORING.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("FACTORING"), "")
                    'Common.Utl_COM.FNC_SET_NUM(TXT_CASH_CEILIG, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CASH_CEILIG"), 0))
                    'CMB_NYUKIN_KYUKBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KYUKBN"), "")
                    'CMB_TESURYO_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TESURYO_KBN"), "")
                    'Common.Utl_COM.FNC_SET_NUM(TXT_TRANSFER_RATE, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TRANSFER_RATE"), 0))
                    'CMB_NYUKIN_MKBN1.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN1"), "")
                    'CMB_NYUKIN_DKBN1.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN1"), "")
                    'Common.Utl_COM.FNC_SET_NUM(TXT_BILLPAY_RATE, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILLPAY_RATE"), 0))
                    'CMB_NYUKIN_MKBN2.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN2"), "")
                    'CMB_NYUKIN_DKBN2.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN2"), "")
                    'CMB_BILL_SITE.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILL_SITE"), "")
                    'Common.Utl_COM.FNC_SET_NUM(TXT_TRUST_AMOUNT, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TRUST_AMOUNT"), 0))
                    'CMB_NYUKIN_BANK._SetData(Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_BANK"), Nothing))
                    '
                    If TXT_SEIKYU_CD_2.Text = "0" Then
                        TXT_SEIKYU_CD_2.Text = ""
                    End If
                    '
                    '▼2016/08/12追加
                    '整形
                    If TXT_SEIKYU_CD.Text = "0" Then
                        TXT_SEIKYU_CD.Text = ""
                    End If
                    '
                    If TXT_SEIKYU_CD_2.Text = "0" Then
                        TXT_SEIKYU_CD_2.Text = ""
                    End If
                    '▲2016/08/12追加

                    '請求先情報のEnableを更新
                    '▼2016/08/12 修正：チェックボックス不具合について
                    'If (TXT_SEIKYU_CD.Text = TXT_TOKUI_CD.Text) AndAlso (TXT_SEIKYU_CD_2.Text = TXT_TOKUI_CD_2.Text) Then
                    If (TXT_SEIKYU_CD.Text = TXT_TOKUI_CD.Text) AndAlso _
                       (Val(TXT_SEIKYU_CD_2.Text) = Val(TXT_TOKUI_CD_2.Text)) Then
                        '▲2016/08/12 修正：チェックボックス不具合について
                        '
                        Call FNC_CHK_CTL(0)

                    Else
                        Call FNC_CHK_CTL(1)
                    End If
                    '20180403
                    DSP_SEIKYU_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    CMB_GENERAL_CD.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENERAL_CD"), "")
                    CMB_TAX_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TAX_KBN"), "")
                    CMB_SEIKYU_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SEIKYU_KBN"), "")
                    CMB_SHIME_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHIME_KBN"), "")
                    CMB_SENPO_SHIME_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SENPO_SHIME_KBN"), "")
                    CMB_NYUKIN_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KBN"), "")
                    CMB_FACTORING.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("FACTORING"), "")
                    Common.Utl_COM.FNC_SET_NUM(TXT_CASH_CEILIG, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CASH_CEILIG"), 0))
                    CMB_NYUKIN_KYUKBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_KYUKBN"), "")
                    CMB_TESURYO_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TESURYO_KBN"), "")
                    Common.Utl_COM.FNC_SET_NUM(TXT_TRANSFER_RATE, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TRANSFER_RATE"), 0))
                    CMB_NYUKIN_MKBN1.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN1"), "")
                    CMB_NYUKIN_DKBN1.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN1"), "")
                    Common.Utl_COM.FNC_SET_NUM(TXT_BILLPAY_RATE, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILLPAY_RATE"), 0))
                    CMB_NYUKIN_MKBN2.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_MKBN2"), "")
                    CMB_NYUKIN_DKBN2.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_DKBN2"), "")
                    CMB_BILL_SITE.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BILL_SITE"), "")
                    Common.Utl_COM.FNC_SET_NUM(TXT_TRUST_AMOUNT, Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TRUST_AMOUNT"), 0))
                    CMB_NYUKIN_BANK._SetData(Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NYUKIN_BANK"), Nothing))
                    '
                    Call Ctl_USR_IFO.FNC_SET_IFO(D_TBL, 0)
                    '
                Else '該当データなし
                    MsgBox("その請求先CDは登録されていません！", vbExclamation, "確　認")
                    'TXT_SEIKYU_CD.Text = ""
                    'TXT_SEIKYU_CD_2.Text = ""
                    DSP_SEIKYU_NAME.Text = ""
                    '
                    '2016/08/23 初期化追加
                    CMB_GENERAL_CD.SelectedIndex = -1
                    CMB_TAX_KBN.SelectedIndex = -1
                    CMB_SEIKYU_KBN.SelectedIndex = -1
                    CMB_SHIME_KBN.SelectedIndex = -1
                    CMB_SENPO_SHIME_KBN.SelectedIndex = -1
                    CMB_NYUKIN_KBN.SelectedIndex = -1
                    CMB_FACTORING.SelectedIndex = -1
                    TXT_CASH_CEILIG.Value = Nothing
                    CMB_NYUKIN_KYUKBN.SelectedIndex = -1
                    CMB_TESURYO_KBN.SelectedIndex = -1
                    TXT_TRANSFER_RATE.Value = Nothing
                    CMB_NYUKIN_MKBN1.SelectedIndex = -1
                    CMB_NYUKIN_DKBN1.SelectedIndex = -1
                    TXT_BILLPAY_RATE.Value = Nothing
                    CMB_NYUKIN_MKBN2.SelectedIndex = -1
                    CMB_NYUKIN_DKBN2.SelectedIndex = -1
                    CMB_BILL_SITE.SelectedIndex = -1
                    TXT_TRUST_AMOUNT.Value = Nothing
                    CHK_SEIKYU_CHECK.Checked = False
                    DSP_SEIKYU_NAME.Text = ""
                    '
                    TXT_SEIKYU_CD.Focus()
                    TXT_SEIKYU_CD.SelectAll()
                    '
                End If
                '
                '▼2016/08/12場所移動
                'D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD) = TXT_SEIKYU_CD.Text
                'D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD_2) = TXT_SEIKYU_CD_2.Text
                '▲2016/08/12場所移動
                '
            End If
            '
            If TXT_SEIKYU_CD.Text = "0" Then
                TXT_SEIKYU_CD.Text = ""
            End If
            '
            If TXT_SEIKYU_CD_2.Text = "0" Then
                TXT_SEIKYU_CD_2.Text = ""
            End If
            '
            '▼2016/08/12場所移動
            D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD) = TXT_SEIKYU_CD.Text
            D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD_2) = TXT_SEIKYU_CD_2.Text
            '▲2016/08/12場所移動
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' 項目参照(Leaveイベント：標準出荷先CD)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_SOF()
        Try
            If (Not TXT_SOFU_CD.Text.Equals("")) Then
                '
                D_SQL = "EXECUTE SPC_CC_M004_INQ1 " & _
                        Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_SOFU_CD) & "," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_SOFU_CD_2)
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    DSP_SOFU_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    '
                Else '該当データなし
                    '▼2016/04/12削除　存在チェック
                    'MsgBox("その送付先CDは登録されていません！", vbExclamation, "確　認")
                    '▲
                    'TXT_SOFU_CD.Text = ""
                    'TXT_SOFU_CD_2.Text = ""
                    DSP_SOFU_NAME.Text = ""
                    TXT_SOFU_CD.SelectAll()
                    '
                End If
                '
                'D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD) = TXT_SEIKYU_CD.Text
                'D_KEY(D_RCV_LST_IDX.TXT_SEIKYU_CD_2) = TXT_SEIKYU_CD_2.Text
                '
            End If
            '
            If TXT_SOFU_CD_2.Text = "0" Then
                TXT_SOFU_CD_2.Text = ""
            End If
            '▼2016/04/12追加　表記
            If TXT_SOFU_CD.Text = "0" Then
                TXT_SOFU_CD.Text = ""
            End If
            '▲
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
                If Not TXT_ADRS1.Text.Trim.Equals("") Or Not TXT_ADRS2.Text.Trim.Equals("") Then
                    Exit Sub
                End If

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

    ''' <summary>
    ''' 項目参照(Leaveイベント：キャンパル担当CD)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_TAN()
        Try
            If Not TXT_TANCD.Text.Equals("") Then
                '
                '空入力チェック
                If TXT_TANCD.Text = 0 Then
                    TXT_TANCD.Value = Nothing
                    DSP_SHAINNA.Text = ""
                    Exit Sub
                End If
                '
                D_SQL = "EXECUTE SPC_SYS_M202_INQ1 " & _
                        Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                        Common.Utl_RDB.FNC_SQL_VAL(TXT_TANCD)
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    DSP_SHAINNA.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHAINNA"), Nothing)
                    '
                Else '該当データなし
                    MsgBox("そのキャンパル担当CDは登録されていません！", vbExclamation, "確　認")
                    TXT_TANCD.Text = ""
                    DSP_SHAINNA.Text = ""
                    TXT_TANCD.Focus()
                    TXT_TANCD.SelectAll()
                    '
                End If
                '
            Else
                TXT_TANCD.Text = ""
                DSP_SHAINNA.Text = ""
            End If
            '
            If TXT_TANCD.Text = "0" Then
                TXT_TANCD.Value = Nothing
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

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
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
    '                        Common.Utl_RDB.FNC_SQL_VAL(TXT_請求先CD)
    '                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)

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
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    ''' <summary>
    ''' TXT制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_TXT_CTL()
        Try
            If CHK_SEIKYU_CHECK.Checked Then
                TXT_SEIKYU_CD.Text = TXT_TOKUI_CD.Text
                TXT_SEIKYU_CD_2.Text = TXT_TOKUI_CD_2.Text
            End If
            '
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' CMB制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CHK_CTL(P1 As Integer) 'P1 = 0:得意先 = 請求先 / 1:得意先 <> 請求先
        Try
            Select Case P1
                '
                Case 0
                    'Enable
                    TXT_SEIKYU_CD.Enabled = False
                    TXT_SEIKYU_CD_2.Enabled = False
                    CMB_GENERAL_CD.Enabled = True
                    CMB_TAX_KBN.Enabled = True
                    CMB_TAX_KBN.SelectedIndex = CMB_TAX_KBN.InitialIndex    '2017/06/30
                    CMB_SEIKYU_KBN.Enabled = True
                    CMB_SHIME_KBN.Enabled = True
                    CMB_SENPO_SHIME_KBN.Enabled = True
                    CMB_NYUKIN_KBN.Enabled = True
                    CMB_FACTORING.Enabled = True
                    TXT_CASH_CEILIG.Enabled = True
                    CMB_NYUKIN_KYUKBN.Enabled = True
                    CMB_TESURYO_KBN.Enabled = True
                    TXT_TRANSFER_RATE.Enabled = True
                    CMB_NYUKIN_MKBN1.Enabled = True
                    CMB_NYUKIN_DKBN1.Enabled = True
                    TXT_BILLPAY_RATE.Enabled = True
                    CMB_NYUKIN_MKBN2.Enabled = True
                    CMB_NYUKIN_DKBN2.Enabled = True
                    CMB_BILL_SITE.Enabled = True
                    TXT_TRUST_AMOUNT.Enabled = True
                    CMB_NYUKIN_BANK.Enabled = True
                    '
                    '20170630
                    'CMB_EIGYO_BUCD.IsSystemLibrary = True
                    'CMB_ZATU_KBN.IsSystemLibrary = True
                    'CMB_TOKUI_KBN.IsSystemLibrary = True
                    'CMB_GYOSYU_CD.IsSystemLibrary = True
                    'CMB_GYOTAI_CD.IsSystemLibrary = True
                    'CMB_GENERAL_CD.IsSystemLibrary = True
                    'CMB_TAX_KBN.IsSystemLibrary = True
                    'CMB_SEIKYU_KBN.IsSystemLibrary = True
                    'CMB_SHIME_KBN.IsSystemLibrary = True
                    'CMB_SENPO_SHIME_KBN.IsSystemLibrary = True
                    'CMB_NYUKIN_KBN.IsSystemLibrary = True
                    'CMB_FACTORING.IsSystemLibrary = True
                    'CMB_NYUKIN_KYUKBN.IsSystemLibrary = True
                    'CMB_TESURYO_KBN.IsSystemLibrary = True
                    'CMB_NYUKIN_MKBN1.IsSystemLibrary = True
                    'CMB_NYUKIN_DKBN1.IsSystemLibrary = True
                    'CMB_NYUKIN_MKBN2.IsSystemLibrary = True
                    'CMB_NYUKIN_DKBN2.IsSystemLibrary = True
                    'CMB_NYUKIN_BANK.IsSystemLibrary = True

                    'value
                    TXT_SEIKYU_CD.Text = TXT_TOKUI_CD.Text
                    TXT_SEIKYU_CD_2.Text = TXT_TOKUI_CD_2.Text
                    CHK_SEIKYU_CHECK.Checked = True
                    '
                Case 1
                    '
                    'Enable
                    TXT_SEIKYU_CD.Enabled = True
                    TXT_SEIKYU_CD_2.Enabled = True
                    CMB_GENERAL_CD.Enabled = False
                    CMB_TAX_KBN.Enabled = False
                    CMB_TAX_KBN.SelectedIndex = -1
                    CMB_SEIKYU_KBN.Enabled = False
                    CMB_SHIME_KBN.Enabled = False
                    CMB_SENPO_SHIME_KBN.Enabled = False
                    CMB_NYUKIN_KBN.Enabled = False
                    CMB_FACTORING.Enabled = False
                    TXT_CASH_CEILIG.Enabled = False
                    CMB_NYUKIN_KYUKBN.Enabled = False
                    CMB_TESURYO_KBN.Enabled = False
                    TXT_TRANSFER_RATE.Enabled = False
                    CMB_NYUKIN_MKBN1.Enabled = False
                    CMB_NYUKIN_DKBN1.Enabled = False
                    TXT_BILLPAY_RATE.Enabled = False
                    CMB_NYUKIN_MKBN2.Enabled = False
                    CMB_NYUKIN_DKBN2.Enabled = False
                    CMB_BILL_SITE.Enabled = False
                    TXT_TRUST_AMOUNT.Enabled = False
                    CMB_NYUKIN_BANK.Enabled = False
                    '

                    '20170630

                    '▼2016/08/23 コメントアウト

                    ''value
                    'CMB_GENERAL_CD.SelectedIndex = -1
                    'CMB_TAX_KBN.SelectedIndex = -1
                    'CMB_SEIKYU_KBN.SelectedIndex = -1
                    'CMB_SHIME_KBN.SelectedIndex = -1
                    'CMB_SENPO_SHIME_KBN.SelectedIndex = -1
                    'CMB_NYUKIN_KBN.SelectedIndex = -1
                    'CMB_FACTORING.SelectedIndex = -1
                    'TXT_CASH_CEILIG.Value = Nothing
                    'CMB_NYUKIN_KYUKBN.SelectedIndex = -1
                    'CMB_TESURYO_KBN.SelectedIndex = -1
                    'TXT_TRANSFER_RATE.Value = Nothing
                    'CMB_NYUKIN_MKBN1.SelectedIndex = -1
                    'CMB_NYUKIN_DKBN1.SelectedIndex = -1
                    'TXT_BILLPAY_RATE.Value = Nothing
                    'CMB_NYUKIN_MKBN2.SelectedIndex = -1
                    'CMB_NYUKIN_DKBN2.SelectedIndex = -1
                    'CMB_BILL_SITE.SelectedIndex = -1
                    'TXT_TRUST_AMOUNT.Value = Nothing
                    'CHK_SEIKYU_CHECK.Checked = False
                    'DSP_SEIKYU_NAME.Text = ""

                    '▲2016/08/23 コメントアウト
                    '
                Case Else
                    '
            End Select
            '
            '▼2016/08/23 コメントアウト
            ''請求先名を表示
            'D_SQL = "EXECUTE SPC_CC_M002_INQ1 " & _
            '        Common.Utl_COM.FNC_UPD_USR & "," & _
            '        "'" & D_PRG_ID & "'," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(1)                           '0:得意先M、1:請求先M
            'D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            ''
            'If D_TBL.Rows.Count > 0 Then
            '    DSP_SEIKYU_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
            'Else
            '    DSP_SEIKYU_NAME.Text = ""
            'End If
            '▲2016/08/23 コメントアウト
            '
        Catch ex As Exception
            '
        End Try
    End Sub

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