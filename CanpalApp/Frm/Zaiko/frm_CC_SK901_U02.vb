Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
'****************************************************************************************************
'*
'* Summary         : 夜間処理③移動平均算出
'*
'* Create Date     : 
'* Author          : 
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************


''' <summary>
''' 夜間処理③移動平均算出
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_SK901_U02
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
        TXT_TOKUI_CD
        TXT_NONYU_CD
        TXT_TANCD
        TXT_SYUKA_DAY
        '
        CEL_TXT_ORDER_HIKI_TURN
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_KK901_U02"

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
    Private D_PRG_VER As String = "Ver.2016.07.11"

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

    Const SHT_明細_DSP_NO As String = "DSP_NO"
    Const SHT_明細_DSP_NENGETSU As String = "DSP_NENGETSU"
    Const SHT_明細_DSP_UPD_DATE As String = "DSP_UPD_DATE"
    Const SHT_明細_DSP_TANTOSHA_CD As String = "DSP_TANTOSHA_CD"
    Const SHT_明細_DSP_TANTOSHA_NAME As String = "DSP_TANTOSHA_NAME"

#End Region

#Region "内部変数"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?

    ''' <summary>
    ''' 処理年月
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_YYYYMM As Date?


    ''' <summary>
    ''' 処理を切り分ける
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property D_PRC_KBN As Integer = 1 '  1:夜間更新 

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

    Private Property DSP_PAGES As Object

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
            'Me.ActiveControl = TXT_SYUKA_DAY

            '
            'Call SUB_SET_SOKO() '倉庫取得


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
                'Case TXT_SYUKA_DAY.Name
                '    Call SUB_REF_SYUKA_SOKO()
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
            'If SHT01.CurrentCellPosition.IsEmpty Then
            '    Exit Sub
            'End If
            Select Case e.CellName
                'Case C_CEL_TXT_ORDER_HIKI_TURN
                '    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, _
                '                         SHT01.Rows(e.RowIndex).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value)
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

    '    ''' <summary>
    '    ''' CellContent Click
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SHT01_CellContentDoubleClick(sender As Object, e As CellEventArgs) Handles SHT01.CellContentDoubleClick
    '        Dim D_Code As String = ""
    '        '
    '        Try
    '            'Call FNC_LST_RTN()
    '            Select Case e.CellName
    '                'Case SHT01_LBL_SELECT
    '                '    Dim L_SET_VAL As Integer = 0
    '                '    If (SHT01.ColumnHeaders(0).Cells(e.CellName).Value = 1) Then
    '                '        L_SET_VAL = 0
    '                '    Else
    '                '        L_SET_VAL = 1
    '                '    End If
    '                '    SHT01.ColumnHeaders(0).Cells(e.CellName).Value = L_SET_VAL
    '                '    For D_ROW As Integer = 0 To SHT01.Rows.Count - 1
    '                '        SHT01.Rows(D_ROW).Cells(SHT01_CHB_SELECT).Value = L_SET_VAL
    '                '    Next
    '                Case Else

    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    'Private Sub SHT01_CellEditedFormattedValueChanged(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEditedFormattedValueChangedEventArgs)
    '    Dim currntcell As Cell = SHT01.Rows(e.RowIndex).Cells(e.CellIndex)

    '    If e.Scope = CellScope.Row Then
    '        If TypeOf currntcell Is TextBoxCell Then
    '            Console.WriteLine("RowIndex:{0}, CellIndex:{1}, EditedFormattedValue: {2}", e.RowIndex, e.CellIndex, currntcell.EditedFormattedValue)
    '        End If
    '    End If
    'End Sub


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
        Call FNC_PGE_MOD()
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
            'If Val(TXT_PAGE.Text) > 1 Then
            '    Call FNC_KEY_REF(3)
            'End If
            Call FNC_PGE_MOD()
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
            'If Val(TXT_PAGE.Text) > 1 Then
            '    Call FNC_KEY_REF(1)
            'End If
            Call FNC_PGE_MOD()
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
            'If TXT_PAGE.Text <> TXT_mPAGE.Text Then
            '    Call FNC_KEY_REF(2)
            'End If
            Call FNC_PGE_MOD()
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
            'If TXT_PAGE.Text <> TXT_mPAGE.Text Then
            '    Call FNC_KEY_REF(4)
            'End If
            Call FNC_PGE_MOD()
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
            ' 項目を変数にリンク
            '--------------------------------------------------------
            Call SUB_INT_EDT()
            '--------------------------------------------------------
            'コンボボックス初期値設定
            '--------------------------------------------------------
            Call SUB_INT_CMB()            '
            '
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
            'キー変数の初期化
            '--------------------------------------------------------
            'Call SUB_KEY_CLR()
            ''
            'Call FNC_KEY_REF(0)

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
        'RemoveHandler SHT01.CellValidating, AddressOf SHT_CellValidated
        'RemoveHandler SHT01.CellEnter, AddressOf SHT_CellEnter
        ' ''
        'If Not IsNothing(D_EDT_BSE) Then
        '    For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '        RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '        RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        '    Next
        'End If
        '
        'RemoveHandler BTN_REF.Click, AddressOf BTN_REF_Click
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
        'AddHandler SHT01.CellValidating, AddressOf SHT_CellValidated
        'AddHandler SHT01.CellEnter, AddressOf SHT_CellEnter
        '
        'Dim D_IDX As Integer = 0
        'If Not IsNothing(D_EDT_BSE) Then
        '    For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '        AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '        AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        '    Next
        'End If
        '
        'AddHandler BTN_REF.Click, AddressOf BTN_REF_Click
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

            Select Case D_PRC_KBN
                Case 1
                    'タイトルを設定
                    PRG_TITLE = "夜間処理③移動平均算出"
                    'Case 2 '1:買掛締
                    '    'タイトルを設定
                    '    PRG_TITLE = "月次締更新(買掛)"

            End Select

            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            'Select Case D_PRC_KBN
            '    Case 1 '
            '        CMB_処理区分.SelectedIndex = 0
            'End Select
            '--------------------------------------------------------
            ' 初期値を設定
            '--------------------------------------------------------
            ' 処理日
            '--------------------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001("001")

            TXT_締め年月.Value = D_S001_001
            'FNC_KEY_REF(0)
            'CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            'DSP_総件数.Text = Format(Nothing, "#,#")
            'DSP_PAGES.Text = ""
            ''
            'If Val("" & CMB_表示件数.Text) = 0 Then
            '    CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            'End If
            '
            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            'D_S001_001 = UTL_MST.FNC_REF_S001_001()
            'D_S001_901 = UTL_MST.FNC_REF_S001_901()
            'TXT_SYUKA_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(D_S001_001, 1)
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
    '    Public Shared Function FNC_REF_S001(ByVal P1 As String) As String
    '        Dim D_RTN As String = ""
    '        Dim D_SQL = ""
    '        Dim D_TBL As New DataTable
    '        '
    '        Try
    '            '----------------------------------------------
    '            ' SQL発行
    '            '----------------------------------------------
    '            D_SQL = "SPC_CC_S101_INQ1 " & _
    '                    Utl_COM.FNC_UPD_USR & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(P1)
    '            '
    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            '
    '            '----------------------------------------------
    '            ' コントロール
    '            '----------------------------------------------
    '            If D_TBL.Rows.Count > 0 Then
    '                D_RTN = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CNT_VALUE"), "")
    '            Else
    '                '存在しない場合
    '                D_RTN = ""
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not IsNothing(D_TBL) Then
    '                D_TBL = Nothing
    '            End If
    '        End Try
    'EXIT_FNC:
    '        Return D_RTN
    '        Exit Function
    '    End Function


    '    ''' <summary>
    '    ''' コントロールマスタ（902 : 買掛処理年月）参照
    '    ''' </summary>
    '    ''' <returns></returns>
    '    ''' <remarks></remarks>
    '    Public Shared Function FNC_REF_S001_902() As Date?
    '        Dim D_RTN As Date?
    '        '
    '        Try
    '            Dim D_STS As String = ""
    '            '
    '            '----------------------------------------------
    '            'コントロールマスタから取得
    '            '----------------------------------------------
    '            D_STS = FNC_REF_S001("101")
    '            '
    '            If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
    '                D_RTN = Nothing
    '            Else
    '                D_RTN = CDate(D_STS)
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FNC:
    '        Return D_RTN
    '        Exit Function
    '    End Function

    ''' <summary>
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT()
        Try
            'SHT01.RowCount = 0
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            'Me.CMB_処理区分.IsSystemLibrary = True

            ''----------------------------------------------
            ''- CMB_ステータス区分設定
            ''----------------------------------------------
            ''ステータス区分
            'With Me.CMB_処理区分
            '    '区分は、60から70の間
            '    .Division = "248"
            'End With
            ''----------------------------------------------
            ''- CMB_取引区分設定
            ''----------------------------------------------
            'With Me.CMB_TORI_KBN
            '    '区分は11,12,13のみ
            '    .SQL = "SPC_SYS_M902_LST4 601,'11|12|13|'"
            'End With
            ''----------------------------------------------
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
            'Me.TXT_SYUKA_DAY.Focus() : Me.TXT_SYUKA_DAY.SelectAll()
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

            'If TXT_SYUKA_DAY.Value Is Nothing Then
            '    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, LBL_SYUKA_DAY.Text & "を入力して下さい。")
            '    D_RTN = False
            'End If
            If IsNothing(TXT_締め年月.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_締め年月, LBL_締め年月, "今回締日を入力してください！") '  
                D_RTN = False
            End If

            '------------------------------------------------------------------
            ' 必須入力チェック（明細）
            '------------------------------------------------------------------
            'D_STS = False
            ''
            'If SHT01.RowCount = 0 Then
            '    '------------------------------------------
            '    '明細がない場合
            '    '------------------------------------------
            '    Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, CNS_COM.C_MSG_SRC_NOT)
            '    D_RTN = False
            'Else
            '    '------------------------------------------
            '    '明細がある場合
            '    '------------------------------------------
            '    D_STS = False
            '    For D_IDX = 0 To SHT01.RowCount - 1 Step 1
            '        With SHT01.Rows(D_IDX)
            '            '一行でも明細の変更があったらチェック終了する。
            '            If Utl_COM.FNC_CNV_NUL(.Cells(SHT01_CHB_SELECT).Value, "0") = "1" Then
            '                D_STS = True
            '                Exit For
            '            End If
            '        End With
            '    Next
            'End If
            ''
            'If Not D_STS Then
            '    '--------------------------------------
            '    '明細に入力ナシの場合
            '    '--------------------------------------
            '    'Call Utl_Err.FNC_ERR_ADD(SHT01, Nothing, "出荷場所が選択されていません")
            '    D_RTN = False
            'End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function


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
            '全て空欄の場合エラー
            'If (Val(Utl_COM.FNC_CNV_NUL(TXT_TOKUI_CD.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_TOKUI_CD_2.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD_2.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_TANCD.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Text, 0)) = 0) AndAlso _
            '   (TXT_TOKUI_NAME.Text.Trim().Equals("")) AndAlso _
            '   (TXT_NONYU_NAME.Text.Trim().Equals("")) AndAlso _
            '   (TXT_TANCD_NAME.Text.Trim().Equals("")) AndAlso _
            '   (IsNothing(TXT_JYUCYU_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_JYUCYU_DAY_TO.Value)) AndAlso _
            '   (IsNothing(TXT_SYUKA_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_SYUKA_DAY_TO.Value)) AndAlso _
            '   (IsNothing(TXT_NOHIN_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_NOHIN_DAY_TO.Value)) AndAlso _
            '   (IsNothing(TXT_URIAGE_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_URIAGE_DAY_TO.Value)) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_NO_FR.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_NO_TO.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_HACYU_NO_FR.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_HACYU_NO_TO.Text, 0)) = 0) AndAlso _
            '   (TXT_HINCD.Text.Trim().Equals("")) AndAlso _
            '   (TXT_SIZE.Text.Trim().Equals("")) AndAlso _
            '   (TXT_COLOR.Text.Trim().Equals("")) AndAlso _
            '   (TXT_HIN_NAME.Text.Trim().Equals("")) AndAlso _
            '   (CMB_TORI_KBN.SelectedIndex = -1) AndAlso _
            '   (CMB_ROOT_NO.SelectedIndex = -1) AndAlso _
            '   (CMB_STATUS_KBN.SelectedIndex = -1) Then
            '    Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, CNS_COM.C_MSG_MST_INP)
            '    D_RTN = False
            'End If
            '
            'If CMB_表示件数.SelectedIndex = -1 Then
            '    Call Utl_Err.FNC_ERR_ADD(CMB_表示件数, LBL_表示件数, CNS_COM.C_MSG_MST_INP)
            '    D_RTN = False
            'End If
            '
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
        Dim D_DTL_JYUCYU_NO As String = ""
        Dim D_DTL_URIAGE As String = ""
        Dim D_DTL_URIAGE_DAY As String = ""
        Dim D_CNT_明細行 As Integer = 0
        Dim D_DTL(1) As String '格納
        Dim 処理区分 As String
        Dim 処理区分名 As String = ""
        Dim Msg_Str As String
        '
        Try
            'Me.FNC_KEY.Focus() : Me.TXT_SYUKA_DAY.Focus()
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

            処理区分 = 1 ' CMB_処理区分.Items(CMB_処理区分.SelectedIndex).SubItems(1).Value ', 1, "0", False)
            'メッセージ文字列生成
            Select Case 処理区分
                Case "1"
                    処理区分名 = "夜間処理③移動平均算出"

                Case Else

            End Select

            '_締年月 = TXT_締め年月.Value
            '締年月 = _締年月.ToString("yyyy/MM/dd")
            Msg_Str = 処理区分名 & "を実行します。" & vbCrLf & "よろしいですか？"
            If MsgBoxResult.No = MsgBox(Msg_Str, MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, "確　認") Then
                GoTo EXIT_FUNCTION
            End If
            '
            Select Case 処理区分
                Case "1"
                    D_SQL = "[SPC_FS_U109_U01] " & _
                      Utl_COM.FNC_UPD_USR & "," & _
                      "" & _
                      "'" & D_PRG_ID & "'," & _
                     Utl_RDB.FNC_SQL_VAL(TXT_締め年月)

            End Select            '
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
                If D_TBL.Rows(0).Item("ERR_ID") = 0 Then
                    '正常終了
                    MsgBox(CNS_COM.C_MSG_CMD_CPT, MsgBoxStyle.Information, "確　認")
                    Call FNC_SCR_INT()
                Else
                    Call Utl_Err.FNC_FID_INT()
                    For I = 0 To D_TBL.Rows.Count - 1 Step 1
                        Select Case D_TBL.Rows(I).Item("ERR_ID")
                            Case "9999" : Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))
                            Case Else : Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))
                        End Select
                    Next
                    Call Utl_Err.FNC_SHW_ERR(Me)
                    GoTo EXIT_FUNCTION
                End If
            Else
                Utl_Err.ErrorControlAdd(Nothing, Nothing, "データベースエラー!")
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '

            ''
            'MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            ''Frm_Error.Hide()
            '
            'TXT_SYUKA_DAY.Focus() : TXT_SYUKA_DAY.SelectAll()
            '            '
            '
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
                ''
                'Case TXT_SYUKA_DAY.Name
                '    'CC_M010
                '    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_DAY, D_SQL, False, Me.Name)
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
                'Case D_RCV_LST_IDX.TXT_SYUKA_DAY
                '    TXT_SYUKA_DAY.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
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
                'Case D_RCV_LST_IDX.TXT_SYUKA_DAY
                '    TXT_SYUKA_DAY.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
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

            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SHR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            '
            Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
            Call Common.Utl_COM.P_FRM_WIT.show()
            '
            D_SQL = FNC_CMD_SQL(P1)
            '
            D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            'If D_DAT_TBL.Tables(0).Rows.Count > 0 Then
            '    '
            '    'If P1 = 0 Then 'F9:実行
            '    '    TXT_PAGE.Text = 1
            '    '    TXT_mPAGE.Text = Int((D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数") / D_CNT) + 0.9999)
            '    '    '
            '    'ElseIf P1 = 1 Then 'F6:前ページ 
            '    '    TXT_PAGE.Text = TXT_PAGE.Text - 1
            '    '    '
            '    'ElseIf P1 = 2 Then 'F7:次ページ
            '    '    TXT_PAGE.Text = TXT_PAGE.Text + 1
            '    '    '
            '    'ElseIf P1 = 3 Then 'F5:先頭ページ
            '    '    TXT_PAGE.Text = 1
            '    '    '
            '    'ElseIf P1 = 4 Then 'F8:最終ページ
            '    '    TXT_PAGE.Text = TXT_mPAGE.Text
            '    '    '
            '    'End If
            '    ''
            '    'DSP_PAGES.Text = TXT_PAGE.Text & "/" & TXT_mPAGE.Text
            '    'DSP_総件数.Text = Format(D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数"), "#,#")
            '    '
            'Else '該当データなし
            '    'TXT_PAGE.Text = 0
            '    'TXT_mPAGE.Text = 0
            '    'DSP_PAGES.Text = ""
            '    'DSP_総件数.Text = ""
            '    ''
            'End If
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

            'SHT01.ResumeLayout()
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
        'Dim 処理区分 As String

        Try
            'If P1 = 0 Then 'F9:実行
            '    D_NUM = 0
            '    D_CNT = Val("" & CMB_表示件数.Text)
            '    '
            'ElseIf P1 = 1 Then 'F6:前ページ
            '    '
            '    If TXT_PAGE.Text - 1 = 0 Then
            '        D_NUM = 1
            '        '
            '    Else
            '        D_NUM = D_CNT * (TXT_PAGE.Text - 1) - (D_CNT - 1)
            '        '
            '    End If
            '    '
            'ElseIf P1 = 2 Then 'F7:次ページ
            '    '
            '    If TXT_PAGE.Text + 1 > TXT_mPAGE.Text Then
            '        D_NUM = TXT_mPAGE.Text
            '        '
            '    Else
            '        D_NUM = D_CNT * TXT_PAGE.Text + 1
            '        '
            '    End If
            '    '
            'ElseIf P1 = 3 Then 'F5:先頭ページ
            '    D_NUM = 1
            '    '
            'ElseIf P1 = 4 Then 'F8:最終ページ
            '    D_NUM = D_CNT * TXT_mPAGE.Text - D_CNT + 1
            '    '
            'ElseIf P1 = 9 Then 'F11:CSV出力
            '    D_NUM = 0
            '    '
            'End If
            '
            '--------------------------------------------------------
            ' SQL設定
            '--------------------------------------------------------
            '
            '処理区分 = CMB_処理区分.Items(CMB_処理区分.SelectedIndex).SubItems(1).Value ', 1, "0", False)

            'D_SQL = "SPC_CK_F201_I501 " & _
            '        "'" & 処理区分 & "'" ' & _
            ''Utl_RDB.FNC_SQL_VAL(TXT_締め年月)

            '
            '検索条件
            'D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY)

        Catch ex As Exception
            Throw ex
        End Try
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
            ' ''
            'SHT_明細.SuspendLayout()
            ''
            ''Call FNC_MRS_INT()
            'SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            'For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
            '    With D_DAT_TBL.Tables(0).Rows(D_IDX)

            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("締行NO"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_NENGETSU).Value = Utl_COM.FNC_CNV_NUL(.Item("締年月"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_UPD_DATE).Value = Utl_COM.FNC_CNV_NUL(.Item("処理日"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_TANTOSHA_CD).Value = Utl_COM.FNC_CNV_NUL(.Item("社員CD"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_TANTOSHA_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("社員名"), Nothing)

            '    End With
            'Next
            ''
            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'SHT01.ResumeLayout()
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
            'SHT01.SuspendLayout()

            Call FNC_MRS_INT()

            'TXT_SYUKA_DAY.Focus()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            'SHT01.ResumeLayout()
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
            'SHT01.SuspendLayout()

            Call FNC_MRS_INT()
            D_DAT_TBL.Clear()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            'SHT01.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ''' <summary>
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN()
        Dim D_FND_IDX As Integer = 0
        'Dim D_FRM As Form
        Dim D_DAT_UPD_FLG As Boolean = False
        '
        Try
            '
            'If SHT01.Rows.Count = 0 Then
            '    Exit Sub
            'End If
            ''
            'If IsNothing(SHT01.SelectedRows) Then
            '    Exit Sub
            'End If
            ''
            'For Each selectedRow As Row In Me.SHT01.SelectedRows
            '    D_FND_IDX = selectedRow.Index
            'Next
            ''
            'With Me.SHT01.Rows(D_FND_IDX)
            '    Select Case .Item(C_CEL_DSP_TORI_KBN).Value.ToString
            '        Case "11", "12"
            '            '--------------------------------------------
            '            ' 受注入力画面を表示
            '            '--------------------------------------------
            '            '   11:売上即納
            '            '   12:出荷日指定
            '            '--------------------------------------------
            '            D_FRM = New frm_CC_JU001_I01()
            '            '
            '            'パラメータをセット
            '            If TypeOf D_FRM Is Common.IntCmnFrm Then
            '                With CType(D_FRM, Common.IntCmnFrm)
            '                    .PRG_ID = "frm_CC_JU001_I01"
            '                    .PRG_TITLE = "受注入力"
            '                End With
            '            End If
            '            '
            '            With CType(D_FRM, frm_CC_JU001_I01)
            '                '受注NOをセットする
            '                '.JYUCYU_NO = Me.SHT01.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
            '                '
            '                '画面を表示
            '                'Me.Hide()
            '                D_FRM.ShowDialog(Me)
            '                '
            '                'データ更新フラグを取得
            '                D_DAT_UPD_FLG = .DAT_UPD_FLG
            '                '
            '                D_FRM.Dispose()
            '                D_FRM = Nothing
            '                'Me.Show()
            '                Me.Refresh()
            '                Me.Activate()
            '            End With
            '            '
            '        Case "13"
            '            '--------------------------------------------
            '            ' 入庫待ち入力画面を表示
            '            '--------------------------------------------
            '            '   13:入庫待ち受注
            '            '--------------------------------------------
            '            D_FRM = New frm_CC_JU003_I01()
            '            '
            '            'パラメータをセット
            '            If TypeOf D_FRM Is Common.IntCmnFrm Then
            '                With CType(D_FRM, Common.IntCmnFrm)
            '                    .PRG_ID = "frm_CC_JU003_I01"
            '                    .PRG_TITLE = "入庫待ち入力"
            '                End With
            '            End If
            '            '
            '            With CType(D_FRM, frm_CC_JU003_I01)
            '                '受注NOをセットする
            '                '.JYUCYU_NO = Me.SHT01.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
            '                '
            '                '画面を表示
            '                'Me.Hide()
            '                D_FRM.ShowDialog(Me)
            '                '
            '                'データ更新フラグを取得
            '                D_DAT_UPD_FLG = .DAT_UPD_FLG
            '                '
            '                D_FRM.Dispose()
            '                D_FRM = Nothing
            '                'Me.Show()
            '                Me.Refresh()
            '                Me.Activate()
            '            End With
            '            '
            '        Case Else
            '            Exit Select
            '    End Select
            'End With
            '-------------------------------------------------------------
            ' もしも、呼び出し後の画面でデータの更新があった場合、
            ' 画面のデータの再呼出を実行する
            '-------------------------------------------------------------
            If D_DAT_UPD_FLG Then
                Call FNC_KEY_REF(0)
            End If
            '-------------------------------------------------------------
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            D_DAT_TBL.Clear()
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub FNC_PGE_MOD()
        Dim D_ACT_KEY As String = FNC_KEY.ActiveKeySet
        Dim D_FNC_PRE As Boolean
        Dim D_FNC_NEX As Boolean
        '
        Try
            'If Val(TXT_mPAGE.Text) = 1 OrElse Val(TXT_PAGE.Text) = 0 Then 'ページ数が1
            '    D_FNC_PRE = False
            '    D_FNC_NEX = False
            '    '
            'ElseIf Val(TXT_PAGE.Text) = 1 And Val(TXT_mPAGE.Text) > 1 Then '最初のページ
            '    D_FNC_PRE = False
            '    D_FNC_NEX = True
            '    '
            'ElseIf Val(TXT_PAGE.Text) = Val(TXT_mPAGE.Text) Then
            '    D_FNC_PRE = True
            '    D_FNC_NEX = False
            '    '
            'Else
            '    D_FNC_PRE = True
            '    D_FNC_NEX = True
            '    '
            'End If
            '
            FNC_KEY.KeySets(D_ACT_KEY)(4).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(D_ACT_KEY)(5).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(D_ACT_KEY)(6).Enabled = D_FNC_NEX
            FNC_KEY.KeySets(D_ACT_KEY)(7).Enabled = D_FNC_NEX
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
        '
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
        'Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_DAY, TXT_SYUKA_DAY.Text)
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
        FNC_KEY_CHK = False
        'If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_DAY, Me.TXT_SYUKA_DAY.Text) Then
        '    Return True
        'Else
        '    Return False
        'End If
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
    '    'If FNC_SHT_KEY_CHK(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, SHT01.Rows(P1).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value) Then
    '    '    Return True
    '    'Else
    '    '    Return False
    '    'End If
    'End Function

