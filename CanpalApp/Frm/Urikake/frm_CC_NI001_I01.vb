'****************************************************************************************************
'*
'* Summary         : 入金入力
'*
'* Create Date     : 201710/02
'* Author          : ANS235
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
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.MultiRow
Imports GrapeCity.Win.MultiRow.InputMan
Imports Common

''' <summary>
''' 入金入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_NI001_I01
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

#Region "MultiRowカラム定義"
	Const C_SHT_DSP_NO As String = "DSP_NO"
	Const C_SHT_NYUKIN_KBN As String = "CMB_NYUKIN_KBN"
	Const C_SHT_AMOUNT As String = "TXT_AMOUNT"
	Const C_SHT_KESAI_DAY As String = "TXT_KESAI_DAY"
	Const C_SHT_BIKO As String = "TXT_BIKO"

#End Region

#Region "内部変数"

	''' <summary>
	''' 処理日
	''' </summary>
	''' <remarks></remarks>
	Dim D_S001_001 As Date?
	''' <summary>
	''' 売掛締日
	''' </summary>
	''' <remarks></remarks>
	Dim D_S001_901 As Date?

	''' <summary>
	''' 請求済み入金の有無区分
	''' </summary>
	''' <remarks></remarks>
	Dim D_CU_F704_EXISTS As Integer = 0

    ''' <summary>
    ''' 引数：入金NO
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_ARGS_NUKIN_NO As String = ""
#End Region

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_NYUKIN_NO
        TXT_SEIKYU_CD
        TXT_SEIKYU_CD_2
    End Enum

    ''' <summary>
    ''' 明細キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX_SHT As Integer
        SHT_NYUKIN_KBN
    End Enum


    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2017.10.02"

    ''' <summary>
    ''' プログラムID
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_NI001_I01"

    ''' <summary>
    ''' プログラム名
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_TITLE As String = "入金入力"

    ''' <summary>
    ''' モード設定
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MOD As String = ""

    ''' <summary>
    ''' SQL
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SQL As String = ""

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT As New DataSet()

    ''' <summary>
    ''' データテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TBL As New DataTable()

    ''' <summary>
    ''' キー
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY As String() = Nothing 'D_RCV_LST_IDXのインデックスを利用

    ''' <summary>
    ''' キー
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY_DTL As String(,) = Nothing


    ''' <summary>
    ''' 初期明細行数設定
    ''' </summary>
    ''' <remarks></remarks>
    Private D_INT_MAX_ROW As Integer = 10

    'Private D_SHT_NYUKIN_KBN(0) As String
    'Private D_SHT_AMOUNT(0) As String
    'Private D_SHT_KESAI_DAY(0) As String
    'Private D_SHT_BIKO(0) As String


#End Region


#Region "Public Property"
    ''' <summary>
    ''' データ更新フラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private P_DAT_UPD_FLG As Boolean = False
    ''' <summary>
    ''' データ更新フラグ(画面起動後、一度でも更新した場合Ｔ)
    ''' </summary>
    ''' <value></value>
    ''' <returns>更新（Ｔ：した　Ｆ：しない）</returns>
    ''' <remarks></remarks>
    Public ReadOnly Property DAT_UPD_FLG As Boolean
        Get
            Return P_DAT_UPD_FLG
        End Get
    End Property

#End Region



#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        MyBase.New()
        '
        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
        Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As String)
        MyBase.New()
        '
        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
        Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        '
        D_ARGS_NUKIN_NO = P1
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"
            'Utl_COM.FNC_CMB_SET(Me)
            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If

            Call SUB_PRG_INT()
            '
            If Me.D_ARGS_NUKIN_NO <> "" Then

                Me.TXT_NYUKIN_NO.Text = D_ARGS_NUKIN_NO

                Call SUB_KEY_REF()

                Call SUB_SET_MOD("U")
            End If
            Call Utl_COM.AddCommonEvent(Me)

            Call SUB_ADD_EVT()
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

    Private Sub frm_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
        Try
            '座標格納
            If Not IsNothing(Me.ActiveControl) Then Utl_COM.P_FRM_LCN = Me.Location()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    Private Sub Frm_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        Try
            Call SUB_PRG_END()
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
            '    Case "GcMultiRow"
            '        'Call MultiRowSheet_LeaveCell(D_CTL, Nothing)
            'End Select
            '
            Select Case e.Key
                Case GrapeCity.Win.Bars.ButtonKeys.F1
                    Call SUB_F01()
                Case GrapeCity.Win.Bars.ButtonKeys.F2
                    Call SUB_F02()
                Case GrapeCity.Win.Bars.ButtonKeys.F3
                    Call SUB_F03()
                Case GrapeCity.Win.Bars.ButtonKeys.F4
                    Call SUB_F04()
                Case GrapeCity.Win.Bars.ButtonKeys.F5
                    Call SUB_F05()
                Case GrapeCity.Win.Bars.ButtonKeys.F6
                    Call SUB_F06()
                Case GrapeCity.Win.Bars.ButtonKeys.F7
                    Call SUB_F07()
                Case GrapeCity.Win.Bars.ButtonKeys.F8
                    Call SUB_F08()
                Case GrapeCity.Win.Bars.ButtonKeys.F9
                    Call SUB_F09()
                Case GrapeCity.Win.Bars.ButtonKeys.F10
                    Call SUB_F10()
                Case GrapeCity.Win.Bars.ButtonKeys.F11
                    Call SUB_F11()
                Case GrapeCity.Win.Bars.ButtonKeys.F12
                    Call SUB_F12()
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


