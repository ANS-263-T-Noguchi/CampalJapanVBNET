Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
'****************************************************************************************************
'*
'* Summary         : 部署別売上目標入力
'*
'* Create Date     : 2016/08/18
'* Author          : A263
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
''' 部署別売上目標入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CU_F501_I01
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
    '入力制御
    Const C_ST_ROW As Integer = 0
    Const C_ST_COL As Integer = 2
    Const C_ED_LIN As Integer = 1
    Const C_LAST_COL As String = "TXT_BIKO"         '最後のセルキー
    Const C_MAX_LINE As Integer = 12
    Private C_INT_MAX_ROW As Integer = 1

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
    Private D_PRG_ID As String = "frm_CU_F501_I01"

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
    Private D_PRG_VER As String = "Ver.2016.08.18"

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
    Const SHT_明細_TXT_NENGETSU As String = "TXT_NENGETSU"
    Const SHT_明細_TXT_URI_TARGET As String = "TXT_URI_TARGET"
    Const SHT_明細_TXT_ARARI_TARGET As String = "TXT_ARARI_TARGET"
    Const SHT_明細_TXT_BIKO As String = "TXT_BIKO"
    Const SHT_明細_TXT_URIAGE_GOKEI As String = "DSP_URIAGE_GOKEI"
    Const SHT_明細_TXT_ARARI_GOKEI As String = "DSP_ARARI_GOKEI"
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
    Public Property D_PRC_KBN As Integer = 1 '  1:売掛更新 2:買掛更新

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

    Private Sub frm_CU_F501_I01_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Call SUB_PRG_END()
    End Sub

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
            FNC_SET_MOD("U")
            SUB_MRS_INT()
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

    Private Sub frm_CU_F501_I01_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
        Try
            '座標格納
            If Not IsNothing(Me.ActiveControl) Then Utl_COM.P_FRM_LCN = Me.Location()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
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
                Case CMB_EIGYO_BUCD.Name
                    SUB_KEY_REF()


                    'Call SUB_REF_TANCD()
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
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT()
        Try
            Dim I As Integer = 0
            SHT_明細.SuspendLayout()
            SHT_明細.RowCount = 1 '-1
            SHT_明細.Rows.Clear()
            SHT_明細.RowCount = C_INT_MAX_ROW
            SHT_明細.CurrentCell.Value = ""
            '2012/10/28 清海 追加------------
            'SHT_CS_F202.CurrentCell..ActiveCell.Text = ""
            '--------------------------------

            'If SHT_CS_F20201.MaxMRows <> 0 Then
            '    SHT_CS_F20201.Clear()
            'End If
            '
            SHT_明細.ShortcutKeyManager.Unregister(Keys.Enter)
            SHT_明細.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Enter)
            SHT_明細.ShortcutKeyManager.Unregister(Keys.Tab)
            SHT_明細.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Tab)


            For I = 0 To SHT_明細.RowCount - 1 Step 1
                Call SUB_MRS_NEW_ROW(I)
                'SHT_CS_F202.Rows(I).Cells("CEL_行No").Value = I + 1
            Next
            SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(SHT_明細.RowCount - 1, SHT_明細_TXT_NENGETSU)

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.ResumeLayout()
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ELTABLLE 新規行初期化
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Public Sub SUB_MRS_NEW_ROW(ByVal P1 As Boolean)
        'ループカウンタ1
        Dim D_Loop1 As Integer = 0
        '追加行インデックス
        Dim D_AddRowIndex As Integer = 0
        '
        Try
            '新規行追加
            With SHT_明細
                '描画無効
                '.SuspendLayout()
                '.BeginUpdate()
                '追加行インデックスを設定
                .RowCount += 1
                D_AddRowIndex = .RowCount - 1
                '新規行追加
                '.InsertMRow(D_AddRowIndex, False)
                '新規行初期化
                Call Me.SUB_MRS_NEW_ROW(D_AddRowIndex)

                '
                If P1 Then
                    '新規行フォーカス
                    .CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(D_AddRowIndex, 0)
                    'シートフォーカス
                    prvFocus(SHT_明細) '.Focus()
                End If
                '
                'For D_Loop1 = 0 To .RowCount - 1 Step 1
                '    '行番号再設定
                '    '.Rows(D_Loop1).Cells("CEL_行No").Value = (D_Loop1 + 1).ToString()
                'Next
                '描画有効
                '.EndUpdate()
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'SHT_CS_F202.ResumeLayout()
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ELTABLLE 新規行初期化
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Public Sub SUB_MRS_NEW_ROW(ByVal P1 As Integer)
        Try
            With SHT_明細

                '2012/09/18 清海 ----------------------------------------
                'SUB_INT_ROW(SHT_CS_F202, "CEL_行No", P1) '背景色変更
                '--------------------------------------------------------
                '.Rows(P1).Cells(SHT_明細).Value = 1
                .Rows(P1).Cells(SHT_明細_TXT_NENGETSU).Value = ""
                .Rows(P1).Cells(SHT_明細_TXT_URI_TARGET).Value = Nothing
                .Rows(P1).Cells(SHT_明細_TXT_ARARI_TARGET).Value = Nothing
                .Rows(P1).Cells(SHT_明細_TXT_BIKO).Value = ""

                .Rows(P1).Cells(SHT_明細_TXT_NENGETSU).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(SHT_明細_TXT_URI_TARGET).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(SHT_明細_TXT_ARARI_TARGET).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(SHT_明細_TXT_BIKO).Style.BackColor = ConstantVariable.ObjectLostFocus

                '.Rows(P1).Cells("CEL_不良区分")..Editor = Utl_COM.FNC_SET_SHT_CS_F202_CMB("PC_M902_I301 235 ", "コード名称", "区分", False)
                '2012/10/11 伊藤 ----------------------------------------
                '.Item(P1, "CEL_不良区分").Text = 0 '初期値設定
                'Utl_COM.FNC_SHT_CS_F202_CMB_SET(.Item(P1, "CEL_不良区分"))
                '--------------------------------------------------------
                '.Rows(P1).Cells("TXT_BIKO").Value = ""
                '.Rows(P1).Cells("CEL_ロット管理区分").Value = ""
                '.Rows(P1).Cells(C_SHT_CS_F202_SURYO).Value = 0

            End With

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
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
                        Case SHT_明細_TXT_ARARI_TARGET, SHT_明細_TXT_URI_TARGET
                            SUB_SHT_CAL()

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
            FNC_SET_MOD("U")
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
            FNC_SET_MOD("D")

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
            Call SUB_KEY_CLR()
            '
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
        RemoveHandler TXT_締め年月.GotFocus, AddressOf TXT_GotFocus
        RemoveHandler TXT_締め年月.Leave, AddressOf TXT_Key_Leave
        RemoveHandler CMB_EIGYO_BUCD.GotFocus, AddressOf TXT_GotFocus
        RemoveHandler CMB_EIGYO_BUCD.Leave, AddressOf TXT_Key_Leave
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
        RemoveHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated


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
    ''' プログラム終了
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_PRG_END()
        Try
            Call Utl_Err.FNC_ERR_INT()
            Call Utl_RDB.FNC_DPS_TBL(D_TBL)
            Call Utl_RDB.FNC_DPS_DAT(D_DAT)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        AddHandler TXT_締め年月.GotFocus, AddressOf TXT_GotFocus
        AddHandler TXT_締め年月.Leave, AddressOf TXT_Key_Leave
        AddHandler CMB_EIGYO_BUCD.GotFocus, AddressOf TXT_GotFocus
        AddHandler CMB_EIGYO_BUCD.Leave, AddressOf TXT_Key_Leave
        AddHandler SHT_明細.CellEnter, AddressOf SHT_CellEnter
        AddHandler SHT_明細.CellValidating, AddressOf SHT_CellValidated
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

            PRG_TITLE = "部署別売上目標入力"

            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
           
            '--------------------------------------------------------
            ' 初期値を設定
            '--------------------------------------------------------
            ' 処理日
            '--------------------------------------------------------
            'D_S001_001 = UTL_MST.FNC_REF_S001_001()
            'If D_PRC_KBN = 1 Then
            D_S001_YYYYMM = UTL_MST.FNC_REF_S001_001()
            'Else
            'D_S001_YYYYMM = UTL_MST.FNC_REF_S001_902()
            'End If
            TXT_締め年月.Value = D_S001_YYYYMM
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
            Me.TXT_締め年月.Tag = ""
            Me.CMB_EIGYO_BUCD.Tag = -1
            Me.TXT_締め年月.Focus()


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
            'SHT01.RowCount = 0
            SHT_明細.RowCount = 1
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

            '----------------------------------------------
            '- CMB_ステータス区分設定
            '----------------------------------------------
            'ステータス区分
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

