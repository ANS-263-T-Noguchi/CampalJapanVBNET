'****************************************************************************************************
'*
'* Summary         : 倉庫マスタメンテナンス
'*
'* Create Date     : 2016/03/22
'* Author          : M.Oba
'*
'* Last Update     : 2016/04/05
'* Updater         : M.Oba
'* Updated Contents: 必須入力項目を調整
'*                 　マスタ画面タイトルを修正
'*
'* Last Update     : 2016/04/12
'* Updater         : M.Oba
'* Updated Contents: 郵便番号の参照を追加
'*                 　郵便番号の表記を修正
'*
'* Last Update     : 2016/08/22
'* Updater         : M.Togashi
'* Updated Contents: 名称入力時、略称を自動入力処理追加
'*
'* Last Update     : 2016/10/20
'* Updater         : ANS235
'* Updated Contents: データ参照時、登録・更新情報が表示されない不具合を対応
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports System.Windows.Forms
Imports System.Drawing
Imports Common
'****************************************************************************************************

''' <summary>
''' 倉庫マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M010_I01

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_STOCK_BACD
        GYO_NO
        TXT_ZIP_CD
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "Frm_CC_M010_I01"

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
    Private D_PRG_VER As String = "Ver.2016.08.22"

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
    TXT_ZIP_CD.Leave, _
    TXT_STOCK_BACD.Leave

        Try
            Select Case sender.Name
                '
                Case "TXT_STOCK_BACD"
                    Call FNC_KEY_REF()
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
            TXT_STOCK_BACD.Focus()
            Call Common.Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()
            Call FNC_SET_MOD("M")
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
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "倉庫マスタ")
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            DSP_TITLE.ForeColor = Color.White
            PNL_Header.BackColor = Color.FromArgb(CType(208, Byte), CType(163, Byte), CType(106, Byte))
            '
            CMB_COMPANY_KBN.IsSystemLibrary = True
            CMB_SYUKA_KBN.IsSystemLibrary = True
            CMB_PICKING_LIST.IsSystemLibrary = True
            CMB_NISOROE_LIST.IsSystemLibrary = True
            CMB_PICKING_CSV.IsSystemLibrary = True
            CMB_EXPRESS_CD_1.IsSystemLibrary = True
            CMB_EXPRESS_CD_2.IsSystemLibrary = True
            CMB_EXPRESS_CD_3.IsSystemLibrary = True
            CMB_EXPRESS_CD_4.IsSystemLibrary = True
            CMB_EXPRESS_CD_5.IsSystemLibrary = True
            CMB_DEN_OUT_KBN.IsSystemLibrary = True
            '
            TXT_STOCK_BACD.Focus()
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
            TXT_STOCK_BACD.Focus()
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
            '倉庫先CD
            If TXT_STOCK_BACD.Text().Trim().Equals("") Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
            If Not D_MOD.Equals("D") Then
                '
                '倉庫名
                If TXT_NAME.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '倉庫カナ
                If TXT_NAMEKN.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAMEKN, LBL_NAMEKN, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '倉庫略称
                If TXT_NAME_R.Text().Trim().Equals("") Then
                    Call Common.Utl_Err.FNC_ERR_ADD(TXT_NAME_R, LBL_NAME_R, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '郵便番号
                'If TXT_ZIP_CD.Text.Equals("___－____") Then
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
                '自社区分
                If CMB_COMPANY_KBN.Text().Trim().ToString.Length < 3 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(CMB_COMPANY_KBN, LBL_COMPANY_KBN, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '出荷可能区分
                If CMB_SYUKA_KBN.Text().Trim().ToString.Length < 3 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(CMB_SYUKA_KBN, LBL_SYUKA_KBN, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                'ピッキングリスト区分
                If CMB_PICKING_LIST.Text().Trim().ToString.Length < 3 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(CMB_PICKING_LIST, LBL_PICKING_LIST, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '荷揃リスト区分
                If CMB_NISOROE_LIST.Text().Trim().ToString.Length < 3 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(CMB_NISOROE_LIST, LBL_NISOROE_LIST, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '出荷指示CSV区分
                If CMB_PICKING_CSV.Text().Trim().ToString.Length < 3 Then
                    Call Common.Utl_Err.FNC_ERR_ADD(CMB_PICKING_CSV, LBL_PICKING_CSV, Common.CNS_COM.C_MSG_MST_INP)
                    STT_MSG.Panels(1).Text = ""
                    D_RTN = False
                End If
                '
                '利用可能運送便
                'If CMB_EXPRESS_CD_1.Text().Trim().ToString.Length < 3 _
                '    AndAlso CMB_EXPRESS_CD_2.Text().Trim().ToString.Length < 3 _
                '    AndAlso CMB_EXPRESS_CD_3.Text().Trim().ToString.Length < 3 _
                '    AndAlso CMB_EXPRESS_CD_4.Text().Trim().ToString.Length < 3 _
                '    AndAlso CMB_EXPRESS_CD_5.Text().Trim().ToString.Length < 3 Then
                '    Call Common.Utl_Err.FNC_ERR_ADD(CMB_EXPRESS_CD_1, LBL_EXPRESS_CD, Common.CNS_COM.C_MSG_MST_INP)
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
            D_SQL = "SPC_CC_M010_ACT1 " & _
                    Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_MOD & "'," & _
                    "'" & D_PRG_ID & "'," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME_R) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(TXT_ZIP_CD.Text.Equals("___-____"), Nothing, TXT_ZIP_CD.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS1) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_ADRS2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_TEL) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_FAX) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BIKO) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_COMPANY_KBN.Text) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_SYUKA_KBN.Text) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_PICKING_LIST.Text) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_NISOROE_LIST.Text) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_PICKING_CSV.Text) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EXPRESS_CD_1.Text.Length < 3, Nothing, CMB_EXPRESS_CD_1.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EXPRESS_CD_2.Text.Length < 3, Nothing, CMB_EXPRESS_CD_2.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EXPRESS_CD_3.Text.Length < 3, Nothing, CMB_EXPRESS_CD_3.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EXPRESS_CD_4.Text.Length < 3, Nothing, CMB_EXPRESS_CD_4.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(IIf(CMB_EXPRESS_CD_5.Text.Length < 3, Nothing, CMB_EXPRESS_CD_5.Text)) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_EXPRESS_BIKO_1) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_EXPRESS_BIKO_2) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_EXPRESS_BIKO_3) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_EXPRESS_BIKO_4) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_EXPRESS_BIKO_5) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(CMB_DEN_OUT_KBN)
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
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, D_TBL.Rows(I).Item("message"))
                            TXT_STOCK_BACD.Focus()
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

                Call FNC_SCR_INT()  '20160904
                '
                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    D_KEY(I) = ""
                Next I
                '
                'Call FNC_KEY_REF() '20160904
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
            TXT_STOCK_BACD.SelectAll()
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
                Case "TXT_STOCK_BACD"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
                    '
                    'Case "TXT_ZIP_CD"
                    '    Call FNC_DSP_FND()
                    '    GoTo EXIT_SUB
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
        Dim D_FRM As frm_CC_M010_F01 = Nothing
        '
        Try
            Select Case ActiveControl.Name
                '
                Case "TXT_STOCK_BACD"
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & _
                            Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD, D_SQL, False, Me.Name)
                    '
                    'Case "TXT_ZIP_CD"
                    '    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & _
                    '            Common.Utl_COM.FNC_UPD_USR & ","
                    '    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_SEIKYU_CD, D_SQL, False, Me.Name)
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
                Case D_RCV_LST_IDX.TXT_STOCK_BACD
                    TXT_STOCK_BACD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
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
        '
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '    
            If P1.Rows.Count > 0 Then
                '
                '倉庫M
                TXT_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME"), "")
                TXT_NAMEKN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAMEKN"), "")
                TXT_NAME_R.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NAME_R"), "")
                TXT_ZIP_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ZIP_CD"), "")
                TXT_ADRS1.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS1"), "")
                TXT_ADRS2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("ADRS2"), "")
                TXT_TEL.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("TEL"), "")
                TXT_FAX.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("FAX"), "")
                CMB_COMPANY_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("COMPANY_KBN"), "")
                CMB_SYUKA_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("SYUKA_KBN"), "")
                CMB_PICKING_LIST.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PICKING_LIST"), "")
                CMB_NISOROE_LIST.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("NISOROE_LIST"), "")
                CMB_PICKING_CSV.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("PICKING_CSV"), "")
                CMB_DEN_OUT_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEN_OUT_KBN"), "") ' 20160908
                TXT_BIKO.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BIKO"), "")
                CMB_EXPRESS_CD_1.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_CD_1"), "")
                CMB_EXPRESS_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_CD_2"), "")
                CMB_EXPRESS_CD_3.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_CD_3"), "")
                CMB_EXPRESS_CD_4.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_CD_4"), "")
                CMB_EXPRESS_CD_5.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_CD_5"), "")
                TXT_EXPRESS_BIKO_1.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_BIKO_1"), "")
                TXT_EXPRESS_BIKO_2.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_BIKO_2"), "")
                TXT_EXPRESS_BIKO_3.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_BIKO_3"), "")
                TXT_EXPRESS_BIKO_4.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_BIKO_4"), "")
                TXT_EXPRESS_BIKO_5.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("EXPRESS_BIKO_5"), "")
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
				'
				Call Ctl_USR_IFO.FNC_SET_IFO(P1, 0)

                'End If
                '
            Else
                'データなし
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("対象となるデータは存在しません。", "確認", MessageBoxButtons.OK)
                End If
                '
            End If
            '
            D_KEY(D_RCV_LST_IDX.TXT_STOCK_BACD) = TXT_STOCK_BACD.Text
            TXT_STOCK_BACD.SelectAll()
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
            If  (Not TXT_STOCK_BACD.Text.Equals("")) Then
                D_SQL = "EXECUTE SPC_CC_M010_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD)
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