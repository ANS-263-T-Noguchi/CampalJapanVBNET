'****************************************************************************************************
'*
'* Summary         : 請求締更新
'*
'* Create Date     : 2016/07/08
'* Author          : M.Togashi
'*
'* Last Update     :2023/05/17
'* Updater         :ANS Kimura
'* Updated Contents:インボイス対応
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
''' 請求締更新
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_UK201_U01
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

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_SHIME_DAY
        CMB_SHIME_KBN
        '
        TXT_SEIKYU_CD_FR
        TXT_SEIKYU_CD2_FR
        TXT_SEIKYU_CD_TO
        TXT_SEIKYU_CD2_TO
        TXT_SEIKYU_DAY
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_UK201_U01"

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
    ''' カウント
    ''' </summary>
    ''' <remarks></remarks>
    Private D_CNT As Long


    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_KEY As String()

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2023.05.17"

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
        DSP_SEIKYU_CD
        DSP_SEIKYU_CD_2
        DSP_SEIKYU_NAME
        DSP_PRE_SHIME_DAY
        DSP_PRE_SEIKYU_NO
        DSP_SHIME_DAY
        DSP_SEIKYU_NO
        DSP_NEW_SHIME_DAY
        DSP_NEW_SEIKYU_NO

        CEL_RELEASE
        CEL_UPDATE
    End Enum

