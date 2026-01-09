'****************************************************************************************************
'*
'* Summary         : 在庫評価単価マスタメンテナンス
'*
'* Create Date     : 2016/05/23
'* Author          : m.Togashi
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
Imports GrapeCity.Win.MultiRow
Imports Common

''' <summary>
''' 原価マスタメンテナンス
''' </summary>
''' <remarks></remarks>
Public Class frm_CK_F401_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn
#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        TXT_THE_DAY
        TXT_MLT_CLC
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CK_F401_I01"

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
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT_TBL_MLT As New DataTable()
    Private D_DAT_TBL As New DataSet()

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.09.04"

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '
        Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_SCR_CAL)
        Common.Utl_COM.P_FRM_WIT.show()
        '
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        Try
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text += Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"

            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If
            '----------------------------------------------

            Call FNC_PRG_INT()
            Call Common.Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Common.Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (individual)"

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    TXT_HINCD.Leave, _
    TXT_SIZE.Leave, _
    TXT_COLOR.Leave, _
    TXT_THE_DAY.Leave

        Try
            Select Case sender.Name
                Case "TXT_HINCD", "TXT_SIZE", "TXT_COLOR", "TXT_THE_DAY"
                    Call FNC_REF_101()
                    Call FNC_KEY_REF()
                    Call FNC_REF_HIS()
                    'Call FNC_REF_JOU()
                    '
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
                Case Keys.F10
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
            Call FNC_SET_MOD("A")
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_SET_MOD("U")
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_SET_MOD("D")
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            'Call FNC_MOV_REF("F")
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
            'Call FNC_MOV_REF("P")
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
            'Call FNC_MOV_REF("N")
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
            'Call FNC_MOV_REF("L")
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call FNC_DSP_FND()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            If D_MOD.Equals("M") Then
                Me.Close()
            Else
                Call FNC_SET_MOD("M")
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Event Code (MultiRow)"

    ''' <summary>
    ''' CellContent Click
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SHT_CellContentClick(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs) Handles SHT.CellContentDoubleClick
        Dim D_Code As String = ""
        '
        Try
            If e.RowIndex > -1 Then
                '
                TXT_THE_DAY.Value = SHT.Rows(e.RowIndex).Item("DSP_THE_DAY").Value
                TXT_AVERAGE_UNIT_PRICE.Value = SHT.Rows(e.RowIndex).Item("DSP_AVERAGE_UNIT_PRICE").Value
                TXT_BIKO.Text = SHT.Rows(e.RowIndex).Item("DSP_BIKO").Value
                '
                D_SQL = "EXECUTE SPC_CK_F401_INQ1 " & _
                        Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_THE_DAY)
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If D_TBL.Rows.Count > 0 Then
                    Call Ctl_USR_IFO.FNC_SET_IFO(D_TBL, 0)
                End If
                '
                TXT_AVERAGE_UNIT_PRICE.Focus()

                '
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Processing Code"

    ''' <summary>
    ''' プログラム初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_INT()
        Dim I As Integer = 0
        '
        Try
            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
            '
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
            '
            Call Common.Utl_Err.FNC_FID_INT()
            ImeMode = ImeMode.Off
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            TXT_HINCD.Focus()
            Call Common.Utl_COM.FNC_SCR_CLR(Me)
            Call FNC_SCR_INT()
            Call FNC_SET_MOD("M")
            'Ime1.SetReadingStringOutput(TXT_得意先名, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_得意先カナ, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>F
    Private Sub FNC_SCR_INT()
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            SHT.DataSource = Nothing
            SHT.RowCount = 0
            '
            Call Common.Utl_COM.FNC_TXT_CLR(Me)
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, " 原価マスタ")
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '
            DSP_TITLE.ForeColor = Color.White
            PNL_Header.BackColor = Color.FromArgb(CType(208, Byte), CType(163, Byte), CType(106, Byte))
            '
            SHT.DataSource = Nothing
            SHT.RowCount = 0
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
        Dim I As Integer = 0
        '
        Try
            D_MOD = P1
            '
            Call Common.Utl_Err.FNC_ERR_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD(P1)
            '
            'モード別処理
            Select Case P1
                Case "A"
                    'Call FNC_SCR_INT()
                    FNC_KEY.KeySets(0).Item(0).Enabled = False
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = False
                    'FNC_KEY.KeySets(0).Item(5).Enabled = False
                    'FNC_KEY.KeySets(0).Item(6).Enabled = False
                    'FNC_KEY.KeySets(0).Item(7).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = False
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                Case "U"
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_REG
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                Case "D"
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = False
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = True
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Text = Common.CNS_COM.C_BTN_MSG_EXC
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
                    '
                Case "M"
                    Call FNC_SCR_INT()
                    FNC_KEY.KeySets(0).Item(0).Enabled = True
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                    FNC_KEY.KeySets(0).Item(2).Enabled = True
                    'FNC_KEY.KeySets(0).Item(4).Enabled = True
                    'FNC_KEY.KeySets(0).Item(5).Enabled = True
                    'FNC_KEY.KeySets(0).Item(6).Enabled = True
                    'FNC_KEY.KeySets(0).Item(7).Enabled = True
                    FNC_KEY.KeySets(0).Item(8).Enabled = False
                    'FNC_KEY.KeySets(0).Item(10).Enabled = True
                    FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_MUE
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select

            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '----------------------------------------------
            '
            TXT_HINCD.Focus()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            Call Common.Utl_Err.FNC_ERR_INT()
            Call Common.Utl_RDB.FNC_DPS_TBL(D_TBL)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Common.Utl_Err.FNC_ERR_INT()
            '
            '商品CD
            If TXT_HINCD.Text.Trim.Equals("") _
                OrElse TXT_HINCD.Text().Trim().Equals("") Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
            '
            '在庫評価単価
            If IsNothing(TXT_AVERAGE_UNIT_PRICE.Value) AndAlso Not D_MOD.Equals("D") Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_AVERAGE_UNIT_PRICE, LBL_AVERAGE_UNIT_PRICE, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
            '適用開始日
            If IsNothing(TXT_THE_DAY.Value) Then
                Call Common.Utl_Err.FNC_ERR_ADD(TXT_THE_DAY, LBL_THE_DAY, Common.CNS_COM.C_MSG_MST_INP)
                STT_MSG.Panels(1).Text = ""
                D_RTN = False
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = Nothing
        Dim I As Integer = 0
        Dim D_ZIPCD As String = ""
        '
        Try
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = Common.CNS_COM.C_ERR_WID
                Call Common.Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
            If D_MOD.Equals("A") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("U") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("D") Then
                D_MSG_RTN = MessageBox.Show(Common.CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End If
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            'If Not D_MOD.Equals("D") Then
            '更新
            D_SQL = "SPC_CK_F401_ACT1 " & _
                    Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_MOD & "'," & _
                    "'" & D_PRG_ID & "'," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_THE_DAY) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_AVERAGE_UNIT_PRICE) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(TXT_BIKO)
            'Else
            ''削除
            'D_SQL = "SPC_CC_M902_ACT2 " & _
            '        Common.Utl_COM.FNC_UPD_USR & "," & _
            '        "'" & D_PRG_ID & "'," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
            '        Common.Utl_RDB.FNC_SQL_VAL(TXT_KBN)
            'End If
            '
            D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            'エラーチェック
            If Common.Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                Call Common.Utl_Err.FNC_ERR_INT()
                's
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        '
                        Case 9999
                            Call Common.Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            '
                        Case 101
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, D_TBL.Rows(I).Item("message"))
                            TXT_HINCD.Focus()
                            '
                        Case 201
                            Call Common.Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, D_TBL.Rows(I).Item("message"))
                            TXT_THE_DAY.Focus()
                            '    '
                    End Select
                Next I
                '
                STT_MSG.Panels(0).Width = Common.CNS_COM.C_ERR_WID
                Call Common.Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '正常終了
            If D_MOD.Equals("A") Then
                'Call FNC_SCR_INT()
                Call FNC_REF_HIS()
                '
                TXT_THE_DAY.Value = Nothing
                TXT_AVERAGE_UNIT_PRICE.Value = Nothing
                TXT_BIKO.Text = ""
                '
                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    D_KEY(I) = ""
                Next I
                '
            ElseIf D_MOD.Equals("U") Then
                '
                For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                    D_KEY(I) = ""
                Next I
                '
                'Call FNC_KEY_REF() '20160904
                Call FNC_REF_HIS()

                TXT_THE_DAY.Value = Nothing                     '20160904
                TXT_AVERAGE_UNIT_PRICE.Value = Nothing          '20160904
                TXT_BIKO.Text = ""                              '20160904

                '
            ElseIf D_MOD.Equals("D") Then
                'Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                'Call Ctl_USR_IFO.FNC_DEL_IFO()
                'Call FNC_SCR_INT()
                '
                TXT_THE_DAY.Value = Nothing
                TXT_AVERAGE_UNIT_PRICE.Value = Nothing
                TXT_BIKO.Text = ""
                '
            End If
            '
            If D_MOD <> "A" Then
                MessageBox.Show(Common.CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
            STT_MSG.Panels(1).Text = Common.CNS_COM.C_MSG_CMD_CPT
            '
            'If D_MOD <> "A" Then
            '    TXT_HINCD.Focus()
            '    TXT_HINCD.SelectAll()
            'Else
            TXT_THE_DAY.Focus()
            TXT_THE_DAY.SelectAll()
            'End If
            '
            D_RTN = True
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            D_TBL.Clear()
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
    Private Sub FNC_DSP_LST()
        Dim D_FRM As Form = Nothing
        's
        Try
            STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                '
                Case "TXT_THE_DAY"
                    Call FNC_DSP_FND()
                    GoTo EXIT_SUB
                    '
                Case "TXT_HINCD", "TXT_SIZE", "TXT_COLOR"
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
                    '
                    '
                Case Else
                    STT_MSG.Panels(1).Text = Common.CNS_COM.C_MSG_NOT_LST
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
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_FND()
        Dim D_FRM As frm_CK_F401_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CK_F401_FND1 " & _
                    Common.Utl_COM.FNC_UPD_USR & ","
            D_FRM = New frm_CK_F401_F01(D_RCV_LST_IDX.TXT_THE_DAY, D_SQL, False, Me.Name)
            '
            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
                '
                Case D_RCV_LST_IDX.TXT_THE_DAY
                    TXT_HINCD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    TXT_THE_DAY.Value = Common.Utl_COM.FNC_CNV_DTE(P2.Item("適用開始日"))
                    '
                    For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                        D_KEY(I) = ""
                    Next I
                    '
                    Call FNC_KEY_REF()
                    Call FNC_REF_101()
                    Call FNC_REF_HIS()
                    'Call FNC_REF_JOU()
                    '
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    '
                Case D_RCV_LST_IDX.TXT_MLT_CLC  '履歴をクリック
                    TXT_THE_DAY.Value = Common.Utl_COM.FNC_CNV_NUL(P2.Item("THE_DAY"), Nothing)
                    Common.Utl_COM.FNC_SET_NUM(TXT_AVERAGE_UNIT_PRICE, Common.Utl_COM.FNC_CNV_NUL(P2.Item("AVERAGE_UNIT_PRICE"), Nothing))
                    TXT_BIKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("BIKO"), "")
                    '
                    '
            End Select
            '
            Call FNC_REF_101()
            Call FNC_REF_HIS()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        '
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '    
            If P1.Rows.Count > 0 Then
                Common.Utl_COM.FNC_SET_NUM(TXT_AVERAGE_UNIT_PRICE, Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("AVERAGE_UNIT_PRICE"), Nothing))
                TXT_BIKO.Text = Common.Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Item("BIKO"), "")
                '
                Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                '
                If D_MOD.Equals("M") Then
                    'FNC_KEY.KeySets(0).Item(1).Enabled = True
                End If
                '
                Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                '
            Else
                'データなし
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("対象となるデータは存在しません。", "確認", MessageBoxButtons.OK)
                End If
                '
                'Call FNC_SCR_INT()
                'TXT_HINCD.Text = D_KEY(D_RCV_LST_IDX.TXT_HINCD)
            End If
            '
            D_KEY(D_RCV_LST_IDX.TXT_HINCD) = TXT_HINCD.Text
            D_KEY(D_RCV_LST_IDX.TXT_SIZE) = TXT_SIZE.Text
            D_KEY(D_RCV_LST_IDX.TXT_COLOR) = TXT_COLOR.Text
            D_KEY(D_RCV_LST_IDX.TXT_THE_DAY) = TXT_THE_DAY.Value
            'TXT_HINCD.Focus()
            'TXT_HINCD.SelectAll()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_REF()
        Try
            If (Not TXT_HINCD.Text() = (D_KEY(D_RCV_LST_IDX.TXT_HINCD)) _
                OrElse Not TXT_SIZE.Text() = (D_KEY(D_RCV_LST_IDX.TXT_SIZE)) _
                OrElse Not TXT_COLOR.Text() = (D_KEY(D_RCV_LST_IDX.TXT_COLOR)) _
                OrElse Not TXT_THE_DAY.Value = (IIf(D_KEY(D_RCV_LST_IDX.TXT_THE_DAY) = "", TXT_THE_DAY.Value, D_KEY(D_RCV_LST_IDX.TXT_THE_DAY)))) _
                AndAlso (Not TXT_HINCD.Text.Equals("")) _
                AndAlso (Not IsNothing(TXT_THE_DAY.Value)) Then
                '
                D_SQL = "EXECUTE SPC_CK_F401_INQ1 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_THE_DAY)
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                Call FNC_SET_DAT(D_TBL, 0)
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：更新履歴)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_HIS()
        Try
            If (Not TXT_HINCD.Text.Equals("")) Then
                D_SQL = "EXECUTE SPC_CK_F401_INQ2 " & _
                         Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                         Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
                '
                D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                D_DAT_TBL_MLT = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
                SHT.DataSource = D_DAT_TBL_MLT
                '
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>s
    ''' 項目参照(対象項目名：商品名、サイズ名、色名)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_REF_101()
        Try
            D_SQL = "SPC_CC_M101_INQ2 " & _
                            Common.Utl_COM.FNC_UPD_USR & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(0)
            '
            D_TBL = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            If D_TBL.Rows.Count > 0 Then
                '
                With D_TBL.Rows(0)
                    DSP_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                    DSP_SIZE_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                    DSP_COLOR_NAME.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")
                End With
                '
            Else
                'MsgBox("その請求先は存在しません！", vbExclamation, "確　認")
                '
                DSP_NAME.Text = ""
                DSP_SIZE_NAME.Text = ""
                DSP_COLOR_NAME.Text = ""
                '
                'TXT_請求先CD.Focus()
                'TXT_請求先CD.SelectAll()
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN()
        Dim D_FND_IDX As Integer = 0
        '
        Try
            If Not IsNothing(SHT.SelectedRows) Then
                For Each selectedRow As Row In Me.SHT.SelectedRows
                    D_FND_IDX = selectedRow.Index
                Next
                '
                '行が0のときは処理をしない
                If D_DAT_TBL_MLT.Rows.Count > 0 Then
                    'CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL_MLT.Rows(D_FND_IDX))
                    Call FNC_RCV_LST(D_RCV_LST_IDX.TXT_MLT_CLC, D_DAT_TBL_MLT.Rows(D_FND_IDX))
                    'Me.Close()
                End If
                '
            End If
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

#End Region
#Region "インターフェース"
    Public Property ADD_FLG As Boolean Implements Common.intKenKbn.ADD_FLG

    Public Property DEL_FLG As Boolean Implements Common.intKenKbn.DEL_FLG

    Public Property INQ_FLG As Boolean Implements Common.intKenKbn.INQ_FLG

    Public Property USE_FLG As Boolean Implements Common.intKenKbn.USE_FLG

    Public Property FIRST_CTRL As Control Implements Common.IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID

    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
#End Region

End Class