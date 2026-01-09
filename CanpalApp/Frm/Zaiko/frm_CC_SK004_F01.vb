Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow
Imports System.IO

''****************************************************************************************************
''*
''* Summary         : 入庫入力照会
''*
''* Create Date     : 2016/04/26 
''* Author          : A263 
''*
''* Last Update     : 2016/11/28
''* Updater         : A263
''* Updated Contents: CSV追加
''*
''****************************************************************************************************
''****************************************************************************************************
''* Imports
''****************************************************************************************************


' ''' <summary>
' ''' 入庫入力照会
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_SK004_F01
    Implements IntCmnFrm

#Region "Member Variable"
    Private Enum D_RCV_LST_IDX As Integer
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        TXT_STOCK_BACD
    End Enum
    ''' <summary>
    ''' SQL
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SQL As String = ""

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
    ''' 入庫場所CD
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SOUKO As String = ""

    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT_TBL As New DataTable()

    ''' <summary>
    ''' ListTable
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SAV_SQL As String = ""

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.11.28"

    ''' <summary>
    ''' プログラムID
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_SK004_F01"

    ''' <summary>
    ''' カウント
    ''' </summary>
    ''' <remarks></remarks>
    Private D_CNT As Long = 100

    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID

    Public Property PRG_TITLE As String Implements IntCmnFrm.PRG_TITLE

#End Region

#Region "Constructor"
    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()

        MyBase.New()
        'Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
        'Utl_COM.P_FRM_WIT.show()
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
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
    ''' <param name="P5">入庫場所CD</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As Integer, ByVal P2 As String, ByVal P3 As Boolean, ByVal P4 As String, ByVal P5 As String)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            D_IDX = P1
            D_SPC = P2
            D_AUT = P3
            D_FRM = P4
            D_SOUKO = P5
            '


        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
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
            '
            Call Initialize()
            Call Utl_COM.AddCommonEvent(Me)
            '
            SUB_INT_SHT(SHT_CC_F101)

            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, "R")
            '
            ' フォーカスイベント
            AddHandler TXT_STOCK_BACD.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus

            AddHandler TXT_NYUKOBI_FR.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_NYUKOBI_TO.GotFocus, AddressOf Me.TXT_GotFocus


            AddHandler TXT_HINCD.Leave, AddressOf Me.TXT_Key_Leave
            AddHandler TXT_SIZE.Leave, AddressOf Me.TXT_Key_Leave
            AddHandler TXT_HINCD.Leave, AddressOf Me.TXT_Key_Leave
            AddHandler TXT_COLOR.Leave, AddressOf Me.TXT_Key_Leave
            AddHandler TXT_STOCK_BACD.Leave, AddressOf Me.TXT_Key_Leave
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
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

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Select Case sender.Name

                Case TXT_STOCK_BACD.Name
                    SUB_REF_001(0)
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    SUB_REF_101(1)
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

    Private Sub SHT_CC_F101_DataError(sender As Object, e As DataErrorEventArgs) Handles SHT_CC_F101.DataError

    End Sub
    Private Sub LST_SearchResult_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles SHT_CC_F101.DoubleClick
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

    Private Sub LST_SearchResult_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SHT_CC_F101.KeyDown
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

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            TXT_HINCD.Focus()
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

