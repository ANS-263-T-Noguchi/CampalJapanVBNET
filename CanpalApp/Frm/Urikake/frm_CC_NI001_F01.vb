'****************************************************************************************************
'*
'* Summary         : 入金データ照会
'*
'* Create Date     : 2016/05/25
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
''' 入金データ照会
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_NI001_F01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn


#Region "インターフェース"
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE

    Public Property ADD_FLG As Boolean Implements intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements intKenKbn.USE_FLG
#End Region

#Region "セルアイテム名"

    Const C_CEL_NYUKIN_NO As String = "DSP_NYUKIN_NO"
    Const C_CEL_NYUKIN_DAY As String = "DSP_NYUKIN_DAY"
    Const C_CEL_SEIKYU_CD As String = "DSP_SEIKYU_CD"
    Const C_CEL_SEIKYU_CD_2 As String = "DSP_SEIKYU_CD_2"
    Const C_CEL_SEIKYU_NAME As String = "DSP_SEIKYU_NAME"
    Const C_CEL_NYUKIN_KBN As String = "DSP_NYUKIN_KBN"
    Const C_CEL_AMOUNT As String = "DSP_AMOUNT"
    Const C_CEL_KESAI_DAY As String = "DSP_KESAI_DAY"
    Const C_CEL_BIKO As String = "DSP_BIKO"

#End Region

#Region "内部変数"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?

#End Region

#Region "Member Variable"

    ' ''' <summary>
    ' ''' キー項目
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Enum D_RCV_LST_IDX As Integer
    '
    'End Enum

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


    ' ''' <summary>
    ' ''' プログラムID
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private D_PRG_ID As String = "frm_CC_JU001_F01"

    ' ''' <summary>
    ' ''' プログラム名
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private D_PRG_TITLE As String = "受注照会"


    ''' <summary>
    ''' 検索SQL(デフォルト)
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_DEF_SQL As String = "EXECUTE SPC_CU_F801_FND1 "

    ''' <summary>
    ''' 出力ファイル名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_CSV_FIL_NME As String = "入金照会"

#End Region


