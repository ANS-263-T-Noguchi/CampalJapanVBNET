'****************************************************************************************************
'*
'* Summary         : 集会用テント受注台帳
'*
'* Create Date     : 2016/06/10
'* Author          : M.Togashi
'*
'* Last Update     : 2016/08/03 
'* Updater         : T.Noguchi
'* Updated Contents: PDF登録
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
Imports System.Data.SqlClient

''' <summary>
''' 集会用テント受注台帳
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_JU004_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_JYUCYU_NO
        TXT_JYUCYU_NO2
        '
        TXT_HINCD_1
        TXT_HINCD_2
        TXT_HINCD_3
        TXT_HINCD_4
        TXT_HINCD_5
        TXT_HINCD_6
    End Enum
    Public Property D_SHOW_MODE As String = "" '2016/10/12 A263

    Public ReadOnly Property P_RCV_LST_IDX_JYUCYU_NO As Integer
        Get
            Return D_RCV_LST_IDX.TXT_JYUCYU_NO
        End Get
    End Property
  

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_JU004_I01"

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
    Private D_PRG_VER As String = "Ver.2016.10.13"

    ''' <summary>
    ''' イベントハンドラ追加コントロール
    ''' </summary>
    ''' <remarks></remarks>
    Private D_EDT_BSE() As GrapeCity.Win.Editors.EditBase
    ''' <summary>
    ''' データ登録状態
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PDF_STS As String = ""

    ''' <summary>
    ''' PDF最大登録数
    ''' </summary>
    ''' <remarks></remarks>
    Private D_MAX_PDF As Integer = 3

#End Region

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

    ' ''' <summary>
    ' ''' 得意先雑区分
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_TOKUI_ZATU_KBN As Integer

    ' ''' <summary>
    ' ''' 得意先消費税区分
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_TOKUI_TAX_KBN As Integer

    ' ''' <summary>
    ' ''' 納入先雑区分
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Dim D_NONYU_ZATU_KBN As Integer

#End Region