#Region "セルアイテム名"

    Const C_CEL_DSP_NO As String = "DSP_NO"

    Const C_CEL_DSP_SEIKYU_CD As String = "DSP_SEIKYU_CD"
    Const C_CEL_DSP_SEIKYU_CD_2 As String = "DSP_SEIKYU_CD_2"
    Const C_CEL_DSP_SEIKYU_NAME As String = "DSP_SEIKYU_NAME"
    Const C_CEL_DSP_ZEN_SHIME_DAY As String = "DSP_ZEN_SHIME_DAY"
    Const C_CEL_DSP_ZEN_SEIKYU_NO As String = "DSP_ZEN_SEIKYU_NO"
    Const C_CEL_DSP_SHIME_DAY As String = "DSP_SHIME_DAY"
    Const C_CEL_DSP_SEIKYU_NO As String = "DSP_SEIKYU_NO"
    Const C_CEL_DSP_NEW_SHIME_DAY As String = "DSP_NEW_SHIME_DAY"
    Const C_CEL_DSP_NEW_SEIKYU_NO As String = "DSP_NEW_SEIKYU_NO"
    Const C_CEL_CEL_RELEASE As String = "CEL_RELEASE"
    Const C_CEL_CEL_UPDATE As String = "CEL_UPDATE"
    Const C_CEL_DSP_SHIME_KBN As String = "DSP_SHIME_KBN"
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
                'Case TXT_TANCD.Name
                '    Call SUB_REF_TANCD()
                'Case TXT_SYUKA_SOKO.Name
                '    Call SUB_REF_SYUKA_SOKO()

                Case Me.TXT_SHIME_DAY.Name, CMB_SHIME_KBN.Name
                    Call SUB_CHG_SHIME()
                    '
                Case TXT_SEIKYU_DAY.Name
                    If UTL_MST.FNC_CHK_EIG_DAY(TXT_SEIKYU_DAY, LBL_SEIKYU_DAY.Text) Then
                        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_DAY, TXT_SEIKYU_DAY.Text)
                    Else
                        'KEYを呼び出し
                    End If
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
                'Case C_CEL_TXT_ORDER_HIKI_TURN
                '    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, _
                '                         SHT_明細.Rows(e.RowIndex).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value)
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
    ''' <summary>
    ''' CellContent ButtonClick
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellContentButtonClick(sender As Object, e As CellEventArgs) Handles SHT_明細.CellContentButtonClick
        'ボタンクリック時の処理
        If e.Scope = CellScope.Row Then
            'Select Case SHT_明細.Rows(e.RowIndex).Cells(e.CellName).Value
            '    Case "個別請求"
            '        Call FNC_CMD_EXEC2(0)
            '    Case "請求取消"
            '        Call FNC_CMD_EXEC2(1)
            'End Select
            Select Case e.CellName
                Case C_CEL_CEL_UPDATE   '個別請求
                    Call FNC_CMD_EXE2()
                Case C_CEL_CEL_RELEASE  '請求取消
                    Call FNC_CMD_EXE3()
            End Select
        End If
    End Sub

    ''' <summary>
    ''' CellContent Click
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellContentDoubleClick(sender As Object, e As CellEventArgs) Handles SHT_明細.CellContentDoubleClick
        Dim D_Code As String = ""
        '
        Try
            'Call FNC_LST_RTN()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (Button)"

    ''' <summary>
    ''' 参照ボタンイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_REF_Click(sender As Object, e As EventArgs)
        Call FNC_KEY_REF(0)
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
            Call FNC_KEY_REF(0)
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
            Call Utl_Err.FNC_FID_INT()
            ''
            ImeMode = ImeMode.Off
            ''
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            '--------------------------------------------------------
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            '
            '--------------------------------------------------------
            ' 初期値を設定
            '--------------------------------------------------------
            ' 処理日
            '--------------------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            '--------------------------------------------------------
            ' 項目を変数にリンク
            '--------------------------------------------------------
            Call SUB_INT_EDT()

            '--------------------------------------------------------
            '- 検索条件部クリア
            '--------------------------------------------------------
            Call FNC_SCR_INT()
            Call FNC_MRS_INT()
            '--------------------------------------------------------
            'モードセット
            '--------------------------------------------------------
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            '--------------------------------------------------------
            'ファンクションキーセット
            '--------------------------------------------------------

            '--------------------------------------------------------
            ' 今回締日　=　売掛処理年月(CC_S101.CNT_CD=901)を初期値に
            '--------------------------------------------------------
            Me.TXT_SHIME_DAY.Value = D_S001_901

            '--------------------------------------------------------
            'キー変数の初期化
            '--------------------------------------------------------
            Call SUB_KEY_CLR()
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
            TXT_SHIME_DAY, TXT_SEIKYU_DAY, CMB_SHIME_KBN, _
            TXT_SEIKYU_CD_FR, TXT_SEIKYU_CD_2_FR, _
            TXT_SEIKYU_CD_TO, TXT_SEIKYU_CD_2_TO _
            }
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
        '
        RemoveHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
        '
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        '
        RemoveHandler BTN_REF.Click, AddressOf BTN_REF_Click
        RemoveHandler CMB_SHIME_KBN.GotFocus, AddressOf CMB_GotFocus
        'RemoveHandler CMB_SHIME_KBN.SelectedValueChanged, AddressOf CMB_SHIME_KBN_SelectedValueChanged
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
        Dim D_IDX As Integer = 0
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        '
        AddHandler BTN_REF.Click, AddressOf BTN_REF_Click
        AddHandler CMB_SHIME_KBN.GotFocus, AddressOf CMB_GotFocus
        'AddHandler CMB_SHIME_KBN.SelectedValueChanged, AddressOf CMB_SHIME_KBN_SelectedValueChanged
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
            '--------------------------------------------------------
            ' エラークリア
            '--------------------------------------------------------
            Call Utl_Err.FNC_FID_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            '--------------------------------------------------------
            '- 検索条件部クリア
            '--------------------------------------------------------
            Call FNC_LST_CLR()
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            '
            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()
            '
            '--------------------------------------------------------
            'コンボボックス初期値設定
            '--------------------------------------------------------
            Call SUB_INT_CMB()            '
            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '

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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            Me.CMB_SHIME_KBN.IsSystemLibrary = True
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
            Me.TXT_SEIKYU_DAY.Focus() : Me.TXT_SHIME_DAY.SelectAll()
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
            If IsNothing(TXT_SHIME_DAY.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_SHIME_DAY, LBL_SHIME_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            If CMB_SHIME_KBN.SelectedIndex = -1 Then
                Call Utl_Err.FNC_ERR_ADD(CMB_SHIME_KBN, LBL_SEIKYU_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            If IsNothing(TXT_SEIKYU_DAY.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_DAY, LBL_SEIKYU_DAY, "請求締日を入力してください！")
                D_RTN = False
            Else
                '------------------------------------------
                ' 営業日かチェック
                '------------------------------------------
                If Not UTL_MST.FNC_CHK_M904_EIGYO(TXT_SEIKYU_DAY.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_DAY, LBL_SEIKYU_DAY, "入力された請求締日は、営業日ではありません。")
                    D_RTN = False
                End If
            End If
            '
            If SHT_明細.RowCount = 0 Then
                '------------------------------------------
                '明細がない場合
                '------------------------------------------
                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, CNS_COM.C_MSG_SRC_NOT)
                D_RTN = False
            Else
                '
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

    '    ''' <summary>
    '    ''' 画面入力値検査
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Function FNC_SCR_CHK2() As Boolean
    '        Dim D_RTN As Boolean = True
    '        Dim D_STS As Boolean = True
    '        Dim D_IDX As Integer = 0
    '        '
    '        Try
    '            '------------------------------------------------------------------
    '            ' エラー初期化
    '            '------------------------------------------------------------------
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            Call Utl_Err.FNC_ERR_INT()
    '            '
    '            '------------------------------------------------------------------
    '            ' 必須入力チェック
    '            '------------------------------------------------------------------
    '            If IsNothing(TXT_SHIME_DAY.Value) Then
    '                Call Utl_Err.FNC_ERR_ADD(TXT_SHIME_DAY, LBL_SHIME_DAY, CNS_COM.C_MSG_MST_INP)
    '                D_RTN = False
    '            End If
    '            If CMB_SHIME_KBN.SelectedIndex = -1 Then
    '                Call Utl_Err.FNC_ERR_ADD(CMB_SHIME_KBN, LBL_SEIKYU_DAY, CNS_COM.C_MSG_MST_INP)
    '                D_RTN = False
    '            End If

    '            'If IsNothing(TXT_SEIKYU_DAY.Value) Then
    '            '    Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_DAY, LBL_SEIKYU_DAY, "請求締日を入力してください！")
    '            '    D_RTN = False
    '            'Else
    '            '    '------------------------------------------
    '            '    ' 営業日かチェック
    '            '    '------------------------------------------
    '            '    If Not UTL_MST.FNC_CHK_M904_EIGYO(TXT_SEIKYU_DAY.Value) Then
    '            '        Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_DAY, LBL_SEIKYU_DAY, "入力された請求締日は、営業日ではありません。")
    '            '        D_RTN = False
    '            '    End If
    '            'End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_SCR_CHK2 = D_RTN
    '        Exit Function
    '    End Function
    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SHR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        'Dim D_STS As Boolean = False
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
            ' KEY空欄チェック
            '------------------------------------------------------------------

            '------------------------------------------------------------------
            ' 必須入力チェック
            '------------------------------------------------------------------
            If IsNothing(TXT_SHIME_DAY.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_SHIME_DAY, LBL_SHIME_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            If CMB_SHIME_KBN.SelectedIndex = -1 Then
                Call Utl_Err.FNC_ERR_ADD(CMB_SHIME_KBN, LBL_SEIKYU_DAY, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SHR_CHK = D_RTN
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
        Dim D_DTL_SEIKYU_CD As String = ""
        Dim D_DTL_SEIKYU_CD_2 As String = ""

        '
        Try
            Me.FNC_KEY.Focus() : Me.TXT_SHIME_DAY.Focus()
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
            D_SQL = "SPC_CU_F701_ACT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_TO) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2_TO) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIME_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(CMB_SHIME_KBN)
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
                            Case "9999", "1001" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()

                            Case Else
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()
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
            ''
            '正常終了
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            Call SUB_KEY_CLR()
            Call FNC_KEY_REF(0)
            '
            TXT_SHIME_DAY.Focus() : TXT_SHIME_DAY.SelectAll()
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

    Private Sub FNC_CMD_EXE2()
        Dim D_請求先CD As String = ""
        Dim D_請求先支店CD As String = ""
        Dim D_前回締日 As String = ""
        Dim D_今回締日 As String = ""
        Dim D_最新締日 As String = ""
        Dim D_今回請求NO As String = ""
        Dim D_最新請求NO As String = ""
        Dim D_PRM(4) As String
        '
        Dim D_DAT As New DataSet
        Dim D_SQL As String = ""
        '
        Try
            'Me.FNC_KEY.Focus() : Me.TXT_SHIME_DAY.Focus()
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If

            '----------------------------------------------------
            ' 個別請求更新
            '----------------------------------------------------
            If IsNothing(TXT_SEIKYU_DAY.Value) Then
                Call SUB_MSG_DSP(TXT_SEIKYU_DAY, "請求締日を入力してください！")
                GoTo EXIT_FUNCTION
            End If
            '
            D_請求先CD = SHT_明細.Rows(SHT_明細.CurrentRow.Index).Item(C_CEL_DSP_SEIKYU_CD).Value
            D_請求先支店CD = SHT_明細.Rows(SHT_明細.CurrentRow.Index).Item(C_CEL_DSP_SEIKYU_CD_2).Value
            '
            '確認
            If MsgBoxResult.No = MsgBox(CNS_COM.C_MSG_BAC_APT, MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "請求更新－確認") Then
                Call MsgBox("請求更新がキャンセルされました", MsgBoxStyle.Information, "中止")
                GoTo EXIT_FUNCTION
            End If
            '
            D_SQL = "SPC_CU_F701_ACT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先CD) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先支店CD) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先CD) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先支店CD) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIME_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(CMB_SHIME_KBN)
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            '
            If D_DAT.Tables(0).Rows.Count > 0 Then
                Call Utl_Err.FNC_FID_INT()
                Dim D_TBL As DataTable = D_DAT.Tables(0)
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(I)
                        Select Case .Item("id")
                            Case "9999"
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                            Case "1"
                                Call Utl_Err.FNC_ERR_ADD(TXT_SHIME_DAY, LBL_SHIME_DAY, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                            Case Else
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                        End Select
                    End With
                Next
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
                '
            Else
                '正常終了
                Call MsgBox(CNS_COM.C_MSG_CMD_CPT, MsgBoxStyle.Information, "確認")
                '
                STT_MSG.Panels(0).Width = 0
                STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT

                '再読込
                Call FNC_KEY_REF(0)

            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub


    Private Sub FNC_CMD_EXE3()
        Dim D_請求先CD As String = ""
        Dim D_請求先支店CD As String = ""
        Dim D_前回締日 As String = ""
        Dim D_今回締日 As String = ""
        Dim D_最新締日 As String = ""
        Dim D_今回請求NO As String = ""
        Dim D_最新請求NO As String = ""
        Dim D_PRM(4) As String
        '
        Dim D_DAT As New DataSet
        Dim D_SQL As String = ""
        '
        Try
            'Me.FNC_KEY.Focus() : Me.TXT_SHIME_DAY.Focus()
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            'If Not FNC_SCR_CHK2() Then
            '    STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            '    Call Utl_Err.FNC_SHW_ERR(Me)
            '    GoTo EXIT_FUNCTION
            'End If
            '
            '----------------------------------------------------
            ' 個別請求戻し
            '----------------------------------------------------
            With SHT_明細.Rows(SHT_明細.CurrentRow.Index)
                D_今回請求NO = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_SEIKYU_NO).Value, "")
                D_最新請求NO = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_NEW_SEIKYU_NO).Value, "")
                D_前回締日 = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_ZEN_SHIME_DAY).Value, Nothing)
                D_今回締日 = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_SHIME_DAY).Value, Nothing)
                D_最新締日 = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_NEW_SHIME_DAY).Value, Nothing)
                D_請求先CD = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_SEIKYU_CD).Value, Nothing)
                D_請求先支店CD = Utl_COM.FNC_CNV_NUL(.Item(C_CEL_DSP_SEIKYU_CD_2).Value, Nothing)
            End With
            '
            '----------------------------------------------------
            ' 確認
            '----------------------------------------------------
            If D_今回請求NO.Equals("") Then
                MsgBox("まだ請求データが作成されていません", MsgBoxStyle.Exclamation, "確　認")
                GoTo EXIT_FUNCTION
            ElseIf D_今回請求NO <> D_最新請求NO Then
                MsgBox("最新の請求書でない為請求戻しできません" & vbCrLf & vbCrLf & _
                       "最新請求日：" & D_最新締日 & vbCrLf & _
                       "最新請求NO：" & D_最新請求NO, MsgBoxStyle.Exclamation, "中　止")
                GoTo EXIT_FUNCTION
            ElseIf MsgBoxResult.No = MsgBox("実行してよろしいでしょうか？", MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "請求戻し－確認") Then
                MsgBox("請求戻しがキャンセルされました", MsgBoxStyle.Information, "中　止")
                GoTo EXIT_FUNCTION
            End If
            '
            D_SQL = "SPC_CU_F701_ACT2 " & _
                  Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先CD) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_請求先支店CD) & ","
            'D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIME_DAY) & ","
            'D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(CMB_SHIME_KBN)
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(D_今回請求NO)

            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            '
            If D_DAT.Tables(0).Rows.Count > 0 Then
                Call Utl_Err.FNC_FID_INT()
                Dim D_TBL As DataTable = D_DAT.Tables(0)
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(I)
                        Select Case .Item("id")
                            Case "9999"
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                            Case "1"
                                Call Utl_Err.FNC_ERR_ADD(TXT_SHIME_DAY, LBL_SHIME_DAY, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                            Case Else
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_SHIME_DAY.Focus()
                        End Select
                    End With
                Next
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
                '
            Else
                '正常終了
                Call MsgBox(CNS_COM.C_MSG_CMD_CPT, MsgBoxStyle.Information, "確認")
                '
                STT_MSG.Panels(0).Width = 0
                STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT

                '再読込
                Call FNC_KEY_REF(0)

            End If
            '
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub


    Private Sub FNC_CMD_EXE4()
        Dim D_請求先CD As String = ""
        Dim D_請求先支店CD As String = ""
        Dim D_前回締日 As String = ""
        Dim D_今回締日 As String = ""
        Dim D_最新締日 As String = ""
        Dim D_今回請求NO As String = ""
        Dim D_最新請求NO As String = ""
        Dim D_PRM(4) As String
        '
        Dim D_DAT As New DataSet
        Dim D_SQL As String = ""
        '
        Try
            'Me.FNC_KEY.Focus() : Me.TXT_SHIME_DAY.Focus()
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()

            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            'If Not FNC_SCR_CHK2(P1) Then
            '    STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            '    Call Utl_Err.FNC_SHW_ERR(Me)
            '    GoTo EXIT_FUNCTION
            'End If


            '請求戻し
            'For D_IDX As Integer = 0 To Me.MRS01.RowCount - 1

            '    '請求戻し
            '    D_今回請求NO = MRS01.Rows(D_IDX).Item("CEL_今回請求NO").Value
            '    D_最新請求NO = MRS01.Rows(D_IDX).Item("CEL_最新請求NO").Value
            '    D_前回締日 = MRS01.Rows(D_IDX).Item("CEL_前回締日").Value
            '    D_今回締日 = MRS01.Rows(D_IDX).Item("CEL_今回締日").Value
            '    D_最新締日 = MRS01.Rows(D_IDX).Item("CEL_最新締日").Value
            '    D_請求先CD = MRS01.Rows(D_IDX).Item("CEL_請求先CD").Value
            '    'D_請求先支店CD = MRS01.Rows(MRS01.CurrentRow.Index).Item("CEL_請求先支店CD").Value
            '    '
            '    '確認
            '    If Not D_今回請求NO.Equals("") Then
            '        'MsgBox("まだ請求データが作成されていません", MsgBoxStyle.Exclamation, "確　認")
            '        If D_今回請求NO = D_最新請求NO Then
            '            '    MsgBox("最新の請求書でない為請求戻しできません" & vbCrLf & vbCrLf & _
            '            '           "最新請求日：" & D_最新締日 & vbCrLf & _
            '            '           "最新請求NO：" & D_最新請求NO, MsgBoxStyle.Exclamation, "中　止")
            '            '    GoTo EXIT_FUNCTION
            '            'ElseIf MsgBoxResult.No = MsgBox("実行してよろしいでしょうか？", MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "請求戻し－確認") Then
            '            '    MsgBox("請求戻しがキャンセルされました", MsgBoxStyle.Information, "中　止")
            '            '    GoTo EXIT_FUNCTION
            '            '
            '            D_SQL = "SPC_KU_F701_U102 " & _
            '                    Utl_COM.C_USR_IDS & ",'" & Utl_COM.C_TMA_IPS & "','Frm_PC_UK200_I01'," & _
            '                    Utl_RDB.FNC_SQL_VAL(D_今回締日) & ", " & _
            '                    Utl_RDB.FNC_SQL_VAL(D_請求先CD)
            '            '
            '            Dim D_DAT As Data.DataSet = Utl_RDB.FNC_GET_DAT(D_SQL)
            '            Dim D_TBL As Data.DataTable = D_DAT.Tables(0)
            '            '
            '            If D_TBL.Rows.Count <> 0 Then
            '                If D_TBL.Rows(0).Item("ERR_ID") = 0 Then
            '                    '正常終了
            '                    'MsgBox(CNS_COM.C_MSG_CMD_CPT, MsgBoxStyle.Information, "確　認")
            '                    'STT_MSG.Panels(0).Width = 0
            '                    'STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            '                    ''TXT_今回締日.Text = "  /  /  "
            '                Else
            '                    Call Utl_Err.FNC_FID_INT()
            '                    For I = 0 To D_TBL.Rows.Count - 1 Step 1
            '                        Select Case D_TBL.Rows(I).Item("ERR_ID")
            '                            Case "9999" : Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))
            '                            Case "1" : Utl_Err.ErrorControlAdd(TXT_今回締日, TXT_今回締日.Name, D_TBL.Rows(I).Item("内容"))
            '                            Case "2" : Utl_Err.ErrorControlAdd(TXT_今回締日, TXT_今回締日.Name, D_TBL.Rows(I).Item("内容"))
            '                            Case "3" : Utl_Err.ErrorControlAdd(TXT_今回締日, TXT_今回締日.Name, D_TBL.Rows(I).Item("内容"))
            '                            Case Else : Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))
            '                        End Select
            '                    Next
            '                    STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            '                    Call Utl_Err.FNC_SHW_ERR(Me)
            '                    GoTo EXIT_FUNCTION
            '                End If
            '            Else
            '                Utl_Err.FNC_ERR_ADD(Nothing, Nothing, "データベースエラー!")
            '                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
            '                Call Utl_Err.FNC_SHW_ERR(Me)
            '                GoTo EXIT_FUNCTION
            '            End If
            '        End If
            '    End If

            'Next
            'Call FNC_CMD_SCH()

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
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
                'Case TXT_TOKUI_CD.Name, TXT_TOKUI_CD_2.Name
                '    'M002
                '    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_TOKUI_CD, D_SQL, False, Me.Name)
                'Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                '    'M004
                '    D_SQL = "EXECUTE SPC_CC_M004_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M004_F01(D_RCV_LST_IDX.TXT_NONYU_CD, D_SQL, False, Me.Name)
                'Case TXT_TANCD.Name
                '    'SYS_M202
                '    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_TANCD, D_SQL, False, Me.Name)
                '    '
                'Case TXT_SYUKA_SOKO.Name
                '    'CC_M010
                '    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                '    '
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
                'Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                '    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                '    '
                '    Call SUB_KEY_CLR()
                '    Call SUB_REF_SYUKA_SOKO()
                '    'Call FNC_KEY_REF()
                '    '    '
                '    'Case D_RCV_LST_IDX.TXT_HINCD
                '    '    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                '    '    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                '    '    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                '    '    '
                '    '    Call SUB_KEY_CLR()
                '
                'Case D_RCV_LST_IDX.TXT_TOKUI_CD
                '    TXT_TOKUI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先CD"), "")
                '    TXT_TOKUI_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先支店CD"), "")
                '    '
                'Case D_RCV_LST_IDX.TXT_NONYU_CD
                '    TXT_NONYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先CD"), "")
                '    TXT_NONYU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先支店CD"), "")
                '    '
                'Case D_RCV_LST_IDX.TXT_TANCD
                '    TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), "")
                '    '
                '    Call SUB_KEY_CLR()
                '    Call SUB_REF_TANCD()
                '    '
                'Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                '    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                '    '
                '    Call SUB_KEY_CLR()
                '    Call SUB_REF_SYUKA_SOKO()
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
    Private Sub FNC_KEY_REF(ByVal P1 As Integer)
        Dim D_DAT_CNT As Integer = 0 'データ件数
        Try
            Call SUB_RMV_EVT()
            '
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SHR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
            Call Common.Utl_COM.P_FRM_WIT.show()
            '
            D_SQL = FNC_CMD_SQL(P1)
            '
            D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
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

            SHT_明細.ResumeLayout()
            Call Common.Utl_COM.P_FRM_WIT.Hide()

            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ''' <summary>
    ''' SQL作成
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_SQL(ByVal P1 As Integer) As String
        Dim D_SQL As String = ""
        Dim D_NUM As Long = 0
        Try
            '--------------------------------------------------------
            ' SQL設定
            '--------------------------------------------------------
            D_SQL = "SPC_CU_F701_FND1 " & _
                    Utl_COM.FNC_UPD_USR & ","
            '
            '検索条件
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_TO) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2_TO) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIME_DAY) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(CMB_SHIME_KBN)
            '
        Catch ex As Exception
            Throw ex
        End Try