#Region "画面チェック"

    ''' <summary>
    ''' 画面チェック
    ''' </summary>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        Dim D_STS As Boolean = False
        Dim D_TORI_SQL As String = ""
        Dim D_TORI_TBL As DataTable = Nothing
        Dim DUP_CNT_ARR As New ArrayList
        '
        Try
            ' 未確定の入力の確定
            If Not SHT_明細.CurrentCellPosition.IsEmpty Then
                If Not ActiveControl Is Nothing Then
                    If ActiveControl.Equals(Me.SHT_明細) Then

                        If TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcNumber Then
                            SHT_明細.Rows(SHT_明細.CurrentCell.RowIndex).Cells(SHT_明細.CurrentCell.Name).Value = CType(ActiveControl, GrapeCity.Win.Editors.GcNumber).Value
                        ElseIf TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcTextBox Then
                            SHT_明細.Rows(SHT_明細.CurrentCell.RowIndex).Cells(SHT_明細.CurrentCell.Name).Value = CType(ActiveControl, GrapeCity.Win.Editors.GcTextBox).Text
                        End If
                    End If


                End If
            End If

            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            ''Keyチェック
            'If Not D_MOD.Equals("A") AndAlso Not D_KEY(D_RCV_LST_IDX.TXT_NYUKO_NO).Equals(TXT_NYUKO_NO.Text) Then
            '    MsgBox(CNS_COM.C_MSG_KEY_DEF, MsgBoxStyle.Exclamation, "キー値確認")
            '    STT_MSG.Panels(1).Text = ""
            '    D_RTN = False
            '    GoTo EXIT_FUNCTION
            'End If
            ''空白チェック
            'If Not D_MOD.Equals("A") Then
            '    If Utl_COM.FNC_CNV_NUL(TXT_NYUKO_NO.Text, "").Equals("") OrElse _
            '       Utl_COM.FNC_CNV_NUL(TXT_NYUKO_NO.Text, "0").Equals("0") Then
            '        Call Utl_Err.FNC_ERR_ADD(TXT_NYUKO_NO, LBL_NYUKO_NO, CNS_COM.C_MSG_MST_INP)
            '        D_RTN = False
            '    End If
            'End If
            ''
            'If Not D_MOD.Equals("D") Then
            '    If IsNothing(TXT_NYUKO_DAY.Value) Then
            '        Call Utl_Err.FNC_ERR_ADD(TXT_NYUKO_DAY, LBL_NYUKO_DAY, "入庫日を入力してください！") '  "入庫日を入力してください！")
            '        D_RTN = False
            '    End If
            '    If Utl_COM.FNC_CNV_NUL(CMB_TORI_KBN.Text, "").Equals("") Then
            '        Call Utl_Err.FNC_ERR_ADD(CMB_TORI_KBN, LBL_TORI_KBN, "入庫区分を選択してください！")
            '        D_RTN = False
            '    End If
            '    If Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Text, "").Equals("") Then
            '        Call Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, "入庫場所CDを入力してください！")
            '        D_RTN = False
            '    End If
            'End If

            'MultiRowSheetチェック処理							
            If Not D_MOD.Equals("D") Then
                For I = 0 To SHT_明細.RowCount - 1
                    '2012/12/20 追加					
                    With SHT_明細.Rows(I)
                        '入力されているかチェックをおこなう				
                        If Not Utl_COM.FNC_CNV_NUL(.Cells(SHT_明細_TXT_URI_TARGET).Value, 0).ToString().Equals("0") _
                            Or Not Utl_COM.FNC_CNV_NUL(.Cells(SHT_明細_TXT_ARARI_TARGET).Value, 0).ToString().Equals("0") Then
                            D_STS = True
                            'If .Item("CEL_不良区分").Text.Equals(String.Empty) Then
                            '    Call Utl_Err.FNC_ERR_ADD_MRS(SHT_明細01, "明細", "不良区分を入力してください！")
                            '    D_RTN = False
                            'End If
                        End If

                        'Utl_COM.FNC_CNV_NUL(.Cells("CEL_不良区分").Value, "").ToString.Equals(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(J).Cells("CEL_不良区分").Value, "").ToString) AndAlso _
                        For J = 0 To SHT_明細.RowCount - 1
                            If Utl_COM.FNC_CNV_NUL(.Cells(SHT_明細_TXT_NENGETSU).Value, "").ToString.Equals(Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(J).Cells(SHT_明細_TXT_NENGETSU).Value, "").ToString) And Not I.Equals(J) AndAlso I < J Then
                                '配列に存在しない値のみ設定		
                                If Not DUP_CNT_ARR.Contains(J) Then
                                    '重複行情報を取得設定	
                                    DUP_CNT_ARR.Add(J)
                                End If
                            End If
                        Next
                    End With '2012/12/20 追加					
                Next


            End If

            '
            '明細チェック
            If Not D_MOD.Equals("D") Then
                If Not D_STS Then
                    Call Utl_Err.ErrorControlAdd(Nothing, "明細", CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
            End If
            '
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            D_RTN = False

        Finally
            If Not IsNothing(D_TORI_TBL) Then
                D_TORI_TBL.Clear()
            End If
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 画面入力値検査(警告ダイアログ版)
    ''' 
    ''' </summary>
    ''' <param name="MSG_STR"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function SUB_SCR_CHK_WARN(ByRef MSG_STR As String) As Boolean
        Dim D_RTN As Boolean = False
        MSG_STR = String.Empty
        Try
            'MultiRowSheetチェック処理
            If Not D_MOD.Equals("D") Then
                For I = 0 To SHT_明細.RowCount - 1
                    'With SHT_明細.Rows(I)
                    '    If Not Utl_COM.FNC_CNV_NUL(.Cells(C_SHT_明細_HINCD).Value, "").ToString.Equals(String.Empty) Then
                    '        '入力された数量と在庫数の比較
                    '        If Utl_COM.FNC_CNV_NUL(.Cells(C_SHT_明細_SURYO).Value, 0) > Utl_COM.FNC_CNV_NUL(.Cells(C_SHT_明細_STOCK_SU).Value, 0) Then
                    '            MSG_STR += String.Format("{0}行目", I + 1) & Environment.NewLine
                    '            D_RTN = True
                    '        End If
                    '    End If
                    'End With
                Next
                'メッセージが設定されている場合の追記処理
                If MSG_STR.Length <> 0 Then
                    MSG_STR += String.Format("の有効在庫が不足しています！") & Environment.NewLine
                End If
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        SUB_SCR_CHK_WARN = D_RTN
        Exit Function
    End Function
    ''' <summary>
    ''' 在庫数チェック
    ''' </summary>
    ''' <remarks></remarks>
    Private Function FNC_STOCK_CHK(ByVal P1 As Integer) As Boolean
        Dim D_RTN As Boolean = True
        'Dim D_STS As Boolean = False
        Dim D_DTL As String = ""
        ''
        Try

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_FUNCTION:
        FNC_STOCK_CHK = D_RTN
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
        Dim I As Integer = 0
        Dim D_DTL(13) As String 'SHT_明細01格納
        '     Dim D_MRS_CMB As GrapeCity.Win.ElTabelle.Editors.SuperiorComboEditor
        'Dim D_CNT As Integer
        '
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim D_CNT_明細行 As Integer = 1
        Dim D_前番号 As String = ""
        Dim D_NOHIN_HAKO As String = ""
        '
        Try
            SHT_明細.EndEdit()
            '
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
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
            SHT_明細.EndEdit()
            With SHT_明細
                For I = 0 To .RowCount - 1 Step 1
                    If Not Utl_COM.FNC_CNV_NUL(.Rows(I).Cells(SHT_明細_TXT_URI_TARGET).Value, "0").Equals("0") _
                        Or Not Utl_COM.FNC_CNV_NUL(.Rows(I).Cells(SHT_明細_TXT_ARARI_TARGET).Value, "0").Equals("0") Then
                        D_DTL(0) = D_DTL(0) + Utl_COM.FNC_CNV_NUL(.Rows(I).Cells(SHT_明細_TXT_NENGETSU).DisplayText, "") & "|"
                        D_DTL(1) = D_DTL(1) + Utl_COM.FNC_CNV_NUL(.Rows(I).Cells(SHT_明細_TXT_URI_TARGET).Value, "0").ToString & "|"
                        D_DTL(2) = D_DTL(2) + Utl_COM.FNC_CNV_NUL(.Rows(I).Cells(SHT_明細_TXT_ARARI_TARGET).Value, "0").ToString & "|"
                    End If
                Next
            End With

            D_SQL = "SPC_CU_F501_U501 " & _
                    "'" & D_MOD & "'," & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "'," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_締め年月) & "," & _
                    Utl_RDB.FNC_SQL_VAL(Me.CMB_EIGYO_BUCD) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL(0)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL(1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_DTL(2))
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_TBL = D_DAT.Tables(0)
            '
            If D_TBL.Rows.Count > 0 Then

                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("ERR_ID")
                        Case "9999"
                            Call Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))
                            'Case "1", "2", "3"
                            '    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKO_NO, LBL_NYUKO_NO, D_TBL.Rows(I).Item("message"))
                            '    prvFocus(TXT_NYUKO_NO) '.Focus()
                            'Case 10
                            '    Call Utl_Err.FNC_ERR_ADD(CMB_TORI_KBN, LBL_TORI_KBN, D_TBL.Rows(I).Item("message"))
                            '    ' ↑ 2013/01/15 追加
                            'Case 1001
                            '    Call Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, D_TBL.Rows(I).Item("message"))
                            '    TXT_STOCK_BACD.BackColor = C_ERR_CLR
                            '    '2012/09/27 清海 明細チェック修正----------------------------------------
                        Case 2000, 2001, 2002, 2003, 2004 '2012.12.12 2004追加
                            Call Utl_Err.ErrorControlAdd(SHT_明細, _
                                 "明細", D_TBL.Rows(I).Item("内容"))
                            'Case 2002
                            '    D_ERR.FNC_ERR_ADD_MRS(SHT_明細01, _
                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("行NO"), _
                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("列NO"), _
                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("行IDX"), _
                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("内容"))
                            '------------------------------------------------------------------------
                        Case Else : Call Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("内容"))

                    End Select
                Next I
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            Else
                '正常終了
                If D_MOD.Equals("A") Then
                    MessageBox.Show("No：" & Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("NYUKO_NO"), "") & "で" & CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                Else
                    MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                End If
                '
                '
                If D_MOD.Equals("U") Then
                    'For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    '    D_KEY(I) = ""
                    'Next I
                    prvFocus(TXT_締め年月) '.Focus()
                    '
                ElseIf D_MOD.Equals("D") Then

                    'Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    'Call Ctl_USR_IFO.FNC_DEL_IFO()
                    prvFocus(TXT_締め年月) '.Focus()

                End If
                '
                FNC_SCR_INT()
                SUB_KEY_REF()
                '
                D_RTN = True
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_DAT) Then
                D_DAT.Clear()
            End If
        End Try
        '
