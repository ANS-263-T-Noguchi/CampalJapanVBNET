'****************************************************************************************************
'*
'* Summary         : 在庫場所移動入力指示
'*
'* Create Date     : 2016/04/25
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
Imports Common
Imports GrapeCity.Win.Editors

''' <summary>
''' 在庫場所移動入力指示
''' </summary>
''' <remarks></remarks>
Public Class frm_CS_SM001_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn


#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_IDO_SIJI_NO
        '
        TXT_TOKUI_CD
        TXT_TOKUI_CD_2
        '
        TXT_NONYU_CD
        TXT_NONYU_CD_2
        TXT_NONYU_ZIPCD
        TXT_TANCD
        TXT_SYUKA_SOKO
        TXT_SAKI_SOKO
        '
        TXT_HINCD_1
        TXT_HINCD_2
        TXT_HINCD_3
        TXT_HINCD_4
        TXT_HINCD_5
        TXT_HINCD_6
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CS_SM001_I01"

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
    ''' データテーブル
    ''' </summary>
    ''' <remarks></remarks>
    Private D_DAT As New DataSet()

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
    ''' イベントハンドラ追加コントロール
    ''' </summary>
    ''' <remarks></remarks>
    Private D_EDT_BSE() As GrapeCity.Win.Editors.EditBase

#Region "内部変数"

    ''' <summary>
    ''' 処理日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_001 As Date?
    ''' <summary>
    ''' 売掛処理年月
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_S001_901 As Date?

    ''' <summary>
    ''' 得意先雑区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TOKUI_ZATU_KBN As Integer

    ''' <summary>
    ''' 得意先消費税区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TOKUI_TAX_KBN As Integer

    ''' <summary>
    ''' 納入先雑区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_NONYU_ZATU_KBN As Integer

#End Region