#Region "明細項目用変数"

    ''' <summary>
    ''' 商品コード
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_HINCD(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' サイズ
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_SIZE(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 色
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_COLOR(5) As GrapeCity.Win.Editors.GcTextBox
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
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_DELIVERY_DAY(5) As GrapeCity.Win.Editors.GcDate
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_CMB_CAM_KBN(5) As Common.LibraryComboBox
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_FLAME(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_ACCOUNT_BOOK(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_LETTER_CONTENTS(5) As GrapeCity.Win.Editors.GcTextBox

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
    End Enum
    ' 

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

            ' 20161012 A263 照会画面から
            If D_SHOW_MODE <> "" Then

                Me.TXT_JYUCYU_NO.Text = D_SHOW_MODE

                Call FNC_KEY_REF()

                Call FNC_SET_MOD("U")

            End If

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
            'D_CTL = Me.ActiveControl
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
                Case TXT_JYUCYU_NO.Name
                    Call FNC_KEY_REF()
                    '            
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
                    '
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
            Call FNC_SET_MOD("U")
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
            'Call FNC_SET_MOD("U")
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
            Me.TXT_JYUCYU_NO.Focus()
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
            'コンボボックス初期値設定
            Call SUB_INT_CMB()
            '
            '初期化
            Call FNC_SCR_INT()
            '
            'モード設定
            '----------------------------------------------
            '伝票関係は全て初期モードは新規/更新
            'ただし、追加権限がない場合は参照する
            '----------------------------------------------
            If ADD_FLG Then
                Call FNC_SET_MOD("U")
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
            TXT_JYUCYU_NO, _
            TXT_TOKUI_CD, TXT_TOKUI_CD_2, _
            TXT_NONYU_CD, TXT_NONYU_CD_2, _
            TXT_TANCD, TXT_SYUKA_SOKO, TXT_SYUKA_DAY, _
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
        RemoveHandler CMB_CAM_KBN_1.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_CAM_KBN_2.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_CAM_KBN_3.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_CAM_KBN_4.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_CAM_KBN_5.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_CAM_KBN_6.GotFocus, AddressOf CMB_GotFocus
        '
        RemoveHandler BTN_FIL_ADD.Click, AddressOf BTN_FIL_ADD_Click
        RemoveHandler BTN_FIL_DEL.Click, AddressOf BTN_FIL_DEL_Click
        RemoveHandler BTN_FIL_REF.Click, AddressOf BTN_FIL_REF_Click
        '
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
        '
        AddHandler CMB_CAM_KBN_1.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_CAM_KBN_2.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_CAM_KBN_3.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_CAM_KBN_4.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_CAM_KBN_5.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_CAM_KBN_6.GotFocus, AddressOf CMB_GotFocus
        '
        AddHandler BTN_FIL_ADD.Click, AddressOf BTN_FIL_ADD_Click
        AddHandler BTN_FIL_DEL.Click, AddressOf BTN_FIL_DEL_Click
        AddHandler BTN_FIL_REF.Click, AddressOf BTN_FIL_REF_Click
        '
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
            '
            '初期値になってしまうので強制的に選択を解除
            Me.CMB_EIGYO_BUCD.SelectedIndex = -1
            '
            Me.DSP_FIL_LST.Items.Clear() '201600803 A263
            BTN_FIL_ADD.Enabled = False '20160803 A263
            BTN_FIL_DEL.Enabled = False '20160803 A263
            BTN_FIL_REF.Enabled = False '20160803 A263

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

            'Me.CMB_TORI_KBN.SQL = "SPC_SYS_M902_LST1 601,1　"

            Me.CMB_TORI_KBN.SQL = "SPC_SYS_M902_LST1_1 601" '20171101 ANS

            Me.CMB_EIGYO_BUCD.IsSystemLibrary = True
            Me.CMB_ROOT_NO.IsSystemLibrary = True
            '
            Me.CMB_CAM_KBN_1.IsSystemLibrary = True
            Me.CMB_CAM_KBN_2.IsSystemLibrary = True
            Me.CMB_CAM_KBN_3.IsSystemLibrary = True
            Me.CMB_CAM_KBN_4.IsSystemLibrary = True
            Me.CMB_CAM_KBN_5.IsSystemLibrary = True
            Me.CMB_CAM_KBN_6.IsSystemLibrary = True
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


    ''' <summary>
    ''' 明細初期設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DTL_INT()
        Dim D_IDX As Integer = 0
        '
        D_DSP_HINCD = {TXT_HINCD_1, TXT_HINCD_2, TXT_HINCD_3, TXT_HINCD_4, TXT_HINCD_5, TXT_HINCD_6}
        D_DSP_SIZE = {TXT_SIZE_1, TXT_SIZE_2, TXT_SIZE_3, TXT_SIZE_4, TXT_SIZE_5, TXT_SIZE_6}
        D_DSP_COLOR = {TXT_COLOR_1, TXT_COLOR_2, TXT_COLOR_3, TXT_COLOR_4, TXT_COLOR_5, TXT_COLOR_6}
        D_TXT_NAME = {TXT_NAME_1, TXT_NAME_2, TXT_NAME_3, TXT_NAME_4, TXT_NAME_5, TXT_NAME_6}
        D_TXT_SIZE_NAME = {TXT_SIZE_NAME_1, TXT_SIZE_NAME_2, TXT_SIZE_NAME_3, TXT_SIZE_NAME_4, TXT_SIZE_NAME_5, TXT_SIZE_NAME_6}
        D_TXT_COLOR_NAME = {TXT_COLER_NAME_1, TXT_COLER_NAME_2, TXT_COLER_NAME_3, TXT_COLER_NAME_4, TXT_COLER_NAME_5, TXT_COLER_NAME_6}
        D_TXT_SURYO = {TXT_SURYO_1, TXT_SURYO_2, TXT_SURYO_3, TXT_SURYO_4, TXT_SURYO_5, TXT_SURYO_6}
        D_TXT_DELIVERY_DAY = {TXT_DELIVERY_DAY_1, TXT_DELIVERY_DAY_2, TXT_DELIVERY_DAY_3, TXT_DELIVERY_DAY_4, TXT_DELIVERY_DAY_5, TXT_DELIVERY_DAY_6}
        D_CMB_CAM_KBN = {CMB_CAM_KBN_1, CMB_CAM_KBN_2, CMB_CAM_KBN_3, CMB_CAM_KBN_4, CMB_CAM_KBN_5, CMB_CAM_KBN_6}
        D_TXT_FLAME = {TXT_FLAME_1, TXT_FLAME_2, TXT_FLAME_3, TXT_FLAME_4, TXT_FLAME_5, TXT_FLAME_6}
        D_TXT_ACCOUNT_BOOK = {TXT_ACCOUNT_BOOK_1, TXT_ACCOUNT_BOOK_2, TXT_ACCOUNT_BOOK_3, TXT_ACCOUNT_BOOK_4, TXT_ACCOUNT_BOOK_5, TXT_ACCOUNT_BOOK_6}
        D_TXT_LETTER_CONTENTS = {TXT_LETTER_CONTENTS_1, TXT_LETTER_CONTENTS_2, TXT_LETTER_CONTENTS_3, TXT_LETTER_CONTENTS_4, TXT_LETTER_CONTENTS_5, TXT_LETTER_CONTENTS_6}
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
            For D_IDX = 0 To D_DSP_HINCD.GetUpperBound(0) Step 1
                D_DSP_HINCD(D_IDX).Clear()
                D_DSP_SIZE(D_IDX).Clear()
                D_DSP_COLOR(D_IDX).Clear()
                '
                D_TXT_NAME(D_IDX).Clear()
                D_TXT_SIZE_NAME(D_IDX).Clear()
                D_TXT_COLOR_NAME(D_IDX).Clear()
                '
                D_TXT_SURYO(D_IDX).Clear()
                '
                D_TXT_DELIVERY_DAY(D_IDX).Clear()
                D_CMB_CAM_KBN(D_IDX).Clear()
                D_CMB_CAM_KBN(D_IDX).SelectedIndex = -1
                D_TXT_FLAME(D_IDX).Clear()
                D_TXT_ACCOUNT_BOOK(D_IDX).Clear()
                D_TXT_LETTER_CONTENTS(D_IDX).Clear()
                '
            Next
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

            'モード別処理
            Select Case P1
                Case "U"
                    '
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = False
                        '
                        .Item(2).Enabled = True
                        .Item(8).Enabled = True
                        .Item(9).Enabled = True
                        .Item(10).Enabled = True '20160904
                        '
                        .Item(8).Text = CNS_COM.C_BTN_MSG_REG
                        .Item(11).Text = CNS_COM.C_BTN_MSG_RTN
                    End With
                    '
                    Call SUB_KEY_CLR()
                    '
                    Call SUB_KEY_ADD()
                    For I = 0 To C_MAX_DTL - 1 Step 1 : Call SUB_KEY_DTL_ADD(I) : Next
                    '
                Case "D"
                    With FNC_KEY.KeySets(0)
                        .Item(0).Enabled = True
                        '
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
                        '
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
            '
            Me.TXT_JYUCYU_NO.Focus()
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
            'If Not D_MOD.Equals("A") Then
            If TXT_JYUCYU_NO.Text.Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_NO, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            End If
            'End If
            '
            '------------------------------------------------------------------
            ' 新規・更新時必須入力チェック
            '------------------------------------------------------------------
            If Not D_MOD.Equals("D") Then
                '------------------------------------------------------------------
                ' 必須入力チェック
                '------------------------------------------------------------------
                '------------------------------------------
                ' 受注日
                '------------------------------------------
                If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY.Value, Nothing)) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_DAY, LBL_JYUCYU_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 取引区分
                '------------------------------------------
                If CMB_TORI_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_TORI_KBN, LBL_TORI_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                ''
                ''------------------------------------------
                '' 得意先CD
                ''------------------------------------------
                'If (Utl_COM.FNC_CNV_NUL(TXT_TOKUI_CD.Text, 0) = 0) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''
                ''
                ''------------------------------------------
                '' 送付先CD+送付先支店CD
                ''------------------------------------------
                'If (Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD.Text, 0) = 0) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_CD, LBL_NONYU_CD, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''------------------------------------------
                '' 納入先名
                ''------------------------------------------
                'If D_NONYU_ZATU_KBN = 1 Then
                '    If (TXT_NONYU_NAME.Text.Equals("")) Then
                '        Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_NAME, LBL_NONYU_NAME, CNS_COM.C_MSG_MST_INP)
                '        D_RTN = False
                '    End If
                'End If
                ''
                ''------------------------------------------
                '' 担当G
                ''------------------------------------------
                'If CMB_EIGYO_BUCD.SelectedIndex = -1 Then
                '    Call Utl_Err.FNC_ERR_ADD(CMB_EIGYO_BUCD, LBL_EIGYO_BUCD, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''------------------------------------------
                '' 営業担当者CD
                ''------------------------------------------
                'If (Utl_COM.FNC_CNV_NUL(TXT_TANCD.Text, 0) = 0) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_TANCD, LBL_TANCD, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''------------------------------------------
                '' ルートNO
                ''------------------------------------------
                'If CMB_ROOT_NO.SelectedIndex = -1 Then
                '    Call Utl_Err.FNC_ERR_ADD(CMB_ROOT_NO, LBL_ROOT_NO, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''------------------------------------------
                '' 出荷倉庫
                ''------------------------------------------
                'If (Utl_COM.FNC_CNV_NUL(TXT_SYUKA_SOKO.Text, 0) = 0) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False
                'End If
                ''
                ''------------------------------------------
                '' 出荷日
                ''------------------------------------------
                'If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                '    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, CNS_COM.C_MSG_MST_INP)
                '    D_RTN = False

                'End If
                ''
                ''------------------------------------------
                '' 納入日
                ''------------------------------------------
                'If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_NOHIN_DAY.Value, Nothing)) Then
                '    '
                'Else
                '    '--------------------------------------
                '    ' 出荷日より過去日付はエラーとする
                '    '--------------------------------------
                '    If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                '        If TXT_NOHIN_DAY.Value < TXT_SYUKA_DAY.Value Then
                '            Call Utl_Err.FNC_ERR_ADD(TXT_NOHIN_DAY, LBL_NOHIN_DAY, CNS_COM.C_MSG_ERR_TTL)
                '            D_RTN = False
                '        End If
                '    End If
                'End If
                ''
                '------------------------------------------------------------------
                ' 必須入力チェック（明細）
                '------------------------------------------------------------------
                D_STS = False
                For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                    '--------------------------------------
                    '商品コード未入力チェック
                    '--------------------------------------
                    If Not (D_DSP_HINCD(D_IDX).Text.Equals("")) Then
                        If Not D_STS Then D_STS = True
                        '
                        ''--------------------------------------
                        '' 雑区分チェック(雑区分=1:雑　でない場合)
                        ''--------------------------------------
                        ''If Not (D_ZATU_KBN(D_IDX) = 1) Then
                        ''    If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) = 0 Then
                        ''        D_RTN = False
                        ''    End If
                        ''End If
                        '
                        ''--------------------------------------
                        '' 伝票入力区分チェック(伝票入力区分=1:値引 2:根増　の場合)
                        ''--------------------------------------
                        'If (D_DENINP_KBN(D_IDX) = 1) OrElse (D_DENINP_KBN(D_IDX) = 2) Then
                        '    Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(D_IDX), LBL_HINCD, "入力できない品目です")
                        '    D_RTN = False
                        'End If
                        '
                        ''--------------------------------------
                        '' 単価チェック
                        ''--------------------------------------
                        'Select Case D_COST_KBN(D_IDX)
                        '    Case 9
                        '        '--------------------------------------
                        '        ' 原価解除区分=9⇒単価チェックなし
                        '        '--------------------------------------
                        '        Exit Select
                        '        '
                        '    Case 1
                        '        '--------------------------------------
                        '        ' 原価解除区分=1⇒売単価＜原単価はエラー
                        '        '--------------------------------------
                        '        If Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) < Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) Then
                        '            Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                        '            D_RTN = False
                        '        End If
                        '        '
                        '    Case 0
                        '        '--------------------------------------
                        '        ' 原価解除区分=0⇒売単価＜原単価、
                        '        ' あるいは売単価＞原単価×５はエラー
                        '        '--------------------------------------
                        '        If Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) < Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) Then
                        '            Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                        '            D_RTN = False
                        '        ElseIf Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) > Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) * 5 Then
                        '            Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                        '            D_RTN = False
                        '        End If
                        '        '
                        'End Select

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

        Dim D_CNT_DTL As Integer = 1
        '
        Dim D_DTL_GYONO As String = ""
        Dim D_DTL_HINCD As String = ""
        Dim D_DTL_SIZE As String = ""
        Dim D_DTL_COLOR As String = ""
        Dim D_DTL_SURYO As String = ""
        Dim D_DTL_DELIVERY_DAY As String = ""
        Dim D_DTL_CAM_KBN As String = ""
        Dim D_DTL_FLAME As String = ""
        Dim D_DTL_ACCOUNT_BOOK As String = ""
        Dim D_DTL_LETTER_CONTENTS As String = ""
        '

        Dim D_PRE_JYUCYU_NO As String = ""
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
                    D_SQL = "SPC_CU_F104_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '-----------------------------------------------------------------------------------
                    '- ヘッダー：CU_F101
                    '-----------------------------------------------------------------------------------
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & ","
                    '
                    '-----------------------------------------------------------------------------------
                    '- 明細：CU_F104
                    '----------------------------------------------------------------------------------
                    For D_IDX = 0 To D_DSP_HINCD.Count - 1 Step 1
                        '
                        If Not (D_DSP_HINCD(D_IDX).Text.Equals("")) Then
                            D_DTL_GYONO = D_DTL_GYONO + D_CNT_DTL.ToString & "|"
                            '
                            D_DTL_HINCD = D_DTL_HINCD + D_DSP_HINCD(D_IDX).Text & "|"
                            D_DTL_SIZE = D_DTL_SIZE + D_DSP_SIZE(D_IDX).Text & "|"
                            D_DTL_COLOR = D_DTL_COLOR + D_DSP_COLOR(D_IDX).Text & "|"
                            D_DTL_SURYO = D_DTL_SURYO + D_TXT_SURYO(D_IDX).Text & "|"
                            '
                            D_DTL_DELIVERY_DAY = D_DTL_DELIVERY_DAY + Utl_COM.FNC_CNV_NUL(D_TXT_DELIVERY_DAY(D_IDX).Value, "") & "|"
                            D_DTL_CAM_KBN = D_DTL_CAM_KBN + D_CMB_CAM_KBN(D_IDX).Value.ToString & "|"
                            D_DTL_FLAME = D_DTL_FLAME + D_TXT_FLAME(D_IDX).Text & "|"
                            D_DTL_ACCOUNT_BOOK = D_DTL_ACCOUNT_BOOK + D_TXT_ACCOUNT_BOOK(D_IDX).Text & "|"
                            D_DTL_LETTER_CONTENTS = D_DTL_LETTER_CONTENTS + D_TXT_LETTER_CONTENTS(D_IDX).Text & "|"
                            '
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
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SURYO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_DELIVERY_DAY) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_CAM_KBN) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_FLAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_ACCOUNT_BOOK) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_LETTER_CONTENTS)

                    If D_PDF_STS = "" Then                                          '20160803 A263
                        D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(FNC_GET_KEY())    '20160803 A263    
                    End If                                                          '20160803 A263

                    '
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CU_F104_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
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
                For i = 0 To D_TBL.Rows.Count - 1 Step 1
                    With D_TBL.Rows(i)
                        Select Case .Item("id")
                            Case "9999" 'SQLエラー
                                Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, .Item("message"))
                                TXT_JYUCYU_NO.Focus()
                                '
                            Case "1", "1001"
                                Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_HINCD, .Item("message"))
                                TXT_JYUCYU_NO.Focus()

                                '
                                'Case "1"
                                '    Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_DAY, .Item("message"))
                                '    TXT_JYUCYU_NO.Focus()
                            Case "201"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(D_DSP_HINCD(.Item("row")), LBL_HINCD, .Item("message"))
                                D_DSP_HINCD(.Item("row")).Focus()
                                '
                        End Select
                    End With
                Next i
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
            D_PRE_JYUCYU_NO = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("JYUCYU_NO"), "")
            '
            '正常終了
            If D_MOD.Equals("U") Then
                Call SUB_KEY_CLR()
                Call FNC_SCR_INT()  '20160904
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
            DSP_PRE_JYUCYU_NO.Text = D_PRE_JYUCYU_NO
            '
            TXT_JYUCYU_NO.Focus() : TXT_JYUCYU_NO.SelectAll()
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
                Case TXT_JYUCYU_NO.Name
                    If Me.D_MOD.Equals("U") Then
                        D_FRM = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_JYUCYU_NO, "[SPC_CU_F101_FND1_1] " & Utl_COM.FNC_UPD_USR, False, Me.Name)
                        '
                        If TypeOf D_FRM Is Common.IntCmnFrm Then
                            With CType(D_FRM, Common.IntCmnFrm)
                                .PRG_ID = "frm_CC_JU001_F01"
                                .PRG_TITLE = "受注照会"
                                'CType(D_FRM, frm_CC_JU001_F01).sp()
                            End With
                        End If
                    Else
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    End If
                    '
                Case TXT_HINCD_1.Name, TXT_SIZE_1.Name, TXT_COLOR_1.Name, _
                     TXT_HINCD_2.Name, TXT_SIZE_2.Name, TXT_COLOR_2.Name, _
                     TXT_HINCD_3.Name, TXT_SIZE_3.Name, TXT_COLOR_3.Name, _
                     TXT_HINCD_4.Name, TXT_SIZE_4.Name, TXT_COLOR_4.Name, _
                     TXT_HINCD_5.Name, TXT_SIZE_5.Name, TXT_COLOR_5.Name, _
                     TXT_HINCD_6.Name, TXT_SIZE_6.Name, TXT_COLOR_6.Name
                    Call FNC_DSP_LST_DTL(D_FRM)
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
    ''' 項目参照(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_LST_DTL(ByRef P1 As Form)
        '
        '受注番号が空の場合は何もしない
        If Me.TXT_JYUCYU_NO.Text.Equals("") Then
            STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
            '
            P1 = Nothing
            GoTo EXIT_SUB
        End If
        '
        Select Case ActiveControl.Name
            Case TXT_HINCD_1.Name, TXT_SIZE_1.Name, TXT_COLOR_1.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_1, "", False, Me.Name)
                '
            Case TXT_HINCD_2.Name, TXT_SIZE_2.Name, TXT_COLOR_2.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_2, "", False, Me.Name)
                '
            Case TXT_HINCD_3.Name, TXT_SIZE_3.Name, TXT_COLOR_3.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_3, "", False, Me.Name)
                '
            Case TXT_HINCD_4.Name, TXT_SIZE_4.Name, TXT_COLOR_4.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_4, "", False, Me.Name)
                '
            Case TXT_HINCD_5.Name, TXT_SIZE_5.Name, TXT_COLOR_5.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_5, "", False, Me.Name)
                '
            Case TXT_HINCD_6.Name, TXT_SIZE_6.Name, TXT_COLOR_6.Name
                P1 = New frm_CC_JU001_F01(D_RCV_LST_IDX.TXT_HINCD_6, "", False, Me.Name)
                '
        End Select
        '
        With CType(P1, frm_CC_JU001_F01)
            .JYUCYU_NO = Me.TXT_JYUCYU_NO.Text
        End With
        '
        If TypeOf P1 Is Common.IntCmnFrm Then
            With CType(P1, Common.IntCmnFrm)
                .PRG_ID = "frm_CC_JU001_F01"
                .PRG_TITLE = "受注照会"
            End With
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 検索画面遷移
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_DSP_FND()
        Dim D_FRM As frm_CC_JU004_F01 = Nothing
        '
        Try
            D_FRM = New frm_CC_JU004_F01(D_RCV_LST_IDX.TXT_JYUCYU_NO, "", False, Me.Name)
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CC_JU004_F01"
                    .PRG_TITLE = "集会用テント台帳照会"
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
                Case D_RCV_LST_IDX.TXT_JYUCYU_NO
                    TXT_JYUCYU_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("受注NO"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()

                Case D_RCV_LST_IDX.TXT_JYUCYU_NO2
                    TXT_JYUCYU_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("受注NO"), "")
                    '
                    'Call SUB_KEY_CLR()
                    Call FNC_SCR_INT()
                    Call FNC_KEY_REF()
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
        D_DSP_HINCD(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
        D_DSP_SIZE(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
        D_DSP_COLOR(P1).Text = Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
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
    Private Function FNC_SET_DAT(ByRef P1 As DataTable, Optional ByVal P2 As Integer = 0) As Boolean
        Dim D_RTN As Boolean = False
        '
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
                    TXT_JYUCYU_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("JYUCYU_DAY"), Nothing)
                    CMB_TORI_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("TORI_KBN"), ""))
                    TXT_CHUMON_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("CHUMON_NO"), "")
                    '
                    TXT_TOKUI_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD"), "")
                    TXT_TOKUI_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD_2"), "")
                    TXT_TOKUI_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_NAME"), "")
                    TXT_TKTN_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TKTN_NAME"), "")
                    TXT_NONYU_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD"), "")
                    TXT_NONYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD_2"), "")
                    TXT_NONYU_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_NAME"), "")
                    TXT_NONYU_ZIPCD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ZIPCD"), "")
                    TXT_NONYU_ADRS1.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS1"), "")
                    TXT_NONYU_ADRS2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS2"), "")
                    TXT_NONYU_TEL.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_TEL"), "")
                    TXT_NONYU_FAX.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_FAX"), "")
                    '
                    CMB_EIGYO_BUCD._SetData(Utl_COM.FNC_CNV_NUL(.Item("EIGYO_BUCD"), ""))
                    TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD"), "")
                    DSP_TANCD_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD_NAME"), "")
                    CMB_ROOT_NO._SetData(Utl_COM.FNC_CNV_NUL(.Item("ROOT_NO"), ""))
                    '
                    TXT_SYUKA_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO"), "")
                    DSP_SYUKA_SOKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SOKO_NAME"), "")
                    TXT_SYUKA_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SYUKA_DAY"), Nothing)
                    TXT_NOHIN_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("NOHIN_DAY"), Nothing)
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_CLR_IFO()
                    '---------------------------------------------------------------------------------------
                    '
                    '削除フラグ
                    'If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                    '    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    'Else
                    '    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                    'End If
                End With
                '
                D_RTN = True
                '
            Else
                If Not D_MOD.Equals("A") AndAlso Not TXT_JYUCYU_NO.Text.Equals("") Then
                    MessageBox.Show("受注NO:" & Me.TXT_JYUCYU_NO.Text & "は存在しません。", _
                                    "確認", MessageBoxButtons.OK)
                    Me.TXT_JYUCYU_NO.Focus() : Me.TXT_JYUCYU_NO.SelectAll()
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
                TXT_JYUCYU_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_JYUCYU_NO), "").ToString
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
        Return D_RTN
        Exit Function
    End Function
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
                        D_DSP_HINCD(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                        D_DSP_SIZE(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                        D_DSP_COLOR(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                        '
                        D_TXT_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        D_TXT_SIZE_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                        D_TXT_COLOR_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                        '
                        D_TXT_SURYO(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SURYO"), 0))
                        '
                        D_TXT_DELIVERY_DAY(D_IDX).Value = Utl_COM.FNC_CNV_NUL(.Item("DELIVERY_DAY"), Nothing)
                        D_CMB_CAM_KBN(D_IDX)._SetData(Utl_COM.FNC_CNV_NUL(.Item("CAM_KBN"), Nothing))

                        D_TXT_FLAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("FLAME"), "")
                        D_TXT_ACCOUNT_BOOK(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("ACCOUNT_BOOK"), "")
                        D_TXT_LETTER_CONTENTS(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("LETTER_CONTENTS"), "")
                        '
                        If D_IDX = 0 Then
                            '- 共通 --------------------------------------------------------------------------------
                            Call Ctl_USR_IFO.FNC_SET_IFO(P1)
                            '---------------------------------------------------------------------------------------
                            '
                            '削除フラグ
                            If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                                Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                            Else
                                Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                            End If
                        End If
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
                    ' KEYを保存
                    '------------------------------------
                    Call SUB_KEY_DTL_ADD(D_IDX)
                Next
                '- 共通 --------------------------------------------------------------------------------
                Call Ctl_USR_IFO.FNC_CLR_IFO()
                '---------------------------------------------------------------------------------------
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
        Dim I As Integer = 0
        Try
            Call SUB_RMV_EVT()
            '
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_JYUCYU_NO, TXT_JYUCYU_NO.Text) Then
                '
                D_SQL = "SPC_CU_F101_INQ1 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)

                '明細の呼出
                If FNC_SET_DAT(D_TBL, 0) Then
                    D_SQL = "SPC_CU_F104_INQ1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
                    D_TBL_DTL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    Call FNC_SET_DAT_DTL(D_TBL_DTL)

                    D_PDF_STS = "U" '20160803 A263
                    BTN_FIL_ADD.Enabled = True  '20160803 A263
                    BTN_FIL_DEL.Enabled = True  '20160803 A263
                    BTN_FIL_REF.Enabled = True  '20160803 A263
                Else
                    '明細クリア
                    Call SUB_INI_DTL()
                    D_PDF_STS = ""  '20160803 A263
                    BTN_FIL_ADD.Enabled = False '20160803 A263
                    BTN_FIL_DEL.Enabled = False '20160803 A263
                    BTN_FIL_REF.Enabled = False '20160803 A263
                End If

                GetPDFLIST() '20160803 A263
                '
            End If
            'KEYを保存
            Call SUB_KEY_ADD()
            For I = 0 To C_MAX_DTL - 1 Step 1 : Call SUB_KEY_DTL_ADD(I) : Next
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
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_JYUCYU_NO, TXT_JYUCYU_NO.Text)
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
    Private Sub SUB_KEY_DTL_ADD()
        Dim I As Integer = 0
        For I = 0 To C_MAX_DTL - 1 Step 1
            Call SUB_KEY_DTL_ADD(I)
        Next
    End Sub

    ''' <summary>
    ''' キーの追加(明細)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    Private Sub SUB_KEY_DTL_ADD(ByVal P1 As Integer)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_HINCD, D_DSP_HINCD(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_SIZE, D_DSP_SIZE(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_COLOR, D_DSP_COLOR(P1).Text)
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
        If (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_HINCD, D_DSP_HINCD(P1).Text)) OrElse _
           (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_SIZE, D_DSP_SIZE(P1).Text)) OrElse _
           (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_COLOR, D_DSP_COLOR(P1).Text)) Then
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

#Region "参照"

#Region "商品マスタ"

    ''' <summary>
    ''' 商品コード参照
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD(ByVal P1 As Integer)
        Dim D_TBL As New DataTable
        Try
            If FNC_KEY_DTL_CHK(P1) Then
                '------------------------------------
                ' 商品コード参照
                '------------------------------------
                D_TBL = FNC_REF_F102(D_DSP_HINCD(P1).Text, D_DSP_SIZE(P1).Text, D_DSP_COLOR(P1).Text)
                '
                '------------------------------------
                ' データ参照
                '------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    With D_TBL.Rows(0)
                        D_TXT_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        D_TXT_SIZE_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                        D_TXT_COLOR_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                        '
                    End With
                    '
                Else
                    'すべて入力がある場合でデータが受注情報にない場合はエラーメッセージ表示
                    If Not (Me.TXT_JYUCYU_NO.Text.Equals("")) AndAlso _
                       Not (D_DSP_HINCD(P1).Text.Equals("")) AndAlso _
                       Not (D_DSP_SIZE(P1).Text.Equals("")) AndAlso _
                       Not (D_DSP_COLOR(P1).Text.Equals("")) Then
                        Call SUB_MSG_DSP(D_DSP_HINCD(P1), "受注情報に登録されていません。")
                    End If
                    '
                    D_TXT_NAME(P1).Text = ""
                    D_TXT_SIZE_NAME(P1).Text = ""
                    D_TXT_COLOR_NAME(P1).Text = ""
                    '            '
                End If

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
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' マスタの参照
    '    ''' </summary>
    '    ''' <param name="P1">商品コード</param>
    '    ''' <param name="P2">サイズ</param>
    '    ''' <param name="P3">色</param>
    '    ''' <param name="OP1">T:削除データを含む / F:削除データを含まない</param>
    '    ''' <returns></returns>
    '    ''' <remarks></remarks>
    '    Private Function FNC_REF_M101(ByRef P1 As String, ByRef P2 As String, ByRef P3 As String, _
    '                                  Optional ByVal OP1 As Boolean = False _
    '                                  ) As DataTable
    '        Dim D_SQL As String = ""
    '        Dim D_RTN As New DataTable
    '        Try
    '            '----------------------------------------------
    '            '商品コードが未入力の場合は、SQLを呼出しない
    '            '----------------------------------------------
    '            If Not Utl_COM.FNC_CNV_NUL(P1, "").Equals("") Then
    '                'マスタデータのみ呼出
    '                D_SQL = "SPC_CC_M101_INQ2 " & _
    '                        Utl_COM.FNC_UPD_USR & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
    '                        Utl_RDB.FNC_SQL_VAL(P3) & "," & _
    '                        IIf(OP1, 1, 0)
    '                '
    '                '----------------------------------------------
    '                ' SQL発行
    '                '----------------------------------------------
    '                D_RTN = Utl_RDB.FNC_GET_TBL(D_SQL)
    '                '
    '            End If
    '        Catch ex As Exception
    '            Throw ex
    '        End Try
    'EXIT_FNC:
    '        Return D_RTN
    '    End Function

    ''' <summary>
    ''' 明細の参照
    ''' </summary>
    ''' <param name="P1">商品コード</param>
    ''' <param name="P2">サイズ</param>
    ''' <param name="P3">色</param>
    ''' <param name="OP1">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_REF_F102(ByRef P1 As String, ByRef P2 As String, ByRef P3 As String, _
                                  Optional ByVal OP1 As Boolean = False _
                                  ) As DataTable
        Dim D_SQL As String = ""
        Dim D_RTN As New DataTable
        Try
            '----------------------------------------------
            '商品コードが未入力の場合は、SQLを呼出しない
            '----------------------------------------------
            If Not Utl_COM.FNC_CNV_NUL(P1, "").Equals("") Then
                D_SQL = "SPC_CU_F102_INQ4 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(Me.TXT_JYUCYU_NO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P3)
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

#End Region

    '***********************************************
    ' ↓ ファイル操作関係
    '***********************************************

#Region "ファイル操作関係(※：未作成)"

#Region "ボタンイベント"
    ''' <summary>
    ''' 追加ボタンイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_FIL_ADD_Click(sender As Object, e As EventArgs)

    End Sub

    ''' <summary>
    ''' 削除ボタンイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_FIL_DEL_Click(sender As Object, e As EventArgs)

    End Sub

    ''' <summary>
    ''' 参照ボタンイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_FIL_REF_Click(sender As Object, e As EventArgs)

    End Sub
#End Region

#End Region
#Region "PDF保存"

    Private Sub BTN_FIL_ADD_Click_1(sender As Object, e As EventArgs) Handles BTN_FIL_ADD.Click
        If D_PDF_STS = "" Then
            System.Windows.Forms.MessageBox.Show(Me, "登録すべき受注を呼び出して下さい。", Me.Text)
            Exit Sub
        End If
        If DSP_FIL_LST.Items.Count >= D_MAX_PDF Then
            System.Windows.Forms.MessageBox.Show(Me, "ファイルの最大登録数 [" & D_MAX_PDF.ToString & "] を超えています。", Me.Text)
            Exit Sub
        End If
        Dim L_FLD As System.Windows.Forms.OpenFileDialog = New OpenFileDialog()

        If L_FLD.ShowDialog() = System.Windows.Forms.DialogResult.OK Then

            '    Dim L_PRM_1 As SqlClient.SqlParameter = New SqlClient.SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 100)
            '    L_PRM_1 =   

            '    '    parameter = new System.Data.SqlClient.SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 100);
            '    'parameter.Value = file.Substring(file.LastIndexOf('\\') + 1);
            '    'command.Parameters.Add(parameter);

            '    'parameter = new System.Data.SqlClient.SqlParameter("@Data", System.Data.SqlDbType.VarBinary);
            '    'parameter.Value = System.IO.File.ReadAllBytes(file);
            '    'command.Parameters.Add(parameter);


            '    Common.Utl_RDB.FNC_EXC_CMD(
            Dim L_SQL As String = "[SPC_CU_F105_ACT1]"
            Dim L_CMD As SqlClient.SqlCommand = New SqlClient.SqlCommand(L_SQL)
            ''-----------------------------------------------------------------------------------

            Dim L_PRM As System.Data.SqlClient.SqlParameter

            L_CMD.CommandType = System.Data.CommandType.StoredProcedure

            L_PRM = New System.Data.SqlClient.SqlParameter("@p_user_id", System.Data.SqlDbType.NVarChar, 10)
            L_PRM.Value = Utl_COM.C_USR_IDS
            L_CMD.Parameters.Add(L_PRM)
            L_PRM = New System.Data.SqlClient.SqlParameter("@p_terminal", System.Data.SqlDbType.NVarChar, 20)
            L_PRM.Value = Utl_COM.FNC_GET_IPS
            L_CMD.Parameters.Add(L_PRM)
            L_PRM = New System.Data.SqlClient.SqlParameter("@p_mode", System.Data.SqlDbType.NVarChar, 1)
            L_PRM.Value = "A"
            L_CMD.Parameters.Add(L_PRM)

            L_PRM = New System.Data.SqlClient.SqlParameter("@p_prg", System.Data.SqlDbType.NVarChar, 20)
            L_PRM.Value = Utl_COM.C_USR_PRG
            L_CMD.Parameters.Add(L_PRM)
            L_PRM = New System.Data.SqlClient.SqlParameter("@p_jyucyu_no", System.Data.SqlDbType.NVarChar, 8)
            L_PRM.Value = FNC_GET_KEY() ' Me.TXT_JYUCYU_NO.Text
            L_CMD.Parameters.Add(L_PRM)
            L_PRM = New System.Data.SqlClient.SqlParameter("@p_SEQNO", System.Data.SqlDbType.NVarChar, 8)
            L_PRM.Value = 0
            L_CMD.Parameters.Add(L_PRM)

            L_PRM = New System.Data.SqlClient.SqlParameter("@p_FILENAME", System.Data.SqlDbType.NVarChar, 1000)
            L_PRM.Value = L_FLD.FileName.Substring(L_FLD.FileName.LastIndexOf("\") + 1)
            L_CMD.Parameters.Add(L_PRM)

            L_PRM = New System.Data.SqlClient.SqlParameter("@p_Data", System.Data.SqlDbType.VarBinary)
            L_PRM.Value = System.IO.File.ReadAllBytes(L_FLD.FileName)
            L_CMD.Parameters.Add(L_PRM)

            L_PRM = New System.Data.SqlClient.SqlParameter("@p_BIKO", System.Data.SqlDbType.NVarChar, 100)
            L_PRM.Value = ""
            L_CMD.Parameters.Add(L_PRM)

            Dim D_DAT As DataSet = FNC_EXC_CMD2(L_CMD)
            Dim D_TBL = D_DAT.Tables(0)

            GetPDFLIST()
        End If
    End Sub
    ''' <summary>
    ''' PDF登録用受注番号の取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_GET_KEY() As String
        Return If(D_PDF_STS = "", "KARI" & Utl_COM.C_USR_CD, TXT_JYUCYU_NO.Text)
    End Function
    ''' <summary>
    ''' PDF登録一覧の取得
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetPDFLIST()

        If D_PDF_STS = "" Then Exit Sub

        DSP_FIL_LST.Items.Clear()
        DSP_FIL_LST.Columns.Clear()
        DSP_FIL_LST.Columns.Add("ファイル名")
        DSP_FIL_LST.Columns(0).Width = 500
        Dim L_DAT As DataTable = Utl_RDB.FNC_GET_TBL("[SPC_CU_F105_INQ1] " & Utl_RDB.FNC_SQL_VAL(FNC_GET_KEY))

        If Utl_RDB.FNC_CHK_DAT(L_DAT) Then

            For Each D_ROW As DataRow In L_DAT.Rows
                DSP_FIL_LST.Items.Add(D_ROW("FILENAME"))
                DSP_FIL_LST.Items(DSP_FIL_LST.Items.Count - 1).SubItems.Add(D_ROW("SEQNO"))
                DSP_FIL_LST.Items(DSP_FIL_LST.Items.Count - 1).SubItems.Add(D_ROW("REGISTNO"))
                'Dim L_ITM As UploadItem = New UploadItem
                'L_ITM.DisplayText = D_ROW("FILENAME")
                'L_ITM.SEQNO = D_ROW("SEQNO")
                'L_ITM.JYUCYU_NO = D_ROW("JYUCYU_NO")
                'AddHandler L_ITM.itemClick, AddressOf UploadItem_click

                'PNL_ITEM.Controls.Add(L_ITM)

            Next

        End If

    End Sub
    ''' <summary>
    ''' get DataSet
    ''' </summary>
    ''' <param name="P1">SQL sentence</param>
    ''' <returns>DataSet</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_EXC_CMD2(ByVal P1 As SqlCommand) As DataSet
        Dim D_RTN As DataSet = Nothing
        Dim D_CMD As SqlCommand = Nothing
        Dim D_ADP As SqlDataAdapter = Nothing
        Dim D_STS As Integer = 0
        '
        Try
            Cursor.Current = Cursors.WaitCursor
            SqlClient.SqlConnection.ClearAllPools()  '開いた接続を表します。
            '
            If Not Utl_RDB.FNC_RDB_CON() Then '接続に成功していない場合
                GoTo EXIT_FUNCTION
            End If
            '
            Debug.WriteLine(P1) 'デバッグ出力を監視するリスナーのコレクションを取得し、SQLを書きこむ
            '
            D_RTN = New DataSet()

            P1.Connection = Utl_RDB.D_CON
            D_CMD = P1
            D_CMD.CommandTimeout = 20000

            Dim D_SQR As SqlClient.SqlDataReader

            D_SQR = D_CMD.ExecuteReader()
            Try
                If Not (D_SQR Is Nothing) Then

                    If Not (D_SQR.IsClosed) Then

                        Dim D_SCH = D_SQR.GetSchemaTable()

                        Dim D_DAT As DataTable = New DataTable()

                        For Each row As DataRow In D_SCH.Rows
                            Dim D_COL As DataColumn = New DataColumn()

                            D_COL.ColumnName = row("ColumnName").ToString()
                            D_COL.DataType = Type.GetType(row("DataType").ToString())

                            If D_COL.DataType = System.Type.GetType("System.String") Then
                                D_COL.MaxLength = CType(row("ColumnSize"), Integer)
                            End If

                            D_DAT.Columns.Add(D_COL)
                        Next

                        D_RTN.Tables.Add(D_DAT)

                    End If

                End If

            Catch ex As Exception
                Throw ex
            Finally
                D_CMD.Dispose()
                D_SQR.Close()
            End Try

            '
        Catch ex As SqlException
            If ex.Number.Equals(233) AndAlso Utl_RDB.D_CNT.Equals(0) Then
                'タイムアウトでコネクションが切れた場合 -> 接続し直して再実行 (1 回のみ)
                Utl_RDB.D_CNT = 1
                If Not Utl_RDB.FNC_CLS_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
                    GoTo EXIT_FUNCTION
                End If
                If Not Utl_RDB.FNC_RDB_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
                    GoTo EXIT_FUNCTION
                End If
                D_RTN = Utl_RDB.FNC_GET_DAT(P1.CommandText)
            Else
                Utl_RDB.D_CNT = 0
                Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
            '
        Finally
            If Not IsNothing(D_ADP) Then
                D_ADP.Dispose()
                D_ADP = Nothing
            End If
            If Not IsNothing(D_CMD) Then
                D_CMD.Dispose()
                D_CMD = Nothing
            End If
            '
            Cursor.Current = Cursors.Default
        End Try
        '