#End Region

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
        Dim D_CTL As Control = Nothing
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

    ''' <summary>
    ''' F1 処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_F01()
        Try
            TXT_HINCD.Focus()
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
            SHT_CC_F101.Focus()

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
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入出庫照会（在庫受払照会）")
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
            Call SUB_DSP_LST()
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
            If Val(TXT_PAGE.Text) > 1 Then
                Call FNC_CMD_SCH(3)
            End If
            Call FNC_PGE_MOD()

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
            If Val(TXT_PAGE.Text) > 1 Then
                Call FNC_CMD_SCH(1)
            End If
            Call FNC_PGE_MOD()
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
    Private Sub FNC_F07()
        Try
            If TXT_PAGE.Text <> TXT_mPAGE.Text Then
                Call FNC_CMD_SCH(2)
            End If
            Call FNC_PGE_MOD()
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
    Private Sub FNC_F08()
        Try
            If TXT_PAGE.Text <> TXT_mPAGE.Text Then
                Call FNC_CMD_SCH(4)
            End If
            Call FNC_PGE_MOD()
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
    Public Sub FNC_F09()
        Try
            Call FNC_CMD_SCH(0)
            '
            Call FNC_PGE_MOD()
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
            Call FNC_CMD_SCH(0, True)

            'Call FNC_SAV_CSV(D_SAV_SQL, "入出庫照会_" & DSP_NAME.Text & IIf(DSP_NAME.Text = "", "", "_") & TXT_HINCD.Text & IIf(TXT_COLOR.Text = "", "", "_") & TXT_COLOR.Text & IIf(TXT_SIZE.Text = "", "", "_") & TXT_SIZE.Text)
            '
            'Call FNC_SAV_CSV(D_SAV_SQL, "入出庫照会" & IIf(TXT_HINCD.Text = "", "", "_") & TXT_HINCD.Text & IIf(TXT_COLOR.Text = "", "", "_") & TXT_COLOR.Text & IIf(TXT_SIZE.Text = "", "", "_") & TXT_SIZE.Text)
            'Call FNC_SAV_CSV(D_SAV_SQL, "入出庫照会" & IIf(TXT_HINCD.Text = "", "", "_") & TXT_HINCD.Text & IIf(TXT_COLOR.Text = "", "", "_") & TXT_COLOR.Text & IIf(TXT_SIZE.Text = "", "", "_") & TXT_SIZE.Text & IIf(DSP_NAME.Text = "", "", "_") & DSP_NAME.Text)
            Call FNC_SAV_CSV(D_SAV_SQL, "入出庫照会" & IIf(TXT_HINCD.Text = "", "", "_") & TXT_HINCD.Text & TXT_COLOR.Text & TXT_SIZE.Text & IIf(DSP_NAME.Text = "", "", "_") & DSP_NAME.Text)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
    Public Shared Sub FNC_SAV_CSV(ByVal P1 As String, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = Nothing
        '
        Try
            'データ取得
            D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P1, 0)

            FNC_SAV_CSV(P1, D_RPT_TBL, OP1)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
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
    Public Shared Sub FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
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
                D_DAT_HED = ""
                For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                    Dim L_COL_NAME As String = D_RPT_TBL.Columns(I).Caption
                    Select Case L_COL_NAME
                        Case "DTL_NO"
                            L_COL_NAME = "連番"
                        Case "STOCK_BACD"
                            L_COL_NAME = "在庫場所ｺｰﾄﾞ"
                        Case "STOCK_BANAME"
                            L_COL_NAME = "在庫場所名"
                        Case "NYUKO_DAY"
                            L_COL_NAME = "入出庫日"
                        Case "NYUKO_NO"
                            L_COL_NAME = "入出庫番号"
                        Case "MEINAME"
                            L_COL_NAME = "取引内容"
                        Case "TORIHIKINO"
                            L_COL_NAME = "取引番号"
                        Case "NYUKO_SU"
                            L_COL_NAME = "入庫数"
                        Case "SYUKO_SU"
                            L_COL_NAME = "出庫数"
                        Case "STOCK_SU"
                            L_COL_NAME = "在庫数"
                        Case "GENKA"
                            L_COL_NAME = "原価"
                        Case "TOKUI_CD"
                            L_COL_NAME = "得意先ｺｰﾄﾞ"
                        Case "TOKUI_CD_2"
                            L_COL_NAME = "得意先ｺｰﾄﾞ２"
                        Case "TOKUI_NAME"
                            L_COL_NAME = "得意先名"

                    End Select

                    D_DAT_HED &= """" & L_COL_NAME & ""","
                Next
                ',を除く
                D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '
                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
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
                                D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
                        End Select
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
            FNC_KEY.KeySets(0)(4).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(0)(5).Enabled = D_FNC_PRE
            FNC_KEY.KeySets(0)(6).Enabled = D_FNC_NEX
            FNC_KEY.KeySets(0)(7).Enabled = D_FNC_NEX
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
        '
EXIT_FUNCTION:
        Exit Sub
        '
    End Sub
#End Region