EXIT_FNC:
        Return D_SQL
    End Function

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
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SEIKYU_CD).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_CD"), Nothing))
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SEIKYU_CD_2).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_CD_2"), Nothing))
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SEIKYU_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_NAME"), Nothing)
                    'SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_ZEN_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("ZEN_SHIME_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_ZEN_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("ZEN_SEIKYU_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_ZEN_SEIKYU_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("ZEN_SEIKYU_NO"), Nothing)
                    'SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("SHIME_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SEIKYU_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_NO"), Nothing)
                    'SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NEW_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("NEW_SHIME_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NEW_SHIME_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("NEW_SEIKYU_DAY"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_NEW_SEIKYU_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("NEW_SEIKYU_NO"), Nothing)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_DSP_SHIME_KBN).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SHIME_KBN"), Nothing))
                    '
                    '--------------------------------------------------------------------
                    ' ボタン制御
                    '--------------------------------------------------------------------
                    'Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_UPDATE), True)
                    'Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_RELEASE), True)
                    ''
                    ''--------------------------------------------------------------------
                    '' 個別で締められている場合、
                    '' 明細の更新ボタンを使用不可に
                    ''--------------------------------------------------------------------
                    'If Val(Utl_COM.FNC_CNV_NUL(.Item("SHIME_KBN"), 0)) = 1 Then
                    '    Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_UPDATE), False)
                    'End If
                    ''--------------------------------------------------------------------
                    '' 翌月分の締ファイルがある場合、
                    '' 明細の更新/取消ボタンを強制的に使用不可にする
                    ''--------------------------------------------------------------------
                    'If Val(Utl_COM.FNC_CNV_NUL(.Item("ENABLE_KBN"), 0)) = 1 Then
                    '    Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_UPDATE), False)
                    '    Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_RELEASE), False)
                    'End If
                    '
                    '--------------------------------------------------------------------
                    ' 翌月分の締ファイルがある場合、
                    ' 明細の更新/取消ボタンは使用不可
                    '--------------------------------------------------------------------
                    If Val(Utl_COM.FNC_CNV_NUL(.Item("ENABLE_KBN"), 0)) = 1 Then
                        '
                    Else
                        '個別で締められている場合
                        If Val(Utl_COM.FNC_CNV_NUL(.Item("SHIME_KBN"), 0)) = 1 Then
                            '取り消しボタンは使用可
                            Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_RELEASE), True)
                        Else
                            '両方のボタンが使用可
                            Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_UPDATE), True)
                            Call SUB_SET_SHT_BTN_ENE(SHT_明細.Rows(D_IDX).Cells(C_CEL_CEL_RELEASE), True)
                        End If
                    End If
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

    Private Sub SUB_SET_SHT_BTN_ENE(ByRef P1 As GrapeCity.Win.MultiRow.ButtonCell, ByVal P2 As Boolean)
        With CType(P1, GrapeCity.Win.MultiRow.ButtonCell)
            If P2 Then
                .Enabled = True
                .Selectable = True
                .ReadOnly = False
            Else
                .Enabled = False
                .Selectable = False
                .ReadOnly = True
            End If
        End With
    End Sub



    ''' <summary>
    ''' ListView クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_CLR()
        Try
            SHT_明細.SuspendLayout()

            Call FNC_MRS_INT()

            TXT_SHIME_DAY.Focus()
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


    ' ''' <summary>
    ' ''' リスト返却
    ' ''' </summary>
    ' ''' <remarks></remarks>
    '    Private Sub FNC_LST_RTN()
    '        Dim D_FND_IDX As Integer = 0
    '        Dim D_FRM As Form
    '        Dim D_DAT_UPD_FLG As Boolean = False
    '        '
    '        Try
    '            '
    '            If SHT_明細.Rows.Count = 0 Then
    '                Exit Sub
    '            End If
    '            '
    '            If IsNothing(SHT_明細.SelectedRows) Then
    '                Exit Sub
    '            End If
    '            '
    '            For Each selectedRow As Row In Me.SHT_明細.SelectedRows
    '                D_FND_IDX = selectedRow.Index
    '            Next
    '            '
    '            With Me.SHT_明細.Rows(D_FND_IDX)
    '                'Select Case .Item(C_CEL_DSP_TORI_KBN).Value.ToString
    '                '    Case "11", "12"
    '                '        '--------------------------------------------
    '                '        ' 受注入力画面を表示
    '                '        '--------------------------------------------
    '                '        '   11:売上即納
    '                '        '   12:出荷日指定
    '                '        '--------------------------------------------
    '                '        D_FRM = New frm_CC_JU001_I01()
    '                '        '
    '                '        'パラメータをセット
    '                '        If TypeOf D_FRM Is Common.IntCmnFrm Then
    '                '            With CType(D_FRM, Common.IntCmnFrm)
    '                '                .PRG_ID = "frm_CC_JU001_I01"
    '                '                .PRG_TITLE = "受注入力"
    '                '            End With
    '                '        End If
    '                '        '
    '                '        With CType(D_FRM, frm_CC_JU001_I01)
    '                '            '受注NOをセットする
    '                '            .JYUCYU_NO = Me.SHT_明細.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
    '                '            '
    '                '            '画面を表示
    '                '            'Me.Hide()
    '                '            D_FRM.ShowDialog(Me)
    '                '            '
    '                '            'データ更新フラグを取得
    '                '            D_DAT_UPD_FLG = .DAT_UPD_FLG
    '                '            '
    '                '            D_FRM.Dispose()
    '                '            D_FRM = Nothing
    '                '            'Me.Show()
    '                '            Me.Refresh()
    '                '            Me.Activate()
    '                '        End With
    '                '        '
    '                '    Case "13"
    '                '        '--------------------------------------------
    '                '        ' 入庫待ち入力画面を表示
    '                '        '--------------------------------------------
    '                '        '   13:入庫待ち受注
    '                '        '--------------------------------------------
    '                '        D_FRM = New frm_CC_JU003_I01()
    '                '        '
    '                '        'パラメータをセット
    '                '        If TypeOf D_FRM Is Common.IntCmnFrm Then
    '                '            With CType(D_FRM, Common.IntCmnFrm)
    '                '                .PRG_ID = "frm_CC_JU003_I01"
    '                '                .PRG_TITLE = "入庫待ち入力"
    '                '            End With
    '                '        End If
    '                '        '
    '                '        With CType(D_FRM, frm_CC_JU003_I01)
    '                '            '受注NOをセットする
    '                '            .JYUCYU_NO = Me.SHT_明細.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
    '                '            '
    '                '            '画面を表示
    '                '            'Me.Hide()
    '                '            D_FRM.ShowDialog(Me)
    '                '            '
    '                '            'データ更新フラグを取得
    '                '            D_DAT_UPD_FLG = .DAT_UPD_FLG
    '                '            '
    '                '            D_FRM.Dispose()
    '                '            D_FRM = Nothing
    '                '            'Me.Show()
    '                '            Me.Refresh()
    '                '            Me.Activate()
    '                '        End With
    '                '        '
    '                '    Case Else
    '                '        Exit Select
    '                'End Select
    '            End With

    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        Finally
    '            D_DAT_TBL.Clear()
    '            '
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub FNC_PGE_MOD()
    '        Dim D_ACT_KEY As String = FNC_KEY.ActiveKeySet
    '        Dim D_FNC_PRE As Boolean
    '        Dim D_FNC_NEX As Boolean
    '        '
    '        Try
    '            If Val(TXT_mPAGE.Text) = 1 OrElse Val(TXT_PAGE.Text) = 0 Then 'ページ数が1
    '                D_FNC_PRE = False
    '                D_FNC_NEX = False
    '                '
    '            ElseIf Val(TXT_PAGE.Text) = 1 And Val(TXT_mPAGE.Text) > 1 Then '最初のページ
    '                D_FNC_PRE = False
    '                D_FNC_NEX = True
    '                '
    '            ElseIf Val(TXT_PAGE.Text) = Val(TXT_mPAGE.Text) Then
    '                D_FNC_PRE = True
    '                D_FNC_NEX = False
    '                '
    '            Else
    '                D_FNC_PRE = True
    '                D_FNC_NEX = True
    '                '
    '            End If
    '            '
    '            FNC_KEY.KeySets(D_ACT_KEY)(4).Enabled = D_FNC_PRE
    '            FNC_KEY.KeySets(D_ACT_KEY)(5).Enabled = D_FNC_PRE
    '            FNC_KEY.KeySets(D_ACT_KEY)(6).Enabled = D_FNC_NEX
    '            FNC_KEY.KeySets(D_ACT_KEY)(7).Enabled = D_FNC_NEX
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '        '
    '    End Sub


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
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SHIME_DAY, Me.TXT_SHIME_DAY.Text)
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
        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SHIME_DAY, Me.TXT_SHIME_DAY.Text) Then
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

    ' ''' <summary>
    ' ''' キー変更チェック(主キー)
    ' ''' </summary>
    ' ''' <param name="P1">現在の行インデックス</param>
    ' ''' <returns>T:どれかひとつでも変更有 F:変更なし</returns>
    ' ''' <remarks></remarks>
    'Private Function FNC_SHT_KEY_CHK(ByVal P1 As Long) As Boolean
    '    'If FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, SHT_明細.Rows(P1).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value) Then
    '    '    Return True
    '    'Else
    '    '    Return False
    '    'End If
    'End Function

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