#End Region

#Region " 001 : 処理日参照"
    ''' <summary>
    ''' コントロールマスタ（本日処理日）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_001() As Date?
        Dim D_RTN As Date?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = UTL_MST.FNC_REF_S001("001")
            '
            If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
                D_RTN = Nothing
            Else
                D_RTN = CDate(D_STS)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region "担当者マスタ参照"
    ' ''' <summary>
    ' ''' 担当者参照
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_REF_TANCD()
    '    If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_TANCD, TXT_TANCD.Text)) Then
    '        '------------------------------------
    '        ' データ参照
    '        '------------------------------------
    '        If Not UTL_MST.FNC_REF_SYS_M202(TXT_TANCD, DSP_TANCD_NAME) Then
    '            'Call SUB_MSG_DSP(TXT_TANCD) '"存在しない担当者CDです"
    '        End If
    '        '------------------------------------
    '        ' キー追加
    '        '------------------------------------
    '        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TANCD, TXT_TANCD.Text)
    '    End If
    'End Sub

#End Region

    '#Region "倉庫一覧取得"
    '    Private Sub SUB_SET_SOKO()
    '        Try
    '            'SHT01.SuspendLayout()
    '            Dim D_SQL = "[SPC_CC_F101_I01] "
    '            ''-----------------------------------------------------------------------------------
    '            '
    '            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
    '            D_TBL = D_DAT.Tables(0)

    '            'SHT01.RowCount = D_TBL.Rows.Count
    '            '-----------------------------------------------------------------------------------
    '            '- 明細：
    '            '-----------------------------------------------------------------------------------
    '            For D_IDX = 0 To D_TBL.Rows.Count - 1 Step 1
    '                'With SHT01.Rows(D_IDX)
    '                '    .Cells(SHT01_CHB_SELECT).Value = 0
    '                '    .Cells(SHT01_DSP_SYUKA_SOKO).Value = D_TBL.Rows(D_IDX)("STOCK_BACD")
    '                '    .Cells(SHT01_DSP_SYUKA_SOKO_NAME).Value = D_TBL.Rows(D_IDX)("NAME")
    '                'End With
    '            Next
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            'SHT01.ResumeLayout()
    '        End Try

    '        '
    '    End Sub

    '#End Region

