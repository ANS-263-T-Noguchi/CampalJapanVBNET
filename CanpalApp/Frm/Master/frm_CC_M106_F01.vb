'****************************************************************************************************
'*
'* Summary         : 販売単価(得意先・商品別)マスタ検索
'*
'* Create Date     : 2016/10/18
'* Author          : A263
'*
'* Last Update     : 
'* Updater         : 
'* Updated Contents: 
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
Imports Common

'****************************************************************************************************

''' <summary>
''' 販売単価(得意先・商品別)マスタ検索
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M106_F01

#Region "Member Variable"

    Private Enum D_RCV_LST_IDX As Integer
        TXT_MEICD
    End Enum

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
    ''' 参照IDX
    ''' </summary>
    ''' <remarks></remarks>
    Private D_IDX As Integer = 0

    ''' <summary>
    ''' ストアド
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SPC As String = ""

    ''' <summary>
    ''' Auto検索
    ''' </summary>
    ''' <remarks></remarks>
    Private D_AUT As Boolean = False

    ''' <summary>
    ''' フォーム名
    ''' </summary>
    ''' <remarks></remarks>
    Private D_FRM As String = ""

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
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.10.18"

    ''' <summary>
    ''' カウント
    ''' </summary>
    ''' <remarks></remarks>
    Private D_CNT As Long

    ''' <summary>
    ''' キー
    ''' </summary>
    ''' <remarks></remarks>
    Private D_KEY As String() = Nothing 'D_RCV_LST_IDXのインデックスを利用

#End Region

#Region "Constructor"
    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        MyBase.New()
        '
        InitializeComponent() '呼び出しの後に初期化を追加
        '
        Try
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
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
    ''' <param name="P3">自動検索を True:する / False:しない</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, ByVal P3 As Boolean)
        InitializeComponent() '呼び出しの後に初期化を追加
        '
        Try
            D_IDX = P1
            D_SPC = P2
            D_AUT = P3
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
    ''' <param name="P3">自動検索を True:する / False:しない</param>
    ''' <param name="P4">元フォーム名</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, ByVal P3 As Boolean, ByVal P4 As String)
        InitializeComponent() '呼び出しの後に初期化を追加
        '
        Try
            D_IDX = P1
            D_SPC = P2
            D_AUT = P3
            D_FRM = P4
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' Constructor
    '    ''' </summary>
    '    ''' <param name="P1">参照インデｯクス</param>
    '    ''' <param name="P2">ストアドプロシージャ</param>
    '    ''' <param name="P3">自動検索を True:する / False:しない</param>
    '    ''' <param name="P4">元フォーム名</param>
    '    ''' <param name="P5">在庫場所CD</param>
    '    ''' <remarks></remarks>
    '    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, ByVal P3 As Boolean, ByVal P4 As String, ByVal P5 As Integer)
    '        InitializeComponent() '呼び出しの後に初期化を追加
    '        '
    '        Try
    '            D_IDX = P1
    '            D_SPC = P2
    '            D_AUT = P3
    '            D_FRM = P4
    '            D_SOUKO = P5
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Call Initialize()
            Call Common.Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub LST_SearchResult_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles LST_VIW.DoubleClick
        Try
            Call FNC_LST_RTN()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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

    Private Sub Frm_Close(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        Try
            Call FNC_PRG_END()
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

    '    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
    '    TXT_発注先CD.Leave, _
    '    TXT_納入先CD.Leave, _
    '    TXT_商品CD.Leave, _
    '    CMB_直送区分.Leave
    '        '
    '        Try
    '            Select Case sender.Name
    '                Case "TXT_発注先CD"
    '                    Call FNC_REF_005() '項目参照
    '                    '
    '                Case "TXT_納入先CD"
    '                    Call FNC_REF_005_002() '項目参照
    '                    '
    '                Case "TXT_商品CD"
    '                    Call FNC_REF_101()
    '                    '
    '                Case "CMB_直送区分"
    '                    If CMB_直送区分.Value <> D_KEY(D_RCV_LST_IDX.CMB_直送区分) Then '直送区分が変更されたら、納入先をクリア
    '                        TXT_納入先CD.Value = Nothing
    '                        TXT_納入先名.Text = ""
    '                        '
    '                        D_KEY(D_RCV_LST_IDX.CMB_直送区分) = CMB_直送区分.Value '現在の値を保持
    '                    End If
    '                    '
    '                Case Else
    '                    GoTo EXIT_SUB
    '                    '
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

#Region "Event Code (Function Key)"

    Protected Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal keyData As System.Windows.Forms.Keys) As Boolean
        Const WM_KEYDOWN As Integer = &H100
        Const WM_SYSKEYDOWN As Integer = &H104
        '
        If ((msg.Msg = WM_KEYDOWN) OrElse (msg.Msg = WM_SYSKEYDOWN)) Then
            Select Case keyData
                Case Keys.F10 'F10 が Window 標準の機能を捉えるので強制置換                
                    Call FNC_F10()
                    Return True
            End Select
        End If
        '
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
        Dim D_CTL As Control = Nothing
        '
        Try
            e.Handled = True 'ファンクションキーに割り付けられた設定を無効化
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

    ''' <summary>
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F01()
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
    ''' F2 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F02()
        Try
            SHT_販売単価マスタ.Focus()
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
            Call FNC_LST_CLR()
            Common.Utl_COM.FNC_TXT_CLR(Me)
            'CMB_SHAINKBN.SelectedIndex = -1
            '
            If Val("" & CMB_表示件数.Text) = 0 Then
                CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            End If
            '
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "販売単価(得意先・商品別)マスタ検索")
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
        Dim D_FRM As Form = Nothing
        Try
            'STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                '
                'Case "TXT_発注先CD"
                '    D_SQL = "EXECUTE SPC_M005_FND " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_KC_M005_F01(D_RCV_LST_IDX.TXT_発注先CD, D_SQL, False, Me.Name, 0)
                '
                Case Else
                    'STT_MSG.Panels(1).Text = Common.CNS_COM.C_MSG_NOT_LST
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
    ''' F5 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F05()
        Try
            If Val(TXT_PAGE.Text) > 1 Then
                Call FNC_CMD_SCH(3)
            End If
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
            If Val(TXT_PAGE.Text) > 1 Then
                Call FNC_CMD_SCH(1)
            End If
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
            If TXT_PAGE.Text <> TXT_mPAGE.Text Then
                Call FNC_CMD_SCH(2)
            End If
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
            If TXT_PAGE.Text <> TXT_mPAGE.Text Then
                Call FNC_CMD_SCH(4)
            End If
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
    Public Sub FNC_F09()
        Try
            Call FNC_CMD_SCH(0)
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
    ''' F10 処理
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_F10()
        Try
            '全件表示
            D_SQL = D_SPC & _
                    Common.Utl_RDB.FNC_SQL_VAL(9999999) & "," & _
                    Common.Utl_RDB.FNC_SQL_VAL(0)
            '
            D_SAV_SQL = D_SQL 'CSV保存用

            If Not D_SAV_SQL.Equals("") Then
                Call Common.UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, Common.Utl_COM.FNC_CNV_FIL_NAM("販売単価(得意先・商品別)マスタ"))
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
    ''' F11 処理
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_F11()
        Try
            'Call Common.UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, Common.Utl_COM.FNC_CNV_FIL_NAM("名称マスタ"))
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
            'Call FNC_PGE_MOD()
            Me.Close()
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
    Private Sub SHT_販売単価マスタ_CellContentClick(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs) Handles SHT_販売単価マスタ.CellContentDoubleClick
        Dim D_Code As String = ""
        '
        Try
            Call FNC_LST_RTN(e.RowIndex)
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
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        ImeMode = ImeMode.Off
        Call FNC_SCR_INT()
        Call FNC_LST_CLR()
        '
        If D_AUT Then 'オート検索
            Call FNC_CMD_SCH(0)
        End If
        '
        '
        Call Ctl_MOD_IFO1.FNC_SET_IFO()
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
            Call Common.Utl_COM.FNC_TXT_CLR(Me)
            CMB_TOKUI_KBN_FR.IsSystemLibrary = True
            CMB_TOKUI_KBN_TO.IsSystemLibrary = True
            '
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, "販売単価(得意先・商品別)マスタ検索")
            'Common.Utl_COM.FNC_PRM_LOD(Me, 1, Name & "_" & Name, D_PRG_VER)’　検索履歴

            CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            '
            DSP_総件数.Text = Format(Nothing, "#,#")
            DSP_PAGES.Text = ""
            '
            If Val("" & CMB_表示件数.Text) = 0 Then
                CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            End If
            '
            'コンボボックス初期値設定
            'Call Utl_COM.FNC_CMB_SET(Me)

            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            'FNC_KEY.KeySets(0).Item(9).Enabled = False
            FNC_KEY.KeySets(0).Item(10).Enabled = False
            FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
            '
            ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length) 'キー変数の初期化
            '
            For I = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
                D_KEY(I) = ""
            Next I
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
            Call Common.Utl_RDB.FNC_DPS_TBL(D_DAT_TBL_MLT)
            Call Common.Utl_RDB.FNC_DPS_DAT(D_DAT_TBL)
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
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer)
        Dim D_SQL As String = ""
        Dim D_DAT_CNT As Integer = 0 'データ件数
        Dim D_NUM As Long = 0
        Dim D_RTN As Boolean = True
        '
        Try

            If CMB_TOKUI_KBN_FR.SelectedIndex > CMB_TOKUI_KBN_TO.SelectedIndex Then
                Call Utl_Err.FNC_ERR_ADD(CMB_TOKUI_KBN_FR, LBL_TOKUI_KBN, "FR～TOの設定を確認してください。")
                D_RTN = False
            End If

            If TXT_APPLICATION_DAY_FR.Value > TXT_APPLICATION_DAY_TO.Value Then
                Call Utl_Err.FNC_ERR_ADD(TXT_APPLICATION_DAY_FR, LBL_APPLICATION_DAY, "FR～TOの設定を確認してください。")
                D_RTN = False
            End If

            If D_RTN = False Then
                Call Utl_Err.FNC_SHW_ERR(Me)

                Exit Sub
            End If

            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_WIT
            '
            Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
            Call Common.Utl_COM.P_FRM_WIT.show()
            '
            If P1 = 0 Then 'F9:実行
                D_NUM = 0
                D_CNT = Val("" & CMB_表示件数.Text)
                '
            ElseIf P1 = 1 Then 'F6:前ページ
                '
                If TXT_PAGE.Text - 1 = 0 Then
                    D_NUM = 1
                    '
                Else
                    D_NUM = D_CNT * (TXT_PAGE.Text - 1) - (D_CNT - 1)
                    '
                End If
                '
            ElseIf P1 = 2 Then 'F7:次ページ
                '
                If TXT_PAGE.Text + 1 > TXT_mPAGE.Text Then
                    D_NUM = TXT_mPAGE.Text
                    '
                Else
                    D_NUM = D_CNT * TXT_PAGE.Text + 1
                    '
                End If
                '
            ElseIf P1 = 3 Then 'F5:先頭ページ
                D_NUM = 1
                '
            ElseIf P1 = 4 Then 'F8:最終ページ
                D_NUM = D_CNT * TXT_mPAGE.Text - D_CNT + 1
                '
            End If
            '
            D_SQL = D_SPC & _
                    D_CNT & "," & _
                    D_NUM & "," & _
                    Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN_FR) & "," & _
                    Utl_RDB.FNC_SQL_VAL(CMB_TOKUI_KBN_TO) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY_FR) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_APPLICATION_DAY_TO)

            '
            D_SAV_SQL = D_SQL 'CSV保存用
            '
            D_DAT_TBL = Common.Utl_RDB.FNC_GET_DAT(D_SQL)
            D_DAT_TBL_MLT = Common.Utl_RDB.FNC_GET_TBL(D_SQL)
            'SHT_販売単価マスタ.DataSource = D_DAT_TBL_MLT
            '
            If D_DAT_TBL.Tables(0).Rows.Count > 0 Then
                '
                If P1 = 0 Then 'F9:実行
                    TXT_PAGE.Text = 1
                    TXT_mPAGE.Text = Int((D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数") / D_CNT) + 0.9999)
                    '
                ElseIf P1 = 1 Then 'F6:前ページ 
                    TXT_PAGE.Text = TXT_PAGE.Text - 1
                    '
                ElseIf P1 = 2 Then 'F7:次ページ
                    TXT_PAGE.Text = TXT_PAGE.Text + 1
                    '
                ElseIf P1 = 3 Then 'F5:先頭ページ
                    TXT_PAGE.Text = 1
                    '
                ElseIf P1 = 4 Then 'F8:最終ページ
                    TXT_PAGE.Text = TXT_mPAGE.Text
                    '
                End If
                '
                DSP_PAGES.Text = TXT_PAGE.Text & "/" & TXT_mPAGE.Text
                DSP_総件数.Text = Format(D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数"), "#,#")
                '
            Else '該当データなし
                TXT_PAGE.Text = 0
                TXT_mPAGE.Text = 0
                DSP_PAGES.Text = ""
                DSP_総件数.Text = ""
                '
            End If
            '
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_SET_LST(D_DAT_TBL.Tables(0))
                '
            Else
                Call FNC_LST_NOT()
                '
            End If
            '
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
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT()
        Try
            Call SUB_SHT_CLR(SHT_販売単価マスタ)
            SHT_販売単価マスタ.RowCount = 0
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
    ''' データセット(MRS)
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_LST(ByRef P1 As DataTable)
        Dim I As Integer = 0
        Dim D_IDX As Integer = 0
        ''
        Try
            '----------------------------------------------
            ' 明細の描画を中断する
            '----------------------------------------------
            SHT_販売単価マスタ.SuspendLayout()
            '
            '----------------------------------------------
            ' 明細の初期化
            '----------------------------------------------
            Call FNC_MRS_INT()
            '
            '----------------------------------------------
            ' データが存在しない場合は終了
            '----------------------------------------------
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            '----------------------------------------------
            '- 行が存在する場合、データを明細に表示
            '----------------------------------------------
            If P1.Rows.Count > 0 Then
                '----------------------------------------------
                '- 行数をセット
                '----------------------------------------------
                SHT_販売単価マスタ.RowCount = P1.Rows.Count
                '
                '----------------------------------------------
                '- 明細をセット 
                '----------------------------------------------
                For I = 0 To P1.Rows.Count - 1 Step 1
                    With SHT_販売単価マスタ.Rows(I)
                        '------------------------------------------------------------------------------------------------------------------
                        '- 項目参照 
                        '------------------------------------------------------------------------------------------------------------------
                        .Cells("DSP_NO").Value = Val(I + 1)
                        'パターン
                        .Cells("DSP_PTN").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("パターン"), Nothing)
                        .Cells("DSP_PTNNM").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("パターン名"), Nothing)
                        .Cells("DSP_APPLICATION_DAY").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("適用開始日"), Nothing)
                        '
                        .Cells("DSP_RATE_OVER_1").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率１"), Nothing)
                        .Cells("DSP_RATE_OVER_2").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率２"), Nothing)
                        .Cells("DSP_RATE_OVER_3").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率３"), Nothing)
                        .Cells("DSP_RATE_OVER_4").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率４"), Nothing)
                        .Cells("DSP_RATE_OVER_5").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率５"), Nothing)
                        .Cells("DSP_RATE_OVER_6").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("販売単価掛率６"), Nothing)
                        .Cells("DSP_BIKO").Value = Utl_COM.FNC_CNV_NUL(P1.Rows(I).Item("備考"), Nothing)
                        '------------------------------------------------------------------------------------------------------------------
                    End With
                Next
                '
            Else
                '----------------------------------------------
                '行が存在しない場合、表示しない
                '----------------------------------------------
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            '----------------------------------------------
            ' 明細の描画を再開する
            '----------------------------------------------
            SHT_販売単価マスタ.ResumeLayout()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    '    ''' <summary>
    '    ''' ListView セット
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_LST_SET()
    '        Try
    '            'FNC_KEY.KeySets(0).Item(10).Enabled = True '表示設定
    '            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
    '            '
    '            Call Common.Utl_COM.FNC_CNF_LST(D_DAT_TBL.Tables(0), LST_VIW) 'リスト設定
    '            '
    '            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Tables(0).Rows.Count) & " 件"
    '            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '            '
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    ''' <summary>
    ''' ListView クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_CLR()
        Try
            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_NTL_CLR '表示設定
            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_NUT
            LST_VIW.Clear()
            '
            SHT_販売単価マスタ.DataSource = Nothing
            SHT_販売単価マスタ.RowCount = 0
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_NOT_CLR '表示設定
            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_NOT
            '
            LST_VIW.Clear() 'リスト設定
            D_DAT_TBL.Clear()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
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
            'If IsNothing(P2) Then
            '    GoTo EXIT_SUB
            'End If
            ''
            'Select Case P1
            '    Case D_RCV_LST_IDX.TXT_発注先CD
            '        Call Common.Utl_COM.FNC_SET_NUM(TXT_発注先CD, P2.Item("仕入先CD"))
            '        '
            'End Select
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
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
            If Not IsNothing(SHT_販売単価マスタ.SelectedRows) Then
                For Each selectedRow As Row In Me.SHT_販売単価マスタ.SelectedRows
                    D_FND_IDX = selectedRow.Index
                Next
                '
                '行が0のときは処理をしない
                If D_DAT_TBL_MLT.Rows.Count > 0 Then
                    CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL_MLT.Rows(D_FND_IDX))
                    Me.Close()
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
    ''' <summary>
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN(D_FND_IDX As Integer)
        '
        Try
            If D_FND_IDX < 0 Then
                Exit Sub
            End If
            If Not IsNothing(SHT_販売単価マスタ.SelectedRows) Then
                '
                '行が0のときは処理をしない
                If D_DAT_TBL_MLT.Rows.Count > 0 Then
                    CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL_MLT.Rows(D_FND_IDX))
                    Me.Close()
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
    Private Sub FNC_PGE_MOD()
        Dim D_ACT_KEY As String = FNC_KEY.ActiveKeySet
        Dim D_FNC_PRE As Boolean
        Dim D_FNC_NEX As Boolean
        '
        Try
            If Val(TXT_mPAGE.Text) = 1 OrElse Val(TXT_PAGE.Text) = 0 Then 'ページ数が1
                D_FNC_PRE = False
                D_FNC_NEX = False
                '
            ElseIf Val(TXT_PAGE.Text) = 1 And Val(TXT_mPAGE.Text) > 1 Then '最初のページ
                D_FNC_PRE = False
                D_FNC_NEX = True
                '
            ElseIf Val(TXT_PAGE.Text) = Val(TXT_mPAGE.Text) Then
                D_FNC_PRE = True
                D_FNC_NEX = False
                '
            Else
                D_FNC_PRE = True
                D_FNC_NEX = True
                '
            End If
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

End Class