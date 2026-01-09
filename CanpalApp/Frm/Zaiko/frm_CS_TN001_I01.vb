'****************************************************************************************************
'*
'* Summary         : 在庫報告入力
'*
'* Create Date     : 2016/07/28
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
''' 在庫報告入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_TN001_I01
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
        TXT_INVENTORY_NO
        '
        TXT_HIN_KBN
        '
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        '
        TXT_HINCD_CHILD
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_TN001_I01"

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
    Private D_PRG_VER As String = "Ver.2016.07.28"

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

    ''' <summary>
    ''' 初期明細行数設定
    ''' </summary>
    ''' <remarks></remarks>
    Const C_INT_MAX_ROW As Integer = 1            '初期明細行数設定


#Region "セルアイテム名"

    Const C_CEL_DSP_NO As String = "DSP_NO"

    'Const C_CEL_CHB_URIAGE As String = "CHB_URIAGE"
    'Const C_CEL_TXT_URIAGE_DAY As String = "TXT_URIAGE_DAY"
    'Const C_CEL_DSP_STATUS_KBN As String = "DSP_STATUS_KBN"
    'Const C_CEL_DSP_JYUCYU_NO As String = "DSP_JYUCYU_NO"
    'Const C_CEL_DSP_ROOT_NO As String = "DSP_ROOT_NO"
    'Const C_CEL_DSP_JYUCYU_DAY As String = "DSP_JYUCYU_DAY"
    'Const C_CEL_DSP_SYUKA_SOKO As String = "DSP_SYUKA_SOKO"
    'Const C_CEL_DSP_SYUKA_SOKO_NAME As String = "DSP_SYUKA_SOKO_NAME"
    'Const C_CEL_DSP_SYUKA_DAY As String = "DSP_SYUKA_DAY"
    'Const C_CEL_DSP_NONYU_CD As String = "DSP_NONYU_CD"
    'Const C_CEL_DSP_NONYU_CD_2 As String = "DSP_NONYU_CD_2"
    'Const C_CEL_DSP_NONYU_NAME As String = "DSP_NONYU_NAME"
    'Const C_CEL_DSP_TOKUI_CD As String = "DSP_TOKUI_CD"
    'Const C_CEL_DSP_TOKUI_CD_2 As String = "DSP_TOKUI_CD_2"
    'Const C_CEL_DSP_TOKUI_NAME As String = "DSP_TOKUI_NAME"
    'Const C_CEL_DSP_JYUCYU_KIN As String = "DSP_JYUCYU_KIN"
    'Const C_CEL_DSP_TAN_NAME As String = "DSP_TAN_NAME"

    'Const C_CEL_DSP_PRE_URIAGE As String = "DSP_PRE_URIAGE"
    'Const C_CEL_DSP_PRE_URIAGE_DAY As String = "DSP_PRE_URIAGE_DAY"
    'Const C_CEL_DSP_TORI_KBN As String = "DSP_TORI_KBN"

    Private Const C_CEL_HINCD As String = "TXT_HINCD"
    Private Const C_CEL_SIZE As String = "TXT_SIZE"
    Private Const C_CEL_COLOR As String = "TXT_COLOR"

    Private Const C_CEL_HIN_NAME As String = "DSP_HIN_NAME"
    Private Const C_CEL_SIZE_NAME As String = "DSP_SIZE_NAME"
    Private Const C_CEL_COLOR_NAME As String = "DSP_COLOR_NAME"

    Private Const C_CEL_ZENKAI_STOCK_SU As String = "DSP_ZENKAI_STOCK_SU"
    Private Const C_CEL_NYUKO_SU As String = "DSP_NYUKO_SU"
    Private Const C_CEL_SYUKO_SU As String = "DSP_SYUKO_SU"
    Private Const C_CEL_CYOSEI_SU As String = "DSP_CYOSEI_SU"
    Private Const C_CEL_STOCK_SU As String = "DSP_STOCK_SU"
    '
    Private Const C_CEL_ERROR As String = "DSP_ERROR"
    Private Const C_CEL_SYUKA_SU As String = "DSP_SYUKA_SU"
    Private Const C_CEL_AVERAGE_UNIT_PRICE As String = "DSP_AVERAGE_UNIT_PRICE"
    Private Const C_CEL_SUM_AVERAGE_UNIT_PRICE As String = "DSP_SUM_AVERAGE_UNIT_PRICE"


    Private Const C_CEL_INVENTORY_SU As String = "TXT_INVENTORY_SU"
    Private Const C_CEL_S_INVENTORY_SU As String = "DSP_S_INVENTORY_SU"

    Private Const C_CEL_INVENTORY_KBN As String = "DSP_INVENTORY_KBN"


    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""
    'Private Const C_CEL_ As String = ""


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
                Case TXT_INVENTORY_NO.Name
                    'Call FNC_KEY_REF()
                    '
                Case TXT_HIN_KBN.Name
                    Call UTL_MST.FNC_REF_M110(Me.TXT_HIN_KBN, Me.DSP_HIN_KBN_NAME)
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    '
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
    ''' 参照ボタンのコントロール：MultiRow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)

        'Try
        '    If sender.Name = SHT_報告なし棚卸数報告.Name Then
        '        sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
        '        If SHT_報告なし棚卸数報告.CurrentCellPosition.IsEmpty Then
        '            Exit Sub
        '        End If

        '        If e.RowIndex >= D_SHT_CS_F102_KEY1.Length Then
        '            ReDim Preserve D_SHT_CS_F102_KEY1(e.RowIndex + 1)
        '            ReDim Preserve D_SHT_CS_F102_KEY2(e.RowIndex + 1)
        '            ReDim Preserve D_SHT_CS_F102_KEY3(e.RowIndex + 1)
        '            ReDim Preserve D_SHT_CS_F102_Suryo(e.RowIndex + 1)
        '        End If
        '        Select Case e.CellName
        '            Case C_SHT_CEL_HINCD
        '                D_SHT_CS_F102_KEY1(e.RowIndex) = "" & SHT_報告なし棚卸数報告.Rows(e.RowIndex).Item(e.CellName).Value
        '            Case C_SHT_CEL_SIZE
        '                D_SHT_CS_F102_KEY2(e.RowIndex) = "" & SHT_報告なし棚卸数報告.Rows(e.RowIndex).Item(e.CellName).Value
        '            Case C_SHT_CEL_COLOR
        '                D_SHT_CS_F102_KEY3(e.RowIndex) = "" & SHT_報告なし棚卸数報告.Rows(e.RowIndex).Item(e.CellName).Value
        '            Case C_SHT_CEL_SURYO
        '                D_SHT_CS_F102_Suryo(e.RowIndex) = SHT_報告なし棚卸数報告.Rows(e.RowIndex).Item(e.CellName).Value
        '                '----------------------------------------------------------------------------
        '        End Select
        '        'SUB_BTN_CTL()
        '    End If
        'Catch ex As Exception
        '    Call Utl_COM.FNC_ERR_RTN(ex)
        'End Try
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
            If sender.Name = SHT_報告なし棚卸数報告.Name Then
                Select Case e.CellName
                    Case C_CEL_HINCD, C_CEL_SIZE, C_CEL_COLOR

                        '商品コードからデータを参照する

                    Case C_CEL_INVENTORY_SU
                        Dim D_SUM_UNI As Decimal? = 0
                        '
                        With SHT_報告なし棚卸数報告.Rows(e.RowIndex)
                            If Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_INVENTORY_SU).Value, 0)) = 0 AndAlso _
                               Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_AVERAGE_UNIT_PRICE).Value, 0)) = 0 Then
                                '
                                D_SUM_UNI = .Cells(C_CEL_INVENTORY_SU).Value * .Cells(C_CEL_AVERAGE_UNIT_PRICE).Value
                                '
                            End If
                            '
                            .Cells(C_CEL_SUM_AVERAGE_UNIT_PRICE).Value = D_SUM_UNI
                            '
                        End With
                    Case Else
                        GoTo EXIT_SUB
                End Select

            ElseIf sender.Name = SHT_棚卸数変更.Name Then
                Select Case e.CellName
                    Case C_CEL_INVENTORY_SU
                        Dim D_SUM_UNI As Decimal? = 0
                        '
                        With SHT_棚卸数変更.Rows(e.RowIndex)
                            If Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_INVENTORY_SU).Value, 0)) = 0 AndAlso _
                               Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_AVERAGE_UNIT_PRICE).Value, 0)) = 0 Then
                                '
                                D_SUM_UNI = .Cells(C_CEL_INVENTORY_SU).Value * .Cells(C_CEL_AVERAGE_UNIT_PRICE).Value
                                '
                            End If
                            '
                            .Cells(C_CEL_SUM_AVERAGE_UNIT_PRICE).Value = D_SUM_UNI
                            '
                        End With
                    Case Else
                        GoTo EXIT_SUB
                End Select
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    Private Sub SHT_明細_CellContentClick(sender As Object, e As CellEventArgs)
    '        Try
    '            Select Case e.CellName
    '                'Case "LBL_SELECT"
    '                '    '
    '                '    FNC_KEY.Focus()
    '                '    Dim L_SET_VAL As Integer = 0
    '                '    If (sender.ColumnHeaders(0).Cells(e.CellName).Value = 1) Then
    '                '        L_SET_VAL = 0
    '                '    Else
    '                '        L_SET_VAL = 1
    '                '    End If
    '                '    sender.ColumnHeaders(0).Cells(e.CellName).Value = L_SET_VAL
    '                '    For D_ROW As Integer = 0 To sender.Rows.Count - 1
    '                '        sender.Rows(D_ROW).Cells(C_CEL_CHB_URIAGE).Value = L_SET_VAL
    '                '    Next
    '                '    sender.Focus()
    '                Case Else
    '                    '
    '            End Select
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    ''' <summary>
    '    ''' CellContent Click
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SHT_明細_CellContentDoubleClick(sender As Object, e As CellEventArgs)
    '        Dim D_Code As String = ""
    '        '
    '        Try
    '            Select Case e.CellName
    '                'Case "LBL_SELECT"
    '                '    FNC_KEY.Focus()
    '                '    Dim L_SET_VAL As Integer = 0
    '                '    If (sender.ColumnHeaders(0).Cells(e.CellName).Value = 1) Then
    '                '        L_SET_VAL = 0
    '                '    Else
    '                '        L_SET_VAL = 1
    '                '    End If
    '                '    SHT_明細.ColumnHeaders(0).Cells(e.CellName).Value = L_SET_VAL
    '                '    For D_ROW As Integer = 0 To SHT_明細.Rows.Count - 1
    '                '        SHT_明細.Rows(D_ROW).Cells(C_CEL_CHB_URIAGE).Value = L_SET_VAL
    '                '    Next
    '                '    SHT_明細.Focus()
    '                Case Else
    '                    Call FNC_LST_RTN()
    '            End Select

    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

