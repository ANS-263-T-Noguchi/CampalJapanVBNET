'****************************************************************************************************
'*
'* Summary         : 商品マスタメンテナンス
'*
'* Create Date     : 2016/04/14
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

' ''' <summary>
' ''' 得意先マスタメンテナンス
' ''' </summary>
' ''' <remarks></remarks>
Public Class frm_CC_M101_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn


#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        ''' <summary>
        ''' 権限区分
        ''' </summary>
        ''' <remarks></remarks>
        TXT_HINCD
        ''' <summary>
        ''' サイズ
        ''' </summary>
        ''' <remarks></remarks>
        TXT_SIZE
        ''' <summary>
        ''' 色
        ''' </summary>
        ''' <remarks></remarks>
        TXT_COLOR
        '
        ''' <summary>
        ''' 仕入先CD
        ''' </summary>
        ''' <remarks></remarks>
        TXT_SHIIRE_CD
        '
        ' ''' <summary>
        ' ''' JANCD
        ' ''' </summary>
        ' ''' <remarks></remarks>
        'TXT_JANCD_6

    End Enum

    ''' <summary>
    ''' ジャンコードの固定値
    ''' </summary>
    ''' <remarks></remarks>
    Private Const JANCD_PRE As String = "4909232"

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_M101_I01"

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
    ''' SQL
    ''' </summary>
    ''' <remarks></remarks>
    Private D_SQL_DTL As String = ""

    ''' <summary>
    ''' データテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TBL_DTL As New DataTable()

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
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_KEY As String()

    ''' <summary>
    ''' バージョン
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_VER As String = "Ver.2016.09.04"

    ''' <summary>
    ''' カタログ情報
    ''' </summary>
    ''' <remarks></remarks>
    Private D_TXT_CATALOG_TXT(33) As GrapeCity.Win.Editors.GcTextBox

    ''' <summary>
    ''' 出力ファイル名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_CSV_FIL_NME As String = "商品マスタ"

    ''' <summary>
    ''' ENDファイル名
    ''' </summary>
    ''' <remarks></remarks>
    Private Const C_CSV_END_NME As String = "商品マスタ_SEND_END.csv"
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

#Region "インターフェース"
    Public Property FIRST_CTRL As System.Windows.Forms.Control Implements Common.IntCmnFrm.FIRST_CTRL
    Public Property PRG_ID As String Implements Common.IntCmnFrm.PRG_ID
    Public Property PRG_TITLE As String Implements Common.IntCmnFrm.PRG_TITLE
    '
    Public Property ADD_FLG As Boolean Implements intKenKbn.ADD_FLG
    Public Property DEL_FLG As Boolean Implements intKenKbn.DEL_FLG
    Public Property INQ_FLG As Boolean Implements intKenKbn.INQ_FLG
    Public Property USE_FLG As Boolean Implements intKenKbn.USE_FLG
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

            Call FNC_PRG_INT()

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
            Call SUB_RMV_EVT()

            '
            D_CTL = Me.ActiveControl
            'Select Case TypeName(D_CTL)
            '    Case "GcNumber", "GcCombo", "GcDate", "GcTextBox"
            '        Call TXT_Key_Leave(D_CTL, New System.EventArgs())
            'End Select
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
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Public Sub TXT_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            '検索ボタン制御
            'FNC_BTN_CTL()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub
    Dim L_FLG_ACT As Boolean = False
    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Me.Refresh()
            'IMEの設定()
            If Not L_FLG_ACT Then
                Ime1.SetReadingStringOutput(TXT_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))
                L_FLG_ACT = True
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

#Region "Event Code (individual)"

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            'FNC_KEY.KeySets(0).Item(3).Enabled = False
            '
            Select Case sender.Name
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    Call FNC_KEY_REF()
                    '
                Case TXT_SHIIRE_CD.Name
                    Call FNC_REF_M005()
                    '
                Case TXT_JANCD_6.Name
                    Call SUB_REF_JANCD()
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
            Call FNC_SET_MOD("A")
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
            Call FNC_SET_MOD("U")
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
            Call FNC_SET_MOD("D")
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
            Call FNC_DSP_LST()
            '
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
            'Call FNC_MOV_REF("F")
            '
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
            'Call FNC_MOV_REF("P")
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
            'Call FNC_MOV_REF("N")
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
            'Call FNC_MOV_REF("L")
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
    Private Sub FNC_F09()
        Try
            Call FNC_CMD_EXC()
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
    Private Sub FNC_F10()
        Try
            'Call FNC_CMD_EXC2()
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
            'Call FNC_DSP_FND()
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
            If D_MOD.Equals("M") Then
                Me.Close()
            Else
                Call FNC_SET_MOD("M")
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
            Dim dtmNow As DateTime
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-1 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            Call SUB_KEY_CLR()
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '
            Call Utl_Err.FNC_FID_INT()

            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2-1 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '
            ImeMode = ImeMode.Off
            '
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2-2 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)

            'IMEの設定
            'Ime1.SetReadingStringOutput(TXT_NAME, New GrapeCity.Win.Editors.ReadingStringOutput(TXT_NAMEKN, GrapeCity.Win.Editors.ReadingStringOutputMode.Intelligence))

            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2-3 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()

            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2-4 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '
            Me.TXT_HINCD.Focus()

            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-2-5 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '
            'カタログ項目を変数にリンク
            D_TXT_CATALOG_TXT = {TXT_CATALOG_TXT_1, TXT_CATALOG_TXT_2, TXT_CATALOG_TXT_3, TXT_CATALOG_TXT_4, TXT_CATALOG_TXT_5, _
                                 TXT_CATALOG_TXT_6, TXT_CATALOG_TXT_7, TXT_CATALOG_TXT_8, TXT_CATALOG_TXT_9, TXT_CATALOG_TXT_10, _
                                 TXT_CATALOG_TXT_11, TXT_CATALOG_TXT_12, TXT_CATALOG_TXT_13, TXT_CATALOG_TXT_14, TXT_CATALOG_TXT_15, _
                                 TXT_CATALOG_TXT_16, TXT_CATALOG_TXT_17, TXT_CATALOG_TXT_18, TXT_CATALOG_TXT_19, TXT_CATALOG_TXT_20, _
                                 TXT_CATALOG_TXT_21, TXT_CATALOG_TXT_22, TXT_CATALOG_TXT_23, TXT_CATALOG_TXT_24, TXT_CATALOG_TXT_25, _
                                 TXT_CATALOG_TXT_26, TXT_CATALOG_TXT_27, TXT_CATALOG_TXT_28, TXT_CATALOG_TXT_29, TXT_CATALOG_TXT_30, _
                                 TXT_CATALOG_TXT_31, TXT_CATALOG_TXT_32, TXT_CATALOG_TXT_33, TXT_CATALOG_TXT_34 _
                                 }

            '
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-3 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            '項目クリア
            Call Utl_COM.FNC_SCR_CLR(Me)
            '

            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-4 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)
            'コンボボックス初期値設定
            Call SUB_INT_CMB()
            '
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-5 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)

            '初期化
            Call FNC_SCR_INT()
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-6 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)

            '
            'モード設定

            Call FNC_SET_MOD("M")
            dtmNow = DateTime.Now
            Console.WriteLine("FNC_PRG_INT-7 " & dtmNow.ToString("yyyyMMddHHmmss") & dtmNow.Millisecond)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
        Dim D_IDX As Integer = 0
        Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
            TXT_HINCD, TXT_SIZE, TXT_COLOR, TXT_SHIIRE_CD, TXT_JANCD_6 _
            }
        '
        For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
            RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
            RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        Next
        '
        RemoveHandler Me.TXT_NAME.TextChanged, AddressOf TXT_NAME_TextChanged
    End Sub

    ''' <summary>
    ''' ハンドラ追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_ADD_EVT()
        '
        Call SUB_RMV_EVT()
        '
        Dim D_IDX As Integer = 0
        Dim D_EDT_BSE() As GrapeCity.Win.Editors.EditBase = { _
             TXT_HINCD, TXT_SIZE, TXT_COLOR, TXT_SHIIRE_CD, TXT_JANCD_6 _
                        }
        '
        For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
            AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
            AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
        Next
        '
        AddHandler Me.TXT_NAME.TextChanged, AddressOf TXT_NAME_TextChanged
    End Sub

    ''' <summary>
    ''' 画面初期化
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            Call SUB_RMV_EVT()
            '
            Call Utl_Err.FNC_FID_INT()
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            '
            Call Utl_COM.FNC_TXT_CLR(Me)
            Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
            Call Ctl_USR_IFO.FNC_CLR_IFO()
            '            '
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            'Call Utl_COM.FNC_CMB_SET(Me)
            Me.CMB_ZATU_KBN.IsSystemLibrary = True
            Me.CMB_SET_KBN.IsSystemLibrary = True
            Me.CMB_STOCK_KBN.IsSystemLibrary = True
            Me.CMB_COST_KBN.IsSystemLibrary = True
            Me.CMB_SEIHIN_KBN.IsSystemLibrary = True
            '
            Me.CMB_TAX_KBN.IsSystemLibrary = True
            Me.CMB_TAX_RATE1.IsSystemLibrary = True
            Me.CMB_TAX_RATE2.IsSystemLibrary = True
            '
            CMB_HIN_KBN.SQL = "SPC_CC_M110_LST1"
            '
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
            '            '
            'モード別処理
            Select Case P1
                Case "A"
                    Call FNC_SCR_INT()
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = False
                        .Item(1).Enabled = True
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                    Call SUB_KEY_CLR()
                    '
                Case "U"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(1).Enabled = False
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With

                    '
                Case "D"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(1).Enabled = True
                        .Item(2).Enabled = False
                        .Item(8).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_EXC
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                Case "M"
                    '
                    Call FNC_SCR_INT()
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(1).Enabled = True
                        .Item(2).Enabled = True
                        .Item(8).Enabled = False
                        .Item(10).Enabled = False
                        '
                        .Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    End With

                    Call SUB_KEY_CLR()
                    '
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
            Me.TXT_HINCD.Focus()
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
            '(サイズ・色は空白可)
            '------------------------------------------------------------------
            If Val(Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "0")) = 0 Then
                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            '
            '------------------------------------------------------------------
            ' 新規・更新時必須入力チェック
            '------------------------------------------------------------------
            If Not D_MOD.Equals("D") Then
                '------------------------------------------------------------------
                ' 必須入力チェック
                '------------------------------------------------------------------
                If String.IsNullOrEmpty(TXT_NAME.Text.Trim()) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If CMB_ZATU_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_ZATU_KBN, LBL_ZATU_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If CMB_HIN_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_HIN_KBN, LBL_HIN_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If CMB_STOCK_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_STOCK_KBN, LBL_STOCK_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                Else
                    '------------------------------------------------------------------
                    ' 雑品目区分=1　雑の場合、
                    ' 在庫管理区分は必ず 2:在庫管理しないとする
                    '------------------------------------------------------------------
                    If (CMB_ZATU_KBN.Value.ToString = "1") AndAlso _
                       Not (CMB_STOCK_KBN.Value.ToString = "2") Then
                        Call Utl_Err.FNC_ERR_ADD(CMB_STOCK_KBN, LBL_STOCK_KBN, CNS_COM.C_MSG_ERR_TTL)
                        D_RTN = False
                    End If
                    '------------------------------------------------------------------
                    ' セット品の親品番（セット区分=1　セット品）の場合、
                    ' 在庫管理区分は必ず 1:在庫管理するとする
                    '------------------------------------------------------------------
                    If (CMB_SET_KBN.Value.ToString = "1") AndAlso _
                       Not (CMB_STOCK_KBN.Value.ToString = "1") Then
                        Call Utl_Err.FNC_ERR_ADD(CMB_STOCK_KBN, LBL_STOCK_KBN, CNS_COM.C_MSG_ERR_TTL)
                        D_RTN = False
                    End If
                End If
                '
                If CMB_COST_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_COST_KBN, LBL_COST_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If CMB_SEIHIN_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_SEIHIN_KBN, LBL_SEIHIN_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If CMB_TAX_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_TAX_KBN, LBL_COST_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------------------------------
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SCR_CHK = D_RTN
        Exit Function
    End Function



#End Region

#Region "Execute"

    ''' <summary>
    ''' 実行
    ''' </summary>
    ''' <returns>True:成功 / False:失敗</returns>
    ''' <remarks></remarks>
    Private Function FNC_CMD_EXC() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_MSG_RTN As DialogResult = Nothing
        '
        Dim D_IDX As Integer = 0
        Dim D_CAT_GYONO As String = ""
        Dim D_CAT_TEXT As String = ""
        Dim D_CAT_BIKO As String = ""
        '
        Try
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SCR_CHK() Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '
            '------------------------------------------------------------------
            ' 確認
            '------------------------------------------------------------------
            If D_MOD.Equals("A") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_ADD_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("U") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_BAC_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            ElseIf D_MOD.Equals("D") Then
                D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_DEL_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            End If
            If D_MSG_RTN.Equals(DialogResult.No) Then
                GoTo EXIT_FUNCTION
            End If
            '
            Select Case Me.D_MOD
                Case "A", "U"
                    '-----------------------------------------------------------------------------------
                    '追加、更新
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CC_M101_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '-----------------------------------------------------------------------------------
                    '- CC_M101 商品マスタ部分
                    '-----------------------------------------------------------------------------------
                    '商品コード
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SIZE_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COLOR_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAMEKN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME_R) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME_DEN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_ZATU_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_SEIHIN_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_HIN_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_STOCK_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_SET_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_COST_KBN) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(0) & ","    '限度販売単価
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TORIHIKI_UNIT) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TORI_UNIT_PRICE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_OROSHI_UNIT_PRICE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TAX_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TAX_RATE1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TAX_RATE2_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TAX_RATE2) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(Val(TXT_SHIIRE_CD.Text)) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ORDER_MINUNIT) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JICFS) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JANCD_6) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JANCD_13) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_MAKER_HINCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BRANCD_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_MAKER_SIZE1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_MAKER_SIZE2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_MAKER_BUNCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COLOR_KOSHO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_RETAIL_UNIT) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_UNIT_CONFIG) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SALES_ST_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SALES_STOP_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ANY_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NAME2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO_1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO_2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO) & ","
                    '
                    '-----------------------------------------------------------------------------------
                    '- CC_M111 カタログマスタ
                    '----------------------------------------------------------------------------------
                    'カタログ項目 固定長変換
                    For D_IDX = 0 To D_TXT_CATALOG_TXT.Count - 1 Step 1
                        D_CAT_GYONO = D_CAT_GYONO & FNC_STR_TRM(D_IDX.ToString, 2)
                        D_CAT_TEXT = D_CAT_TEXT & FNC_STR_TRM(D_TXT_CATALOG_TXT(D_IDX).Text, 100)
                        D_CAT_BIKO = "" 'D_CAT_BIKO & FNC_STR_TRM(String.Empty, 60)
                        '
                    Next
                    '
                    D_SQL = D_SQL & _
                            D_TXT_CATALOG_TXT.Count & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_CAT_GYONO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_CAT_TEXT) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_CAT_BIKO)
                    '
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CC_M101_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
                    '-----------------------------------------------------------------------------------
                    '
            End Select
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            ' 
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    Select Case D_TBL.Rows(I).Item("id")
                        Case "9999" 'SQLエラー
                            Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, D_TBL.Rows(I).Item("message"))
                            TXT_HINCD.Focus()
                            '
                        Case "1", "1001" '商品コード
                            Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, D_TBL.Rows(I).Item("message"))
                            TXT_HINCD.Focus()
                            '
                        Case "2" '名称
                            Call Utl_Err.FNC_ERR_ADD(TXT_NAME, LBL_NAME, D_TBL.Rows(I).Item("message"))
                            TXT_NAME.Focus()
                            '
                        Case "3" '雑品目区分
                            Call Utl_Err.FNC_ERR_ADD(CMB_ZATU_KBN, LBL_ZATU_KBN, D_TBL.Rows(I).Item("message"))
                            CMB_ZATU_KBN.Focus()
                            '
                        Case "4" '在庫管理区分
                            Call Utl_Err.FNC_ERR_ADD(CMB_STOCK_KBN, LBL_STOCK_KBN, D_TBL.Rows(I).Item("message"))
                            CMB_STOCK_KBN.Focus()
                            '
                        Case "5" '単価解除区分
                            Call Utl_Err.FNC_ERR_ADD(CMB_COST_KBN, LBL_COST_KBN, D_TBL.Rows(I).Item("message"))
                            CMB_COST_KBN.Focus()
                            '
                        Case "6" '消費税区分
                            Call Utl_Err.FNC_ERR_ADD(CMB_TAX_KBN, LBL_COST_KBN, D_TBL.Rows(I).Item("message"))
                            CMB_TAX_KBN.Focus()
                            '
                        Case "7" '仕入先CD
                            Call Utl_Err.FNC_ERR_ADD(TXT_SHIIRE_CD, LBL_SHIIRE_CD, D_TBL.Rows(I).Item("message"))
                            TXT_SHIIRE_CD.Focus()
                            '
                        Case "8001", "8002" ' JANCD13
                            Call Utl_Err.FNC_ERR_ADD(TXT_JANCD_13, LBL_JANCD_13, D_TBL.Rows(I).Item("message"))
                            TXT_JANCD_13.Focus()
                    End Select
                Next I
                '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT() '20160904
                Call SUB_KEY_CLR()
                'Call FNC_KEY_REF()'20160904
                '
            ElseIf D_MOD.Equals("D") Then
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
            End If
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '            '
            TXT_HINCD.Focus() : TXT_HINCD.SelectAll()
            '            '
            D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            D_TBL.Clear()
        End Try
        '
