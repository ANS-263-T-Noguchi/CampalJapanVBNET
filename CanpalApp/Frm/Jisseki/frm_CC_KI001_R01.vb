Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
Imports System.IO
Imports System.Data.SqlClient

'****************************************************************************************************
'*
'* Summary         : 会計システムデータ作成
'*
'* Create Date     : 2016/09/07 
'* Author          : A263 
'*
'* Last Update     : 2016/10/06 
'* Updater         : A263 
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************

''' <summary>
''' 会計システムデータ作成
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_KI001_R01
    Implements IntCmnFrm

#Region "Member Variable"

    ''' <summary>
    ''' 表:SHT_CC_M101
    ''' </summary>
    ''' <remarks></remarks>
    Public Const C_SHT_DSP_NO As String = "DSP_NO"
    Public Const C_SHT_CELL_SYORI_DATE As String = "DSP_SYORI_DATE"
    Public Const C_SHT_CELL_SYORI_NAME As String = "DSP_SYORI_NM"
    Public Const C_SHT_CELL_START_DATE As String = "DSP_START_DAY"
    Public Const C_SHT_CELL_END_DATE As String = "DSP_END_DAY"
    Public Const C_SHT_CELL_SYORI_COUNT As String = "DSP_SYORI_COUNT"
    Public Const C_SHT_CELL_SYORIBI As String = "DSP_SYORIBI"
    Public Const C_SHT_CELL_TANTOCD As String = "TXT_TANTOCD"
    Public Const C_SHT_CELL_TANTONAME As String = "TXT_TANTOMEI"
    Public Const C_SHT_CELL_JYOKYO As String = "DSP_JYOKYO"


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
    Private D_PRG_VER As String = "Ver.2016.12.06"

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

    Private Property TXT_HINCD_ST As Object

    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        ImeMode = ImeMode.Off
        Call FNC_SCR_INT()
        '
        'If D_AUT Then 'オート検索
        '    Call FNC_CMD_SCH(0)
        'End If
        '
        'Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, Me.D_PRG_VER)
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

            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""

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
            If Me.CMB_処理.SelectedIndex = -1 Then
                System.Windows.Forms.MessageBox.Show(Me, "処理を選択してください。", "注意", MessageBoxButtons.OK, vbInformation)
                Exit Sub
            End If

            '出力
            FNC_CMD_SCH(0) ' Call FNC_CMD_DSP()
            '
            'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
            '
            FNC_SCR_INT()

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
        Dim D_ERR_STR As String = ""
        Dim D_TRN_FLG As Boolean = False
        Dim D_CLR_FLG As Boolean = False ' 解除処理 20170907
        D_SPC = "[SPC_CC_KI001_RPT1]"
        '
        Try
            Call Utl_Err.FNC_ERR_INT()

            Dim D_CMD_2 As SqlClient.SqlCommand = New SqlCommand

            D_CMD_2.CommandText = "SPC_CU_F101_F301_U99" & Utl_RDB.FNC_SQL_VAL(Me.TXT_SYUKA_DAY) & "," & Utl_COM.FNC_UPD_USR & "," & "'" & D_PRG_ID & "'"
            'D_CMD_2.CommandType = CommandType.Text
            '@p_day,@p_user_id,   @p_terminal,   @p_prg     
            Utl_RDB.FNC_EXC_CMD(D_CMD_2)

            '
            D_SQL = D_SPC _
                  & Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "'," & _
                    Utl_RDB.FNC_SQL_VAL(Me.TXT_SYUKA_DAY)
            Select Case CMB_処理.Value
                Case 1
                    D_SQL &= ",0"
                Case 2
                    D_SQL &= ",1"
                Case 3
                    D_SQL &= ",2"
            End Select

            '
            D_SAV_SQL = D_SQL 'CSV保存用
            '


            Using L_CON As New SqlConnection(System.Configuration.ConfigurationManager.AppSettings("RDB_CON"))
                L_CON.Open()