#Region "Public Property"
    ''' <summary>
    ''' 売掛金元帳からの画面起動チェック
    ''' </summary>
    ''' <remarks></remarks>
    Private P_CC_F803 As Boolean = False
    ''' <summary>
    ''' 売掛金元帳からの画面起動チェック処理変数セット
    ''' </summary>
    ''' <value>起動処理(T:検索する F:検索しない)</value>
    ''' <remarks></remarks>
    Public WriteOnly Property CC_F803 As Boolean
        Set(value As Boolean)
            P_CC_F803 = value
        End Set
    End Property

    ''' <summary>
    ''' キー（入金日）
    ''' </summary>
    ''' <remarks></remarks>
    Private P_NYUKIN_DAY As Date? = Nothing
    ''' <summary>
    ''' キー(入金日)セット
    ''' </summary>
    ''' <value>入金日</value>
    Public WriteOnly Property NYUKIN_DAY As Date?
        Set(value As Date?)
            P_NYUKIN_DAY = value
        End Set
    End Property

    ''' <summary>
    ''' キー（請求先CD）
    ''' </summary>
    ''' <remarks></remarks>
    Private P_SEIKYU_CD As String = ""
    ''' <summary>
    ''' キー(請求先CD)セット
    ''' </summary>
    ''' <value>請求先CD</value>
    ''' <remarks></remarks>
    Public WriteOnly Property SEIKYU_CD As String
        Set(value As String)
            P_SEIKYU_CD = value
        End Set
    End Property
    ''' <summary>
    ''' キー（請求先支店CD）
    ''' </summary>
    ''' <remarks></remarks>
    Private P_SEIKYU_CD_2 As String = ""
    ''' <summary>
    ''' キー(請求先支店CD)セット
    ''' </summary>
    ''' <value>請求先CD支店</value>
    ''' <remarks></remarks>
    Public WriteOnly Property SEIKYU_CD_2 As String
        Set(value As String)
            P_SEIKYU_CD_2 = value
        End Set
    End Property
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

#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = PRG_TITLE + Space(5) + D_PRG_VER + "(" + PRG_ID + ")"

            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If
            '----------------------------------------------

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

    '    Private Sub LST_SearchResult_DoubleClick(ByVal sender As Object, ByVal e As EventArgs)
    '        Try
    '            Call FNC_LST_RTN()
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    '    Private Sub LST_SearchResult_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
    '        Try
    '            If e.KeyCode.Equals(Keys.Enter) Then
    '                Call FNC_LST_RTN()
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Common.Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Common.Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            TXT_NYUKIN_DAY_FR.Focus()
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

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)
        '
        Try
            Select Case sender.Name
                'Case TXT_TANCD.Name
                '    Call SUB_REF_TANCD()
                'Case TXT_SYUKA_SOKO.Name
                '    Call SUB_REF_SYUKA_SOKO()
                '    '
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
            'TXT_NYUKIN_DAY_FR.Focus()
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
            'SHT_明細.Focus()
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
            Call FNC_SCR_INT()
            Call FNC_MRS_INT()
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
            STT_MSG.Panels(1).Text = ""
            '
            Select Case ActiveControl.Name
                'Case TXT_TOKUI_CD.Name, TXT_TOKUI_CD_2.Name
                '    'M002
                '    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_TOKUI_CD, D_SQL, False, Me.Name)
                'Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                '    'M004
                '    D_SQL = "EXECUTE SPC_CC_M004_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M004_F01(D_RCV_LST_IDX.TXT_NONYU_CD, D_SQL, False, Me.Name)
                'Case TXT_TANCD.Name
                '    'SYS_M202
                '    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_TANCD, D_SQL, False, Me.Name)
                '    '
                'Case TXT_SYUKA_SOKO.Name
                '    'CC_M010
                '    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                '    '
                'Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                '    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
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
            '
            Call FNC_LST_RTN()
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
            D_SAV_SQL = FNC_CMD_SQL(9)
            '
            If Not D_SAV_SQL.Equals("") Then
                Call Common.UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, Common.Utl_COM.FNC_CNV_FIL_NAM(C_CSV_FIL_NME))
            End If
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

#Region "Processing Code"

#Region "init"

    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        ImeMode = ImeMode.Off
        Call FNC_PRG_INT()
        '
        If D_AUT Then 'オート検索
            Call FNC_CMD_SCH(0)
        End If
        '
        TXT_NYUKIN_DAY_FR.Focus()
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
    Private Sub FNC_PRG_INT()
        Try
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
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
			'FNC_KEY.KeySets(0).Item(10).Enabled = False
            FNC_KEY.KeySets(0).Item(11).Text = Common.CNS_COM.C_BTN_MSG_RTN
            '--------------------------------------------------------
            'キー変数の初期化
            '--------------------------------------------------------
            'Call SUB_KEY_CLR()
            '
            '----------------------------------------------
            ' 初期値セット(呼び出し時のみ取込日にセット)
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            '
            Me.TXT_TORIKOMI_DAY_FR.Value = D_S001_001
            Me.TXT_TORIKOMI_DAY_TO.Value = D_S001_001
            '
            '--------------------------------------------------------
            ' 売掛金元帳空の呼び出しの場合、オート検索するようにする
            '--------------------------------------------------------
            If P_CC_F803 Then
                '
                '入金日を指定
                Me.TXT_NYUKIN_DAY_FR.Value = P_NYUKIN_DAY
                Me.TXT_NYUKIN_DAY_TO.Value = P_NYUKIN_DAY
                '
                '取込日が入力されていると表示されないためクリアする
                Me.TXT_TORIKOMI_DAY_FR.Value = Nothing
                Me.TXT_TORIKOMI_DAY_TO.Value = Nothing
                '
                '請求先コードの指定
                Me.TXT_SEIKYU_CD.Text = P_SEIKYU_CD
                Me.TXT_SEIKYU_CD_2.Text = P_SEIKYU_CD_2
                '
                '請求先名はクリア
                Me.TXT_SEIKYU_NAME.Text = ""
                '
                D_AUT = True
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
    ''' ハンドラ削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        'Dim D_IDX As Integer = 0
        'Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
        '    TXT_NYUKIN_DAY_FR, TXT_TOKUI_CD_2, _
        '    TXT_NONYU_CD, TXT_NONYU_CD_2, _
        '    TXT_TANCD, TXT_SYUKA_SOKO _
        '    }

        ''
        'For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '    'RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '    RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        'Next
        ''
        'RemoveHandler CMB_TORI_KBN.GotFocus, AddressOf CMB_GotFocus
    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        'Dim D_IDX As Integer = 0
        'Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
        '     TXT_TOKUI_CD, TXT_TOKUI_CD_2, _
        '    TXT_NONYU_CD, TXT_NONYU_CD_2, _
        '    TXT_TANCD, TXT_SYUKA_SOKO _
        '            }
        ''
        'For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
        '    'AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
        '    AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        'Next
        ''
        'AddHandler CMB_TORI_KBN.GotFocus, AddressOf CMB_GotFocus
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
            '--------------------------------------------------------
            '- 検索条件部クリア
            '--------------------------------------------------------
            Call FNC_LST_CLR()
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            '
            CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            DSP_総件数.Text = Format(Nothing, "#,#")
            DSP_PAGES.Text = ""
            '
            If Val("" & CMB_表示件数.Text) = 0 Then
                CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            End If
            '
            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            'D_S001_001 = UTL_MST.FNC_REF_S001_001()
            ''
            'Me.TXT_TORIKOMI_DAY_FR.Value = D_S001_001
            'Me.TXT_TORIKOMI_DAY_TO.Value = D_S001_001
            '
            '--------------------------------------------------------
            'キー変数の初期化
            '--------------------------------------------------------
            'Call SUB_KEY_CLR()
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            Me.CMB_NYUKIN.IsSystemLibrary = True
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

