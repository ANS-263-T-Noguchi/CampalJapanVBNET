'****************************************************************************************************
'*
'* Summary         : 商品別入庫待ち(引当順入力)
'*
'* Create Date     : 2016/05/02
'* Author          : m.Togashi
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

''' <summary>
''' 入庫待ち入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_SM003_I01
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

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_SYUKA_SOKO
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        '
        CEL_TXT_ORDER_HIKI_TURN
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_SM003_I01"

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
    Private D_PRG_VER As String = "Ver.2016.07.07"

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
    Const C_CEL_DSP_JYUCYU_NO As String = "DSP_JYUCYU_NO"
    Const C_CEL_DSP_JYUCYU_GYONO As String = "DSP_JYUCYU_GYONO"
    '
    Const C_CEL_TXT_ORDER_HIKI_TURN As String = "TXT_ORDER_HIKI_TURN"
    Const C_CEL_DSP_SYUKA_SOKO As String = "DSP_SYUKA_SOKO"
    Const C_CEL_DSP_SYUKA_SOKO_NAME As String = "DSP_SYUKA_SOKO_NAME"
    Const C_CEL_DSP_HINCD As String = "DSP_HINCD"
    Const C_CEL_DSP_SIZE As String = "DSP_SIZE"
    Const C_CEL_DSP_COLOR As String = "DSP_COLOR"
    Const C_CEL_DSP_HIN_NAME As String = "DSP_NAME"
    Const C_CEL_DSP_SURYO As String = "DSP_SURYO"
    Const C_CEL_DSP_JYUCYU_DAY As String = "DSP_JYUCYU_DAY"
    Const C_CEL_DSP_TOKUI_CD As String = "DSP_TOKUI_CD"
    Const C_CEL_DSP_TOKUI_CD2 As String = "DSP_TOKUI_CD2"
    Const C_CEL_DSP_TOKUI_NAME As String = "DSP_TOKUI_NAME"
    Const C_CEL_DSP_NONYU_NAME As String = "DSP_NONYU_NAME"
    Const C_CEL_DSP_TANCD As String = "DSP_TANCD"
    Const C_CEL_DSP_TAN_NAME As String = "DSP_TAN_NAME"
    Const C_CEL_DSP_JYUCYU_SU As String = "DSP_JYUCYU_SU"
    Const C_CEL_DSP_AMOUNT As String = "DSP_AMOUNT"
    Const C_CEL_DSP_SYUKA_DAY As String = "DSP_SYUKA_DAY"
    Const C_CEL_DSP_NOHIN_DAY As String = "DSP_NOHIN_DAY"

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
                Case TXT_SYUKA_SOKO.Name
                    Call SUB_REF_SYUKA_SOKO()
                    Call FNC_KEY_REF()
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name, TXT_HIN_NAME.Name
                    Call FNC_KEY_REF()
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
                Case C_CEL_TXT_ORDER_HIKI_TURN
                    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, _
                                         SHT_明細.Rows(e.RowIndex).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value)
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
                        'Case C_CEL_TXT_NYUKA_SOKO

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
            'Call FNC_DSP_ZIK()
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
            'If D_MOD.Equals("M") Then
            '    Me.Close()
            'Else
            '    Call FNC_SET_MOD("M")
            'End If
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
            Call SUB_KEY_CLR()
            '
            Call Utl_Err.FNC_FID_INT()
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.TXT_SYUKA_SOKO.Focus()
            '
            '初期値を設定
            '処理日
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            '項目を変数にリンク
            Call SUB_INT_EDT()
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
            Call SUB_KEY_CLR() : D_KEY(D_RCV_LST_IDX.TXT_SYUKA_SOKO) = " "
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

    ''' <summary>
    ''' ハンドラ制御を実施するコントロールをセット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_EDT()
        Dim D_EDT() As GrapeCity.Win.Editors.EditBase = { _
            TXT_SYUKA_SOKO, TXT_HINCD, TXT_SIZE, TXT_COLOR}
        '
        ReDim D_EDT_BSE(D_EDT.Count - 1)
        D_EDT_BSE = D_EDT
    End Sub


    ''' <summary>
    ''' ハンドラ削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        Dim D_IDX As Integer = 0

        RemoveHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter

        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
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
        Dim D_IDX As Integer = 0
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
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

            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
            '
            'For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            '    'D_ZATU_KBN(D_IDX) = 0
            '    D_STOCK_KBN(D_IDX) = 1
            '    D_SET_KBN(D_IDX) = 0
            '    '
            '    'Call SUB_CTL_ENE_DTL(D_IDX)
            '    '
            'Next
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
            Me.TXT_SYUKA_SOKO.Focus() : Me.TXT_SYUKA_SOKO.SelectAll()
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
            ' 必須入力チェック（明細）
            '------------------------------------------------------------------
            'D_STS = False
            '
            If SHT_明細.RowCount = 0 Then
                '------------------------------------------
                '明細がない場合
                '------------------------------------------
                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, CNS_COM.C_MSG_SRC_NOT)
                D_RTN = False
            Else
                '------------------------------------------
                '明細がある場合
                '------------------------------------------
                For D_IDX = 0 To SHT_明細.RowCount - 1 Step 1
                    With SHT_明細.Rows(D_IDX)
                     If Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value, 0) > 0 Then
                            D_STS = True
                            '入力が一行でもあったらチェック終了する。
                            Exit For
                        End If
                    End With
                Next
            End If
            '
            If Not D_STS Then
                '--------------------------------------
                '明細に入力ナシの場合
                '--------------------------------------
                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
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

        Dim D_DTL_GYONO As String = ""
        Dim D_DTL_JYUCYU_NO As String = ""
        Dim D_DTL_JYUCYU_GYONO As String = ""
        Dim D_DTL_ORDER_HIKI_TURN As String = ""
        '
        Try
            Me.FNC_KEY.Focus() : Me.TXT_SYUKA_SOKO.Focus()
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
            '-----------------------------------------------------------------------------------
            '- 更新
            '-----------------------------------------------------------------------------------
            D_SQL = "SPC_CU_F102_ACT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_MOD & "'," & _
                    "'" & D_PRG_ID & "',"
            '-----------------------------------------------------------------------------------
            '- ヘッダー
            '-----------------------------------------------------------------------------------
            '-----------------------------------------------------------------------------------
            '- 明細：CU_F102 
            '-----------------------------------------------------------------------------------
            For D_IDX = 0 To SHT_明細.RowCount - 1 Step 1
                With SHT_明細.Rows(D_IDX)
                    '--------------------------------------------------------------------
                    ' 引当順に入力がある場合のみ登録する？
                    '--------------------------------------------------------------------
                    'If Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value, 0)) > 0 Then
                    D_DTL_GYONO = D_DTL_GYONO & D_IDX.ToString & "|"
                    '
                    D_DTL_JYUCYU_NO = D_DTL_JYUCYU_NO & .Cells(C_CEL_DSP_JYUCYU_NO).Value.ToString & "|"
                    D_DTL_JYUCYU_GYONO = D_DTL_JYUCYU_GYONO & .Cells(C_CEL_DSP_JYUCYU_GYONO).Value.ToString & "|"
                    D_DTL_ORDER_HIKI_TURN = D_DTL_ORDER_HIKI_TURN & .Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value.ToString & "|"
                    '
                    D_CNT_DTL = D_CNT_DTL + 1
                    'End If
                    '--------------------------------------------------------------------
                    '
                End With
            Next
            '
            D_SQL = D_SQL & _
                    Utl_RDB.FNC_SQL_VAL(D_CNT_DTL - 1) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL_GYONO) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL_JYUCYU_NO) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL_JYUCYU_GYONO) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL_ORDER_HIKI_TURN)
            '
            '-----------------------------------------------------------------------------------
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_TBL = D_DAT.Tables(0)
            ' 
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            'If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
            If D_TBL.Rows.Count > 0 Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(I)
                        Select Case .Item("id")
                            Case "9999" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SYUKA_SOKO.Focus()
                                '
                            Case "1", "1001", "11"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_DSP_HINCD), Nothing, .Item("message"))

                                SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(CInt(Val(.Item("row"))), C_CEL_DSP_HINCD)
                                SHT_明細.Focus()
                            Case "2001"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_TXT_ORDER_HIKI_TURN), Nothing, .Item("message"))

                                SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(CInt(Val(.Item("row"))), C_CEL_TXT_ORDER_HIKI_TURN)
                                SHT_明細.Focus()
                                '
                        End Select
                    End With
                Next I
                '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '
            '正常終了
            Call SUB_KEY_CLR()
            Call FNC_KEY_REF()
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '
            TXT_SYUKA_SOKO.Focus() : TXT_SYUKA_SOKO.SelectAll()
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
                Case TXT_SYUKA_SOKO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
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
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SYUKA_SOKO()
                    'Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    '
                    Call SUB_KEY_CLR()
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
            If FNC_KEY_CHK() Then
                '
                'If Not TXT_SYUKA_SOKO.Text = "" Then
                D_SQL = "SPC_CU_F101_FND3 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_HIN_NAME)
                '
                D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
                D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
                '
                If D_DAT_CNT <> 0 Then
                    Call FNC_LST_SET()
                    '
                Else
                    Call FNC_LST_NOT()
                End If
                'Else
                '    Call FNC_LST_NOT()
                'End If
                '
            End If
            '
            'KEYを保存
            Call SUB_KEY_ADD()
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
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value = Utl_COM.FNC_CNV_NUL(.Item("ORDER_HIKI_TURN"), Nothing)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_JYUCYU_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("JYUCYU_NO"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_JYUCYU_GYONO).Value = Utl_COM.FNC_CNV_NUL(.Item("JYUCYU_GYONO"), Nothing)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_SOKO).Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO_NAME"), "")
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_HINCD).Value = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SIZE).Value = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_COLOR).Value = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                    'SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("HIN_NAME"), "")
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_JYUCYU_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("JYUCYU_DAY"), Nothing), "yy/MM/dd")
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TOKUI_CD).Value = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TOKUI_CD2).Value = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD_2"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TOKUI_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_NAME"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NONYU_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("NONYU_NAME"), "")
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TANCD).Value = Utl_COM.FNC_CNV_NUL(.Item("TANCD"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_TAN_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("TAN_NAME"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SURYO).Value = Utl_COM.FNC_CNV_NUL(.Item("SURYO"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_AMOUNT).Value = Utl_COM.FNC_CNV_NUL(.Item("AMOUNT"), Nothing)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("SYUKA_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NOHIN_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("NOHIN_DAY"), Nothing), "yy/MM/dd")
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

            TXT_SYUKA_SOKO.Focus()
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

#Region "KEYチェック"

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD()
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
    End Sub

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
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_CHK()
        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO, Me.TXT_SYUKA_SOKO.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_HINCD, Me.TXT_HINCD.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SIZE, Me.TXT_SIZE.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_COLOR, Me.TXT_COLOR.Text)Then
            Return True
        Else
            Return False
        End If
    End Function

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
        Call SUB_SHT_KEY_CLR()
    End Sub

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <param name="P1">ID</param>
    ''' <param name="P2">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_ADD(ByVal P1 As Integer, ByVal P2 As String)
        D_SHT_KEY(P1) = Utl_COM.FNC_CNV_NUL(P2, "")
    End Sub

    ''' <summary>
    ''' キー変更チェック
    ''' </summary>
    ''' <param name="P1">ID</param>
    ''' <param name="P2">テキスト</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_SHT_KEY_CHK(ByVal P1 As Integer, ByVal P2 As String) As Boolean
        If D_SHT_KEY(P1).Equals(Utl_COM.FNC_CNV_NUL(P2, "")) Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' キーのクリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_CLR()
        Dim D_IDX As Integer = 0
        '
        '初期化
        ReDim D_SHT_KEY(System.Enum.GetNames(GetType(D_SHT_CEL_IDX)).Length - 1)
        For D_IDX = 0 To System.Enum.GetNames(GetType(D_SHT_CEL_IDX)).Length - 1 Step 1
            D_SHT_KEY(D_IDX) = ""
        Next
    End Sub

    ''' <summary>
    ''' キー変更チェック(主キー)
    ''' </summary>
    ''' <param name="P1">現在の行インデックス</param>
    ''' <returns>T:どれかひとつでも変更有 F:変更なし</returns>
    ''' <remarks></remarks>
    Private Function FNC_SHT_KEY_CHK(ByVal P1 As Long) As Boolean
        If FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, SHT_明細.Rows(P1).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value) Then
            Return True
        Else
            Return False
        End If
    End Function

   

#End Region

#Region "商品マスタ"

    ' ''' <summary>
    ' ''' 商品コード参照
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_REF_HINCD()


    'End Sub

#End Region

#Region "倉庫マスタ参照"

    ''' <summary>
    ''' 出荷先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_SYUKA_SOKO()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                  Utl_COM.FNC_UPD_USR & "," & _
                                  Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO)
            If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_SOKO, DSP_SYUKA_SOKO_NAME, D_SQL) Then
                'Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
        End If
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

#End Region

End Class