#Region "出荷待ち対象一覧取得"
    Private Function FNC_GET_DAT() As DataTable

        FNC_GET_DAT = Nothing
        Try
            'SHT_明細.SuspendLayout()
            Dim D_SQL = "[SPC_CC_F101_I02] "
            ''-----------------------------------------------------------------------------------
            '
            Dim L_DAT As DataSet = Utl_RDB.FNC_GET_DAT(D_SQL)
            If D_DAT.Tables.Count > 0 Then
                FNC_GET_DAT = D_DAT.Tables(0)
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'SHT_明細.ResumeLayout()
            If FNC_GET_DAT Is Nothing Then
                FNC_GET_DAT = New DataTable("EMPTY")
            End If
        End Try

        '
    End Function

#End Region
    '#Region "倉庫マスタ参照"



    '    ' ''' <summary>
    '    ' ''' 出荷倉庫参照
    '    ' ''' </summary>
    '    ' ''' <remarks></remarks>
    '    'Private Sub SUB_REF_SYUKA_SOKO()
    '    '    If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_DAY, TXT_SYUKA_DAY.Text)) Then
    '    '        '------------------------------------
    '    '        ' データ参照
    '    '        '------------------------------------
    '    '        Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
    '    '                              Utl_COM.FNC_UPD_USR & "," & _
    '    '                              Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY)
    '    '        If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_DAY, DSP_SYUKA_SOKO_NAME, D_SQL) Then
    '    '            'Call SUB_MSG_DSP(TXT_SYUKA_DAY)
    '    '        End If
    '    '        '------------------------------------
    '    '        ' キー追加
    '    '        '------------------------------------
    '    '        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_DAY, TXT_SYUKA_DAY.Text)
    '    '    End If
    '    'End Sub

    '#End Region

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