#Region "end"

    ''' <summary>
    ''' プログラム終了
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_END()
        Try
            Call Common.Utl_Err.FNC_ERR_INT()
            Call Common.Utl_RDB.FNC_DPS_DAT(D_DAT_TBL)
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "check"

    ''' <summary>
    ''' 画面入力値検査
    ''' </summary>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK() As Boolean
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
            ''全て空欄の場合エラー
            'If (IsNothing(TXT_NYUKIN_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_NYUKIN_DAY_TO.Value)) AndAlso _
            '   (IsNothing(TXT_TORIKOMI_DAY_FR.Value)) AndAlso _
            '   (IsNothing(TXT_TORIKOMI_DAY_TO.Value)) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_SEIKYU_CD.Text, 0)) = 0) AndAlso _
            '   (Val(Utl_COM.FNC_CNV_NUL(TXT_SEIKYU_CD.Text, 0)) = 0) AndAlso _
            '   (TXT_SEIKYU_NAME.Text.Trim().Equals("")) Then
            '    Call Utl_Err.FNC_ERR_ADD(TXT_NYUKIN_DAY_FR, LBL_NYUKIN_DAY, CNS_COM.C_MSG_MST_INP)
            '    D_RTN = False
            'End If
            '
            'If CMB_表示件数.SelectedIndex = -1 Then
            '    Call Utl_Err.FNC_ERR_ADD(CMB_表示件数, LBL_表示件数, CNS_COM.C_MSG_MST_INP)
            '    D_RTN = False
            'End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function

#End Region

#Region "Execute"

    ''' <summary>
    ''' data search
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_CMD_SCH(ByVal P1 As Integer)
        Dim D_SQL As String = ""
        Dim D_DAT_CNT As Integer = 0 'データ件数
        'Dim D_NUM As Long = 0
        '
        Try
            'LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
            'LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_WIT
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            '
            Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
            Call Common.Utl_COM.P_FRM_WIT.show()

            D_SQL = FNC_CMD_SQL(P1)
            '
            D_DAT_TBL = Common.Utl_RDB.FNC_GET_DAT(D_SQL)
            '
            If D_DAT_TBL.Tables(0).Rows.Count > 0 Then
                '
                If P1 = 0 Then 'F9:実行
                    TXT_PAGE.Text = 1
                    TXT_mPAGE.Text = Math.Round((D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数") / D_CNT) + 0.9999, 0)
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
                DSP_SUM_AMOUNT.Text = ""
                '
            End If
            '
            D_DAT_CNT = Me.D_DAT_TBL.Tables.Count
            '
            If D_DAT_CNT <> 0 Then
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
                TXT_NYUKIN_DAY_FR.Focus()
                '
            End If
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            '
            SHT_明細.ResumeLayout()
            Call Common.Utl_COM.P_FRM_WIT.Hide()
            '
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
        Dim D_NUM As Long = 0
        Try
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
            ElseIf P1 = 9 Then 'F11:CSV出力
                D_NUM = 0
                '
            End If
            '
            '--------------------------------------------------------
            ' SQL設定
            '--------------------------------------------------------
            'SQLがセットされてない場合、デフォルトのSQL指定
            If D_SPC.Equals("") Then
                D_SPC = C_DEF_SQL & _
                        Utl_COM.FNC_UPD_USR
            End If
            '
            D_SQL = D_SPC & "," & _
                    D_CNT & "," & _
                    D_NUM & ","

            If Not (P1 = 9) Then
                '参照実行時
                D_SQL = D_SQL & "0,"
            Else
                'CSV出力の場合
                D_SQL = D_SQL & "9,"
            End If

            '検索条件
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_DAY_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_NYUKIN_DAY_TO) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_TORIKOMI_DAY_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_TORIKOMI_DAY_TO) & ","
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD) & "," _
                          & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_CD_2) & "," _
                          & Common.Utl_RDB.FNC_SQL_VAL(TXT_SEIKYU_NAME) & ","
            '
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(CMB_NYUKIN) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_KESSAI_DAY_FR) & ","
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_KESSAI_DAY_TO) & ","

            D_SQL = D_SQL & " 2"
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

            'LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
            '
            'Call Common.Utl_COM.FNC_CNF_LST(D_DAT_TBL.Tables(0), LST_VIW) 'リスト設定
            '
            'LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Tables(0).Rows.Count) & " 件"
            '
            '
            SHT_明細.SuspendLayout()
            '
            Call FNC_MRS_INT()
            SHT_明細.RowCount = D_DAT_TBL.Tables(0).Rows.Count
            For D_IDX = 0 To D_DAT_TBL.Tables(0).Rows.Count - 1 Step 1
                With D_DAT_TBL.Tables(0).Rows(D_IDX)
                    SHT_明細.Rows(D_IDX).Cells("DSP_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("_sys_RowNum"), 0)
                    '
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_NYUKIN_NO).Value = Utl_COM.FNC_CNV_NUL(.Item("入金No"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_NYUKIN_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("入金日"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_SEIKYU_CD).Value = Utl_COM.FNC_CNV_NUL(.Item("請求先CD"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_SEIKYU_CD_2).Value = Utl_COM.FNC_CNV_NUL(.Item("請求先CD_2"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_SEIKYU_NAME).Value = Utl_COM.FNC_CNV_NUL(.Item("請求先名"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_NYUKIN_KBN).Value = Utl_COM.FNC_CNV_NUL(.Item("入金種別名"), "")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_AMOUNT).Value = Utl_COM.FNC_CNV_NUL(.Item("入金金額"), Nothing)
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_KESAI_DAY).Value = Format(Utl_COM.FNC_CNV_NUL(.Item("決済日"), Nothing), "yy/MM/dd")
                    SHT_明細.Rows(D_IDX).Cells(C_CEL_BIKO).Value = Utl_COM.FNC_CNV_NUL(.Item("備考"), "")
                    '
                    If D_IDX = 0 Then
                        Me.DSP_SUM_AMOUNT.Value = Utl_COM.FNC_CNV_NUL(.Item("合計金額"), Nothing)
                    End If

                End With
            Next
            '
            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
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
            'LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_NTL_CLR '表示設定
            'LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_NUT
            'LST_VIW.Clear()
            SHT_明細.SuspendLayout()

            Call FNC_MRS_INT()

            TXT_NYUKIN_DAY_FR.Focus()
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
    ''' ListView データなし
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_NOT()
        Try
            'LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_NOT_CLR '表示設定
            'LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_NOT
            ''
            'LST_VIW.Clear() 'リスト設定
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