#Region "Event Code (individual)"
    ''' <summary>
    ''' イベントの削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        ' フォーカスイベント
        RemoveHandler TXT_NYUKIN_NO.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_NYUKIN_DAY.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SEIKYU_CD.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SEIKYU_CD_2.GotFocus, AddressOf Me.TXT_GotFocus
        '
        RemoveHandler SHT_明細.CellEnter, AddressOf SHT_明細_CellEnter

        '入力値変更イベント
        'RemoveHandler CMB_TORI_KBN.TextChanging, AddressOf Me.Number_TextChanging

        '入力終了イベント
        RemoveHandler TXT_NYUKIN_NO.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SEIKYU_CD.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SEIKYU_CD_2.Leave, AddressOf Me.TXT_Key_Leave
        '
        RemoveHandler SHT_明細.CellValidating, AddressOf CellValidating

    End Sub
    ''' <summary>
    ''' イベントの登録
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()

        SUB_RMV_EVT()

        ' フォーカスイベント
        AddHandler TXT_NYUKIN_NO.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_NYUKIN_DAY.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SEIKYU_CD.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SEIKYU_CD_2.GotFocus, AddressOf Me.TXT_GotFocus
        '
        AddHandler SHT_明細.CellEnter, AddressOf SHT_明細_CellEnter

        '入力値変更イベント
        'AddHandler CMB_TORI_KBN.TextChanging, AddressOf Me.Number_TextChanging

        '入力終了イベント
        AddHandler TXT_NYUKIN_NO.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SEIKYU_CD.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SEIKYU_CD_2.Leave, AddressOf Me.TXT_Key_Leave
        '
        AddHandler SHT_明細.CellValidating, AddressOf CellValidating
    End Sub


    ''' <summary>
    ''' GotFocus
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

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Select Case sender.Name
                Case Me.TXT_NYUKIN_NO.Name
                    Call SUB_KEY_REF()
                    '
                    TXT_NYUKIN_DAY.Focus()
                    TXT_NYUKIN_DAY.SelectAll()


                Case Me.TXT_SEIKYU_CD.Name, Me.TXT_SEIKYU_CD_2.Name
                    Call SUB_REF_CC_M002_1()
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

#End Region





#Region "Event Code (MultiRow)"

    Private Sub SHT_明細_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)
        Try
            Me.SUB_RMV_EVT()
            If ValidatePositonFLG Then
                SHT_明細.CurrentCellPosition = ValidatePositon
                ValidatePositonFLG = False
            End If
            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
            If SHT_明細.CurrentCellPosition.IsEmpty Then
                Exit Sub
            End If

            Select Case e.CellName
                Case C_SHT_NYUKIN_KBN
                    SUB_KEY_DTL_ADD(e.RowIndex, D_RCV_LST_IDX_SHT.SHT_NYUKIN_KBN, SHT_明細.Rows(e.RowIndex).Item(e.CellName).Value.ToString)
                    If SHT_明細.CurrentCellPosition.RowIndex = e.RowIndex _
                    AndAlso SHT_明細.CurrentCellPosition.CellIndex = e.CellIndex _
                    Then
                        SHT_明細.EndEdit()
                        SHT_明細.BeginEdit(True)
                        'SendKeys.SendWait("%{DOWN}")
                    End If
                    'DirectCast(sender(e.RowIndex, e.CellName), GcComboBoxCell).DropDown.AutoDropDown = True

                Case C_SHT_AMOUNT
                Case C_SHT_KESAI_DAY
                Case C_SHT_BIKO
                    '----------------------------------------------------------------------------
            End Select
            SUB_BTN_CTL()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SUB_ADD_EVT()
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' CellLeave
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellLeave(sender As Object, e As CellEventArgs) Handles SHT_明細.CellLeave
        Try
            Select Case e.CellName
                Case C_SHT_NYUKIN_KBN
                    'DirectCast(sender(e.RowIndex, e.CellName), GcComboBoxCell).DropDown.AutoDropDown = False
                Case C_SHT_AMOUNT
                Case C_SHT_KESAI_DAY
                Case C_SHT_BIKO
                    '----------------------------------------------------------------------------
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellBeginEdit(sender As Object, e As CellBeginEditEventArgs) Handles SHT_明細.CellBeginEdit
        Try

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub



    Dim ValidatePositon As CellPosition = Nothing
    Dim ValidatePositonFLG As Boolean = False

    Private Sub CellValidating(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs)
        Dim D_RTN As Boolean = True
        Try
            Me.SUB_RMV_EVT()
            'RemoveHandler SHT_明細.CellValidating, AddressOf Me.CellValidating
            ValidatePositonFLG = False
            Select Case e.Scope
                Case GrapeCity.Win.MultiRow.CellScope.Row
                    Select Case e.CellName
                        Case C_SHT_AMOUNT
                            Call SUB_MRS_CAL()

                    End Select
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Me.SUB_ADD_EVT()

        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ' シートフォーマットエラー回避
    Private Sub SHT_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_明細.DataError
        e.Cancel = True
        'Call Utl_COM.FNC_ERR_RTN(e.Exception)
    End Sub


    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="GcComboBoxCell"></param>
    ''' <param name="Data"></param>
    ''' <remarks></remarks>
    Public Shared Sub SetGcComboBoxCellList(ByRef GcComboBoxCell As GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell, ByVal Data As DataTable)
        Dim I As Integer = 0
        Dim D_Combox As GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell = Nothing
        Dim D_Template As GrapeCity.Win.MultiRow.Template = Nothing
        If GcComboBoxCell Is Nothing Then
            GoTo EXIT_SUB
        End If
        ' 
        D_Combox = GcComboBoxCell
        'setting column header
        D_Combox.Value = Nothing
        Call D_Combox.ListColumns.Clear()
        D_Combox.DataSource = Data

        D_Combox.ListHeaderPane.Visible = False
        'view text
        D_Combox.ListColumns(0).Visible = False
        D_Combox.ListColumns(1).Width = GcComboBoxCell.Width
        'not view text
        If Data.Columns.Count > 2 Then
            D_Combox.ListColumns(2).Width = GcComboBoxCell.Width
            For I = 3 To Data.Columns.Count - 1
                D_Combox.ListColumns(I).Visible = False
            Next
        End If
        '
        D_Combox.DropDown.Width = GcComboBoxCell.Width
        D_Combox.ValueSubItemIndex = 1
        D_Combox.TextSubItemIndex = 0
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
                Case Keys.F10
                    Call SUB_F10()
                    Return True
            End Select
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_F01()

        Try
            Call SUB_RMV_EVT()
            Call SUB_SET_MOD("A")
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
    End Sub

    ''' <summary>
    ''' F2 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_F02()
        Try
            Call SUB_RMV_EVT()
            Call SUB_SET_MOD("U")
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
    ''' F3 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_F03()
        Try
            Call SUB_RMV_EVT()
            Call SUB_SET_MOD("D")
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
    ''' F4 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_F04()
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
    Private Sub SUB_F05()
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
    Private Sub SUB_F06()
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
    Private Sub SUB_F07()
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
    Private Sub SUB_F08()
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
    Private Sub SUB_F09()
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
    Private Sub SUB_F10()
        Dim D_FRM As frm_CC_SK001_F02 = Nothing

        Try
            '
            D_FRM = New frm_CC_SK001_F02()
            D_FRM.PRG_TITLE = "在庫管理"
            D_FRM.PRG_ID = Me.D_PRG_ID & "→frm_CC_SK001_F02"
            If Not IsNothing(D_FRM) Then
                Me.Hide()
                D_FRM.ShowDialog(Me)
                D_FRM.Dispose()
                D_FRM = Nothing
                Me.Show()
                Me.Refresh()
                Me.Activate()
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not (D_FRM Is Nothing) Then
                D_FRM.Dispose()
                D_FRM = Nothing
            End If
        End Try
        '
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' F11 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_F11()
        Try
            Call SUB_DSP_FND()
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
    Private Sub SUB_F12()
        Try
            If D_MOD.Equals("M") Then
                Me.Close()
            Else
                Call SUB_SET_MOD("M")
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