EXIT_FUNCTION:
        FNC_EXC_CMD2 = D_RTN
        Exit Function
    End Function
    ''' <summary>
    ''' PDF削除
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_FIL_DEL_Click_1(sender As Object, e As EventArgs) Handles BTN_FIL_DEL.Click
        'MsgBox(CType(sender, UploadItem).JYUCYU_NO & ":" & CType(sender, UploadItem).SEQNO.ToString)
        If DSP_FIL_LST.SelectedItems.Count = 0 Then
            System.Windows.Forms.MessageBox.Show(Me, "対象が選択されていません。", Me.Text)
            Exit Sub
        End If

        If DSP_FIL_LST.SelectedItems.Count = 0 Then Exit Sub

        Dim L_DAT As DataTable = Utl_RDB.FNC_GET_TBL("[SPC_CU_F105_DEL1] " & DSP_FIL_LST.SelectedItems(0).SubItems(2).Text & "," & If(D_PDF_STS = "", "''", Utl_RDB.FNC_SQL_VAL(FNC_GET_KEY)))
        GetPDFLIST()
    End Sub

    ''' <summary>
    ''' PDF参照
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BTN_FIL_REF_Click_1(sender As Object, e As EventArgs) Handles BTN_FIL_REF.Click
        If DSP_FIL_LST.SelectedItems.Count = 0 Then
            System.Windows.Forms.MessageBox.Show(Me, "対象が選択されていません。", Me.Text)
            Exit Sub
        End If
        'MsgBox(CType(sender, UploadItem).JYUCYU_NO & ":" & CType(sender, UploadItem).SEQNO.ToString)
        Dim L_DAT As DataTable = Utl_RDB.FNC_GET_TBL("[SPC_CU_F105_FND1] " & DSP_FIL_LST.SelectedItems(0).SubItems(2).Text)
        If Utl_RDB.FNC_CHK_DAT(L_DAT) Then
            Dim D_PATH As String = Application.ExecutablePath.Substring(0, Application.ExecutablePath.LastIndexOf("\")) & "\" & System.Configuration.ConfigurationManager.AppSettings("WORKFLD")
            Dim D_FIL_NAME As String = L_DAT.Rows(0)("FILENAME").ToString().Substring(0, L_DAT.Rows(0)("FILENAME").ToString.LastIndexOf(".")) & "_" & Now.ToString("yyyyMMddhhmmss") & Now.Millisecond.ToString & "." & L_DAT.Rows(0)("FILENAME").ToString().Substring(L_DAT.Rows(0)("FILENAME").ToString.LastIndexOf("."))
            Try
                If Not System.IO.Directory.Exists(D_PATH) Then
                    System.IO.Directory.CreateDirectory(D_PATH)
                End If
                System.IO.File.WriteAllBytes(D_PATH & "\" & D_FIL_NAME, CType(L_DAT.Rows(0)("Data"), Byte()))
                Dim L_PRO As System.Diagnostics.Process = System.Diagnostics.Process.Start(D_PATH & "\" & D_FIL_NAME)

            Catch ex As Exception

            End Try
        End If

    End Sub
    'Private Sub DSP_FIL_LST_ControlAdded(sender As Object, e As ControlEventArgs) Handles DSP_FIL_LST.ControlAdded
    '    BTN_ENB_CHG()
    'End Sub
    'Private Sub DSP_FIL_LST_ControlRemoved(sender As Object, e As ControlEventArgs) Handles DSP_FIL_LST.ControlRemoved
    '    BTN_ENB_CHG()
    'End Sub
    'Private Sub BTN_ENB_CHG()
    '    If DSP_FIL_LST.Items.Count > 0 Then
    '        BTN_FIL_DEL.Enabled = True
    '        BTN_FIL_REF.Enabled = True
    '    Else
    '        BTN_FIL_DEL.Enabled = True
    '        BTN_FIL_REF.Enabled = True
    '    End If

    'End Sub
#End Region

   
    
   
End Class