#Region "Recive List"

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
                'Case D_RCV_LST_IDX.TXT_TOKUI_CD
                '    TXT_TOKUI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先CD"), "")
                '    TXT_TOKUI_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先支店CD"), "")
                '    '
                'Case D_RCV_LST_IDX.TXT_NONYU_CD
                '    TXT_NONYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先CD"), "")
                '    TXT_NONYU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先支店CD"), "")
                '    '
                'Case D_RCV_LST_IDX.TXT_TANCD
                '    TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), "")
                '    '
                '    Call SUB_KEY_CLR()
                '    Call SUB_REF_TANCD()
                '    '
                'Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                '    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                '    '
                '    Call SUB_KEY_CLR()
                '    Call SUB_REF_SYUKA_SOKO()
                '    '
                'Case D_RCV_LST_IDX.TXT_HINCD

            End Select
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

    ''' <summary>
    ''' リスト返却
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_RTN()
        Dim D_FND_IDX As Integer = 0
        '
        Try
            'If Not IsNothing(SHT_社員マスタ.SelectedRows) Then
            '    For Each selectedRow As Row In Me.SHT_社員マスタ.SelectedRows
            '        D_FND_IDX = selectedRow.Index
            '    Next
            '    '
            '    '行が0のときは処理をしない
            '    If D_DAT_TBL_MLT.Rows.Count > 0 Then
            '        CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL_MLT.Rows(D_FND_IDX))
            '        Me.Close()
            '    End If
            '    '
            'End If
            'If Not IsNothing(LST_VIW.FocusedItem) Then
            '    D_FND_IDX = LST_VIW.FocusedItem.Index
            'End If
            '
            If SHT_明細.Rows.Count = 0 Then
                Exit Sub
            End If
            '
            If IsNothing(SHT_明細.SelectedRows) Then
                Exit Sub
            End If
            '
            For Each selectedRow As Row In Me.SHT_明細.SelectedRows
                D_FND_IDX = selectedRow.Index
            Next
			'
			If Owner.Name = "frm_MENU" Then
				Dim L_FRM As frm_CC_NI001_I01 = Nothing
				Try
					L_FRM = New frm_CC_NI001_I01(D_DAT_TBL.Tables(0).Rows(D_FND_IDX).Item("入金No").ToString)
					L_FRM.PRG_ID = L_FRM.Name
					L_FRM.PRG_TITLE = "入金入力"
					L_FRM.ShowDialog(Me)

				Catch ex As Exception

				Finally
					If L_FRM IsNot Nothing Then
						L_FRM.Dispose()
					End If
				End Try
			ElseIf Owner.Name = "frm_CC_JU001_I01" OrElse Owner.Name = "frm_CC_JU003_I01" OrElse Owner.Name = "frm_CC_NI001_I01" Then
				CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL.Tables(0).Rows(D_FND_IDX))
				D_DAT_TBL.Clear()
				Me.Close()
				'ElseIf Owner.Name = "frm_MENU" Then
			End If


			'
		Catch ex As Exception
			Call Common.Utl_COM.FNC_ERR_RTN(ex)
			'
		Finally
			'D_DAT_TBL.Clear()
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
#Region "Event Code (MultiRow)"

    ''' <summary>
    ''' CellContent Click
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SHT_明細_CellContentDoubleClick(sender As Object, e As CellEventArgs) Handles SHT_明細.CellContentDoubleClick
        Dim D_Code As String = ""
        '
        Try
            Call FNC_LST_RTN()
            'Select Case e.Scope
            '    Case GrapeCity.Win.MultiRow.CellScope.Row
            '        D_Code = sender.Rows(e.RowIndex).Cells(e.CellIndex).Value()
            '        Call FNC_LST_RTN()
            'End Select
            '
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


