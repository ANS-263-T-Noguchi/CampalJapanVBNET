'****************************************************************************************************
'*
'* Summary         : 入庫入力
'*
'* Create Date     : 2015/12/01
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
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.Bars
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
Imports GrapeCity.Win.MultiRow.InputMan

''' <summary>
''' 入庫入力
''' </summary>  
''' <remarks></remarks>
Public Class frm_KC_SK001_I01



    '#Region "Member Variable"
    '    '入力制御
    '    Const C_ST_ROW As Integer = 0
    '    Const C_ST_COL As Integer = 1
    '    Const C_ED_LIN As Integer = 1
    '    Const C_LAST_COL As String = "TXT_BIKO"         '最後のセルキー
    '    Const C_MAX_LINE As Integer = 5000

    '    Private Enum D_RCV_LST_IDX As Integer
    '        TXT_入庫NO
    '        TXT_入庫区分CD
    '        TXT_入庫場所CD
    '        TXT_HNCD
    '        TXT_入庫NO2
    '    End Enum


    '    Private Const STOCK_BACD2 As String = "''"
    '    Private Const BAD_KBN As String = "0"
    '    ''' <summary>
    '    ''' フォーム名(表示用+テーブル追加)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_PRG_ID As String = "frm_KC_SK001_I01"

    '    ''' <summary>
    '    ''' SQL
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_SQL As String = ""

    '    ''' <summary>
    '    ''' データテーブル
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_TBL As New DataTable()

    '    ''' <summary>
    '    ''' データテーブル
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_DAT As New DataSet()

    '    ''' <summary>
    '    ''' モード設定
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_MOD As String = ""

    '    ''' <summary>
    '    ''' キー
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_KEY As String() = Nothing

    '    ''' <summary>
    '    ''' バージョン
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_PRG_VER As String = "Ver.2015.12.01"

    '    ''' <summary>
    '    ''' Multirow データ保存
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_SHT_KEY() As Object = {"", "", "", "", "", "", "", "", ""}

    '    ''' <summary>
    '    ''' 初期明細行数設定
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private C_INT_MAX_ROW As Integer = 1

    '    ''' <summary>
    '    ''' 商品コード保存用
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_HNCD As Object()

    '    ''' <summary>
    '    ''' 売単価保存用
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_URITAN As Object()

    '    ''' <summary>
    '    ''' 仕入単価保存用
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private D_SITAN As Object()

    '#End Region

    '#Region "Constructor"

    '    ''' <summary>
    '    ''' Constructor
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub New()
    '        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
    '        Utl_COM.P_FRM_WIT.show()
    '        ' この呼び出しは Windows フォーム デザイナで必要です。
    '        InitializeComponent()
    '        '
    '        ' InitializeComponent() 呼び出しの後に初期化を追加します。
    '        '
    '        Try
    '            '運用レベル取得/チェック
    '            'If Utl_COM.fnc_get.FNC_GET_UES_LVL(Me) Then
    '            '    '画面を閉じる
    '            '    Utl_COM.P_FRM_WIT.Hide()
    '            '    Me.Close()
    '            '    Me.Dispose()
    '            'End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Event Code (Common)"

    '    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '        Try
    '            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"
    '            'Utl_COM.FNC_CMB_SET(Me)
    '            Call SUB_PRG_INT()
    '            Call Utl_COM.AddCommonEvent(Me)

    '            ' フォーカスイベント
    '            AddHandler TXT_入庫日.GotFocus, AddressOf Me.TXT_GotFocus
    '            AddHandler TXT_入庫区分CD.GotFocus, AddressOf Me.TXT_GotFocus
    '            AddHandler TXT_入庫場所CD.GotFocus, AddressOf Me.TXT_GotFocus
    '            AddHandler TXT_入庫NO.GotFocus, AddressOf Me.TXT_GotFocus
    '            AddHandler TXT_備考.GotFocus, AddressOf Me.TXT_GotFocus

    '            '入力値変更イベント
    '            AddHandler TXT_入庫区分CD.TextChanging, AddressOf Me.Number_TextChanging
    '            'AddHandler TXT_入庫場所CD.TextChanging, AddressOf Me.Number_TextChanging

    '            '入力終了イベント
    '            AddHandler TXT_入庫区分CD.Leave, AddressOf Me.TXT_Key_Leave
    '            AddHandler TXT_入庫場所CD.Leave, AddressOf Me.TXT_Key_Leave
    '            AddHandler TXT_入庫NO.Leave, AddressOf Me.TXT_Key_Leave

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
    '        Try
    '            Utl_COM.P_FRM_WIT.Hide()
    '            Me.Show()
    '            Me.Activate()

    '            prvFocus(TXT_入庫日)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub
    '    Private Sub frm_KC_SK001_I01_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
    '        Try
    '            '座標格納
    '            If Not IsNothing(Me.ActiveControl) Then Utl_COM.P_FRM_LCN = Me.Location()
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub
    '    Private Sub STT_MSG_PanelClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.StatusBarPanelClickEventArgs) Handles STT_MSG.PanelClick
    '        Try
    '            If STT_MSG.Panels(0).Equals(e.StatusBarPanel) Then
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub
    '    Private Sub Frm_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    '        Try
    '            Call SUB_PRG_END()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
    '        Dim D_CTL As Control = Nothing
    '        '
    '        Try
    '            'ファンクションキーに割り付けられた設定を無効化
    '            e.Handled = True
    '            '
    '            D_CTL = Me.ActiveControl
    '            'Select Case TypeName(D_CTL)
    '            '    Case "GcNumber", "GcCombo", "GcDate", "GcTextBox"
    '            '        Call TXT_Key_Leave(D_CTL, New System.EventArgs())
    '            '    Case "GcMultiRow"
    '            '        'Call MultiRowSheet_LeaveCell(D_CTL, Nothing)
    '            'End Select
    '            '
    '            Select Case e.Key
    '                Case GrapeCity.Win.Bars.ButtonKeys.F1
    '                    Call SUB_F01()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F2
    '                    Call SUB_F02()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F3
    '                    Call SUB_F03()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F4
    '                    Call SUB_F04()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F5
    '                    Call SUB_F05()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F6
    '                    Call SUB_F06()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F7
    '                    Call SUB_F07()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F8
    '                    Call SUB_F08()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F9
    '                    Call SUB_F09()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F10
    '                    Call SUB_F10()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F11
    '                    Call SUB_F11()
    '                Case GrapeCity.Win.Bars.ButtonKeys.F12
    '                    Call SUB_F12()
    '                Case Else
    '                    GoTo EXIT_SUB
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    '        Try
    '            Me.Refresh()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Event Code (MultiRow)"

    '    Private Sub SHT_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs) Handles SHT.CellEnter
    '        Try
    '            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
    '            If SHT.CurrentCellPosition.IsEmpty Then
    '                Exit Sub
    '            End If
    '            Select Case e.CellName
    '                Case "TXT_HNCD"
    '                    D_SHT_KEY(0) = "" & SHT.Rows(e.RowIndex).Item(e.CellName).Value
    '                Case "TXT_NYUKO_SU"
    '                    D_SHT_KEY(1) = "" & SHT.Rows(e.RowIndex).Item(e.CellName).Value
    '                Case "TXT_LOT_NO"
    '                    D_SHT_KEY(3) = "" & SHT.Rows(e.RowIndex).Item(e.CellName).Value
    '                    '----------------------------------------------------------------------------
    '            End Select
    '            SUB_BTN_CTL()
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        ''
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub SHT_CellValidated(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs) Handles SHT.CellValidating
    '        Dim D_RTN As Boolean = True
    '        Try
    '            Select Case e.Scope
    '                Case GrapeCity.Win.MultiRow.CellScope.Row
    '                    Select Case e.CellName
    '                        Case "TXT_HNCD"
    '                            If Not Utl_COM.FNC_CNV_NUL(SHT.Rows(e.RowIndex).Cells("TXT_HNCD").Value, "0").ToString = "0" Then

    '                                If Not D_SHT_KEY(0).Equals(SHT.Rows(e.RowIndex).Cells("TXT_HNCD").Value) Then
    '                                    D_SHT_KEY(0) = Utl_COM.FNC_CNV_NUL(SHT.Rows(e.RowIndex).Cells("TXT_HNCD").Value, "0")
    '                                    '
    '                                    D_RTN = SUB_REF_101(CInt(e.RowIndex))
    '                                    '
    '                                    'D_SHT_KEY(0) = SHT.Rows(e.RowIndex).Item("TXT_商品CD").Value
    '                                    If Not D_RTN Then
    '                                        e.Cancel = True
    '                                    Else
    '                                        If SHT.Rows(e.RowIndex).Item("TXT_HNCD").Value = Nothing Then
    '                                            SHT.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(e.RowIndex, "TXT_HNCD")
    '                                        Else
    '                                            SHT.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(e.RowIndex, "TXT_NYUKO_SU")
    '                                        End If
    '                                    End If
    '                                End If
    '                                '
    '                            End If
    '                            Call SUB_CAL_ZAI()
    '                            Call SUB_MRS_CAL()

    '                        Case "TXT_NYUKO_SU"
    '                            Call SUB_CAL_ZAI()
    '                            Call SUB_MRS_CAL()

    '                    End Select
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 
    '    ''' </summary>
    '    ''' <param name="GcComboBoxCell"></param>
    '    ''' <param name="Data"></param>
    '    ''' <remarks></remarks>
    '    Public Shared Sub SetGcComboBoxCellList(ByRef GcComboBoxCell As GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell, ByVal Data As DataTable)
    '        Dim I As Integer = 0
    '        Dim D_Combox As GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell = Nothing
    '        Dim D_Template As GrapeCity.Win.MultiRow.Template = Nothing
    '        If GcComboBoxCell Is Nothing Then
    '            GoTo EXIT_SUB
    '        End If
    '        ' 
    '        D_Combox = GcComboBoxCell
    '        'setting column header
    '        D_Combox.Value = Nothing
    '        Call D_Combox.ListColumns.Clear()
    '        D_Combox.DataSource = Data

    '        D_Combox.ListHeaderPane.Visible = False
    '        'view text
    '        D_Combox.ListColumns(0).Visible = False
    '        D_Combox.ListColumns(1).Width = GcComboBoxCell.Width
    '        'not view text
    '        If Data.Columns.Count > 2 Then
    '            D_Combox.ListColumns(2).Width = GcComboBoxCell.Width
    '            For I = 3 To Data.Columns.Count - 1
    '                D_Combox.ListColumns(I).Visible = False
    '            Next
    '        End If
    '        '
    '        D_Combox.DropDown.Width = GcComboBoxCell.Width
    '        D_Combox.ValueSUBItemIndex = 1
    '        D_Combox.TextSUBItemIndex = 0
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region


    '#Region "Event Code (individual)"

    '    Private Sub TXT_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)

    '        '
    '        Try
    '            Call SUB_BTN_CTL()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try

    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub Number_TextChanging(ByVal sender As Object, ByVal e As GrapeCity.Win.Editors.TextChangingEventArgs)
    '        Try
    '            If e.Result = "" Then
    '                sender.Clear()
    '                sender.Value = Nothing
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

    '        Try
    '            Select Case sender.Name
    '                Case "TXT_入庫NO"
    '                    Call SUB_KEY_REF()

    '                Case "TXT_入庫区分CD"
    '                    Call SUB_REF_902()
    '                Case "TXT_入庫場所CD"
    '                    Call SUB_REF_001(0)
    '                Case Else
    '                    GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region " LeaveEvent "

    '#End Region

    '#Region "FunctionKey Code"

    '    Protected Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal keyData As System.Windows.Forms.Keys) As Boolean
    '        Const WM_KEYDOWN As Integer = &H100
    '        Const WM_SYSKEYDOWN As Integer = &H104
    '        If ((msg.Msg = WM_KEYDOWN) OrElse (msg.Msg = WM_SYSKEYDOWN)) Then
    '            Select Case keyData
    '                'F10 が Window 標準の機能を捉えるので強制置換
    '                Case Keys.F10
    '                    Call SUB_F10()
    '                    Return True
    '            End Select
    '        End If
    '        Return MyBase.ProcessCmdKey(msg, keyData)
    '    End Function

    '    ''' <summary>
    '    ''' F1 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F01()
    '        Try
    '            Call SUB_SET_MOD("A")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '    End Sub

    '    ''' <summary>
    '    ''' F2 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F02()
    '        Try
    '            Call SUB_SET_MOD("U")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F3 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F03()
    '        Try
    '            Call SUB_SET_MOD("D")
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F4 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F04()
    '        Try
    '            Call SUB_DSP_LST()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F5 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F05()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F6 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F06()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F7 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F07()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F8 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F08()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F9 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F09()
    '        Try
    '            Call FNC_CMD_EXC()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F10 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F10()
    '        Try
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F11 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F11()
    '        Try
    '            Call SUB_DSP_FND()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' F12 処理
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_F12()
    '        Try
    '            If D_MOD.Equals("M") Then
    '                Me.Close()
    '            Else
    '                Call SUB_SET_MOD("M")
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "Processing Code"

    '#Region "初期化"

    '    ''' <summary>
    '    ''' プログラム初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_PRG_INT()
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            '
    '            ImeMode = ImeMode.Off
    '            '
    '            Call Ctl_MOD_IFO1.FNC_SET_IFO()
    '            Call Utl_COM.FNC_SCR_CLR(Me)
    '            '
    '            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
    '            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                D_KEY(I) = ""
    '            Next I
    '            '   
    '            'Call SUB_SCR_INT() 'CALL SUB_SET_MODE
    '            ''
    '            'Call SUB_MRS_INT()'CALL SUB_SET_MODE
    '            '   
    '            Call SUB_SET_MOD("A")
    '            SUB_SCR_INT()
    '            '
    '            Me.ActiveControl = Me.TXT_入庫NO ' ロード時フォーカス設定
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 画面初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SCR_INT()
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            '
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Call Utl_COM.FNC_TXT_CLR(Me)
    '            DSP_前回入庫NO.BackColor = SystemColors.Info

    '            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入庫入力")

    '            Call Ctl_USR_IFO.FNC_CLR_IFO()

    '            TXT_入庫日.Value = Date.Parse(Date.Today.ToString("yyyy/MM/dd"))
    '            Call SUB_REF_000("001")
    '            '合計配色初期化
    '            Call SUB_DSP_CLR(DSP_数量合計)
    '            Call SUB_MRS_INT()
    '            TXT_入庫場所CD.Tag = ""
    '            '
    '            For I = 0 To D_KEY.Length - 1
    '                D_KEY(I) = ""
    '            Next

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 初期設定メイン1
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SET_INI_MAIN1()
    '        Try
    '            '注文番号を初期化
    '            'Me.TXT_伝票番号.Text = ""
    '            '出荷日にシステムデートを設定
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' 画面初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_MRS_INT()
    '        Try
    '            Dim I As Integer = 0
    '            SHT.SuspendLayout()
    '            SHT.RowCount = 1 '-1
    '            SHT.Rows.Clear()
    '            SHT.CurrentCell.Value = ""
    '            '2012/10/28 清海 追加------------
    '            'SHT.CurrentCell..ActiveCell.Text = ""
    '            '--------------------------------

    '            'If SHT01.MaxMRows <> 0 Then
    '            '    SHT01.Clear()
    '            'End If
    '            '
    '            SHT.RowCount = C_INT_MAX_ROW
    '            SHT.ShortcutKeyManager.Unregister(Keys.Enter)
    '            SHT.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Enter)
    '            SHT.ShortcutKeyManager.Unregister(Keys.Tab)
    '            SHT.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Tab)


    '            For I = 0 To SHT.RowCount - 1 Step 1
    '                Call SUB_MRS_NEW_ROW(I)
    '                'SHT.Rows(I).Cells("CEL_行No").Value = I + 1
    '            Next

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            SHT.ResumeLayout()
    '        End Try
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' ELTABLLE KeyEvent
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_SHT_NEW_ROW()
    '        Try
    '            Call Me.SUB_MRS_NEW_ROW(False)
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' ELTABLLE 新規行初期化
    '    ''' </summary>
    '    ''' <param name="P1"></param>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_MRS_NEW_ROW(ByVal P1 As Boolean)
    '        'ループカウンタ1
    '        Dim D_Loop1 As Integer = 0
    '        '追加行インデックス
    '        Dim D_AddRowIndex As Integer = 0
    '        '
    '        Try
    '            '新規行追加
    '            With SHT
    '                '描画無効
    '                '.SuspendLayout()
    '                '.BeginUpdate()
    '                '追加行インデックスを設定
    '                .RowCount += 1
    '                D_AddRowIndex = .RowCount - 1
    '                '新規行追加
    '                '.InsertMRow(D_AddRowIndex, False)
    '                '新規行初期化
    '                Call Me.SUB_MRS_NEW_ROW(D_AddRowIndex)
    '                '
    '                If P1 Then
    '                    '新規行フォーカス
    '                    .CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(D_AddRowIndex, 0)
    '                    'シートフォーカス
    '                    prvFocus(SHT) '.Focus()
    '                End If
    '                '
    '                'For D_Loop1 = 0 To .RowCount - 1 Step 1
    '                '    '行番号再設定
    '                '    '.Rows(D_Loop1).Cells("CEL_行No").Value = (D_Loop1 + 1).ToString()
    '                'Next
    '                '描画有効
    '                '.EndUpdate()
    '            End With
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            'SHT.ResumeLayout()
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' ELTABLLE 新規行初期化
    '    ''' </summary>
    '    ''' <param name="P1"></param>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_MRS_NEW_ROW(ByVal P1 As Long)
    '        Try
    '            With SHT

    '                '2012/09/18 清海 ----------------------------------------
    '                'SUB_INT_ROW(SHT, "CEL_行No", P1) '背景色変更
    '                '--------------------------------------------------------

    '                .Rows(P1).Cells("TXT_HNCD").Value = 0
    '                .Rows(P1).Cells("TXT_HNCDNM").Value = ""
    '                .Rows(P1).Cells("TXT_SIZE").Value = ""
    '                .Rows(P1).Cells("TXT_SURYO_TANI").Value = ""
    '                .Rows(P1).Cells("TXT_LOT_NO").Value = ""
    '                .Rows(P1).Cells("TXT_RENRYO").Value = 0
    '                .Rows(P1).Cells("TXT_STOCK_SU").Value = 0

    '                '.Rows(P1).Cells("CEL_不良区分")..Editor = Utl_COM.FNC_SET_SHT_CMB("PC_M902_I301 235 ", "コード名称", "区分", False)
    '                '2012/10/11 伊藤 ----------------------------------------
    '                '.Item(P1, "CEL_不良区分").Text = 0 '初期値設定
    '                'Utl_COM.FNC_SHT_CMB_SET(.Item(P1, "CEL_不良区分"))
    '                '--------------------------------------------------------
    '                .Rows(P1).Cells("TXT_BIKO").Value = ""
    '                '.Rows(P1).Cells("CEL_ロット管理区分").Value = ""
    '                .Rows(P1).Cells("TXT_NYUKO_SU").Value = ""
    '            End With
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '    Public Sub SUB_MRS_DEL_ROW(ByVal P1 As Boolean)
    '        Try
    '            Dim I As Integer = 0
    '            Dim D_ACT_ROW As Integer = 0
    '            Dim D_MAX_ROW As Integer = 0
    '            '
    '            With SHT
    '                If .RowCount > 1 AndAlso Not IsNothing(.CurrentCell) Then
    '                    .SuspendLayout()
    '                    '
    '                    D_ACT_ROW = .CurrentCell.RowIndex
    '                    D_MAX_ROW = .RowCount

    '                    .Rows.RemoveAt(D_ACT_ROW)
    '                    .RowCount = .RowCount - 1


    '                    'For I = 0 To .RowCount - 1 Step 1
    '                    '    .Rows(I).Cells("CEL_行No").Value = CStr(I + 1)
    '                    'Next

    '                    If .RowCount > 1 Then
    '                        D_SHT_KEY(0) = "" & .Rows(.CurrentCell.RowIndex).Cells("TXT_HNCD").Value
    '                    End If
    '                    '
    '                    .CurrentCell.Style.BackColor = C_TXT_GOT_CLR

    '                ElseIf .RowCount = 1 AndAlso Not IsNothing(.CurrentCell) Then
    '                    Call SUB_MRS_INT()
    '                End If

    '                '
    '                If P1 Then
    '                    'シートフォーカス
    '                    prvFocus(SHT) ' .Focus()
    '                End If
    '            End With
    '            '
    '            Call SUB_MRS_CAL()

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            SHT.ResumeLayout()
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub
    '    ''' <summary>
    '    ''' ELTABLLE 合計数量計算
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_MRS_CAL()
    '        Try
    '            Dim I As Integer = 0
    '            '2012/12/17 清海 型修正
    '            Dim D_SUM As Double = 0

    '            For I = 0 To SHT.RowCount - 1 Step 1
    '                D_SUM += Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Cells("TXT_NYUKO_SU").Value, 0)
    '            Next

    '            '2012/12/19 修正 -------------------------------------------
    '            '2012/12/17 清海 修正
    '            'DSP_数量合計.Value = D_SUM

    '            '項目表示(マイナス値対応)
    '            Utl_COM.FNC_SET_NUM(DSP_数量合計, D_SUM)
    '            With DSP_数量合計
    '                If .Value >= 0 Then
    '                    .DisabledForeColor = .ForeColor
    '                Else
    '                    .DisabledForeColor = .NegativeColor
    '                End If
    '            End With

    '            '----------------------------------------------------------

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '#End Region

    '    ''' <summary>
    '    ''' 処理モードセット
    '    ''' </summary>
    '    ''' <param name="P1">モード</param>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SET_MOD(ByVal P1 As String)
    '        Dim I As Integer = 0
    '        Dim D_前番号 As String = ""
    '        '
    '        Try
    '            D_MOD = P1
    '            '
    '            Call Utl_Err.FNC_ERR_INT()
    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
    '            '
    '            TXT_入庫NO.Enabled = True

    '            'モード別処理
    '            Select Case P1
    '                Case "A"
    '                    'Call SUB_SCR_INT()
    '                    TXT_入庫NO.Enabled = False
    '                    TXT_入庫区分CD.Enabled = True


    '                    TXT_入庫NO.Text = ""
    '                    prvFocus(TXT_入庫日) 'Focus()
    '                    'TXT_取引日.Value = TXT_入庫日.Value
    '                    '2012/11/20 在庫再計算追加
    '                    Call SUB_CAL_ZAI()

    '                    '2012/12/19 数量計算追加
    '                    Call SUB_MRS_CAL()
    '                    '
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                    '
    '                Case "U"
    '                    D_前番号 = DSP_前回入庫NO.Text

    '                    'Call SUB_SCR_INT()

    '                    DSP_前回入庫NO.Text = D_前番号


    '                    TXT_入庫NO.Enabled = True
    '                    prvFocus(TXT_入庫NO) '.Focus()
    '                    TXT_入庫区分CD.Enabled = False

    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    '
    '                Case "D"
    '                    D_前番号 = DSP_前回入庫NO.Text

    '                    'Call SUB_SCR_INT()

    '                    DSP_前回入庫NO.Text = D_前番号

    '                    TXT_入庫NO.Enabled = True
    '                    prvFocus(TXT_入庫NO) '.Focus()
    '                    TXT_入庫区分CD.Enabled = False

    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_EXC
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
    '                    '
    '                Case "M"
    '                    'D_前番号 = TXT_前回入庫NO.Text
    '                    Call SUB_SCR_INT()
    '                    Call SUB_MRS_INT()

    '                    'TXT_前回入庫NO.Text = D_前番号
    '                    prvFocus(TXT_入庫NO) ' .Focus()
    '                    FNC_KEY.KeySets(0).Item(0).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(2).Enabled = True
    '                    FNC_KEY.KeySets(0).Item(8).Enabled = False
    '                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_MUE
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                Case Else
    '                    GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


    '    ''' <summary>
    '    ''' 在庫再計算
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_CAL_ZAI()
    '        Dim D_TBL As DataTable = Nothing
    '        Try
    '            Dim I As Integer = 0
    '            Dim D_DTL() As String = {"", "", "", "", ""}

    '            '入庫場所の入力がない場合は再計算させない
    '            If TXT_入庫場所CD.Text.Length = 0 AndAlso TXT_入庫場所CD.Text.Length = 0 Then

    '                '1行以上明細がある場合在庫数初期化
    '                Call SUB_INT_ZAI()
    '                '
    '                GoTo EXIT_FUNCTION
    '            End If

    '            If SHT.RowCount > 0 Then
    '                '明細を格納
    '                For I = 0 To SHT.RowCount - 1 Step 1
    '                    With SHT
    '                        '品目の入力が無い場合は、再計算させない
    '                        If Utl_COM.FNC_CNV_NUL(.Rows(I).Cells("TXT_HNCD").Value, "").ToString.Length > 0 Then
    '                            D_DTL(0) &= CStr(I) & "|"
    '                            D_DTL(1) &= .Item(I, "TXT_HNCD").Value & "|"
    '                            D_DTL(2) &= .Item(I, "TXT_LOT_NO").Value & "|"
    '                            D_DTL(3) &= "0|"
    '                            D_DTL(4) &= "0|"
    '                        End If
    '                    End With
    '                Next

    '                '在庫再計算を行う
    '                If Not D_DTL(0).Equals("") Then
    '                    '2012/12/19 修正 -------------------------------------------

    '                    'D_SQL = "PS_F001_I404 " & _
    '                    '         Utl_COM.FNC_SQL_VAL(TXT_入庫NO) & "," & _
    '                    '         Utl_COM.FNC_SQL_VAL(TXT_入庫場所CD) & "," & _
    '                    '         Utl_COM.FNC_SQL_VAL(TXT_入庫場所支店CD) & "," & _
    '                    '        "'" & D_DTL(0) & "'," & _
    '                    '        "'" & D_DTL(1) & "'," & _
    '                    '        "'" & D_DTL(2) & "'," & _
    '                    '        "'" & D_DTL(3) & "'," & _
    '                    '        "'" & D_DTL(4) & "'"

    '                    D_SQL = "SPC_KS_F001_I403 " & _
    '                      Utl_RDB.FNC_SQL_VAL(Me.TXT_入庫NO) & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(TXT_入庫場所CD) & "," & _
    '                       STOCK_BACD2 & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(D_DTL(0)) & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(D_DTL(1)) & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(D_DTL(2)) & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(D_DTL(3)) & "," & _
    '                      Utl_RDB.FNC_SQL_VAL(D_DTL(4))

    '                    '-----------------------------------------------------------

    '                    '
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                    '
    '                    If D_TBL.Rows.Count > 0 Then
    '                        For I = 0 To D_TBL.Rows.Count - 1 Step 1
    '                            Utl_COM.FNC_SET_NUM(SHT.Rows(I).Cells("TXT_STOCK_SU"), D_TBL.Rows(I).Item("STOCK_SU"))
    '                        Next
    '                    Else
    '                        Call SUB_INT_ZAI()
    '                    End If
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 在庫表示部分初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_INT_ZAI()

    '        Try
    '            Dim I As Integer = 0
    '            '
    '            '1行以上明細がある場合在庫数初期化
    '            If SHT.RowCount > 0 Then
    '                For I = 0 To SHT.RowCount - 1 Step 1
    '                    SHT.Item(I, "TXT_STOCK_SU").Value = 0
    '                Next
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub
    '    ''' <summary>
    '    ''' プログラム終了
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_PRG_END()
    '        Try
    '            Call Utl_Err.FNC_ERR_INT()
    '            Call Utl_RDB.FNC_DPS_TBL(D_TBL)
    '            Call Utl_RDB.FNC_DPS_DAT(D_DAT)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#Region "画面チェック"

    '    ''' <summary>
    '    ''' 画面チェック
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Function SUB_SCR_CHK() As Boolean
    '        Dim D_RTN As Boolean = True
    '        Dim D_STS As Boolean = False
    '        Dim D_TORI_SQL As String = ""
    '        Dim D_TORI_TBL As DataTable = Nothing
    '        Dim DUP_CNT_ARR As New ArrayList
    '        '
    '        Try
    '            ' 未確定の入力の確定
    '            If Not SHT.CurrentCellPosition.IsEmpty Then
    '                If Not ActiveControl Is Nothing Then
    '                    If ActiveControl.Equals(Me.SHT) Then

    '                        If TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcNumber Then
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells(SHT.CurrentCell.Name).Value = CType(ActiveControl, GcNumber).Value
    '                        ElseIf TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcTextBox Then
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells(SHT.CurrentCell.Name).Value = CType(ActiveControl, GcTextBox).Text
    '                        End If
    '                    End If


    '                End If
    '            End If

    '            STT_MSG.Panels(0).Width = 0
    '            STT_MSG.Panels(1).Text = ""
    '            Call Utl_Err.FNC_ERR_INT()
    '            'Keyチェック
    '            If Not D_MOD.Equals("A") AndAlso Not D_KEY(D_RCV_LST_IDX.TXT_入庫NO).Equals(TXT_入庫NO.Text) Then
    '                MsgBox(CNS_COM.C_MSG_KEY_DEF, MsgBoxStyle.Exclamation, "キー値確認")
    '                STT_MSG.Panels(1).Text = ""
    '                D_RTN = False
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '空白チェック
    '            If Not D_MOD.Equals("A") Then
    '                If Utl_COM.FNC_CNV_NUL(TXT_入庫NO.Text, "").Equals("") OrElse _
    '                   Utl_COM.FNC_CNV_NUL(TXT_入庫NO.Text, "0").Equals("0") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_入庫NO, LBL_入庫NO, CNS_COM.C_MSG_MST_INP)
    '                    D_RTN = False
    '                End If
    '            End If
    '            '
    '            If Not D_MOD.Equals("D") Then
    '                If IsNothing(TXT_入庫日.Value) Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_入庫日, LBL_入庫日, "入庫日を入力してください！") '  "入庫日を入力してください！")
    '                    D_RTN = False
    '                End If
    '                If Utl_COM.FNC_CNV_NUL(TXT_入庫区分CD.Text, "").Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_入庫区分CD, LBL_入庫区分, "入庫区分を選択してください！")
    '                    D_RTN = False
    '                End If
    '                If Utl_COM.FNC_CNV_NUL(TXT_入庫場所CD.Text, "").Equals("") Then
    '                    Call Utl_Err.FNC_ERR_ADD(TXT_入庫場所CD, LBL_入庫場所CD, "入庫場所CDを入力してください！")
    '                    D_RTN = False
    '                End If
    '            End If

    '            'MultiRowSheetチェック処理							
    '            If Not D_MOD.Equals("D") Then
    '                For I = 0 To SHT.RowCount - 1
    '                    '2012/12/20 追加					
    '                    With SHT.Rows(I)
    '                        '入力されているかチェックをおこなう				
    '                        If Not Utl_COM.FNC_CNV_NUL(.Cells("TXT_HNCD").Value, "").ToString().Equals(String.Empty) Then
    '                            D_STS = True
    '                            If Utl_COM.FNC_CNV_NUL(.Item("TXT_NYUKO_SU").Value, 0) = 0 Then
    '                                Call Utl_Err.ErrorControlAdd(SHT, "数量", "数量を入力してください！")
    '                                D_RTN = False
    '                            End If
    '                            'If .Item("CEL_不良区分").Text.Equals(String.Empty) Then
    '                            '    Call Utl_Err.FNC_ERR_ADD_MRS(SHT01, "明細", "不良区分を入力してください！")
    '                            '    D_RTN = False
    '                            'End If
    '                        End If
    '                        If Utl_COM.FNC_CNV_NUL(.Cells("TXT_LOT_KBN").Value, "").ToString.Equals("1") AndAlso _
    '                           Utl_COM.FNC_CNV_NUL(.Cells("TXT_LOT_NO").Value, "").ToString.Equals(String.Empty) Then
    '                            Call Utl_Err.ErrorControlAdd(SHT, "LOT番号", "LOT管理によりLOT-NOを入力してください！")
    '                            D_RTN = False
    '                        End If


    '                        '重複行チェック処理				
    '                        'Utl_COM.FNC_CNV_NUL(.Cells("CEL_不良区分").Value, "").ToString.Equals(Utl_COM.FNC_CNV_NUL(SHT.Rows(J).Cells("CEL_不良区分").Value, "").ToString) AndAlso _
    '                        For J = 0 To SHT.RowCount - 1
    '                            If Utl_COM.FNC_CNV_NUL(.Cells("TXT_HNCD").Value, "").ToString.Equals(Utl_COM.FNC_CNV_NUL(SHT.Rows(J).Cells("TXT_HNCD").Value, "").ToString) AndAlso _
    '                               Utl_COM.FNC_CNV_NUL(.Cells("TXT_LOT_NO").Value, "").ToString.Equals(Utl_COM.FNC_CNV_NUL(SHT.Rows(J).Cells("TXT_LOT_NO").Value, "").ToString) AndAlso _
    '                               Not I.Equals(J) AndAlso I < J Then
    '                                '配列に存在しない値のみ設定		
    '                                If Not DUP_CNT_ARR.Contains(J) Then
    '                                    '重複行情報を取得設定	
    '                                    DUP_CNT_ARR.Add(J)
    '                                End If
    '                            End If
    '                        Next
    '                    End With '2012/12/20 追加					
    '                Next


    '            End If

    '            '
    '            '明細チェック
    '            If Not D_MOD.Equals("D") Then
    '                If Not D_STS Then
    '                    Call Utl_Err.ErrorControlAdd(Nothing, "明細", CNS_COM.C_MSG_MST_INP)
    '                    D_RTN = False
    '                End If
    '            End If
    '            '
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            D_RTN = False

    '        Finally
    '            If Not IsNothing(D_TORI_TBL) Then
    '                D_TORI_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        SUB_SCR_CHK = D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' 画面入力値検査(警告ダイアログ版)
    '    ''' 
    '    ''' </summary>
    '    ''' <param name="MSG_STR"></param>
    '    ''' <returns></returns>
    '    ''' <remarks></remarks>
    '    Private Function SUB_SCR_CHK_WARN(ByRef MSG_STR As String) As Boolean
    '        Dim D_RTN As Boolean = False
    '        MSG_STR = String.Empty
    '        Try
    '            'MultiRowSheetチェック処理
    '            If Not D_MOD.Equals("D") Then
    '                For I = 0 To SHT.RowCount - 1
    '                    With SHT.Rows(I)
    '                        If Not Utl_COM.FNC_CNV_NUL(.Cells("TXT_HNCD").Value, "").ToString.Equals(String.Empty) Then
    '                            '入力された数量と在庫数の比較
    '                            If Utl_COM.FNC_CNV_NUL(.Cells("TXT_NYUKO_SU").Value, 0) > Utl_COM.FNC_CNV_NUL(.Cells("TXT_STOCK_SU").Value, 0) Then
    '                                MSG_STR += String.Format("{0}行目", I + 1) & Environment.NewLine
    '                                D_RTN = True
    '                            End If
    '                        End If
    '                    End With
    '                Next
    '                'メッセージが設定されている場合の追記処理
    '                If MSG_STR.Length <> 0 Then
    '                    MSG_STR += String.Format("の有効在庫が不足しています！") & Environment.NewLine
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FUNCTION:
    '        SUB_SCR_CHK_WARN = D_RTN
    '        Exit Function
    '    End Function
    '    ''' <summary>
    '    ''' 在庫数チェック
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Function FNC_STOCK_CHK(ByVal P1 As Integer) As Boolean
    '        Dim D_RTN As Boolean = True
    '        'Dim D_STS As Boolean = False
    '        Dim D_DTL As String = ""
    '        ''
    '        Try

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_STOCK_CHK = D_RTN
    '        Exit Function
    '    End Function

    '#End Region

    '    ''' <summary>
    '    ''' 実行
    '    ''' </summary>
    '    ''' <returns>True:成功 / False:失敗</returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_CMD_EXC() As Boolean
    '        Dim D_RTN As Boolean = False
    '        Dim I As Integer = 0
    '        Dim D_DTL(13) As String 'SHT01格納
    '        '     Dim D_MRS_CMB As GrapeCity.Win.ElTabelle.Editors.SuperiorComboEditor
    '        'Dim D_CNT As Integer
    '        '
    '        Dim D_MSG_RTN As DialogResult = Nothing
    '        Dim D_CNT_明細行 As Integer = 1
    '        Dim D_前番号 As String = ""
    '        Dim D_NOHIN_HAKO As String = ""
    '        '
    '        Try
    '            '
    '            If Not SUB_SCR_CHK() Then
    '                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '            If D_MOD.Equals("A") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
    '            ElseIf D_MOD.Equals("U") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
    '            ElseIf D_MOD.Equals("D") Then
    '                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
    '            End If
    '            If D_MSG_RTN.Equals(DialogResult.No) Then
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '            SHT.EndEdit()
    '            Select Case TXT_入庫区分CD.Value
    '                Case 21, 22, 31, 32, 53, 54, 76, 81, 91, 92
    '                    D_NOHIN_HAKO = "2"
    '                Case Else
    '                    'D_NOHIN_HAKO = DSP_入庫場所CD.Text
    '            End Select
    '            '
    '            For I = 0 To SHT.RowCount - 1 Step 1
    '                If Not Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Item("TXT_HNCD").Value, "").ToString.Equals("") Then
    '                    D_DTL(0) &= D_CNT_明細行 & "|"
    '                    D_DTL(1) &= Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Cells("TXT_HNCD").Value, "").ToString & "|"
    '                    D_DTL(2) &= Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Cells("TXT_NYUKO_SU").Value, "").ToString & "|"
    '                    D_DTL(3) &= Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Cells("TXT_LOT_NO").Value, "").ToString & "|"
    '                    D_DTL(4) &= BAD_KBN & "|"
    '                    D_DTL(5) &= Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Cells("TXT_BIKO").Value, "").ToString & "|"

    '                    '
    '                    D_CNT_明細行 = D_CNT_明細行 + 1
    '                End If
    '            Next
    '            '更新

    '            D_SQL = "SPC_KC_SK001_I01_U301 " & "'" & D_MOD & "'," & _
    '             Utl_COM.FNC_UPD_USR & "," & _
    '               "'" & D_PRG_ID & "'," & _
    '               Utl_RDB.FNC_SQL_VAL(TXT_入庫NO) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(TXT_入庫日) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(TXT_入庫区分CD) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(TXT_入庫場所CD) & "," & _
    '               STOCK_BACD2 & "," & _
    '               Utl_RDB.FNC_SQL_VAL(TXT_備考) & ","

    '            D_SQL &= Utl_RDB.FNC_SQL_VAL(D_DTL(0)) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(D_DTL(1)) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(D_DTL(2)) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(D_DTL(3)) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(D_DTL(4)) & "," & _
    '               Utl_RDB.FNC_SQL_VAL(D_DTL(5)) & ""

    '            '
    '            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
    '            D_TBL = D_DAT.Tables(0)
    '            '
    '            If D_TBL.Rows.Count > 0 Then

    '                Call Utl_Err.FNC_ERR_INT()
    '                For I = 0 To D_TBL.Rows.Count - 1 Step 1
    '                    Select Case D_TBL.Rows(I).Item("id")
    '                        Case "9999"
    '                            Call Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
    '                        Case "1", "2", "3"
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_入庫NO, LBL_入庫NO, D_TBL.Rows(I).Item("message"))
    '                            prvFocus(TXT_入庫NO) '.Focus()
    '                        Case 10
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_入庫区分CD, LBL_入庫区分, D_TBL.Rows(I).Item("message"))
    '                            ' ↑ 2013/01/15 追加
    '                        Case 1001
    '                            Call Utl_Err.FNC_ERR_ADD(TXT_入庫場所CD, LBL_入庫場所CD, D_TBL.Rows(I).Item("message"))
    '                            TXT_入庫場所CD.BackColor = C_ERR_CLR
    '                            '2012/09/27 清海 明細チェック修正----------------------------------------
    '                        Case 2000, 2001, 2002, 2003, 2004 '2012.12.12 2004追加
    '                            Call Utl_Err.ErrorControlAdd(SHT, _
    '                                 "明細", D_TBL.Rows(I).Item("message"))
    '                            'Case 2002
    '                            '    D_ERR.FNC_ERR_ADD_MRS(SHT01, _
    '                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("行NO"), _
    '                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("列NO"), _
    '                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("行IDX"), _
    '                            '                          Utl_COM.P_EXC_TBL.Rows(I).Item("内容"))
    '                            '------------------------------------------------------------------------


    '                    End Select
    '                Next I
    '                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
    '                Call Utl_Err.FNC_SHW_ERR(Me)
    '                '
    '                GoTo EXIT_FUNCTION
    '            Else
    '                '正常終了
    '                If D_MOD.Equals("A") Then
    '                    MessageBox.Show("No：" & Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("NYUKO_NO"), "") & "で" & CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
    '                Else
    '                    MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
    '                End If
    '                '
    '                '
    '                If D_MOD.Equals("A") Then
    '                    D_前番号 = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("NYUKO_NO"), "")
    '                    Call SUB_SCR_INT()
    '                    Call SUB_MRS_INT()
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                    prvFocus(TXT_入庫日) '.Focus()
    '                    '
    '                ElseIf D_MOD.Equals("U") Then
    '                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '                        D_KEY(I) = ""
    '                    Next I
    '                    SUB_KEY_REF()
    '                    prvFocus(TXT_入庫NO) '.Focus()
    '                    '
    '                ElseIf D_MOD.Equals("D") Then
    '                    'Call SUB_SCR_INT()
    '                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
    '                    Call Ctl_USR_IFO.FNC_DEL_IFO()
    '                    prvFocus(TXT_入庫NO) '.Focus()
    '                End If
    '                '
    '                DSP_前回入庫NO.Text = D_前番号
    '                '
    '                D_RTN = True
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not IsNothing(D_DAT) Then
    '                D_DAT.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_CMD_EXC = D_RTN
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' 項目参照
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_DSP_LST()
    '        Dim D_FRM As Form = Nothing
    '        '
    '        Try
    '            STT_MSG.Panels(1).Text = ""
    '            '
    '            Select Case ActiveControl.Name
    '                Case "TXT_入庫NO"
    '                    Call SUB_DSP_FND()
    '                    GoTo EXIT_SUB
    '                    '    '
    '                Case "TXT_入庫区分CD"
    '                    D_SQL = "EXECUTE SPC_M902_FND " & Utl_COM.FNC_UPD_USR & ","
    '                    '
    '                    D_FRM = New frm_KC_M902_F01(D_RCV_LST_IDX.TXT_入庫区分CD, D_SQL, "804", False, "frm_KC_JU001_I01")
    '                    '
    '                Case "TXT_入庫場所CD"
    '                    D_FRM = New frm_KC_M005_F02(D_RCV_LST_IDX.TXT_入庫場所CD, "SPC_KC_M005_F302 999,1,", True, 3, "frm_KC_SK001_I01")


    '                Case Else
    '                    If TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcNumberEditingControl Then
    '                        If SHT.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(SHT.CurrentCellPosition.RowIndex, "TXT_HNCD") Then
    '                            STT_MSG.Panels(1).Text = ""
    '                            D_SQL = "EXECUTE SPC_M101_FND " & Utl_COM.FNC_UPD_USR & ","
    '                            D_FRM = New frm_KC_M101_F01(D_RCV_LST_IDX.TXT_HNCD, D_SQL, False, Me.Name, 0)
    '                        End If
    '                    End If

    '                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
    '                    'GoTo EXIT_SUB
    '                    '
    '            End Select
    '            '

    '            '
    '            If Not IsNothing(D_FRM) Then
    '                Me.Hide()
    '                D_FRM.ShowDialog(Me)
    '                D_FRM.Dispose()
    '                D_FRM = Nothing
    '                Me.Show()
    '                Me.Refresh()
    '                Me.Activate()
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 検索画面遷移
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_DSP_FND()
    '        Dim D_FRM As frm_KC_SK001_F01 = Nothing
    '        '
    '        Try

    '            'D_SQL = "EXECUTE SPC_KU_F202_F401 " & _
    '            'Utl_COM.FNC_UPD_USR & ","
    '            D_FRM = New frm_KC_SK001_F01(D_RCV_LST_IDX.TXT_入庫NO2, "", True, "frm_KC_SK001_I01", Me.TXT_入庫場所CD.Text)

    '            'D_FRM = New frm_KC_SK001_F01(D_RCV_LST_IDX.TXT_入庫NO, D_SQL, False, Me.Name)

    '            Me.Hide()
    '            D_FRM.ShowDialog(Me)
    '            D_FRM.Dispose()
    '            D_FRM = Nothing
    '            Me.Show()
    '            Me.Refresh()
    '            Me.Activate()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 検索結果受取
    '    ''' </summary>
    '    ''' <param name="P1">参照インデｯクス</param>
    '    ''' <param name="P2">DataTable</param>
    '    ''' <remarks></remarks>
    '    Public Function FNC_RCV_LST(ByVal P1 As Integer, ByVal P2 As Data.DataRow) As Boolean
    '        Dim I As Integer = 0
    '        '
    '        FNC_RCV_LST = False
    '        Try
    '            If IsNothing(P2) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            Select Case P1
    '                Case D_RCV_LST_IDX.TXT_入庫NO
    '                    TXT_入庫NO.Text = Utl_COM.FNC_CNV_NUL(P2("NYUKO_NO"), 0)
    '                    D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = ""

    '                    Call SUB_KEY_REF()

    '                    TXT_入庫NO.Tag = TXT_入庫NO.Text                  '
    '                    FNC_RCV_LST = True
    '                Case D_RCV_LST_IDX.TXT_入庫区分CD
    '                    TXT_入庫区分CD.Text = Utl_COM.FNC_CNV_NUL(P2("区分"), "")
    '                    DSP_入庫区分名.Text = Utl_COM.FNC_CNV_NUL(P2("名称名"), "")
    '                    D_KEY(D_RCV_LST_IDX.TXT_入庫区分CD) = TXT_入庫区分CD.Text
    '                    '
    '                    FNC_RCV_LST = True
    '                Case D_RCV_LST_IDX.TXT_入庫場所CD     '入庫場所
    '                    TXT_入庫場所CD.Text = Utl_COM.FNC_CNF_NUM(Utl_COM.FNC_CNV_NUL(P2("在庫場所CD"), 0), 1, 2)
    '                    'TXT_入庫場所支店CD.Text = Utl_COM.FNC_CNV_NUL(P2.Rows(P3).Item("仕入先支店CD"), 0)
    '                    DSP_入庫場所名.Text = Utl_COM.FNC_CNV_NUL(P2("仕入先名"), 0)
    '                    '
    '                    SUB_REF_001(0)
    '                    '
    '                    TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                    'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text

    '                    FNC_RCV_LST = True
    '                Case D_RCV_LST_IDX.TXT_HNCD
    '                    '
    '                    If Not SHT.CurrentCellPosition.IsEmpty Then
    '                        If SHT.CurrentCell.Name = "TXT_HNCD" Then
    '                            SHT.EndEdit()
    '                            D_SHT_KEY(0) = ""
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells("TXT_HNCD").Value = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells("TXT_HNCDNM").Value = Utl_COM.FNC_CNV_NUL(P2("ロット管理区分"), "")
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells("TXT_SIZE").Value = Utl_COM.FNC_CNV_NUL(P2("規格"), "")
    '                            SHT.Rows(SHT.CurrentCell.RowIndex).Cells("TXT_RENRYO").Value = Utl_COM.FNC_CNV_NUL(P2("連量"), "")
    '                            '-- 2012/09/05追加 --------------------------------------------------------
    '                            SHT.EditingControl.Text = SHT.Rows(SHT.CurrentCell.RowIndex).Item("TXT_HNCD").Value

    '                            'SHT.c()
    '                            '--------------------------------------------------------------------------

    '                            Call SUB_REF_101(SHT.CurrentCellPosition.RowIndex)

    '                        End If
    '                        'Call FNC_SHT_CAL_ROW(SHT01.ActiveMRowIndex)
    '                        'Call FNC_SHT_CAL_SUM()
    '                        '
    '                        D_SHT_KEY(0) = SHT.Rows(SHT.CurrentCell.RowIndex).Item("TXT_HNCD").Value
    '                        FNC_RCV_LST = True
    '                    End If
    '                Case D_RCV_LST_IDX.TXT_入庫NO2
    '                    TXT_入庫NO.Text = Utl_COM.FNC_CNV_NUL(P2("入庫NO"), 0)
    '                    D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = ""

    '                    Call SUB_KEY_REF()

    '                    TXT_入庫NO.Tag = TXT_入庫NO.Text                  '
    '                    FNC_RCV_LST = True
    '            End Select
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Function
    '    End Function

    '    ''' <summary>
    '    ''' 検索結果受取(Multirow)
    '    ''' </summary>
    '    ''' <param name="P1">参照インデｯクス</param>
    '    ''' <param name="P2">DataRow</param>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_RCV_LST1(ByVal P1 As Integer, ByVal P2 As DataRow)
    '        Try
    '            '
    '            SHT.EndEdit()
    '            SHT.Rows(P1).Item("TXT_HNCD").Value = Utl_COM.FNC_CNV_NUL(P2.Item("HNCD"), "")
    '            Call SUB_REF_101(P1)
    '            'Call FNC_MEI_URI(P1)
    '            'Call FNC_MEI_SAEKI(P1)
    '            D_SHT_KEY(0) = SHT.Rows(P1).Item("TXT_HNCD").Value
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '    End Sub

    '    ''' <summary>
    '    ''' データセット ヘッダー、フッター部分
    '    ''' </summary>
    '    ''' <param name="P1">データテーブル</param>
    '    ''' <param name="P2">行インデックス</param>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SET_DAT_HED(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            If IsNothing(P1) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '    '
    '            If P1.Rows.Count > 0 Then
    '                With P1.Rows(P2)
    '                    '----------ヘッダー
    '                    Utl_COM.FNC_SET_DTT(TXT_入庫日, .Item("NYUKO_DAY"))
    '                    TXT_入庫区分CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TORIHIKI_KBN"), "0")
    '                    DSP_入庫区分名.Text = Utl_COM.FNC_CNV_NUL(.Item("TORIHIKI_KBNNM"), "")
    '                    TXT_入庫場所CD.Text = Utl_COM.FNC_CNV_NUL(.Item("STOCK_BACD"), "0")
    '                    TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                    'Utl_COM.FNC_SET_CHR(TXT_入庫場所支店CD, .Item("入庫場所支店CD"))
    '                    DSP_入庫場所名.Text = Utl_COM.FNC_CNV_NUL(.Item("STOCK_BACD_NAME"), "")
    '                    TXT_備考.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")

    '                    Ctl_USR_IFO.FNC_SET_IFO(P1)

    '                    'If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
    '                    '   Ctl_USR_IFO. .FNC_DSP_DEL(2, STT_MSG)
    '                    'Else
    '                    '    Me.Ctl_UPD_IFO2.FNC_DSP_DEL(1, STT_MSG)
    '                    'End If
    '                End With
    '                '
    '                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
    '                If CInt(Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
    '                    FNC_KEY.KeySets(0).Item(1).Enabled = False
    '                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
    '                    MessageBox.Show("入庫番号:" & TXT_入庫NO.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
    '                Else
    '                    If D_MOD.Equals("M") Then
    '                        FNC_KEY.KeySets(0).Item(1).Enabled = True
    '                    End If
    '                    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
    '                End If

    '            Else
    '                D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = TXT_入庫NO.Text()
    '                '
    '                If Not D_MOD.Equals("A") Then
    '                    'MessageBox.Show("入庫番号:" & TXT_入庫NO.Text & "は" & DSP_出荷倉庫名.Text & "に存在しません。", "確認", MessageBoxButtons.OK)
    '                    prvFocus(TXT_入庫NO) ' .Focus()
    '                End If
    '                Call SUB_SCR_INT()
    '                TXT_入庫NO.Text = D_KEY(D_RCV_LST_IDX.TXT_入庫NO)
    '            End If
    '            '
    '            D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = TXT_入庫NO.Text()
    '            'D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text()
    '            D_KEY(D_RCV_LST_IDX.TXT_入庫区分CD) = TXT_入庫区分CD.Text()
    '            'D_KEY(D_RCV_LST_IDX.TXT_伝票番号) = TXT_伝票番号.Text()
    '            'TXT_受注SEQ.SelectAll()
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' データセット 明細
    '    ''' </summary>
    '    ''' <param name="P1">データテーブル</param>
    '    ''' <param name="P2">行インデックス</param>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SET_DAT_DTL(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
    '        'Dim I As Integer = 0
    '        Try
    '            If IsNothing(P1) Then
    '                GoTo EXIT_SUB
    '            End If

    '            '    明細クリア()
    '            SHT.EndEdit()
    '            SHT.Rows.Clear()
    '            SHT.RowCount = 1

    '            If P1.Rows.Count > 0 Then
    '                SHT.RowCount = P1.Rows.Count
    '                For I = 0 To P1.Rows.Count - 1 Step 1
    '                    With P1.Rows(I)
    '                        SHT.Item(I, "TXT_HNCD").Value = Utl_COM.FNC_CNV_NUL(.Item("HNCD"), "")
    '                        SHT.Item(I, "TXT_HNCDNM").Value = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
    '                        SHT.Item(I, "TXT_LOT_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("LOT_NO"), "")
    '                        SHT.Item(I, "TXT_BIKO").Value = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
    '                        SHT.Item(I, "TXT_SIZE").Value = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
    '                        SHT.Item(I, "TXT_RENRYO").Value = Utl_COM.FNC_CNV_NUL(.Item("RENRYO"), 0)
    '                        SHT.Item(I, "TXT_SURYO_TANI").Value = Utl_COM.FNC_CNV_NUL(.Item("SURYO_TANINM"), "")
    '                        SHT.Item(I, "TXT_NYUKO_SU").Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
    '                        Call SUB_HN_CTL(I, Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 1))
    '                        If Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0) = 2 Then
    '                            SHT.Item(I, "TXT_STOCK_SU").Value = ""
    '                        Else
    '                            SHT.Item(I, "TXT_STOCK_SU").Value = Utl_COM.FNC_CNV_NUL(.Item("STOCK_SU"), 0)
    '                        End If
    '                    End With
    '                    D_SHT_KEY(0) = SHT.Item(I, "TXT_HNCD").Value
    '                Next
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '#Region "項目参照"

    '    ''' <summary>
    '    ''' Key 参照
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_KEY_REF()
    '        Try
    '            If Not TXT_入庫NO.Text().Equals("") Then
    '                If Not TXT_入庫NO.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_入庫NO)) Then
    '                    D_SQL = "SPC_KC_SK001_I01_I301 " & _
    '                     Utl_RDB.FNC_SQL_VAL(TXT_入庫NO)
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                    '
    '                    If D_TBL.Rows.Count > 0 Then
    '                        '取得データ設定処理
    '                        Call SUB_SET_DAT_HED(D_TBL)
    '                        '
    '                        '明細取得
    '                        D_TBL.Clear()
    '                        D_SQL = "SPC_KC_SK001_I01_I302 " & _
    '                          Utl_RDB.FNC_SQL_VAL(TXT_入庫NO)
    '                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                        '取得データ設定処理
    '                        Call SUB_SET_DAT_DTL(D_TBL)
    '                        '
    '                        '2012/11/20 在庫計算追加
    '                        Call SUB_CAL_ZAI()
    '                        '
    '                        SUB_MRS_CAL()
    '                        '
    '                    Else
    '                        MsgBox("その入庫NOは登録されていません！", vbExclamation, "確　認")
    '                        D_KEY(0) = TXT_入庫NO.Text
    '                        prvFocus(TXT_入庫NO) ' .Focus()
    '                        TXT_入庫NO.SelectAll()
    '                    End If
    '                    D_KEY(0) = TXT_入庫NO.Text
    '                Else
    '                    D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = TXT_入庫NO.Text
    '                End If
    '            Else
    '                D_KEY(D_RCV_LST_IDX.TXT_入庫NO) = TXT_入庫NO.Text
    '                '
    '            End If

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：コントロールマスタ)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_REF_000(ByVal P1 As String)
    '        Dim D_JYUDAY As String = ""
    '        '
    '        Try
    '            D_SQL = "EXECUTE SPC_KC_S101_I401 " & _
    '                    Utl_COM.FNC_UPD_USR & ",'" & P1 & "'"

    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            '
    '            If D_TBL.Rows.Count > 0 Then
    '                D_JYUDAY = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CNT_VALUE"), "")
    '                '
    '                If D_JYUDAY.Equals("") Then
    '                    TXT_入庫日.Value = Nothing
    '                Else
    '                    TXT_入庫日.Value = CDate(D_JYUDAY)
    '                End If
    '                '
    '            End If

    '            D_SQL = "EXECUTE SPC_M902_INQ2 " & _
    '                                   Utl_COM.FNC_UPD_USR & "," & _
    '                                   "'804' "
    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            '
    '            If D_TBL.Rows.Count > 0 Then
    '                TXT_入庫区分CD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("KBN"), 0).ToString
    '                DSP_入庫区分名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("MEINA"), "")
    '                '
    '            End If

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub
    '    ''' <summary>
    '    ''' 入庫場所検索
    '    ''' </summary>
    '    ''' <param name="P1"></param>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_REF_001(ByVal P1 As Integer)
    '        Dim D_STS As Integer = 0

    '        Try
    '            If P1 = 0 OrElse P1 = 2 Then
    '                If Not Utl_COM.FNC_CNV_NUL(TXT_入庫場所CD.Tag, "").ToString.Equals(TXT_入庫場所CD.Text) Then 'OrElse Not TXT_入庫場所支店CD.Tag.Equals(TXT_入庫場所支店CD.Text) Then

    '                    If Not (TXT_入庫場所CD.Text.Equals("")) Then 'AndAlso TXT_入庫場所支店CD.Text.Equals("")) Then
    '                        D_SQL = "SPC_KC_M005_I403 " & _
    '                          Utl_RDB.FNC_SQL_VAL(TXT_入庫場所CD) ' & " , " & _
    '                        'Utl_COM.FNC_SQL_VAL(TXT_入庫場所支店CD)
    '                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                        '
    '                        If D_TBL.Rows.Count > 0 Then
    '                            If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_KBN"), "") = "1" Then
    '                                DSP_入庫場所名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
    '                                '
    '                                TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
    '                            Else
    '                                DSP_入庫場所名.Text = ""
    '                                TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
    '                                '
    '                                MsgBox("その入庫場所は入庫場所指定可能ではありません！", vbExclamation, "確　認")
    '                                '
    '                                If P1 = 2 Then
    '                                    'TXT_入庫場所支店CD.Focus()
    '                                    'TXT_入庫場所支店CD.SelectAll()
    '                                Else
    '                                    prvFocus(TXT_入庫場所CD) '.Focus()
    '                                    TXT_入庫場所CD.SelectAll()
    '                                End If
    '                            End If
    '                        Else
    '                            DSP_入庫場所名.Text = ""
    '                            TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                            'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
    '                            '
    '                            MsgBox("その入庫場所は存在しません！", vbExclamation, "確　認")
    '                            If P1 = 2 Then
    '                                'TXT_入庫場所支店CD.Focus()
    '                                'TXT_入庫場所支店CD.SelectAll()
    '                            Else
    '                                prvFocus(TXT_入庫場所CD) '.Focus()
    '                                TXT_入庫場所CD.SelectAll()
    '                            End If
    '                        End If
    '                    else
    '                        DSP_入庫場所名.Text = ""
    '                        TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text

    '                    End If
    '                    '2012/11/20追加
    '                    Call SUB_CAL_ZAI()
    '                End If
    '                '
    '                TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text

    '            ElseIf P1 = 1 Then
    '                If Not Utl_COM.FNC_CNV_NUL(TXT_入庫場所CD.Tag, "").ToString = TXT_入庫場所CD.Text Then
    '                    DSP_入庫場所名.Text = ""
    '                    '
    '                    If TXT_入庫場所CD.Text.Length > 0 Then
    '                        D_SQL = "SPC_KC_M005_I403 " & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_入庫場所CD) ' & " , " & _
    '                        'Utl_COM.FNC_SQL_VAL(TXT_入庫場所支店CD)
    '                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                        'D_STS = Utl_COM.FNC_EXI_COD("KC_M005", TXT_入庫場所CD)
    '                        If D_TBL.Rows.Count <= 0 Then
    '                            '
    '                            MsgBox("その入庫場所は存在しません！", vbExclamation, "確　認")
    '                            '
    '                            '2012/11/20 在庫数初期化
    '                            Call SUB_INT_ZAI()

    '                            prvFocus(TXT_入庫場所CD) '.Focus()
    '                            TXT_入庫場所CD.SelectAll()
    '                            '
    '                            'ElseIf D_STS = 1 Then
    '                            '    'TXT_入庫場所支店CD.Tag = ""
    '                            '    Call FNC_REF_001(0)
    '                        Else
    '                            '2012/11/20追加
    '                            Call SUB_INT_ZAI()
    '                        End If
    '                        '
    '                        TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
    '                    Else
    '                        'TXT_入庫場所支店CD.Text = ""
    '                        '
    '                        '2012/11/20 在庫数初期化
    '                        Call SUB_INT_ZAI()
    '                        '
    '                        TXT_入庫場所CD.Tag = TXT_入庫場所CD.Text
    '                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
    '                        '
    '                        prvFocus(TXT_入庫場所CD) ' .Focus()
    '                        TXT_入庫場所CD.SelectAll()
    '                    End If
    '                End If
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub
    '    ' ''' <summary>
    '    ' ''' 項目参照（得意先）
    '    ' ''' </summary>
    '    ' ''' <remarks></remarks>
    '    'Private SUB FNC_REF_001()
    '    '    Try
    '    '        '
    '    '        If Not TXT_得意先CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_得意先CD)) Then
    '    '            If Not TXT_得意先CD.Text.Equals("") Then
    '    '                D_SQL = "SPC_M002_INQ1 " & _
    '    '                         Utl_COM.FNC_UPD_USR & "," & _
    '    '                         Utl_RDB.FNC_SQL_VAL(TXT_得意先CD)
    '    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '    '                If D_TBL.Rows.Count > 0 Then
    '    '                    With D_TBL.Rows(0)
    '    '                        DSP_得意先名.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
    '    '                        DSP_締日.Text = Utl_COM.FNC_CNV_NUL(.Item("SHIME_DAY"), "")
    '    '                    End With
    '    '                    '得意先を変更した場合は、すべて変更する。
    '    '                    Call SUB_REF_101(True)
    '    '                    Call SUB_SUM_SU()
    '    '                    Call FNC_SUM_SAEKI()
    '    '                    D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text
    '    '                Else
    '    '                    MsgBox("その得意先は存在しません！", vbExclamation, "確　認")
    '    '                    DSP_得意先名.Text = ""
    '    '                    DSP_締日.Text = ""
    '    '                    D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text
    '    '                    TXT_得意先CD.Focus()
    '    '                    TXT_得意先CD.SelectAll()
    '    '                End If
    '    '            End If
    '    '        End If
    '    '        '
    '    '    Catch ex As Exception
    '    '        Call Utl_COM.FNC_ERR_RTN(ex)
    '    '    Finally
    '    '        If Not D_TBL Is Nothing Then
    '    '            D_TBL.Clear()
    '    '        End If
    '    '    End Try
    '    'End SUB

    '    '    ''' <summary>
    '    '    ''' KC_S101 コントロールマスタ 参照
    '    '    ''' </summary>
    '    '    ''' <param name="P_ControlCode">コントロールコード</param>
    '    '    ''' <param name="P_SetControl">設定コントロール</param>
    '    '    ''' <remarks></remarks>
    '    '    Private SUB FNC_REF_PC_S101(ByVal P_ControlCode As String, ByVal P_SetControl As Control)
    '    '        Dim D_JYUDAY As String = ""
    '    '        Dim D_Values() As String
    '    '        '
    '    '        Try
    '    '            D_SQL = "EXECUTE SPC_KC_S101_I401 " & _
    '    '                    Utl_COM.FNC_UPD_USR & ",'" & P_ControlCode & "'"

    '    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '    '            '
    '    '            If D_TBL.Rows.Count.CompareTo(0) > 0 Then
    '    '                ReDim D_Values(0)
    '    '                D_Values(0) = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CNT_VALUE"), "")
    '    '                '
    '    '                Select Case True
    '    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcDate
    '    '                        Utl_COM.FNC_SET_DTT(P_SetControl, Date.Parse(D_Values(0)))
    '    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcDateTime
    '    '                        Utl_COM.FNC_SET_DTT(P_SetControl, Date.Parse(D_Values(0)))
    '    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcNumber
    '    '                        P_SetControl.Text = Utl_COM.FNC_CNV_NUL(D_Values(0), 0)
    '    '                    Case Else
    '    '                        '上記以外
    '    '                        P_SetControl.Text = Utl_COM.FNC_CNV_NUL(D_Values(0), String.Empty)
    '    '                End Select
    '    '                '
    '    '            End If
    '    '        Catch ex As Exception
    '    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '    '        End Try
    '    '        '
    '    'EXIT_SUB:
    '    '        Exit SUB
    '    '    End SUB

    '    'Private Sub SUB_REF_101(ByVal P1 As Boolean)
    '    '    Dim I As Integer = 0
    '    '    Dim D_DTL() As String = {"", ""}
    '    '    Dim D_IDX As Integer = 0
    '    '    '
    '    '    Try
    '    '        With SHT
    '    '            If .RowCount > 0 Then
    '    '                For I = 0 To .RowCount - 1 Step 1
    '    '                    If Not .Rows(I).Item("TXT_商品CD").Value.Equals("") Then
    '    '                        D_DTL(0) &= I + 1 & "|"
    '    '                        D_DTL(1) &= .Rows(I).Item("TXT_商品CD").Value & "|"
    '    '                    End If
    '    '                Next
    '    '            End If
    '    '            If D_DTL(0).Length > 0 AndAlso D_DTL(1).Length > 0 Then
    '    '                'D_SQL = "SPC_M105_INQ " & _
    '    '                '      Utl_COM.FNC_UPD_USR & "," & _
    '    '                '      Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '    '                '      Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(D_DTL(0), "")) & "," & _
    '    '                '      Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(D_DTL(1), "")) & "," & _
    '    '                '      Utl_RDB.FNC_SQL_VAL(TXT_入庫場所CD) & "," & _
    '    '                '      Utl_RDB.FNC_SQL_VAL(TXT_入庫NO)
    '    '                '
    '    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '    '                SHT.EndEdit()
    '    '                '
    '    '                If D_TBL.Rows.Count > 0 Then
    '    '                    For I = 0 To D_TBL.Rows.Count - 1 Step 1
    '    '                        D_IDX = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("SEKISOU_GYONO"), "") - 1
    '    '                        .Item(D_IDX, "TXT_区分").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("KBN"), Nothing)
    '    '                        '.Item(D_IDX, "TXT_商品CD").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HNCD"), "")
    '    '                        D_SHT_KEY(0) = .Item(D_IDX, "TXT_商品CD").Value
    '    '                        '
    '    '                        .Item(D_IDX, "DSP_商品名").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), Nothing)
    '    '                        .Item(D_IDX, "DSP_連量").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("RENRYO"), 0)
    '    '                        .Item(D_IDX, "DSP_規格").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE"), Nothing)
    '    '                        .Item(D_IDX, "CMB_数量単位").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SURYO_TANI"), Nothing)
    '    '                        .Item(D_IDX, "CMB_単価単位").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TANKA_TANI"), Nothing)
    '    '                        .Item(D_IDX, "TXT_売上単価").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("JYUCHU_UNIT_PRICE"), 0)
    '    '                        .Item(D_IDX, "TXT_仕入単価").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ORIGINAL_UNIT_PRICE"), 0)
    '    '                        '
    '    '                        If D_TBL.Rows(0).Item("STOCK_KBN") = 2 Then
    '    '                            .Item(D_IDX, "DSP_現在庫数量").Value = Nothing
    '    '                        Else
    '    '                            .Item(D_IDX, "DSP_現在庫数量").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK_SU"), 0)
    '    '                        End If
    '    '                        Call SUB_HN_CTL(D_IDX, D_TBL.Rows(0).Item("STOCK_KBN"))
    '    '                    Next
    '    '                End If
    '    '            End If
    '    '        End With
    '    '        '
    '    '    Catch ex As Exception
    '    '        Call Utl_COM.FNC_ERR_RTN(ex)
    '    '    Finally
    '    '        If Not D_TBL Is Nothing Then
    '    '            D_TBL.Clear()
    '    '        End If
    '    '    End Try
    '    '    '
    '    'End Sub

    '    ''' <summary>
    '    ''' 項目参照(対象項目名：商品コード)
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Function SUB_REF_101(ByVal P1 As Integer) As Boolean
    '        Dim D_RTN As Boolean = True '2012/12/19
    '        Try

    '            With SHT.Rows(P1)
    '                If Not (Utl_COM.FNC_CNV_NUL(.Cells("TXT_HNCD").Value, "").Equals("")) Then
    '                    '2012/11/05　変更：在庫数追加のためパラメータ追加　--------------------
    '                    'D_SQL = "PC_M101_I301 " & _
    '                    '         "'" & Utl_COM.FNC_CNV_NUL(.Item("CEL_品目CD").Text, "") & "'"
    '                    ' 
    '                    D_SQL = "SPC_KC_M101_I301 " & _
    '                      "'" & Utl_COM.FNC_CNV_NUL(.Cells("TXT_HNCD").Value, "") & "'," & _
    '                      "NULL," & _
    '                      "'" & Utl_COM.FNC_CNV_NUL(TXT_入庫場所CD.Text, "") & "'," & _
    '                    STOCK_BACD2 '& "," & "'000'"
    '                    '----------------------------------------------------------------------
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                    '
    '                    If D_TBL.Rows.Count > 0 Then
    '                        '2012/12/05
    '                        '在庫管理区分が2.在庫管理しない場合、入力不可
    '                        If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK_KBN"), "").Equals("2") Then
    '                            MsgBox("その品目CDは在庫管理対象外です！", vbExclamation, "確　認")
    '                            '
    '                            .Cells("TXT_HNCDNM").Value = ""
    '                            .Cells("TXT_SIZE").Value = ""
    '                            .Cells("TXT_RENRYO").Value = 0
    '                            .Cells("TXT_SURYO_TANI").Value = ""
    '                            .Cells("TXT_STOCK_SU").Value = 0

    '                            '2012/12/19 コメントアウト
    '                            'フォーカス位置設定
    '                            'SHT01.ActivePosition = New GrapeCity.Win.ElTabelle.MPosition(P1, 1, 0)

    '                            'ElseIf Not Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("品目区分"), "").Equals("0") Then
    '                            '    '品目区分が0製品以外の場合　入力不可
    '                            '    MsgBox("品目CDに入力できるのは製品のみです！", vbExclamation, "確　認")
    '                            '    '
    '                            '    .Item("CEL_品名").Text = ""
    '                            '    .Item("CEL_対象商品").Text = ""
    '                            '    .Item("CEL_単位").Text = ""
    '                            '    .Item("CEL_ロット管理区分").Text = ""
    '                            '    .Item("CEL_在庫数").Text = ""

    '                            '    'フォーカス位置設定
    '                            '    SHT01.ActivePosition = New GrapeCity.Win.ElTabelle.MPosition(P1, 1, 0)
    '                            D_RTN = False '2012/12/19追加
    '                        Else

    '                            .Cells("TXT_HNCDNM").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HNCDNM"), Nothing)
    '                            .Cells("TXT_SIZE").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE"), Nothing)
    '                            .Cells("TXT_RENRYO").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("RENRYO"), 0)
    '                            .Cells("TXT_SURYO_TANI").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SURYO_TANINM"), Nothing)
    '                            .Cells("TXT_STOCK_SU").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK_SU"), 0)

    '                        End If
    '                    Else
    '                        MsgBox("その品目CDは登録されていません！", vbExclamation, "確　認")
    '                        '
    '                        .Cells("TXT_HNCDNM").Value = ""
    '                        .Cells("TXT_SIZE").Value = ""
    '                        .Cells("TXT_RENRYO").Value = 0
    '                        .Cells("TXT_SURYO_TANI").Value = ""
    '                        .Cells("TXT_STOCK_SU").Value = 0

    '                        D_RTN = False '2012/12/19追加
    '                    End If
    '                Else
    '                    .Cells("TXT_HNCDNM").Value = ""
    '                    .Cells("TXT_SIZE").Value = ""
    '                    .Cells("TXT_RENRYO").Value = 0
    '                    .Cells("TXT_SURYO_TANI").Value = ""
    '                    .Cells("TXT_STOCK_SU").Value = 0

    '                End If
    '            End With

    '            '2012/11/20追加
    '            Call SUB_CAL_ZAI()

    '            '2012/12/19 コメントアウト
    '            ''背景色初期化
    '            'SHT01.Item(P1, "CEL_品目CD").BackColor = Cns_COM.C_TXT_LST_CLR
    '            '
    '        Catch ex As Exception
    '            D_RTN = False '2012/12/19追加
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    'EXIT_FUNCTION:
    '        Return D_RTN  '2012/12/19追加
    '        Exit Function
    '    End Function


    '    ''' <summary>
    '    ''' 項目参照（入庫区分）
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_REF_902()
    '        Try
    '            If Not TXT_入庫区分CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_入庫区分CD)) Then
    '                If TXT_入庫区分CD.Text <> "" Then
    '                    D_SQL = "EXECUTE SPC_M902_INQ " & _
    '                            Utl_COM.FNC_UPD_USR & "," & _
    '                            "'804'," & _
    '                            Utl_RDB.FNC_SQL_VAL(TXT_入庫区分CD)
    '                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

    '                    If D_TBL.Rows.Count > 0 Then
    '                        DSP_入庫区分名.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("MEINA"), "")
    '                        D_KEY(D_RCV_LST_IDX.TXT_入庫区分CD) = TXT_入庫区分CD.Text
    '                    Else
    '                        MsgBox("その入庫区分CDは登録されていません！", vbExclamation, "確　認")
    '                        DSP_入庫区分名.Text = ""
    '                        prvFocus(TXT_入庫区分CD) '.Focus()
    '                        TXT_入庫区分CD.SelectAll()
    '                        D_KEY(D_RCV_LST_IDX.TXT_入庫区分CD) = ""
    '                    End If
    '                Else
    '                    DSP_入庫区分名.Text = ""
    '                End If
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not D_TBL Is Nothing Then
    '                D_TBL.Clear()
    '            End If
    '        End Try
    '        '
    '    End Sub

    '#End Region

    '#Region "制御"
    '    ''' <summary>
    '    ''' 明細制御
    '    ''' </summary>
    '    ''' <param name="P1">行</param>
    '    ''' <param name="P2">在庫区分</param>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_HN_CTL(ByVal P1 As Integer, ByVal P2 As String)
    '        Dim INP_CTL = False
    '        '
    '        Try
    '            If P2 = "2" Then
    '                INP_CTL = True
    '            Else
    '                INP_CTL = False
    '            End If
    '            SHT.Rows(P1).Item("TXT_HNCDNM").Enabled = INP_CTL
    '            SHT.Rows(P1).Item("TXT_RENRYO").Enabled = INP_CTL
    '            SHT.Rows(P1).Item("TXT_SIZE").Enabled = INP_CTL
    '            SHT.Rows(P1).Item("TXT_SURYO_TANI").Enabled = INP_CTL
    '            SHT.Rows(P1).Item("TXT_STOCK_SU").Enabled = INP_CTL
    '            ''
    '            If INP_CTL = True Then
    '                SHT.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(P1, "TXT_HNCDNM")
    '            End If
    '            ''D_TXT_KUBN(P1).Text = ""
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    '    End Sub

    '    ''' <summary>
    '    ''' 検索ボタン制御
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_BTN_CTL()
    '        Try
    '            '対象コントロール(SUB_DSP_LST参照)
    '            Select Case ActiveControl.Name
    '                Case "TXT_入庫NO"
    '                    If D_MOD = "A" Then
    '                        FNC_KEY.KeySets(0).Item(3).Enabled = False
    '                    Else
    '                        FNC_KEY.KeySets(0).Item(3).Enabled = True
    '                    End If
    '                Case "TXT_入庫場所CD", "TXT_入庫区分CD"
    '                    FNC_KEY.KeySets(0).Item(3).Enabled = True
    '                Case SHT.Name
    '                    Select Case SHT.CurrentCell.Name
    '                        Case "TXT_HNCD"
    '                            FNC_KEY.KeySets(0).Item(3).Enabled = True
    '                        Case Else
    '                            FNC_KEY.KeySets(0).Item(3).Enabled = False
    '                    End Select
    '                    '
    '                Case Else
    '                    FNC_KEY.KeySets(0).Item(3).Enabled = False
    '            End Select
    '        Catch ex As Exception

    '        End Try
    '    End Sub

    '#End Region


    '#Region "Calc"


    '    ''' <summary>
    '    ''' 数量合計計算
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_SUM_SU()
    '        '
    '        Try
    '            SHT.EndEdit()
    '            DSP_数量合計.Value = 0
    '            For I = 0 To SHT.RowCount - 1 Step 1
    '                DSP_数量合計.Value += Utl_COM.FNC_CNV_NUL(SHT.Rows(I).Item("TXT_NYUKO_SU").Value, 0)
    '            Next
    '            SUB_DSP_CLR(DSP_数量合計)
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


    '#End Region

    '#End Region

    '#Region "合計色設定"

    '    ''' <summary>
    '    ''' 合計色設定
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_DSP_CLR(ByRef P1 As Object)
    '        Try
    '            With P1
    '                If CDbl(Utl_COM.FNC_CNV_NUL(.Value, 0)) >= 0 Then
    '                    .DisabledForeColor = .ForeColor
    '                Else
    '                    'NegativeColor
    '                    .DisabledForeColor = Color.Red
    '                End If
    '            End With
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' 合計色設定
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_DSP_CLR_SHT(ByRef P1 As Object)
    '        Try
    '            With P1
    '                If CDbl(Utl_COM.FNC_CNV_NUL(.Value, 0)) >= 0 Then
    '                    .Style.DisabledForeColor = .Style.ForeColor
    '                Else
    '                    'NegativeColor
    '                    .Style.DisabledForeColor = Color.Red
    '                End If
    '            End With
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'SUB_EXIT:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "共通からの移行"

    '    Shared C_SHT_HED_BGD_CLR As Color = Color.CornflowerBlue
    '    Shared C_SHT_HED_FOR_CLR As Color = Color.RoyalBlue
    '    Shared C_TXT_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    '    Shared C_ERR_CLR As Color = Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    '    ''ﾃｷｽﾄﾌｫｰｶｽ取得時配色
    '    '   Public Shared C_TXT_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    '    '   'ﾃｷｽﾄﾌｫｰｶｽ消失時配色
    '    '   Public Shared C_TXT_LST_CLR As Color = SystemColors.Window
    '    '   'DisabledBackColor配色
    '    '   Public Shared C_TXT_DSB_CLR As Color = SystemColors.Info
    '    '   'ﾃｷｽﾄｴﾗｰ時配色
    '    '   Public Shared C_ERR_CLR As Color = Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    '    '   'ｺﾝﾎﾞ退職者用配色
    '    '   Public Shared C_CMB_DSB_CLR As Color = Color.SandyBrown

    '    '   'ﾎﾞﾀﾝﾌｫｰｶｽ取得時配色
    '    '   Public Shared C_BTN_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    '    '   'ﾎﾞﾀﾝﾌｫｰｶｽ消失時配色
    '    '   Public Shared C_BTN_LST_CLR As Color = SystemColors.Control

    '    '*********************************************************************************************************
    '    '*
    '    '*  処理概要：行番号背景セット（全行）
    '    '*
    '    '*  引数　　：1:MultiRowSheet
    '    '*            2:対象行名称
    '    '*
    '    '*  戻り値　：なし
    '    '*
    '    '*********************************************************************************************************
    '    Public Shared Sub SUB_INT_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As String)
    '        Try
    '            Dim I As Integer = 0

    '            If IsNothing(P1) OrElse P1.RowCount = 0 Then
    '                GoTo EXIT_FNC
    '            End If

    '            For I = 0 To P1.RowCount - 1 Step 1
    '                SUB_INT_ROW(P1, P2, I)
    '            Next

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FNC:
    '        Exit Sub
    '    End Sub

    '    '*********************************************************************************************************
    '    '*
    '    '*  処理概要：行番号背景セット（１行）
    '    '*
    '    '*  引数　　：1:MultiRowSheet
    '    '*            2:対象行名称
    '    '*            3:行番号
    '    '*
    '    '*  戻り値　：なし
    '    '*
    '    '*********************************************************************************************************
    '    Public Shared Sub SUB_INT_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As String, ByVal P3 As Integer)
    '        Try
    '            '2012/07/25修正
    '            '.Enabled=Falseの場合、DisabledBackColorのほうが優先のため
    '            If P1.Item(P3, P2).Enabled Then
    '                P1.Rows(P3).Cells(P2).Style.BackColor = C_SHT_HED_BGD_CLR
    '                P1.Rows(P3).Cells(P2).Style.ForeColor = C_SHT_HED_FOR_CLR
    '            Else
    '                P1.Rows(P3).Cells(P2).Style.DisabledBackColor = C_SHT_HED_BGD_CLR
    '                P1.Rows(P3).Cells(P2).Style.DisabledForeColor = C_SHT_HED_FOR_CLR
    '            End If

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_FNC:
    '        Exit Sub
    '    End Sub

    '#End Region

    '#Region "独自"
    '    ' シートフォーマットエラー回避
    '    Private Sub SHT_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT.DataError
    '        e.Cancel = True
    '        'Call Utl_COM.FNC_ERR_RTN(e.Exception)
    '    End Sub
    '    Dim FocusLog As String = ""
    '    Private Sub prvFocus(ctrl As System.Windows.Forms.Control)
    '        FocusLog += Now.ToString & vbTab & ctrl.Name
    '        ctrl.Focus()
    '    End Sub
    '#Region "クラス定義"

    '    Public Class CustomMoveToNextContorol
    '        Implements GrapeCity.Win.MultiRow.IAction

    '        Public Function CanExecute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean Implements GrapeCity.Win.MultiRow.IAction.CanExecute
    '            Return True
    '        End Function

    '        Public ReadOnly Property DisplayName() As String Implements GrapeCity.Win.MultiRow.IAction.DisplayName
    '            Get
    '                Return Me.ToString()
    '            End Get
    '        End Property

    '        Private ReadOnly Property isLastCell(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean
    '            Get
    '                isLastCell = True
    '                'For I As Integer = target.CurrentCell.RowIndex To target.RowCount - 1

    '                '    Dim D_IDX As Integer = target.CurrentCell.CellIndex + 1
    '                '    If I <> target.CurrentCell.RowIndex Then
    '                '        D_IDX = 0
    '                '    End If

    '                '    'For J As Integer = D_IDX To target.Rows(I).Cells.Count - 1

    '                '    '    If Not target.Rows(I).Cells(J).ReadOnly _
    '                '    '        And target.Rows(I).Cells(J).TabStop = True Then
    '                '    '        isLastCell = False
    '                '    '        Exit Property
    '                '    '    End If
    '                '    'Next
    '                'Next
    '                If target.CurrentCellPosition.RowIndex = target.RowCount - 1 _
    '                    And target.CurrentCell.Name = C_LAST_COL Then
    '                    isLastCell = True
    '                Else
    '                    isLastCell = False
    '                End If

    '            End Get
    '        End Property
    '        'Private ReadOnly Property isLastCell(ByVal target As GcMultiRow) As Boolean
    '        '    Get
    '        '        Return (target.CurrentCellPosition.CellIndex = target.Rows(0).Cells.Count - 2)
    '        '    End Get
    '        'End Property

    '        Public Sub Execute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) Implements GrapeCity.Win.MultiRow.IAction.Execute

    '            If Not (isLastCell(target)) Then
    '                ' 最後のセル以外のセルでは次のセルへ移動します。 
    '                GrapeCity.Win.MultiRow.SelectionActions.MoveToNextCell.Execute(target)
    '            Else

    '                Try
    '                    If target.CurrentCell IsNot Nothing Then   ' 2011/07/12 A263
    '                        '未入力チェック
    '                        If target.Item(target.CurrentCellPosition.RowIndex, "TXT_HNCD").Value IsNot Nothing _
    '                        Or target.Item(target.CurrentCellPosition.RowIndex, "TXT_NYUKO_SU").Value IsNot Nothing Then

    '                            If Not target.Item(target.CurrentCellPosition.RowIndex, "TXT_HNCD").Value.ToString().Replace("0", "").Trim.Equals("") Then
    '                                ' １行追加
    '                                If target.CurrentCell.Name = C_LAST_COL AndAlso _
    '                                   target.CurrentCellPosition.RowIndex = target.Rows.Count - 1 AndAlso _
    '                                  target.CurrentCellPosition.RowIndex < C_MAX_LINE Then
    '                                    target.SuspendLayout()
    '                                    Try
    '                                        'SUB_RMV_EVT()  ' イベント削除
    '                                        'target.Rows.Add()
    '                                        With target
    '                                            target.NotifyCurrentCellDirty(True)
    '                                            'target.Rows.Insert(target.CurrentCellPosition.RowIndex + 1)
    '                                            'Dim p1 As Integer = target.Rows.Count - 1
    '                                            '.Rows(P1).Cells("TXT_HNCD").Style.BackColor = ConstantVariable.ObjectLostFocus
    '                                            '.Rows(P1).Cells("TXT_HNCDNM").Style.BackColor = ConstantVariable.ObjectDisabled
    '                                            '.Rows(P1).Cells("TXT_SIZE").Style.BackColor = ConstantVariable.ObjectDisabled
    '                                            '.Rows(P1).Cells("TXT_SURYO_TANI").Style.BackColor = ConstantVariable.ObjectDisabled
    '                                            '.Rows(P1).Cells("TXT_LOT_NO").Style.BackColor = ConstantVariable.ObjectLostFocus
    '                                            '.Rows(P1).Cells("TXT_RENRYO").Style.BackColor = ConstantVariable.ObjectDisabled
    '                                            '.Rows(P1).Cells("TXT_STOCK_SU").Style.BackColor = ConstantVariable.ObjectLostFocus

    '                                            '.Rows(P1).Cells("CEL_不良区分")..Editor = Utl_COM.FNC_SET_SHT_CMB("PC_M902_I301 235 ", "コード名称", "区分", False)
    '                                            '2012/10/11 伊藤 ----------------------------------------
    '                                            '.Item(P1, "CEL_不良区分").Text = 0 '初期値設定
    '                                            'Utl_COM.FNC_SHT_CMB_SET(.Item(P1, "CEL_不良区分"))
    '                                            '--------------------------------------------------------
    '                                            '.Rows(P1).Cells("TXT_BIKO").Style.BackColor = ConstantVariable.ObjectLostFocus
    '                                            '.Rows(P1).Cells("TXT_LOT_KBN").Style.BackColor = ConstantVariable.ObjectLostFocus

    '                                        End With


    '                                    Catch ex As Exception
    '                                    Finally
    '                                        target.Update()
    '                                        'SUB_ADD_EVT()  ' イベント削除
    '                                    End Try
    '                                    Exit Sub
    '                                End If
    '                            End If

    '                        End If
    '                        If target.CurrentCell.Name = C_LAST_COL Then
    '                            ' 最後のセルでは次のコントロールへ移動します。 
    '                            GrapeCity.Win.MultiRow.ComponentActions.SelectNextControl.Execute(target)

    '                        End If
    '                    End If

    '                Catch ex As Exception
    '                    Call Utl_COM.FNC_ERR_RTN(ex)
    '                End Try
    '            End If
    '        End Sub


    '    End Class
    '    ''' <summary>
    '    ''' マルチロウのSHIFT＋ENTERによる移動
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Class CustomMoveToPrevContorol
    '        Implements GrapeCity.Win.MultiRow.IAction

    '        Public Function CanExecute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean Implements GrapeCity.Win.MultiRow.IAction.CanExecute
    '            Return True
    '        End Function

    '        Public ReadOnly Property DisplayName() As String Implements GrapeCity.Win.MultiRow.IAction.DisplayName
    '            Get
    '                Return Me.ToString()
    '            End Get
    '        End Property


    '        Private ReadOnly Property isFirstCell(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) As Boolean
    '            Get
    '                isFirstCell = True
    '                For I As Integer = target.CurrentCell.RowIndex To 0 Step -1

    '                    Dim D_IDX As Integer = target.CurrentCell.CellIndex - 1
    '                    If I <> target.CurrentCell.RowIndex Then
    '                        D_IDX = target.Rows(I).Cells.Count - 1
    '                    End If

    '                    For J As Integer = D_IDX To 0 Step -1

    '                        If Not target.Rows(I).Cells(J).ReadOnly _
    '                            And target.Rows(I).Cells(J).TabStop = True Then
    '                            isFirstCell = False
    '                            Exit Property
    '                        End If
    '                    Next
    '                Next

    '                Return target.CurrentCellPosition.RowIndex = target.RowCount - 1
    '            End Get
    '        End Property


    '        Public Sub Execute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) Implements GrapeCity.Win.MultiRow.IAction.Execute
    '            If Not (isFirstCell(target)) Then
    '                ' 最初のセル以外のセルでは次のセルへ移動します。 
    '                GrapeCity.Win.MultiRow.SelectionActions.MoveToPreviousCell.Execute(target)
    '            Else
    '                ' 最初のセルでは次のコントロールへ移動します。 
    '                GrapeCity.Win.MultiRow.ComponentActions.SelectPreviousControl.Execute(target)
    '            End If
    '        End Sub
    '    End Class

    '#End Region
    '#End Region

  
End Class