#Region "コンボフォーカス表示"

    ''' <summary>
    ''' コンボフォーカス時、ドロップダウンを表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CMB_GotFocus(sender As Object, e As EventArgs)
        Try
            If Not sender.DroppedDown Then
                sender.DroppedDown = True
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "今回締日変更"

    '    Private Sub CMB_SHIME_KBN_SelectedValueChanged(sender As Object, e As EventArgs)
    '        Try
    '            Call SUB_CHG_SHIME()
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


    Private Sub SUB_CHG_SHIME()
        Try
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SHIME_DAY, TXT_SHIME_DAY.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.CMB_SHIME_KBN, CMB_SHIME_KBN.Text) Then

                '--------------------------------------------
                ' 締日が入力されたとき、締日をチェック
                '  営業日だった場合は、そのまま、
                '  営業日でなかった場合は締日の前営業日を、
                '  請求日に代入する
                '--------------------------------------------
                If Not IsNothing(Me.TXT_SHIME_DAY.Value) AndAlso (CMB_SHIME_KBN.SelectedIndex) > -1 Then
                    Dim D_SEIKYU_DATE As String = ""
                    Dim D_SEIKYU_DAY As Date? = Nothing
                    Dim D_EIGYO_DAY As Date? = Nothing

                    '
                    If (CMB_SHIME_KBN.Value = "99") Then
                        D_SEIKYU_DATE = Format(Me.TXT_SHIME_DAY.Value, "yyyy/MM/") + "01"
                        D_SEIKYU_DAY = CDate(D_SEIKYU_DATE).AddMonths(1).AddDays(-1)
                        D_SEIKYU_DATE = Format(D_SEIKYU_DAY, "yyyy/MM/dd")
                    Else
                        D_SEIKYU_DATE = Format(Me.TXT_SHIME_DAY.Value, "yyyy/MM/") + CMB_SHIME_KBN.Value
                    End If
                    '
                    If IsDate(D_SEIKYU_DATE) Then
                        '請求日チェック
                        D_SEIKYU_DAY = CDate(D_SEIKYU_DATE)
                        D_EIGYO_DAY = UTL_MST.FNC_REF_M904_EIGYOBI(D_SEIKYU_DAY, 0)
                        '
                        If D_SEIKYU_DAY = D_EIGYO_DAY Then
                            '営業日だった場合はそのまま
                            Me.TXT_SEIKYU_DAY.Value = D_SEIKYU_DAY
                        Else
                            '営業日でない場合は、締め日の前営業日
                            Me.TXT_SEIKYU_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(CDate(D_SEIKYU_DATE), -1)
                        End If
                    Else
                        '
                    End If
                End If
            Else
                '
            End If
            '
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SHIME_DAY, TXT_SHIME_DAY.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.CMB_SHIME_KBN, CMB_SHIME_KBN.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_DAY, TXT_SEIKYU_DAY.Text)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
       
    End Sub
#End Region

#End Region

End Class