'****************************************************************************************************
'*
'* Summary         : 入金データ取込
'*
'* Create Date     : 2016/05/27
'* Author          : M.Togashi
'*
'* Last Update     : 2017/01/19
'* Updater         : A263
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO
Imports Common
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.MultiRow
Imports GrapeCity.Win.MultiRow.InputMan

''' <summary>
''' 入金データ取込
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_NI001_U01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "インターフェース"
    Public Property ADD_FLG As Boolean Implements Common.intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements Common.intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements Common.intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements Common.intKenKbn.USE_FLG
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
#End Region

#Region "Member Variable"

    ' ''' <summary>
    ' ''' キー項目
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Enum D_RCV_LST_IDX As Integer
    '    TXT_NYUKIN_DAY
    'End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_NI001_U01"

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
    Private D_DAT As New DataSet()

    ''' <summary>
    ''' SQL
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SQL_DTL As String = ""

    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT_TBL As New DataSet()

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
    Private D_PRG_VER As String = "Ver.2017.01.19"

    ''' <summary>
    ''' イベントハンドラ追加コントロール
    ''' </summary>
    ''' <remarks></remarks>
    Private D_EDT_BSE() As GrapeCity.Win.Editors.EditBase

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SHT_KEY As String()

    Private Enum D_SHT_CEL_IDX As Integer
        C_CEL_TXT_ORDER_HIKI_TURN
    End Enum

#Region "セルアイテム名"

    Const C_CEL_DSP_NO As String = "DSP_NO"

    Const C_CEL_DSP_TORIKOMI_DAY As String = "DSP_TORIKOMI_DAY"
    Const C_CEL_DSP_NYUKIN_DAY As String = "DSP_NYUKIN_DAY"
    Const C_CEL_DSP_TORIKOMI_KENSU As String = "DSP_TORIKOMI_KENSU"
    Const C_CEL_DSP_ERROR_KENSU As String = "DSP_ERROR_KENSU"
    Const C_CEL_DSP_TANCD As String = "DSP_TANCD"
    Const C_CEL_DSP_TAN_NAME As String = "DSP_TAN_NAME"
    Const C_CEL_DSP_SYORI_NO As String = "DSP_SYORI_NO"

#End Region

#Region "内部変数"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?

    ''' <summary>
    ''' 売掛処理年月
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_901 As Date?

#End Region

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

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = PRG_TITLE + Space(5) + D_PRG_VER + "(" + PRG_ID + ")"
            '
            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If
            '----------------------------------------------
            '
            Call FNC_PRG_INT()
            Call Utl_COM.AddCommonEvent(Me)

            '----------------------------------------------
            'リスト表示
            '----------------------------------------------
            Call FNC_KEY_REF()
            '----------------------------------------------
            '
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
            'Call SUB_RMV_EVT()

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
            'Call SUB_ADD_EVT()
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
            Call SUB_RMV_EVT()
            'FNC_KEY.KeySets(0).Item(3).Enabled = False
            '
            Select Case sender.Name
                Case TXT_NYUKIN_DAY.Name
                    'If UTL_MST.FNC_CHK_EIG_DAY(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY.Text) Then
                    '    '
                    'Else
                    '    '
                    'End If

                Case Else
                    GoTo EXIT_SUB
                    '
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

    ''' <summary>
    ''' ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        'ボタン
        Dim D_Button As GrapeCity.Win.Buttons.GcButton = CType(sender, GrapeCity.Win.Buttons.GcButton)

        Try
            Select Case sender.Name
                Case Me.BTN_DATA.Name

                    'ファイル選択
                    Call Me.FNC_SELECT_FILE()
            End Select

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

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

