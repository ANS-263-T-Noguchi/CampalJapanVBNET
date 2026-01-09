'****************************************************************************************************
'*
'* Summary         : セット品マスタメンテナンス
'*
'* Create Date     : 2016/04/21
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

''' <summary>
''' セット品マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M103_I01
    Implements Common.IntCmnFrm

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        TXT_APPLICATION_DAY
        TXT_HINCD_CHILD
    End Enum



    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M103_I01"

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
    Private D_PRG_VER As String = "Ver.2016.07.11"

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SHT_KEY As String()

    Private Enum D_SHT_CEL_IDX As Integer
        CEL_HINCD
        CEL_SIZE
        CEL_COLOR
        CEL_HIN_NAME
        CEL_SIZE_NAME
        CEL_COLOR_NAME
        CEL_KOSEI_SU
        CEL_GENKA_UNIT_PRICE
        CEL_HANBAI_UNIT_PRICE
        CEL_BIKO
    End Enum

    Private Const C_CEL_HINCD As String = "TXT_HINCD_CHILD"
    Private Const C_CEL_SIZE As String = "TXT_SIZE_CHILD"
    Private Const C_CEL_COLOR As String = "TXT_COLOR_CHILD"
    Private Const C_CEL_HIN_NAME As String = "DSP_HIN_NAME"
    Private Const C_CEL_SIZE_NAME As String = "DSP_SIZE_NAME_CHILD"
    Private Const C_CEL_COLOR_NAME As String = "DSP_COLOR_NAME_CHILD"
    Private Const C_CEL_KOSEI_SU As String = "TXT_KOSEI_SU"
    Private Const C_CEL_GENKA_UNIT_PRICE As String = "DSP_GENKA_UNIT_PRICE_CHILD"
    Private Const C_CEL_HANBAI_UNIT_PRICE As String = "DSP_HANBAI_UNIT_PRICE_CHILD"
    Private Const C_CEL_BIKO As String = "TXT_BIKO_CHILD"

    ''' <summary>
    ''' CSV出力ファイル名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_CSV_FIL_NME As String = "セット品マスタ"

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
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name ', TXT_APPLICATION_DAY.Name
                    Call FNC_KEY_REF()
                Case TXT_APPLICATION_DAY.Name
                    Call SUB_SHT_CAL()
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