#End Region

#Region "Event Code (Button)"

    ' ''' <summary>
    ' ''' 参照ボタンイベント
    ' ''' </summary>
    ' ''' <param name="sender"></param>
    ' ''' <param name="e"></param>
    ' ''' <remarks></remarks>
    'Private Sub BTN_REF_Click(sender As Object, e As EventArgs)
    '    Call FNC_KEY_REF()
    'End Sub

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
            'Key参照
            Call FNC_KEY_REF()  '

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
            If TAB_棚卸数明細.SelectedIndex = 1 Then
                With SHT_報告なし棚卸数報告
                    Call SUB_MRS_DEL_ROW(SHT_報告なし棚卸数報告)
                    .Focus()
                End With
            End If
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
            '項目クリア
            '--------------------------------------------------------
            Call Utl_COM.FNC_SCR_CLR(Me)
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
            TXT_INVENTORY_NO, _
            TXT_HIN_KBN _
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
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        ''
        RemoveHandler SHT_棚卸数変更.CellEnter, AddressOf SHT_棚卸数変更_CellEnter
        RemoveHandler SHT_棚卸数変更.CellValidating, AddressOf SHT_棚卸数変更_CellValidated

        RemoveHandler SHT_報告なし棚卸数報告.CellEnter, AddressOf SHT_報告なし棚卸数報告_CellEnter
        RemoveHandler SHT_報告なし棚卸数報告.CellValidating, AddressOf SHT_報告なし棚卸数報告_CellValidated
        ''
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
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        '
        AddHandler SHT_棚卸数変更.CellEnter, AddressOf SHT_棚卸数変更_CellEnter
        AddHandler SHT_棚卸数変更.CellValidating, AddressOf SHT_棚卸数変更_CellValidated
        AddHandler SHT_報告なし棚卸数報告.CellEnter, AddressOf SHT_報告なし棚卸数報告_CellEnter
        AddHandler SHT_報告なし棚卸数報告.CellValidating, AddressOf SHT_報告なし棚卸数報告_CellValidated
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
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            '--------------------------------------------------------
            'コンボボックス初期値設定
            '--------------------------------------------------------
            Call SUB_INT_CMB()            '
            '
            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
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
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT()
        Try
            '
            Call SUB_SHT_CLR(SHT_棚卸数変更)
            SHT_棚卸数変更.RowCount = 0
            '
            Call SUB_SHT_CLR(SHT_報告なし棚卸数報告)
            SHT_報告なし棚卸数報告.RowCount = 1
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

    ''' <summary>
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            'Me.CMB_STATUS_KBN.IsSystemLibrary = True

            ''----------------------------------------------
            ''- CMB_取引区分設定
            ''----------------------------------------------
            'With Me.CMB_TORI_KBN
            '    '区分は11,12,13のみ
            '    .SQL = "SPC_SYS_M902_LST4 601,'11|12|13|'"
            'End With
            '----------------------------------------------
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
            Me.TXT_INVENTORY_NO.Focus() : Me.TXT_INVENTORY_NO.SelectAll()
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
        Dim D_STS As Boolean = False '明細入力チェック用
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
            '------------------------------------------
            ' KEY項目チェック
            '------------------------------------------
            If Not (D_KEY(D_RCV_LST_IDX.TXT_INVENTORY_NO).Equals(TXT_INVENTORY_NO.Text)) Then
                MsgBox(CNS_COM.C_MSG_KEY_DEF, MsgBoxStyle.Exclamation, "キー値確認")
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
                '
                GoTo EXIT_FUNCTION
            End If
            ''
            '------------------------------------------
            ' 空白チェック
            '------------------------------------------
            If Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_NO.Text, "").Equals("") OrElse _
               Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_NO.Text, "0").Equals("0") Then
                Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_NO, LBL_INVENTORY_NO, "棚卸Noを入力してください！")
                D_RTN = False
            End If
            '
            '------------------------------------------
            ' 明細入力チェック
            '------------------------------------------
            For I = 0 To SHT_報告なし棚卸数報告.RowCount - 1 Step 1
                '一個でも商品CDが入力されていた場合、チェック終了
                If Len(SHT_報告なし棚卸数報告.Rows(I).Item(C_CEL_HINCD).Value) > 0 Then
                    D_STS = True
                    GoTo EXIT_CHK_DTL
                End If
            Next
            '
            For I = 0 To SHT_棚卸数変更.RowCount - 1 Step 1
                '一個でも商品CDが入力されていた場合、チェック終了
                If Len(SHT_棚卸数変更.Rows(I).Item(C_CEL_HINCD).Value) > 0 Then
                    D_STS = True
                    GoTo EXIT_CHK_DTL
                End If
            Next
            '------------------------------------------
EXIT_CHK_DTL:
            '------------------------------------------
            ' 明細入力がなかった場合は、エラー
            '------------------------------------------
            If Not D_STS Then
                Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_NO, LBL_INVENTORY_NO, "明細を入力してください！")
                SHT_報告なし棚卸数報告.Focus()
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
            If Utl_COM.FNC_CNV_NUL(TXT_INVENTORY_NO.Text, "") = "" Then
                Call Utl_Err.FNC_ERR_ADD(TXT_INVENTORY_NO, LBL_INVENTORY_NO, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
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

        '
        Try
            Me.FNC_KEY.Focus() : Me.TXT_INVENTORY_NO.Focus()

            Dim I As Integer = 0
            Dim D_DAT As DataSet = Nothing
            Dim D_TBL As DataTable = Nothing
            '
            '0：棚卸数_商品CD
            '1：棚卸数_SIZE
            '2：棚卸数_COLOR
            '3：棚卸数_棚卸数
            '4：棚卸数_棚卸データ区分
            Dim D_DTL_001() As String = {"", "", "", "", ""}
            Dim D_DTL_002() As String = {"", "", "", "", ""}

            Dim D_区分 As Integer = 0
            '
            Dim D_CNT_明細行 As Integer = 1
            Dim D_前番号 As String = ""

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
            '-----------------------------------------------------------------------------------
            '- ヘッダー
            '-----------------------------------------------------------------------------------
            D_SQL = "SPC_CS_F503_ACT1 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_MOD & "'," & _
                        "'" & D_PRG_ID & "'," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_INVENTORY_NO) & ","
            '-----------------------------------------------------------------------------------
            '- 明細：
            '-----------------------------------------------------------------------------------
            For I = 0 To SHT_棚卸数変更.RowCount - 1 Step 1
                '
                '商品CDの入力がない場合登録しない
                With SHT_棚卸数変更.Rows(I)
                    If Not Utl_COM.FNC_CNV_NUL(.Item(C_CEL_HINCD).Value, "").ToString.Replace(" ", "").Equals("") Then
                        D_DTL_001(0) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_HINCD).Value, "") & "|"
                        D_DTL_001(1) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_SIZE).Value, "") & "|"
                        D_DTL_001(2) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_COLOR).Value, "") & "|"
                        D_DTL_001(3) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_INVENTORY_SU).Value, 0) & "|"
                        D_DTL_001(4) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_INVENTORY_KBN).Value, "") & "|"

                    End If
                End With
            Next
            ''
            For I = 0 To SHT_報告なし棚卸数報告.RowCount - 1 Step 1
                '
                '商品CDの入力がない場合登録しない
                With SHT_報告なし棚卸数報告.Rows(I)
                    If Not Utl_COM.FNC_CNV_NUL(.Item(C_CEL_HINCD).Value, "").ToString.Replace(" ", "").Equals("") Then
                        D_DTL_002(0) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_HINCD).Value, "") & "|"
                        D_DTL_002(1) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_SIZE).Value, "") & "|"
                        D_DTL_002(2) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_COLOR).Value, "") & "|"
                        D_DTL_002(3) &= Utl_COM.FNC_CNV_NUL(.Item(C_CEL_INVENTORY_SU).Value, 0) & "|"
                        D_DTL_002(4) &= "2|"
                    End If
                End With
            Next
            '
            '-----------------------------------------------------------------------------------
            '
            D_SQL &= "'" & D_DTL_001(0) & "'," & vbCrLf & _
                     "'" & D_DTL_001(1) & "'," & vbCrLf & _
                     "'" & D_DTL_001(2) & "'," & vbCrLf & _
                     "'" & D_DTL_001(3) & "'," & vbCrLf & _
                     "'" & D_DTL_001(4) & "'," & vbCrLf
            '
            D_SQL &= "'" & D_DTL_002(0) & "'," & vbCrLf & _
                     "'" & D_DTL_002(1) & "'," & vbCrLf & _
                     "'" & D_DTL_002(2) & "'," & vbCrLf & _
                     "'" & D_DTL_002(3) & "'," & vbCrLf & _
                     "'" & D_DTL_002(4) & "'" & vbCrLf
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
                                TXT_INVENTORY_NO.Focus()
                                '
                                'Case "1001"
                                '    Call Utl_Err.FNC_ERR_ADD(SHT_棚卸数変更.Rows(Val(.Item("row"))).Cells(C_CEL_INVENTORY_SU), Nothing, .Item("message"))
                                '    '
                                '    SHT_棚卸数変更.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(CInt(Val(.Item("row"))), C_CEL_INVENTORY_SU)
                                '    SHT_棚卸数変更.Focus()
                                '    '
                                'Case "2001"
                                '    Call Utl_Err.FNC_ERR_ADD(SHT_報告なし棚卸数報告.Rows(Val(.Item("row"))).Cells(C_CEL_INVENTORY_SU), Nothing, .Item("message"))
                                '    '
                                '    SHT_報告なし棚卸数報告.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(CInt(Val(.Item("row"))), C_CEL_INVENTORY_SU)
                                '    SHT_報告なし棚卸数報告.Focus()
                                '    '
                                'Case "2002"
                                '    Call Utl_Err.FNC_ERR_ADD(SHT_報告なし棚卸数報告.Rows(Val(.Item("row"))).Cells(C_CEL_HINCD), Nothing, .Item("message"))
                                '    '
                                '    SHT_報告なし棚卸数報告.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(CInt(Val(.Item("row"))), C_CEL_HINCD)
                                '    SHT_報告なし棚卸数報告.Focus()


                                '    '
                            Case 201
                                Call Utl_Err.ErrorControlAdd(SHT_棚卸数変更, "棚卸数変更", D_TBL.Rows(I).Item("message"))
                                SHT_棚卸数変更.Focus()
                                '
                            Case 202, 203, 204, 205
                                Call Utl_Err.ErrorControlAdd(SHT_棚卸数変更, "棚卸数変更", D_TBL.Rows(I).Item("message"))
                                SHT_棚卸数変更.Focus()
                            Case 301, 302, 303, 304
                                Call Utl_Err.ErrorControlAdd(SHT_報告なし棚卸数報告, "報告なし棚卸数報告", D_TBL.Rows(I).Item("message"))
                                SHT_棚卸数変更.Focus()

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
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '   

            '-- 前番号を代入 -----------------------------------------------------------
            D_前番号 = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("INVENTORY_NO"), "")
            '---------------------------------------------------------------------------
            '
            '初期化する
            Call FNC_SCR_INT()
            'Call SUB_MRS_INT()
            Call FNC_MRS_INT()
            '
            Call SUB_KEY_CLR()
            '
            '-- 前番号を代入 -----------------------------------------------------------
            Utl_COM.FNC_SET_NUM(DSP_PRE_INVENTORY_NO, D_前番号)
            '---------------------------------------------------------------------------
            TXT_INVENTORY_NO.Focus() : TXT_INVENTORY_NO.SelectAll()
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
                Case TXT_INVENTORY_NO.Name
                    D_SQL = "EXECUTE SPC_CS_F502_FND1 " & _
                         Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CS_TN001_F01(D_RCV_LST_IDX.TXT_INVENTORY_NO, "", False, Me.Name)
                    If TypeOf D_FRM Is Common.IntCmnFrm Then
                        With CType(D_FRM, Common.IntCmnFrm)
                            .PRG_ID = "frm_CS_TN001_F01"
                            .PRG_TITLE = "棚卸更新照会"
                        End With
                    End If
                    '
                Case TXT_HIN_KBN.Name
                    D_SQL = "EXECUTE SPC_CC_M110_FND1 " & _
                         Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M110_F01(D_RCV_LST_IDX.TXT_HIN_KBN, D_SQL, False, Me.Name)

                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & _
                            Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .STOCK_KBN = 1
                    End With

                Case Else
                    'SHT
                    If TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcNumberEditingControl OrElse _
                       TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcTextBoxEditingControl Then
                        Select Case SHT_報告なし棚卸数報告.CurrentCellPosition.CellName
                            Case C_CEL_HINCD, C_CEL_SIZE, C_CEL_COLOR
                                STT_MSG.Panels(1).Text = ""
                                D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                                D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_CHILD, D_SQL, False, Me.Name)
                                With CType(D_FRM, frm_CC_M101_F01)
                                    .STOCK_KBN = 1
                                End With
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
                Case D_RCV_LST_IDX.TXT_INVENTORY_NO
                    TXT_INVENTORY_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("棚卸NO"), "")
                    '
                    Call SUB_KEY_CLR()
                    '
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_HIN_KBN
                    TXT_HIN_KBN.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("商品区分"), Nothing)
                    DSP_HIN_KBN_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("名称"), Nothing)
                    '
                    Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HIN_KBN, TXT_HIN_KBN.Text)
                    '
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品名"), "")
                    '
                    Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
                    Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
                    Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
                    '
                Case D_RCV_LST_IDX.TXT_HINCD_CHILD
                    With SHT_報告なし棚卸数報告

                        .EndEdit()
                        Try
                            .SuspendLayout()
                            '
                            With .Rows(.CurrentCellPosition.RowIndex)
                                .Cells(C_CEL_HINCD).Value = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                                .Cells(C_CEL_SIZE).Value = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                                .Cells(C_CEL_COLOR).Value = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                                .Cells(C_CEL_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(P2.Item("商品名"), "")
                                '
                                Select Case SHT_報告なし棚卸数報告.CurrentCellPosition.CellName
                                    Case C_CEL_HINCD
                                        SHT_報告なし棚卸数報告.EditingControl.Text = SHT_報告なし棚卸数報告.Rows(SHT_報告なし棚卸数報告.CurrentCell.RowIndex).Item(C_CEL_HINCD).Value
                                    Case C_CEL_SIZE
                                        SHT_報告なし棚卸数報告.EditingControl.Text = SHT_報告なし棚卸数報告.Rows(SHT_報告なし棚卸数報告.CurrentCell.RowIndex).Item(C_CEL_SIZE).Value
                                    Case C_CEL_COLOR
                                        SHT_報告なし棚卸数報告.EditingControl.Text = SHT_報告なし棚卸数報告.Rows(SHT_報告なし棚卸数報告.CurrentCell.RowIndex).Item(C_CEL_COLOR).Value
                                End Select
                                '
                                Call SUB_SHT_KEY_CLR()
                                '
                            End With
                        Catch ex As Exception
                            .ResumeLayout()
                            Throw ex
                        Finally
                            .ResumeLayout()
                        End Try
                    End With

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
            D_SQL = "SPC_CS_F501_INQ2 " & Utl_RDB.FNC_SQL_VAL(TXT_INVENTORY_NO)
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)


            If D_TBL.Rows.Count > 0 Then
                If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("INVENTORY_NO"), 0).Equals(0) Then
                    MsgBox("在庫報告の取込み処理が処理されていません！", vbExclamation, "確　認")
                    Call FNC_LST_NOT()
                    GoTo EXIT_REF
                End If
            Else
                If Not TXT_INVENTORY_NO.Text.Replace(" ", "").Equals("") Then
                    MsgBox("棚卸準備更新が処理されていません！", vbExclamation, "確　認")
                End If
                Call FNC_LST_NOT()
                GoTo EXIT_REF
            End If

            D_SQL = ""


            D_SQL = FNC_CMD_SQL()
            '
            D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            'If D_DAT_TBL.Tables(0).Rows.Count > 0 Then
            '    '
            'Else '該当データなし
            '    '
            'End If
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
            End If
            '
EXIT_REF:
            'KEYを保存
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_INVENTORY_NO, TXT_INVENTORY_NO.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        Finally

            'SHT_明細.ResumeLayout()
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
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_SQL() As String
        Dim D_SQL As String = ""
        Dim D_NUM As Long = 0
        Try
            '
            '--------------------------------------------------------
            ' SQL設定
            '--------------------------------------------------------
            '
            D_SQL = "SPC_CS_F503_INQ1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "',"
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_INVENTORY_NO) & ","
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_HIN_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME)
            '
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
            '
            SHT_棚卸数変更.SuspendLayout()
            SHT_報告なし棚卸数報告.SuspendLayout()
            '
            Call FNC_MRS_INT()
            SHT_棚卸数変更.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
                With D_DAT_TBL.Tables(0).Rows(D_IDX)
                    '
                    Call SUB_SHT_NEW_ROW(D_IDX, SHT_棚卸数変更)
                    '
                    SHT_棚卸数変更.Rows(D_IDX).Cells(C_CEL_DSP_NO).Value = Val(D_IDX + 1)
                    '
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_HINCD).Value = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), Nothing)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_SIZE).Value = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), Nothing)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_COLOR).Value = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), Nothing)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("HIN_NAME"), "")
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_SIZE_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_COLOR_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                    '
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_ZENKAI_STOCK_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("ZENKAI_STOCK_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_NYUKO_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("NYUKO_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_SYUKO_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKO_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_CYOSEI_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("CYOSEI_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_STOCK_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("CYOBO_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_INVENTORY_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_SU"), 0)
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_S_INVENTORY_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("S_INVENTORY_SU"), 0)
                    '
                    If Utl_COM.FNC_CNV_NUL(.Item("INVENTORY_KBN"), "2").Equals("1") Then
                        Call SUB_SHT_ROW_ENE(D_IDX, SHT_棚卸数変更, False)
                        SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_INVENTORY_KBN).Value = "1"
                    Else
                        'Call SUB_SHT_ROW_ENE(D_IDX, SHT_棚卸数変更, True)
                        Call SUB_SHT_ROW_ENE(D_IDX, SHT_棚卸数変更, False)
                        '
                        SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_INVENTORY_KBN).Value = "2"
                    End If
                    '
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_AVERAGE_UNIT_PRICE).Value = Utl_COM.FNC_CNV_NUL(.Item("AVERAGE_UNIT_PRICE"), "")
                    SHT_棚卸数変更.Rows(D_IDX).Item(C_CEL_SYUKA_SU).Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SU"), "")
                    '
                    If D_IDX = 0 Then
                        '
                        Utl_COM.FNC_SET_DTT(DSP_INVENTORY_DAY, CDate(Utl_COM.FNC_CNV_NUL(.Item("INVENTRY_DATE"), Nothing)))
                        DSP_STOCK_BACD.Value = CInt(Utl_COM.FNC_CNV_NUL(.Item("STOCK_BACD"), Nothing))
                        DSP_STOCK_BACD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("STOCK_BA_NAME"), "")
                        Utl_COM.FNC_SET_DTT(DSP_PRE_INVENTORY_DAY, CDate(Utl_COM.FNC_CNV_NUL(.Item("PRE_INVENTRY_DATE"), Nothing)))

                        '
                        Me.Ctl_USR_IFO.FNC_SET_IFO(D_DAT_TBL.Tables(0))
                        '
                    End If
                    '
                    Call SUB_SHT_CAL_ROW(SHT_棚卸数変更, D_IDX)
                    '
                End With
            Next
          
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_棚卸数変更.ResumeLayout()
            SHT_報告なし棚卸数報告.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    Private Sub FNC_LST_SET_ENE(ByRef P1 As GrapeCity.Win.MultiRow.Cell, ByVal P2 As Boolean)
        With P1
            .Enabled = P2
            .Selectable = P2
            .ReadOnly = Not (P2)
        End With
    End Sub


    ''' <summary>
    ''' ListView クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_CLR()
        Try
            SHT_棚卸数変更.SuspendLayout()
            SHT_報告なし棚卸数報告.SuspendLayout()

            Call FNC_MRS_INT()

            TXT_INVENTORY_NO.Focus()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            SHT_棚卸数変更.ResumeLayout()
            SHT_報告なし棚卸数報告.ResumeLayout()
            '
            SHT_棚卸数変更.Refresh()
            SHT_報告なし棚卸数報告.Refresh()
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
            SHT_棚卸数変更.SuspendLayout()
            SHT_報告なし棚卸数報告.SuspendLayout()

            Call FNC_MRS_INT()
            D_DAT_TBL.Clear()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            SHT_棚卸数変更.ResumeLayout()
            SHT_報告なし棚卸数報告.ResumeLayout()
            '
            SHT_棚卸数変更.Refresh()
            SHT_報告なし棚卸数報告.Refresh()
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
        'Dim D_FND_IDX As Integer = 0
        'Dim D_FRM As Form
        'Dim D_DAT_UPD_FLG As Boolean = False
        ''
        'Try
        '    '
        '    If SHT_明細.Rows.Count = 0 Then
        '        Exit Sub
        '    End If
        '    '
        '    If IsNothing(SHT_明細.SelectedRows) Then
        '        Exit Sub
        '    End If
        '    '
        '    For Each selectedRow As Row In Me.SHT_明細.SelectedRows
        '        D_FND_IDX = selectedRow.Index
        '    Next
        '    '
        '    With Me.SHT_明細.Rows(D_FND_IDX)
        '        Select Case .Item(C_CEL_DSP_TORI_KBN).Value.ToString
        '            Case "11", "12"
        '                '--------------------------------------------
        '                ' 受注入力画面を表示
        '                '--------------------------------------------
        '                '   11:売上即納
        '                '   12:出荷日指定
        '                '--------------------------------------------
        '                D_FRM = New frm_CC_JU001_I01()
        '                '
        '                'パラメータをセット
        '                If TypeOf D_FRM Is Common.IntCmnFrm Then
        '                    With CType(D_FRM, Common.IntCmnFrm)
        '                        .PRG_ID = "frm_CC_JU001_I01"
        '                        .PRG_TITLE = "受注入力"
        '                    End With
        '                End If
        '                '
        '                With CType(D_FRM, frm_CC_JU001_I01)
        '                    '受注NOをセットする
        '                    .JYUCYU_NO = Me.SHT_明細.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
        '                    '
        '                    '画面を表示
        '                    'Me.Hide()
        '                    D_FRM.ShowDialog(Me)
        '                    '
        '                    'データ更新フラグを取得
        '                    D_DAT_UPD_FLG = .DAT_UPD_FLG
        '                    '
        '                    D_FRM.Dispose()
        '                    D_FRM = Nothing
        '                    'Me.Show()
        '                    Me.Refresh()
        '                    Me.Activate()
        '                End With
        '                '
        '            Case "13"
        '                '--------------------------------------------
        '                ' 入庫待ち入力画面を表示
        '                '--------------------------------------------
        '                '   13:入庫待ち受注
        '                '--------------------------------------------
        '                D_FRM = New frm_CC_JU003_I01()
        '                '
        '                'パラメータをセット
        '                If TypeOf D_FRM Is Common.IntCmnFrm Then
        '                    With CType(D_FRM, Common.IntCmnFrm)
        '                        .PRG_ID = "frm_CC_JU003_I01"
        '                        .PRG_TITLE = "入庫待ち入力"
        '                    End With
        '                End If
        '                '
        '                With CType(D_FRM, frm_CC_JU003_I01)
        '                    '受注NOをセットする
        '                    .JYUCYU_NO = Me.SHT_明細.Rows(D_FND_IDX).Item(C_CEL_DSP_JYUCYU_NO).Value
        '                    '
        '                    '画面を表示
        '                    'Me.Hide()
        '                    D_FRM.ShowDialog(Me)
        '                    '
        '                    'データ更新フラグを取得
        '                    D_DAT_UPD_FLG = .DAT_UPD_FLG
        '                    '
        '                    D_FRM.Dispose()
        '                    D_FRM = Nothing
        '                    'Me.Show()
        '                    Me.Refresh()
        '                    Me.Activate()
        '                End With
        '                '
        '            Case Else
        '                Exit Select
        '        End Select
        '    End With
        '    '-------------------------------------------------------------
        '    ' もしも、呼び出し後の画面でデータの更新があった場合、
        '    ' 画面のデータの再呼出を実行する
        '    '-------------------------------------------------------------
        '    If D_DAT_UPD_FLG Then
        '        Call FNC_KEY_REF(0)
        '    End If
        '    '-------------------------------------------------------------
        ''    '
        'Catch ex As Exception
        '    Call Common.Utl_COM.FNC_ERR_RTN(ex)
        '    '
        'Finally
        '    D_DAT_TBL.Clear()
        '    '
        'End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    Private Sub FNC_PGE_MOD()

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

    ' ''' <summary>
    ' ''' キーの追加
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_KEY_ADD()
    '    Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_INVENTORY_NO, TXT_INVENTORY_NO.Text)
    'End Sub

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <param name="P1">ID</param>
    ''' <param name="P2">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD(ByVal P1 As Integer, ByVal P2 As String)
        D_KEY(P1) = P2
    End Sub

    ' ''' <summary>
    ' ''' キー変更チェック
    ' ''' </summary>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Private Function FNC_KEY_CHK()
    '    If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO, Me.TXT_SYUKA_SOKO.Text) Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function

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