#Region "Processing Code"

    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        '
        ImeMode = ImeMode.Off
        Call FNC_SCR_INT()
        'オート検索
        If D_AUT Then
            Call FNC_CMD_SCH(0)
        End If
        TXT_HINCD.Focus()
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
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入出庫照会（在庫受払照会）")
            Utl_COM.FNC_PRM_LOD(Me, 1, Owner.Name & "_" & Name, D_PRG_VER)
            '
            For Each D_CTL In Me.Controls
                Select Case TypeName(D_CTL)
                    Case "GcMask", "GcNumber", "GcDate", "GcDateTime", "GcComboBox", "LibraryComboBox", "CustomComboBox"
                        If Not Utl_COM.FNC_CNV_NUL(D_CTL.Value, "").ToString = "" AndAlso Not Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Text, "").ToString = D_SOUKO Then
                            D_AUT = True
                        End If
                    Case "GcTextBox"
                        If Not D_CTL.Text = "" Then
                            D_AUT = True
                        End If
                End Select
            Next
            TXT_STOCK_BACD.Text = D_SOUKO
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            Common.Utl_COM.FNC_PRM_LOD(Me, 1, Name & "_" & Name, D_PRG_VER)
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, "I")
            '
            TXT_NYUKOBI_FR.Value = Date.Parse(Now.ToString("yyyy/MM/01"))
            TXT_NYUKOBI_TO.Value = Date.Parse(Now.ToString("yyyy/MM/dd"))

            'D_SQL = "SPC_KC_S901_I101 " & Utl_COM.C_USR_IDS & ",'Frm_PC_SK002_F01'"
            'Dim P_FND_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)

            'If P_FND_TBL.Rows.Count > 0 Then

            '    TXT_NYUKOBI_FR.Text = Microsoft.VisualBasic.Right(Microsoft.VisualBasic.Left("" & P_FND_TBL.Rows(0).Item("PRM01"), 10), 8)
            '    TXT_NYUKOBI_TO.Text = Microsoft.VisualBasic.Right(Microsoft.VisualBasic.Left("" & P_FND_TBL.Rows(0).Item("PRM02"), 10), 8)
            '    CMB_入庫区分.Text = P_FND_TBL.Rows(0).Item("PRM03")
            '    Call Utl_COM.FNC_CMB_SET(CMB_入庫区分, CMB_入庫区分.Text)
            '    'Call Utl_COM.FNC_SET_COMB(CMB_入庫区分, "1:可")
            '    TXT_STOCK_BACD.Text = P_FND_TBL.Rows(0).Item("PRM04")
            '    TXT_入庫場所名.Text = P_FND_TBL.Rows(0).Item("PRM06")
            '    TXT_商品CD.Text = P_FND_TBL.Rows(0).Item("PRM07")
            '    TXT_商品名.Text = P_FND_TBL.Rows(0).Item("PRM08")
            '    'CMB_表示件数.Text = Utl_COM.P_FND_TBL.Rows(0).Item("PRM09")

            'End If
            ' ''
            'DSP_総件数.Text = Format(Nothing, "#,#")
            'DSP_PAGES.Text = ""
            If Val("" & CMB_表示件数.Text) = 0 Then
                CMB_表示件数.Text = CNS_COM.C_FND_CNT
            End If
            ''
            FNC_KEY.KeySets(0).Item(9).Enabled = False
            'FNC_KEY.KeySets(0).Item(10).Enabled = False    '20161128 CSV
            FNC_KEY.KeySets(0).Item(10).Enabled = True    '20161128 CSV
            FNC_KEY.KeySets(0).Item(10).Text = "F11 CSV"

            FNC_KEY.KeySets(0).Item(11).Text = CNS_COM.C_BTN_MSG_RTN
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    '    ''' <summary>
    '    ''' 画面初期化
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Private Sub SUB_MRS_INT()
    '        Try
    '            Dim I As Integer = 0
    '            SHT_CC_F101.SuspendLayout()
    '            SHT_CC_F101.RowCount = 1 '-1
    '            SHT_CC_F101.Rows.Clear()
    '            'SHT_CC_F101.RowCount = C_INT_MAX_ROW
    '            SHT_CC_F101.CurrentCell.Value = ""
    '            '2012/10/28 清海 追加------------
    '            'SHT_CS_F102.CurrentCell..ActiveCell.Text = ""
    '            '--------------------------------

    '            'If SHT_CS_F10201.MaxMRows <> 0 Then
    '            '    SHT_CS_F10201.Clear()
    '            'End If
    '            '
    '            SHT_CC_F101.ShortcutKeyManager.Unregister(Keys.Enter)
    '            SHT_CC_F101.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Enter)
    '            SHT_CC_F101.ShortcutKeyManager.Unregister(Keys.Tab)
    '            SHT_CC_F101.ShortcutKeyManager.Register(New CustomMoveToNextContorol(), Keys.Tab)


    '            For I = 0 To SHT_CS_F102.RowCount - 1 Step 1
    '                Call SUB_MRS_NEW_ROW(I)
    '                'SHT_CS_F102.Rows(I).Cells("CEL_行No").Value = I + 1
    '            Next

    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            SHT_CS_F102.ResumeLayout()
    '        End Try
    'EXIT_FUNCTION:
    '        Exit Sub
    '    End Sub
    ''' <summary>
    ''' シートの初期化
    ''' </summary>
    ''' <param name="mrs"></param>
    ''' <remarks></remarks>
    Private Sub SUB_INT_SHT(mrs As GcMultiRow)

        'mrs.Rows.Clear()
        'mrs.RowCount = 0
        'mrs.AllowUserToAddRows = False
        mrs.DataSource = Nothing

    End Sub
    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_BTN_CTL()
        Try
            '対象コントロール(SUB_DSP_LST参照)
            Select Case ActiveControl.Name
                Case TXT_HINCD.Name, TXT_COLOR.Name, TXT_SIZE.Name, Me.TXT_STOCK_BACD.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True
                    '
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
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
                Case TXT_HINCD.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    '
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, True, Me.Name)
                    '
                Case TXT_SIZE.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    '
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_SIZE, D_SQL, True, Me.Name)
                    '
                Case TXT_COLOR.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    '
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_COLOR, D_SQL, True, Me.Name)
                Case TXT_STOCK_BACD.Name
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_STOCK_BACD, D_SQL, True, Me.Name)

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

                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    DSP_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    '
                    FNC_RCV_LST = True                   '
                Case D_RCV_LST_IDX.TXT_SIZE
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    DSP_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    '
                    FNC_RCV_LST = True                   '
                Case D_RCV_LST_IDX.TXT_COLOR
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    DSP_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    DSP_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    '
                    FNC_RCV_LST = True                   '

                Case D_RCV_LST_IDX.TXT_STOCK_BACD     '入庫場所
                    TXT_STOCK_BACD.Text = Utl_COM.FNC_CNF_NUM(Utl_COM.FNC_CNV_NUL(P2("倉庫CD"), 0), 1, 2)
                    'TXT_入庫場所支店CD.Text = Utl_COM.FNC_CNV_NUL(P2.Rows(P3).Item("仕入先支店CD"), 0)
                    DSP_STOCK_BACD.Text = Utl_COM.FNC_CNV_NUL(P2("倉庫名"), 0)
                    '
                    SUB_REF_001(0)
                    '
                    TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text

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
    ''' 入庫場所検索
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_001(ByVal P1 As Integer)
        Dim D_STS As Integer = 0

        Try
            If P1 = 0 OrElse P1 = 2 Then
                If Not Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Tag, "").ToString.Equals(TXT_STOCK_BACD.Text) Then 'OrElse Not TXT_入庫場所支店CD.Tag.Equals(TXT_入庫場所支店CD.Text) Then

                    If Not (TXT_STOCK_BACD.Text.Equals("")) Then 'AndAlso TXT_入庫場所支店CD.Text.Equals("")) Then
                        D_SQL = "SPC_CC_M010_I403 " & _
                          Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD)
                        Dim D_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)
                        '
                        If D_TBL.Rows.Count > 0 Then
                            'If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_KBN"), "") = "1" Then
                            DSP_STOCK_BACD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                            '
                            TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                            'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            'Else
                            '    DSP_STOCK_BACD.Text = ""
                            '    TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                            '    'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            '    '
                            '    MsgBox("その入庫場所は入庫場所指定可能ではありません！", vbExclamation, "確　認")
                            '    '
                            '    If P1 = 2 Then
                            '        'TXT_入庫場所支店CD.Focus()
                            '        'TXT_入庫場所支店CD.SelectAll()
                            '    Else
                            '        TXT_STOCK_BACD.Focus()
                            '        TXT_STOCK_BACD.SelectAll()
                            '    End If
                            'End If
                        Else
                            DSP_STOCK_BACD.Text = ""
                            TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                            'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            '
                            MsgBox("その入庫場所は存在しません！", vbExclamation, "確　認")
                            If P1 = 2 Then
                                'TXT_入庫場所支店CD.Focus()
                                'TXT_入庫場所支店CD.SelectAll()
                            Else
                                TXT_STOCK_BACD.Focus()
                                TXT_STOCK_BACD.SelectAll()
                            End If
                        End If
                    Else
                        DSP_STOCK_BACD.Text = ""
                        TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text

                    End If
                End If
                '
                TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text

            ElseIf P1 = 1 Then
                If Not Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Tag, "").ToString = TXT_STOCK_BACD.Text Then
                    DSP_STOCK_BACD.Text = ""
                    '
                    If TXT_STOCK_BACD.Text.Length > 0 Then
                        D_SQL = "SPC_CC_M010_I403 " & _
                        Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD)
                        Dim D_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)

                        'D_STS = Utl_COM.FNC_EXI_COD("KC_M005", TXT_STOCK_BACD)
                        If D_TBL.Rows.Count <= 0 Then
                            '
                            MsgBox("その入庫場所は存在しません！", vbExclamation, "確　認")
                            '
                            TXT_STOCK_BACD.Focus()
                            TXT_STOCK_BACD.SelectAll()
                            '
                        End If
                        '
                        TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                    Else
                        'TXT_入庫場所支店CD.Text = ""
                        '
                        TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                        TXT_STOCK_BACD.Focus()
                        TXT_STOCK_BACD.SelectAll()
                    End If
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：商品コード)
    ''' </summary>
    ''' <remarks></remarks>
    Private Function SUB_REF_101(ByVal P1 As Integer) As Boolean
        Dim D_RTN As Boolean = True '2012/12/19
        Try
            If TXT_HINCD.Text.Equals(TXT_HINCD.Tag) _
              And TXT_SIZE.Text.Equals(TXT_SIZE.Tag) _
              And TXT_COLOR.Text.Equals(TXT_COLOR.Tag) Then
                SUB_REF_101 = False
                Exit Function

            End If

            If (P1 <> 0 And (Not (Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "").Equals("")) _
            And Not (Utl_COM.FNC_CNV_NUL(TXT_SIZE.Text, "").Equals("")) _
            And Not (Utl_COM.FNC_CNV_NUL(TXT_COLOR.Text, "").Equals("")))) Or P1 = 0 Then
                '2012/11/05　変更：在庫数追加のためパラメータ追加　--------------------
                'D_SQL = "PC_M101_I301 " & _
                '         "'" & Utl_COM.FNC_CNV_NUL(.Item("CEL_品目CD").Text, "") & "'"
                ' 
                D_SQL = "[SPC_CC_SK004_F01_F302] " & _
                    "'" & Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "") & "'," & _
                    "'" & Utl_COM.FNC_CNV_NUL(TXT_SIZE.Text, "") & "'," & _
                    "'" & Utl_COM.FNC_CNV_NUL(TXT_COLOR.Text, "") & "'"
                '----------------------------------------------------------------------
                Dim L_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                If L_TBL.Rows.Count > 0 Then

                    DSP_NAME.Text = Utl_COM.FNC_CNV_NUL(L_TBL.Rows(0).Item("NAME"), "")
                    DSP_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(L_TBL.Rows(0).Item("SIZE_NAME"), "")
                    DSP_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(L_TBL.Rows(0).Item("COLOR_NAME"), "")
                    '2012/12/05
                    '在庫管理区分が2.在庫管理しない場合、入力不可
                    If Utl_COM.FNC_CNV_NUL(L_TBL.Rows(0).Item("STOCK_KBN"), "").Equals("2") Then
                        MsgBox("その品目CDは在庫管理対象外です！", vbExclamation, "確　認")
                        TXT_HINCD.Focus()

                        D_RTN = False '2012/12/19追加
                    ElseIf Utl_COM.FNC_CNV_NUL(L_TBL.Rows(0).Item("SET_KBN"), "").Equals("1") Then
                        MsgBox("その品目CDはセット商品です！", vbExclamation, "確　認")
                        TXT_HINCD.Focus()

                        D_RTN = False

                    End If
                Else
                    MsgBox("その品目CDは登録されていません！", vbExclamation, "確　認")
                    DSP_NAME.Text = ""
                    DSP_SIZENAME.Text = ""
                    DSP_COLORNAME.Text = ""
                    TXT_HINCD.Focus()

                    D_RTN = False '2012/12/19追加
                End If
            Else
                DSP_NAME.Text = ""
                DSP_SIZENAME.Text = ""
                DSP_COLORNAME.Text = ""
            End If

            TXT_HINCD.Tag = TXT_HINCD.Text
            TXT_SIZE.Tag = TXT_SIZE.Text
            TXT_COLOR.Tag = TXT_COLOR.Text
            '
        Catch ex As Exception
            D_RTN = False '2012/12/19追加
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally

        End Try