EXIT_FUNCTION:
        FNC_CMD_EXC = D_RTN
        Exit Function
    End Function


#End Region

#Region "Reference"
    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_REF()
        Try
            If Not CMB_EIGYO_BUCD.SelectedIndex < 0 Then
                If CMB_EIGYO_BUCD.SelectedIndex.Equals(CMB_EIGYO_BUCD.Tag) _
                    And TXT_締め年月.Text.Equals(TXT_締め年月.Tag) Then
                    Exit Sub
                End If

                CMB_EIGYO_BUCD.Tag = CMB_EIGYO_BUCD.SelectedIndex
                TXT_締め年月.Tag = TXT_締め年月.Text

                D_SQL = "[SPC_CU_F501_I01] " & _
                     Utl_RDB.FNC_SQL_VAL(TXT_締め年月) & "," & _
                     Utl_RDB.FNC_SQL_VAL(CMB_EIGYO_BUCD)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                SUB_SHT_CLR(SHT_明細)
                If D_TBL.Rows.Count > 0 Then

                    '取得データ設定処理
                    Call FNC_SET_SHT_DAT(D_TBL)
                    '
                    Me.SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(0, SHT_明細_TXT_URI_TARGET)
                    'Else
                    'MsgBox("その入庫NOは登録されていません！", vbExclamation, "確　認")
                    'D_KEY(D_RCV_LST_IDX.TXT_NYUKO_NO) = ""
                    'prvFocus(TXT_NYUKO_NO) ' .Focus()
                    'TXT_NYUKO_NO.SelectAll()
                End If
                'D_KEY(0) = TXT_NYUKO_NO.Text
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' データ設定
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_SHT_DAT(ByRef P1 As DataTable)
        Try
            Dim I As Integer = 0
            If IsNothing(P1) Then GoTo EXIT_FUNCTION
            '
            With SHT_明細
                .SuspendLayout()
                If P1.Rows.Count <> 0 Then
                    .RowCount = P1.Rows.Count
                    For I = 0 To P1.Rows.Count - 1 Step 1
                        '新規行挿入
                        'Call SUB_ADD_ROW()

                        '各種データ設定
                        .Rows(I).Cells(SHT_明細_DSP_NO).Value = (I + 1).ToString
                        .Rows(I).Cells(SHT_明細_TXT_NENGETSU).Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("NENGETU"), "")
                        .Rows(I).Cells(SHT_明細_TXT_URI_TARGET).Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("URI_TARGET"), "")
                        .Rows(I).Cells(SHT_明細_TXT_ARARI_TARGET).Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("ARARI_TARGET"), "")
                        .Rows(I).Cells(SHT_明細_TXT_BIKO).Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("BIKO"), "")

                    Next
                End If
            End With
            '明細データ設定後における計算処理
            SUB_SHT_CAL()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.ResumeLayout()
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：MultiRowSheet計算処理
    '*
    '*  引数　　：なし
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    Private Sub SUB_SHT_CAL()
        Try
            Dim D_売上目標額 As Decimal '売上目標額
            Dim T_売上目標額 As Decimal '売上目標額合計
            Dim D_粗利目標額 As Decimal '粗利目標額
            Dim T_粗利目標額 As Decimal '粗利目標額合計
            '
            '合計算出
            For I = 0 To SHT_明細.RowCount - 1
                D_売上目標額 = Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(SHT_明細_TXT_URI_TARGET).Value, 0)
                '売上目標額合計計算
                T_売上目標額 = T_売上目標額 + D_売上目標額

                D_粗利目標額 = Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(SHT_明細_TXT_ARARI_TARGET).Value, 0)
                '売上目標額合計計算
                T_粗利目標額 = T_粗利目標額 + D_粗利目標額
            Next
            SHT_明細.ColumnFooters(0).Cells(SHT_明細_TXT_URIAGE_GOKEI).Value = T_売上目標額
            SHT_明細.ColumnFooters(0).Cells(SHT_明細_TXT_ARARI_GOKEI).Value = T_粗利目標額
        Catch ex As Exception
            Throw ex
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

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
            If Not FNC_SCR_CHK() Then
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
            ''
            SHT_明細.SuspendLayout()
            '
            'Call FNC_MRS_INT()
            SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
                With D_DAT_TBL.Tables(0).Rows(D_IDX)

                    SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("締行NO"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(SHT_明細_TXT_NENGETSU).Value = Utl_COM.FNC_CNV_NUL(.Item("NENGETSU"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(SHT_明細_TXT_URI_TARGET).Value = Utl_COM.FNC_CNV_NUL(.Item("URI_TARGET"), 0)
                    SHT_明細.Rows(D_IDX).Cells(SHT_明細_TXT_ARARI_TARGET).Value = Utl_COM.FNC_CNV_NUL(.Item("ARARI_TARGET"), 0)
                    SHT_明細.Rows(D_IDX).Cells(SHT_明細_TXT_BIKO).Value = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")

                End With
            Next
            '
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
    ' シートフォーマットエラー回避
    Private Sub SHT_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_明細.DataError
        e.Cancel = True
        'Call Utl_COM.FNC_ERR_RTN(e.Exception)
    End Sub
    Dim FocusLog As String = ""
    Private Sub prvFocus(ctrl As System.Windows.Forms.Control)
        FocusLog += Now.ToString & vbTab & ctrl.Name
        ctrl.Focus()
    End Sub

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
#Region "クラス定義"

    Public Class CustomMoveToNextContorol
        Implements GrapeCity.Win.MultiRow.IAction

        Public Function CanExecute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean Implements GrapeCity.Win.MultiRow.IAction.CanExecute
            Return True
        End Function

        Public ReadOnly Property DisplayName() As String Implements GrapeCity.Win.MultiRow.IAction.DisplayName
            Get
                Return Me.ToString()
            End Get
        End Property

        Private ReadOnly Property isLastCell(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean
            Get
                isLastCell = True
                'For I As Integer = target.CurrentCell.RowIndex To target.RowCount - 1

                '    Dim D_IDX As Integer = target.CurrentCell.CellIndex + 1
                '    If I <> target.CurrentCell.RowIndex Then
                '        D_IDX = 0
                '    End If

                '    'For J As Integer = D_IDX To target.Rows(I).Cells.Count - 1

                '    '    If Not target.Rows(I).Cells(J).ReadOnly _
                '    '        And target.Rows(I).Cells(J).TabStop = True Then
                '    '        isLastCell = False
                '    '        Exit Property
                '    '    End If
                '    'Next
                'Next
                If target.CurrentCellPosition.RowIndex = target.RowCount - 1 _
                    And target.CurrentCell.Name = C_LAST_COL Then
                    isLastCell = True
                Else
                    isLastCell = False
                End If

            End Get
        End Property
        'Private ReadOnly Property isLastCell(ByVal target As GcMultiRow) As Boolean
        '    Get
        '        Return (target.CurrentCellPosition.CellIndex = target.Rows(0).Cells.Count - 2)
        '    End Get
        'End Property

        Public Sub Execute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) Implements GrapeCity.Win.MultiRow.IAction.Execute

            If Not (isLastCell(target)) Then
                ' 最後のセル以外のセルでは次のセルへ移動します。 
                GrapeCity.Win.MultiRow.SelectionActions.MoveToNextCell.Execute(target)
            Else

                Try
                    If target.CurrentCell IsNot Nothing Then   ' 2011/07/12 A263
                        '未入力チェック
                        If target.Item(target.CurrentCellPosition.RowIndex, SHT_明細_TXT_ARARI_TARGET).Value IsNot Nothing _
                        Or target.Item(target.CurrentCellPosition.RowIndex, SHT_明細_TXT_URI_TARGET).Value IsNot Nothing Then

                            If Not target.Item(target.CurrentCellPosition.RowIndex, SHT_明細_TXT_NENGETSU).Value.ToString().Replace("0", "").Trim.Equals("") Then
                                ' １行追加
                                If target.CurrentCell.Name = C_LAST_COL AndAlso _
                                   target.CurrentCellPosition.RowIndex = target.Rows.Count - 1 AndAlso _
                                  target.CurrentCellPosition.RowIndex < C_MAX_LINE Then
                                    target.SuspendLayout()
                                    Try
                                        'SUB_RMV_EVT()  ' イベント削除
                                        'target.Rows.Add()
                                        'With target
                                        '    target.NotifyCurrentCellDirty(True)
                                        '    target.Rows.Insert(target.CurrentCellPosition.RowIndex + 1)
                                        '    Dim L_IDX As Integer = target.CurrentCellPosition.RowIndex + 1
                                        '    .Rows(L_IDX).Cells(SHT_明細_DSP_NO).Value = L_IDX + 1
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_NENGETSU).Value = Nothing
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_ARARI_TARGET).Value = Nothing
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_URI_TARGET).Value = Nothing
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_BIKO).Value = ""
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_NENGETSU).Style.BackColor = ConstantVariable.ObjectLostFocus
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_ARARI_TARGET).Style.BackColor = ConstantVariable.ObjectLostFocus
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_URI_TARGET).Style.BackColor = ConstantVariable.ObjectLostFocus
                                        '    .Rows(L_IDX).Cells(SHT_明細_TXT_BIKO).Style.BackColor = ConstantVariable.ObjectLostFocus

                                        'End With


                                    Catch ex As Exception
                                    Finally
                                        target.Update()
                                        'SUB_ADD_EVT()  ' イベント削除
                                    End Try
                                    Exit Sub
                                End If
                            End If

                        End If
                        If target.CurrentCell.Name = C_LAST_COL Then
                            ' 最後のセルでは次のコントロールへ移動します。 
                            GrapeCity.Win.MultiRow.ComponentActions.SelectNextControl.Execute(target)

                        End If
                    End If

                Catch ex As Exception
                    Call Utl_COM.FNC_ERR_RTN(ex)
                End Try
            End If
        End Sub


    End Class
    ''' <summary>
    ''' マルチロウのSHIFT＋ENTERによる移動
    ''' </summary>
    ''' <remarks></remarks>
    Public Class CustomMoveToPrevContorol
        Implements GrapeCity.Win.MultiRow.IAction

        Public Function CanExecute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean Implements GrapeCity.Win.MultiRow.IAction.CanExecute
            Return True
        End Function

        Public ReadOnly Property DisplayName() As String Implements GrapeCity.Win.MultiRow.IAction.DisplayName
            Get
                Return Me.ToString()
            End Get
        End Property


        Private ReadOnly Property isFirstCell(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean
            Get
                isFirstCell = True
                For I As Integer = target.CurrentCell.RowIndex To 0 Step -1

                    Dim D_IDX As Integer = target.CurrentCell.CellIndex - 1
                    If I <> target.CurrentCell.RowIndex Then
                        D_IDX = target.Rows(I).Cells.Count - 1
                    End If

                    For J As Integer = D_IDX To 0 Step -1

                        If Not target.Rows(I).Cells(J).ReadOnly _
                            And target.Rows(I).Cells(J).TabStop = True Then
                            isFirstCell = False
                            Exit Property
                        End If
                    Next
                Next

                Return target.CurrentCellPosition.RowIndex = target.RowCount - 1
            End Get
        End Property


        Public Sub Execute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) Implements GrapeCity.Win.MultiRow.IAction.Execute
            If Not (isFirstCell(target)) Then
                ' 最初のセル以外のセルでは次のセルへ移動します。 
                GrapeCity.Win.MultiRow.SelectionActions.MoveToPreviousCell.Execute(target)
            Else
                ' 最初のセルでは次のコントロールへ移動します。 
                GrapeCity.Win.MultiRow.ComponentActions.SelectPreviousControl.Execute(target)
            End If
        End Sub
    End Class

#End Region
#End Region


End Class