#Region "担当者マスタ参照"


#End Region

#Region "倉庫マスタ参照"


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

    ''' <summary>
    ''' SHT_棚卸数変更
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SHT_KEY_001() As String = {"", "", ""}    'SHT_棚卸数

    ''' <summary>
    ''' SHT_報告なし棚卸数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SHT_KEY_002() As String = {"", "", "", "", ""}    'SHT_報告なし棚卸数

#Region "Sheet Event Code"

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_棚卸数変更_CellEnter(sender As Object, e As CellEventArgs)
        Try
            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
            If sender.CurrentCellPosition.IsEmpty Then
                Exit Sub
            End If
            Select Case e.CellName
                Case C_CEL_HINCD
                    D_SHT_KEY_001(0) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "")
                Case C_CEL_INVENTORY_SU
                    D_SHT_KEY_001(1) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, 0)
            End Select
            '
            Call SUB_REF_ENA()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
    Private Sub SHT_棚卸数変更_CellLeave(sender As Object, e As CellEventArgs)
        Try
            ''
            Call SUB_REF_ENA()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
    Private Sub SHT_棚卸数変更_CellValidated(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs)
        Dim D_RTN As Boolean = True
        Try
            Select Case e.Scope
                Case GrapeCity.Win.MultiRow.CellScope.Row
                    Select Case e.CellName
                        Case C_CEL_HINCD
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "").Equals(D_SHT_KEY_001(0)) Then
                                'Call FNC_REF_001(e.RowIndex, sender)
                            End If
                        Case C_CEL_INVENTORY_SU
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, 0).Equals(D_SHT_KEY_001(1)) Then
                                Call SUB_SHT_CAL_ROW(sender, e.RowIndex)
                                '    Call SUB_SHT_CAL_SUM()
                            End If
                    End Select
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
    Private Sub SHT_報告なし棚卸数報告_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)
        Try
            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
            If sender.CurrentCellPosition.IsEmpty Then
                Exit Sub
            End If
            Select Case e.CellName
                Case C_CEL_HINCD
                    D_SHT_KEY_002(0) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "")
                    '
                Case C_CEL_SIZE
                    D_SHT_KEY_002(1) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "")
                    '
                Case C_CEL_COLOR
                    D_SHT_KEY_002(2) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "")
                    '
                Case C_CEL_INVENTORY_SU
                    D_SHT_KEY_002(3) = "" & Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, 0)
            End Select
            '
            Call SUB_REF_ENA()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
    Private Sub SHT_報告なし棚卸数報告_CellLeave(sender As Object, e As CellEventArgs)
        Try
            Call SUB_REF_ENA()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub SHT_報告なし棚卸数報告_CellValidated(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs)
        Dim D_RTN As Boolean = True
        Try
            Select Case e.Scope
                Case GrapeCity.Win.MultiRow.CellScope.Row
                    Select Case e.CellName
                        Case C_CEL_HINCD
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "").Equals(D_SHT_KEY_002(0)) Then
                                Call FNC_REF_001(e.RowIndex, sender)
                            End If
                        Case C_CEL_SIZE
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "").Equals(D_SHT_KEY_002(1)) Then
                                Call FNC_REF_001(e.RowIndex, sender)
                            End If
                        Case C_CEL_COLOR
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, "").Equals(D_SHT_KEY_002(2)) Then
                                Call FNC_REF_001(e.RowIndex, sender)
                            End If
                        Case C_CEL_INVENTORY_SU
                            If Not Utl_COM.FNC_CNV_NUL(sender.Rows(e.RowIndex).Item(e.CellName).Value, 0).Equals(D_SHT_KEY_002(3)) Then
                                Call SUB_SHT_CAL_ROW(sender, e.RowIndex)
                                Call SUB_SHT_CAL_SUM()
                            End If
                    End Select
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：SHT項目参照(対象項目名：商品コード)
    '*
    '*  引数　　：SHT行番号
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    Private Sub FNC_REF_001(ByVal P1 As Integer, ByRef P2 As GrapeCity.Win.MultiRow.GcMultiRow)
        Try
            Dim D_商品CD As String = ""
            '
            D_商品CD = Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_HINCD).Value, "")
            '
            If Not D_商品CD.Equals("") Then
                D_SQL = "SPC_CC_M101_INQ2 " & _
                       Common.Utl_COM.FNC_UPD_USR & "," & _
                       "'" & D_商品CD & "'," & _
                       "'" & Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_SIZE).Value, "") & "'," & _
                       "'" & Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_COLOR).Value, "") & "',0"
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '    '
                If D_TBL.Rows.Count > 0 Then
                    P2.Item(P1, C_CEL_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    P2.Item(P1, C_CEL_SIZE_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                    P2.Item(P1, C_CEL_COLOR_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")

                    '
                Else
                    If Not (Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_HINCD).Value, "") = "") AndAlso _
                       Not (Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_SIZE).Value, "") = "") AndAlso _
                       Not (Utl_COM.FNC_CNV_NUL(P2.Item(P1, C_CEL_COLOR).Value, "") = "") Then
                        MsgBox("その商品CDは登録されていません！", vbExclamation, "確　認")
                    End If

                    P2.Item(P1, C_CEL_HIN_NAME).Value = ""
                    P2.Item(P1, C_CEL_SIZE_NAME).Value = ""
                    P2.Item(P1, C_CEL_COLOR_NAME).Value = ""

                    ''
                End If
            Else
                P2.Item(P1, C_CEL_HIN_NAME).Value = ""
                P2.Item(P1, C_CEL_SIZE_NAME).Value = ""
                P2.Item(P1, C_CEL_COLOR_NAME).Value = ""
                '
            End If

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


    '    ''' <summary>
    '    ''' 
    '    ''' </summary>
    '    ''' <param name="sender"></param>
    '    ''' <param name="e"></param>
    '    ''' <remarks></remarks>
    '    Private Sub SHT_KeyDown(sender As Object, e As KeyEventArgs)
    '        Try
    '            Console.WriteLine(e.KeyCode)
    '            With sender
    '                If .CurrentCellPosition.IsEmpty Then
    '                    Exit Sub
    '                End If
    '                Select Case .CurrentCellPosition.CellName
    '                    Case C_CEL_INVENTORY_SU
    '                        '    If e.KeyCode = Keys.Enter AndAlso .CurrentCellPosition.RowIndex = .RowCount - 1 Then
    '                        '        .Rows.Add()
    '                        '    End If
    '                        'If e.KeyCode = Keys.PageUp Then
    '                        '    ' 編集用コントロールでPageUpキーが押下された場合
    '                        '    ' 既定の動作をキャンセルします。
    '                        '    e.Handled = True
    '                        '    ' 前のページに移動します。
    '                        '    SelectionActions.MoveToPreviousPage.Execute(DirectCast(sender, IEditingControl).GcMultiRow)
    '                        'ElseIf e.KeyCode = Keys.PageDown Then
    '                        '    ' 編集用コントロールでPageDownキーが押下された場合
    '                        '    ' 既定の動作をキャンセルします。
    '                        '    e.Handled = True
    '                        '    ' 次のページに移動します。
    '                        '    SelectionActions.MoveToNextPage.Execute(DirectCast(sender, IEditingControl).GcMultiRow)

    '                        'End If
    '                End Select
    '                '
    '            End With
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
    '    ''' <param name="sender"></param>
    '    ''' <param name="e"></param>
    '    ''' <remarks></remarks>
    '    Private Sub SHT_棚卸数変更_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs)
    '        Try
    '            'With sender
    '            '    If .CurrentCellPosition.IsEmpty Then
    '            '        Exit Sub
    '            '    End If
    '            '    Select Case .CurrentCellPosition.CellName
    '            '        Case "DSP_棚卸数"
    '            '            If e.KeyCode = Keys.Enter AndAlso .CurrentCellPosition.RowIndex = .RowCount - 1 Then
    '            '                .Rows.Add()
    '            '            End If
    '            '    End Select
    '            'End With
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
    '    ''' <param name="sender"></param>
    '    ''' <param name="e"></param>
    '    ''' <remarks></remarks>
    '    Private Sub SHT_報告なし棚卸数報告_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs)
    '        Try
    '            With sender
    '                If .CurrentCellPosition.IsEmpty Then
    '                    Exit Sub
    '                End If
    '                Select Case .CurrentCellPosition.CellName
    '                    Case C_CEL_INVENTORY_SU
    '                        '最終行でエンターキー押下時、下に行を追加
    '                        If e.KeyCode = Keys.Enter AndAlso .CurrentCellPosition.RowIndex = .RowCount - 1 Then
    '                            .Rows.Add()
    '                            Call SUB_SHT_NEW_ROW(.RowCount - 1, sender)
    '                        End If
    '                        '
    '                        Call SUB_SHT_CAL_ROW(sender, .CurrentCellPosition.RowIndex)
    '                        Call SUB_SHT_CAL_SUM()
    '                End Select
    '            End With

    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub
#End Region
#Region "クラス定義"
    '入力制御
    Const C_ST_ROW As Integer = 0
    Const C_ST_COL As Integer = 1
    Const C_ED_LIN As Integer = 1
    Const C_LAST_COL As String = "DSP_棚卸数"         '最後のセルキー
    Const C_MAX_LINE As Integer = 5000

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

                If target.CurrentCellPosition.RowIndex = target.RowCount - 1 _
                    And target.CurrentCell.Name = C_LAST_COL Then
                    isLastCell = True
                Else
                    isLastCell = False
                End If

            End Get
        End Property

        Public Sub Execute(ByVal target As GrapeCity.Win.MultiRow.GcMultiRow) Implements GrapeCity.Win.MultiRow.IAction.Execute

            If Not (isLastCell(target)) Then
                ' 最後のセル以外のセルでは次のセルへ移動します。 
                GrapeCity.Win.MultiRow.SelectionActions.MoveToNextCell.Execute(target)
            Else
                Try
                    If target.CurrentCell IsNot Nothing Then
                        If target.CurrentCell.Name = C_LAST_COL Then
                            ' 最後のセルでは次のコントロールへ移動します。 
                            If target.Name.Equals("SHT_棚卸数変更") Then
                                GrapeCity.Win.MultiRow.ComponentActions.SelectNextControl.Execute(target)
                            Else
                                GrapeCity.Win.MultiRow.EditingActions.EndEdit.Execute(target)
                            End If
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

