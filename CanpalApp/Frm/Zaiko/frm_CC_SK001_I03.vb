Imports Common
Imports System.Windows.Forms
Imports System.Drawing

''****************************************************************************************************
''*
''* Summary         : 移動入力
''*
''* Create Date     : 
''* Author          : 
''*
''* Last Update     :
''* Updater         :
''* Updated Contents:
''*
''****************************************************************************************************
''****************************************************************************************************
''* Imports
''****************************************************************************************************


' ''' <summary>
' ''' 移動入力
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_SK001_I03
    Implements Common.intKenKbn, Common.IntCmnFrm

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_MOVE_NO
        TXT_IDOSIJI_NO
        TXT_SYUKA_SOKO
        TXT_SAKI_SOKO
        TXT_HNCD_01
        TXT_SIZE_01
        TXT_COLOR_01
        TXT_HNCD_02
        TXT_SIZE_02
        TXT_COLOR_02
        TXT_HNCD_03
        TXT_SIZE_03
        TXT_COLOR_03
        TXT_HNCD_04
        TXT_SIZE_04
        TXT_COLOR_04
        TXT_HNCD_05
        TXT_SIZE_05
        TXT_COLOR_05
        TXT_HNCD_06
        TXT_SIZE_06
        TXT_COLOR_06
        TXT_IDOSIJI_NO2

    End Enum

    Private Const STOCK_BACD2 As String = "''"
    Private Const BAD_KBN As String = "0"
    ''' <summary>
    ''' フォーム名(表示用+テーブル追加)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_SK001_I03"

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
    ''' モード設定
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MOD As String = ""

    ''' <summary>
    ''' キー
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY As String() = Nothing

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.12.12"

    ''' <summary>
    ''' Multirow データ保存
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SHT_CS_F102_KEY1() As String = {"", "", "", "", "", "", "", "", ""}
    Private D_SHT_CS_F102_KEY2() As String = {"", "", "", "", "", "", "", "", ""}
    Private D_SHT_CS_F102_KEY3() As String = {"", "", "", "", "", "", "", "", ""}
    Private D_SHT_CS_F102_Suryo() As Decimal = {0, 0, 0, 0, 0, 0}
    ''' <summary>
    ''' 初期明細行数設定
    ''' </summary>
    ''' <remarks></remarks>
    Private C_INT_MAX_ROW As Integer = 1

    ''' <summary>
    ''' 商品コード保存用
    ''' </summary>
    ''' <remarks></remarks>
    Private D_HNCD As Object()

    ''' <summary>
    ''' 売単価保存用
    ''' </summary>
    ''' <remarks></remarks>
    Private D_URITAN As Object()

    ''' <summary>
    ''' 仕入単価保存用
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SITAN As Object()

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
        Utl_COM.P_FRM_WIT.show()
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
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
            Call Utl_COM.AddCommonEvent(Me)

            Call SUB_ADD_EVT()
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
        ' フォーカスイベント
        RemoveHandler TXT_MOVE_NO.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOTO_SOKO.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SAKI_SOKO.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_BIKO.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_01.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_01.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_01.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_01.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_02.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_02.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_02.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_02.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_03.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_03.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_03.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_03.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_04.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_04.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_04.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_04.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_05.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_05.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_05.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_05.GotFocus, AddressOf Me.TXT_GotFocus

        RemoveHandler TXT_HINCD_06.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE_06.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR_06.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_MOVE_SU_06.GotFocus, AddressOf Me.TXT_GotFocus


        '入力値変更イベント
        'RemoveHandler CMB_TORI_KBN.TextChanging, AddressOf Me.Number_TextChanging
        'AddHandler TXT_STOCK_BACD.TextChanging, AddressOf Me.Number_TextChanging

        ''入力終了イベント
        RemoveHandler TXT_MOVE_NO.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOTO_SOKO.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SAKI_SOKO.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_01.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_01.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_01.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_01.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_02.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_02.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_02.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_02.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_03.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_03.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_03.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_03.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_04.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_04.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_04.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_04.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_05.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_05.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_05.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_05.Leave, AddressOf Me.TXT_Key_Leave

        RemoveHandler TXT_HINCD_06.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_SIZE_06.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_COLOR_06.Leave, AddressOf Me.TXT_Key_Leave
        RemoveHandler TXT_MOVE_SU_06.Leave, AddressOf Me.TXT_Key_Leave

    End Sub
    ''' <summary>
    ''' イベントの登録
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()

        SUB_RMV_EVT()

        AddHandler TXT_MOVE_NO.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOTO_SOKO.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SAKI_SOKO.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_BIKO.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_01.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_01.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_01.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_01.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_02.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_02.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_02.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_02.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_03.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_03.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_03.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_03.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_04.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_04.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_04.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_04.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_05.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_05.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_05.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_05.GotFocus, AddressOf Me.TXT_GotFocus

        AddHandler TXT_HINCD_06.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE_06.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR_06.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_MOVE_SU_06.GotFocus, AddressOf Me.TXT_GotFocus


        '入力値変更イベント
        'ADDHandler CMB_TORI_KBN.TextChanging, AddressOf Me.Number_TextChanging
        'AddHandler TXT_STOCK_BACD.TextChanging, AddressOf Me.Number_TextChanging

        '入力終了イベント
        AddHandler TXT_MOVE_NO.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOTO_SOKO.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SAKI_SOKO.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_01.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_01.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_01.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_01.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_02.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_02.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_02.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_02.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_03.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_03.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_03.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_03.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_04.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_04.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_04.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_04.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_05.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_05.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_05.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_05.Leave, AddressOf Me.TXT_Key_Leave

        AddHandler TXT_HINCD_06.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_SIZE_06.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_COLOR_06.Leave, AddressOf Me.TXT_Key_Leave
        AddHandler TXT_MOVE_SU_06.Leave, AddressOf Me.TXT_Key_Leave

    End Sub
    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()

            TXT_MOVE_DAY.Focus()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    Private Sub frm_KC_SK001_I01_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
        Try
            '座標格納
            If Not IsNothing(Me.ActiveControl) Then Utl_COM.P_FRM_LCN = Me.Location()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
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



#Region "Event Code (individual)"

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
                Case TXT_MOVE_NO.Name
                    Call SUB_KEY_REF()

                Case "TXT_MOTO_SOKO"
                    Call SUB_REF_001(0, TXT_MOTO_SOKO, DSP_MOTO_SOKO)
                Case "TXT_SAKI_SOKO"
                    Call SUB_REF_001(0, TXT_SAKI_SOKO, DSP_SAKI_SOKO)
                Case TXT_HINCD_01.Name, TXT_SIZE_01.Name, TXT_COLOR_01.Name
                    Call SUB_REF_101(0, TXT_HINCD_01, TXT_SIZE_01, TXT_COLOR_01, DSP_HINCD_NAME_01, DSP_SIZE_NAME_01, DSP_COLOR_NAME_01, TXT_MOVE_SU_01, DSP_MOVE_STOCK_SU_01, DSP_SAKI_STOCK_SU_01)


                    SUB_SUM_SU()
                Case TXT_HINCD_02.Name, TXT_SIZE_02.Name, TXT_COLOR_02.Name
                    Call SUB_REF_101(1, TXT_HINCD_02, TXT_SIZE_02, TXT_COLOR_02, DSP_HINCD_NAME_02, DSP_SIZE_NAME_02, DSP_COLOR_NAME_02, TXT_MOVE_SU_02, DSP_MOVE_STOCK_SU_02, DSP_SAKI_STOCK_SU_02)

                    SUB_SUM_SU()
                Case TXT_HINCD_03.Name, TXT_SIZE_03.Name, TXT_COLOR_03.Name
                    Call SUB_REF_101(2, TXT_HINCD_03, TXT_SIZE_03, TXT_COLOR_03, DSP_HINCD_NAME_03, DSP_SIZE_NAME_03, DSP_COLOR_NAME_03, TXT_MOVE_SU_03, DSP_MOVE_STOCK_SU_03, DSP_SAKI_STOCK_SU_03)

                    SUB_SUM_SU()
                Case TXT_HINCD_04.Name, TXT_SIZE_04.Name, TXT_COLOR_04.Name
                    Call SUB_REF_101(3, TXT_HINCD_04, TXT_SIZE_04, TXT_COLOR_04, DSP_HINCD_NAME_04, DSP_SIZE_NAME_04, DSP_COLOR_NAME_04, TXT_MOVE_SU_04, DSP_MOVE_STOCK_SU_04, DSP_SAKI_STOCK_SU_04)

                    SUB_SUM_SU()
                Case TXT_HINCD_05.Name, TXT_SIZE_05.Name, TXT_COLOR_05.Name
                    Call SUB_REF_101(4, TXT_HINCD_05, TXT_SIZE_05, TXT_COLOR_05, DSP_HINCD_NAME_05, DSP_SIZE_NAME_05, DSP_COLOR_NAME_05, TXT_MOVE_SU_05, DSP_MOVE_STOCK_SU_05, DSP_SAKI_STOCK_SU_05)

                    SUB_SUM_SU()

                Case TXT_HINCD_06.Name, TXT_SIZE_06.Name, TXT_COLOR_06.Name
                    Call SUB_REF_101(5, TXT_HINCD_06, TXT_SIZE_06, TXT_COLOR_06, DSP_HINCD_NAME_06, DSP_SIZE_NAME_06, DSP_COLOR_NAME_06, TXT_MOVE_SU_06, DSP_MOVE_STOCK_SU_06, DSP_SAKI_STOCK_SU_06)

                    SUB_SUM_SU()
                Case TXT_MOVE_SU_01.Name, TXT_MOVE_SU_02.Name, TXT_MOVE_SU_03.Name, TXT_MOVE_SU_04.Name, TXT_MOVE_SU_05.Name, TXT_MOVE_SU_06.Name
                    SUB_SUM_SU()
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

#Region " LeaveEvent "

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
            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
            '   
            'Call SUB_SCR_INT() 'CALL SUB_SET_MODE
            ''
            'Call SUB_MRS_INT()'CALL SUB_SET_MODE
            '   
            Call SUB_SET_MOD("A")
            SUB_SCR_INT()
            '
            Me.ActiveControl = Me.TXT_MOVE_NO ' ロード時フォーカス設定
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
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            TXT_PREMOVE_NO.BackColor = ConstantVariable.ObjectDisabled
            'DSP_STOCK_BACD.BackColor = ConstantVariable.ObjectDisabled
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "移動入力")

            Call Ctl_USR_IFO.FNC_CLR_IFO()

            TXT_MOVE_DAY.Value = Date.Parse(Date.Today.ToString("yyyy/MM/dd"))

            For I = 0 To D_KEY.Length - 1
                D_KEY(I) = ""
            Next

            ReDim D_SHT_CS_F102_KEY1(5)
            ReDim D_SHT_CS_F102_KEY2(5)
            ReDim D_SHT_CS_F102_KEY3(5)
            ReDim D_SHT_CS_F102_Suryo(5)

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 初期設定メイン1
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SET_INI_MAIN1()
        Try
            '注文番号を初期化
            'Me.TXT_伝票番号.Text = ""
            '出荷日にシステムデートを設定
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT()
        Try
            Dim I As Integer = 0
            TXT_HINCD_01.Text = ""
            TXT_SIZE_01.Text = ""
            TXT_COLOR_01.Text = ""
            TXT_MOVE_SU_01.Text = ""
            DSP_MOVE_STOCK_SU_01.Text = ""
            DSP_SAKI_STOCK_SU_01.Text = ""
            DSP_HINCD_NAME_01.Text = ""
            DSP_SIZE_NAME_01.Text = ""
            DSP_COLOR_NAME_01.Text = ""

            TXT_HINCD_02.Text = ""
            TXT_SIZE_02.Text = ""
            TXT_COLOR_02.Text = ""
            TXT_MOVE_SU_02.Text = ""
            DSP_MOVE_STOCK_SU_02.Text = ""
            DSP_SAKI_STOCK_SU_02.Text = ""
            DSP_HINCD_NAME_02.Text = ""
            DSP_SIZE_NAME_02.Text = ""
            DSP_COLOR_NAME_02.Text = ""

            TXT_HINCD_03.Text = ""
            TXT_SIZE_03.Text = ""
            TXT_COLOR_03.Text = ""
            TXT_MOVE_SU_03.Text = ""
            DSP_MOVE_STOCK_SU_03.Text = ""
            DSP_SAKI_STOCK_SU_03.Text = ""
            DSP_HINCD_NAME_03.Text = ""
            DSP_SIZE_NAME_03.Text = ""
            DSP_COLOR_NAME_03.Text = ""

            TXT_HINCD_04.Text = ""
            TXT_SIZE_04.Text = ""
            TXT_COLOR_04.Text = ""
            TXT_MOVE_SU_04.Text = ""
            DSP_MOVE_STOCK_SU_04.Text = ""
            DSP_SAKI_STOCK_SU_04.Text = ""
            DSP_HINCD_NAME_04.Text = ""
            DSP_SIZE_NAME_04.Text = ""
            DSP_COLOR_NAME_04.Text = ""

            TXT_HINCD_05.Text = ""
            TXT_SIZE_05.Text = ""
            TXT_COLOR_05.Text = ""
            TXT_MOVE_SU_05.Text = ""
            DSP_MOVE_STOCK_SU_05.Text = ""
            DSP_SAKI_STOCK_SU_05.Text = ""
            DSP_HINCD_NAME_05.Text = ""
            DSP_SIZE_NAME_05.Text = ""
            DSP_COLOR_NAME_05.Text = ""

            TXT_HINCD_06.Text = ""
            TXT_SIZE_06.Text = ""
            TXT_COLOR_06.Text = ""
            TXT_MOVE_SU_06.Text = ""
            DSP_MOVE_STOCK_SU_06.Text = ""
            DSP_SAKI_STOCK_SU_06.Text = ""
            DSP_HINCD_NAME_06.Text = ""
            DSP_SIZE_NAME_06.Text = ""
            DSP_COLOR_NAME_06.Text = ""

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            'SHT_CS_F102.ResumeLayout()
        End Try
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
            '2012/12/17 清海 型修正
            Dim D_SUM As Double = 0

            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_01.Value, 0)
            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_02.Value, 0)
            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_03.Value, 0)
            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_04.Value, 0)
            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_05.Value, 0)
            D_SUM += Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_06.Value, 0)

            '2012/12/19 修正 -------------------------------------------
            '2012/12/17 清海 修正
            'DSP_数量合計.Value = D_SUM

            '項目表示(マイナス値対応)
            Utl_COM.FNC_SET_NUM(TXT_MOVE_SU_KEI, D_SUM)
            With TXT_MOVE_SU_KEI
                If Utl_COM.FNC_CNV_NUL(.Value, 0) >= 0 Then
                    .DisabledForeColor = .ForeColor
                Else
                    .DisabledForeColor = .NegativeColor
                End If
            End With

            '----------------------------------------------------------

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
            TXT_MOVE_NO.Enabled = True

            'モード別処理
            Select Case P1
                Case "A"
                    'Call SUB_SCR_INT()
                    TXT_MOVE_NO.Enabled = False


                    TXT_MOVE_NO.Text = ""
                    TXT_MOVE_DAY.Focus()
                    'TXT_取引日.Value = TXT_MOVE_DAY.Value
                    '2012/11/20 在庫再計算追加
                    Call SUB_CAL_ZAI()

                    '2012/12/19 数量計算追加
                    Call SUB_MRS_CAL()
                    '
                    FNC_KEY.KeySets(0).Item(0).Enabled = False
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                Case "U"
                    D_前番号 = TXT_PREMOVE_NO.Text

                    'Call SUB_SCR_INT()

                    TXT_PREMOVE_NO.Text = D_前番号


                    TXT_MOVE_NO.Enabled = True
                    TXT_MOVE_NO.Focus()
                    'CMB_TORI_KBN.Enabled = False

                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    '
                Case "D"
                    D_前番号 = TXT_PREMOVE_NO.Text

                    'Call SUB_SCR_INT()

                    TXT_PREMOVE_NO.Text = D_前番号

                    TXT_MOVE_NO.Enabled = True
                    TXT_MOVE_NO.Focus() '.Focus()
                    'CMB_TORI_KBN.Enabled = False

                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = CNS_COM.C_BTN_MSG_EXC
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    '
                Case "M"
                    'D_前番号 = TXT_前回入庫NO.Text
                    Call SUB_SCR_INT()
                    Call SUB_MRS_INT()

                    'TXT_前回入庫NO.Text = D_前番号
                    TXT_MOVE_NO.Focus() ' .Focus()
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = False
                    FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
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
    ''' 在庫再計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_ZAI()
        Dim D_TBL As DataTable = Nothing
        Try
            Dim I As Integer = 0
            Dim D_DTL() As String = {"", "", "", "", ""}



            ''入庫場所の入力がない場合は再計算させない
            'If TXT_STOCK_BACD.Text.Length = 0 AndAlso TXT_STOCK_BACD.Text.Length = 0 Then

            '    '1行以上明細がある場合在庫数初期化
            '    Call SUB_INT_ZAI()
            '    '
            '    GoTo EXIT_FUNCTION
            'End If


        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 在庫表示部分初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_ZAI()

        Try
            TXT_MOVE_SU_01.Value = 0
            TXT_MOVE_SU_02.Value = 0
            TXT_MOVE_SU_03.Value = 0
            TXT_MOVE_SU_04.Value = 0
            TXT_MOVE_SU_05.Value = 0
            TXT_MOVE_SU_06.Value = 0
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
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
        Dim D_TORI_SQL As String = ""
        Dim D_TORI_TBL As DataTable = Nothing
        Dim DUP_CNT_ARR As New ArrayList
        '
        Try
            '' 未確定の入力の確定
            'If Not SHT_CS_F102.CurrentCellPosition.IsEmpty Then
            '    If Not ActiveControl Is Nothing Then
            '        If ActiveControl.Equals(Me.SHT_CS_F102) Then

            '            If TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcNumber Then
            '                SHT_CS_F102.Rows(SHT_CS_F102.CurrentCell.RowIndex).Cells(SHT_CS_F102.CurrentCell.Name).Value = CType(ActiveControl, GcNumber).Value
            '            ElseIf TypeOf (ActiveControl) Is GrapeCity.Win.Editors.GcTextBox Then
            '                SHT_CS_F102.Rows(SHT_CS_F102.CurrentCell.RowIndex).Cells(SHT_CS_F102.CurrentCell.Name).Value = CType(ActiveControl, GcTextBox).Text
            '            End If
            '        End If


            '    End If
            'End If

            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            'Keyチェック
            If Not D_MOD.Equals("A") AndAlso Not D_KEY(D_RCV_LST_IDX.TXT_MOVE_NO).Equals(TXT_MOVE_NO.Text) Then
                MsgBox(CNS_COM.C_MSG_KEY_DEF, MsgBoxStyle.Exclamation, "キー値確認")
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
                GoTo EXIT_FUNCTION
            End If
            '空白チェック
            If Not D_MOD.Equals("A") Then
                If Utl_COM.FNC_CNV_NUL(TXT_MOVE_NO.Text, "").Equals("") OrElse _
                   Utl_COM.FNC_CNV_NUL(TXT_MOVE_NO.Text, "0").Equals("0") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_NO, LBL_IDOSIJI_NO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
            End If
            '
            If Not D_MOD.Equals("D") Then
                If IsNothing(TXT_MOVE_DAY.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_DAY, LBL_MOVE_DAY, LBL_MOTO_SOKO.Text & "を入力してください！") '  "入庫日を入力してください！")
                    D_RTN = False
                End If

                If Utl_COM.FNC_CNV_NUL(TXT_MOTO_SOKO.Text, "").Equals("") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_MOTO_SOKO, LBL_MOTO_SOKO, LBL_MOTO_SOKO.Text & "を入力してください！")
                    D_RTN = False
                End If
                If Utl_COM.FNC_CNV_NUL(TXT_SAKI_SOKO.Text, "").Equals("") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SAKI_SOKO, LBL_SAKI_SOKO, LBL_SAKI_SOKO.Text & "を入力してください！")
                    D_RTN = False
                End If
            End If
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_01.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_01.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_01.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_01.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_01, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

            End If
            '
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_02.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_02.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_02.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_02.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_02, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

            End If
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_03.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_03.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_03.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_03.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_03, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

            End If
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_04.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_04.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_04.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_04.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_04, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

            End If
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_05.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_05.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_05.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_05.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_05, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

            End If
            If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_06.Value, 0) > 0 Then

                If Utl_COM.FNC_CNV_NUL(TXT_HINCD_06.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_SIZE_06.Text, "").Equals("") _
                And Utl_COM.FNC_CNV_NUL(TXT_COLOR_06.Text, "").Equals("") Then

                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_06, LBL_HINCD, LBL_HINCD.Text & "を入力してください！")
                    D_RTN = False
                Else
                    D_STS = True
                End If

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
        SUB_SCR_CHK = D_RTN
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
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_01.Text, "").ToString.Equals(String.Empty) Then
                    '入力された数量と在庫数の比較
                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_01.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_01.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 1) & Environment.NewLine
                        D_RTN = True
                    End If
                End If
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_02.Text, "").ToString.Equals(String.Empty) Then

                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_02.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_02.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 2) & Environment.NewLine
                        D_RTN = True
                    End If
                End If
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_03.Text, "").ToString.Equals(String.Empty) Then
                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_03.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_03.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 3) & Environment.NewLine
                        D_RTN = True
                    End If
                End If
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_04.Text, "").ToString.Equals(String.Empty) Then
                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_04.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_04.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 4) & Environment.NewLine
                        D_RTN = True
                    End If
                End If
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_05.Text, "").ToString.Equals(String.Empty) Then
                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_05.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_05.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 5) & Environment.NewLine
                        D_RTN = True
                    End If
                End If
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD_06.Text, "").ToString.Equals(String.Empty) Then

                    If Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_06.Value, 0) > Utl_COM.FNC_CNV_NUL(DSP_MOVE_STOCK_SU_06.Value, 0) Then
                        MSG_STR += String.Format("{0}行目", 6) & Environment.NewLine
                        D_RTN = True
                    End If

                End If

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

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim I As Integer = 0
        Dim D_DTL(13) As String 'SHT_CS_F10201格納
        '     Dim D_MRS_CMB As GrapeCity.Win.ElTabelle.Editors.SuperiorComboEditor
        'Dim D_CNT As Integer
        '
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim D_CNT_明細行 As Integer = 1
        Dim D_前番号 As String = ""
        Dim D_NOHIN_HAKO As String = ""
        '
        Try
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
            'Select Case CMB_TORI_KBN.Value
            '    Case 21, 22, 31, 32, 53, 54, 76, 81, 91, 92
            '        D_NOHIN_HAKO = "2"
            '    Case Else
            '        'D_NOHIN_HAKO = DSP_入庫場所CD.Text
            'End Select
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_01.Text, "").ToString.Equals("") Then
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_01.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_01.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_01.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_01.Text, "").ToString & "|"
                '
            End If
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_02.Text, "").ToString.Equals("") Then

                D_CNT_明細行 = D_CNT_明細行 + 1
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_02.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_02.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_02.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_02.Text, "").ToString & "|"
                '
            End If
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_03.Text, "").ToString.Equals("") Then

                D_CNT_明細行 = D_CNT_明細行 + 1
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_03.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_03.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_03.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_03.Text, "").ToString & "|"
                '
            End If
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_04.Text, "").ToString.Equals("") Then

                D_CNT_明細行 = D_CNT_明細行 + 1
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_04.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_04.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_04.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_04.Text, "").ToString & "|"
                '
            End If
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_05.Text, "").ToString.Equals("") Then

                D_CNT_明細行 = D_CNT_明細行 + 1
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_05.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_05.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_05.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_05.Text, "").ToString & "|"
                '
            End If
            If Not Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_06.Text, "").ToString.Equals("") Then

                D_CNT_明細行 = D_CNT_明細行 + 1
                D_DTL(0) &= D_CNT_明細行 & "|"
                D_DTL(1) &= Utl_COM.FNC_CNV_NUL(TXT_HINCD_06.Text, "").ToString & "|"
                D_DTL(2) &= Utl_COM.FNC_CNV_NUL(TXT_SIZE_06.Text, "").ToString & "|"
                D_DTL(3) &= Utl_COM.FNC_CNV_NUL(TXT_COLOR_06.Text, "").ToString & "|"
                D_DTL(4) &= Utl_COM.FNC_CNV_NUL(TXT_MOVE_SU_06.Text, "").ToString & "|"
                '
            End If

            '更新
            D_SQL = "SPC_CC_SK001_I03_U301 " & "'" & D_MOD & "'," & _
             Utl_COM.FNC_UPD_USR & "," & _
               "'" & D_PRG_ID & "'," & _
               Utl_RDB.FNC_SQL_VAL(TXT_MOVE_NO) & "," & _
               Utl_RDB.FNC_SQL_VAL(TXT_MOVE_DAY) & "," & _
               Utl_RDB.FNC_SQL_VAL(TXT_MOTO_SOKO) & "," & _
                Utl_RDB.FNC_SQL_VAL(TXT_SAKI_SOKO) & "," & _
              Utl_RDB.FNC_SQL_VAL(TXT_BIKO) & ","

            D_SQL &= Utl_RDB.FNC_SQL_VAL(D_DTL(0)) & "," & _
               Utl_RDB.FNC_SQL_VAL(D_DTL(1)) & "," & _
               Utl_RDB.FNC_SQL_VAL(D_DTL(2)) & "," & _
               Utl_RDB.FNC_SQL_VAL(D_DTL(3)) & "," & _
               Utl_RDB.FNC_SQL_VAL(D_DTL(4))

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
                        Case "1", "2", "3"
                            Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_NO, LBL_IDOSIJI_NO, D_TBL.Rows(I).Item("message"))
                            TXT_MOVE_NO.Focus()

                        Case 1001
                            Call Utl_Err.FNC_ERR_ADD(TXT_MOTO_SOKO, LBL_MOTO_SOKO, D_TBL.Rows(I).Item("message"))
                            TXT_MOTO_SOKO.BackColor = C_ERR_CLR

                        Case 1002
                            Call Utl_Err.FNC_ERR_ADD(TXT_SAKI_SOKO, LBL_SAKI_SOKO, D_TBL.Rows(I).Item("message"))
                            TXT_SAKI_SOKO.BackColor = C_ERR_CLR

                        Case 2004
                            Select Case Utl_COM.FNC_GET_INT(D_TBL.Rows(I).Item("GYONO"))
                                Case 0
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_01, Nothing, D_TBL.Rows(I).Item("message"))
                                Case 1
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_02, Nothing, D_TBL.Rows(I).Item("message"))
                                Case 2
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_03, Nothing, D_TBL.Rows(I).Item("message"))
                                Case 3
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_04, Nothing, D_TBL.Rows(I).Item("message"))
                                Case 4
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_05, Nothing, D_TBL.Rows(I).Item("message"))
                                Case 5
                                    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_SU_06, Nothing, D_TBL.Rows(I).Item("message"))
                            End Select


                        Case Else
                            Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_DAY, Nothing, D_TBL.Rows(I).Item("message"))

                    End Select
                Next I
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            Else
                '正常終了
                If D_MOD.Equals("A") Then
                    MessageBox.Show("No：" & Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("MOVE_NO"), "") & "で" & CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                Else
                    MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                End If
                '
                '
                If D_MOD.Equals("A") Then
                    D_前番号 = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("MOVE_NO"), "")
                    Call SUB_SCR_INT()
                    Call SUB_MRS_INT()
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    TXT_MOVE_DAY.Focus() '.Focus()
                    '
                ElseIf D_MOD.Equals("U") Then
                    D_前番号 = TXT_MOVE_NO.Text
                    Call SUB_SCR_INT() '20160904
                    Call SUB_MRS_INT() '20160904
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    'SUB_KEY_REF()'20160904
                    TXT_MOVE_NO.Focus() '.Focus()
                    '
                ElseIf D_MOD.Equals("D") Then
                    'Call SUB_SCR_INT()
                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    Call Ctl_USR_IFO.FNC_DEL_IFO()
                    TXT_MOVE_NO.Focus() '.Focus()
                End If
                '
                TXT_PREMOVE_NO.Text = D_前番号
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
                Case "TXT_MOVE_NO"
                    Call SUB_DSP_FND()
                    GoTo EXIT_SUB

                Case "TXT_MOTO_SOKO"
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, True, Me.Name)

                    '
                Case "TXT_SAKI_SOKO"
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SAKI_SOKO, D_SQL, True, Me.Name)

                Case TXT_HINCD_01.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_01, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_01.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_01, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_01.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_01, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_HINCD_02.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_02, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_02.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_02, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_02.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_02, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_HINCD_03.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_03, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_03.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_03, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_03.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_03, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_HINCD_04.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_04, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_04.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_04, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_04.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_04, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_HINCD_05.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_05, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_05.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_05, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_05.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_05, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_HINCD_06.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HNCD_06, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_SIZE_06.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE_06, D_SQL, False, Me.Name)

                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST

                Case TXT_COLOR_06.Name
                    STT_MSG.Panels(1).Text = ""
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR_06, D_SQL, False, Me.Name)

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
        Dim D_FRM As frm_CC_SK001_F03 = Nothing
        '
        Try

            D_FRM = New frm_CC_SK001_F03(D_RCV_LST_IDX.TXT_MOVE_NO, "", True, "frm_KC_SK001_I03", Me.Text)

            Me.Hide()
            Try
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
                Case D_RCV_LST_IDX.TXT_MOVE_NO
                    TXT_MOVE_NO.Text = Utl_COM.FNC_CNV_NUL(P2("MOVE_NO"), 0)
                    D_KEY(D_RCV_LST_IDX.TXT_MOVE_NO) = ""

                    Call SUB_KEY_REF()

                    TXT_MOVE_NO.Tag = TXT_MOVE_NO.Text                  '
                    FNC_RCV_LST = True

                Case D_RCV_LST_IDX.TXT_SAKI_SOKO     '入庫場所
                    TXT_SAKI_SOKO.Text = Utl_COM.FNC_CNF_NUM(Utl_COM.FNC_CNV_NUL(P2("倉庫CD"), 0), 1, 2)
                    'TXT_入庫場所支店CD.Text = Utl_COM.FNC_CNV_NUL(P2.Rows(P3).Item("仕入先支店CD"), 0)
                    DSP_SAKI_SOKO.Text = Utl_COM.FNC_CNV_NUL(P2("倉庫名"), 0)
                    '
                    SUB_REF_001(0, TXT_SAKI_SOKO, DSP_SAKI_SOKO)
                    '
                    TXT_SAKI_SOKO.Tag = TXT_SAKI_SOKO.Text

                    FNC_RCV_LST = True
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO     '入庫場所
                    TXT_MOTO_SOKO.Text = Utl_COM.FNC_CNF_NUM(Utl_COM.FNC_CNV_NUL(P2("倉庫CD"), 0), 1, 2)
                    'TXT_入庫場所支店CD.Text = Utl_COM.FNC_CNV_NUL(P2.Rows(P3).Item("仕入先支店CD"), 0)
                    DSP_MOTO_SOKO.Text = Utl_COM.FNC_CNV_NUL(P2("倉庫名"), 0)
                    '
                    SUB_REF_001(0, TXT_MOTO_SOKO, DSP_MOTO_SOKO)

                    '
                    TXT_MOTO_SOKO.Tag = TXT_MOTO_SOKO.Text

                    FNC_RCV_LST = True
                Case D_RCV_LST_IDX.TXT_HNCD_01, D_RCV_LST_IDX.TXT_SIZE_01, D_RCV_LST_IDX.TXT_COLOR_01
                    '
                    D_SHT_CS_F102_KEY1(0) = ""
                    D_SHT_CS_F102_KEY2(0) = ""
                    D_SHT_CS_F102_KEY3(0) = ""
                    TXT_HINCD_01.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_01.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_01.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_01.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_01.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_01.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True

                Case D_RCV_LST_IDX.TXT_HNCD_02, D_RCV_LST_IDX.TXT_SIZE_02, D_RCV_LST_IDX.TXT_COLOR_02
                    '
                    D_SHT_CS_F102_KEY1(1) = ""
                    D_SHT_CS_F102_KEY2(1) = ""
                    D_SHT_CS_F102_KEY3(1) = ""
                    TXT_HINCD_02.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_02.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_02.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_02.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_02.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_02.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True
                Case D_RCV_LST_IDX.TXT_HNCD_03, D_RCV_LST_IDX.TXT_SIZE_03, D_RCV_LST_IDX.TXT_COLOR_03
                    '
                    D_SHT_CS_F102_KEY1(2) = ""
                    D_SHT_CS_F102_KEY2(2) = ""
                    D_SHT_CS_F102_KEY3(2) = ""
                    TXT_HINCD_03.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_03.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_03.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_03.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_03.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_03.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True
                Case D_RCV_LST_IDX.TXT_HNCD_04, D_RCV_LST_IDX.TXT_SIZE_04, D_RCV_LST_IDX.TXT_COLOR_04
                    '
                    D_SHT_CS_F102_KEY1(3) = ""
                    D_SHT_CS_F102_KEY2(3) = ""
                    D_SHT_CS_F102_KEY3(3) = ""
                    TXT_HINCD_04.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_04.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_04.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_04.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_04.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_04.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True

                Case D_RCV_LST_IDX.TXT_HNCD_05, D_RCV_LST_IDX.TXT_SIZE_05, D_RCV_LST_IDX.TXT_COLOR_05
                    '
                    D_SHT_CS_F102_KEY1(4) = ""
                    D_SHT_CS_F102_KEY2(4) = ""
                    D_SHT_CS_F102_KEY3(4) = ""
                    TXT_HINCD_05.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_05.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_05.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_05.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_05.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_05.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True

                Case D_RCV_LST_IDX.TXT_HNCD_06, D_RCV_LST_IDX.TXT_SIZE_06, D_RCV_LST_IDX.TXT_COLOR_06
                    '
                    D_SHT_CS_F102_KEY1(5) = ""
                    D_SHT_CS_F102_KEY2(5) = ""
                    D_SHT_CS_F102_KEY3(5) = ""
                    TXT_HINCD_06.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE_06.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR_06.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_HINCD_NAME_06.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_SIZE_NAME_06.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    DSP_COLOR_NAME_06.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")

                    FNC_RCV_LST = True

                    'Case D_RCV_LST_IDX.TXT_IDOSIJI_NO2
                    '    TXT_MOVE_NO.Text = Common.Utl_COM.FNC_GET_DEC(Utl_COM.FNC_CNV_NUL(P2("NYUKO_NO"), 0))
                    '    D_KEY(D_RCV_LST_IDX.TXT_IDOSIJI_NO) = ""

                    '    Call SUB_KEY_REF()

                    '    TXT_MOVE_NO.Tag = TXT_MOVE_NO.Text                  '
                    '    FNC_RCV_LST = True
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
    ''' 検索結果受取(Multirow)
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">DataRow</param>
    ''' <remarks></remarks>
    Public Sub SUB_RCV_LST1(ByVal P1 As Integer, ByVal P2 As DataRow)
        Try
            '
            'SHT_CS_F102.EndEdit()
            'SHT_CS_F102.Rows(P1).Item(C_SHT_CS_F102_HINCD).Value = Utl_COM.FNC_CNV_NUL(P2.Item(C_SHT_CS_F102_HINCD), "")
            'Call SUB_REF_101(P1)
            ''Call FNC_MEI_URI(P1)
            ''Call FNC_MEI_SAEKI(P1)
            'D_SHT_CS_F102_KEY1(P1) = SHT_CS_F102.Rows(P1).Item(C_SHT_CS_F102_HINCD).Value
            'D_SHT_CS_F102_KEY2(P1) = SHT_CS_F102.Rows(P1).Item(C_SHT_CS_F102_SIZE).Value
            'D_SHT_CS_F102_KEY3(P1) = SHT_CS_F102.Rows(P1).Item(C_SHT_CS_F102_COLOR).Value
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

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
            '    '
            If P1.Rows.Count > 0 Then
                With P1.Rows(P2)
                    '----------ヘッダー
                    Utl_COM.FNC_SET_DTT(TXT_MOVE_DAY, .Item("MOVE_DAY"))
                    TXT_SAKI_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SAKI_SOKO"), "0")
                    TXT_SAKI_SOKO.Tag = TXT_SAKI_SOKO.Text
                    TXT_MOTO_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("MOTO_SOKO"), "0")
                    TXT_MOTO_SOKO.Tag = TXT_SAKI_SOKO.Text
                    'Utl_COM.FNC_SET_CHR(TXT_入庫場所支店CD, .Item("入庫場所支店CD"))
                    DSP_SAKI_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SAKI_SOKO_NAME"), "")
                    DSP_MOTO_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("MOTO_SOKO_NAME"), "")
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                    'TXT_IDOSIJI_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("IDO_SIJI_NO"), "")
                    Ctl_USR_IFO.FNC_SET_IFO(P1)

                    'If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                    '   Ctl_USR_IFO. .FNC_DSP_DEL(2, STT_MSG)
                    'Else
                    '    Me.Ctl_UPD_IFO2.FNC_DSP_DEL(1, STT_MSG)
                    'End If
                End With
                '
                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                If CInt(Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("DEL_FLG"), 0)) > 0 Then
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    MessageBox.Show("移動番号:" & TXT_MOVE_NO.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                Else
                    If D_MOD.Equals("M") Then
                        FNC_KEY.KeySets(0).Item(1).Enabled = True
                    End If
                    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                End If

            Else
                D_KEY(D_RCV_LST_IDX.TXT_MOVE_NO) = TXT_MOVE_NO.Text()
                '
                If Not D_MOD.Equals("A") Then
                    'MessageBox.Show("移動番号:" & TXT_IDOSIJI_NO.Text & "は" & DSP_出荷倉庫名.Text & "に存在しません。", "確認", MessageBoxButtons.OK)
                    TXT_MOVE_NO.Focus()
                End If
                Call SUB_SCR_INT()
                TXT_MOVE_NO.Text = D_KEY(D_RCV_LST_IDX.TXT_MOVE_NO)
            End If
            '
            D_KEY(D_RCV_LST_IDX.TXT_MOVE_NO) = TXT_MOVE_NO.Text()
            'D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text()
            'D_KEY(D_RCV_LST_IDX.CMB_TORI_KBN) = CMB_TORI_KBN.Text()
            'D_KEY(D_RCV_LST_IDX.TXT_伝票番号) = TXT_伝票番号.Text()
            'TXT_受注SEQ.SelectAll()
            '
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
            If P1.Rows.Count = 0 Then Exit Sub

            SUB_MRS_INT()

            With P1.Rows(0)
                TXT_HINCD_01.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_01.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_01.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_01.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_01.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_01.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_01.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_01.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_01.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)

            End With

            If P1.Rows.Count = 1 Then Exit Sub

            With P1.Rows(1)
                TXT_HINCD_02.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_02.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_02.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_02.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_02.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_02.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_02.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_02.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_02.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)
            End With

            If P1.Rows.Count = 2 Then Exit Sub

            With P1.Rows(2)
                TXT_HINCD_03.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_03.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_03.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_03.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_03.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_03.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_03.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_03.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_03.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)
            End With

            If P1.Rows.Count = 3 Then Exit Sub

            With P1.Rows(3)
                TXT_HINCD_04.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_04.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_04.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_04.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_04.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_04.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_04.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_04.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_04.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)
            End With
            If P1.Rows.Count = 4 Then Exit Sub
            With P1.Rows(4)

                TXT_HINCD_05.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_05.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_05.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_05.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_05.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_05.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_05.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_05.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_05.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)

            End With
            If P1.Rows.Count = 5 Then Exit Sub

            With P1.Rows(5)
                TXT_HINCD_06.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                TXT_SIZE_06.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                TXT_COLOR_06.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                TXT_MOVE_SU_06.Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                DSP_HINCD_NAME_06.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                DSP_SIZE_NAME_06.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                DSP_COLOR_NAME_06.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                DSP_MOVE_STOCK_SU_06.Value = Utl_COM.FNC_CNV_NUL(.Item("MOTO_STOCK_SU"), 0)
                DSP_SAKI_STOCK_SU_06.Value = Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK_SU"), 0)
            End With

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            If Not TXT_MOVE_NO.Text().Equals("") Then
                If Not TXT_MOVE_NO.Text().Equals(D_KEY(D_RCV_LST_IDX.TXT_IDOSIJI_NO)) Then


                    D_SQL = "SPC_CC_SK001_I03_I301 " & _
                     Utl_RDB.FNC_SQL_VAL(TXT_MOVE_NO)
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    If D_TBL.Rows.Count > 0 Then
                        '取得データ設定処理
                        Call SUB_SET_DAT_HED(D_TBL)
                        '
                        '明細取得
                        D_TBL.Clear()
                        D_SQL = "SPC_CC_SK001_I03_I302 " & _
                          Utl_RDB.FNC_SQL_VAL(TXT_MOVE_NO)
                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

                        '取得データ設定処理
                        Call SUB_SET_DAT_DTL(D_TBL)
                        '
                        '2012/11/20 在庫計算追加
                        Call SUB_CAL_ZAI()
                        '
                        SUB_MRS_CAL()
                        '
                    Else
                        MsgBox("その入庫NOは登録されていません！", vbExclamation, "確　認")
                        D_KEY(D_RCV_LST_IDX.TXT_IDOSIJI_NO) = ""
                        TXT_MOVE_NO.Focus()
                        TXT_MOVE_NO.SelectAll()
                    End If
                    D_KEY(0) = TXT_MOVE_NO.Text
                Else
                    D_KEY(D_RCV_LST_IDX.TXT_IDOSIJI_NO) = TXT_MOVE_NO.Text
                End If
            Else
                D_KEY(D_RCV_LST_IDX.TXT_IDOSIJI_NO) = TXT_MOVE_NO.Text
                '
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
    ''' 入庫場所検索
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_001(ByVal P1 As Integer, p2 As System.Windows.Forms.Control, p3 As System.Windows.Forms.Control)
        Dim D_STS As Integer = 0

        Try
            If P1 = 0 OrElse P1 = 2 Then
                If Not Utl_COM.FNC_CNV_NUL(p2.Tag, "").ToString.Equals(p2.Text) Then 'OrElse Not TXT_入庫場所支店CD.Tag.Equals(TXT_入庫場所支店CD.Text) Then

                    If Not (p2.Text.Equals("")) Then 'AndAlso TXT_入庫場所支店CD.Text.Equals("")) Then
                        D_SQL = "SPC_CC_M010_I403 " & _
                          Utl_RDB.FNC_SQL_VAL(p2)
                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                        '
                        If D_TBL.Rows.Count > 0 Then
                            If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_KBN"), "") = "1" Then
                                p3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                                '
                                p2.Tag = p2.Text
                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            Else
                                p3.Text = ""
                                p2.Tag = p2.Text
                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                                '
                                MsgBox("倉庫コードは指定可能ではありません！", vbExclamation, "確　認")
                                '
                                If P1 = 2 Then
                                    'TXT_入庫場所支店CD.Focus()
                                    'TXT_入庫場所支店CD.SelectAll()
                                Else
                                    p2.Focus()
                                    CType(p2, GrapeCity.Win.Editors.GcTextBox).SelectAll()
                                End If
                            End If
                        Else
                            p3.Text = ""
                            p3.Tag = p3.Text
                            'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            '
                            MsgBox("倉庫コードは存在しません！", vbExclamation, "確　認")
                            If P1 = 2 Then
                                'TXT_入庫場所支店CD.Focus()
                                'TXT_入庫場所支店CD.SelectAll()
                            Else
                                p2.Focus()
                                CType(p2, GrapeCity.Win.Editors.GcTextBox).SelectAll()
                            End If
                        End If
                    Else
                        p3.Text = ""
                        p2.Tag = p2.Text

                    End If
                    '2012/11/20追加
                    Call SUB_CAL_ZAI()
                End If
                '
                p2.Tag = p2.Text
                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text

            ElseIf P1 = 1 Then
                If Not Utl_COM.FNC_CNV_NUL(p2.Tag, "").ToString = p2.Text Then
                    p3.Text = ""
                    '
                    If p2.Text.Length > 0 Then
                        D_SQL = "SPC_CC_M010_I403 " & _
                        Utl_RDB.FNC_SQL_VAL(p2)
                        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

                        'D_STS = Utl_COM.FNC_EXI_COD("KC_M005", TXT_STOCK_BACD)
                        If D_TBL.Rows.Count <= 0 Then
                            '
                            MsgBox("その入庫場所は存在しません！", vbExclamation, "確　認")
                            '
                            '2012/11/20 在庫数初期化
                            Call SUB_INT_ZAI()

                            p2.Focus()
                            CType(p2, GrapeCity.Win.Editors.GcTextBox).SelectAll()
                            '
                            'ElseIf D_STS = 1 Then
                            '    'TXT_入庫場所支店CD.Tag = ""
                            '    Call FNC_REF_001(0)
                        Else
                            '2012/11/20追加
                            Call SUB_INT_ZAI()
                        End If
                        '
                        p2.Tag = p2.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                    Else
                        'TXT_入庫場所支店CD.Text = ""
                        '
                        '2012/11/20 在庫数初期化
                        Call SUB_INT_ZAI()
                        '
                        p2.Tag = p2.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                        '
                        p2.Focus()
                        CType(p2, GrapeCity.Win.Editors.GcTextBox).SelectAll()
                    End If
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub
    ' ''' <summary>
    ' ''' 項目参照（得意先）
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private SUB FNC_REF_001()
    '    Try
    '        '
    '        If Not TXT_得意先CD.Text.Equals(D_KEY(D_RCV_LST_IDX.TXT_得意先CD)) Then
    '            If Not TXT_得意先CD.Text.Equals("") Then
    '                D_SQL = "SPC_M002_INQ1 " & _
    '                         Utl_COM.FNC_UPD_USR & "," & _
    '                         Utl_RDB.FNC_SQL_VAL(TXT_得意先CD)
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                If D_TBL.Rows.Count > 0 Then
    '                    With D_TBL.Rows(0)
    '                        DSP_得意先名.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
    '                        DSP_締日.Text = Utl_COM.FNC_CNV_NUL(.Item("SHIME_DAY"), "")
    '                    End With
    '                    '得意先を変更した場合は、すべて変更する。
    '                    Call SUB_REF_101(True)
    '                    Call SUB_SUM_SU()
    '                    Call FNC_SUM_SAEKI()
    '                    D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text
    '                Else
    '                    MsgBox("その得意先は存在しません！", vbExclamation, "確　認")
    '                    DSP_得意先名.Text = ""
    '                    DSP_締日.Text = ""
    '                    D_KEY(D_RCV_LST_IDX.TXT_得意先CD) = TXT_得意先CD.Text
    '                    TXT_得意先CD.Focus()
    '                    TXT_得意先CD.SelectAll()
    '                End If
    '            End If
    '        End If
    '        '
    '    Catch ex As Exception
    '        Call Utl_COM.FNC_ERR_RTN(ex)
    '    Finally
    '        If Not D_TBL Is Nothing Then
    '            D_TBL.Clear()
    '        End If
    '    End Try
    'End SUB

    '    ''' <summary>
    '    ''' KC_S101 コントロールマスタ 参照
    '    ''' </summary>
    '    ''' <param name="P_ControlCode">コントロールコード</param>
    '    ''' <param name="P_SetControl">設定コントロール</param>
    '    ''' <remarks></remarks>
    '    Private SUB FNC_REF_PC_S101(ByVal P_ControlCode As String, ByVal P_SetControl As Control)
    '        Dim D_JYUDAY As String = ""
    '        Dim D_Values() As String
    '        '
    '        Try
    '            D_SQL = "EXECUTE SPC_KC_S101_I401 " & _
    '                    Utl_COM.FNC_UPD_USR & ",'" & P_ControlCode & "'"

    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            '
    '            If D_TBL.Rows.Count.CompareTo(0) > 0 Then
    '                ReDim D_Values(0)
    '                D_Values(0) = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CNT_VALUE"), "")
    '                '
    '                Select Case True
    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcDate
    '                        Utl_COM.FNC_SET_DTT(P_SetControl, Date.Parse(D_Values(0)))
    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcDateTime
    '                        Utl_COM.FNC_SET_DTT(P_SetControl, Date.Parse(D_Values(0)))
    '                    Case TypeOf P_SetControl Is GrapeCity.Win.Editors.GcNumber
    '                        P_SetControl.Text = Utl_COM.FNC_CNV_NUL(D_Values(0), 0)
    '                    Case Else
    '                        '上記以外
    '                        P_SetControl.Text = Utl_COM.FNC_CNV_NUL(D_Values(0), String.Empty)
    '                End Select
    '                '
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit SUB
    '    End SUB

    'Private Sub SUB_REF_101(ByVal P1 As Boolean)
    '    Dim I As Integer = 0
    '    Dim D_DTL() As String = {"", ""}
    '    Dim D_IDX As Integer = 0
    '    '
    '    Try
    '        With SHT_CS_F102
    '            If .RowCount > 0 Then
    '                For I = 0 To .RowCount - 1 Step 1
    '                    If Not .Rows(I).Item("TXT_商品CD").Value.Equals("") Then
    '                        D_DTL(0) &= I + 1 & "|"
    '                        D_DTL(1) &= .Rows(I).Item("TXT_商品CD").Value & "|"
    '                    End If
    '                Next
    '            End If
    '            If D_DTL(0).Length > 0 AndAlso D_DTL(1).Length > 0 Then
    '                'D_SQL = "SPC_M105_INQ " & _
    '                '      Utl_COM.FNC_UPD_USR & "," & _
    '                '      Utl_RDB.FNC_SQL_VAL(TXT_得意先CD) & "," & _
    '                '      Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(D_DTL(0), "")) & "," & _
    '                '      Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(D_DTL(1), "")) & "," & _
    '                '      Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD) & "," & _
    '                '      Utl_RDB.FNC_SQL_VAL(TXT_IDOSIJI_NO)
    '                '
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                SHT_CS_F102.EndEdit()
    '                '
    '                If D_TBL.Rows.Count > 0 Then
    '                    For I = 0 To D_TBL.Rows.Count - 1 Step 1
    '                        D_IDX = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(I).Item("SEKISOU_GYONO"), "") - 1
    '                        .Item(D_IDX, "TXT_区分").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("KBN"), Nothing)
    '                        '.Item(D_IDX, "TXT_商品CD").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HNCD"), "")
    '                        D_SHT_CS_F102_KEY(0) = .Item(D_IDX, "TXT_商品CD").Value
    '                        '
    '                        .Item(D_IDX, "DSP_商品名").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), Nothing)
    '                        .Item(D_IDX, "DSP_連量").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("RENRYO"), 0)
    '                        .Item(D_IDX, "DSP_規格").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE"), Nothing)
    '                        .Item(D_IDX, "CMB_数量単位").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SURYO_TANI"), Nothing)
    '                        .Item(D_IDX, "CMB_単価単位").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("TANKA_TANI"), Nothing)
    '                        .Item(D_IDX, "TXT_売上単価").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("JYUCHU_UNIT_PRICE"), 0)
    '                        .Item(D_IDX, "TXT_仕入単価").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ORIGINAL_UNIT_PRICE"), 0)
    '                        '
    '                        If D_TBL.Rows(0).Item("STOCK_KBN") = 2 Then
    '                            .Item(D_IDX, "DSP_現在庫数量").Value = Nothing
    '                        Else
    '                            .Item(D_IDX, "DSP_現在庫数量").Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK_SU"), 0)
    '                        End If
    '                        Call SUB_HN_CTL(D_IDX, D_TBL.Rows(0).Item("STOCK_KBN"))
    '                    Next
    '                End If
    '            End If
    '        End With
    '        '
    '    Catch ex As Exception
    '        Call Utl_COM.FNC_ERR_RTN(ex)
    '    Finally
    '        If Not D_TBL Is Nothing Then
    '            D_TBL.Clear()
    '        End If
    '    End Try
    '    '
    'End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：商品コード)
    ''' </summary>
    ''' <remarks></remarks>
    Private Function SUB_REF_101(ByVal P1 As Integer, p_k1 As GrapeCity.Win.Editors.GcTextBox, p_k2 As GrapeCity.Win.Editors.GcTextBox, p_k3 As GrapeCity.Win.Editors.GcTextBox, _
                                                            p_l1 As System.Windows.Forms.Control, p_l2 As System.Windows.Forms.Control, p_l3 As System.Windows.Forms.Control, _
                                                            p_suryo As GrapeCity.Win.Editors.GcNumber, p_stock_su1 As GrapeCity.Win.Editors.GcNumber, p_stock_su2 As GrapeCity.Win.Editors.GcNumber) As Boolean
        Dim D_RTN As Boolean = True '2012/12/19
        Try
            SUB_RMV_EVT()
            If Not (Utl_COM.FNC_CNV_NUL(p_k1.Text, "").Equals("")) _
             Or Not (Utl_COM.FNC_CNV_NUL(p_k2.Text, "").Equals("")) _
             Or Not (Utl_COM.FNC_CNV_NUL(p_k3.Text, "").Equals("")) Then

                If Not Utl_COM.FNC_CNV_NUL(p_k1.Text, "").Equals(D_SHT_CS_F102_KEY1(P1)) _
                Or Not Utl_COM.FNC_CNV_NUL(p_k2.Text, "").Equals(D_SHT_CS_F102_KEY2(P1)) _
                Or Not Utl_COM.FNC_CNV_NUL(p_k3.Text, "").Equals(D_SHT_CS_F102_KEY3(P1)) Then
                    D_SHT_CS_F102_KEY1(P1) = p_k1.Text
                    D_SHT_CS_F102_KEY2(P1) = p_k2.Text
                    D_SHT_CS_F102_KEY3(P1) = p_k3.Text

                    '2012/11/05　変更：在庫数追加のためパラメータ追加　--------------------
                    'D_SQL = "PC_M101_I301 " & _
                    '         "'" & Utl_COM.FNC_CNV_NUL(.Item("CEL_品目CD").Text, "") & "'"
                    ' 
                    D_SQL = "SPC_CC_M101_I302 " & _
                      "'" & Utl_COM.FNC_CNV_NUL(p_k1.Text, "") & "'," & _
                      "'" & Utl_COM.FNC_CNV_NUL(p_k2.Text, "") & "'," & _
                      "'" & Utl_COM.FNC_CNV_NUL(p_k3.Text, "") & "'," & _
                      "NULL," & _
                      "'" & Utl_COM.FNC_CNV_NUL(TXT_MOTO_SOKO.Text, "") & "'," & _
                      "'" & Utl_COM.FNC_CNV_NUL(TXT_SAKI_SOKO.Text, "") & "'," & _
                      "'" & IIf(D_MOD = "A", "0", Utl_COM.FNC_CNV_NUL(TXT_MOVE_NO.Text, "0")) & "'"
                    '----------------------------------------------------------------------
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    If D_TBL.Rows.Count > 0 Then
                        '2012/12/05
                        '在庫管理区分が2.在庫管理しない場合、入力不可
                        If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK_KBN"), "").Equals("2") Then
                            MsgBox("その品目CDは在庫管理対象外です！", vbExclamation, "確　認")
                            '

                            '.Cells(C_SHT_CS_F102_BIKO).Value = ""

                            p_suryo.Value = 0
                            p_stock_su1.Value = 0
                            p_stock_su2.Value = 0
                            p_k1.Focus()

                            '2012/12/19 コメントアウト
                            'フォーカス位置設定
                            'SHT_CS_F10201.ActivePosition = New GrapeCity.Win.ElTabelle.MPosition(P1, 1, 0)

                            'ElseIf Not Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("品目区分"), "").Equals("0") Then
                            '    '品目区分が0製品以外の場合　入力不可
                            '    MsgBox("品目CDに入力できるのは製品のみです！", vbExclamation, "確　認")
                            '    '
                            '    .Item("CEL_品名").Text = ""
                            '    .Item("CEL_対象商品").Text = ""
                            '    .Item("CEL_単位").Text = ""
                            '    .Item("CEL_ロット管理区分").Text = ""
                            '    .Item("CEL_在庫数").Text = ""

                            '    'フォーカス位置設定
                            '    SHT_CS_F10201.ActivePosition = New GrapeCity.Win.ElTabelle.MPosition(P1, 1, 0)
                            D_RTN = False '2012/12/19追加
                        ElseIf Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SET_KBN"), "").Equals("1") Then
                            MsgBox("その品目CDはセット商品です！", vbExclamation, "確　認")
                            p_k1.Focus()
                        Else
                            p_k2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE"), Nothing)
                            p_k3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR"), Nothing)

                            p_l1.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HINCDNM"), Nothing)
                            p_l2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), Nothing)
                            p_l3.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), Nothing)

                            p_stock_su1.Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_STOCK_SU"), Nothing)
                            p_stock_su2.Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SAKI_STOCK_SU"), Nothing)
                            '.Cells(C_SHT_CS_F102_BIKO).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("BIKO"), Nothing)


                        End If
                    Else
                        If Not (Utl_COM.FNC_CNV_NUL(p_k1.Text, "").Equals("")) _
                         And Not (Utl_COM.FNC_CNV_NUL(p_k2.Text, "").Equals("")) _
                         And Not (Utl_COM.FNC_CNV_NUL(p_k3.Text, "").Equals("")) Then
                            MsgBox("その品目CDは登録されていません！", vbExclamation, "確　認")
                            '
                            p_k1.Focus()
                        End If
                        p_l1.Text = ""
                        p_l2.Text = ""
                        p_l3.Text = ""
                        p_suryo.Value = 0
                        p_stock_su1.Value = 0
                        p_stock_su2.Value = 0
                        'p_k1.Focus()

                        D_RTN = False '2012/12/19追加


                    End If
                End If

            End If

            '2012/11/20追加
            '2012/12/19 コメントアウト
            ''背景色初期化
            'SHT_CS_F10201.Item(P1, "CEL_品目CD").BackColor = Cns_COM.C_TXT_LST_CLR
            '
        Catch ex As Exception
            D_RTN = False '2012/12/19追加
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
            SUB_ADD_EVT()
        End Try