EXIT_FUNCTION:
        FNC_CMD_EXC = D_RTN
        Exit Function
    End Function

    Private Function FNC_CMD_EXC2() As Boolean
        Dim F_RTN As Boolean = False
        Dim F_SQL As String = String.Empty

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
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    If Not D_MOD = "A" Then
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
                Case TXT_SHIIRE_CD.Name
                    D_SQL = "EXECUTE SPC_CC_M005_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M005_F01(D_RCV_LST_IDX.TXT_SHIIRE_CD, D_SQL, False, Me.Name)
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
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_FND()
        Dim D_FRM As frm_CC_M101_F01 = Nothing
        '
        Try
            D_SQL = "EXECUTE SPC_CC_M101_FND1 " & _
                    Utl_COM.FNC_UPD_USR & ","
            D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
            '
            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            ''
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
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_SHIIRE_CD
                    TXT_SHIIRE_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("仕入先CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_REF_M005()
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

#End Region

#Region "DataSet"

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0)
        Dim I As Integer = 0
        Dim D_IDX As Integer = 0
        ''
        Try
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            'エラー初期化
            STT_MSG.Panels(0).Width = 0
            STT_MSG.Panels(1).Text = ""
            Call Utl_Err.FNC_ERR_INT()
            '
            If P1.Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                With P1.Rows(P2)
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                    '
                    TXT_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                    TXT_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                    TXT_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                    TXT_NAMEKN.Text = Utl_COM.FNC_CNV_NUL(.Item("NAMEKN"), "")
                    TXT_NAME_R.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME_R"), "")
                    TXT_NAME_DEN.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME_DEN"), "")
                    '
                    CMB_ZATU_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), ""))
                    CMB_SEIHIN_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("SEIHIN_KBN"), ""))
                    CMB_HIN_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("HIN_KBN"), ""))
                    CMB_STOCK_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), ""))
                    CMB_SET_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), ""))
                    CMB_COST_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("COST_KBN"), ""))
                    '
                    'txt_LIMIT_UNISY_PRICE.Text = Utl_COM.FNC_CNV_NUL(.Item("LIMIT_UNISY_PRICE"), "")
                    '
                    TXT_TORIHIKI_UNIT.Text = Utl_COM.FNC_CNV_NUL(.Item("TORIHIKI_UNIT"), "")
                    TXT_TORI_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("TORI_UNIT_PRICE"), Nothing))
                    TXT_OROSHI_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("OROSHI_UNIT_PRICE"), Nothing))
                    CMB_TAX_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("TAX_KBN"), ""))
                    CMB_TAX_RATE1._SetData(Format(Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE1"), "")), "0.##"))
                    TXT_TAX_RATE2_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2_DAY"), Nothing)
                    CMB_TAX_RATE2._SetData(Format(Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2"), "")), "0.##"))
                    '
                    TXT_SHIIRE_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("SHIIRE_CD"), "")
                    DSP_SHIIRE_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SHIIRE_NAME"), "")
                    TXT_ORDER_MINUNIT.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORDER_MINUNIT"), Nothing))
                    TXT_JICFS.Text = Utl_COM.FNC_CNV_NUL(.Item("JICFS"), "")
                    TXT_JANCD_6.Text = Utl_COM.FNC_CNV_NUL(.Item("JANCD_6"), "")
                    TXT_JANCD_13.Text = Utl_COM.FNC_CNV_NUL(.Item("JANCD_13"), "")
                    TXT_MAKER_HINCD.Text = Utl_COM.FNC_CNV_NUL(.Item("MAKER_HINCD"), "")
                    TXT_BRANCD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("BRANCD_NAME"), "")
                    TXT_MAKER_SIZE1.Text = Utl_COM.FNC_CNV_NUL(.Item("MAKER_SIZE1"), "")
                    TXT_MAKER_SIZE2.Text = Utl_COM.FNC_CNV_NUL(.Item("MAKER_SIZE2"), "")
                    TXT_MAKER_BUNCD.Text = Utl_COM.FNC_CNV_NUL(.Item("MAKER_BUNCD"), "")
                    TXT_COLOR_KOSHO.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_KOSHO"), "")
                    TXT_RETAIL_UNIT.Text = Utl_COM.FNC_CNV_NUL(.Item("RETAIL_UNIT"), "")
                    TXT_UNIT_CONFIG.Text = Utl_COM.FNC_CNV_NUL(.Item("UNIT_CONFIG"), "")
                    '
                    TXT_SALES_ST_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SALES_ST_DAY"), Nothing)
                    TXT_SALES_STOP_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SALES_STOP_DAY"), Nothing)
                    TXT_ANY_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("ANY_DAY"), Nothing)
                    TXT_NAME2.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME2"), "")
                    '
                    '商品情報
                    TXT_BIKO_1.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO_1"), "")
                    TXT_BIKO_2.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO_2"), "")
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_SET_IFO(P1, P2)
                    '---------------------------------------------------------------------------------------
                    '
                    '削除フラグ
                    If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                        FNC_KEY.KeySets(0).Item(1).Enabled = False
                        '
                        Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                        'MessageBox.Show("ログインCD:" & TXT_USERCD.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                    Else
                        If D_MOD.Equals("M") AndAlso ADD_FLG Then
                            FNC_KEY.KeySets(0).Item(1).Enabled = True
                        End If
                        Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                    End If
                End With
                '
                '---------------------------------------
                '-- CC_M111参照
                '---------------------------------------
                D_SQL_DTL = "SPC_CC_M111_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
                D_TBL_DTL = Utl_RDB.FNC_GET_TBL(D_SQL_DTL)
                '
                '初期化
                For D_IDX = 0 To D_TXT_CATALOG_TXT.Count - 1 Step 1
                    D_TXT_CATALOG_TXT(D_IDX).Text = ""
                Next
                If Not IsNothing(D_TBL_DTL) Then
                    For D_IDX = 0 To D_TBL_DTL.Rows.Count - 1 Step 1
                        With D_TBL_DTL.Rows(D_IDX)
                            D_TXT_CATALOG_TXT(Utl_COM.FNC_CNV_NUL(.Item("GYO_NO"), 0)).Text = Utl_COM.FNC_CNV_NUL(.Item("CATALOG_TXT"), "")
                        End With
                    Next
                End If
            Else
                If Not D_MOD.Equals("A") Then
                    'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                    If Not (TXT_HINCD.Text.Equals("")) AndAlso _
                       Not (TXT_SIZE.Text.Equals("")) AndAlso _
                       Not (TXT_COLOR.Text.Equals("")) Then
                        MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "は存在しません。", _
                                        "確認", MessageBoxButtons.OK)
                        Me.TXT_HINCD.Focus() : Me.TXT_HINCD.SelectAll()
                    End If
                End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
                SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
                SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
                '
                Call FNC_SCR_INT()
                '
                'KEYを呼び出し
                TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_HINCD), "").ToString
                TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_SIZE), "").ToString
                TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_COLOR), "").ToString
                '-----------------------------------------------------------------------------------------
            End If
            '
            'KEYを保存
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
            SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SHIIRE_CD, TXT_SHIIRE_CD.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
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
            Call SUB_RMV_EVT()
            '
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text) Then
                '
                If Not Me.TXT_HINCD.Text.Equals("") Then
                    '
                    D_SQL = "SPC_CC_M101_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_COLOR)
                    '
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    Call FNC_SET_DAT(D_TBL, 0)
                    '
                End If
                '
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' Move 参照
    '    ''' </summary>
    '    ''' <param name="P1">移動方向 (F:先頭 / P:前 / N:次 / L:末尾)</param>
    '    ''' <remarks></remarks>
    '    Private Sub FNC_MOV_REF(ByVal P1 As String)
    '        Try
    '            TXT_HINCD.Focus()
    '            D_SQL = "SPC_CC_M101_MOV1 " & _
    '                    Utl_COM.FNC_UPD_USR & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(P1) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
    '                    Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & _
    '                    ",0"
    '            '
    '            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            ''
    '            Call FNC_SET_DAT(D_TBL, 0)
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

