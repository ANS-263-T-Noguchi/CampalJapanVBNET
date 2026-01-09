Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow

''****************************************************************************************************
''*
''* Summary         : 入庫入力照会
''*
''* Create Date     : 2016/04/26 
''* Author          : A263 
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
' ''' 入庫入力照会
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_SK001_F01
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
    Private D_PRG_VER As String = "Ver.2016.04.26"

    ''' <summary>
    ''' プログラムID
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_SK001_F01"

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
            ' フォーカスイベント
            AddHandler TXT_STOCK_BACD.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_SIZE.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_COLOR.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_HINCD.GotFocus, AddressOf Me.TXT_GotFocus

            AddHandler TXT_NYUKOBI_FR.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_NYUKOBI_TO.GotFocus, AddressOf Me.TXT_GotFocus
            'AddHandler TXT_HINCD.Leave, AddressOf Me.TXT_Key_Leave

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
            CMB_TORI_KBN.Focus()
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
            CMB_TORI_KBN.Focus()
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
            Call UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, "入庫検索")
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
        CMB_TORI_KBN.Focus()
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
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入庫照会")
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
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    TXT_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    TXT_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    '
                    FNC_RCV_LST = True                   '
                Case D_RCV_LST_IDX.TXT_SIZE
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    TXT_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    TXT_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
                    '
                    FNC_RCV_LST = True                   '
                Case D_RCV_LST_IDX.TXT_COLOR
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2("色"), "")
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(P2("商品名"), "")
                    TXT_COLORNAME.Text = Utl_COM.FNC_CNV_NUL(P2("色名"), "")
                    TXT_SIZENAME.Text = Utl_COM.FNC_CNV_NUL(P2("サイズ名"), "")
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
                            If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_KBN"), "") = "1" Then
                                DSP_STOCK_BACD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                                '
                                TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            Else
                                DSP_STOCK_BACD.Text = ""
                                TXT_STOCK_BACD.Tag = TXT_STOCK_BACD.Text
                                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                                '
                                MsgBox("その入庫場所は入庫場所指定可能ではありません！", vbExclamation, "確　認")
                                '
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
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
        Dim D_RTN As Boolean = True
        '
        Try
            'Call Utl_Err.FNC_ERR_INT()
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
            D_SPC = "SPC_CS_F101_F201 "

            D_SQL = D_SPC & " " & _
             D_CNT & "," & _
            D_NUM & "," & _
            Utl_RDB.FNC_SQL_VAL(TXT_NYUKOBI_FR) & "," & _
            Utl_RDB.FNC_SQL_VAL(TXT_NYUKOBI_TO) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_STOCK_BACD.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_SIZE.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_COLOR.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_NAME.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_SIZENAME.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_COLORNAME.Text, "")) & "," & _
            Utl_RDB.FNC_SQL_VAL(CMB_TORI_KBN)

            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_FND_DAT)
            Call Utl_COM.P_FRM_WIT.show()

            ' ''
            ''CSV保存用
            D_SAV_SQL = D_SQL
            '
            D_DAT_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            ''
            If D_DAT_TBL.Rows.Count > 0 Then
                SHT_CC_F101.DataSource = D_DAT_TBL
                Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)

                If P1 = 0 Then 'F9:実行
                    TXT_PAGE.Text = 1
                    TXT_mPAGE.Text = Int((D_DAT_TBL.Rows(0).Item("_sys_件数") / D_CNT) + 0.9999)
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
                DSP_総件数.Text = Format(D_DAT_TBL.Rows(0).Item("_sys_件数"), "#,#")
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
            CMB_TORI_KBN.Focus()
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
                    CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL.Rows(D_FND_IDX))
                    Me.Close()
                End If
                '
            End If
            '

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


#End Region
    '#Region "Common"

    '    '*********************************************************************************************************
    '    '*
    '    '*  作成日　：2015/11/30
    '    '*  作成者　：金内
    '    '*
    '    '*  処理概要：Datagridの項目幅保存
    '    '*
    '    '*  引数　　：1.Datagrid
    '    '*            2.ﾌｧｲﾙ名
    '    '*
    '    '*  戻り値　：True.正常、False.異常
    '    '*
    '    '*********************************************************************************************************
    '    ''' <summary>
    '    ''' データグリッド項目幅保存
    '    ''' </summary>
    '    ''' <param name="P1">データグリッド</param>
    '    ''' <param name="P2">ファイル名</param>
    '    ''' <remarks></remarks>
    '    Private Function FNC_SAV_DGD(ByRef P1 As DataGridView, ByVal P2 As String) As Boolean
    '        Dim D_RTN As Boolean = False
    '        Dim I As Integer = 0
    '        Dim D_STM_WIT As System.IO.StreamWriter
    '        Try
    '            If IsNothing(P1) OrElse P1.Columns.Count <= 0 OrElse P2.Equals("") Then
    '                GoTo EXIT_FUNTION
    '            End If
    '            '
    '            If Not System.IO.Directory.Exists(Application.StartupPath & "\" & CNS_COM.C_DIR_LST & "\" & "K" & "_" & Utl_COM.C_USR_IDS) Then
    '                System.IO.Directory.CreateDirectory(Application.StartupPath & "\" & CNS_COM.C_DIR_LST & "\" & "K" & "_" & Utl_COM.C_USR_IDS)
    '            End If
    '            '
    '            D_STM_WIT = New System.IO.StreamWriter(Application.StartupPath & "\" & CNS_COM.C_DIR_LST & "\" & "K" & "_" & Utl_COM.C_USR_IDS & "\" & P2 & CNS_COM.C_FIL_PRM_EXN, False, System.Text.Encoding.Default)
    '            For I = 0 To P1.Columns.Count - 1 Step 1
    '                D_STM_WIT.WriteLine(P1.Columns(I).HeaderCell.Value & "," & P1.Columns(I).Width.ToString)
    '            Next
    '            '
    '            D_RTN = True
    '            '
    '        Catch ex As Exception
    '            Utl_COM.FNC_ERR_RTN(ex)
    '        Finally
    '            If Not (D_STM_WIT Is Nothing) Then
    '                D_STM_WIT.Flush()
    '                D_STM_WIT.Close()
    '                D_STM_WIT = Nothing
    '            End If
    '        End Try
    'EXIT_FUNTION:
    '        FNC_SAV_DGD = D_RTN
    '        Exit Function
    '    End Function
    '#End Region

 
End Class