#Region "Sheet Proc"

    ''' <summary>
    ''' タブチェンジ時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TAB_棚卸数明細_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TAB_棚卸数明細.SelectedIndexChanged
        Try
            ' TAB_報告なし棚卸数報告のときのみ、行削除可にする
            Select Case TAB_棚卸数明細.SelectedIndex
                Case 0
                    FNC_KEY.KeySets(0)(6).Enabled = False
                Case 1
                    FNC_KEY.KeySets(0)(6).Enabled = True
                    '
                Case Else
                    FNC_KEY.KeySets(0)(6).Enabled = False
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    '''  シートフォーマットエラー回避
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_棚卸数変更_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_棚卸数変更.DataError
        e.Cancel = True
    End Sub
    ''' <summary>
    '''  シートフォーマットエラー回避
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_報告なし棚卸数報告_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_報告なし棚卸数報告.DataError
        e.Cancel = True
    End Sub
    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 新規行初期化
    '*
    '*  引数　　：なし
    '*            
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 新規行初期化
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Public Sub SUB_MRS_NEW_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow)
        Try
            Dim D_ROW As Integer = 0
            '
            '新規行追加
            With P1
                D_ROW = .RowCount

                .SuspendLayout()
                '
                .RowCount = D_ROW + 1
                '
                Call SUB_SHT_NEW_ROW(.RowCount - 1, P1)
                '
                .Item(D_ROW, "DSP_行No").Value = D_ROW + 1
                '
                .ResumeLayout()
                '
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
    End Sub

    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 行削除
    '*
    '*  引数　　：GcMulutiRow
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 行削除
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Public Sub SUB_MRS_DEL_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow)
        Try
            Dim I As Integer = 0
            Dim D_ACT_ROW As Integer = 0
            Dim D_MAX_ROW As Integer = 0
            '
            With P1
                '
                If .RowCount > 1 AndAlso Not IsNothing(.CurrentRow) Then
                    .SuspendLayout()
                    '    
                    D_ACT_ROW = .CurrentRow.Index
                    D_MAX_ROW = .RowCount
                    '
                    '
                    '現在の行を削除
                    If Not (D_ACT_ROW = D_MAX_ROW - 1) Then
                        .Rows.RemoveAt(D_ACT_ROW)
                        .RowCount = D_MAX_ROW - 1

                        ''行Noのふり直し
                        If D_ACT_ROW > .RowCount - 1 Then D_ACT_ROW = .RowCount - 1

                        .CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(D_ACT_ROW, C_CEL_HINCD)
                        '
                    End If
                ElseIf .RowCount = 1 AndAlso Not IsNothing(.CurrentRow) Then
                    ''一行のみの場合、現在の行を初期化
                    Call SUB_MRS_INT(P1, 1)

                End If
                '
            End With
            '
            'シートの再計算
            Call SUB_SHT_CAL_SUM()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            P1.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    '*****************************************************************************************************
    '    '*
    '    '*  処理概要：ELTABLLE KeyEvent
    '    '*
    '    '*  引数　　：なし
    '    '*            
    '    '*  戻り値　：なし
    '    '*
    '    '*****************************************************************************************************
    '    ''' <summary>
    '    ''' MultiRow KeyEvent
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub SUB_SHT_NEW_ROW()
    '        Try
    '            If SHT_棚卸数変更.Name.Equals(D_FCS_SHT) Then
    '                SUB_MRS_NEW_ROW(SHT_棚卸数変更)
    '            ElseIf SHT_報告なし棚卸数報告.Name.Equals(D_FCS_SHT) Then
    '                SUB_MRS_NEW_ROW(SHT_報告なし棚卸数報告)
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub

    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 新規行初期化
    '*
    '*  引数　　：なし
    '*            
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 新規行初期化
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <param name="P2"></param>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_NEW_ROW(ByVal P1 As Integer, ByRef P2 As GrapeCity.Win.MultiRow.GcMultiRow)
        Try
            With P2
                If P2.Name.Equals(SHT_棚卸数変更.Name) Then
                    Call SUB_SHT_ROW_ENE(P1, P2, False)
                    .Item(P1, C_CEL_INVENTORY_KBN).Value = "1"
                ElseIf P2.Name.Equals(SHT_報告なし棚卸数報告.Name) Then
                    Call SUB_SHT_ROW_ENE(P1, P2, True)
                    .Item(P1, C_CEL_INVENTORY_KBN).Value = "2"
                End If
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
    End Sub

    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 合計金額計算
    '*
    '*  引数　　：なし
    '*            
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 合計金額計算
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_CAL_SUM()
        Try
            'Dim I As Integer = 0
            'Dim J As Integer = 0
            'Dim D_SUM(6) As Decimal
            ''
            'For I = 0 To D_SUM.Count - 1 Step 1 : D_SUM(I) = 0 : Next '初期化
            ''
            'With SHT_棚卸数変更
            '    If .RowCount > 0 Then
            '        For I = 0 To .RowCount - 1 Step 1
            '            D_SUM(0) += .Item(I, "DSP_前月末在庫数").Value
            '            D_SUM(1) += .Item(I, "DSP_入庫数").Value
            '            D_SUM(2) += .Item(I, "DSP_出庫数").Value
            '            D_SUM(3) += .Item(I, "DSP_調整数").Value
            '            D_SUM(4) += .Item(I, "DSP_帳簿数").Value
            '            D_SUM(5) += .Item(I, "DSP_棚卸数").Value
            '            D_SUM(6) += .Item(I, "DSP_誤差").Value
            '        Next
            '    End If
            'End With
            ''
            'With SHT_報告なし棚卸数報告
            '    If .RowCount > 0 Then
            '        For I = 0 To .RowCount - 1 Step 1
            '            D_SUM(0) += .Item(I, "DSP_前月末在庫数").Value
            '            D_SUM(1) += .Item(I, "DSP_入庫数").Value
            '            D_SUM(2) += .Item(I, "DSP_出庫数").Value
            '            D_SUM(3) += .Item(I, "DSP_調整数").Value
            '            D_SUM(4) += .Item(I, "DSP_帳簿数").Value
            '            D_SUM(5) += .Item(I, "DSP_棚卸数").Value
            '            D_SUM(6) += .Item(I, "DSP_誤差").Value
            '        Next
            '    End If
            'End With
            ''
            'Utl_COM.FNC_SET_NUM(DSP_前月在庫計, D_SUM(0))
            'Utl_COM.FNC_SET_NUM(DSP_入荷計, D_SUM(1))
            'Utl_COM.FNC_SET_NUM(DSP_出荷計, D_SUM(2))
            'Utl_COM.FNC_SET_NUM(DSP_調整計, D_SUM(3))
            'Utl_COM.FNC_SET_NUM(DSP_帳簿計, D_SUM(4))
            'Utl_COM.FNC_SET_NUM(DSP_棚卸計, D_SUM(5))
            'Utl_COM.FNC_SET_NUM(DSP_誤差計, D_SUM(6))
            ''
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        ''
EXIT_SUB:
        Exit Sub
    End Sub

    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 合計金額計算
    '*
    '*  引数　　：1:SHT名
    '*            2:行No
    '*            
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 合計金額計算
    ''' </summary>
    ''' <param name="P1">SHT名</param>
    ''' <param name="P2">行No</param>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_CAL_ROW(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As Integer)
        Try
            Dim D_CAL As Decimal = 0
            Dim D_SUM_UNI As Decimal = 0
            '
            With P1.Rows(P2)
                '----------------------------------------------------
                ' 原価の計算(原単価 * 棚卸数)
                '----------------------------------------------------
                D_SUM_UNI = Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_INVENTORY_SU).Value, 0)) * _
                            Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_AVERAGE_UNIT_PRICE).Value, 0))
                .Cells(C_CEL_SUM_AVERAGE_UNIT_PRICE).Value = D_SUM_UNI
                '
                '----------------------------------------------------
                ' 誤差の計算(帳簿数 - 棚卸数)
                '----------------------------------------------------
                D_CAL = Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_STOCK_SU).Value, 0)) _
                      - Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_INVENTORY_SU).Value, 0))
                '
                P1.Item(P2, C_CEL_ERROR).Value = D_CAL
                '
            End With
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 使用可否
    '*
    '*  引数　　：1.RowIndex
    '*            2.SHT名
    '*            3.使用可否
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 使用可否（１行）
    ''' </summary>
    ''' <param name="P1">RowIndex</param>
    ''' <param name="P2">SHT名</param>
    ''' <param name="P3">使用可否</param>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_ROW_ENE(ByVal P1 As Long, ByRef P2 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P3 As Boolean)
        Try
            Call SUB_SHT_ROW_ENE(P1, P2, P3, C_CEL_HINCD)
            Call SUB_SHT_ROW_ENE(P1, P2, P3, C_CEL_SIZE)
            Call SUB_SHT_ROW_ENE(P1, P2, P3, C_CEL_COLOR)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    '*****************************************************************************************************
    '*
    '*  処理概要：ELTABLLE 使用可否
    '*
    '*  引数　　：1.ROWINDEX
    '*            2.SHT名
    '*            3.使用可否
    '*
    '*  戻り値　：なし
    '*
    '*****************************************************************************************************
    ''' <summary>
    ''' MultiRow 使用可否
    ''' </summary>
    ''' <param name="P1">RowIndex</param>
    ''' <param name="P2">SHT名</param>
    ''' <param name="P3">使用可否</param>
    ''' <param name="P4">CellName</param>
    ''' <remarks></remarks>
    Public Sub SUB_SHT_ROW_ENE(ByVal P1 As Long, ByRef P2 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P3 As Boolean, ByVal P4 As String)
        Try
            With P2.Rows(P1).Item(P4)
                .Selectable = P3
                .Enabled = P3
                .ReadOnly = Not P3
            End With
        Catch ex As Exception
            Throw ex
        End Try
EXIT_SUB:
        Exit Sub
    End Sub
    '*********************************************************************************************************
    '*
    '*  処理概要：画面初期化(MultiRow)
    '*
    '*  引数　　：なし
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 画面初期化(MultiRow)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT()
        Try
            SHT_棚卸数変更.SuspendLayout()
            SHT_報告なし棚卸数報告.SuspendLayout()
            '
            Call SUB_MRS_INT(SHT_棚卸数変更, 0)
            '
            Call SUB_MRS_INT(SHT_報告なし棚卸数報告, C_INT_MAX_ROW)
            '
            Me.TAB_棚卸数明細.SelectedIndex = 0
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            SHT_棚卸数変更.ResumeLayout()
            SHT_報告なし棚卸数報告.ResumeLayout()
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：画面初期化(MultiRow)
    '*
    '*  引数　　：1.SHT名
    '*            2.行番号
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 画面初期化(MultiRow)
    ''' </summary>
    ''' <param name="P1">SHT名</param>
    ''' <param name="P2">行番号</param>
    ''' <remarks></remarks>
    Private Sub SUB_MRS_INT(ByRef P1 As GrapeCity.Win.MultiRow.GcMultiRow, ByVal P2 As Integer)
        Try
            Dim I As Integer = 0
            '
            With P1
                '
                '.SuspendLayout()
                '
                'シートのクリア
                Call SUB_SHT_CLR(P1)
                '
                If .RowCount <> 0 Then
                    .CurrentCell.Value = 0
                    '.CurrentCellPosition = Nothing ' New CellPosition(0, .CurrentCell.Name)
                End If
                '
                .RowCount = P2
                '
                If .RowCount > 0 Then
                    For I = 0 To .RowCount - 1 Step 1
                        Call SUB_SHT_NEW_ROW(I, P1)
                    Next
                End If
                '
            End With
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

    '*********************************************************************************************************
    '*
    '*  処理概要：テーブルクリア
    '*
    '*  引数　　：1.SHT名
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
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

    '*********************************************************************************************************
    '*
    '*  処理概要：項目リスト用ファンクションキー設定
    '*
    '*  引数　　：なし
    '*
    '*  戻り値　：なし
    '*
    '*********************************************************************************************************
    ''' <summary>
    ''' 項目リスト用ファンクションキー設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_ENA()
        Try
            '現在ActiveKeySet格納
            Dim D_ACT_KEY As String = FNC_KEY.ActiveKeySet
            '
            '対象モード
            If Me.ActiveControl Is Nothing Then GoTo EXIT_SUB
            '
            '対象コントロール(FNC_DSP_LST参照)
            Select Case Me.ActiveControl.Name
                '
                'Case TXT_棚卸NO.Name
                '    TXT_棚卸NO.Tag = TXT_棚卸NO.Text
                '    FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = True
                '    '
                'Case TXT_商品CD.Name
                '    FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = True
                '    '
                'Case SHT_棚卸数変更.Name
                '    If SHT_棚卸数変更.RowCount > 0 Then
                '        Select Case SHT_棚卸数変更.CurrentCell.Name
                '            Case "DSP_商品CD"
                '                FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = True
                '            Case Else
                '                FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = False
                '        End Select
                '    Else
                '        FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = False
                '    End If

                'Case SHT_報告なし棚卸数報告.Name
                '    If SHT_報告なし棚卸数報告.RowCount > 0 Then
                '        Select Case SHT_報告なし棚卸数報告.CurrentCell.Name
                '            Case "DSP_商品CD"
                '                FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = True
                '            Case Else
                '                FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = False
                '        End Select
                '    Else
                '        FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = False
                '    End If
                '    '    '   
                'Case Else
                '    FNC_KEY.KeySets(D_ACT_KEY)(3).Enabled = False
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

End Class