#End Region

#Region "EnableControl"

    ''' <summary>
    ''' 検索ボタン制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_BTN_CTL()
        Try
            Select Case ActiveControl.Name
                Case TXT_HINCD.Name
                    If D_MOD = "A" Then
                        FNC_KEY.KeySets(0).Item(3).Enabled = False
                    Else
                        FNC_KEY.KeySets(0).Item(3).Enabled = True
                    End If
                Case TXT_SHIIRE_CD.Name
                    FNC_KEY.KeySets(0).Item(3).Enabled = True
                Case Else
                    FNC_KEY.KeySets(0).Item(3).Enabled = False
            End Select
        Catch ex As Exception

        End Try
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
        ReDim D_KEY(System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length - 1)
        For D_IDX = 0 To System.Enum.GetNames(GetType(D_RCV_LST_IDX)).Length - 1 Step 1
            D_KEY(D_IDX) = ""
        Next
    End Sub

#End Region

#Region "マスタ参照"

    ''' <summary>
    ''' 仕入先マスタ参照
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_REF_M005()
        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SHIIRE_CD, TXT_SHIIRE_CD.Text) Then
            Call UTL_MST.SUB_REF_M005(TXT_SHIIRE_CD, DSP_SHIIRE_NAME)
        End If
    End Sub