EXIT_FUNCTION:
        Return D_RTN  '2012/12/19追加
        Exit Function
    End Function
    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        '
        Try
            'Call Utl_Err.FNC_ERR_INT()

            Dim L_DAT_TBL As DataTable = Utl_RDB.FNC_GET_TBL("[SPC_CC_SK004_F01_F302]" & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & Utl_RDB.FNC_SQL_VAL(TXT_COLOR))
            ''
            If L_DAT_TBL.Rows.Count > 0 Then

                If L_DAT_TBL.Rows(0)("SET_KBN") = "1" Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, "セット品の親品番の指定はできません！") '  "入庫日を入力してください！")
                    D_RTN = False

                End If

            Else
                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, "商品が存在しません！") '  "入庫日を入力してください！")
                D_RTN = False

            End If
            L_DAT_TBL.Clear()
            If TXT_STOCK_BACD.Text <> "" Then
                L_DAT_TBL = Utl_RDB.FNC_GET_TBL("[SPC_CC_SK004_F01_F303] " & Utl_RDB.FNC_SQL_VAL(TXT_STOCK_BACD))
                ''
                If L_DAT_TBL Is Nothing Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, "倉庫が存在しません！") '  "入庫日を入力してください！")
                    D_RTN = False
                Else
                    If L_DAT_TBL.Rows.Count = 0 Then

                        Call Utl_Err.FNC_ERR_ADD(TXT_STOCK_BACD, LBL_STOCK_BACD, "倉庫が存在しません！") '  "入庫日を入力してください！")
                        D_RTN = False

                    End If
                End If

            End If

            SUB_REF_001(0)
            SUB_REF_101(0)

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
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer)
        Call FNC_CMD_SCH(P1, False)
    End Sub

    ''' <summary>
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer, Optional flg As Boolean = False)
        Dim D_SQL As String = ""
        Dim D_NUM As Long = 0
        '
        '
        Try
            If Not FNC_SCR_CHK() Then
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_GET_CLR
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_WIT
            '
            If P1 = 0 Then
                D_NUM = 0
                D_CNT = Val("" & CMB_表示件数.Text)
            ElseIf P1 = 1 Then
                If TXT_PAGE.Text - 1 = 0 Then
                    D_NUM = 1
                Else
                    D_NUM = D_CNT * (TXT_PAGE.Text - 1) - (D_CNT - 1)
                End If
            ElseIf P1 = 2 Then
                If TXT_PAGE.Text + 1 > TXT_mPAGE.Text Then
                    D_NUM = TXT_mPAGE.Text
                Else
                    D_NUM = D_CNT * TXT_PAGE.Text + 1
                End If
            ElseIf P1 = 3 Then
                D_NUM = 1
            ElseIf P1 = 4 Then
                D_NUM = D_CNT * TXT_mPAGE.Text - D_CNT + 1
            End If
            ''
            D_SPC = "[SPC_CC_SK004_F01_F301] "

            D_SQL = D_SPC & " " & _
             D_CNT & "," & _
            D_NUM & "," & _
            Utl_RDB.FNC_SQL_VAL(TXT_NYUKOBI_FR) & "," & _
            Utl_RDB.FNC_SQL_VAL(TXT_NYUKOBI_TO) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_SIZE.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_COLOR.Text, ""))

            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_FND_DAT)
            Call Utl_COM.P_FRM_WIT.show()

            ' ''
            ''CSV保存用
            D_SAV_SQL = D_SQL
            '
            If flg Then
                Exit Sub
            End If
            D_DAT_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            ''
            If D_DAT_TBL.Rows.Count > 0 Then
                SHT_CC_F101.DataSource = D_DAT_TBL
                Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)

                'If P1 = 0 Then 'F9:実行
                '    TXT_PAGE.Text = 1
                '    TXT_mPAGE.Text = Int((D_DAT_TBL.Rows(0).Item("_sys_件数") / D_CNT) + 0.9999)
                '    '
                'ElseIf P1 = 1 Then 'F6:前ページ 
                '    TXT_PAGE.Text = TXT_PAGE.Text - 1
                '    '
                'ElseIf P1 = 2 Then 'F7:次ページ
                '    TXT_PAGE.Text = TXT_PAGE.Text + 1
                '    '
                'ElseIf P1 = 3 Then 'F5:先頭ページ
                '    TXT_PAGE.Text = 1
                '    '
                'ElseIf P1 = 4 Then 'F8:最終ページ
                '    TXT_PAGE.Text = TXT_mPAGE.Text
                '    '
                'End If
                ''
                'DSP_PAGES.Text = TXT_PAGE.Text & "/" & TXT_mPAGE.Text
                'DSP_総件数.Text = Format(D_DAT_TBL.Rows(0).Item("_sys_件数"), "#,#")
                ''
            Else '該当データなし
                TXT_PAGE.Text = 0
                TXT_mPAGE.Text = 0
                DSP_PAGES.Text = ""
                DSP_総件数.Text = ""
                SHT_CC_F101.DataSource = Nothing
            End If
            '
            'If D_DAT_TBL.Rows.Count > 0 Then
            '    Call FNC_LST_SET()
            'Else
            '    Call FNC_LST_NOT()
            '    TXT_HINCD.Focus()
            'End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call Utl_COM.P_FRM_WIT.Hide()
        End Try

        '
EXIT_SUB:
        Exit Sub
    End Sub
    ' ''' <summary>
    ' ''' 項目参照（入庫区分）
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_REF_902()
    '    Dim D_TBL As DataTable = Nothing
    '    Try
    '        If Not TXT_HINCD.Text.Equals(TXT_HINCD.Tag) Then
    '            If TXT_HINCD.Text <> "" Then
    '                D_SQL = "EXECUTE SPC_M902_INQ " & _
    '                        Utl_COM.FNC_UPD_USR & "," & _
    '                        "'416'," & _
    '                        Utl_RDB.FNC_SQL_VAL(TXT_HINCD)
    '                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                '
    '                If D_TBL.Rows.Count > 0 Then
    '                    TXT_SHITEN_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("MEINA"), "")
    '                    TXT_HINCD.Tag = TXT_HINCD.Text
    '                Else
    '                    MsgBox("その入庫区分CDは登録されていません！", vbExclamation, "確　認")
    '                    TXT_SHITEN_NAME.Text = ""
    '                    TXT_HINCD.Focus() '.Focus()
    '                    TXT_HINCD.SelectAll()
    '                    TXT_HINCD.Tag = ""
    '                End If
    '            Else
    '                TXT_SHITEN_NAME.Text = ""
    '            End If
    '        End If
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
    ''' ListView セット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_SET()
        Try
            '表示設定
            FNC_KEY.KeySets(0).Item(10).Enabled = True
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_GET_CLR
            '
            'リスト設定
            'Call Utl_COM.FNC_CNF_LST(D_DAT_TBL, SHT_CC_F101)
            '
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Rows.Count) & " 件"
            Utl_COM.FNC_PRM_SAV(Me, 1, Owner.Name & "_" & Name, D_PRG_VER)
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
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_NTL_CLR
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_NUT
            'LST_VIW.Clear()
            '
            TXT_HINCD.Focus()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            'LST.Clear()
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
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN()
        Dim D_FND_IDX As Integer = 0
        '
        Try
            '
            If Not IsNothing(SHT_CC_F101.SelectedRows) Then
                For Each selectedRow As Row In Me.SHT_CC_F101.SelectedRows
                    D_FND_IDX = selectedRow.Index
                Next
                '
                '行が0のときは処理をしない
                If D_DAT_TBL.Rows.Count > 0 Then
                    'If Owner Is f Then
                    Try
                        CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL.Rows(D_FND_IDX))
                        Me.Close()
                        D_DAT_TBL.Clear()
                    Catch ex As Exception

                    End Try

                End If
                '
            End If
            '

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally

        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


#End Region

End Class