#Region "Event Code (MultiRow)"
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
                Case C_CEL_HINCD
                    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_HINCD, SHT_明細.Rows(e.RowIndex).Item(e.CellName).Value)
                Case C_CEL_SIZE
                    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_SIZE, SHT_明細.Rows(e.RowIndex).Item(e.CellName).Value)
                Case C_CEL_COLOR
                    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_COLOR, SHT_明細.Rows(e.RowIndex).Item(e.CellName).Value)
                Case C_CEL_KOSEI_SU
                    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_KOSEI_SU, SHT_明細.Rows(e.RowIndex).Item(e.CellName).Value)

                Case Else
                    '----------------------------------------------------------------------------
            End Select
            'SUB_BTN_CTL()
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
                        Case C_CEL_HINCD, C_CEL_SIZE, C_CEL_COLOR
                            Call SUB_REF_M101_CHILD(e.RowIndex)
                        Case C_CEL_KOSEI_SU
                            Call SUB_SHT_CAL()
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
            Call FNC_CMD_CSV()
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
            Call SUB_SHT_KEY_CLR()
            '
            Call Utl_Err.FNC_FID_INT()
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.TXT_HINCD.Focus()
            '
            '
            '項目クリア
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            'コンボボックス初期値設定
            Call Utl_COM.FNC_CMB_SET(Me)
            '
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
            TXT_HINCD, TXT_SIZE, TXT_COLOR, TXT_APPLICATION_DAY _
                        }

        '
        RemoveHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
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
            TXT_HINCD, TXT_SIZE, TXT_COLOR, TXT_APPLICATION_DAY _
                        }
        '
        AddHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        AddHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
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
            '
            '初期表示は本日処理日
            TXT_APPLICATION_DAY.Value = UTL_MST.FNC_REF_S001_001()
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
    ''' <param name="OP1">明細描画を中断するか</param>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT(Optional ByVal OP1 As Boolean = True)
        Try
            '----------------------------------------------
            ' 明細の描画を中断する
            '----------------------------------------------
            If OP1 Then SHT_明細.SuspendLayout()

            Call SUB_SHT_CLR(SHT_明細)
            SHT_明細.RowCount = 1
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '----------------------------------------------
            ' 明細の描画を再開する
            '----------------------------------------------
            If OP1 Then SHT_明細.ResumeLayout()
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
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_SHT_KEY_CLR()
                    '
                Case "U"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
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
                        .Item(10).Enabled = True
                        '
                        .Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    End With

                    Call SUB_KEY_CLR()
                    Call SUB_SHT_KEY_CLR()
                    '
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            Me.TXT_HINCD.Focus()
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
        Dim D_STS As Boolean = False
        '
        Try
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            ''------------------------------------------------------------------
            ''KEY空欄チェック
            ''------------------------------------------------------------------
            If TXT_HINCD.Text.Trim().Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            '
            '------------------------------------------------------------------
            ' 新規・更新時必須入力チェック
            '------------------------------------------------------------------
            If Not D_MOD.Equals("D") Then
                For D_IDX = 0 To SHT_明細.Rows.Count - 1 Step 1
                    If Not Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_HINCD).Value, "") = "" Then
                        D_STS = True
                        Exit For
                    End If
                Next
                '
                If Not D_STS Then
                    Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(0).Cells(C_CEL_HINCD), Nothing, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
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
        Dim D_CNT As Integer = 0
        Dim D_SQL_DTL(5) As String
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
                    D_SQL = "SPC_CC_M103_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '------------------------------------------------
                    ' 親項目
                    '------------------------------------------------
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," 
                    '
                    '------------------------------------------------
                    ' 子項目
                    '------------------------------------------------
                    For D_IDX = 0 To SHT_明細.Rows.Count - 1 Step 1
                        If Not Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_HINCD).Value, "") = "" Then
                            D_SQL_DTL(0) = D_SQL_DTL(0) & FNC_STR_TRM((D_IDX + 1).ToString, 4)
                            D_SQL_DTL(1) = D_SQL_DTL(1) & FNC_STR_TRM(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_HINCD).Value, ""), 6)
                            D_SQL_DTL(2) = D_SQL_DTL(2) & FNC_STR_TRM(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_SIZE).Value, ""), 2)
                            D_SQL_DTL(3) = D_SQL_DTL(3) & FNC_STR_TRM(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_COLOR).Value, ""), 2)
                            D_SQL_DTL(4) = D_SQL_DTL(4) & FNC_STR_TRM(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_KOSEI_SU).Value, ""), 20)
                            D_SQL_DTL(5) = D_SQL_DTL(5) & FNC_STR_TRM(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Cells(C_CEL_BIKO).Value, ""), 60)
                            '
                            D_CNT = D_CNT + 1
                        End If
                    Next
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(D_CNT) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(0)) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(1)) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(2)) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(3)) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(4)) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SQL_DTL(5))
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CC_M103_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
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
                    With D_TBL.Rows(I)
                        Select Case D_TBL.Rows(I).Item("id")
                            Case "9999" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_HINCD.Focus()
                                '
                            Case "1", "1001"
                                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, .Item("message"))
                                TXT_HINCD.Focus()
                                '
                            Case "2"
                                Call Utl_Err.FNC_ERR_ADD(TXT_APPLICATION_DAY, LBL_APPLICATION_DAY, .Item("message"))
                                TXT_APPLICATION_DAY.Focus()
                            Case "2001"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_HINCD), Nothing, .Item("message"))
                            Case "2002"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_SIZE), Nothing, .Item("message"))
                            Case "2003"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_COLOR), Nothing, .Item("message"))
                            Case "2004"
                                Call Utl_Err.FNC_ERR_ADD(SHT_明細.Rows(Val(.Item("row"))).Cells(C_CEL_KOSEI_SU), Nothing, .Item("message"))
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
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call FNC_MRS_INT()
                Call SUB_KEY_CLR()
                Call SUB_SHT_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT() '20160906
                Call SUB_KEY_CLR()
                Call SUB_SHT_KEY_CLR()
                'Call FNC_KEY_REF() 20160906
                '
            ElseIf D_MOD.Equals("D") Then
                Call SUB_KEY_CLR()
                Call SUB_SHT_KEY_CLR()
                Call FNC_KEY_REF()
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
            End If
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '            '
            TXT_HINCD.Focus() : TXT_HINCD.SelectAll()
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
    ''' CSV作成
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_CSV()
        Dim D_SAV_SQL As String = ""
        Dim D_STS As Boolean = True
        Dim D_TBL As New DataTable
        '
        Try
            '------------------------------------------------
            'エラー初期化
            '------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            '全部の商品のCSVを出力するので、制御しない
            ''------------------------------------------------
            ''エラーチェック
            ''------------------------------------------------
            'If TXT_HINCD.Text.Trim().Equals("") Then
            '    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, CNS_COM.C_MSG_MST_INP)
            '    D_STS = False
            'End If
            ''
            ''------------------------------------------------
            '' 商品コードが入力されている場合
            ''------------------------------------------------
            'If Not D_STS Then
            '    STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            '    Call Utl_Err.FNC_SHW_ERR(Me)
            '    GoTo EXIT_SUB
            'Else
            '------------------------------------------------
            '- SQLを設定
            '------------------------------------------------
            D_SQL = "SPC_CC_M103_INQ2 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY)
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

            '------------------------------------------------
            '- CSVファイルを出力する
            '------------------------------------------------
            If D_TBL.Rows.Count > 0 Then
                Call Common.UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, D_TBL, Common.Utl_COM.FNC_CNV_FIL_NAM(C_CSV_FIL_NME))
            Else
                MessageBox.Show("対象データが存在しません！", "確認", MessageBoxButtons.OK)
            End If
            '
            '------------------------------------------------
            'End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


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
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    If Not D_MOD = "A" Then
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
                Case Else
                    'SHT
                    If TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcNumberEditingControl OrElse _
                       TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcTextBoxEditingControl Then
                        Select Case SHT_明細.CurrentCellPosition.CellName
                            Case C_CEL_HINCD, C_CEL_SIZE, C_CEL_COLOR
                                STT_MSG.Panels(1).Text = ""
                                D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                                D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_CHILD, D_SQL, False, Me.Name)
                                CType(D_FRM, frm_CC_M101_F01).SET_KBN = "0"
                            Case Else
                                STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                GoTo EXIT_SUB
                        End Select
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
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
        Dim D_FRM As frm_CC_M101_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CC_M101_FND1 " & _
                 Utl_COM.FNC_UPD_USR & ","
            D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
            CType(D_FRM, frm_CC_M101_F01).SET_KBN = "1"
            '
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
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_HINCD_CHILD
                    SHT_明細.EndEdit()
                    Try
                        SHT_明細.SuspendLayout()
                        '
                        With SHT_明細.Rows(SHT_明細.CurrentCellPosition.RowIndex)
                            .Cells(C_CEL_HINCD).Value = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                            .Cells(C_CEL_SIZE).Value = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                            .Cells(C_CEL_COLOR).Value = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                            '
                            Select Case SHT_明細.CurrentCellPosition.CellName
                                Case C_CEL_HINCD
                                    SHT_明細.EditingControl.Text = SHT_明細.Rows(SHT_明細.CurrentCell.RowIndex).Item(C_CEL_HINCD).Value
                                Case C_CEL_SIZE
                                    SHT_明細.EditingControl.Text = SHT_明細.Rows(SHT_明細.CurrentCell.RowIndex).Item(C_CEL_SIZE).Value
                                Case C_CEL_COLOR
                                    SHT_明細.EditingControl.Text = SHT_明細.Rows(SHT_明細.CurrentCell.RowIndex).Item(C_CEL_COLOR).Value
                            End Select
                            '
                            Call SUB_SHT_KEY_CLR()
                            Call SUB_REF_M101_CHILD(SHT_明細.CurrentCellPosition.RowIndex)
                        End With
                    Catch ex As Exception
                        Throw ex
                    Finally
                        SHT_明細.ResumeLayout()
                    End Try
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

                    '--------------------------------------
                    'ヘッダー情報(親品目)
                    '--------------------------------------
                    DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    DSP_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                    DSP_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")
                    DSP_GENKA_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENKA_UNIT_PRICE"), ""))
                    DSP_HANBAI_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HANBAI_UNIT_PRICE"), ""))
                    '
                    '--------------------------------------
                    '明細情報(子品目)
                    '--------------------------------------
                    Call FNC_SET_LST(P1)
                    '--------------------------------------
                    'フッター情報
                    '--------------------------------------
                    'TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                    '---------------------------------------------------------------------------------------
                    '
                    '--------------------------------------
                    '削除フラグ表示
                    '--------------------------------------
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
                '    MessageBox.Show("得意先区分:" & TXT_HINCD.Text & "開始日付:" & TXT_APPLICATION_DAY.Text & "の販売掛率は存在しません。", _
                '                    "確認", MessageBoxButtons.OK)
                '    Me.TXT_APPLICATION_DAY.Focus() : Me.TXT_APPLICATION_DAY.SelectAll()
                'End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                SUB_KEY_ADD()
                '
                Call FNC_SCR_INT()
                Call FNC_MRS_INT()
                '
                'KEYを呼び出し
                TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_HINCD), "").ToString
                TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_SIZE), "").ToString
                TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_COLOR), "").ToString
                TXT_APPLICATION_DAY.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_APPLICATION_DAY), "").ToString
                '
                '--------------------------------------
                'マスタのデータをチェックする
                '--------------------------------------
                Call SUB_REF_M101_PARENT()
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
            Call FNC_MRS_INT(False)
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
                SHT_明細.RowCount = P1.Rows.Count + 1 '次の行も追加
                '
                '----------------------------------------------
                '- 明細をセット 
                '----------------------------------------------
                For I = 0 To P1.Rows.Count - 1 Step 1
                    '------------------------------------------------------------------------------------------------------------------
                    '- 項目参照 
                    '------------------------------------------------------------------------------------------------------------------
                    'SHT_明細.Rows(I).Cells("DSP_NO").Value = Val(I + 1)
                    '
                    'D_IDX = Val(D_TBL.Rows(I).Item("HINCD_CHILD"))

                    SHT_明細.Rows(I).Cells(C_CEL_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("HINCD_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("SIZE_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("COLOR_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_KOSEI_SU).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("KOSEI_SU_CHILD"), "")
                    '
                    SHT_明細.Rows(I).Cells(C_CEL_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("NAME_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_SIZE_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("SIZE_NAME_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_COLOR_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("COLOR_NAME_CHILD"), "")
                    SHT_明細.Rows(I).Cells(C_CEL_GENKA_UNIT_PRICE).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("GENKA_UNIT_PRICE_CHILD"), Nothing)
                    SHT_明細.Rows(I).Cells(C_CEL_HANBAI_UNIT_PRICE).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("HANBAI_UNIT_PRICE_CHILD"), Nothing)
                    SHT_明細.Rows(I).Cells(C_CEL_BIKO).Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("BIKO_CHILD"), Nothing)
                    '------------------------------------------------------------------------------------------------------------------
                Next
                '
            Else
                '----------------------------------------------
                '行が存在しない場合、表示しない
                '----------------------------------------------
            End If

            Call SUB_SHT_CAL()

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
            If FNC_KEY_CHK() Then
                '
                '------------------------------------------------
                'エラー初期化
                '------------------------------------------------
                STT_MSG.Panels(0).Width = 0
                STT_MSG.Panels(1).Text = ""
                Call Utl_Err.FNC_ERR_INT()
                '
                '------------------------------------------------
                ' 商品コードが入力されている場合
                '------------------------------------------------
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "") = "" Then

                    '------------------------------------------------
                    '- 明細を取得する
                    '------------------------------------------------
                    D_SQL = "SPC_CC_M103_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY)
                    '
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

                    Call FNC_SET_DAT(D_TBL, 0)
                    '------------------------------------------------
                End If

            End If
            '
            '------------------------------------------------
            'KEYを保存
            '------------------------------------------------
            SUB_KEY_ADD()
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
    ''' <returns>T:変更有 F:変更なし</returns>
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
    ''' <returns>T:どれかひとつでも変更有 F:変更なし</returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_CHK() As Boolean
        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text) OrElse _
           FNC_KEY_CHK(D_RCV_LST_IDX.TXT_APPLICATION_DAY, TXT_APPLICATION_DAY.Text) Then
            Return True
        Else
            Return False
        End If
    End Function

    ''' <summary>
    ''' キー変更チェック(主キー)
    ''' </summary>
    ''' <param name="P1">現在の行インデックス</param>
    ''' <returns>T:どれかひとつでも変更有 F:変更なし</returns>
    ''' <remarks></remarks>
    Private Function FNC_SHT_KEY_CHK(ByVal P1 As Long) As Boolean
        If FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.CEL_HINCD, SHT_明細.Rows(P1).Cells(C_CEL_HINCD).Value) OrElse _
           FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.CEL_SIZE, SHT_明細.Rows(P1).Cells(C_CEL_SIZE).Value) OrElse _
           FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.CEL_COLOR, SHT_明細.Rows(P1).Cells(C_CEL_COLOR).Value) Then
            Return True
        Else
            Return False
        End If
    End Function

    ''' <summary>
    ''' キーの追加(主キー)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD()
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
        '
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_APPLICATION_DAY, TXT_APPLICATION_DAY.Text)
    End Sub

    ''' <summary>
    ''' キーの追加(主キー)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_ADD(ByVal P1 As Long)
        Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_HINCD, SHT_明細.Rows(P1).Cells(C_CEL_HINCD).Value)
        Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_SIZE, SHT_明細.Rows(P1).Cells(C_CEL_SIZE).Value)
        Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.CEL_COLOR, SHT_明細.Rows(P1).Cells(C_CEL_COLOR).Value)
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

    ' シートフォーマットエラー回避
    Private Sub SHT_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_明細.DataError
        e.Cancel = True
        'Call Utl_COM.FNC_ERR_RTN(e.Exception)
    End Sub

    ''' <summary>
    ''' 一行だけクリアする
    ''' </summary>
    ''' <param name="P1">現在の行インデックス</param>
    ''' <param name="OP1">T:すべての項目をクリアする F:名称類のみクリアする(Def：F)</param>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_ROW_CLR(ByVal P1 As Long, Optional ByVal OP1 As Boolean = False)
        Try
            'Call SUB_RMV_EVT()
            '
            With SHT_明細.Rows(P1)
                '----------------------------------------------
                '明細すべてをクリアする
                '----------------------------------------------
                If OP1 Then
                    .Item(C_CEL_HINCD).Value = ""
                    .Item(C_CEL_SIZE).Value = ""
                    .Item(C_CEL_COLOR).Value = ""
                    .Item(C_CEL_KOSEI_SU).Value = ""
                End If
                '
                .Item(C_CEL_HIN_NAME).Value = ""
                .Item(C_CEL_SIZE_NAME).Value = ""
                .Item(C_CEL_COLOR_NAME).Value = ""
                .Item(C_CEL_GENKA_UNIT_PRICE).Value = ""
                .Item(C_CEL_HANBAI_UNIT_PRICE).Value = ""
                .Item(C_CEL_BIKO).Value = ""
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'Call SUB_ADD_EVT()
        End Try
    End Sub
    '
    ''' <summary>
    ''' 計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_CAL()
        Dim D_IDX As Integer = 0
        Try
            Dim D_CAL_GENKA As Decimal = 0
            Dim D_CAL_KAMISHIRO As Decimal = 0
            '
            '------------------------------------
            ' 初期化
            '------------------------------------
            DSP_TOTAL_GENKA.Clear()
            DSP_TOTAL_KAMISHIRO.Clear()
            '
            '------------------------------------
            ' 各行の計算
            '------------------------------------
            For D_IDX = 0 To SHT_明細.Rows.Count - 1 Step 1

                D_CAL_GENKA = D_CAL_GENKA + _
                              (Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Item(C_CEL_GENKA_UNIT_PRICE).Value, 0) * _
                               Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Item(C_CEL_KOSEI_SU).Value, 0))
                D_CAL_KAMISHIRO = D_CAL_KAMISHIRO + _
                                  (Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Item(C_CEL_HANBAI_UNIT_PRICE).Value, 0) * _
                                   Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(D_IDX).Item(C_CEL_KOSEI_SU).Value, 0))
            Next
            '
            '------------------------------------
            ' 計算した金額を表示する
            '------------------------------------
            DSP_TOTAL_GENKA.Value = D_CAL_GENKA
            DSP_TOTAL_KAMISHIRO.Value = D_CAL_KAMISHIRO
            '
            '
        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "マスタ参照"

    ''' <summary>
    ''' マスタ参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_M101_PARENT()
        Dim D_TBL As New DataTable
        Try
            'If FNC_KEY_CHK() Then
            D_TBL = FNC_REF_M101(TXT_HINCD.Text, TXT_SIZE.Text, TXT_COLOR.Text, 0)
            If Not IsNothing(D_TBL) Then
                If D_TBL.Rows.Count > 0 Then
                    '---------------------------------------------
                    ' 親商品はセット商品区分=1のみ入力可能
                    '---------------------------------------------
                    If (Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SET_KBN"), "") = "1") Then

                        DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                        DSP_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                        DSP_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")
                        DSP_GENKA_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENKA_UNIT_PRICE"), ""))
                        DSP_HANBAI_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HANBAI_UNIT_PRICE"), ""))
                    Else
                        '---------------------------------------------
                        '親商品ではない場合
                        '---------------------------------------------
                        MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品でないため入力できません。", _
                                        "確認", MessageBoxButtons.OK)
                    End If
                Else
                    'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                    If Not (TXT_HINCD.Text.Equals("")) AndAlso _
                       Not (TXT_SIZE.Text.Equals("")) AndAlso _
                       Not (TXT_COLOR.Text.Equals("")) Then
                        MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "は存在しません。", _
                                                          "確認", MessageBoxButtons.OK)
                    End If
                    '
                    DSP_NAME.Text = ""
                    DSP_SIZE_NAME.Text = ""
                    DSP_COLOR_NAME.Text = ""
                    DSP_GENKA_UNIT_PRICE.Text = ""
                    DSP_HANBAI_UNIT_PRICE.Text = ""
                    '
                End If
            Else
                'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                If Not (TXT_HINCD.Text.Equals("")) AndAlso _
                   Not (TXT_SIZE.Text.Equals("")) AndAlso _
                   Not (TXT_COLOR.Text.Equals("")) Then
                    MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "は存在しません。", _
                                                   "確認", MessageBoxButtons.OK)
                End If
                '
                DSP_NAME.Text = ""
                DSP_SIZE_NAME.Text = ""
                DSP_COLOR_NAME.Text = ""
                DSP_GENKA_UNIT_PRICE.Text = ""
                DSP_HANBAI_UNIT_PRICE.Text = ""
            End If
            ''
            '    Call SUB_KEY_ADD()
            'End If
        Catch ex As Exception
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub
    ''' <summary>
    ''' 商品マスタ(子商品)
    ''' </summary>
    ''' <param name="P1">現在の行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_M101_CHILD(ByVal P1 As Long)
        Dim D_TBL As New DataTable
        Try
            If FNC_SHT_KEY_CHK(P1) Then
                '
                D_TBL = FNC_REF_M101(SHT_明細.Rows(P1).Cells(C_CEL_HINCD).Value, _
                                     SHT_明細.Rows(P1).Cells(C_CEL_SIZE).Value, _
                                     SHT_明細.Rows(P1).Cells(C_CEL_COLOR).Value, _
                                     1)
                '
                If Not IsNothing(D_TBL) Then
                    If D_TBL.Rows.Count > 0 Then
                        '---------------------------------------------
                        ' 子商品はセット商品区分=0のみ入力可能
                        '---------------------------------------------
                        If (Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SET_KBN"), "") = "0") Then
                            With SHT_明細.Rows(P1)
                                SHT_明細.Rows(P1).Cells(C_CEL_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                                SHT_明細.Rows(P1).Cells(C_CEL_SIZE_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                                SHT_明細.Rows(P1).Cells(C_CEL_COLOR_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")
                                SHT_明細.Rows(P1).Cells(C_CEL_GENKA_UNIT_PRICE).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENKA_UNIT_PRICE"), "")
                                SHT_明細.Rows(P1).Cells(C_CEL_HANBAI_UNIT_PRICE).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HANBAI_UNIT_PRICE"), "")
                            End With
                        Else
                            '子商品ではない場合
                            MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & _
                                            "の商品はセット品のため入力できません。", _
                                            "確認", MessageBoxButtons.OK)
                            Call SUB_SHT_ROW_CLR(P1)
                        End If
                    Else
                        'クリア
                        Call SUB_SHT_ROW_CLR(P1)
                    End If
                Else
                    'クリア
                    Call SUB_SHT_ROW_CLR(P1)
                End If
                '
                '金額計算
                Call SUB_SHT_CAL()
                '
                'キー追加
                Call SUB_SHT_KEY_ADD(P1)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub

    ''' <summary>
    ''' マスタの参照
    ''' </summary>
    ''' <param name="P1">商品コード</param>
    ''' <param name="P2">サイズ</param>
    ''' <param name="P3">色</param>
    ''' <param name="P4">0:親品番 1:子品番</param>
    ''' <param name="OP1">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_M101(ByRef P1 As String, ByRef P2 As String, ByRef P3 As String, _
                                  ByVal P4 As Integer, _
                                  Optional ByVal OP1 As Boolean = False _
                                  ) As DataTable
        Dim D_SQL As String = ""
        Dim D_RTN As New DataTable
        Try
            '----------------------------------------------
            '商品コードが未入力の場合は、SQLを呼出しない
            '----------------------------------------------
            If Not Utl_COM.FNC_CNV_NUL(P1, "").Equals("") Then
                D_SQL = "SPC_CC_M101_INQ3 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P3) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P4) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY) & "," & _
                        IIf(OP1, 1, 0)
                '
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_RTN = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
            End If
        Catch ex As Exception
            Throw ex
        Finally
            If IsNothing(D_RTN) Then
                D_RTN = Nothing
            End If
        End Try
EXIT_FNC:
        Return D_RTN
    End Function



#End Region

#Region "文字列固定長変換"

    ''' <summary>
    ''' 文字列固定長変換
    ''' </summary>
    ''' <param name="P1">対象文字列</param>
    ''' <param name="P2">文字列の長さ</param>
    ''' <returns>変換された文字列（固定長）</returns>
    ''' <remarks></remarks>
    Private Function FNC_STR_TRM(ByVal P1 As String, ByVal P2 As Integer) As String
        Dim D_STR As String
        D_STR = Space(P2) & P1
        Return D_STR.Substring(D_STR.Length - P2, P2)
    End Function

#End Region


End Class