#End Region

#Region "JANCODE参照"

    ''' <summary>
    ''' JANCODE参照
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SUB_REF_JANCD()
        '----------------------------------------------------------------------
        ' CODE入力時、JANCODE13ケタを参照する
        ' 20190320  JANCODE13ケタが入力されていない ⇒ JANCODE6桁から入力補助
        '           JANCODE13ケタが入力されている   ⇒ 入力補助なし
        '----------------------------------------------------------------------
        Try
            'チェックデジット
            If TXT_JANCD_13.Text.Equals("") Then TXT_JANCD_13.Text = JANCD_PRE & TXT_JANCD_6.Text
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "文字列固定長変換"

    ''' <summary>
    ''' 文字列固定長変換
    ''' </summary>
    ''' <param name="P1">対象文字列</param>
    ''' <param name="P2">文字列の長さ</param>
    ''' <returns>変換された文字列（固定長）</returns>
    ''' <remarks></remarks>
    Private Function FNC_STR_TRM(ByVal P1 As String, ByVal P2 As Integer) As String
        Dim D_STR As String
        D_STR = Space(P2) & P1
        Return D_STR.Substring(D_STR.Length - P2, P2)
    End Function

#End Region

#Region "名称変更処理"
    ''' <summary>
    ''' 名称変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TXT_NAME_TextChanged(sender As Object, e As EventArgs)
        Try
            If Me.TXT_NAME.Text.Length <= Me.TXT_NAME_R.MaxLength Then
                Me.TXT_NAME_R.Text = Me.TXT_NAME.Text
            Else
                Me.TXT_NAME_R.Text = Me.TXT_NAME.Text.Substring(0, Me.TXT_NAME_R.MaxLength)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
#End Region

End Class