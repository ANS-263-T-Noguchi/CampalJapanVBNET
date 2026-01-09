'****************************************************************************************************
'*
'* Summary         : 商品マスタ検索
'*
'* Create Date     : 2016/04/04
'* Author          : M.Togashi
'*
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
Imports Common
Imports System.IO

''' <summary>
''' 商品マスタ検索
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_M101_F01
    'Implements Common.IntCmnFrm

#Region "Public Property"
    Private P_SET_KBN As String = ""
    ''' <summary>
    ''' キー(セット区分)セット
    ''' </summary>
    ''' <value></value>
    ''' <remarks></remarks>
    Public WriteOnly Property SET_KBN As String
        Set(value As String)
            P_SET_KBN = value
        End Set
    End Property

    Private P_STOCK_KBN As String = ""
    ''' <summary>
    ''' キー(在庫管理区分)セット
    ''' </summary>
    ''' <value></value>
    ''' <remarks></remarks>
    Public WriteOnly Property STOCK_KBN As String
        Set(value As String)
            P_STOCK_KBN = value
        End Set
    End Property


#End Region


#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_HINCD_FR
        TXT_HINCD_TO
        TXT_SIZE_FR
        TXT_SIZE_TO
        TXT_COLOR_FR
        TXT_COLOR_TO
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
    Private D_PRG_VER As String = "Ver.2019.04.05"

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


    ''' <summary>
    ''' プログラムID
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M101_F01"

    ''' <summary>
    ''' プログラム名
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_TITLE As String = "商品マスタ検索"


    ''' <summary>
    ''' 検索SQL(デフォルト)
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_DEF_SQL As String = "EXECUTE SPC_CC_M101_FND1 "

    ''' <summary>
    ''' 出力ファイル名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_CSV_FIL_NME As String = "商品マスタ"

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
            Me.Text = D_PRG_TITLE + Space(5) + D_PRG_VER + "(" + D_PRG_ID + ")"
            Call Initialize()
            Call Common.Utl_COM.AddCommonEvent(Me)
            '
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
            TXT_HINCD_FR.Focus()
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

    '    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)
    '        '
    '        Try
    '            Select Case sender.Name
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
            TXT_HINCD_FR.Focus()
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
            LST_VIW.Focus()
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
                'Case "TXT_商品CD"
                '    D_SQL = "EXECUTE SPC_M101_FND " & Common.Utl_COM.FNC_UPD_USR & ","
                '    D_FRM = New frm_KC_M101_F01(D_RCV_LST_IDX.TXT_商品CD, D_SQL, False, Me.Name, 0)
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
            'SQLがセットされてない場合、デフォルトのSQL指定
            'If D_SPC.Equals("") Then
            '    D_SPC = C_DEF_SQL & "," & _
            '            Utl_COM.FNC_UPD_USR
            'End If
            '
            D_SAV_SQL = "[SPC_CC_M101_FND2] " & "" & _
                        Utl_COM.FNC_UPD_USR & ","
            '
            '検索条件
            D_SAV_SQL = D_SAV_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_ZATU_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_HIN_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_STOCK_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_SET_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_COST_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_ST_DAY_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_ST_DAY_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_STOP_DAY_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_STOP_DAY_TO)
            '
            Dim L_FIL_NAME As String = Common.Utl_COM.FNC_CNV_FIL_NAM(C_CSV_FIL_NME)

            Dim L_SET As DataSet = Utl_RDB.FNC_GET_DAT(D_SAV_SQL)

            Call Common.UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, L_SET.Tables(0), L_FIL_NAME)

            If L_SET.Tables.Count > 2 Then
                L_FIL_NAME = Common.Utl_COM.FNC_CNV_FIL_NAM(C_CSV_FIL_NME & "_カタログ情報")

                FNC_SAV_CSV(D_SAV_SQL, L_SET.Tables(1), L_SET.Tables(2), L_FIL_NAME)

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
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Function FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, p3 As DataTable, Optional ByVal OP1 As String = "帳票.csv") As Boolean
        Dim D_RPT_TBL As DataTable = p3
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
                If Utl_RDB.FNC_CHK_DAT(P2, True) Then
                    D_DAT_HED = ""
                    For I = 0 To P2.Rows.Count - 1 Step 1
                        For J = 0 To P2.Columns.Count - 1
                            D_DAT_HED &= """" & P2.Rows(I)(J) & ""","
                        Next
                    Next
                    ',を除く
                    D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))

                End If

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
    ''' F11 処理
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_F11()
        Try
            Call FNC_CMD_EXC2()
        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        End Try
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
        TXT_HINCD_FR.Focus()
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
            Call Common.Utl_COM.FNC_TITLE(DSP_TITLE, D_PRG_TITLE)
            '
            '--------------------------------------------------------
            'コンボボックス初期値設定
            '--------------------------------------------------------
            Call SUB_INT_CMB()            '
            '--------------------------------------------------------
            '- 検索条件部クリア
            '--------------------------------------------------------
            Call FNC_SCR_INT()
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
            Call SUB_KEY_CLR()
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
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            '--------------------------------------------------------
            '- 検索条件部クリア
            '--------------------------------------------------------
            Call FNC_LST_CLR()
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, D_PRG_TITLE)
            '
            CMB_ZATU_KBN.SelectedIndex = -1
            CMB_HIN_KBN.SelectedIndex = -1
            CMB_SET_KBN.SelectedIndex = -1
            CMB_STOCK_KBN.SelectedIndex = -1
            CMB_COST_KBN.SelectedIndex = -1
            '
            CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            DSP_総件数.Text = Format(Nothing, "#,#")
            DSP_PAGES.Text = ""
            '
            If Val("" & CMB_表示件数.Text) = 0 Then
                CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
            End If
            '
            '--------------------------------------------------------
            'キー変数の初期化
            '--------------------------------------------------------
            Call SUB_KEY_CLR()
            '
            If Not P_SET_KBN.Equals("") Then
                Me.CMB_SET_KBN._SetData(P_SET_KBN)
                'Me.CMB_SET_KBN.Enabled = False
            End If
            If Not P_STOCK_KBN.Equals("") Then
                Me.CMB_STOCK_KBN._SetData(P_STOCK_KBN)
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            Me.CMB_ZATU_KBN.IsSystemLibrary = True
            Me.CMB_SET_KBN.IsSystemLibrary = True
            Me.CMB_STOCK_KBN.IsSystemLibrary = True
            Me.CMB_COST_KBN.IsSystemLibrary = True
            '
            CMB_HIN_KBN.SQL = "SPC_CC_M110_LST1"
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
        '
        Try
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
            '--------------------------------------------------------
            ' SQL設定
            '--------------------------------------------------------
            'SQLがセットされてない場合、デフォルトのSQL指定
            If D_SPC.Equals("") Then
                D_SPC = C_DEF_SQL & "," & _
                        Utl_COM.FNC_UPD_USR
            End If
            '
            D_SQL = D_SPC & _
                    D_CNT & "," & _
                    D_NUM & "," & "0,"
            '
            '検索条件
            D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_HINCD_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SIZE_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_COLOR_NAME) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_ZATU_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_HIN_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_STOCK_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_SET_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(CMB_COST_KBN) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_ST_DAY_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_ST_DAY_TO) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_STOP_DAY_FR) & "," & _
                            Common.Utl_RDB.FNC_SQL_VAL(TXT_SALES_STOP_DAY_TO)
            '
            '--------------------------------------------------------
            '
            'D_SAV_SQL = D_SQL 'CSV保存用
            '
            D_DAT_TBL = Common.Utl_RDB.FNC_GET_DAT(D_SQL)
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
                Call FNC_LST_SET()
                '
            Else
                Call FNC_LST_NOT()
                TXT_HINCD_FR.Focus()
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
    ''' ListView セット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_SET()
        Try
            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
            '
            Call Common.Utl_COM.FNC_CNF_LST(D_DAT_TBL.Tables(0), LST_VIW) 'リスト設定
            '
            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Tables(0).Rows.Count) & " 件"
            Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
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
    ''' ListView クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LST_CLR()
        Try
            LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_NTL_CLR '表示設定
            LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_NUT
            LST_VIW.Clear()
            '
            TXT_HINCD_FR.Focus()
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
            If IsNothing(P2) Then
                GoTo EXIT_SUB
            End If
            ''
            Select Case P1
                '    Case D_RCV_LST_IDX.TXT_発注先CD
                '        Call Common.Utl_COM.FNC_SET_NUM(TXT_発注先CD, P2.Item("仕入先CD"))
                '        '
                '    Case D_RCV_LST_IDX.TXT_納入先CD
                '        If Not CMB_直送区分.Value.Equals("") Then '直納の場合は得意先Mのデータをセット
                '            Call Common.Utl_COM.FNC_SET_NUM(TXT_納入先CD, P2.Item("得意先CD"))
                '            '
                '        Else '直納でない場合は仕入先Mのデータをセット
                '            Call Common.Utl_COM.FNC_SET_NUM(TXT_納入先CD, P2.Item("仕入先CD"))
                '            '
                '        End If
                '        '
                '    Case D_RCV_LST_IDX.TXT_商品CD
                '        Call Common.Utl_COM.FNC_SET_NUM(TXT_商品CD, P2.Item("商品CD"))
                '        '
            End Select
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
            If Not IsNothing(LST_VIW.FocusedItem) Then
                D_FND_IDX = LST_VIW.FocusedItem.Index
            End If
            '
            CType(Owner, Object).FNC_RCV_LST(D_IDX, D_DAT_TBL.Tables(0).Rows(D_FND_IDX))
            D_DAT_TBL.Clear()
            Me.Close()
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

#Region "KEYチェック"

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
        ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length)
        For D_IDX = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length Step 1
            D_KEY(D_IDX) = ""
        Next
    End Sub

#End Region

#Region "インターフェース"
    'Public Property FIRST_CTRL As Control Implements Common.IntCmnFrm.FIRST_CTRL
    'Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    'Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
#End Region
#Region "Execute"
    Private Function FNC_CMD_EXC2() As Boolean
        FNC_CMD_EXC2 = False
        Dim F_RTN As Boolean = False
        Dim F_SQL As String = String.Empty

        If MsgBox("POSレジシステムに商品マスタを連携します。よろしいですか？", 292, "POS連携確認") <> 6 Then Exit Function

        Call Common.Utl_COM.P_FRM_WIT.show()
        Try
            F_SQL = "EXEC SPC_EXC_CMD000 '" & My.Settings.pathFtpExe.Trim & " 商品マスタ'"

            Dim L_SET As DataSet = Utl_RDB.FNC_GET_DAT(F_SQL)

            If Not L_SET.Tables(1).Rows(0).Item("result").ToString().Equals("0") Then
                MessageBox.Show("データの連携に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                GoTo EXIT_FUNCTION
            Else
                MessageBox.Show("データの連携が完了しました。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            Call Common.Utl_COM.FNC_ERR_RTN(ex)
        Finally
            Call Common.Utl_COM.P_FRM_WIT.Hide()
        End Try
        '
EXIT_FUNCTION:
        FNC_CMD_EXC2 = F_RTN
    End Function
#End Region

End Class