EXIT_FUNCTION:
        Return D_RTN  '2012/12/19追加
        Exit Function
    End Function


#End Region

#Region "制御"
    ''' <summary>
    ''' 明細制御
    ''' </summary>
    ''' <param name="P1">行</param>
    ''' <param name="P2">在庫区分</param>
    ''' <remarks></remarks>
    Private Sub SUB_HN_CTL(ByVal P1 As Integer, ByVal P2 As String)
        Dim INP_CTL = False
        '
        Try
            If P2 = "2" Then
                INP_CTL = True
            Else
                INP_CTL = False
            End If

            Select Case P1
                Case 0
                    TXT_HINCD_01.Enabled = INP_CTL
                    TXT_SIZE_01.Enabled = INP_CTL
                    TXT_COLOR_01.Enabled = INP_CTL
                    TXT_MOVE_SU_01.Enabled = INP_CTL
                Case 2
                    TXT_HINCD_02.Enabled = INP_CTL
                    TXT_SIZE_02.Enabled = INP_CTL
                    TXT_COLOR_02.Enabled = INP_CTL
                    TXT_MOVE_SU_02.Enabled = INP_CTL

                Case 3
                    TXT_HINCD_03.Enabled = INP_CTL
                    TXT_SIZE_03.Enabled = INP_CTL
                    TXT_COLOR_03.Enabled = INP_CTL
                    TXT_MOVE_SU_03.Enabled = INP_CTL

                Case 4
                    TXT_HINCD_04.Enabled = INP_CTL
                    TXT_SIZE_04.Enabled = INP_CTL
                    TXT_COLOR_04.Enabled = INP_CTL
                    TXT_MOVE_SU_04.Enabled = INP_CTL

                Case 5
                    TXT_HINCD_05.Enabled = INP_CTL
                    TXT_SIZE_05.Enabled = INP_CTL
                    TXT_COLOR_05.Enabled = INP_CTL
                    TXT_MOVE_SU_05.Enabled = INP_CTL

                Case 6
                    TXT_HINCD_06.Enabled = INP_CTL
                    TXT_SIZE_06.Enabled = INP_CTL
                    TXT_COLOR_06.Enabled = INP_CTL
                    TXT_MOVE_SU_06.Enabled = INP_CTL

            End Select

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
    End Sub

    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_BTN_CTL()
        Try
            '対象コントロール(SUB_DSP_LST参照)
            Select Case ActiveControl.Name
                Case Me.TXT_MOVE_NO.Name
                    If D_MOD = "A" Then
                        FNC_KEY.KeySets(0).Item(3).Enabled = False
                    Else
                        FNC_KEY.KeySets(0).Item(3).Enabled = True
                    End If
                Case TXT_MOTO_SOKO.Name, TXT_SAKI_SOKO.Name, _
                    TXT_HINCD_01.Name, TXT_SIZE_01.Name, TXT_COLOR_01.Name, _
                    TXT_HINCD_02.Name, TXT_SIZE_02.Name, TXT_COLOR_02.Name, _
                    TXT_HINCD_03.Name, TXT_SIZE_03.Name, TXT_COLOR_03.Name, _
                    TXT_HINCD_04.Name, TXT_SIZE_04.Name, TXT_COLOR_04.Name, _
                    TXT_HINCD_05.Name, TXT_SIZE_05.Name, TXT_COLOR_05.Name, _
                    TXT_HINCD_06.Name, TXT_SIZE_06.Name, TXT_COLOR_06.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True

                    '
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
    End Sub

