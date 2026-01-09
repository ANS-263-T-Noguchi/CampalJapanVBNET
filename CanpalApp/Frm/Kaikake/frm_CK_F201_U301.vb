Imports Common
Imports System.Windows.Forms
Imports GrapeCity.Win.MultiRow

''****************************************************************************************************
''*
''* Summary         : 入荷仕入買掛計上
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
' ''' 入荷仕入買掛計上
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CK_F201_U301
    Implements IntCmnFrm

#Region "Member Variable"
    Private Enum D_RCV_LST_IDX As Integer
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        TXT_SIIRE_CD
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
    Private D_PRG_VER As String = "Ver.2016.06.01"

    ''' <summary>
    ''' プログラムID
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CK_F201_U301"

    ''' <summary>
    ''' カウント
    ''' </summary>
    ''' <remarks></remarks>
    Private D_CNT As Long = 100

    'Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    'Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID

    'Public Property PRG_TITLE As String Implements IntCmnFrm.PRG_TITLE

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
            ' フォーカスイベント
            AddHandler TXT_SHIIRE_CD.GotFocus, AddressOf Me.TXT_GotFocus

            AddHandler TXT_NYUKABI.GotFocus, AddressOf Me.TXT_GotFocus
            AddHandler TXT_SHIIRE_CD.Leave, AddressOf Me.TXT_Key_Leave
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

                Case TXT_SHIIRE_CD.Name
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
 

    

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Utl_COM.P_FRM_WIT.Hide()
            Me.Show()
            Me.Activate()
            TXT_NYUKABI.Focus()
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
            TXT_NYUKABI.Focus()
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
            TXT_NYUKABI.Focus()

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
    ''' F9 処理
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_F09()
        Try
            Call FNC_CMD_UPD(0)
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
            Call UTL_RPT.FNC_SAV_CSV(D_SAV_SQL, "入荷仕入買掛計上")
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
        'If D_AUT Then
        '    Call FNC_CMD_UPD(0)
        'End If
        TXT_NYUKABI.Focus()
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
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, "入荷仕入買掛計上")
            Utl_COM.FNC_PRM_LOD(Me, 1, Owner.Name & "_" & Name, D_PRG_VER)
            '
            For Each D_CTL In Me.Controls
                Select Case TypeName(D_CTL)
                    Case "GcMask", "GcNumber", "GcDate", "GcDateTime", "GcComboBox", "LibraryComboBox", "CustomComboBox"
                        If Not Utl_COM.FNC_CNV_NUL(D_CTL.Value, "").ToString = "" AndAlso Not Utl_COM.FNC_CNV_NUL(TXT_SHIIRE_CD.Text, "").ToString = D_SOUKO Then
                            D_AUT = True
                        End If
                    Case "GcTextBox"
                        If Not D_CTL.Text = "" Then
                            D_AUT = True
                        End If
                End Select
            Next
            TXT_SHIIRE_CD.Text = D_SOUKO
            '
            Call Ctl_MOD_IFO1.FNC_SET_MOD("I")
            Common.Utl_COM.FNC_PRM_LOD(Me, 1, Name & "_" & Name, D_PRG_VER)
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, "I")
            '
            D_SQL = "[SPC_CC_F201_I302] " & Utl_COM.C_USR_IDS & ",'Frm_CK_F201_U301'," & Utl_RDB.FNC_SQL_VAL(TXT_NYUKABI) & "," & Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD)
            Dim P_FND_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)

            If P_FND_TBL.Rows.Count > 0 Then

                TXT_NYUKABI.Value = DateTime.Parse(Microsoft.VisualBasic.Right(Microsoft.VisualBasic.Left("" & P_FND_TBL.Rows(0).Item("CNT_VALUE"), 12), 8))
                'TXT_NYUKOBI_TO.Text = Microsoft.VisualBasic.Right(Microsoft.VisualBasic.Left("" & P_FND_TBL.Rows(0).Item("PRM02"), 10), 8)

            End If
            ' ''
            'DSP_総件数.Text = Format(Nothing, "#,#")
            'DSP_PAGES.Text = ""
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
                Case Me.TXT_SHIIRE_CD.Name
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

                Case TXT_SHIIRE_CD.Name
                    D_SQL = "EXECUTE SPC_CC_M005_FND1  " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M005_F01(D_RCV_LST_IDX.TXT_SIIRE_CD, D_SQL, True, Me.Name)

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
                Case D_RCV_LST_IDX.TXT_SIIRE_CD
                    TXT_SHIIRE_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("仕入先CD"), "")
                    DSP_SHIIRE_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("仕入先名"), "")


                    'Case D_RCV_LST_IDX.TXT_SIIRE_CD   '入庫場所
                    '    TXT_SHIIRE_CD.Text = Utl_COM.FNC_CNF_NUM(Utl_COM.FNC_CNV_NUL(P2("倉庫CD"), 0), 1, 2)
                    '    'TXT_入庫場所支店CD.Text = Utl_COM.FNC_CNV_NUL(P2.Rows(P3).Item("仕入先支店CD"), 0)
                    '    DSP_SHIIRE_CD.Text = Utl_COM.FNC_CNV_NUL(P2("倉庫名"), 0)
                    '    '
                    '    SUB_REF_001(0)
                    '    '
                    '    TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text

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
    ''' 仕入先検索
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_001(ByVal P1 As Integer)
        Dim D_STS As Integer = 0

        Try
            If P1 = 0 OrElse P1 = 2 Then
                If Not Utl_COM.FNC_CNV_NUL(TXT_SHIIRE_CD.Tag, "").ToString.Equals(TXT_SHIIRE_CD.Text) Then 'OrElse Not TXT_入庫場所支店CD.Tag.Equals(TXT_入庫場所支店CD.Text) Then

                    If Not (TXT_SHIIRE_CD.Text.Equals("")) Then 'AndAlso TXT_入庫場所支店CD.Text.Equals("")) Then
                        D_SQL = "SPC_CC_M005_INQ1 " & _
                          Common.Utl_COM.FNC_UPD_USR & "," & _
                        "'" & D_PRG_ID & "'," & _
                         Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD)
                        Dim D_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)
                        '
                        If D_TBL.Rows.Count > 0 Then
                            DSP_SHIIRE_CD.Text = Common.Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                            TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                            'If Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_KBN"), "") = "1" Then
                            '    DSP_SHIIRE_CD.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                            '    '
                            '    TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                            '    'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            'Else
                            '    DSP_SHIIRE_CD.Text = ""
                            '    TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                            '    'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            '    '
                            '    MsgBox("その入庫場所は入庫場所指定可能ではありません！", vbExclamation, "確　認")
                            '    '
                            '    If P1 = 2 Then
                            '        'TXT_入庫場所支店CD.Focus()
                            '        'TXT_入庫場所支店CD.SelectAll()
                            '    Else
                            '        TXT_SHIIRE_CD.Focus()
                            '        TXT_SHIIRE_CD.SelectAll()
                            '    End If
                            'End If
                        Else
                            DSP_SHIIRE_CD.Text = ""
                            TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                            'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                            '
                            MsgBox("その仕入先は存在しません！", vbExclamation, "確　認")
                            If P1 = 2 Then
                                'TXT_入庫場所支店CD.Focus()
                                'TXT_入庫場所支店CD.SelectAll()
                            Else
                                TXT_SHIIRE_CD.Focus()
                                TXT_SHIIRE_CD.SelectAll()
                            End If
                        End If
                    Else
                        DSP_SHIIRE_CD.Text = ""
                        TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text

                    End If
                End If
                '
                TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text

            ElseIf P1 = 1 Then
                If Not Utl_COM.FNC_CNV_NUL(TXT_SHIIRE_CD.Tag, "").ToString = TXT_SHIIRE_CD.Text Then
                    DSP_SHIIRE_CD.Text = ""
                    '
                    If TXT_SHIIRE_CD.Text.Length > 0 Then
                        D_SQL = "SPC_CC_M005_INQ1 " & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SHIIRE_CD)
                        Dim D_TBL As DataTable = Utl_RDB.FNC_GET_TBL(D_SQL)

                        'D_STS = Utl_COM.FNC_EXI_COD("KC_M005", TXT_STOCK_BACD)
                        If D_TBL.Rows.Count <= 0 Then
                            '
                            MsgBox("その仕入先は存在しません！", vbExclamation, "確　認")
                            '
                            TXT_SHIIRE_CD.Focus()
                            TXT_SHIIRE_CD.SelectAll()
                            '
                        End If
                        '
                        TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                    Else
                        'TXT_入庫場所支店CD.Text = ""
                        '
                        TXT_SHIIRE_CD.Tag = TXT_SHIIRE_CD.Text
                        'TXT_入庫場所支店CD.Tag = TXT_入庫場所支店CD.Text
                        TXT_SHIIRE_CD.Focus()
                        TXT_SHIIRE_CD.SelectAll()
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

            If IsNothing(TXT_NYUKABI.Value) Then
                Call Utl_Err.FNC_ERR_ADD(TXT_NYUKABI, LBL_NYUKABI, "入荷日を入力してください！") '  "入庫日を入力してください！")
                D_RTN = False
            End If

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
    Private Sub FNC_CMD_UPD(ByVal P1 As Integer)
        Dim D_SQL As String = ""
        Dim D_NUM As Long = 0
        '
        '
        Try
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            If Not FNC_SCR_CHK() Then
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_SUB
            End If
            '
            Dim D_MSG_RTN As System.Windows.Forms.DialogResult = MessageBox.Show(Common.CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            If D_MSG_RTN.Equals(DialogResult.No) Then
                Exit Sub
            End If
            'LBL_LST_MSG.ForeColor = CNS_COM.C_LST_GET_CLR
            'LBL_LST_MSG.Text = CNS_COM.C_MSG_SRC_WIT
            '
            ''
            D_SPC = "SPC_CK_F201_U302 "

            D_SQL = D_SPC & " " & _
            Common.Utl_COM.FNC_UPD_USR & "," & _
                    "'" & D_PRG_ID & "'," & _
                   Utl_RDB.FNC_SQL_VAL(TXT_NYUKABI) & "," & _
            Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_CNV_NUL(TXT_SHIIRE_CD.Text, ""))

            Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SRC_WIT)
            Call Utl_COM.P_FRM_WIT.show()

            ' ''
            ''CSV保存用
            D_SAV_SQL = D_SQL
            '
            Dim D_DAT_SET As DataSet = Utl_RDB.FNC_GET_DAT(D_SQL)
            ''
           
            If D_DAT_SET.Tables(0).Rows.Count > 0 Then

                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_DAT_SET.Tables(0).Rows.Count - 1 Step 1
                    Select Case D_DAT_SET.Tables(0).Rows(I).Item("id")
                        Case Else
                            Call Utl_Err.ErrorControlAdd(Nothing, Nothing, D_DAT_SET.Tables(0).Rows(I).Item("message"))

                    End Select
                Next I
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                Exit Sub
            Else
                MessageBox.Show("買掛計上更新が実施されました。登録=" & Utl_COM.FNC_CNV_NUL(D_DAT_SET.Tables(1).Rows(0).Item("登録"), "0") & "件　更新=" & Utl_COM.FNC_CNV_NUL(D_DAT_SET.Tables(1).Rows(0).Item("更新"), "0") & "件", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
                '
                TXT_NYUKABI.Focus()
                '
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
            TXT_NYUKABI.Focus()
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

    '
#End Region
    

    Public Property FIRST_CTRL As Control Implements IntCmnFrm.FIRST_CTRL

    Public Property PRG_ID As String Implements IntCmnFrm.PRG_ID

    Public Property PRG_TITLE As String Implements IntCmnFrm.PRG_TITLE

    Private Sub LBL_NYUKOBI_Click(sender As Object, e As EventArgs) Handles LBL_NYUKABI.Click

    End Sub

    Private Sub TXT_NYUKOBI_FR_ValueChanged(sender As Object, e As EventArgs) Handles TXT_NYUKABI.ValueChanged

    End Sub
End Class