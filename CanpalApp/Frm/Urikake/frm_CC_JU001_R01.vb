'****************************************************************************************************
'*
'* Summary         : 受注チェックリスト
'*
'* Create Date     : 2016/04/07
'* Author          : M.Togashi
'*
'* Last Update     :2016/10/06
'* Updater         :ANS235
'* Updated Contents:1.売上データの出力追加対応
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
''' 受注チェックリスト
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_JU001_R01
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
    Private D_PRG_ID As String = "frm_CC_JU001_R01"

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
    Private D_PRG_VER As String = "Ver.2016.11.09"

    ' ''' <summary>
    ' ''' data changed flag (if data registered or updated, return True)
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private P_Changed As Boolean = False

    ''' <summary>
    ''' ラジオボタンvalue：出力対象
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TGT_VAL_OUTPUT As Integer = 0
    ''' <summary>
    ''' ラジオボタンvalue : 出力ステータス
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TGT_VAL_STATUS As Integer = 9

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
            TXT_SYUKA_DAY.Focus()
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
                Case TXT_INPUT_TANCD.Name
                    Call SUB_REF_INPUT_TANCD()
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

    Private Sub RBN_OUTPUT_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '
        Try
            If RBN_OUTPUT_1.Checked Then
                D_TGT_VAL_OUTPUT = 1
            ElseIf RBN_OUTPUT_2.Checked Then
                D_TGT_VAL_OUTPUT = 2
            Else
                D_TGT_VAL_OUTPUT = 9
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub RBN_STATUS_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '
        Try
            'If RBN_STATUS_1.Checked Then
            '    D_TGT_VAL_STATUS = 1
            'ElseIf RBN_STATUS_2.Checked Then
            '    D_TGT_VAL_STATUS = 2
            'Else
            '    D_TGT_VAL_STATUS = 9
            'End If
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
            ''CSV保存
            'Call FNC_SAV_CSV()
            'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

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
        RemoveHandler Me.TXT_INPUT_TANCD.Leave, AddressOf Me.TXT_Key_Leave
        '
        RemoveHandler Me.RBN_OUTPUT_1.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        RemoveHandler Me.RBN_OUTPUT_2.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        RemoveHandler Me.RBN_OUTPUT_9.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        'RemoveHandler Me.RBN_STATUS_1.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
        'RemoveHandler Me.RBN_STATUS_2.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
        'RemoveHandler Me.RBN_STATUS_9.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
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
        AddHandler Me.TXT_INPUT_TANCD.Leave, AddressOf Me.TXT_Key_Leave
        '
        AddHandler Me.RBN_OUTPUT_1.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        AddHandler Me.RBN_OUTPUT_2.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        AddHandler Me.RBN_OUTPUT_9.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
        'AddHandler Me.RBN_STATUS_1.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
        'AddHandler Me.RBN_STATUS_2.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
        'AddHandler Me.RBN_STATUS_9.CheckedChanged, AddressOf Me.RBN_STATUS_CheckedChanged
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
            '-------------------------------------------
            ' 初期値セット
            '-------------------------------------------
            '  出荷日 = 翌営業日
            '-------------------------------------------
            TXT_SYUKA_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(D_S001_001, 1)
            '-------------------------------------------
            ' ラジオボタン初期化
            '-------------------------------------------
            RBN_OUTPUT_1.Checked = True
            D_TGT_VAL_OUTPUT = 1
            '
            'RBN_STATUS_1.Checked = True
            'D_TGT_VAL_STATUS = 1
            '-------------------------------------------

            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_INPUT_TANCD, TXT_INPUT_TANCD.Text)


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
                TXT_SYUKA_DAY.Focus()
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
            If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                '
            Else
                '----------------------------------------------------------------------------------
                ' 出荷日が空の場合、
                ' パラメータがひとつも指定されていない場合エラーとする
                '----------------------------------------------------------------------------------
				If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY_FR.Value, Nothing)) AndAlso _
				   IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY_TO.Value, Nothing)) AndAlso _
				   IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY_FR.Value, Nothing)) AndAlso _
				   IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY_TO.Value, Nothing)) AndAlso _
				   IsNothing(Utl_COM.FNC_CNV_NUL(TXT_URI_DAY_FR.Value, Nothing)) AndAlso _
				   IsNothing(Utl_COM.FNC_CNV_NUL(TXT_URI_DAY_TO.Value, Nothing)) _
				Then
					'すべてのパラメータが空の場合
					Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_DAY_FR, LBL_JYUCYU_DAY_FR, CNS_COM.C_MSG_MST_INP)
					D_RTN = False
					'
				Else
					'--------------------------------------
					'日付チェック
					'--------------------------------------
					'受注日
					If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY_FR.Value, Nothing)) AndAlso _
					   Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY_TO.Value, Nothing)) Then
						'受注日FR>受注日TOの場合
						If TXT_JYUCYU_DAY_FR.Value > TXT_JYUCYU_DAY_TO.Value Then
							Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_DAY_FR, LBL_JYUCYU_DAY_FR, CNS_COM.C_MSG_ERR_TTL)
							D_RTN = False
						End If
					End If
					'出荷日
					If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY_FR.Value, Nothing)) AndAlso _
					   Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY_TO.Value, Nothing)) Then
						'出荷日FR>出荷日TOの場合
						If TXT_SYUKA_DAY_FR.Value > TXT_SYUKA_DAY_TO.Value Then
							Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY_FR, LBL_SYUKA_DAY_FR, CNS_COM.C_MSG_ERR_TTL)
							D_RTN = False
						End If
					End If
					'売上日
					If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_URI_DAY_FR.Value, Nothing)) AndAlso _
					   Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_URI_DAY_TO.Value, Nothing)) Then
						'売上日FR>売上日TOの場合
						If TXT_URI_DAY_FR.Value > TXT_URI_DAY_TO.Value Then
							Call Utl_Err.FNC_ERR_ADD(TXT_URI_DAY_FR, LBL_URI_DAY_FR, CNS_COM.C_MSG_ERR_TTL)
							D_RTN = False
						End If
					End If
				End If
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
    ''' データの取得
    ''' </summary>
    ''' <remarks></remarks>
    Private Function FNC_GET_DAT() As DataTable
        Dim D_RTN_TBL As DataSet = Nothing
        FNC_GET_DAT = Nothing
        Try
            '強制的に全てに
            D_TGT_VAL_STATUS = 9

            '------------------------------------------------------------------
            ' SQL指定
            '------------------------------------------------------------------
            D_SQL = "SPC_CU_JU001_RPT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_INPUT_TANCD) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_TGT_VAL_OUTPUT) & ","
            '
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_DAY_FR) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_DAY_TO) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY_FR) & ","
			D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY_TO) & ","
			D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_URI_DAY_FR) & ","
			D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_URI_DAY_TO) & ","
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_TGT_VAL_STATUS)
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
                Case TXT_INPUT_TANCD.Name
                    'SYS_M202
                    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_INPUT_TANCD, D_SQL, False, Me.Name)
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
            '
            Select Case P1
                Case D_RCV_LST_IDX.TXT_INPUT_TANCD
                    TXT_INPUT_TANCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_INPUT_TANCD()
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
                D_RPT = New rpt_CC_JU001_R01()
                With CType(D_RPT, rpt_CC_JU001_R01)
                    '
                    .P_SYUKA_DAY = TXT_SYUKA_DAY.Value
                    '
                    .P_INPUT_TANCD = TXT_INPUT_TANCD.Text
                    .P_INPUT_TANCD_NAME = DSP_INPUT_TANCD_NAME.Text
                    '
                    .P_JYUCYU_DAY_FR = TXT_JYUCYU_DAY_FR.Value
                    .P_JYUCYU_DAY_TO = TXT_JYUCYU_DAY_TO.Value
                    .P_SYUKA_DAY_FR = TXT_SYUKA_DAY_FR.Value
					.P_SYUKA_DAY_TO = TXT_SYUKA_DAY_TO.Value
					.P_URI_DAY_FR = TXT_URI_DAY_FR.Value
					.P_URI_DAY_TO = TXT_URI_DAY_TO.Value
                    '
                    .P_OUTPUT_KBN = D_TGT_VAL_OUTPUT
                    .P_STATUS_KBN = D_TGT_VAL_STATUS
                    '
                End With
                '
                Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
                If D_PRT <> "" Then
                    D_RPT.Document.Printer.PrinterName = D_PRT
                End If
                '
                Select Case P1
                    Case 1
                        Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text & "_" & Now.ToString("yyyyMMdd_hhmm"))
                        'Case 2
                        '    Call UTL_RPT.FNC_SAV_PDF(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text)
                        'Case 3
                        '    Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text)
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

#Region "担当者マスタ参照"
    ''' <summary>
    ''' 担当者参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_INPUT_TANCD()
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_INPUT_TANCD, TXT_INPUT_TANCD.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            If Not UTL_MST.FNC_REF_SYS_M202(TXT_INPUT_TANCD, DSP_INPUT_TANCD_NAME) Then
                'Call SUB_MSG_DSP(TXT_INPUT_TANCD) '"存在しない担当者CDです"
            End If
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_INPUT_TANCD, TXT_INPUT_TANCD.Text)
        End If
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