#End Region


#Region "Calc"


    ''' <summary>
    ''' 数量合計計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SUM_SU()
        '
        Try
            '
            TXT_MOVE_SU_KEI.Value = Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_01.Value)
            TXT_MOVE_SU_KEI.Value += Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_02.Value)
            TXT_MOVE_SU_KEI.Value += Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_03.Value)
            TXT_MOVE_SU_KEI.Value += Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_04.Value)
            TXT_MOVE_SU_KEI.Value += Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_05.Value)
            TXT_MOVE_SU_KEI.Value += Utl_COM.FNC_GET_DEC(TXT_MOVE_SU_06.Value)

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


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
    Private Sub SUB_DSP_CLR_SHT_CS_F102(ByRef P1 As Object)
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

    Shared C_SHT_CS_F102_HED_BGD_CLR As Color = Color.CornflowerBlue
    Shared C_SHT_CS_F102_HED_FOR_CLR As Color = Color.RoyalBlue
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
                P1.Rows(P3).Cells(P2).Style.BackColor = C_SHT_CS_F102_HED_BGD_CLR
                P1.Rows(P3).Cells(P2).Style.ForeColor = C_SHT_CS_F102_HED_FOR_CLR
            Else
                P1.Rows(P3).Cells(P2).Style.DisabledBackColor = C_SHT_CS_F102_HED_BGD_CLR
                P1.Rows(P3).Cells(P2).Style.DisabledForeColor = C_SHT_CS_F102_HED_FOR_CLR
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Exit Sub
    End Sub

#End Region


#Region "インターフェース"

    Public Property ADD_FLG As Boolean Implements Common.intKenKbn.ADD_FLG

    Public Property DEL_FLG As Boolean Implements Common.intKenKbn.DEL_FLG

    Public Property INQ_FLG As Boolean Implements Common.intKenKbn.INQ_FLG

    Public Property USE_FLG As Boolean Implements Common.intKenKbn.USE_FLG

    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID

    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
#End Region
End Class