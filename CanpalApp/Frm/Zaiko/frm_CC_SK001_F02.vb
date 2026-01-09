Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow

''****************************************************************************************************
''*
''* Summary         : 在庫照会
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
' ''' 在庫照会
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_SK001_F02
    Implements IntCmnFrm

#Region "Member Variable"

    ''' <summary>
    ''' 表:SHT_CC_M101
    ''' </summary>
    ''' <remarks></remarks>
    Public Const C_SHT_CC_M101_DSP_NO As String = "DSP_NO"
    Public Const C_SHT_CC_M101_TXT_STOCK_YUKOSU As String = "TXT_STOCK_YUKOSU"
    Public Const C_SHT_CC_M101_TXT_JYUCYU_ZAN As String = "TXT_JYUCYU_ZAN"
    Public Const C_SHT_CC_M101_TXT_JYUCYU_KANOUSU As String = "TXT_JYUCYU_KANOUSU"
    Public Const C_SHT_CC_M101_TXT_TEHAIZAN As String = "TXT_TEHAIZAN"
    Public Const C_SHT_CC_M101_TXT_HINCD As String = "TXT_HINCD"
    Public Const C_SHT_CC_M101_TXT_NAME As String = "TXT_NAME"
    Public Const C_SHT_CC_M101_TXT_SIZENAME As String = "TXT_SIZENAME"
    Public Const C_SHT_CC_M101_TXT_COLORNAME As String = "TXT_COLORNAME"
    Public Const C_SHT_CC_M101_TXT_ORDER_SU As String = "TXT_ORDER_SU"
    Public Const C_SHT_CC_M101_TXT_SET As String = "TXT_SET"
    Public Const C_SHT_CC_M101_TXT_SIZE As String = "TXT_SIZE"
    Public Const C_SHT_CC_M101_TXT_COLOR As String = "TXT_COLOR"

    ''' <summary>
    ''' 表:SHT_CS_F001
    ''' </summary>
    ''' <remarks></remarks>
    Public Const C_SHT_CS_F001_DSP_NO As String = "DSP_NO"
    Public Const C_SHT_CS_F001_TXT_STOCK_BACD As String = "TXT_STOCK_BACD"
    Public Const C_SHT_CS_F001_TXT_STOCK_BANAME As String = "TXT_STOCK_BANAME"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU01 As String = "TXT_STOCK_YUKOSU01"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU02 As String = "TXT_STOCK_YUKOSU02"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU03 As String = "TXT_STOCK_YUKOSU03"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU04 As String = "TXT_STOCK_YUKOSU04"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU05 As String = "TXT_STOCK_YUKOSU05"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU06 As String = "TXT_STOCK_YUKOSU06"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU07 As String = "TXT_STOCK_YUKOSU07"
    Public Const C_SHT_CS_F001_TXT_STOCK_YUKOSU08 As String = "TXT_STOCK_YUKOSU08"

    Private D_ERR As New Common.Utl_Err()
    Private D_SPC As String = ""
    Private D_RPT_TBL As New DataTable()
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        ''' <summary>
        ''' 商品コード
        ''' </summary>
        ''' <remarks></remarks>
        TXT_HINCD_ST
        ''' <summary>
        ''' 商品コード
        ''' </summary>
        ''' <remarks></remarks>
        TXT_HINCD
        ''' <summary>
        ''' サイズ
        ''' </summary>
        ''' <remarks></remarks>
        TXT_SIZE
        ''' <summary>
        ''' 色
        ''' </summary>
        ''' <remarks></remarks>
        TXT_COLOR

    End Enum
    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = Me.Name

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
    ''' モード
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MOD As String = ""

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY As String() = Nothing

    ''' <summary>
    ''' 0:初回画面起動時 1:それ以外
    ''' </summary>
    ''' <remarks></remarks>
    Private S_FLG As Integer = 0

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.12.19"

    ''' <summary>
    ''' data changed flag (if data registered or updated, return True)
    ''' </summary>
    ''' <remarks></remarks>
    Private P_Changed As Boolean = False
    ''' <summary>
    ''' Auto検索
    ''' </summary>
    ''' <remarks></remarks>
    Private D_AUT As Boolean = False

    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT_TBL_MLT As New DataTable()
    Private D_DAT_TBL As New DataSet()

    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SAV_SQL As String = ""

    ''' <summary>
    ''' ラジオボタンvalue
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TGT_VAL As Integer = 0    '出力対象

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        Try
            '待機画面を表示
            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
            Utl_COM.P_FRM_WIT.show()
            InitializeComponent()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        ImeMode = ImeMode.Off
        Call FNC_SCR_INT()
        '
        If D_AUT Then 'オート検索
            Call FNC_CMD_SCH(0)
        End If
        '
        Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, Me.D_PRG_VER)
        '
        Call SUB_ADD_EVT()
        '
        Call Ctl_MOD_IFO1.FNC_SET_IFO()
        '
EXIT_SUB:
        Exit Sub
    End Sub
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

            Call Initialize()
            Call Common.Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try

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
        Dim D_CTL As System.Windows.Forms.Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
            '
            D_CTL = Me.ActiveControl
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
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            'Textが空のときは値を初期化
            'If txtGYOSYACDST.Text.Equals("") Then
            '    txtGYOSYACDST.Value = 0
            'End If
            ''
            'If txtSIWAKECD1ED.Text.Equals("") Then
            '    txtSIWAKECD1ED.Value = 9999999
            'End If
            '
            '入力値をチェック
            If Not FNC_SCR_CHK() Then
                'STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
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
    Private Sub LST_VIW_CellContentButtonClick(sender As Object, e As GrapeCity.Win.MultiRow.CellEventArgs) Handles SHT_CC_M101.CellContentButtonClick
        Dim gcMultiRow As GrapeCity.Win.MultiRow.GcMultiRow = TryCast(sender, GrapeCity.Win.MultiRow.GcMultiRow)

        If e.Scope = GrapeCity.Win.MultiRow.CellScope.Row Then
            Dim D_FRM As System.Windows.Forms.Form = Nothing

            Try
                Select Case e.CellName

                    Case "BTN_SET"
                        If SHT_CC_M101.Rows(e.RowIndex).Cells(e.CellName).DisplayText = "" Then
                            Exit Select
                        End If

                        D_FRM = New frm_CC_SK001_F02_1( _
                                              Me.SHT_CC_M101.Rows(e.RowIndex).Cells("TXT_HINCD").Value, _
                                              Me.SHT_CC_M101.Rows(e.RowIndex).Cells("TXT_SIZE").Value, _
                                              Me.SHT_CC_M101.Rows(e.RowIndex).Cells("TXT_COLOR").Value, _
                                              Me.SHT_CC_M101.Rows(e.RowIndex).Cells("TXT_NAME").Value _
                                              )


                End Select
                If Not IsNothing(D_FRM) Then 'もし関連付けているフォームが存在している場合
                    Me.Hide()                'Frm_Menu画面を隠す
                    D_FRM.ShowDialog(Me)     '画面を表示する(表示した画面が閉じない限り別の画面が表示しないようにする)
                    Me.Show()                 'メニュー画面表示
                    Me.Activate()            'フォームをアクティブにしフォーカスを移る
                End If
            Catch ex As Exception
                Call Utl_COM.FNC_ERR_RTN(ex)
            Finally
                If Not D_FRM Is Nothing Then
                    D_FRM.Dispose()          '表示した画面のComponent によって使用されているすべてのリソースを解放します。
                End If

                D_FRM = Nothing

            End Try
        End If

    End Sub
#End Region

#Region "Event Code (individual)"

    Private Sub Frm_LocationChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.LocationChanged
        Try
            If Not IsNothing(Me.ActiveControl) Then
                Utl_COM.P_FRM_LCN = Me.Location()
            End If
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

    Private Sub RBN_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '
        Try
            '出力対象

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' 参照キーのコントロール:MultiRow以外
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
    ''' <summary>
    ''' 数値が変更されたら
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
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
            FNC_CMD_SCH(0)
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
            FNC_CMD_SCH(2)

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
            FNC_CMD_SCH(1)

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
            FNC_CMD_SCH(3)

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

            'If Me.LST_VIW.Columns.Count > 0 Then
            '    Utl_COM.FNC_COL_SAV(Me, LST_VIW)
            'End If
            '出力
            FNC_CMD_SCH(0) ' Call FNC_CMD_DSP()
            '
            Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)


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
            'PDF保存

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
            'Call FNC_SAV_CSV()
            'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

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
            ' 
            'Utl_COM.FNC_COL_SAV(Me, LST_VIW)
            '終了
            Me.Close()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer)
        Dim D_SQL As String = ""
        Dim D_DAT_CNT As Integer = 0 'データ件数
        Dim D_NUM As Long = 0
        Dim D_HINCD_ST As String = Common.Utl_COM.FNC_CNV_NUL(TXT_HINCD_ST.Text, "")
        Dim D_SIZE_ST As String = Common.Utl_COM.FNC_CNV_NUL(TXT_SIZE.Text, "")
        Dim D_COLOR_ST As String = Common.Utl_COM.FNC_CNV_NUL(TXT_COLOR.Text, "")
        D_SPC = "[SPC_CC_SK001_FND1]"
        '
        Try

            If SHT_CC_M101.Rows.Count > 0 Then
                Select Case P1
                    Case 1
                            D_HINCD_ST = Me.SHT_CC_M101.Rows(Me.SHT_CC_M101.Rows.Count - 1).Cells(C_SHT_CC_M101_TXT_HINCD).DisplayText
                            D_SIZE_ST = Me.SHT_CC_M101.Rows(Me.SHT_CC_M101.Rows.Count - 1).Cells(C_SHT_CC_M101_TXT_SIZE).DisplayText
                            D_COLOR_ST = Me.SHT_CC_M101.Rows(Me.SHT_CC_M101.Rows.Count - 1).Cells(C_SHT_CC_M101_TXT_COLOR).DisplayText
                    Case 2
                            D_HINCD_ST = Me.SHT_CC_M101.Rows(0).Cells(C_SHT_CC_M101_TXT_HINCD).DisplayText
                            D_SIZE_ST = Me.SHT_CC_M101.Rows(0).Cells(C_SHT_CC_M101_TXT_SIZE).DisplayText
                            D_COLOR_ST = Me.SHT_CC_M101.Rows(0).Cells(C_SHT_CC_M101_TXT_COLOR).DisplayText

                End Select
            End If

            '
            D_SQL = D_SPC & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD_ST) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(D_HINCD_ST) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(D_SIZE_ST) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(D_COLOR_ST) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & P1.ToString & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR)

            '
            D_SAV_SQL = D_SQL 'CSV保存用
            '
            D_DAT_TBL = Common.Utl_RDB.FNC_GET_DAT(D_SQL)

            'D_DAT_TBL_MLT = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            'SHT_得意先マスタ.DataSource = D_DAT_TBL_MLT
            ''
            If D_DAT_TBL.Tables.Count > 0 Then
                If D_DAT_TBL.Tables(0).Rows.Count > 0 Then
                    SHT_CC_M101.DataSource = D_DAT_TBL.Tables(0)
                Else
                    SHT_CC_M101.DataSource = Nothing
                End If
            Else
                SHT_CC_M101.DataSource = Nothing
            End If
            If D_DAT_TBL.Tables.Count > 1 Then
                If D_DAT_TBL.Tables(1).Rows.Count > 0 Then
                    SHT_CS_F001.DataSource = D_DAT_TBL.Tables(1)
                Else
                    SHT_CS_F001.DataSource = Nothing
                End If
            Else
                SHT_CS_F001.DataSource = Nothing
            End If

            ''
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count

            ''
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            '
            Call Common.Utl_COM.P_FRM_WIT.Hide()
            '
        End Try
        '
EXIT_SUB:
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
                Case TXT_HINCD_ST.Name
                    Call FNC_DSP_FND(D_RCV_LST_IDX.TXT_HINCD_ST)
                    GoTo EXIT_SUB

                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    Call FNC_DSP_FND(D_RCV_LST_IDX.TXT_HINCD)
                    GoTo EXIT_SUB
                Case Else
                    STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                    GoTo EXIT_SUB
                    '
            End Select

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
    Private Sub FNC_DSP_FND(p1 As Integer)
        Dim D_FRM As frm_CC_M101_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CC_M101_FND1 " & _
                    Utl_COM.FNC_UPD_USR & ","
            D_FRM = New frm_CC_M101_F01(p1, D_SQL, False, Me.Name)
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
                Case D_RCV_LST_IDX.TXT_HINCD_ST
                    TXT_HINCD_ST.Text = Utl_COM.FNC_GET_DEC(Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), 0))
                    '
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_GET_DEC(Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), 0))
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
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
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_REF()
        Try
            Call SUB_RMV_EVT()
            '
            'If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text) OrElse _
            '   FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text) OrElse _
            '   FNC_KEY_CHK(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text) Then
            '    '
            '    If Not Me.TXT_HINCD.Text.Equals("") Then
            '        '
            '        D_SQL = "SPC_CC_M101_INQ1 " & _
            '                Utl_COM.FNC_UPD_USR & "," & _
            '                Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
            '                Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
            '                Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
            '        '
            '        D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '        ''
            '        Call FNC_SET_DAT(D_TBL, 0)
            '        '
            '    End If
            '    '
            'End If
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
    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_BTN_CTL()
        Try
            '対象コントロール(SUB_DSP_LST参照)
            Select Case ActiveControl.Name
                Case TXT_HINCD.Name, TXT_HINCD_ST.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True
                    '    '
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Processing Code"


    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            Call Common.Utl_COM.FNC_TXT_CLR(Me)
            '
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "在庫照会")
            Common.Utl_COM.FNC_PRM_LOD(Me, 1, Name & "_" & Name, D_PRG_VER)

            '
            Call SUB_INT_SHT(SHT_CC_M101)
            Call SUB_INT_SHT(SHT_CS_F001)
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '

        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 処理モードセット
    ''' </summary>
    ''' <param name="P1">モード</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_MOD(ByVal P1 As String)
        Try
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("R")
            '
            'フォーカス位置の初期化
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, "R")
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
    Private Sub FNC_PRG_END()
        Try
            Call Utl_Err.FNC_ERR_INT()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        '
        Try
            Call Utl_Err.FNC_ERR_INT()
            '

            'If txtDATEST.Value > txtDATEED.Value Then
            '    Call Utl_Err.ErrorControlAdd(txtDATEST, lblSTARTDATE.Text, "範囲指定が不正です。")
            '    D_RTN = False
            'End If
            ''
            'If Not Utl_COM.FNC_CNV_NUL(txtSYUKEIKMKCDST.Value, 0) > Utl_COM.FNC_CNV_NUL(txtSYUKEIKMKCDED.Value, 0) Then
            '    Call Utl_Err.ErrorControlAdd(txtSYUKEIKMKCDST, lblSYUKEIKMKCD.Text, "範囲指定が不正です。")
            '    D_RTN = False
            'End If
            ''
            'If Not Utl_COM.FNC_CNV_NUL(txtAccCdST.Value, 0) > Utl_COM.FNC_CNV_NUL(txtAccCdED.Value, 0) Then
            '    Call Utl_Err.ErrorControlAdd(txtAccCdST, LBL_AccCd.Text, "範囲指定が不正です。")
            '    D_RTN = False
            'End If
            ''
            'If Not Utl_COM.FNC_CNV_NUL(txtGYOSYACDST.Value, 0) > Utl_COM.FNC_CNV_NUL(txtGYOSYACDED.Value, 0) Then
            '    Call Utl_Err.ErrorControlAdd(txtGYOSYACDST, lblGYOSYACD.Text, "範囲指定が不正です。")
            '    D_RTN = False
            'End If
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
    ''' イベントの削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()

        RemoveHandler TXT_HINCD_ST.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
        RemoveHandler TXT_NAME.GotFocus, AddressOf Me.TXT_GotFocus
        '入力終了イベント
        'RemoveHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave
        'RemoveHandler TXT_ACCCD.Leave, AddressOf Me.TXT_Key_Leave
        'AddHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave

    End Sub
    ''' <summary>
    ''' イベントの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()

        SUB_RMV_EVT()

        AddHandler TXT_HINCD_ST.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
        AddHandler TXT_NAME.GotFocus, AddressOf Me.TXT_GotFocus

        '入力値変更イベント
        '入力終了イベント
        'AddHandler TXT_KANRINO.Leave, AddressOf Me.TXT_Key_Leave
        'AddHandler TXT_ACCCD.Leave, AddressOf Me.TXT_Key_Leave

    End Sub

    ''' <summary>
    ''' シートの初期化
    ''' </summary>
    ''' <param name="mrs"></param>
    ''' <remarks></remarks>
    Private Sub SUB_INT_SHT(mrs As GcMultiRow)

        mrs.Rows.Clear()
        mrs.RowCount = 0
        mrs.AllowUserToAddRows = False

    End Sub
#End Region




    Private Sub SHT_CC_M101_CellContentClick(sender As Object, e As CellEventArgs) Handles SHT_CC_M101.CellContentClick

    End Sub

    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID
End Class