#Region "Event Code (MultiRow)"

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


    ''' <summary>
    ''' 参照ボタンのコントロール：MultiRow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)
        Try
            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
            If SHT_明細.CurrentCellPosition.IsEmpty Then
                Exit Sub
            End If
            Select Case e.CellName
                '
                Case Else
                    GoTo EXIT_SUB
                    '----------------------------------------------------------------------------
            End Select

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' エラーチェック:MultiRow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_CellValidated(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs)
        Dim D_RTN As Boolean = True
        Try
            Select Case e.Scope
                Case GrapeCity.Win.MultiRow.CellScope.Row
                    Select Case e.CellName
                        
                        Case Else
                            GoTo EXIT_SUB
                    End Select
            End Select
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
            Call FNC_DSP_NYU()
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
            Me.Close()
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
            'Call SUB_KEY_CLR()
            '
            Call Utl_Err.FNC_FID_INT()
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.TXT_NYUKIN_DAY.Focus()
            '
            '初期値を設定
            '処理日
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            ''項目を変数にリンク
            'Call SUB_INT_EDT()
            '
            '項目クリア
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            '初期化
            Call FNC_SCR_INT()
            Call FNC_MRS_INT()
            '
            'モード設定
            Call FNC_SET_MOD("U")
            '
            'リスト呼出
            'Call SUB_KEY_CLR() : D_KEY(D_RCV_LST_IDX.TXT_SYUKA_SOKO) = " "
            Call FNC_KEY_REF()
            '
            '----------------------------------------------
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ' ''' <summary>
    ' ''' ハンドラ制御を実施するコントロールをセット
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_INT_EDT()
    '    Dim D_EDT() As GrapeCity.Win.Editors.EditBase = {}
    '    '
    '    ReDim D_EDT_BSE(D_EDT.Count - 1)
    '    D_EDT_BSE = D_EDT
    'End Sub


    ''' <summary>
    ''' ハンドラ削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        Dim D_IDX As Integer = 0

        RemoveHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter

        'If Not IsNothing(D_EDT_BSE) Then
        '    For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '        RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '        RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        '    Next
        'End If
        '
        RemoveHandler TXT_NYUKIN_DAY.GotFocus, AddressOf TXT_GotFocus
        RemoveHandler TXT_NYUKIN_DAY.Leave, AddressOf TXT_Key_Leave
        '
        RemoveHandler BTN_DATA.Click, AddressOf BTN_Click
        '
    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        AddHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        AddHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
        '
        'Dim D_IDX As Integer = 0
        'If Not IsNothing(D_EDT_BSE) Then
        '    For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '        AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '        AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        '    Next
        'End If
        '
        AddHandler TXT_NYUKIN_DAY.GotFocus, AddressOf TXT_GotFocus
        AddHandler TXT_NYUKIN_DAY.Leave, AddressOf TXT_Key_Leave
        '
        AddHandler BTN_DATA.Click, AddressOf BTN_Click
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
            '
            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()
            '
            Me.TXT_NYUKIN_DAY.Value = D_S001_001
            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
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
            '
            'モード別処理
            Select Case P1
                Case "U"
                    'Call Ctl_MOD_IFO1.FNC_SET_MOD("B")

                    With FNC_KEY.KeySets(0)
                        .Item(8).Enabled = True
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With

                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '
            Me.TXT_NYUKIN_DAY.Focus() : Me.TXT_NYUKIN_DAY.SelectAll()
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
        Dim D_STS As Boolean = True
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
            ' 必須入力チェック
            '------------------------------------------------------------------
            '---------------------
            ' 入金日
            '---------------------
            If IsNothing(TXT_NYUKIN_DAY.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            Else
                If TXT_NYUKIN_DAY.Value < D_S001_901 Then '20170101 A263
                    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY, "売掛が締まってます。その取引日に追加や変更はできません")
                    D_RTN = False
                End If
                '
                'If Not UTL_MST.FNC_CHK_M904_EIGYO(TXT_NYUKIN_DAY.Value) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY, "入力された入金日は、営業日ではありません。")
                '    D_RTN = False
                'End If
            End If
            '
            '---------------------
            ' 入金データファイル
            '---------------------
            If TXT_NYUKIN_DATA.Text.Trim().Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DATA, LBL_NYUKIN_DATA, CNS_COM.C_MSG_MST_INP)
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
        '
        Dim D_CNT_DTL As Integer = 1
        '
        Try
            Me.FNC_KEY.Focus() : Me.TXT_NYUKIN_DAY.Focus()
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
            D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_SRC_WIT
            '
            '----------------------------------------------------------------------------------------------------------
            ' 取込開始
            '----------------------------------------------------------------------------------------------------------
            ' エラー条件:
            '    得意先CD ：CC_M003:SEIKYU_CD に存在なしはエラー
            '    種別     ：SYS_M902:MEICD = 223 に存在なしはエラー
            '    サイン   ：(チェックなし)
            '    金額     ：数字以外はエラー
            '    期日     ：種別　= 1 手形の時はセットなしはエラー　　
            '             　和歴だったら西暦に変換
            '    備考     ：(チェックなし)
            '----------------------------------------------------------------------------------------------------------
            Dim D_RES As Integer()
            D_RES = FNC_DTL_INP_FLE(Me.TXT_NYUKIN_DATA.Text)
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            If D_RES(0) = 9 Then
                ''If D_TBL.Rows.Count > 0 Then
                '    Call Utl_Err.FNC_ERR_INT()
                '    For I = 0 To D_TBL.Rows.Count - 1 Step 1
                '        With D_TBL.Rows(I)
                '            Select Case .Item("id")
                '                Case "9999" 'SQLエラー
                '                    Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                '                    TXT_NYUKIN_DAY.Focus()

                '                    '
                '            End Select
                '        End With
                '    Next I
                '    '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If

            'End If
            '
            '
            '正常終了
            'Call SUB_KEY_CLR()
            Call FNC_KEY_REF()
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '
            TXT_NYUKIN_DAY.Focus() : TXT_NYUKIN_DAY.SelectAll()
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
    ''' ファイル取込
    ''' </summary>
    ''' <param name="P1">1.取込ﾌｧｲﾙﾊﾟｽ</param>
    ''' <returns>結果ｽﾃｰﾀｽ(1.処理結果(1.成功,9.失敗)、2.明細処理件数、3.明細登録件数、4.明細登録失敗件数)</returns>
    ''' <remarks></remarks>
    Private Function FNC_DTL_INP_FLE(ByVal P1 As String) As Integer()
        Dim D_RTN(5) As Integer
        Dim D_STS As Boolean = True
        '
        Dim D_SQL As String = ""
        Dim D_DAT As New DataSet
        'Dim D_TBL As New DataTable
        Dim D_STR As String = ""
        Dim D_STM_RDR As StreamReader
        '
        '----------------------------------------------
        '処理件数とエラー件数
        '----------------------------------------------
        Dim D_CNT_SYORI_KENSU As Integer = 0
        Dim D_CNT_SUC_KENSU As Integer = 0
        Dim D_CNT_ERR_KENSU As Integer = 0
        '
        '----------------------------------------------
        '取込項目
        '----------------------------------------------
        Dim D_INP_TOKUI_CD As Integer = 0    '得意先CD 
        Dim D_INP_SYUBETU As String = ""     '種別     
        Dim D_INP_SIGN As String = ""        'サイン   
        Dim D_INP_AMOUNT As String = ""      '金額     
        Dim D_INP_KIJITU As String = ""      '期日     
        Dim D_INP_BIKO As String = ""        '備考     
        '
		Dim D_SYORI_NO As Integer? = 0		 '処理NO
		Dim D_NYUKIN_NO As String = ""		 '入金NO
        Try
            '----------------------------------------------
            ' 初期化
            '----------------------------------------------
            D_RTN(0) = 0
            D_RTN(1) = 0
            D_RTN(2) = 0
            D_RTN(3) = 0
            D_RTN(4) = 0
            '
            D_CNT_SYORI_KENSU = 0
            D_CNT_SUC_KENSU = 0
            D_CNT_ERR_KENSU = 0
            '
            D_INP_TOKUI_CD = 0     '得意先CD 
            D_INP_SYUBETU = ""     '種別     
            D_INP_SIGN = ""        'サイン   
            D_INP_AMOUNT = ""       '金額     
            D_INP_KIJITU = ""      '期日     
            D_INP_BIKO = ""        '備考     
            '
            '----------------------------------------------
            ' ﾌｧｲﾙ存在検査
            '----------------------------------------------
            If Not File.Exists(P1) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DATA, LBL_NYUKIN_DATA, CNS_COM.C_MSG_MST_INP)
                D_RTN(0) = 9    '失敗
                '
                GoTo EXIT_FNC
            End If
            '
            '----------------------------------------------
            ' 処理Noの取得
            '----------------------------------------------
            D_SYORI_NO = FNC_GET_SYORI_NO()
            '
            If IsNothing(D_SYORI_NO) Then   '処理Ｎｏ取得失敗の場合は番号がNULL
                D_RTN(0) = 9    '失敗
                '
                GoTo EXIT_FNC
            End If
            '
            D_STM_RDR = New StreamReader(P1, System.Text.Encoding.Default)
            '
            Try
                Do While D_STM_RDR.Peek() >= 0
                    D_STR = D_STM_RDR.ReadLine()
                    D_CNT_SYORI_KENSU = D_CNT_SYORI_KENSU + 1 '処理行NO
                    '
                    '----------------------------------------------
                    ' 変数初期化
                    '----------------------------------------------
                    D_INP_TOKUI_CD = 0     '得意先CD 
                    D_INP_SYUBETU = ""     '種別     
                    D_INP_SIGN = ""        'サイン   
                    D_INP_AMOUNT = 0       '金額     
                    D_INP_KIJITU = ""      '期日     
                    D_INP_BIKO = ""        '備考     
                    '
                    '--------------------------------------------------------------------
                    ' 固定長レコードの取得
                    '--------------------------------------------------------------------
                    D_INP_TOKUI_CD = CInt(FNC_STR_MID(D_STR, 1, 5))    '得意先CD 
                    D_INP_SYUBETU = FNC_STR_MID(D_STR, 6, 1)           '種別     
                    D_INP_SIGN = FNC_STR_MID(D_STR, 7, 1)              'サイン   
                    D_INP_AMOUNT = FNC_STR_MID(D_STR, 8, 9)            '金額     
                    D_INP_KIJITU = FNC_STR_MID(D_STR, 17, 6)           '期日     
                    D_INP_BIKO = FNC_STR_MID(D_STR, 23, 8)             '備考     
                    '--------------------------------------------------------------------
                    '----------------------------------------------------------------------------------------------------------
                    ' 取込開始
                    '----------------------------------------------------------------------------------------------------------
                    ' エラー条件:
                    '    得意先CD ：CC_M003:SEIKYU_CD に存在なしはエラー
                    '    種別     ：SYS_M902:MEICD = 223 に存在なしはエラー
                    '    サイン   ：(チェックなし) 
                    '               -が入ってきた場合金額はマイナス値に変換
                    '    金額     ：数字以外はエラー
                    '    期日     ：種別　= 1 手形の時はセットなしはエラー　　
                    '             　和歴だったら西暦に変換
                    '    備考     ：(チェックなし)
                    '----------------------------------------------------------------------------------------------------------
                    '更新SQL
                    D_SQL = "SPC_CU_F801_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_SYORI_NO) & ","              '処理NO
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_DAY.Value) & ","    '入金日
					D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_CNT_SYORI_KENSU) & ","	   '処理件数
					'
					D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_NYUKIN_NO) & ","	   '処理件数
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_TOKUI_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_SYUBETU) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_SIGN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_AMOUNT) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_KIJITU) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_INP_BIKO)
                    '
                    '更新実行
                    D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
                    ' ''
					'エラーが存在する場合
					If D_DAT.Tables.Count > 0 Then
						If D_DAT.Tables(0).Rows.Count <> 0 Then
							Select Case D_DAT.Tables(0).Rows(0).Item("id")
								Case 9999
									D_STS = False
								Case 1
									'                D_RTN(0) = 8
								Case Else
									D_STS = False
							End Select
							'ｴﾗｰ有り
							D_STS = False
							D_CNT_ERR_KENSU = D_CNT_ERR_KENSU + 1
						Else
							If D_DAT.Tables(1).Rows.Count > 0 Then
								'D_RTN(1) = D_RTN(1) + D_DAT.Tables(1).Rows(0).Item(0)
								'取込成功
								D_CNT_SUC_KENSU = D_CNT_SUC_KENSU + 1
								'
								D_NYUKIN_NO = D_DAT.Tables(1).Rows(0).Item("NYUKIN_NO")
							Else
								'結果ｽﾃｰﾀｽなし
								D_STS = False
								D_CNT_ERR_KENSU = D_CNT_ERR_KENSU + 1
							End If
						End If
					Else
						'結果ｽﾃｰﾀｽなし
						D_STS = False
						D_CNT_ERR_KENSU = D_CNT_ERR_KENSU + 1
					End If
                Loop
                '
                '結果ｽﾃｰﾀｽ取得
                D_RTN(0) = 1 '成功
                D_RTN(1) = D_CNT_SYORI_KENSU
                D_RTN(2) = D_CNT_SUC_KENSU
                D_RTN(3) = D_CNT_ERR_KENSU
                '
            Catch ex As Exception
                Call Utl_COM.FNC_ERR_RTN(ex)
            Finally
                D_STM_RDR.Close()
                D_STM_RDR = Nothing
            End Try

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
    End Function


    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <param name="P2"></param>
    ''' <param name="P3"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_STR_MID(ByVal P1 As String, ByVal P2 As Integer, ByVal P3 As Integer) As String
        Dim D_RTN As String = ""
        '
        D_RTN = IIf(Mid(P1, P2, P3).Trim.Equals(""), "", Mid(P1, P2, P3).Trim)
        Return D_RTN
    End Function

    ''' <summary>
    ''' 処理NOの発行/取得
    ''' </summary>
    ''' <returns>処理No(ERRの場合Nothingを返す)</returns>
    ''' <remarks></remarks>
    Private Function FNC_GET_SYORI_NO() As Integer?
        Dim D_RTN As Integer?
        '
        Dim D_DAT As New DataSet
        Try
            D_SQL = "SPC_CU_F809_ACT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "'," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_DAY.Value)
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)

            If D_DAT.Tables.Count > 0 Then
                If Utl_RDB.FNC_CHK_DAT(D_DAT.Tables(1)) Then
                    D_RTN = Val(Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("SYORI_NO"), 0))
                Else
                    '
                End If
            Else
                '
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            D_RTN = Nothing
        Finally

        End Try
EXIT_FNC:
        Return D_RTN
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
                '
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
                '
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
#End Region

#Region "DataSet"

    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_REF()
        Dim D_DAT_CNT As Integer = 0 'データ件数
        Try
            Call SUB_RMV_EVT()
            '
            '
            D_SQL = "SPC_CU_F809_INQ1 " & _
                    Utl_COM.FNC_UPD_USR
            D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
            End If
            '
            '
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

#End Region

#Region "ListView"

    ''' <summary>
    ''' ListView セット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_SET()
        Try
            Dim D_IDX As Integer = 0
            '
            SHT_明細.SuspendLayout()
            '
            Call FNC_MRS_INT()
            SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
                With D_DAT_TBL.Tables(0).Rows(D_IDX)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("_sys_RowNum"), 0)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TORIKOMI_DAY).Value = Utl_COM.FNC_CNV_NUL(.Item("TORIKOMI_DAY"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NYUKIN_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("NYUKIN_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TORIKOMI_KENSU).Value = Utl_COM.FNC_CNV_NUL(.Item("SYORI_KENSU"), 0)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_ERROR_KENSU).Value = Utl_COM.FNC_CNV_NUL(.Item("ERR_KENSU"), 0)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TANCD).Value = Utl_COM.FNC_CNV_NUL(.Item("TANCD"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TAN_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("TAN_NAME"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SYORI_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("SYORI_NO"), Nothing)
                    '
                End With
            Next
            '
            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ListView クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_CLR()
        Try
            SHT_明細.SuspendLayout()

            Call FNC_MRS_INT()

            Me.TXT_NYUKIN_DAY.Focus()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            SHT_明細.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ListView データなし
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_NOT()
        Try
            SHT_明細.SuspendLayout()

            Call FNC_MRS_INT()
            D_DAT_TBL.Clear()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            SHT_明細.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "EnableControl"

    ''' <summary>
    ''' 項目使用可否
    ''' </summary>
    ''' <param name="P1">対象オブジェクト</param>
    ''' <param name="P2">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE(ByRef P1 As Object, ByVal P2 As Boolean)
        P1.Enabled = P2
        P1.TabStop = P2
        P1.ReadOnly = Not P2
    End Sub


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