Retry_point:
                Dim L_RTN As DataSet = New DataSet

                Dim L_CMD As SqlCommand = L_CON.CreateCommand()
                Dim L_TRN As SqlTransaction
                Dim L_STS As Integer = 0
                '
                Dim L_ADP As SqlDataAdapter = Nothing
                ' Start a local transaction
                L_TRN = L_CON.BeginTransaction("SampleTransaction")
                D_TRN_FLG = True
                ' Must assign both transaction object and L_CON
                ' to Command object for a pending local transaction.
                'L_CMD.Connection = L_CON
                L_CMD.CommandText = D_SQL

                L_ADP = New SqlDataAdapter(L_CMD)
                L_ADP.SelectCommand.Connection = L_CON
                L_ADP.SelectCommand.Transaction = L_TRN
                L_ADP.SelectCommand.CommandTimeout = Utl_RDB.D_TIM_OUT

                Try

                    'L_ADP = New SqlDataAdapter(L_CMD)

                    L_STS = L_ADP.Fill(L_RTN)
                    If D_CLR_FLG Then
                        System.Windows.Forms.MessageBox.Show(Me, "解除しました。", "確認", MessageBoxButtons.OK, vbQuestion)
                        GoTo Tran_End_Normal
                    End If

                    ' 
                    If L_RTN Is Nothing Then
                        Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, "エラーが発生しました。")
                        STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                        Call Utl_Err.FNC_SHW_ERR(Me)
                        L_TRN.Rollback()
                        D_TRN_FLG = False
                        Exit Sub
                    End If
                    If L_RTN.Tables.Count = 0 Then
                        Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, "エラーが発生しました。")
                        STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                        Call Utl_Err.FNC_SHW_ERR(Me)
                        L_TRN.Rollback()
                        D_TRN_FLG = False

                        Exit Sub

                    End If
                    If L_RTN.Tables.Count = 1 Then

                        If Utl_COM.FNC_CNV_NUL(L_RTN.Tables(0).Rows(0)("id"), 0) = 99999 _
                            And Utl_COM.FNC_CNV_NUL(L_RTN.Tables(0).Rows(0)("row"), 0) >= 1 Then

                            If System.Windows.Forms.MessageBox.Show(Me, "会計システムデータ作成を取消していいですか?", "確認", MessageBoxButtons.OKCancel, vbQuestion) = System.Windows.Forms.DialogResult.OK Then

                                D_CLR_FLG = True
                                L_RTN.Tables.Clear()
                                L_RTN.Clear()
                                L_RTN = Nothing
                                L_TRN.Rollback()
                                L_ADP = Nothing

                                D_SQL = D_SQL & ",1"
                                L_ADP = New SqlDataAdapter(L_CMD)
                                L_ADP.SelectCommand.Connection = L_CON
                                L_ADP.SelectCommand.Transaction = L_TRN
                                L_ADP.SelectCommand.CommandTimeout = Utl_RDB.D_TIM_OUT


                                GoTo Retry_point

                            End If
                        End If


                        Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, Utl_COM.FNC_CNV_NUL(L_RTN.Tables(0).Rows(0)("message"), "エラーが発生しました。"))
                        STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                        Call Utl_Err.FNC_SHW_ERR(Me)
                        '
                        L_TRN.Rollback()
                        D_TRN_FLG = False

                        Exit Sub

                    End If

                    If L_RTN.Tables(0).Rows.Count > 0 Then

                        If Utl_COM.FNC_CNV_NUL(L_RTN.Tables(0).Rows(0)(0), 0) <> 0 Then
                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, Utl_COM.FNC_CNV_NUL(L_RTN.Tables(0).Rows(0)("message"), "エラーが発生しました。"))
                            STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                            Call Utl_Err.FNC_SHW_ERR(Me)
                            D_ERR_STR = "_ERR"

                            'Exit Sub
                            L_TRN.Rollback()
                            D_TRN_FLG = False

                        End If

                    End If

                    Dim D_RET_TBL_1 As DataTable = L_RTN.Tables(1)
                    If D_RET_TBL_1.Rows.Count > 0 Then

                        If FNC_SAV_CSV("", D_RET_TBL_1, "会計インターフェース_" & CMB_処理.Text.Substring(3, CMB_処理.Text.IndexOf("(") - 3).Trim & "_" & Me.TXT_SYUKA_DAY.Text.Replace("/", "") & D_ERR_STR & ".csv") = False Then

                            L_TRN.Rollback()
                            D_TRN_FLG = False
                            Exit Try
                        End If

                    End If