#Region "初期化"

    ''' <summary>
    ''' プログラム初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_PRG_INT()
        Dim I As Integer = 0
        '
        Try
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            Call SUB_KEY_CLR()
            Call SUB_KEY_DTL_CLR()
            '
            '初期値を設定
            '処理日
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()
            '
            'コンボボックス初期値設定
            Call SUB_INT_CMB()
            '   
            Call SUB_SCR_INT()
            '
            If ADD_FLG Then
                Call SUB_SET_MOD("A")
                Me.ActiveControl = Me.TXT_NYUKIN_DAY
            Else
                Call SUB_SET_MOD("M")
                Me.ActiveControl = Me.TXT_NYUKIN_NO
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
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SCR_INT()
        Dim I As Integer = 0
        '
        Try
            '
            Call Utl_Err.FNC_ERR_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入金入力")
            '
            TXT_PRE_NYUKIN_NO.BackColor = ConstantVariable.ObjectDisabled
            TXT_NYUKIN_DAY.Value = D_S001_001
            Call SUB_MRS_INT()

            Call SUB_KEY_CLR()
            Call SUB_KEY_ADD()
            Call SUB_KEY_DTL_CLR()
            Call SUB_KEY_DTL_ADD()
            '
            D_CU_F704_EXISTS = 0

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            'Call Utl_COM.FNC_CMB_SET(Me)
            Call SUB_INT_CMB_M902_223()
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
    ''' コンボボックス設定:入金種別
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB_M902_223()

        Try
            ' 
            D_SQL = "SPC_M902_LST1 0,223"
            '
            D_TBL.Clear()
            D_TBL = New DataTable
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

            Utl_COM.SetGcComboBoxCell(Me.SHT_明細, C_SHT_NYUKIN_KBN, D_TBL.Copy, "name", "code")
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '
            D_TBL.Clear()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT()
        Try
            Dim I As Integer = 0
            SHT_明細.SuspendLayout()
            SHT_明細.RowCount = 0
            SHT_明細.Rows.Clear()
            SHT_明細.RowCount = D_INT_MAX_ROW
            SHT_明細.CurrentCell.Value = ""

            'If SHT_明細01.MaxMRows <> 0 Then
            '    SHT_明細01.Clear()
            'End If


            For I = 0 To SHT_明細.RowCount - 1 Step 1
                'Call SUB_MRS_NEW_ROW(I)
                SHT_明細.Rows(I).Cells("DSP_NO").Value = I + 1
            Next
            '
            Call SUB_MRS_CAL()

            'SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(SHT_明細.RowCount - 1, C_SHT_NYUKIN_KBN)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.ResumeLayout()
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ELTABLLE KeyEvent
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_明細_NEW_ROW()
        Try
            Call Me.SUB_MRS_NEW_ROW(False)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
                    SHT_明細.Focus()
                End If
                '
                'For D_Loop1 = 0 To .RowCount - 1 Step 1
                '    '行番号再設定
                '    '.Rows(D_Loop1).Cells("DSP_NO").Value = (D_Loop1 + 1).ToString()
                'Next
                '描画有効
                '.EndUpdate()
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'SHT_明細.ResumeLayout()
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

                .Rows(P1).Cells(C_SHT_DSP_NO).Value = 1
                .Rows(P1).Cells(C_SHT_NYUKIN_KBN).Value = ""

                .Rows(P1).Cells(C_SHT_AMOUNT).Value = 0
                .Rows(P1).Cells(C_SHT_KESAI_DAY).Value = Nothing
                .Rows(P1).Cells(C_SHT_BIKO).Value = ""

                .Rows(P1).Cells(C_SHT_NYUKIN_KBN).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(C_SHT_AMOUNT).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(C_SHT_KESAI_DAY).Style.BackColor = ConstantVariable.ObjectLostFocus
                .Rows(P1).Cells(C_SHT_BIKO).Style.BackColor = ConstantVariable.ObjectLostFocus
            End With

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
    End Sub


    ''' <summary>
    ''' ELTABLLE 合計数量計算
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SUB_MRS_CAL()
        Try
            Dim I As Integer = 0
            Dim D_SUM As Decimal = 0

            For I = 0 To SHT_明細.RowCount - 1 Step 1
                D_SUM += Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_AMOUNT).Value, 0)
            Next

            '
            Me.DSP_TOTAL_AMOUNT.Value = D_SUM
            '項目表示(マイナス値対応)
            'Utl_COM.FNC_SET_NUM(DSP_TOTAL_AMOUNT, D_SUM)
            'With DSP_数量合計
            '    If .Value >= 0 Then
            '        .DisabledForeColor = .ForeColor
            '    Else
            '        .DisabledForeColor = .NegativeColor
            '    End If
            'End With

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
    End Sub

#End Region

    ''' <summary>
    ''' 処理モードセット
    ''' </summary>
    ''' <param name="P1">モード</param>
    ''' <remarks></remarks>
    Private Sub SUB_SET_MOD(ByVal P1 As String)
        Dim I As Integer = 0
        Dim D_前番号 As String = ""
        '
        Try
            D_MOD = P1
            '
            Call Utl_Err.FNC_ERR_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
            '
            TXT_NYUKIN_NO.Enabled = True

            'モード別処理
            Select Case P1
                Case "A"
                    'Call SUB_SCR_INT()
                    TXT_NYUKIN_NO.Enabled = False
                    TXT_NYUKIN_NO.Text = ""
                    'TXT_NYUKIN_DAY.Value = D_S001_001
                    '
                    Call SUB_MRS_CAL()
                    '
                    FNC_KEY.KeySets(0).Item(0).Enabled = False
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    '
                    TXT_NYUKIN_DAY.Focus()


                    '
                Case "U"
                    D_前番号 = TXT_PRE_NYUKIN_NO.Text

                    'Call SUB_SCR_INT()

                    TXT_PRE_NYUKIN_NO.Text = D_前番号


                    TXT_NYUKIN_NO.Enabled = True


                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    '
                    TXT_NYUKIN_NO.Focus()

                Case "D"
                    D_前番号 = TXT_PRE_NYUKIN_NO.Text
                    'Call SUB_SCR_INT()
                    TXT_PRE_NYUKIN_NO.Text = D_前番号

                    TXT_NYUKIN_NO.Enabled = True

                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_EXC
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN

                Case "M"
                    'D_前番号 = TXT_前回入庫NO.Text
                    Call SUB_SCR_INT()
                    Call SUB_MRS_INT()
                    'TXT_前回入庫NO.Text = D_前番号

                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = False
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    '
                    TXT_NYUKIN_NO.Focus()
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            SUB_BTN_CTL()
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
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

