'****************************************************************************************************
'*
'* Summary         : menu
'*
'* Create Date     : 2016/04/05
'* Author          : ANS Togashi
'*
'* Last Update     : 
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports Common

''' <summary>
''' menu
''' </summary>
''' <remarks></remarks>
Public Class frm_MENU

#Region "Member Variable"
    ''' <summary>
    ''' ソリューション名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_SOL_NAME As String = "CampalApp" 'メニューボタンのフォーム格納に必要

    Dim D_TXT() As GrapeCity.Win.Editors.GcNumber
    Dim D_SQL As String = String.Empty
    'Dim D_KUBUN As Integer = Nothing

#End Region

#Region "Property"

#End Region

#Region "Constructor"

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        '
    End Sub

#End Region

#Region "Event Code"


    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = Me.Text + Space(5) + CNS_COM.D_VER '+ "(" + PRG_ID + ")
            '
            Call FNC_PRG_INT()
            '----------------------------------------------------------
            'ログイン認証画面を表示 
            '----------------------------------------------------------
            Call FNC_LGN_CHK()
            '----------------------------------------------------------
            '
            Call Utl_COM.AddCommonEvent(Me)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Frm_Show(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
            Me.Show()
            Me.Activate()
            TXT_CHOICE.Focus()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' F10キーの無効
    '    ''' </summary>
    '    ''' <param name="P1">Message</param>
    '    ''' <param name="P2">Key</param>
    '    ''' <remarks></remarks>
    '    Protected Overrides Function ProcessCmdKey(ByRef P1 As Message, ByVal P2 As Keys) As Boolean
    '        Dim D_RTN As Boolean = False
    '        '
    '        Try
    '            If P2 = Keys.F10 Then
    '                'F10キーの WINDOWS 既定のプロセスを無効化
    '                Return True
    '            Else
    '                Return MyBase.ProcessCmdKey(P1, P2)
    '            End If
    '            '
    '            D_RTN = True
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        ProcessCmdKey = D_RTN
    '        Exit Function
    '    End Function

    ''' <summary>
    ''' FunctionKeyDown
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MainFunctionKey.FunctionKeyDown
        Dim D_CTL As System.Windows.Forms.Control = Nothing
        '
        Try
            'ファンクションキーに割り付けられた設定を無効化
            e.Handled = True
            '
            Select Case e.KeyCode
                Case GrapeCity.Win.Bars.ButtonKeys.F1
                    Call FNC_PRG_SET(1) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F2
                    Call FNC_PRG_SET(2) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F3
                    Call FNC_PRG_SET(3) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F4
                    Call FNC_PRG_SET(4) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F5
                    Call FNC_PRG_SET(5) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F6
                    Call FNC_PRG_SET(6) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F7
                    Call FNC_PRG_SET(7) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F8
                    Call FNC_PRG_SET(8) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F9
                    Call FNC_PRG_SET(9) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F10
                    Call FNC_PRG_SET(10) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F11
                    Call FNC_PRG_SET(11) : e.Handled = True
                Case GrapeCity.Win.Bars.ButtonKeys.F12
                    Call FNC_PRG_END()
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
    ''' TabControl SelectedIndexChanged
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_TAB_MENU_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TAB_MENU.SelectedIndexChanged
        '
        Try
            TXT_CHOICE.Value = 0
            TXT_CHOICE.Focus()
            TXT_CHOICE.SelectAll()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Button_Click　ボタンクリック
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '
        Try
            Dim D_BTN As GrapeCity.Win.Buttons.GcButton = Nothing
            Dim D_FRM As System.Windows.Forms.Form = Nothing
            '
            Try
                '---------------------------------------------------------------
                '対応するボタンをセットする
                '---------------------------------------------------------------
                D_BTN = DirectCast(sender, GrapeCity.Win.Buttons.GcButton)
                '
                '---------------------------------------------------------------
                'ボタン内のタグを取得して、起動するフォームをセット
                '---------------------------------------------------------------
                Dim oAssembly As System.Reflection.Assembly = System.Reflection.Assembly.GetAssembly(Me.GetType)
                Dim oType As Type
                oType = CType(D_BTN.Tag, Type)
                D_FRM = System.Activator.CreateInstance(oType, System.Reflection.BindingFlags.CreateInstance, Nothing, Nothing, Nothing)
                '
                '---------------------------------------------------------------
                'フォームに名称を受け渡す（タイトル・プログラムID）
                '※ここにパラメータを追加した場合、FNC_SET_PRG()にも追加すること！
                '---------------------------------------------------------------
                If TypeOf D_FRM Is Common.IntCmnFrm Then
                    With CType(D_FRM, Common.IntCmnFrm)
                        .PRG_ID = oType.Name
                        .PRG_TITLE = D_BTN.Text
                    End With
                End If
                '---------------------------------------------------------------
                'フォーム表示
                '---------------------------------------------------------------
                FNC_MENU(D_FRM)
                '
            Catch ex As Exception
                Call Utl_COM.FNC_ERR_RTN(ex)
            End Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' TXT_CHOICE入力
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub TXT_CHOICE_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles _
    TXT_CHOICE.KeyPress
        Dim D_ID As Integer = 0
        Try
            If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Enter) Then
                e.Handled = True
                '
                If Not IsNothing(TXT_CHOICE.Value()) Then
                    '---------------------------------------------------------------
                    '99が入力された場合、メニューを閉じシステムを終了する
                    '---------------------------------------------------------------
                    If TXT_CHOICE.Value().Equals(CDec(99)) Then
                        Me.Close()
                    Else
                        If Not FNC_CHECK(TAB_MENU.SelectedIndex, TXT_CHOICE.Value()) Then
                            '---------------------------------------------------------------
                            '入力した番号に関連づいたフォームが存在しない場合エラーに
                            '---------------------------------------------------------------
                            MessageBox.Show("正しい番号を選択してください", "選択エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            '
                            TXT_CHOICE.Focus()
                            'SendKeys.Send("^(A)")
                            '
                        Else
                            '---------------------------------------------------------------
                            '入力した番号に関連づいているフォームを起動
                            '---------------------------------------------------------------
                            Call FNC_SET_PRG(TAB_MENU.SelectedIndex, CType(TXT_CHOICE.Value, Integer))
                            '
                        End If
                    End If
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#Region "Processing Code"

    ''' <summary>
    ''' TXT_CHOICE入力
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INI_PRG_SHOW()
        Dim D_ID As Integer = 0
        Try
            If Not FNC_CHECK(Utl_COM.FNC_GET_INT(Utl_COM.C_USR_GYOKBN) - 1, Utl_COM.FNC_GET_INT(Utl_COM.C_USR_PRG)) Then
                '---------------------------------------------------------------
                '入力した番号に関連づいたフォームが存在しない場合エラーに
                '---------------------------------------------------------------
                MessageBox.Show("初期設定のプログラムがメニュー上に設定されていない可能性があります。ユーザマスタの設定を確認してください。", "登録エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                '
                TXT_CHOICE.Focus()
                'SendKeys.Send("^(A)")
                '
            Else
                '---------------------------------------------------------------
                '入力した番号に関連づいているフォームを起動
                '---------------------------------------------------------------
                Call FNC_SET_PRG(TAB_MENU.SelectedIndex, Utl_COM.FNC_GET_INT(Utl_COM.C_USR_PRG))
                '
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
    ''' ログイン認証画面表示
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LGN_CHK()
        Dim D_LGN_CHK As frm_Login = Nothing
        '
        Try
            '---------------------------------------------------------------
            'データベース接続
            '---------------------------------------------------------------
            Call Utl_RDB.FNC_RDB_CON()
            '
            '---------------------------------------------------------------
            'ログイン認証画面表示
            '---------------------------------------------------------------
            D_LGN_CHK = New frm_Login()
            '
            '閉じないと他のは表示しない Frm_Login
            D_LGN_CHK.ShowDialog(Me)
            '
            ' Component によって使用されているすべてのリソースを解放します。
            D_LGN_CHK.Dispose()
            D_LGN_CHK = Nothing
            '
            '---------------------------------------------------------------
            '認証許可
            '---------------------------------------------------------------
            If Not Utl_COM.C_USR_PMN Then
                Me.Close()
                GoTo EXIT_SUB
            End If
            '
            Call FNC_PRG_INT()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' プログラム初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_INT()
        Try
            Dim D_Data As DataTable = Nothing
            Dim D_BTN As GrapeCity.Win.Buttons.GcButton = Nothing
            Dim D_BTN_LBL As GrapeCity.Win.Buttons.GcButton = Nothing
            '
            '---------------------------------------------------------------
            'ユーザーコード・権限のセット
            '---------------------------------------------------------------
            LBL_UserCode.Text = Utl_COM.C_USR_CD
            LBL_UserName.Text = Utl_COM.C_USR_NAM
            '
            'D_KUBUN = Utl_COM.P_KUBN
            '
            '---------------------------------------------------------------
            '権限ごとにメニューを生成
            '---------------------------------------------------------------
            D_SQL = "EXECUTE SPC_SYS_USR_MENU " & _
                    Utl_RDB.FNC_SQL_VAL(Utl_COM.C_USR_LVL)
            '
            D_Data = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            For Each DR_Data As DataRow In D_Data.Rows
                '---------------------------------------------------------------
                '対応するボタンをセットする
                '---------------------------------------------------------------
                Try
                    Select Case DR_Data("GYOKBN").ToString
                        Case "1"
                            D_BTN = DirectCast(CON_1.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            D_BTN_LBL = DirectCast(CON_1.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                        Case "2"
                            D_BTN = DirectCast(CON_2.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            D_BTN_LBL = DirectCast(CON_2.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                        Case "3"
                            D_BTN = DirectCast(CON_3.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            D_BTN_LBL = DirectCast(CON_3.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                        Case "4"
                            D_BTN = DirectCast(CON_4.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            D_BTN_LBL = DirectCast(CON_4.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                        Case "5"
                            D_BTN = DirectCast(CON_5.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            D_BTN_LBL = DirectCast(CON_5.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            '------------------------------------------------------------------------------------------------------------------------------
                            ''※タブが増えた場合追加
                            'Case "X" 
                            'D_BTN = DirectCast(CON_XX.Controls(String.Format("BTN_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            'D_BTN_LBL = DirectCast(CON_XX.Controls(String.Format("LBL_{0}_{1}", DR_Data("GYOKBN"), DR_Data("DISP_NO"))), GrapeCity.Win.Buttons.GcButton)
                            '------------------------------------------------------------------------------------------------------------------------------
                            '
                        Case Else
                            '-------------------------------------------------------------------------------------
                            'タブが存在しない番号が来た場合はセットしないで、次の行の対応するボタンを探しに行く。
                            '-------------------------------------------------------------------------------------
                            GoTo NEXT_BTN_SET
                    End Select
                Catch ex As Exception
                    '---------------------------------------------------------------
                    '存在しないボタンが呼び出された場合、
                    '次の行の対応するボタンを探しに行く
                    '---------------------------------------------------------------
                    GoTo NEXT_BTN_SET
                End Try
                '
                '---------------------------------------------------------------
                'Tagにフォーム格納
                '---------------------------------------------------------------
                Dim sClassName As String
                Dim sUseFlg As Int16 = 0
                Dim oType As Type
                '---------------------------------------------------------------
                'プログラムIDを取得(拡張子は不要)
                '---------------------------------------------------------------
                sClassName = Convert.ToString(DR_Data("PRG_ID").ToString)
                sUseFlg = Utl_COM.FNC_CNV_NUL(DR_Data("USE_FLG"), 0)
                '
                '---------------------------------------------------------------
                'プログラムIDが未入力の場合、
                'あるいは、利用可否(USE_FLG)=0の場合使用不可（名称は取得して表示）
                '---------------------------------------------------------------
                If sClassName.Length = 0 OrElse sUseFlg = 0 Then
                    'D_BTN.DisabledForeColor = SystemColors.ActiveCaption
                    D_BTN.Enabled = False : D_BTN.TabStop = False
                    D_BTN.Text = String.Format("{0}", DR_Data("PRG_NAME"))
                Else
                    '---------------------------------------------------------------
                    ' Dll存在チェック
                    '---------------------------------------------------------------
                    '存在する場合は、画面起動可能に、
                    '存在しない場合、画面起動・ボタン使用不可能に。
                    '---------------------------------------------------------------
                    Dim oAssembly As System.Reflection.Assembly = System.Reflection.Assembly.LoadFrom(C_SOL_NAME & ".dll")
                    oType = oAssembly.GetType(C_SOL_NAME & "." & sClassName)
                    '
                    If oType Is Nothing Then
                        'D_BTN.DisabledForeColor = SystemColors.ActiveCaption
                        D_BTN.Enabled = False : D_BTN.TabStop = False
                        D_BTN.Text = String.Format("{0}", DR_Data("PRG_NAME"))
                    Else
                        D_BTN.Enabled = True : D_BTN.TabStop = True
                        '
                        'D_BTN.Text = String.Format("{0:00} {1}", DR_Data("DISP_NO"), DR_Data("PRG_NAME"))
                        D_BTN.Text = String.Format("{0}", DR_Data("PRG_NAME"))
                        '
                        D_BTN.Tag = oType 'そのままでは起動できないのでTypeに変更しておく
                    End If
                End If
                ' 20160511 A263 初期タブの選択

                '
                '---------------------------------------------------------------
                ' ボタンの表示
                '---------------------------------------------------------------
                D_BTN.Visible = True : D_BTN_LBL.Visible = True
                '---------------------------------------------------------------
                '
                '---------------------------------------------------------------
                'ボタンにクリックイベント追加
                '---------------------------------------------------------------
                RemoveHandler D_BTN.Click, AddressOf Button_Click
                AddHandler D_BTN.Click, AddressOf Button_Click
                '---------------------------------------------------------------
                '
                '---------------------------------------------------------------
                '次のボタンのセット
                '---------------------------------------------------------------
NEXT_BTN_SET:
            Next
            '
            '---------------------------------------------------------------
            '画面の初期化プロシージャを呼び出す
            '---------------------------------------------------------------
            Call FNC_SCR_INT()
            '
            If Utl_COM.C_USR_GYOKBN <> "0" And Utl_COM.C_USR_GYOKBN <> "" Then
                TAB_MENU.SelectedIndex = CInt(Utl_COM.C_USR_GYOKBN) - 1
                If Utl_COM.C_USR_PRG <> "0" And Utl_COM.C_USR_PRG <> "" Then
                    SUB_INI_PRG_SHOW()
                End If

            End If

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
            Me.Cursor = Cursors.Hand
            TAB_MENU.Cursor = Cursors.Hand
            TXT_CHOICE.Focus()
            '
            'SendKeys.Send("^(A)")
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
            Application.Exit()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 起動フォーム設定(TXT_CHOICE)
    ''' </summary>
    ''' <param name="P1">TABPageindex</param>
    ''' <param name="P2">TXT_CHOICE Value</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_PRG(ByVal P1 As Integer, ByVal P2 As Integer)
        Dim D_BTN As GrapeCity.Win.Buttons.GcButton = Nothing
        Dim D_FRM As System.Windows.Forms.Form = Nothing
        '
        Try
            '---------------------------------------------------------------
            '対応するボタンをセットする
            '---------------------------------------------------------------
            Select Case P1 + 1.ToString
                Case "1" : D_BTN = DirectCast(CON_1.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                Case "2" : D_BTN = DirectCast(CON_2.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                Case "3" : D_BTN = DirectCast(CON_3.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                Case "4" : D_BTN = DirectCast(CON_4.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                Case "5" : D_BTN = DirectCast(CON_5.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    '------------------------------------------------------------------------------------------------------------------------------
                    ''※タブが増えた場合追加
                    'Case "X" : D_BTN = DirectCast(CON_XX.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    '------------------------------------------------------------------------------------------------------------------------------
            End Select
            '
            '---------------------------------------------------------------
            'ボタン内のタグを取得して、起動するフォームをセット
            '---------------------------------------------------------------
            Dim oAssembly As System.Reflection.Assembly = System.Reflection.Assembly.GetAssembly(Me.GetType)
            Dim oType As Type
            oType = CType(D_BTN.Tag, Type)
            D_FRM = System.Activator.CreateInstance(oType, System.Reflection.BindingFlags.CreateInstance, Nothing, Nothing, Nothing)
            '
            '---------------------------------------------------------------
            'フォームに名称を受け渡す（タイトル・プログラムID）
            '※ここにパラメータを追加した場合、Button_Clickにも追加すること！
            '---------------------------------------------------------------
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = oType.Name
                    .PRG_TITLE = D_BTN.Text
                End With
            End If
            '---------------------------------------------------------------
            'フォーム表示
            '---------------------------------------------------------------
            FNC_MENU(D_FRM)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 起動TabPage設定
    ''' </summary>
    ''' <param name="P1">起動 ID→FunctionKey</param>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_SET(ByVal P1 As Integer)
        '
        Try
            Select Case P1
                Case 1
                    '受注・手配
                    TAB_MENU.SelectedTab = TAB_01
                Case 2
                    '売上・請求
                    TAB_MENU.SelectedTab = TAB_02
                Case 3
                    '入荷・在庫
                    TAB_MENU.SelectedTab = TAB_03
                Case 4
                    '実績
                    TAB_MENU.SelectedTab = TAB_04
                Case 5
                    'マスタ
                    TAB_MENU.SelectedTab = TAB_05
                    '---------------------------------------------------------------
                    ''※タブが増えた場合追加
                    'Case XX : TAB_MENU.SelectedTab = TAB_XX
                    '---------------------------------------------------------------
                    '
                Case 99
                    '終了
                    Me.Close()
                Case Else
                    '
            End Select
            TXT_CHOICE.Focus()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Screen Check"

    ''' <summary>
    ''' 選択コードの確認
    ''' </summary>
    ''' <param name="P1">選択タブ番号（インデックス）</param>
    ''' <param name="P2">選択番号</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_CHECK(ByVal P1 As Integer, ByVal P2 As Integer) As Boolean
        Dim D_RTN As Boolean = False
        '
        Try
            Try
                'ボタンがあるか
                Dim D_BTN As GrapeCity.Win.Buttons.GcButton = Nothing
                Select Case P1 + 1.ToString
                    Case "1" : D_BTN = DirectCast(CON_1.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    Case "2" : D_BTN = DirectCast(CON_2.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    Case "3" : D_BTN = DirectCast(CON_3.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    Case "4" : D_BTN = DirectCast(CON_4.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                    Case "5" : D_BTN = DirectCast(CON_5.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                        '------------------------------------------------------------------------------------------------------------------------------
                        ''※タブが増えた場合追加
                        'Case "X" : D_BTN = DirectCast(CON_XX.Controls(String.Format("BTN_{0}_{1}", P1 + 1, P2)), GrapeCity.Win.Buttons.GcButton)
                        '------------------------------------------------------------------------------------------------------------------------------
                End Select
                '
                'ボタンは有効か
                If D_BTN.Enabled Then
                    D_RTN = True
                End If
                '
            Catch ex As Exception
                'エラーが発生したら存在しないボタン番号を指定
                D_RTN = False
            End Try
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_CHECK = D_RTN
        Exit Function
    End Function

#End Region

#Region "Menu Show"

    Private Sub FNC_MENU(ByVal P1 As Form)
        Try
            'もし関連付けているフォームが存在している場合
            If Not IsNothing(P1) Then
                '

                Dim dtmNow As DateTime
                dtmNow = DateTime.Now
                Console.WriteLine("start- " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)


                Me.Hide()                'Frm_Menu画面を隠す
                '
                Try
                    P1.ShowDialog(Me)        '画面を表示する(表示した画面が閉じない限り別の画面が表示しないようにする)
                    '
                   
                Catch ex As Exception
                    Call Utl_COM.FNC_ERR_RTN(ex)
                
                End Try
                P1.Dispose()             '表示した画面のComponent によって使用されているすべてのリソースを解放します。
                P1 = Nothing
                '
                Me.Show()                'メニュー画面表示
                '
                TXT_CHOICE.Focus()
                'SendKeys.Send("^(A)")
                '
                Me.Refresh()             '画面上の配置を毎回切れないように表示できる
                Me.Activate()            'フォームをアクティブにしフォーカスを移る
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
       

        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#End Region

  
End Class