#End Region

#End Region

#Region "KEYチェック"

    ' ''' <summary>
    ' ''' キーの追加
    ' ''' </summary>
    ' ''' <param name="P1">ID</param>
    ' ''' <param name="P2">テキスト</param>
    ' ''' <remarks></remarks>
    'Private Sub SUB_KEY_ADD(ByVal P1 As Integer, ByVal P2 As String)
    '    D_KEY(P1) = P2
    'End Sub

    ' ''' <summary>
    ' ''' キー変更チェック
    ' ''' </summary>
    ' ''' <param name="P1">ID</param>
    ' ''' <param name="P2">テキスト</param>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Private Function FNC_KEY_CHK(ByVal P1 As Integer, ByVal P2 As String) As Boolean
    '    If D_KEY(P1).Equals(P2) Then
    '        Return False
    '    Else
    '        Return True
    '    End If
    'End Function

    ' ''' <summary>
    ' ''' キーのクリア
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub SUB_KEY_CLR()
    '    Dim D_IDX As Integer = 0
    '    '
    '    '初期化
    '    ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
    '    For D_IDX = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
    '        D_KEY(D_IDX) = ""
    '    Next
    'End Sub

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

#Region "コンボフォーカス表示"

    ''' <summary>
    ''' コンボフォーカス時、ドロップダウンを表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CMB_GotFocus(sender As Object, e As EventArgs)
        Try
            If Not sender.DroppedDown Then
                sender.DroppedDown = True
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

End Class