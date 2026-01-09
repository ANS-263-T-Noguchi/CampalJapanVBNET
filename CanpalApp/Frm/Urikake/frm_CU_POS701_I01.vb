Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
'****************************************************************************************************
'*
'* Summary         : 請求締更新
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
''' 請求締更新
''' </summary>
''' <remarks></remarks>
Public Class frm_CU_POS701_I01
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
        CEL_TXT_ORDER_HIKI_TURN
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CU_POS701_I01"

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
    Private D_PRG_VER As String = "Ver.2019.04.09"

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
    Const SHT_明細_DSP_TORI_DATE As String = "DSP_TORI_DATE"
    Const SHT_明細_DSP_TANMATSU_NO As String = "DSP_TANMATSU_NO"
    Const SHT_明細_DSP_TOKUI_NAME As String = "DSP_TOKUI_NAME"
    Const SHT_明細_DSP_RECEIPT_CNT As String = "DSP_RECEIPT_CNT"
    Const SHT_明細_DSP_SALES_CNT As String = "DSP_SALES_CNT"
    Const SHT_明細_DSP_NEBIKI_CNT As String = "DSP_NEBIKI_CNT"
    Const SHT_明細_DSP_YOYAKU_CNT As String = "DSP_YOYAKU_CNT"
    Const SHT_明細_DSP_ERR_CNT As String = "DSP_ERR_CNT"
    Const SHT_明細_CHK_CSV_OUT As String = "CHK_CSV_OUT"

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
    Public Property D_PRC_KBN As Integer = 1 ' 1:売掛更新 2:買掛更新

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

            '権限区分呼出
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If

            Call FNC_PRG_INT()
            Call Utl_COM.AddCommonEvent(Me)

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

        End Try

EXIT_SUB:
        Exit Sub
    End Sub

    Public Sub TXT_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Me.Refresh()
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

            Select Case sender.Name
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
            
            Select Case e.CellName

                Case Else
                    GoTo EXIT_SUB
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
            'Call FNC_DSP_LST()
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
            'Call FNC_PGE_MOD()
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
            'Call FNC_PGE_MOD()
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
            'Call FNC_PGE_MOD()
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
            Call FNC_PGE_MOD()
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
            ' 検索
            'FNC_CMD_SCH(0)
            Call FNC_CMD_EXC()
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
            'Call FNC_CMD_EXC()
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
            Call FNC_KEY_REF(0)

            Me.TXT_TORI_DAY_FR.Value = DateAdd(DateInterval.Day, -1, Now())
            Me.TXT_TORI_DAY_TO.Value = DateAdd(DateInterval.Day, -1, Now())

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

    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()

        Call SUB_RMV_EVT()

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

            '--------------------------------------------------------
            ' 初期値を設定
            '--------------------------------------------------------
            ' 処理日
            '--------------------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_YYYYMM = UTL_MST.FNC_REF_S001_901()

            FNC_KEY_REF(0)

            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            TXT_TORI_DAY_FR.Value = Today()
            TXT_TORI_DAY_TO.Value = Today()

            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0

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
            'Call SUB_SHT_CLR(SHT_明細)
            'SHT_明細.RowCount = 0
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

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally

        End Try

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

        Try
            '------------------------------------------------------------------
            ' エラー初期化
            '------------------------------------------------------------------
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()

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
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer)
        Dim D_SQL As String = String.Empty
        Dim D_DAT_CNT As Integer = 0

        Try
            'D_SQL = "SPC_CU_F701_I01 " _
            '          & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_FR) _
            '    & "," & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_TO) _
            '    & "," & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD)

            ''データ取得
            'Dim D_RET_TBL As DataTable = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            'Dim D_CRE_DAT As String = Now.ToString("yyyyMMddhhmmss")

            'D_DAT_TBL = Common.Utl_RDB.FNC_GET_DAT(D_SQL)

            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
            Else
                Call FNC_LST_NOT()
                TXT_TORI_DAY_FR.Focus()
            End If

        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call Common.Utl_COM.P_FRM_WIT.Hide()
        End Try

EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_IMP_KEY As System.Text.StringBuilder = New System.Text.StringBuilder()

        Try
            ' メッセージ はい/いいえ
            If MsgBox("POS連携エラーをCSV出力します。よろしいですか？", 292, "POSエラー出力") <> 6 Then GoTo EXIT_FUNCTION

            ' クエリ作成
            D_SQL = "SPC_CU_F701_R01 " _
                      & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_FR) _
                & "," & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_TO) _
                & "," & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD)

            'データ取得
            Dim D_RET_TBL As DataTable = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            Dim D_CRE_DAT As String = Now.ToString("yyyyMMddhhmmss")

            If UTL_RPT.FNC_SAV_CSV2(D_SQL, D_RET_TBL, "POS連携エラー" & D_CRE_DAT) Then

            End If

            D_RTN = True

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            D_RTN = False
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
            'Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
            'Call Common.Utl_COM.P_FRM_WIT.show()
            ''
            'D_SQL = FNC_CMD_SQL(P1)
            ''
            'D_DAT_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            'D_DAT_CNT = Me.D_DAT_TBL.Tables.Count

            'If D_DAT_CNT <> 0 Then
            '    Call FNC_LST_SET()
            'Else
            '    Call FNC_LST_NOT()
            'End If

            ''KEYを保存
            'Call SUB_KEY_ADD()

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        Finally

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

        Try

            'D_SQL = "SPC_CU_F701_I01 " _
            '          & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_FR) _
            '    & "," & Utl_RDB.FNC_SQL_VAL(TXT_TORI_DAY_TO) _
            '    & "," & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD)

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

            'SHT_明細.SuspendLayout()

            'SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            'For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
            '    With D_DAT_TBL.Tables(0).Rows(D_IDX)

            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("NO"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_TORI_DATE).Value = Utl_COM.FNC_CNV_NUL(.Item("取引日"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_TANMATSU_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("端末CD"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_TOKUI_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("得意先"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_RECEIPT_CNT).Value = Utl_COM.FNC_CNV_NUL(.Item("レシート枚数"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_SALES_CNT).Value = Utl_COM.FNC_CNV_NUL(.Item("売上伝票数"), Nothing)

            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_NEBIKI_CNT).Value = Utl_COM.FNC_CNV_NUL(.Item("値引伝票数"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_YOYAKU_CNT).Value = Utl_COM.FNC_CNV_NUL(.Item("予約返品数"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_DSP_ERR_CNT).Value = Utl_COM.FNC_CNV_NUL(.Item("エラー数"), Nothing)
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_CHK_CSV_OUT).Value = False
            '        SHT_明細.Rows(D_IDX).Cells(SHT_明細_CHK_CSV_OUT).Tag = Utl_COM.FNC_CNV_NUL(.Item("IMPORT_NO"), Nothing)
            '    End With
            'Next

            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally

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

            Call FNC_MRS_INT()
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
        Dim D_DAT_UPD_FLG As Boolean = False
        '
        Try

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

        Try
            FNC_KEY.KeySets(D_ACT_KEY)(4).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(D_ACT_KEY)(5).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(D_ACT_KEY)(6).Enabled = D_FNC_NEX
            FNC_KEY.KeySets(D_ACT_KEY)(7).Enabled = D_FNC_NEX
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        Exit Sub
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