#Region "独自コード"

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

#Region "ファイル選択"
    '*********************************************************************************************************
    '*
    '*	処理概要：ファイル選択
    '*
    '*	引数	：なし
    '*
    '*	戻り値	：True.正常 , False.異常
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 対象検索
    ''' </summary>
    ''' <returns>True.正常 , False.異常</returns>
    ''' <remarks></remarks>
    Private Function FNC_SELECT_FILE() As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'オープンファイルダイアログ
        Dim D_OpenFileDialog As OpenFileDialog = Nothing

        Try
            '初期化
            D_OpenFileDialog = New OpenFileDialog

            'ファイル選択
            With D_OpenFileDialog
                .DefaultExt = "csv"
                .Filter = "csv Files (*.csv;*.txt)|*.csv;*.txt"
                .FilterIndex = 1
                .RestoreDirectory = True
                If D_OpenFileDialog.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    Me.TXT_NYUKIN_DATA.Text = .FileName
                    'フォーカス
                    With Me.TXT_NYUKIN_DATA
                        If .CanSelect Then
                            .Select()
                        End If
                        If .CanFocus Then
                            .Focus()
                        End If
                    End With
                End If
            End With

            '戻り値を設定
            D_Return = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '解放
            If Not IsNothing(D_OpenFileDialog) Then
                D_OpenFileDialog.Dispose()
                D_OpenFileDialog = Nothing
            End If
        End Try

EXIT_FUNCTION:
        FNC_SELECT_FILE = D_Return
        Exit Function

    End Function
#End Region

#Region "在庫照会表示"

    ''' <summary>
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_NYU()
        Dim D_FRM As frm_CC_NI001_F01 = Nothing
        '
        Try
            D_FRM = New frm_CC_NI001_F01()
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CC_NI001_F01"
                    .PRG_TITLE = "入金ジャーナル"
                End With
            End If

            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            ''
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

EXIT_SUB:
        Exit Sub
    End Sub
#End Region
#End Region

End Class