Tran_End_Normal:
                    ' Attempt to commit the transaction.
                    If D_TRN_FLG = True Then
                        L_TRN.Commit()
                        D_TRN_FLG = False
                    End If

                    'Console.WriteLine("Both records are written to database.")

                Catch ex As Exception
                    Call Utl_COM.FNC_ERR_RTN(ex, P1)
                    Try
                        If D_TRN_FLG = True Then
                            L_TRN.Rollback()
                        End If

                    Catch ex2 As Exception
                        'Call Utl_COM.FNC_ERR_RTN(ex2, P1)
                    End Try
                End Try
            End Using


            'データ取得
            'Dim D_RET_SET As DataSet = Common.Utl_RDB.FNC_GET_DAT(D_SQL)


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
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv") As Boolean
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        FNC_SAV_CSV = False
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                'MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MessageBox.Show("対象データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            '実際部分と照合して書く
            D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                '
                D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                'D_DAT_HED = ""
                'For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                '    D_DAT_HED &= """" & D_RPT_TBL.Columns(I).Caption & ""","
                'Next
                ',を除く
                'D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '

                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                        If D_RPT_TBL.Columns(J).ColumnName = "摘要" Then
                            'D_DAT_DTL &= """" & StrConv(Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """"""), VbStrConv.Wide) & ""","
                            D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
                        ElseIf D_RPT_TBL.Columns(J).ColumnName = "DUMMY1" Or D_RPT_TBL.Columns(J).ColumnName = "DUMMY2" Then
                            D_DAT_DTL &= Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ","
                        Else
                            Select Case D_RPT_TBL.Columns(J).DataType.Name
                                Case "Byte", "Int16", "Int32", "Int64", "SByte", "UInt16", "UInt32", "UInt64", "Decimal", "Double", "Single"
                                    D_DAT_DTL &= Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J), "0") & ","
                                Case "DateTime", "TimeSpan"
                                    If IsDBNull(D_RPT_TBL.Rows(I).Item(J)) OrElse IsNothing(D_RPT_TBL.Rows(I).Item(J)) Then
                                        D_DAT_DTL &= """"","
                                    Else
                                        D_DAT_DTL &= """" & Format(D_RPT_TBL.Rows(I).Item(J), "yyyy/MM/dd") & ""","
                                    End If
                                Case "Byte[]"
                                    '空で出力
                                    D_DAT_DTL &= """"","
                                Case Else
                                    If IsDBNull(D_RPT_TBL.Rows(I).Item(J)) OrElse Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J), "") = "" Then
                                        D_DAT_DTL &= ","
                                    Else
                                        D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
                                    End If


                            End Select
                        End If

                    Next J
                    '
                    D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
                Next I
                '
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
                '
                OP1 = D_SAV_DLG.FileName.Trim
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FNC_SAV_CSV = True
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            If Not IsNothing(D_STM_WIT) Then
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
            End If
            If Not IsNothing(D_RPT_TBL) Then
                D_RPT_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Function
    End Function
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

                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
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
            Me.SuspendLayout()
            '
            'Call FNC_MRS_INT()
            SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
                With D_DAT_TBL.Tables(0).Rows(D_IDX)

                    SHT_明細.Rows(D_IDX).Cells(C_SHT_DSP_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("NO"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_SYORI_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("処理区分"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_START_DATE).Value = Utl_COM.FNC_CNV_NUL(.Item("開始年月日"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_END_DATE).Value = Utl_COM.FNC_CNV_NUL(.Item("終了年月日"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_SYORI_COUNT).Value = Utl_COM.FNC_CNV_NUL(.Item("件数"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_SYORIBI).Value = Utl_COM.FNC_CNV_NUL(.Item("処理日"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_TANTOCD).Value = Utl_COM.FNC_CNV_NUL(.Item("処理担当者"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_TANTONAME).Value = Utl_COM.FNC_CNV_NUL(.Item("処理担当者名"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_SYORI_DATE).Value = Utl_COM.FNC_CNV_NUL(.Item("処理年月日"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_SHT_CELL_JYOKYO).Value = Utl_COM.FNC_CNV_NUL(.Item("処理状況"), "")

                End With
            Next
            '
            'Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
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
#Region "Processing Code"


    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            'Call Common.Utl_COM.FNC_TXT_CLR(Me)
            '
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "会計システムデータ作成")
            'Common.Utl_COM.FNC_PRM_LOD(Me, 1, Name & "_" & Name, D_PRG_VER)

            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '
            '[SPC_CC_S201_F01]()

            '-------------------------------------------
            '  処理日の月末
            '-------------------------------------------
            '指定しないのでコメントアウト
            Dim L_WK_DATE As Date = UTL_MST.FNC_REF_S001_901()
            L_WK_DATE = L_WK_DATE.AddMonths(1)
            Me.TXT_SYUKA_DAY.Value = Date.Parse(L_WK_DATE.Year.ToString & "/" & L_WK_DATE.Month.ToString & "/01").AddDays(-1)

            '-------------------------------------------


            D_SQL = "[SPC_CC_KI001_REF1]"
            '
            D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            Dim D_DAT_CNT As Integer = Me.D_DAT_TBL.Tables.Count
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
            End If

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

        'RemoveHandler TXT_HINCD_ST.GotFocus, AddressOf Me.TXT_GotFocus
        'RemoveHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus
        'RemoveHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
        'RemoveHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
        'RemoveHandler TXT_NAME.GotFocus, AddressOf Me.TXT_GotFocus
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

        'AddHandler TXT_HINCD_ST.GotFocus, AddressOf Me.TXT_GotFocus
        'AddHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus
        'AddHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
        'AddHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
        'AddHandler TXT_NAME.GotFocus, AddressOf Me.TXT_GotFocus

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

    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID

End Class