#Region "明細項目用変数"

    ''' <summary>
    ''' 商品コード
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_HINCD(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' サイズ
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_SIZE(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 色
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_COLOR(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 商品名
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_NAME(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' サイズ名
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_SIZE_NAME(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 色名
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_COLOR_NAME(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 数量
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_SURYO(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 備考
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_BIKO(5) As GrapeCity.Win.Editors.GcTextBox

    ''' <summary>
    ''' 在庫数
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_SYUKA_STOCK(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 在庫数
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_SAKI_STOCK(5) As GrapeCity.Win.Editors.GcNumber

    ' ''' <summary>
    ' ''' 雑区分
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_ZATU_KBN(5) As Integer
    ''' <summary>
    ''' 在庫管理区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STOCK_KBN(5) As Integer
    ''' <summary>
    ''' セット品区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SET_KBN(5) As Integer

    ''' <summary>
    ''' ステータス区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STATU_KBN As Integer      '--最大値だけ取得
    ''' <summary>
    ''' KEY項目(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_KEY_DTL(5)() As String

    ''' <summary>
    ''' 明細最大行定数
    ''' </summary>
    ''' <remarks></remarks>
    Const C_MAX_DTL As Integer = 6



    ''' <summary>
    ''' 明細用変数
    ''' </summary>
    ''' <remarks></remarks>
    Enum D_DTL_INDEX As Integer
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        '
        TXT_SURYO
    End Enum
    ' 

#End Region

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
    '
#End Region

#Region "Event Code (Common)"

    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Text = PRG_TITLE + Space(5) + D_PRG_VER + "(" + PRG_ID + ")"
            '
            '----------------------------------------------
            '権限区分呼出
            '----------------------------------------------
            If UTL_KEN.FNC_GET_USE_LVL(Me) Then
                Utl_COM.P_FRM_WIT.Hide()
                Me.Close()
            End If
            '----------------------------------------------
            '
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
            'Call SUB_RMV_EVT()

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
            'Call SUB_ADD_EVT()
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

#Region "Event Code (individual)"

    Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Call SUB_RMV_EVT()
            'FNC_KEY.KeySets(0).Item(3).Enabled = False
            '
            Select Case sender.Name
                Case TXT_IDO_SIJI_NO.Name
                    Call FNC_KEY_REF()
                    '
                Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                    Call SUB_REF_NONYU_CD()
                Case TXT_NONYU_ZIPCD.Name
                    Call SUB_REF_ZIP()
                Case TXT_SYUKA_SOKO.Name
                    Call SUB_REF_SYUKA_SOKO()
                Case TXT_SAKI_SOKO.Name
                    Call SUB_REF_SAKI_SOKO()

                Case TXT_HINCD_1.Name, TXT_SIZE_1.Name, TXT_COLOR_1.Name
                    Call SUB_REF_HINCD(0)
                Case TXT_HINCD_2.Name, TXT_SIZE_2.Name, TXT_COLOR_2.Name
                    Call SUB_REF_HINCD(1)
                Case TXT_HINCD_3.Name, TXT_SIZE_3.Name, TXT_COLOR_3.Name
                    Call SUB_REF_HINCD(2)
                Case TXT_HINCD_4.Name, TXT_SIZE_4.Name, TXT_COLOR_4.Name
                    Call SUB_REF_HINCD(3)
                Case TXT_HINCD_5.Name, TXT_SIZE_5.Name, TXT_COLOR_5.Name
                    Call SUB_REF_HINCD(4)
                Case TXT_HINCD_6.Name, TXT_SIZE_6.Name, TXT_COLOR_6.Name
                    Call SUB_REF_HINCD(5)
                    '    '
                Case TXT_SURYO_1.Name
                    Call SUB_PRI_CAL(0)
                Case TXT_SURYO_2.Name
                    Call SUB_PRI_CAL(1)
                Case TXT_SURYO_3.Name
                    Call SUB_PRI_CAL(2)
                Case TXT_SURYO_4.Name
                    Call SUB_PRI_CAL(3)
                Case TXT_SURYO_5.Name
                    Call SUB_PRI_CAL(4)
                Case TXT_SURYO_6.Name
                    Call SUB_PRI_CAL(5)
                    '
                Case Else
                    GoTo EXIT_SUB
                    '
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
            Call FNC_DSP_ZIK()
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
            Call FNC_DSP_FND()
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
            Call SUB_KEY_CLR()
            '
            Call Utl_Err.FNC_FID_INT()
            '
            ImeMode = ImeMode.Off
            '
            Call Ctl_MOD_IFO1.FNC_SET_IFO()
            '
            Me.TXT_IDO_SIJI_NO.Focus()
            '
            '初期値を設定
            '処理日
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()

            '項目を変数にリンク
            Call SUB_INT_EDT()
            Call SUB_DTL_INT()
            '
            '項目クリア
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            '初期化
            Call FNC_SCR_INT()
            '
            'モード設定
            '----------------------------------------------
            '伝票関係は全て初期モードは新規
            'ただし、追加権限がない場合は参照する
            '----------------------------------------------
            If ADD_FLG Then
                Call FNC_SET_MOD("A")
            Else
                Call FNC_SET_MOD("M")
            End If
            '----------------------------------------------
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ハンドラ制御を実施するコントロールをセット
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_EDT()
        Dim D_EDT() As GrapeCity.Win.Editors.EditBase = { _
            TXT_IDO_SIJI_NO, _
            TXT_NONYU_CD, TXT_NONYU_CD_2, _
            TXT_SYUKA_SOKO, TXT_SAKI_SOKO, _
            TXT_HINCD_1, TXT_HINCD_2, TXT_HINCD_3, TXT_HINCD_4, TXT_HINCD_5, TXT_HINCD_6, _
            TXT_SIZE_1, TXT_SIZE_2, TXT_SIZE_3, TXT_SIZE_4, TXT_SIZE_5, TXT_SIZE_6, _
            TXT_COLOR_1, TXT_COLOR_2, TXT_COLOR_3, TXT_COLOR_4, TXT_COLOR_5, TXT_COLOR_6, _
            TXT_SURYO_1, TXT_SURYO_2, TXT_SURYO_3, TXT_SURYO_4, TXT_SURYO_5, TXT_SURYO_6 _
            }
        '
        ReDim D_EDT_BSE(D_EDT.Count - 1)
        D_EDT_BSE = D_EDT
    End Sub


    ''' <summary>
    ''' ハンドラ削除
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_RMV_EVT()
        Dim D_IDX As Integer = 0
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        '
        'コンボ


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
        If Not IsNothing(D_EDT_BSE) Then
            For D_IDX = 0 To D_EDT_BSE.Count - 1 Step 1
                AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                AddHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
        'コンボ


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

            '----------------------------------------------
            ' 初期値セット
            '----------------------------------------------
            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            D_S001_901 = UTL_MST.FNC_REF_S001_901()
            Me.TXT_MOVE_DAY.Value = D_S001_001
            Me.TXT_SYUKA_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(D_S001_001, 1)

            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
            D_TOKUI_ZATU_KBN = 0
            D_TOKUI_TAX_KBN = 0
            D_NONYU_ZATU_KBN = 0
            D_STATU_KBN = 0

            Call SUB_CTL_ENE_NONYU(False)
            '
            For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                'D_ZATU_KBN(D_IDX) = 0
                D_STOCK_KBN(D_IDX) = 1
                D_SET_KBN(D_IDX) = 0
                '
                'Call SUB_CTL_ENE_DTL(D_IDX)
                '
            Next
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

    ''' <summary>
    ''' 明細初期設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DTL_INT()
        Dim D_IDX As Integer = 0
        '
        D_TXT_HINCD = {TXT_HINCD_1, TXT_HINCD_2, TXT_HINCD_3, TXT_HINCD_4, TXT_HINCD_5, TXT_HINCD_6}
        D_TXT_SIZE = {TXT_SIZE_1, TXT_SIZE_2, TXT_SIZE_3, TXT_SIZE_4, TXT_SIZE_5, TXT_SIZE_6}
        D_TXT_COLOR = {TXT_COLOR_1, TXT_COLOR_2, TXT_COLOR_3, TXT_COLOR_4, TXT_COLOR_5, TXT_COLOR_6}
        D_TXT_NAME = {TXT_NAME_1, TXT_NAME_2, TXT_NAME_3, TXT_NAME_4, TXT_NAME_5, TXT_NAME_6}
        D_TXT_SIZE_NAME = {TXT_SIZE_NAME_1, TXT_SIZE_NAME_2, TXT_SIZE_NAME_3, TXT_SIZE_NAME_4, TXT_SIZE_NAME_5, TXT_SIZE_NAME_6}
        D_TXT_COLOR_NAME = {TXT_COLER_NAME_1, TXT_COLER_NAME_2, TXT_COLER_NAME_3, TXT_COLER_NAME_4, TXT_COLER_NAME_5, TXT_COLER_NAME_6}
        D_TXT_SURYO = {TXT_SURYO_1, TXT_SURYO_2, TXT_SURYO_3, TXT_SURYO_4, TXT_SURYO_5, TXT_SURYO_6}
        D_TXT_BIKO = {TXT_BIKO_1, TXT_BIKO_2, TXT_BIKO_3, TXT_BIKO_4, TXT_BIKO_5, TXT_BIKO_6}
        '
        D_DSP_SYUKA_STOCK = {DSP_SYUKA_STOCK_1, DSP_SYUKA_STOCK_2, DSP_SYUKA_STOCK_3, DSP_SYUKA_STOCK_4, DSP_SYUKA_STOCK_5, DSP_SYUKA_STOCK_6}
        D_DSP_SAKI_STOCK = {DSP_SAKI_STOCK_1, DSP_SAKI_STOCK_2, DSP_SAKI_STOCK_3, DSP_SAKI_STOCK_4, DSP_SAKI_STOCK_5, DSP_SAKI_STOCK_6}
        '
    End Sub

    ''' <summary>
    ''' 明細クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INI_DTL()
        '
        Dim D_IDX As Integer
        Try
            For D_IDX = 0 To D_TXT_HINCD.GetUpperBound(0) Step 1
                D_TXT_HINCD(D_IDX).Clear()
                D_TXT_SIZE(D_IDX).Clear()
                D_TXT_COLOR(D_IDX).Clear()
                '
                D_TXT_NAME(D_IDX).Clear()
                D_TXT_SIZE_NAME(D_IDX).Clear()
                D_TXT_COLOR_NAME(D_IDX).Clear()
                '
                D_TXT_SURYO(D_IDX).Clear()
                D_TXT_BIKO(D_IDX).Clear()

                D_DSP_SYUKA_STOCK(D_IDX).Clear()
                D_DSP_SAKI_STOCK(D_IDX).Clear()
                '
                'D_ZATU_KBN(D_IDX) = 0
                D_STOCK_KBN(D_IDX) = 1
                D_SET_KBN(D_IDX) = 0
                'Call SUB_CTL_ENE_DTL(D_IDX)
            Next
            '
            D_STATU_KBN = 0
            '
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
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

            Me.TXT_IDO_SIJI_NO.Enabled = True : Me.TXT_IDO_SIJI_NO.ReadOnly = False : Me.TXT_IDO_SIJI_NO.TabStop = True
            '
            'モード別処理
            Select Case P1
                Case "A"
                    '------------------------------------------------------------------------------
                    '----------------------------------------------
                    ' 画面上のデータをすべて初期化する場合
                    '----------------------------------------------
                    Call FNC_SCR_INT()
                    '------------------------------------------------------------------------------
                    '----------------------------------------------
                    ' 画面上のデータを初期化せずにモード変更の場合
                    '----------------------------------------------
                    ' 初期値をセット
                    '----------------------------------------------
                    'D_S001_001 = UTL_MST.FNC_REF_S001_001()
                    ''
                    'Me.TXT_IDO_SIJI_NO.Text = ""
                    'Me.TXT_JYUCYU_DAY.Value = D_S001_001
                    '------------------------------------------------------------------------------
                    '
                    Me.TXT_IDO_SIJI_NO.Enabled = False : Me.TXT_IDO_SIJI_NO.ReadOnly = True : Me.TXT_IDO_SIJI_NO.TabStop = False
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = False
                        .Item(1).Enabled = True
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(9).Enabled = True
                        .Item(10).Enabled = False
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_KEY_ADD()
                    For I = 0 To C_MAX_DTL - 1 Step 1 : Call SUB_KEY_DTL_ADD(I) : Next
                    '
                Case "U"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        .Item(1).Enabled = False
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(9).Enabled = True
                        .Item(10).Enabled = True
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
                        .Item(9).Enabled = True
                        .Item(10).Enabled = True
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
                        .Item(9).Enabled = True
                        .Item(10).Enabled = True
                        '
                        .Item(11).Text = CNS_COM.C_BTN_MSG_MUE
                    End With

                    Call SUB_KEY_CLR()
                    '
                Case Else
                    GoTo EXIT_SUB
                    '
            End Select
            '
            '----------------------------------------------
            'ファンクションキーの権限チェック
            '----------------------------------------------
            Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
            '
            Me.TXT_IDO_SIJI_NO.Focus()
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
        Dim D_STS As Boolean = True
        Dim D_IDX As Integer = 0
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
            '------------------------------------------
            ' 受注NO : 新規の場合はKEYは空白
            '------------------------------------------
            If Not D_MOD.Equals("A") Then
                If TXT_IDO_SIJI_NO.Text.Equals("") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_IDO_SIJI_NO, LBL_IDO_SIJI_NO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If D_STATU_KBN >= 30 Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_IDO_SIJI_NO, LBL_IDO_SIJI_NO, "すでに出荷指示済です。変更はできません。")
                    D_RTN = False
                End If

            End If
            '
            '------------------------------------------------------------------
            ' 新規・更新時必須入力チェック
            '------------------------------------------------------------------
            If Not D_MOD.Equals("D") Then
                '------------------------------------------------------------------
                ' 必須入力チェック
                '------------------------------------------------------------------
                '------------------------------------------
                ' 移動指示日
                '------------------------------------------
                '20210821 A263
                'If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_MOVE_DAY.Value, Nothing)) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_DAY, LBL_MOVE_DAY, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'Else
                '    If TXT_MOVE_DAY.Value < D_S001_901 Then
                '        Call Utl_Err.FNC_ERR_ADD(TXT_MOVE_DAY, LBL_MOVE_DAY, "売掛が締まってます。その取引日に追加や変更はできません")
                '        D_RTN = False
                '    End If
                'End If
                '------------------------------------------
                ' 払出倉庫
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_SYUKA_SOKO.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------
                ' 受入倉庫
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_SAKI_SOKO.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SAKI_SOKO, LBL_SAKI_SOKO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 送付先CD+送付先支店CD
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_CD, LBL_NONYU_CD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------
                ' 納入先名
                '------------------------------------------
                If D_NONYU_ZATU_KBN = 1 Then
                    If (TXT_NONYU_NAME.Text.Equals("")) Then
                        Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_NAME, LBL_NONYU_NAME, CNS_COM.C_MSG_MST_INP)
                        D_RTN = False
                    End If
                End If
                '
                '------------------------------------------
                ' 出荷日
                '------------------------------------------
                If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False

                End If
                '
                '------------------------------------------------------------------
                ' 必須入力チェック（明細）
                '------------------------------------------------------------------
                D_STS = False
                For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                    '--------------------------------------
                    '商品コード未入力チェック
                    '--------------------------------------
                    If Not (D_TXT_HINCD(D_IDX).Text.Equals("")) Then
                        If Not D_STS Then D_STS = True
                        '
                        '--------------------------------------
                        ' 数量チェック：
                        ' 区分関係なく、数量=0以下はエラー
                        '--------------------------------------
                        If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) = 0 Then
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, CNS_COM.C_MSG_MST_INP)
                            D_RTN = False
                        End If

                        '--------------------------------------
                        ' 在庫数チェック(在庫区分=1:管理する)
                        '--------------------------------------
                        If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) > Utl_COM.FNC_CNV_NUL(D_DSP_SYUKA_STOCK(D_IDX).Value, 0) Then
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, "払出倉庫の有効在庫数を超えての指示はできません")
                            D_RTN = False
                        End If
                        '
                        If D_SET_KBN(D_IDX) = 1 Then
                            '----------------------------------------------------------------
                            ' セット商品の親商品コードはエラー
                            ' セット区分=1　セット販売品
                            '----------------------------------------------------------------
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(D_IDX), LBL_HINCD, "セットの親商品CDは、移動指示対象外です。")
                            D_RTN = False
                            '
                        End If
                        If Not (D_STOCK_KBN(D_IDX) = 1) Then
                            '----------------------------------------------------------------
                            ' 在庫管理品以外はエラー
                            ' 在庫管理区分=1　在庫管理する
                            '----------------------------------------------------------------
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(D_IDX), LBL_HINCD, "在庫管理しない商品です。移動指示対象外です。")
                            D_RTN = False
                            '
                        End If
                    End If
                    '
                Next
                '
                If Not D_STS Then
                    '--------------------------------------
                    '明細入力ナシの場合
                    '--------------------------------------
                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD_1, LBL_HINCD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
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
        '
        Dim D_CNT_DTL As Integer = 1
        '
        Dim D_DTL_GYONO As String = ""
        Dim D_DTL_HINCD As String = ""
        Dim D_DTL_SIZE As String = ""
        Dim D_DTL_COLOR As String = ""
        Dim D_DTL_NAME As String = ""
        Dim D_DTL_SIZE_NAME As String = ""
        Dim D_DTL_COLOR_NAME As String = ""
        Dim D_DTL_SURYO As String = ""
        Dim D_DTL_BIKO As String = ""
        '
        Dim D_PRE_IDO_SIJI_NO As String = ""
        '
        Try
            Me.FNC_KEY.Focus()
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
                    D_SQL = "SPC_CS_F601_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '-----------------------------------------------------------------------------------
                    '- ヘッダー：CU_F001
                    '-----------------------------------------------------------------------------------
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_MOVE_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SAKI_SOKO) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD_2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ZIPCD.Text) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ADRS1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ADRS2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_TEL) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_FAX) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO) & ","
                    '
                    '-----------------------------------------------------------------------------------
                    '- 明細：CU_F002 
                    '----------------------------------------------------------------------------------
                    For D_IDX = 0 To D_TXT_HINCD.Count - 1 Step 1
                        '
                        If Not (D_TXT_HINCD(D_IDX).Text.Equals("")) Then
                            '
                            D_DTL_GYONO = D_DTL_GYONO + D_CNT_DTL.ToString & "|"
                            '
                            D_DTL_HINCD = D_DTL_HINCD + D_TXT_HINCD(D_IDX).Text & "|"
                            D_DTL_SIZE = D_DTL_SIZE + D_TXT_SIZE(D_IDX).Text & "|"
                            D_DTL_COLOR = D_DTL_COLOR + D_TXT_COLOR(D_IDX).Text & "|"
                            D_DTL_NAME = D_DTL_NAME + D_TXT_NAME(D_IDX).Text & "|"
                            D_DTL_SIZE_NAME = D_DTL_SIZE_NAME + D_TXT_SIZE_NAME(D_IDX).Text & "|"
                            D_DTL_COLOR_NAME = D_DTL_COLOR_NAME + D_TXT_COLOR_NAME(D_IDX).Text & "|"
                            D_DTL_SURYO = D_DTL_SURYO + Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, "").ToString & "|"
                            D_DTL_BIKO = D_DTL_BIKO + D_TXT_BIKO(D_IDX).Text & "|"

                            '次の行へ
                            D_CNT_DTL = D_CNT_DTL + 1
                            '
                        End If
                        ' 
                    Next
                    '
                    D_SQL = D_SQL & _
                            Utl_RDB.FNC_SQL_VAL(D_CNT_DTL - 1) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_GYONO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_HINCD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SIZE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_COLOR) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SIZE_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_COLOR_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SURYO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_BIKO)
                    '
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CS_F601_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO)
                    '-----------------------------------------------------------------------------------
                    '
            End Select
            '
            D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
            D_TBL = D_DAT.Tables(0)
            ' 
            '------------------------------------------------------------------
            ' エラーが存在する場合、エラー項目を表示
            '------------------------------------------------------------------
            'If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
            If D_TBL.Rows.Count > 0 Then
                Call Utl_Err.FNC_ERR_INT()
                For I = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(I)
                        Select Case .Item("id")
                            Case "9999" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_IDO_SIJI_NO.Focus()
                                '
                            Case "1", "1001" '商品コード
                                Call Utl_Err.FNC_ERR_ADD(TXT_IDO_SIJI_NO, LBL_HINCD, .Item("message"))
                                TXT_IDO_SIJI_NO.Focus()
                                '
                            Case "6"
                                '送付先CD+送付先支店CD
                                Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_CD, LBL_NONYU_CD, .Item("message"))
                                TXT_NONYU_CD.Focus()
                            Case "10"
                                '払出倉庫
                                Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, .Item("message"))
                                TXT_SYUKA_SOKO.Focus()
                            Case "11"
                                '受入倉庫
                                Call Utl_Err.FNC_ERR_ADD(TXT_SAKI_SOKO, LBL_SAKI_SOKO, .Item("message"))
                                TXT_SAKI_SOKO.Focus()
                                '
                            Case "12"
                                '出荷日
                                Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, .Item("message"))
                                TXT_SYUKA_DAY.Focus()
                                '
                            Case "13"
                                '売掛日
                                Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, .Item("message"))
                                TXT_SYUKA_DAY.Focus()
                                '
                            Case "201"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(.Item("row")), LBL_HINCD, .Item("message"))
                                D_TXT_HINCD(.Item("row")).Focus()
                                '
                        End Select
                    End With
                Next I
                '
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                '
                GoTo EXIT_FUNCTION
            End If
            '
            '--------------------------
            ' 前番号取得
            '--------------------------
            D_PRE_IDO_SIJI_NO = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("IDO_SIJI_NO"), "")
            '
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT() '20160904
                Call SUB_KEY_CLR()
                'Call FNC_KEY_REF() '20160904
                '
            ElseIf D_MOD.Equals("D") Then
                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                Call Ctl_USR_IFO.FNC_DEL_IFO()
            End If
            '
            MessageBox.Show(CNS_COM.C_MSG_CMD_CPT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_CMD_CPT
            'Frm_Error.Hide()
            '
            '--------------------------
            ' 前番号表示
            '--------------------------
            DSP_PRE_IDO_SIJI_NO.Text = D_PRE_IDO_SIJI_NO
            '
            TXT_IDO_SIJI_NO.Focus() : TXT_IDO_SIJI_NO.SelectAll()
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
                Case TXT_IDO_SIJI_NO.Name
                    If Not D_MOD = "A" Then
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
                    '
                Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                    'M004
                    D_SQL = "EXECUTE SPC_CC_M004_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M004_F01(D_RCV_LST_IDX.TXT_NONYU_CD, D_SQL, False, Me.Name)
                    '
                Case TXT_SYUKA_SOKO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                    '
                Case TXT_SAKI_SOKO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SAKI_SOKO, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_1.Name, TXT_SIZE_1.Name, TXT_COLOR_1.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_1, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
                Case TXT_HINCD_2.Name, TXT_SIZE_2.Name, TXT_COLOR_2.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_2, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
                Case TXT_HINCD_3.Name, TXT_SIZE_3.Name, TXT_COLOR_3.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_3, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
                Case TXT_HINCD_4.Name, TXT_SIZE_4.Name, TXT_COLOR_4.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_4, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
                Case TXT_HINCD_5.Name, TXT_SIZE_5.Name, TXT_COLOR_5.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_5, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
                Case TXT_HINCD_6.Name, TXT_SIZE_6.Name, TXT_COLOR_6.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_6, D_SQL, False, Me.Name)
                    With CType(D_FRM, frm_CC_M101_F01)
                        .SET_KBN = "0" : .STOCK_KBN = "1"
                    End With
                    '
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
        Dim D_FRM As frm_CS_SM001_F01 = Nothing

        Try
            D_FRM = New frm_CS_SM001_F01(D_RCV_LST_IDX.TXT_IDO_SIJI_NO, "", False, Me.Name)
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CS_SM001_F01"
                    .PRG_TITLE = "移動指示入力照会"
                End With
            End If
            Me.Hide()
            D_FRM.ShowDialog(Me)
            D_FRM.Dispose()
            D_FRM = Nothing
            Me.Show()
            Me.Refresh()
            Me.Activate()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try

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
                Case D_RCV_LST_IDX.TXT_IDO_SIJI_NO
                    TXT_IDO_SIJI_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("移動指示NO"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_NONYU_CD
                    TXT_NONYU_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先CD"), "")
                    TXT_NONYU_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("送付先支店CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_NONYU_CD()
                    '
                Case D_RCV_LST_IDX.TXT_NONYU_ZIPCD
                    Call SUB_KEY_CLR()
                    Call SUB_REF_ZIP()
                    '
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SYUKA_SOKO()
                    '
                Case D_RCV_LST_IDX.TXT_SAKI_SOKO
                    TXT_SAKI_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SAKI_SOKO()
                    '
                Case D_RCV_LST_IDX.TXT_HINCD_1
                    Call FNC_RCV_LST_DTL(0, P2)
                Case D_RCV_LST_IDX.TXT_HINCD_2
                    Call FNC_RCV_LST_DTL(1, P2)
                Case D_RCV_LST_IDX.TXT_HINCD_3
                    Call FNC_RCV_LST_DTL(2, P2)
                Case D_RCV_LST_IDX.TXT_HINCD_4
                    Call FNC_RCV_LST_DTL(3, P2)
                Case D_RCV_LST_IDX.TXT_HINCD_5
                    Call FNC_RCV_LST_DTL(4, P2)
                Case D_RCV_LST_IDX.TXT_HINCD_6
                    Call FNC_RCV_LST_DTL(5, P2)
                    '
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
    ''' 検索結果受取(明細部)
    ''' </summary>
    ''' <param name="P1">行INDEX</param>
    ''' <param name="P2">DataRow</param>
    ''' <remarks></remarks>
    Private Sub FNC_RCV_LST_DTL(ByVal P1 As Integer, ByVal P2 As DataRow)
        D_TXT_HINCD(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
        D_TXT_SIZE(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
        D_TXT_COLOR(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
        '
        Call SUB_KEY_CLR()
        Call SUB_REF_HINCD(P1)
        '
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
                    TXT_MOVE_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("MOVE_DAY"), Nothing)
                    '
                    TXT_NONYU_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD"), "")
                    TXT_NONYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD_2"), "")
                    TXT_NONYU_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_NAME"), "")
                    TXT_NONYU_ZIPCD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ZIPCD"), "")
                    TXT_NONYU_ADRS1.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS1"), "")
                    TXT_NONYU_ADRS2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS2"), "")
                    TXT_NONYU_TEL.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_TEL"), "")
                    TXT_NONYU_FAX.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_FAX"), "")
                    D_NONYU_ZATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("NONYU_ZATU_KBN"), 0))
                    '                    '
                    TXT_SYUKA_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO"), "")
                    DSP_SYUKA_SOKO_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO_NAME"), "")
                    '
                    TXT_SAKI_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SAKI_SOKO"), "")
                    DSP_SAKI_SOKO_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SAKI_SOKO_NAME"), "")
                    '
                    TXT_SYUKA_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_DAY"), Nothing)
                    '
                    '備考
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
            Else
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("移動指示NO:" & Me.TXT_IDO_SIJI_NO.Text & "は存在しません。", _
                                    "確認", MessageBoxButtons.OK)
                    Me.TXT_IDO_SIJI_NO.Focus() : Me.TXT_IDO_SIJI_NO.SelectAll()
                End If
                ''
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                Call SUB_KEY_ADD()
                '
                Call FNC_SCR_INT()
                '
                'KEYを呼び出し
                TXT_IDO_SIJI_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_IDO_SIJI_NO), "").ToString
                '-----------------------------------------------------------------------------------------
            End If
            '
            'KEYを保存
            Call SUB_KEY_ADD()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT_DTL(ByRef P1 As DataTable)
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

            '明細クリア
            Call SUB_INI_DTL()

            '
            If P1.Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                For D_IDX = 0 To P1.Rows.Count - 1 Step 1
                    With P1.Rows(D_IDX)
                        D_TXT_HINCD(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                        D_TXT_SIZE(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                        D_TXT_COLOR(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                        '
                        D_TXT_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        D_TXT_SIZE_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                        D_TXT_COLOR_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                        '
                        D_TXT_SURYO(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("MOVE_SU"), 0))
                        D_TXT_BIKO(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")

                        D_DSP_SYUKA_STOCK(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SYUKA_STOCK"), 0))
                        D_DSP_SAKI_STOCK(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SAKI_STOCK"), 0))
                        '
                        '区分
                        'D_ZATU_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                        D_STOCK_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0))
                        D_SET_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), 0))

                        If D_IDX = 0 OrElse D_STATU_KBN < Val(Utl_COM.FNC_CNV_NUL(.Item("STATUS_KBN"), 0)) Then
                            D_STATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("STATUS_KBN"), 0))
                        End If

                        '------------------------------------
                        ' 雑区分チェック
                        '------------------------------------
                        'Call SUB_CTL_ENE_DTL(D_IDX)
                        ''------------------------------------
                        '' TAX計算
                        ''------------------------------------
                        'Call SUB_CAL_TAX(D_IDX)
                        '------------------------------------
                        ' KEYを保存
                        '------------------------------------
                        Call SUB_KEY_DTL_ADD(D_IDX)
                    End With
                Next
                '
            Else
                For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                    '------------------------------------
                    ' 雑区分チェック
                    '------------------------------------
                    'Call SUB_CTL_ENE_DTL(D_IDX)
                    ''------------------------------------
                    '' TAX計算
                    ''------------------------------------
                    'Call SUB_CAL_TAX(D_IDX)
                    '------------------------------------
                    ' KEYを保存
                    '------------------------------------
                    Call SUB_KEY_DTL_ADD(D_IDX)
                Next
            End If
            '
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
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_IDO_SIJI_NO, TXT_IDO_SIJI_NO.Text) Then
                '
                D_SQL = "SPC_CS_F601_INQ1 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                Call FNC_SET_DAT(D_TBL, 0)
                '
                '------------------------------------
                ' 使用可否制御
                '------------------------------------
                Call SUB_CTL_ENE_NONYU()
                '
                D_SQL = "SPC_CS_F602_INQ1 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO)
                D_TBL_DTL = Utl_RDB.FNC_GET_TBL(D_SQL)
                Call FNC_SET_DAT_DTL(D_TBL_DTL)
                '------------------------------------
                ' 数量計算
                '------------------------------------
                Call SUB_CAL_TOTAL()
                '
            End If
            'KEYを保存
            Call SUB_KEY_ADD()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            If Not D_TBL Is Nothing Then
                D_TBL.Clear()
            End If
            If Not D_TBL_DTL Is Nothing Then
                D_TBL_DTL.Clear()
            End If
        Finally
            Call SUB_ADD_EVT()
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    

#End Region

#Region "EnableControl"

    ''' <summary>
    ''' 納入先項目制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_NONYU()
        If D_NONYU_ZATU_KBN = 1 Then
            Call SUB_CTL_ENE_NONYU(True)
        Else
            Call SUB_CTL_ENE_NONYU(False)
        End If
    End Sub

    ''' <summary>
    ''' 納入先項目制御
    ''' </summary>
    ''' <param name="P1">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_NONYU(ByVal P1 As Boolean)
        Call SUB_CTL_ENE(TXT_NONYU_NAME, P1)
        '郵便番号制御
        Call SUB_CTL_ENE(TXT_NONYU_ZIPCD, P1)
        If P1 Then
            AddHandler TXT_NONYU_ZIPCD.Leave, AddressOf TXT_Key_Leave
        Else
            RemoveHandler TXT_NONYU_ZIPCD.Leave, AddressOf TXT_Key_Leave
        End If
        '
        Call SUB_CTL_ENE(TXT_NONYU_ADRS1, P1)
        Call SUB_CTL_ENE(TXT_NONYU_ADRS2, P1)
        Call SUB_CTL_ENE(TXT_NONYU_TEL, P1)
        Call SUB_CTL_ENE(TXT_NONYU_FAX, P1)
    End Sub

    ' ''' <summary>
    ' ''' 明細制御
    ' ''' </summary>
    ' ''' <param name="P1">行インデックス</param>
    ' ''' <remarks></remarks>
    'Private Sub SUB_CTL_ENE_DTL(ByVal P1 As Integer)
    '    '
    '    '--------------------------------------------------
    '    ' 雑区分の場合入力可
    '    '--------------------------------------------------
    '    If D_ZATU_KBN(P1) = 1 Then
    '        Call SUB_CTL_ENE_DTL_ZAT(P1, True)
    '    Else
    '        Call SUB_CTL_ENE_DTL_ZAT(P1, False)
    '    End If
    '    '
    'End Sub
    ' ''' <summary>
    ' ''' 明細制御(雑区分)
    ' ''' </summary>
    ' ''' <param name="P1">行インデックス</param>
    ' ''' <remarks></remarks>
    'Private Sub SUB_CTL_ENE_DTL_ZAT(ByVal P1 As Integer, ByVal P2 As Boolean)
    '    Call SUB_CTL_ENE(D_TXT_NAME(P1), P2)
    '    Call SUB_CTL_ENE(D_TXT_SIZE_NAME(P1), P2)
    '    Call SUB_CTL_ENE(D_TXT_COLOR_NAME(P1), P2)
    'End Sub

    ''' <summary>
    ''' 項目使用可否
    ''' </summary>
    ''' <param name="P1">対象オブジェクト</param>
    ''' <param name="P2">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE(ByRef P1 As Object, ByVal P2 As Boolean)
        P1.Enabled = P2
        P1.TabStop = P2
        P1.ReadOnly = Not P2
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

#Region "独自コード"

#Region "KEYチェック"

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD()
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_IDO_SIJI_NO, TXT_IDO_SIJI_NO.Text)
        '
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SAKI_SOKO, TXT_SAKI_SOKO.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD, TXT_NONYU_CD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD_2, TXT_NONYU_CD_2.Text)
    End Sub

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
        '
        '明細キーのクリア
        Call SUB_KEY_DTL_CLR()
    End Sub


    ''' <summary>
    ''' キーの追加(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    Private Sub SUB_KEY_DTL_ADD(ByVal P1 As Integer)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_HINCD, D_TXT_HINCD(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_SIZE, D_TXT_SIZE(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_COLOR, D_TXT_COLOR(P1).Text)
    End Sub

    ''' <summary>
    ''' キーの追加（明細）
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">ID</param>
    ''' <param name="P3">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_DTL_ADD(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String)
        D_KEY_DTL(P1)(P2) = P3
    End Sub

    ''' <summary>
    ''' キー変更チェック(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_DTL_CHK(ByVal P1 As Integer) As Boolean
        If (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_HINCD, D_TXT_HINCD(P1).Text)) OrElse _
           (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_SIZE, D_TXT_SIZE(P1).Text)) OrElse _
           (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_COLOR, D_TXT_COLOR(P1).Text)) Then
            Return True
        Else
            Return False
        End If
    End Function

    ''' <summary>
    ''' キー変更チェック(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">ID</param>
    ''' <param name="P3">テキスト</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_KEY_DTL_CHK(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String) As Boolean
        If D_KEY_DTL(P1)(P2).Equals(P3) Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' キーのクリア(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_DTL_CLR()
        Dim D_IDX As Integer = 0
        Dim x As Integer = 0
        '
        '明細キーのクリア
        For D_IDX = 0 To (C_MAX_DTL - 1) Step 1
            ReDim D_KEY_DTL(D_IDX)(System.Enum.GetNames(GetType(D_DTL_INDEX)).Length - 1)
            For x = 0 To System.Enum.GetNames(GetType(D_DTL_INDEX)).Length - 1 Step 1
                D_KEY_DTL(D_IDX)(x) = ""
            Next
        Next
    End Sub

#End Region

#Region "納入先マスタ参照"
    ''' <summary>
    ''' 納入先参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_NONYU_CD()
        Dim D_TBL As New DataTable
        Try
            If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_NONYU_CD, TXT_NONYU_CD.Text)) OrElse _
               (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_NONYU_CD_2, TXT_NONYU_CD_2.Text)) Then
                ' 
                '------------------------------------
                ' SQL発行
                '------------------------------------
                If Not Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD, "").Equals("") Then
                    D_SQL = "SPC_CC_M004_INQ3 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD_2)
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                Else
                    D_TBL = Nothing
                End If
                '
                '------------------------------------
                ' データ参照
                '------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    With D_TBL.Rows(0)
                        D_NONYU_ZATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                        '
                        TXT_NONYU_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        '
                        TXT_NONYU_ADRS1.Text = Utl_COM.FNC_CNV_NUL(.Item("ADRS1"), "")
                        TXT_NONYU_ADRS2.Text = Utl_COM.FNC_CNV_NUL(.Item("ADRS2"), "")
                        '
                        TXT_NONYU_ZIPCD.Text = Utl_COM.FNC_CNV_NUL(.Item("ZIP_CD"), "")
                        TXT_NONYU_TEL.Text = Utl_COM.FNC_CNV_NUL(.Item("TEL"), "")
                        TXT_NONYU_FAX.Text = Utl_COM.FNC_CNV_NUL(.Item("FAX"), "")
                        '
                    End With
                Else
                    '
                    If Not (TXT_NONYU_CD.Text.Equals("")) AndAlso _
                       Not (TXT_NONYU_CD_2.Text.Equals("")) Then
                        Call SUB_MSG_DSP(TXT_NONYU_CD)
                    End If
                    '
                    D_NONYU_ZATU_KBN = 0
                    '
                    TXT_NONYU_NAME.Text = ""
                    TXT_NONYU_ADRS1.Text = ""
                    TXT_NONYU_ADRS2.Text = ""
                    TXT_NONYU_ZIPCD.Value = Nothing
                    TXT_NONYU_TEL.Text = ""
                    TXT_NONYU_FAX.Text = ""
                End If
                '
                '------------------------------------
                ' 使用可否制御
                '------------------------------------
                Call SUB_CTL_ENE_NONYU()
                '------------------------------------
                ' キー追加
                '------------------------------------
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD, TXT_NONYU_CD.Text)
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD_2, TXT_NONYU_CD_2.Text)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub

#End Region

#Region "郵便番号マスタ参照"
    ''' <summary>
    ''' 郵便番号マスタ参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_ZIP()
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_NONYU_ZIPCD, TXT_NONYU_ZIPCD.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_ADRS As String = ""

            If UTL_MST.FNC_REF_M903_ADRS(TXT_NONYU_ZIPCD.Text, D_ADRS) Then
                If TXT_NONYU_ADRS1.Text.Equals("") Then
                    TXT_NONYU_ADRS1.Text = D_ADRS
                End If
                'Else
                '    Call SUB_MSG_DSP(TXT_NONYU_ZIPCD) '"存在しない担当者CDです"
            End If
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_ZIPCD, TXT_NONYU_ZIPCD.Text)
        End If
    End Sub

#End Region

#Region "倉庫マスタ参照"

    ''' <summary>
    ''' 出荷先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_SYUKA_SOKO()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                  Utl_COM.FNC_UPD_USR & "," & _
                                  Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO)
            If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_SOKO, DSP_SYUKA_SOKO_NAME, D_SQL) Then
                Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
            '
            '在庫再計算
            Call SUB_REF_HINCD_ALL()
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
        End If
    End Sub
    ''' <summary>
    ''' 受入先倉庫参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_SAKI_SOKO()
        Dim D_IDX As Integer = 0
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SAKI_SOKO, TXT_SAKI_SOKO.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------      
            Dim D_SQL As String = "SPC_CC_M010_INQ3 " & _
                                   Utl_COM.FNC_UPD_USR & "," & _
                                   Utl_RDB.FNC_SQL_VAL(TXT_SAKI_SOKO)
            If Not UTL_MST.FNC_REF_M010(TXT_SAKI_SOKO, DSP_SAKI_SOKO_NAME, D_SQL) Then
                Call SUB_MSG_DSP(TXT_SAKI_SOKO)
            End If
            '
            '在庫再計算
            Call SUB_REF_HINCD_ALL()
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SAKI_SOKO, TXT_SAKI_SOKO.Text)
        End If
    End Sub
#End Region

#Region "商品マスタ"

    ''' <summary>
    ''' 商品コード参照
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD(ByVal P1 As Integer)
        Dim D_TBL As New DataTable
        Dim D_CHK As Boolean = True
        Try
            If FNC_KEY_DTL_CHK(P1) Then
                '------------------------------------
                ' 商品コード参照
                '------------------------------------
                D_TBL = FNC_REF_M101(D_TXT_HINCD(P1).Text, D_TXT_SIZE(P1).Text, D_TXT_COLOR(P1).Text)
                '
                '------------------------------------
                ' データ参照
                '------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    With D_TBL.Rows(0)
                        If Val(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), 0)) = 1 Then
                            '----------------------------------------------------------------
                            ' セット商品の親商品コードはエラー
                            ' セット区分=1　セット販売品
                            '----------------------------------------------------------------
                            Call SUB_MSG_DSP(D_TXT_HINCD(P1), _
                                             "セットの親商品CDは、移動指示対象外です。")
                            D_CHK = False
                            '
                        ElseIf Not (Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0)) = 1) Then
                            '----------------------------------------------------------------
                            ' 在庫管理品以外はエラー
                            ' 在庫管理区分=1　在庫管理する
                            '----------------------------------------------------------------
                            Call SUB_MSG_DSP(D_TXT_HINCD(P1), _
                                             "在庫管理しない商品です。移動指示対象外です。")
                            D_CHK = False
                            '
                        End If
                        '
                        If D_CHK Then
                            '----------------------------------------------------------------
                            ' 商品をセットする
                            '----------------------------------------------------------------
                            D_TXT_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                            D_TXT_SIZE_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                            D_TXT_COLOR_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                            '
                            '在庫数
                            D_DSP_SYUKA_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_SYUKA"), 0))
                            D_DSP_SAKI_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_SAKI"), 0))
                            '
                        Else
                            '----------------------------------------------------------------
                            ' セット品親コードあるいは在庫管理商品でなかった場合は、
                            ' 明細をクリアする
                            '----------------------------------------------------------------
                            D_TXT_NAME(P1).Text = ""
                            D_TXT_SIZE_NAME(P1).Text = ""
                            D_TXT_COLOR_NAME(P1).Text = ""
                            '
                            D_DSP_SYUKA_STOCK(P1).Text = ""
                            D_DSP_SAKI_STOCK(P1).Text = ""
                            '
                        End If
                        '
                        'D_ZATU_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                        D_STOCK_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0))
                        D_SET_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), 0))
                        '
                    End With
                Else
                    'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                    If Not (D_TXT_HINCD(P1).Text.Equals("")) AndAlso _
                       Not (D_TXT_SIZE(P1).Text.Equals("")) AndAlso _
                       Not (D_TXT_COLOR(P1).Text.Equals("")) Then
                        Call SUB_MSG_DSP(D_TXT_HINCD(P1))
                    End If
                    '
                    D_TXT_NAME(P1).Text = ""
                    D_TXT_SIZE_NAME(P1).Text = ""
                    D_TXT_COLOR_NAME(P1).Text = ""
                    '
                    D_DSP_SYUKA_STOCK(P1).Text = ""
                    D_DSP_SAKI_STOCK(P1).Text = ""
                    '
                    'D_ZATU_KBN(P1) = 0
                    D_STOCK_KBN(P1) = 1
                    D_SET_KBN(P1) = 0
                    '
                End If
                '
                '------------------------------------
                ' 雑区分制御
                '------------------------------------
                'Call SUB_CTL_ENE_DTL(P1)
                'If D_ZATU_KBN(P1) = 1 Then
                '    D_TXT_NAME(P1).Focus() : D_TXT_NAME(P1).SelectAll()
                'End If
                '
                '------------------------------------
                ' 数量計算
                '------------------------------------
                Call SUB_PRI_CAL(P1)
                '------------------------------------
                ' キー追加
                '------------------------------------
                Call SUB_KEY_DTL_ADD(P1)
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub

    ''' <summary>
    ''' 商品コード参照(倉庫変更時)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD_ALL()
        Dim D_IDX As Integer
        '------------------------------------
        ' 商品CDに入力がある場合、
        ' 原価等再計算させるため再読込
        '------------------------------------
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            If Not D_TXT_HINCD(D_IDX).Text = "" Then
                Call SUB_KEY_DTL_ADD(D_IDX, D_DTL_INDEX.TXT_HINCD, "") 'キーをクリア
                Call SUB_REF_HINCD_ALL(D_IDX)
            End If
        Next
    End Sub

    ''' <summary>
    ''' 商品コード参照(得意先・倉庫変更時)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD_ALL(ByVal P1 As Integer)
        Dim D_TBL As New DataTable
        Try

            '------------------------------------
            ' 商品コード参照
            '------------------------------------
            D_TBL = FNC_REF_M101(D_TXT_HINCD(P1).Text, D_TXT_SIZE(P1).Text, D_TXT_COLOR(P1).Text)
            '
            '------------------------------------
            ' データ参照
            '------------------------------------
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                With D_TBL.Rows(0)
                    '在庫数
                    D_DSP_SYUKA_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_SYUKA"), 0))
                    D_DSP_SAKI_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_SAKI"), 0))
                End With
            Else
                D_DSP_SYUKA_STOCK(P1).Text = ""
                D_DSP_SAKI_STOCK(P1).Text = ""
                '
            End If
            '
            'Call SUB_CTL_ENE_DTL(P1)
            '
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_DTL_ADD(P1)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub
    ''' <summary>
    ''' マスタの参照
    ''' </summary>
    ''' <param name="P1">商品コード</param>
    ''' <param name="P2">サイズ</param>
    ''' <param name="P3">色</param>
    ''' <param name="OP1">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_M101(ByRef P1 As String, ByRef P2 As String, ByRef P3 As String, _
                                  Optional ByVal OP1 As Boolean = False _
                                  ) As DataTable
        Dim D_SQL As String = ""
        Dim D_RTN As New DataTable
        Try
            '----------------------------------------------
            '商品コードが未入力の場合は、SQLを呼出しない
            '----------------------------------------------
            If Not Utl_COM.FNC_CNV_NUL(P1, "").Equals("") Then
                D_SQL = "SPC_CC_M101_INQ6 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P3) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SAKI_SOKO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO) & "," & _
                        IIf(OP1, 1, 0)
                '
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_RTN = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
            End If
        Catch ex As Exception
            Throw ex
        End Try
EXIT_FNC:
        Return D_RTN
    End Function

#End Region

#Region "在庫照会表示"

    ''' <summary>
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_ZIK()
        Dim D_FRM As frm_CC_SK001_F02 = Nothing
        '
        Try
            D_FRM = New frm_CC_SK001_F02()
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CC_SK001_F02"
                    .PRG_TITLE = "在庫照会"
                End With
            End If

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

EXIT_SUB:
        Exit Sub
    End Sub
#End Region

#Region "金額計算"

    ''' <summary>
    ''' 明細行金額計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_PRI_CAL(ByVal P1 As Integer)
        Dim D_AMT As Decimal = 0.0
        If FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_SURYO, D_TXT_SURYO(P1).Text) Then
            '------------------------------------
            ' 金額計算
            '------------------------------------
            Call SUB_CAL_TOTAL()
        End If
        '
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_SURYO, D_TXT_SURYO(P1).Text)
    End Sub

    ''' <summary>
    ''' 合計金額計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_TOTAL()
        Dim D_IDX As Integer = 0
        Dim D_TTL_SURYO As Decimal = 0
        '
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            '----------------------------------------------
            ' 数量計計算
            ' 計 =（明細行の数量の合計値）
            '----------------------------------------------
            D_TTL_SURYO = D_TTL_SURYO + Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0)
        Next
        '
        '--------------------------------------------------
        ' 合計表示
        '--------------------------------------------------
        DSP_TOTAL_SURYO.Value = D_TTL_SURYO
        '--------------------------------------------------
    End Sub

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

#End Region

End Class