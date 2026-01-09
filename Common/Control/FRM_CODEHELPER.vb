Imports System.Windows.Forms

Public Class FRM_CODEHELPER
    ''' <summary>
    ''' タイトル
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property TITLE As String
    ''' <summary>
    ''' 参照INDEX
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property D_IDX As Integer
    ''' <summary>
    ''' カラム名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property D_COL As String()
    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT_TBL As New DataTable()
    ''' <summary>
    ''' ストアドプロシージャ名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property D_SPC As String     '= "SPC_KS_F101_F201 "
    ''' <summary>
    ''' パラメータ
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property D_SPD_PRM As SqlClient.SqlParameter()

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Initialize()
            Call Utl_COM.AddCommonEvent(Me)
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

    Private Sub Frm_Close(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        Try
            Call FNC_PRG_END()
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

    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        '
        ImeMode = System.Windows.Forms.ImeMode.Off
        Call FNC_SCR_INT()
        'オート検索
        Call FNC_CMD_SCH()
        '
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
            'Call FNC_SAV_DGD(DGD_VIW, Owner.Name & "_" & Name)
            '
            Call Utl_Err.FNC_ERR_INT()
            Call Utl_RDB.FNC_DPS_TBL(D_DAT_TBL)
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
    Private Sub FNC_SCR_INT()
        Try
            '
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, TITLE)
            '

            FNC_KEY.KeySets(0).Item(9).Enabled = False
            FNC_KEY.KeySets(0).Item(10).Enabled = False
            FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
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
    Private Sub FNC_CMD_SCH()
        Dim D_SQL As String = ""
        '
        Try
            '
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_GET_CLR
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_WIT
            '
            D_SQL = D_SPC

            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_FND_DAT)
            Call Utl_COM.P_FRM_WIT.show()



            Dim cmd As System.Data.SqlClient.SqlCommand

            cmd = New System.Data.SqlClient.SqlCommand(D_SQL)
            cmd.CommandType = CommandType.StoredProcedure



            cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@RETURN_VALUE", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.ReturnValue, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
            If Not D_SPD_PRM Is Nothing Then
                For Each L_PRM As SqlClient.SqlParameter In D_SPD_PRM
                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter(L_PRM.ParameterName, L_PRM.Value))
                Next

            End If

            cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@STATUS", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
            cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ERROR", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
            cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ROWCOUNT", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
            cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@MESSAGE", System.Data.SqlDbType.VarChar, 80, System.Data.ParameterDirection.Output, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))

            Dim ds As DataSet = Utl_RDB.FNC_EXC_CMD(cmd)

            ''
            D_DAT_TBL = ds.Tables(0)
            '
            If D_DAT_TBL.Rows.Count > 0 Then
                Call FNC_LST_SET()
            Else
                Call FNC_LST_NOT()
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call Utl_COM.P_FRM_WIT.Hide()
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
            '表示設定
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_NOT_CLR
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_NOT
            '
            'リスト設定
            LST_VIW.Clear()
            D_DAT_TBL.Clear()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' ListView セット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_SET()
        Try
            '表示設定
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_GET_CLR
            '
            'リスト設定
            Call Utl_COM.FNC_CNF_LST(D_DAT_TBL, LST_VIW)
            '
            LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Rows.Count) & " 件"

            Dim L_IDX As Integer = 1
            For Each L_ITM As String In D_COL
                If LST_VIW.Columns.Count < L_IDX Then
                    Exit For
                End If
                If D_DAT_TBL.Columns.Count < L_IDX Then
                    Exit For
                End If
                If Not L_ITM Is Nothing Then
                    LST_VIW.Columns(L_IDX).Text = L_ITM
                End If
                L_IDX += 1
            Next

            'Utl_COM.FNC_PRM_SAV(Me, 1, Owner.Name & "_" & Name, D_PRG_VER)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            '表示設定
            LBL_LST_MSG.ForeColor = CNS_COM.C_LST_NTL_CLR
            LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_NUT
            LST_VIW.Clear()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' 項目参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DSP_LST()
        Dim D_FRM As Form = Nothing
        '
        Try
            'STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                '    '
                '
                'Case Me.TXT_入庫場所CD.Name
                '    D_FRM = New frm_KC_M005_F01(D_RCV_LST_IDX.TXT_STOCK_BACD, "SPC_KC_M005_F301 999,1,", True)


                'Case Me.TXT_商品CD.Name
                '    D_SQL = "EXECUTE SPC_M101_FND " & Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_KC_M101_F01(D_RCV_LST_IDX.TXT_HNCD, D_SQL, False, Me.Name, 0)
                '    'GoTo EXIT_SUB
                '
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
#Region "Event Code (Function Key)"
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
    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
        Dim D_CTL As System.Windows.Forms.Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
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

    ''' <summary>
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN()
        Dim D_FND_IDX As Integer = 0
        '
        Try
            'If TXT_入庫場所CD.Text.Equals("") Then
            '    MessageBox.Show("倉庫を入力してください。", "確認", MessageBoxButtons.OK)
            '    TXT_入庫場所CD.Focus()
            '    GoTo EXIT_SUB
            'Else

            'If TXT_入庫場所CD.Text.Equals(D_SOUKO) Then
            If Not IsNothing(LST_VIW.FocusedItem) Then
                D_FND_IDX = LST_VIW.FocusedItem.Index
                '
                CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL.Rows(D_FND_IDX))
                Me.Close()
                '
            End If
            '    Else
            '    MessageBox.Show("参照入庫番号は自身の倉庫区分と違う為、明細参照は不可能です。", "確認", MessageBoxButtons.OK)
            'End If
            'End If

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            D_DAT_TBL.Clear()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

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
        Exit Sub
    End Sub

    ''' <summary>
    ''' F2 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F02()
        Try
            LST_VIW.Focus()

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
            Call FNC_LST_CLR()
            Utl_COM.FNC_TXT_CLR(Me)
           Call Utl_COM.FNC_TITLE(DSP_TITLE, "入庫検索")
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
            'Utl_COM.FNC_TXT_CLR(Me)
            '
            Call SUB_DSP_LST()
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
    Public Sub FNC_F09()
        Try
            ' 
            Call FNC_LST_RTN()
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
    Public Sub FNC_F10()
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
    ''' F10 処理
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_F11()
        Try
            'Call UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, "入庫検索")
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
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


    Private Sub LST_SearchResult_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles LST_VIW.DoubleClick
        Try
            Call FNC_LST_RTN()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub LST_SearchResult_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles LST_VIW.KeyDown
        Try
            If e.KeyCode.Equals(Keys.Enter) Then
                Call FNC_LST_RTN()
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
    ''' Constructor
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">ストアドプロシージャ</param>
    ''' <param name="P3">タイトル</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, ByVal P3 As String)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            TITLE = P3
            D_COL = New String() {"ｺｰﾄﾞ", "名前"}
            '
            ' フォーカスイベント
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">ストアドプロシージャ</param>
    ''' <param name="P3">カラム名</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, p3 As String, p4() As String)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            TITLE = p3

            D_COL = p4
            '
            ' フォーカスイベント
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">ストアドプロシージャ</param>
    ''' <param name="P3">タイトル</param>
    ''' <param name="P4">カラム名</param>
    ''' <param name="P5">パラメータ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, p3 As String, p4() As String, p5 As SqlClient.SqlParameterCollection)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            TITLE = p3

            D_COL = p4
            ReDim D_SPD_PRM(0)
            For L_IDX As Integer = 0 To p5.Count - 1
                Select Case p5(L_IDX).ParameterName
                    Case "@RETURN_VALUE"
                    Case "@STATUS"
                    Case "@ERROR"
                    Case "@ROWCOUNT"
                    Case "@MESSAGE"
                    Case Else
                        If D_SPD_PRM.Length > 1 Then
                            ReDim Preserve D_SPD_PRM(D_SPD_PRM.Length)
                        End If
                        D_SPD_PRM(D_SPD_PRM.Length - 1) = p5(L_IDX)
                End Select

            Next
            '
            ' フォーカスイベント
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">ストアドプロシージャ</param>
    ''' <param name="P3">タイトル</param>
    ''' <param name="P4">カラム名</param>
    ''' <param name="P5">パラメータ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, p3 As String, p4() As String, p5 As SqlClient.SqlParameter())
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            TITLE = p3

            D_COL = p4
            D_SPD_PRM = p5
            '
            ' フォーカスイベント
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="P1">参照インデｯクス</param>
    ''' <param name="P2">ストアドプロシージャ</param>
    ''' <param name="P3">タイトル</param>
    ''' <param name="P4">パラメータ</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, p3 As String, p4 As SqlClient.SqlParameterCollection)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            TITLE = p3
            ReDim D_SPD_PRM(0)
            For L_IDX As Integer = 0 To p4.Count - 1
                Select Case p4(L_IDX).ParameterName
                    Case "@RETURN_VALUE"
                    Case "@STATUS"
                    Case "@ERROR"
                    Case "@ROWCOUNT"
                    Case "@MESSAGE"
                    Case Else
                        If D_SPD_PRM.Length > 1 Then
                            ReDim Preserve D_SPD_PRM(D_SPD_PRM.Length)
                        End If
                        D_SPD_PRM(D_SPD_PRM.Length - 1) = p4(L_IDX)
                End Select

            Next

            '
            ' フォーカスイベント
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

End Class