#Region "画面チェック"

    ''' <summary>
    ''' 画面チェック
    ''' </summary>
    ''' <remarks></remarks>
    Private Function SUB_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        Dim D_STS As Boolean = False
        '
        Try
            ' 未確定の入力の確定
            SHT_明細.CommitEdit()

            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            'Keyチェック
            If Not D_MOD.Equals("A") AndAlso Not D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO).Equals(TXT_NYUKIN_NO.Text) Then
                MsgBox(CNS_COM.C_MSG_KEY_DEF, MsgBoxStyle.Exclamation, "キー値確認")
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
                GoTo EXIT_FUNCTION
            End If
            '空白チェック
            If Not D_MOD.Equals("A") Then
                If Utl_COM.FNC_CNV_NUL(TXT_NYUKIN_NO.Text, "").Equals("") OrElse _
                   Utl_COM.FNC_CNV_NUL(TXT_NYUKIN_NO.Text, "0").Equals("0") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_NO, LBL_NYUKIN_NO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
            End If
            '
            If Not D_MOD.Equals("D") Then
                If IsNothing(TXT_NYUKIN_DAY.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY, "入金日を入力してください！")
                    D_RTN = False
                End If
                If (Utl_COM.FNC_CNV_NUL(TXT_SEIKYU_CD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_CD, LBL_SEIKYU_CD, "請求先CDを入力してください！")
                    D_RTN = False
                End If
            End If

            'MultiRowSheetチェック処理							
            If Not D_MOD.Equals("D") Then
                For I = 0 To SHT_明細.RowCount - 1
                    With SHT_明細.Rows(I)
                        '入力されているかチェックをおこなう				
                        If Not Utl_COM.FNC_CNV_NUL(.Cells(C_SHT_NYUKIN_KBN).Value, "").ToString().Equals("") Then
                            D_STS = True
                            '
                            If Utl_COM.FNC_CNV_NUL(.Cells(C_SHT_NYUKIN_KBN).Value, "").ToString() = "1" _
                            AndAlso .Item(C_SHT_KESAI_DAY).Value Is Nothing _
                            Then
                                'Call Utl_Err.ErrorControlAdd(SHT_明細, "決済日", "決済日を入力してください！")
                                Call Utl_Err.ErrorControlAdd(.Cells.Item(C_SHT_KESAI_DAY), "決済日", "決済日を入力してください！")
                                D_RTN = False
                            End If
                        End If
                    End With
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
        End Try
        '
EXIT_FUNCTION:
        SUB_SCR_CHK = D_RTN
        Exit Function
    End Function


#End Region

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim I As Integer = 0
        Dim D_DTL(4) As String
        '
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim D_CNT_明細行 As Integer = 1
        Dim D_前番号 As String = ""
        Dim D_NOHIN_HAKO As String = ""
        '
        Try
            SHT_明細.CommitEdit()
            '
            If Not SUB_SCR_CHK() Then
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
            D_CNT_明細行 = 1
            For I = 0 To SHT_明細.RowCount - 1 Step 1
                If Not Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_NYUKIN_KBN).Value, "").ToString().Equals("") Then
                    D_DTL(0) &= D_CNT_明細行 & "|"
                    D_DTL(1) &= Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_NYUKIN_KBN).Value, "").ToString & "|"
                    D_DTL(2) &= Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_AMOUNT).Value, 0).ToString & "|"
                    D_DTL(3) &= Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_KESAI_DAY).Value, "").ToString & "|"
                    D_DTL(4) &= Utl_COM.FNC_CNV_NUL(SHT_明細.Rows(I).Cells(C_SHT_BIKO).Value, "").ToString & "|"
                    '
                    D_CNT_明細行 = D_CNT_明細行 + 1
                End If
            Next

            '更新
            '
            D_SQL = "SPC_CC_NI001_I01_ACT1" _
                & " '" & D_MOD & "'" _
                & "," & Utl_COM.FNC_UPD_USR _
                & "," & "'" & D_PRG_ID & "'" _
                & "," & IIf(D_MOD = "A", 0, Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_NO)) _
                & "," & Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_DAY) _
                & "," & Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) _
                & "," & Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2)
            '
            D_SQL &= "," & D_CNT_明細行.ToString _
                    & "," & Utl_RDB.FNC_SQL_VAL(D_DTL(0)) _
                    & "," & Utl_RDB.FNC_SQL_VAL(D_DTL(1)) _
                    & "," & Utl_RDB.FNC_SQL_VAL(D_DTL(2)) _
                    & "," & Utl_RDB.FNC_SQL_VAL(D_DTL(3)) _
                    & "," & Utl_RDB.FNC_SQL_VAL(D_DTL(4))
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_TBL = D_DAT.Tables(0)
            '
            If D_TBL.Rows.Count > 0 Then

                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        Case "9999"
                            Call Utl_Err.ErrorControlAdd(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                        Case "1", "2", "3", "11"
                            Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_NO, LBL_NYUKIN_NO, D_TBL.Rows(I).Item("message"))
                            TXT_NYUKIN_NO.Focus()
                        Case 1001
                            Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY, LBL_NYUKIN_DAY, D_TBL.Rows(I).Item("message"))
                            TXT_NYUKIN_DAY.Focus()
                        Case 1002
                            Call Utl_Err.FNC_ERR_ADD(TXT_SEIKYU_CD, LBL_SEIKYU_CD, D_TBL.Rows(I).Item("message"))
                            TXT_SEIKYU_CD.Focus()

                            'Case 2000, 2001
                            '	Call Utl_Err.ErrorControlAdd(SHT_明細, _
                            '		 "明細", D_TBL.Rows(I).Item("message"))
                        Case 2001
                            Call Utl_Err.ErrorControlAdd(SHT_明細, "明細", D_TBL.Rows(I).Item("message"))
                            SHT_明細.Focus()
                            SHT_明細.CurrentCellPosition = New CellPosition(D_TBL.Rows(I).Item("RECIDX"), "CMB_NYUKIN_KBN")
                        Case 2002
                            Call Utl_Err.ErrorControlAdd(SHT_明細, "明細", D_TBL.Rows(I).Item("message"))
                            SHT_明細.Focus()
                            SHT_明細.CurrentCellPosition = New CellPosition(D_TBL.Rows(I).Item("RECIDX"), "TXT_KESAI_DAY")
                    End Select
                Next I
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            Else
                '正常終了
                If D_MOD.Equals("A") Then
                    MessageBox.Show("No：" & Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("NYUKIN_NO"), "") & "で" & CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                Else
                    MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                End If
                '
                '
                If D_MOD.Equals("A") Then
                    D_前番号 = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("NYUKIN_NO"), "")
                    Dim D_KEEP_NYUKIN_DAY As Nullable(Of Date) = Me.TXT_NYUKIN_DAY.Value
                    Call SUB_SCR_INT()
                    Call SUB_MRS_INT()
                    '
                    Me.TXT_NYUKIN_DAY.Value = D_KEEP_NYUKIN_DAY
                    '
                    TXT_NYUKIN_DAY.Focus()
                    '
                ElseIf D_MOD.Equals("U") Then
                    D_前番号 = TXT_NYUKIN_NO.Text
                    Call SUB_SCR_INT()
                    Call SUB_MRS_INT()
                    '
                    'SUB_KEY_REF()
                    TXT_NYUKIN_NO.Focus()

                    '
                ElseIf D_MOD.Equals("D") Then
                    'Call SUB_SCR_INT()
                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    Call Ctl_USR_IFO.FNC_DEL_IFO()
                    '
                    TXT_NYUKIN_NO.Focus()
                End If
                '
                TXT_PRE_NYUKIN_NO.Text = D_前番号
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

    ''' <summary>
    ''' 項目参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DSP_LST()
        Dim D_FRM As Form = Nothing
        '
        Try
            STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                Case Me.TXT_NYUKIN_NO.Name
                    Call SUB_DSP_FND()
                    GoTo EXIT_SUB

                Case TXT_SEIKYU_CD.Name, TXT_SEIKYU_CD_2.Name
                    'CC_M002
                    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_SEIKYU_CD, D_SQL, False, Me.Name)

                    'Case TXT_TANCD.Name
                    '	'SYS_M202
                    '	D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    '	D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_TANCD, D_SQL, False, Me.Name)

                    'Case Me.SHT_明細.Name
                Case ""
                    Select Case SHT_明細.CurrentCellPosition.CellName
                        Case C_SHT_NYUKIN_KBN
                            'DirectCast(Me.SHT_明細.CurrentCell, GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell).DropDown.
                            SendKeys.SendWait("%{DOWN}")


                        Case Else
                            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                            '
                    End Select

                Case Else
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

            End Select
            '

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
    Private Sub SUB_DSP_FND()
        Dim D_FRM As frm_CC_NI001_F01 = Nothing
        '
        Try
            D_FRM = New frm_CC_NI001_F01(D_RCV_LST_IDX.TXT_NYUKIN_NO, "", True, Me.Name)

            Me.Hide()
            Try
                D_FRM.PRG_TITLE = "入金一覧"
                D_FRM.ShowDialog(Me)
            Catch ex As Exception
            Finally
                D_FRM.Dispose()
                D_FRM = Nothing
                Me.Show()
                Me.Refresh()
                Me.Activate()

            End Try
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
    ''' <param name="P2">DataTable</param>
    ''' <remarks></remarks>
    Public Function FNC_RCV_LST(ByVal P1 As Integer, ByVal P2 As Data.DataRow) As Boolean
        Dim I As Integer = 0
        '
        FNC_RCV_LST = False
        Try
            If IsNothing(P2) Then
                GoTo EXIT_SUB
            End If
            '
            Select Case P1
                Case D_RCV_LST_IDX.TXT_NYUKIN_NO
                    TXT_NYUKIN_NO.Text = Utl_COM.FNC_CNV_NUL(P2("入金No"), 0)
                    D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO) = ""

                    Call SUB_KEY_REF()

                    TXT_NYUKIN_NO.Tag = TXT_NYUKIN_NO.Text                '
                    FNC_RCV_LST = True

                Case D_RCV_LST_IDX.TXT_SEIKYU_CD, D_RCV_LST_IDX.TXT_SEIKYU_CD_2
                    Me.TXT_SEIKYU_CD.Text = Utl_COM.FNC_CNV_NUL(P2("請求先CD"), "")
                    Me.TXT_SEIKYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(P2("請求先支店CD"), "")
                    '
                    Call SUB_REF_CC_M002_1()
                    '
                    FNC_RCV_LST = True

            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Function
    End Function

    ''' <summary>
    ''' データセット ヘッダー、フッター部分
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_SET_DAT_HED(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        '
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            Call SUB_KEY_CLR()
            '
            If P1.Rows.Count > 0 Then
                With P1.Rows(P2)
                    '----------ヘッダー
                    Me.TXT_NYUKIN_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("NYUKIN_NO"), "")
                    Utl_COM.FNC_SET_DTT(TXT_NYUKIN_DAY, .Item("NYUKIN_DAY"))
                    Me.TXT_SEIKYU_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_CD"), "0")
                    Me.TXT_SEIKYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_CD_2"), "0")
                    Me.DSP_SEIKYU_CD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_CD_NAME"), "")
                    'Me.TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD"), "0")
                    Me.DSP_TANCD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD_NAME"), "")
                    '
                    D_CU_F704_EXISTS = Utl_COM.FNC_CNV_NUL(.Item("CU_F704_EXISTS"), 0)
                End With
                '
                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                If CInt(Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    MessageBox.Show("入金番号:" & TXT_NYUKIN_NO.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                Else
                    If D_MOD.Equals("M") Then
                        FNC_KEY.KeySets(0).Item(1).Enabled = True
                    End If
                    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                End If

            Else

                D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO) = TXT_NYUKIN_NO.Text()
                '
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("入金番号:" & TXT_NYUKIN_NO.Text & "は存在しません。", "確認", MessageBoxButtons.OK)
                    Me.TXT_NYUKIN_NO.Focus()
                End If
                Call SUB_SCR_INT()
                TXT_NYUKIN_NO.Text = D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO)
            End If
            '
            Call SUB_KEY_ADD()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' データセット 明細
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_SET_DAT_DTL(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        'Dim I As Integer = 0
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If

            '    明細クリア()
            Call SUB_MRS_INT()
            'SHT_明細.SuspendLayout()
            'SHT_明細.Rows.Clear()
            'SHT_明細.RowCount = 1
            If Me.D_INT_MAX_ROW >= P1.Rows.Count Then
                SHT_明細.RowCount = Me.D_INT_MAX_ROW
            Else
                SHT_明細.RowCount = P1.Rows.Count
            End If
            Call SUB_KEY_DTL_CLR()

            If P1.Rows.Count > 0 Then

                Try
                    '
                    SUB_RMV_EVT()
                    '
                    For I = 0 To P1.Rows.Count - 1 Step 1
                        'SUB_MRS_NEW_ROW(I)
                        With P1.Rows(I)
                            'SHT_明細.Item(I, "DSP_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_GYONO"), "")
                            SHT_明細.Item(I, C_SHT_NYUKIN_KBN).Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKIN_KBN"), "")
                            Utl_COM.GcComboBoxCellSelectedIndex(SHT_明細.Item(I, C_SHT_NYUKIN_KBN))
                            'SHT_明細.Item(I, C_SHT_NYUKIN_KBN_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKIN_KBN_NAME"), "")
                            SHT_明細.Item(I, C_SHT_AMOUNT).Value = Utl_COM.FNC_CNV_NUL(.Item("AMOUNT"), 0)
                            'SHT_明細.Item(I, C_SHT_BILL_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("BILL_NO"), "")
                            If IsDate(.Item("KESAI_DAY")) Then
                                SHT_明細.Item(I, C_SHT_KESAI_DAY).Value = CDate(.Item("KESAI_DAY"))
                            Else
                                SHT_明細.Item(I, C_SHT_KESAI_DAY).Value = Nothing
                            End If
                            SHT_明細.Item(I, C_SHT_BIKO).Value = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                        End With
                        '
                        Call SUB_KEY_DTL_ADD(I)
                    Next
                    SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(P1.Rows.Count - 1, C_SHT_NYUKIN_KBN)
                Catch ex As Exception
                Finally
                    SUB_ADD_EVT()
                End Try

            End If
            '
            Call SUB_MRS_CAL()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_明細.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#Region "項目参照"

    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_REF()
        Try
            If Not TXT_NYUKIN_NO.Text().Equals("") Then
                If Not TXT_NYUKIN_NO.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO)) Then
                    D_SQL = "SPC_CC_NI001_I01_INQ1 " & _
                     Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_NO)
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    If D_TBL.Rows.Count > 0 Then
                        '取得データ設定処理
                        Call SUB_SET_DAT_HED(D_TBL)
                        '
                        '明細取得
                        D_TBL.Clear()
                        D_SQL = "SPC_CC_NI001_I01_INQ2 " & _
                          Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_NO)
                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

                        '取得データ設定処理
                        Call SUB_SET_DAT_DTL(D_TBL)
                        '
                        Me.SHT_明細.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(0, C_SHT_NYUKIN_KBN)
                    Else
                        MsgBox("その入金NOは登録されていません！", vbExclamation, "確　認")
                        D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO) = ""
                        TXT_NYUKIN_NO.Focus()
                        TXT_NYUKIN_NO.SelectAll()
                    End If
                    D_KEY(0) = TXT_NYUKIN_NO.Text
                Else
                    D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO) = TXT_NYUKIN_NO.Text
                End If
            Else
                D_KEY(D_RCV_LST_IDX.TXT_NYUKIN_NO) = TXT_NYUKIN_NO.Text
                '
            End If
            '
            Call SUB_KEY_ADD()
            Call SUB_KEY_DTL_ADD()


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
    ''' 請求先参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_CC_M002_1()
        Dim D_TBL As New DataTable

        Try
            If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SEIKYU_CD, TXT_SEIKYU_CD.Text)) _
            OrElse (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SEIKYU_CD_2, TXT_SEIKYU_CD_2.Text)) _
            Then
                '
                '------------------------------------
                ' SQL発行
                '------------------------------------
                If Not Utl_COM.FNC_CNV_NUL(TXT_SEIKYU_CD.Text, "").Equals("") _
                OrElse Not Utl_COM.FNC_CNV_NUL(TXT_SEIKYU_CD_2.Text, "").Equals("") _
                Then
                    D_SQL = "SPC_CC_M002_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "'," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," & _
                            "1"
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                Else
                    D_TBL = Nothing
                End If
                '
                '------------------------------------
                ' データ参照
                '------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    With D_TBL.Rows(0)
                        Me.DSP_SEIKYU_CD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        Me.DSP_TANCD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD_MEI"), "")
                    End With
                Else
                    Me.DSP_SEIKYU_CD_NAME.Text = ""
                    Me.DSP_TANCD_NAME.Text = ""
                End If
                '
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_CD, TXT_SEIKYU_CD.Text)
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_CD_2, TXT_SEIKYU_CD_2.Text)
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub

#End Region

#Region "制御"
    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_BTN_CTL()
        Try
            '対象コントロール(SUB_DSP_LST参照)
            Select Case ActiveControl.Name
                Case Me.TXT_NYUKIN_NO.Name
                    If D_MOD = "A" Then
                        FNC_KEY.KeySets(0).Item(3).Enabled = False
                    Else
                        FNC_KEY.KeySets(0).Item(3).Enabled = True
                    End If
                Case TXT_SEIKYU_CD.Name, TXT_SEIKYU_CD_2.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True
                Case SHT_明細.Name
                    Select Case SHT_明細.CurrentCell.Name
                        Case C_SHT_NYUKIN_KBN
                            FNC_KEY.KeySets(0).Item(3).Enabled = True
                        Case Else
                            FNC_KEY.KeySets(0).Item(3).Enabled = False
                    End Select
                    '
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
    End Sub

#End Region


#Region "Calc"




#End Region

#End Region

#Region "合計色設定"

    ''' <summary>
    ''' 合計色設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DSP_CLR(ByRef P1 As Object)
        Try
            With P1
                If CDbl(Utl_COM.FNC_CNV_NUL(.Value, 0)) >= 0 Then
                    .DisabledForeColor = .ForeColor
                Else
                    'NegativeColor
                    .DisabledForeColor = Color.Red
                End If
            End With
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 合計色設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DSP_CLR_SHT_明細(ByRef P1 As Object)
        Try
            With P1
                If CDbl(Utl_COM.FNC_CNV_NUL(.Value, 0)) >= 0 Then
                    .Style.DisabledForeColor = .Style.ForeColor
                Else
                    'NegativeColor
                    .Style.DisabledForeColor = Color.Red
                End If
            End With
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
SUB_EXIT:
        Exit Sub
    End Sub

#End Region

#Region "共通からの移行"

    Shared C_SHT_明細_HED_BGD_CLR As Color = Color.CornflowerBlue
    Shared C_SHT_明細_HED_FOR_CLR As Color = Color.RoyalBlue
    Shared C_TXT_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    Shared C_ERR_CLR As Color = Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    ''ﾃｷｽﾄﾌｫｰｶｽ取得時配色
    '   Public Shared C_TXT_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    '   'ﾃｷｽﾄﾌｫｰｶｽ消失時配色
    '   Public Shared C_TXT_LST_CLR As Color = SystemColors.Window
    '   'DisabledBackColor配色
    '   Public Shared C_TXT_DSB_CLR As Color = SystemColors.Info
    '   'ﾃｷｽﾄｴﾗｰ時配色
    '   Public Shared C_ERR_CLR As Color = Color.FromArgb(CType(255, Byte), CType(192, Byte), CType(192, Byte))
    '   'ｺﾝﾎﾞ退職者用配色
    '   Public Shared C_CMB_DSB_CLR As Color = Color.SandyBrown

    '   'ﾎﾞﾀﾝﾌｫｰｶｽ取得時配色
    '   Public Shared C_BTN_GOT_CLR As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    '   'ﾎﾞﾀﾝﾌｫｰｶｽ消失時配色
    '   Public Shared C_BTN_LST_CLR As Color = SystemColors.Control

    '*********************************************************************************************************
    '*
    '*  処理概要：行番号背景セット（全行）
    '*
    '*  引数　　：1:MultiRowSheet
    '*            2:対象行名称
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    Public Shared Sub SUB_INT_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As String)
        Try
            Dim I As Integer = 0

            If IsNothing(P1) OrElse P1.RowCount = 0 Then
                GoTo EXIT_FNC
            End If

            For I = 0 To P1.RowCount - 1 Step 1
                SUB_INT_ROW(P1, P2, I)
            Next

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：行番号背景セット（１行）
    '*
    '*  引数　　：1:MultiRowSheet
    '*            2:対象行名称
    '*            3:行番号
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    Public Shared Sub SUB_INT_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As String, ByVal P3 As Integer)
        Try
            '2012/07/25修正
            '.Enabled=Falseの場合、DisabledBackColorのほうが優先のため
            If P1.Item(P3, P2).Enabled Or P1.Item(P3, P2).ReadOnly = False Then
                P1.Rows(P3).Cells(P2).Style.BackColor = C_SHT_明細_HED_BGD_CLR
                P1.Rows(P3).Cells(P2).Style.ForeColor = C_SHT_明細_HED_FOR_CLR
            Else
                P1.Rows(P3).Cells(P2).Style.DisabledBackColor = C_SHT_明細_HED_BGD_CLR
                P1.Rows(P3).Cells(P2).Style.DisabledForeColor = C_SHT_明細_HED_FOR_CLR
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Exit Sub
    End Sub

#End Region

#Region "独自"


#Region "KEYチェック"

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD()
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NYUKIN_NO, TXT_NYUKIN_NO.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_CD, TXT_SEIKYU_CD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SEIKYU_CD_2, TXT_SEIKYU_CD_2.Text)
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
        '
        '初期化
        ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length - 1)
        '
        '明細キーのクリア
        'Call SUB_KEY_DTL_CLR()
    End Sub


    ''' <summary>
    ''' キーの追加(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_DTL_ADD()
        For intRowIdx = 0 To Me.SHT_明細.RowCount - 1
            Call SUB_KEY_DTL_ADD(intRowIdx)
        Next
    End Sub

    ''' <summary>
    ''' キーの追加(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    Private Sub SUB_KEY_DTL_ADD(ByVal P1 As Integer)
        Call SUB_KEY_DTL_ADD(P1, D_RCV_LST_IDX_SHT.SHT_NYUKIN_KBN, Utl_COM.FNC_CNV_NUL(Me.SHT_明細.Item(P1, C_SHT_NYUKIN_KBN).Value, "").ToString)
    End Sub

    ''' <summary>
    ''' キーの追加（明細）
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">ID</param>
    ''' <param name="P3">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_DTL_ADD(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String)
        If UBound(D_KEY_DTL, 1) < P1 Then
            ReDim Preserve D_KEY_DTL(P1, System.Enum.GetNames(GetType(D_RCV_LST_IDX_SHT)).Length - 1)
        End If
        D_KEY_DTL(P1, P2) = P3
    End Sub

    ''' <summary>
    ''' キー変更チェック(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_DTL_CHK(ByVal P1 As Integer) As Boolean
        If (FNC_KEY_DTL_CHK(P1, D_RCV_LST_IDX_SHT.SHT_NYUKIN_KBN, Utl_COM.FNC_CNV_NUL(Me.SHT_明細.Item(P1, C_SHT_NYUKIN_KBN).Value, "").ToString)) _
        Then
            Return True
        Else
            Return False
        End If
    End Function

    ''' <summary>
    ''' キー変更チェック(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">ID</param>
    ''' <param name="P3">テキスト</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_DTL_CHK(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String) As Boolean
        If D_KEY_DTL(P1, P2).Equals(P3) Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' キーのクリア(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_DTL_CLR()
        '
        '明細キーのクリア
        ReDim D_KEY_DTL(Me.SHT_明細.RowCount - 1, System.Enum.GetNames(GetType(D_RCV_LST_IDX_SHT)).Length - 1)

    End Sub

#End Region



#End Region


End Class