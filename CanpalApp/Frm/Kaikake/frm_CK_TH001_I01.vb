'****************************************************************************************************
'*
'* Summary         : 手配入力
'*
'* Create Date     : 2016/04/19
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
''' 手配入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CK_TH001_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn

#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_ORDER_NO
        TXT_NENDO
        '
        TXT_TEHAI_CD
        TXT_TEHAI_DAY
        '
        TXT_HINCD
        TXT_SIZE
        TXT_COLOR
        TXT_PRO_UNIT_PRICE
        TXT_ORIGINAL_UNIT_PRICE
        '
    End Enum

    Public Property D_SHOW_MODE As String = "" '2016/11/18 A263

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CK_TH001_I01"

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
    Private D_PRG_VER As String = "Ver.2025.06.25"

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
    ''' ステータス区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STATUS_KBN As String = ""


#End Region

#Region "明細項目用変数"

    Dim D_TXT_DELIVERY_DAY(4) As GcDate
    Dim D_TXT_ORDER_SU(4) As GcNumber
    Dim D_DSP_AMOUNT(4) As GcNumber

    ''' <summary>
    ''' 入荷数
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_NYUKA_SU(4) As Decimal

    ''' <summary>
    ''' 行インデックス（内部変数）
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_ORDER_GYONO(4) As Integer

    ''' <summary>
    ''' KEY項目(明細)
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_KEY_DTL(5)() As String

    ''' <summary>
    ''' 入荷数計
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TOTAL_NYUKA_SU As Decimal

    ''' <summary>
    ''' 明細最大行定数
    ''' </summary>
    ''' <remarks></remarks>
    Const C_MAX_DTL As Integer = 5

    ''' <summary>
    ''' 明細用変数
    ''' </summary>
    ''' <remarks></remarks>
    Enum D_DTL_INDEX As Integer
        TXT_DELIVERY_DAY
        TXT_ORDER_SU
    End Enum
    ' 

#End Region

#Region "内部定数"
    ''' <summary>
    ''' 確認ダイアログメッセージボックス用(指図番号=商品番号か?)
    ''' </summary>
    ''' <remarks></remarks>
    Const C_CHK_MSG_ORDER_NO As String = "指図番号=商品番号でよろしいですか?"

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
            ' 20161013 A263 照会画面から
            If D_SHOW_MODE <> "" Then

                Me.TXT_ORDER_NO.Text = D_SHOW_MODE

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
            '
            Select Case sender.Name
                Case TXT_ORDER_NO.Name
                    '--------------------------------------
                    ' 桁数以下の場合エラー
                    '--------------------------------------
                    If TXT_ORDER_NO.Text.Length < TXT_ORDER_NO.MaxLength And TXT_ORDER_NO.Text <> "" Then
                        Call SUB_MSG_DSP(TXT_ORDER_NO, CNS_COM.C_MSG_ERR_TTL)
                    Else
                        If Me.D_MOD.Equals("A") Then
                            '--------------------------------------
                            ' 新規時は、指図NOの存在チェック
                            '--------------------------------------
                            If TXT_ORDER_NO.Text <> "" Then

                                If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_ORDER_NO, TXT_ORDER_NO.Text) Then
                                    If FNC_CHK_ODR_NO() Then
                                        'Call SUB_KEY_ADD() 20161118
                                    Else
                                        TXT_ORDER_NO.Focus() : TXT_ORDER_NO.SelectAll()
                                        Call SUB_KEY_CLR()
                                    End If
                                End If
                            End If

                        Else
                            '--------------------------------------
                            ' そうでない場合通常どおり参照
                            '--------------------------------------
                            Call FNC_KEY_REF()
                        End If
                        End If
                Case TXT_NENDO.Name
                        If Me.D_MOD.Equals("A") Then
                            '
                        Else
                            Call FNC_KEY_REF()
                        End If
                Case TXT_TEHAI_CD.Name
                        Call SUB_REF_TEHAI()
                        '

                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                        Call SUB_REF_HINCD()
                        '
                Case TXT_PRO_UNIT_PRICE.Name
                        '
                Case TXT_ORIGINAL_UNIT_PRICE.Name
                        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_ORIGINAL_UNIT_PRICE, TXT_ORIGINAL_UNIT_PRICE.Text) Then
                            Call SUB_CAL_TTL()
                        End If
                        '
                        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_ORIGINAL_UNIT_PRICE, TXT_ORIGINAL_UNIT_PRICE.Text)
                        '
                Case TXT_ORDER_SU_1.Name : Call SUB_CHK_ORDERSU(0)
                Case TXT_ORDER_SU_2.Name : Call SUB_CHK_ORDERSU(1)
                Case TXT_ORDER_SU_3.Name : Call SUB_CHK_ORDERSU(2)
                Case TXT_ORDER_SU_4.Name : Call SUB_CHK_ORDERSU(3)
                Case TXT_ORDER_SU_5.Name : Call SUB_CHK_ORDERSU(4)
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
            Me.TXT_ORDER_NO.Focus()
            '
            '初期値を設定
            '処理日
            D_S001_001 = UTL_MST.FNC_REF_S001_001()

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
            TXT_ORDER_NO, _
            TXT_NENDO, _
            TXT_TEHAI_CD, TXT_TEHAI_CD, _
            TXT_HINCD, TXT_SIZE, TXT_COLOR, _
            TXT_PRO_UNIT_PRICE, TXT_ORIGINAL_UNIT_PRICE,
            TXT_DELIVERY_DAY_1, TXT_DELIVERY_DAY_2, TXT_DELIVERY_DAY_3, TXT_DELIVERY_DAY_3, TXT_DELIVERY_DAY_5, _
            TXT_ORDER_SU_1, TXT_ORDER_SU_2, TXT_ORDER_SU_3, TXT_ORDER_SU_4, TXT_ORDER_SU_5 _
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
                'RemoveHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
                RemoveHandler D_EDT_BSE(D_IDX).Leave, AddressOf TXT_Key_Leave
            Next
        End If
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
                'AddHandler D_EDT_BSE(D_IDX).GotFocus, AddressOf TXT_GotFocus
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
            '処理日
            Me.D_S001_001 = UTL_MST.FNC_REF_S001_001()
            Me.TXT_SYORI_DAY.Value = Me.D_S001_001
            Me.TXT_TEHAI_DAY.Value = Me.D_S001_001
            '
            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
            '
            For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                D_NYUKA_SU(D_IDX) = 0
                D_ORDER_GYONO(D_IDX) = 0
                '
                Call SUB_CTL_ENE_DTL(D_IDX, True)
            Next

            Call SUB_CTL_ENE_HIN(True)

            D_TOTAL_NYUKA_SU = 0.0
            '
            D_STATUS_KBN = ""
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
        D_TXT_DELIVERY_DAY = {TXT_DELIVERY_DAY_1, TXT_DELIVERY_DAY_2, TXT_DELIVERY_DAY_3, TXT_DELIVERY_DAY_4, TXT_DELIVERY_DAY_5}
        D_TXT_ORDER_SU = {TXT_ORDER_SU_1, TXT_ORDER_SU_2, TXT_ORDER_SU_3, TXT_ORDER_SU_4, TXT_ORDER_SU_5}
        D_DSP_AMOUNT = {DSP_AMOUNT_1, DSP_AMOUNT_2, DSP_AMOUNT_3, DSP_AMOUNT_4, DSP_AMOUNT_5}
    End Sub

    ''' <summary>
    ''' 明細クリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INI_DTL()
        '
        Dim D_IDX As Integer
        Try
            For D_IDX = 0 To D_TXT_DELIVERY_DAY.GetUpperBound(0) Step 1
                D_ORDER_GYONO(D_IDX) = D_IDX + 1
                ''
                D_TXT_DELIVERY_DAY(D_IDX).Clear()
                D_TXT_ORDER_SU(D_IDX).Clear()
                D_DSP_AMOUNT(D_IDX).Clear()
                D_NYUKA_SU(D_IDX) = 0

                Call SUB_CTL_ENE_DTL(D_IDX, True)
            Next
            D_TOTAL_NYUKA_SU = 0.0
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

            'Me.TXT_ORDER_NO.Enabled = True : Me.TXT_ORDER_NO.ReadOnly = False : Me.TXT_ORDER_NO.TabStop = True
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
                    'Me.TXT_ORDER_NO.Text = ""
                    'Me.TXT_NENDO.Text = ""
                    'Me.TXT_SYORI_DAY.Value = D_S001_001
                    'Me.TXT_TEHAI_DAY.Value = D_S001_001
                    ''
                    'Me.TXT_CANCEL_DAY.Value = Nothing
                    '------------------------------------------------------------------------------
                    '
                    'Me.TXT_ORDER_NO.Enabled = False : Me.TXT_ORDER_NO.ReadOnly = True : Me.TXT_ORDER_NO.TabStop = False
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
                    'Call SUB_KEY_ADD()
                    'For I = 0 To C_MAX_DTL - 1 Step 1 : Call SUB_KEY_DTL_ADD(I) : Next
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
            '----------------------------------------------
            '
            Me.TXT_ORDER_NO.Focus()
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
        Dim D_STS As Boolean = False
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
            If TXT_ORDER_NO.Text.Equals("") Then
                Call Utl_Err.FNC_ERR_ADD(TXT_ORDER_NO, LBL_ORDER_NO, CNS_COM.C_MSG_MST_INP)
                D_RTN = False
            ElseIf TXT_ORDER_NO.Text.Length < TXT_ORDER_NO.MaxLength Then
                Call Utl_Err.FNC_ERR_ADD(TXT_ORDER_NO, LBL_ORDER_NO, CNS_COM.C_MSG_ERR_TTL)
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
                '------------------------------------------
                ' 処理日
                '------------------------------------------
                If IsNothing(TXT_SYORI_DAY.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYORI_DAY, LBL_SYORI_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------
                ' 手配先CD
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_TEHAI_CD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_TEHAI_CD, LBL_TEHAI_CD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------
                ' 手配日
                '------------------------------------------
                If IsNothing(TXT_TEHAI_DAY.Value) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_TEHAI_DAY, LBL_TEHAI_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '------------------------------------------
                ' 商品CD
                '------------------------------------------
                If Val(Utl_COM.FNC_CNV_NUL(TXT_HINCD.Text, "0")) = 0 Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                Else
                    D_SQL = "SPC_CC_M101_INQ5 " & _
                           Utl_COM.FNC_UPD_USR & "," & _
                           Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                           Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                           Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                           Utl_RDB.FNC_SQL_VAL(TXT_SYORI_DAY) & ",0"
                    '
                    '----------------------------------------------
                    ' SQL発行
                    '----------------------------------------------
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    '---------------------------------------------
                    ' セット品番での手配は出来ないのでエラーにする
                    '---------------------------------------------
                    If Not IsNothing(D_TBL) Then
                        If D_TBL.Rows.Count > 0 Then
                            If (Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SET_KBN"), "") = "1") Then
                                '---------------------------------------------
                                'セット品の場合
                                '---------------------------------------------
                                'MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品のため入力できません。", _
                                '                "確認", MessageBoxButtons.OK)
                                'Call SUB_MSG_DSP(TXT_HINCD, _
                                '                 "商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品のため入力できません。")
                                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, "商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品のため入力できません。")
                                D_RTN = False
                            End If
                        Else
                            Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, "商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品は登録されていません。")
                            D_RTN = False
                        End If
                    End If

                End If
                '------------------------------------------
                ' 加工賃・原価⇒０もOK
                ' ただし、加工賃 > 原価はエラー 
                '------------------------------------------
                If Not (Utl_COM.FNC_CNV_NUL(TXT_PRO_UNIT_PRICE.Value, 0) = 0) OrElse _
                    Not (Utl_COM.FNC_CNV_NUL(TXT_ORIGINAL_UNIT_PRICE.Value, 0) = 0) Then
                    If (Utl_COM.FNC_CNV_NUL(TXT_PRO_UNIT_PRICE.Value, 0)) > (Utl_COM.FNC_CNV_NUL(TXT_ORIGINAL_UNIT_PRICE.Value, 0)) Then
                        Call Utl_Err.FNC_ERR_ADD(TXT_PRO_UNIT_PRICE, LBL_PRO_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                        D_RTN = False
                    End If
                End If
                '------------------------------------------
                ' 明細
                '------------------------------------------
                For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                    '------------------------------------------
                    ' 納期/手配数量
                    '------------------------------------------
                    If IsNothing(D_TXT_DELIVERY_DAY(D_IDX).Value) Then
                        '------------------------------------------
                        ' 納期のない欄に手配数量が入力されたらエラー
                        '------------------------------------------
                        If Not (Utl_COM.FNC_CNV_NUL(D_TXT_ORDER_SU(D_IDX).Value, 0) = 0) Then
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_DELIVERY_DAY(D_IDX), LBL_DELIVERY_DAY, "納期を" & CNS_COM.C_MSG_MST_INP)
                            D_RTN = False
                        End If
                    Else
                        If (Utl_COM.FNC_CNV_NUL(D_TXT_ORDER_SU(D_IDX).Value, 0) = 0) Then
                            '------------------------------------------
                            ' 新規登録の場合は、
                            ' 手配数=0の明細行は作成しない。
                            '------------------------------------------
                            If D_MOD.Equals("A") Then
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_ORDER_SU(D_IDX), LBL_ORDER_SU, CNS_COM.C_MSG_MST_INP)
                                D_RTN = False
                            End If
                            '
                        Else
                            '明細入力済チェック
                            D_STS = True
                        End If
                    End If
                    '
                    '------------------------------------------
                    ' 更新の場合
                    '------------------------------------------
                    If Me.D_MOD = "U" Then
                        '入荷が始まっても以下の条件で入荷数を所得して納期の上の行から消し込んで消し込まれた行は変更できない
                        'CK_F101:ORDER_NO        =   CK_F001:ORDER_NO 
                        'CK_F101:NENDO           =   CK_F001:NENDO 
                        'CK_F101:NYUKA_SUの合計値　を　Ⅰ行目の納期の手配数より　消し込んで
                        '　CK_F002:ORDER_SU が消し込まれたら変更不可の行とする
                        'CK_F002:ORDER_SU  >   入荷数の行は変更可能。　納期も変更可能。
                    End If
                Next
                '
                If Not D_STS Then
                    '--------------------------------------
                    '明細入力ナシの場合
                    '--------------------------------------
                    Call Utl_Err.FNC_ERR_ADD(TXT_DELIVERY_DAY_1, LBL_DELIVERY_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                    '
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
        Dim D_PRE_ORDER_NO As String = ""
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
                    D_SQL = "SPC_CK_F001_ACT1 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '-----------------------------------------------------------------------------------
                    '- ヘッダー：CK_F001
                    '-----------------------------------------------------------------------------------
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ORDER_NO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NENDO) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYORI_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TEHAI_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TEHAI_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_CANCEL_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(DSP_TEHAI_NAME) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(DSP_HIN_MEI) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(DSP_SIZE_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(DSP_COLOR_NAME) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_PRO_UNIT_PRICE) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ORIGINAL_UNIT_PRICE) & ","

                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CHK_KANNOU_KBN) & ","

                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO)
                    '
                    '-----------------------------------------------------------------------------------
                    '- 明細：CK_F002
                    '-----------------------------------------------------------------------------------
                    For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                        '--------------------------------------------------------------------------
                        ' 明細行NOをセット（新規の場合は、上から行NOを振る）
                        '--------------------------------------------------------------------------
                        If D_MOD.Equals("A") Then D_ORDER_GYONO(D_IDX) = D_IDX + 1
                        D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(D_ORDER_GYONO(D_IDX))
                        '--------------------------------------------------------------------------
                        '
                        D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(D_TXT_DELIVERY_DAY(D_IDX))
                        D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(D_TXT_ORDER_SU(D_IDX))
                        D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(D_NYUKA_SU(D_IDX))
                        '
                    Next
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CK_F001_ACT2 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_PRG_ID & "',"
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_ORDER_NO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NENDO)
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
                                TXT_ORDER_NO.Focus()
                                '    '
                            Case "1", "1001", "1004", "1005" '指図NO
                                Call Utl_Err.FNC_ERR_ADD(TXT_ORDER_NO, LBL_ORDER_NO, .Item("message"))
                                TXT_ORDER_NO.Focus()
                                '
                            Case "2"        '年度
                                Call Utl_Err.FNC_ERR_ADD(TXT_NENDO, LBL_NENDO, .Item("message"))
                                TXT_NENDO.Focus()

                            Case "3"        '手配先CD
                                Call Utl_Err.FNC_ERR_ADD(TXT_TEHAI_CD, LBL_TEHAI_CD, .Item("message"))
                                TXT_TEHAI_CD.Focus()

                            Case "4"        '手配日
                                Call Utl_Err.FNC_ERR_ADD(TXT_TEHAI_DAY, LBL_TEHAI_DAY, .Item("message"))
                                TXT_TEHAI_DAY.Focus()

                            Case "5", "1003"        '商品CD
                                Call Utl_Err.FNC_ERR_ADD(TXT_HINCD, LBL_HINCD, .Item("message"))
                                TXT_HINCD.Focus()


                            Case "6" '加工賃
                                Call Utl_Err.FNC_ERR_ADD(TXT_PRO_UNIT_PRICE, LBL_PRO_UNIT_PRICE, .Item("message"))
                                TXT_PRO_UNIT_PRICE.Focus()


                            Case "1002"             'キャンセル日
                                Call Utl_Err.FNC_ERR_ADD(TXT_CANCEL_DAY, LBL_CANCEL_DAY, .Item("message"))
                                TXT_CANCEL_DAY.Focus()
                                '
                            Case "201"
                                '明細(納期)
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_DELIVERY_DAY(.Item("row")), LBL_DELIVERY_DAY, .Item("message"))
                                D_TXT_DELIVERY_DAY(.Item("row")).Focus()
                                '
                            Case "202"
                                '明細(手配数量)
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_ORDER_SU(.Item("row")), LBL_ORDER_SU, .Item("message"))
                                D_TXT_ORDER_SU(.Item("row")).Focus()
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
            D_PRE_ORDER_NO = Utl_COM.FNC_CNV_NUL(D_DAT.Tables(1).Rows(0).Item("ORDER_NO"), "")
            '
            '正常終了
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                Call FNC_SCR_INT() ' 20160904
                Call SUB_KEY_CLR()
                'Call FNC_KEY_REF()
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
            DSP_PRE_ORDER_NO.Text = D_PRE_ORDER_NO
            '
            TXT_ORDER_NO.Focus() : TXT_ORDER_NO.SelectAll()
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
                Case TXT_ORDER_NO.Name
                    If Not D_MOD = "A" Then
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
                    '
                Case TXT_TEHAI_CD.Name
                    D_SQL = "EXECUTE SPC_CC_M005_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M005_F01(D_RCV_LST_IDX.TXT_TEHAI_CD, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD.Name, TXT_SIZE.Name, TXT_COLOR.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD, D_SQL, False, Me.Name)
                    CType(D_FRM, frm_CC_M101_F01).SET_KBN = "0"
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
        Dim D_FRM As frm_CK_TH001_F01 = Nothing
        '
        Try
            D_FRM = New frm_CK_TH001_F01(D_RCV_LST_IDX.TXT_ORDER_NO, "", False, Me.Name)
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CK_TH001_F01"
                    .PRG_TITLE = "手配入力照会"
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
                Case D_RCV_LST_IDX.TXT_ORDER_NO
                    TXT_ORDER_NO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("指図NO"), "")
                    TXT_NENDO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("年度"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call FNC_KEY_REF()
                    '
                Case D_RCV_LST_IDX.TXT_HINCD
                    TXT_HINCD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("商品CD"), "")
                    TXT_SIZE.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("サイズ"), "")
                    TXT_COLOR.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("色"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_HINCD()
                    '
                Case D_RCV_LST_IDX.TXT_TEHAI_CD
                    TXT_TEHAI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("仕入先CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_TEHAI()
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


#End Region

#Region "DataSet"

    ''' <summary>
    ''' データセット
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT(ByRef P1 As DataSet, Optional ByVal P2 As Integer = 0)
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
            If P1.Tables(0).Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                With P1.Tables(0).Rows(P2)
                    TXT_ORDER_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("ORDER_NO"), "")
                    TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(.Item("NENDO"), "")
                    TXT_SYORI_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SYORI_DAY"), Nothing)
                    TXT_CANCEL_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("CANCEL_DAY"), Nothing)
                    '
                    TXT_TEHAI_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_CD"), "")
                    DSP_TEHAI_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_NAME"), "")
                    TXT_TEHAI_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_DAY"), Nothing)
                    '
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                    DSP_HIN_MEI.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                    DSP_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                    DSP_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                    '
                    TXT_PRO_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("PRO_UNIT_PRICE"), Nothing))
                    TXT_ORIGINAL_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORIGINAL_UNIT_PRICE"), Nothing))
                    '
                    '備考
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")

                    CHK_KANNOU_KBN.Checked = Utl_COM.FNC_CNV_NUL(.Item("KANNOU_KBN"), Nothing)
                    D_STATUS_KBN = Utl_COM.FNC_CNV_NUL(.Item("STATUS_KBN"), Nothing)
                    '
                    '明細
                    Call FNC_SET_DAT_DTL(D_DAT.Tables(1))
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_SET_IFO(P1.Tables(0), P2)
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
                '--------------------------------------------------------------------------------------
                ' 指図番号の頭2桁目が　1又は6の時は商品
                '--------------------------------------------------------------------------------------
                Dim D_CHK_NO As Char
                D_CHK_NO = TXT_ORDER_NO.Text(1)
                '
                If D_CHK_NO = "1" OrElse D_CHK_NO = "6" Then
                    Call SUB_CTL_ENE_HIN(False)
                Else
                    Call SUB_CTL_ENE_HIN(True)
                End If

                '
            Else
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("指図NO:" & Me.TXT_ORDER_NO.Text & "は存在しません。", _
                                    "確認", MessageBoxButtons.OK)
                    Me.TXT_ORDER_NO.Focus() : Me.TXT_ORDER_NO.SelectAll()
                End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                Call SUB_KEY_ADD()
                '
                Call FNC_SCR_INT()
                '
                'KEYを呼び出し
                TXT_ORDER_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_ORDER_NO), "").ToString
                TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_NENDO), "").ToString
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
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub FNC_SET_DAT2(ByRef P1 As DataSet, Optional ByVal P2 As Integer = 0)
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
            If P1.Tables(0).Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------
                With P1.Tables(0).Rows(P2)
                    TXT_ORDER_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("ORDER_NO"), "")
                    TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(.Item("NENDO"), "")
                    TXT_SYORI_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("SYORI_DAY"), Nothing)
                    TXT_CANCEL_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("CANCEL_DAY"), Nothing)
                    '
                    TXT_TEHAI_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_CD"), "")
                    DSP_TEHAI_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_NAME"), "")
                    TXT_TEHAI_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("TEHAI_DAY"), Nothing)
                    '
                    TXT_HINCD.Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                    TXT_SIZE.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                    TXT_COLOR.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                    DSP_HIN_MEI.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                    DSP_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                    DSP_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                    '
                    TXT_PRO_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("PRO_UNIT_PRICE"), Nothing))
                    TXT_ORIGINAL_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORIGINAL_UNIT_PRICE"), Nothing))
                    '
                    '備考
                    TXT_BIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO"), "")

                    'CHK_KANNOU_KBN.Checked = Utl_COM.FNC_CNV_NUL(.Item("KANNOU_KBN"), Nothing)
                    D_STATUS_KBN = Utl_COM.FNC_CNV_NUL(.Item("STATUS_KBN"), Nothing)
                    '
                    '明細
                    'Call FNC_SET_DAT_DTL(D_DAT.Tables(1))
                    '
                    '- 共通 --------------------------------------------------------------------------------
                    Call Ctl_USR_IFO.FNC_SET_IFO(P1.Tables(0), P2)
                    '---------------------------------------------------------------------------------------
                    '
                    '削除フラグ
                    'If CInt(Utl_COM.FNC_CNV_NUL(.Item("DEL_FLG"), 0)) > 0 Then
                    '    FNC_KEY.KeySets(0).Item(1).Enabled = False
                    '    '
                    '    Call Ctl_USR_IFO.FNC_DSP_DEL(2, STT_MSG)
                    '    'MessageBox.Show("ログインCD:" & TXT_USERCD.Text & "は修正不可の削除データです。", "確認", MessageBoxButtons.OK)
                    'Else
                    '    If D_MOD.Equals("M") AndAlso ADD_FLG Then
                    '        FNC_KEY.KeySets(0).Item(1).Enabled = True
                    '    End If
                    '    Call Ctl_USR_IFO.FNC_DSP_DEL(1, STT_MSG)
                    'End If
                End With
                '--------------------------------------------------------------------------------------
                ' 指図番号の頭2桁目が　1又は6の時は商品
                '--------------------------------------------------------------------------------------
                Dim D_CHK_NO As Char
                D_CHK_NO = TXT_ORDER_NO.Text(1)
                '
                If D_CHK_NO = "1" OrElse D_CHK_NO = "6" Then
                    Call SUB_CTL_ENE_HIN(False)
                Else
                    Call SUB_CTL_ENE_HIN(True)
                End If

                '
            Else
                If Not D_MOD.Equals("A") Then
                    MessageBox.Show("指図NO:" & Me.TXT_ORDER_NO.Text & "は存在しません。", _
                                    "確認", MessageBoxButtons.OK)
                    Me.TXT_ORDER_NO.Focus() : Me.TXT_ORDER_NO.SelectAll()
                End If
                '
                '画面初期化 ------------------------------------------------------------------------------
                '
                'KEYを保存
                Call SUB_KEY_ADD()
                '
                Call FNC_SCR_INT()
                '
                'KEYを呼び出し
                TXT_ORDER_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_ORDER_NO), "").ToString
                TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_NENDO), "").ToString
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
        '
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
            '明細クリア
            Call SUB_INI_DTL()
            '
            If P1.Rows.Count > 0 Then
                '- 項目参照 ----------------------------------------------------------------------------

                For D_IDX = 0 To P1.Rows.Count - 1 Step 1
                    With P1.Rows(D_IDX)
                        D_ORDER_GYONO(D_IDX) = Utl_COM.FNC_CNV_NUL(.Item("ORDER_GYONO"), 0)
                        '
                        D_TXT_DELIVERY_DAY(D_IDX).Value = Utl_COM.FNC_CNV_NUL(.Item("DELIVERY_DAY"), Nothing)
                        D_TXT_ORDER_SU(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORDER_SU"), Nothing))
                        D_NYUKA_SU(D_IDX) = Utl_COM.FNC_CNV_NUL(.Item("NYUKA_SU"), 0)
                        '
                        If D_IDX = 0 Then D_TOTAL_NYUKA_SU = Utl_COM.FNC_CNV_NUL(.Item("TOTAL_NYUKA_SU"), 0)
                        '------------------------------------
                        ' KEYを保存
                        '------------------------------------
                        Call SUB_KEY_DTL_ADD(D_IDX)
                        '
                    End With
                Next
                '
            End If
            Call SUB_DTL_CTL()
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
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_ORDER_NO, TXT_ORDER_NO.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_NENDO, TXT_NENDO.Text) Then
                '
                D_SQL = "SPC_CK_F001_INQ1 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_ORDER_NO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_NENDO)
                '
                D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
                '
                Call FNC_SET_DAT(D_DAT, 0)
            
                '------------------------------------
                ' 合計金額計算
                '------------------------------------
                Call SUB_CAL_TTL()
                '
            End If
            '
            '------------------------------------
            'KEYを保存
            '------------------------------------
            Call SUB_KEY_ADD()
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

    ''' <summary>
    ''' Key 参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_KEY_REF2()
        Try
            Call SUB_RMV_EVT()
            '
            Dim L_BUF As String = TXT_NENDO.Text

            If IsNumeric(L_BUF) Then
                D_SQL = "SPC_CK_F001_INQ1 " & _
                   Utl_COM.FNC_UPD_USR & "," & _
                   Utl_RDB.FNC_SQL_VAL(TXT_ORDER_NO) & "," & _
                 (Conversion.Int(L_BUF) - 1).ToString & ",1"
                '
                D_DAT = Utl_RDB.FNC_GET_DAT(D_SQL)
                '
                Call FNC_SET_DAT2(D_DAT, 0)
                TXT_NENDO.Text = L_BUF
                '------------------------------------
                ' 合計金額計算
                '------------------------------------
                Call SUB_CAL_TTL()
                '
                '
                '------------------------------------
                'KEYを保存
                '------------------------------------
                Call SUB_KEY_ADD()
            End If
              '
           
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
    '            'TXT_HINCD.Focus()
    '            'D_SQL = "SPC_CC_M101_MOV1 " & _
    '            '        Utl_COM.FNC_UPD_USR & "," & _
    '            '        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
    '            '        Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
    '            '        Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
    '            '        Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & _
    '            '        ",0"
    '            ''
    '            'D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
    '            ''
    '            'Call FNC_SET_DAT(D_TBL, 0)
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

#Region "KEYチェック"

    ''' <summary>
    ''' キーの追加
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_KEY_ADD()
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_ORDER_NO, TXT_ORDER_NO.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NENDO, TXT_NENDO.Text)
        '
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TEHAI_CD, TXT_TEHAI_CD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TEHAI_DAY, TXT_TEHAI_DAY.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_PRO_UNIT_PRICE, TXT_PRO_UNIT_PRICE.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_ORIGINAL_UNIT_PRICE, TXT_ORIGINAL_UNIT_PRICE.Text)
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
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_DELIVERY_DAY, D_TXT_DELIVERY_DAY(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_ORDER_SU, D_TXT_ORDER_SU(P1).Text)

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
        If (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_DELIVERY_DAY, D_TXT_DELIVERY_DAY(P1).Text)) OrElse _
           (FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_ORDER_SU, D_TXT_ORDER_SU(P1).Text)) Then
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

#Region "金額計算"

    ''' <summary>
    ''' 合計計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_TTL()
        Dim D_IDX As Integer = 0
        Dim D_TTL_ORDER_SU As Decimal = 0
        Dim D_TTL_AMOUNT As Decimal = 0
        '
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            '
            Call SUB_CAL_AMT(D_IDX)
            '
            D_TTL_ORDER_SU = D_TTL_ORDER_SU + Utl_COM.FNC_CNV_NUL(D_TXT_ORDER_SU(D_IDX).Value, 0)
            D_TTL_AMOUNT = D_TTL_AMOUNT + Utl_COM.FNC_CNV_NUL(D_DSP_AMOUNT(D_IDX).Value, 0)
        Next
        '
        DSP_TOTAL_ORDER_SU.Value = D_TTL_ORDER_SU
        DSP_TOTAL_AMOUNT.Value = D_TTL_AMOUNT
        '
    End Sub

    ''' <summary>
    ''' 金額計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_AMT(ByVal P1 As Integer)
        Dim D_AMT As Decimal = 0
        '
        '金額 = 手配数量 * 原価
        D_AMT = Utl_COM.FNC_CNV_NUL(D_TXT_ORDER_SU(P1).Value, 0) * Utl_COM.FNC_CNV_NUL(TXT_ORIGINAL_UNIT_PRICE.Value, 0)
        '
        D_DSP_AMOUNT(P1).Value = D_AMT
    End Sub

    ''' <summary>
    ''' 金額計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CHK_ORDERSU(ByVal P1 As Integer)
        If Not (D_TXT_ORDER_SU(P1).Value = 0) Then
            If FNC_KEY_DTL_CHK(P1) Then
                Call SUB_CAL_TTL()
            End If
        End If
        '
        Call SUB_KEY_DTL_ADD(P1)
        '
    End Sub

#End Region

#Region "指示番号チェック"

    ''' <summary>
    ''' 指示番号チェック
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_CHK_ODR_NO() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_STS As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '--------------------------------------------------------------------------------------
            '指図番号で過去の指図検索し過去３年間に同一キ―が存在したらエラー
            '存在しない場合は、本年度のYYYYを自動でセット。
            '⇒　3年は一巡しない事を前提。
            '--------------------------------------------------------------------------------------
            D_SQL = "SPC_CK_F001_INQ2 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_ORDER_NO)
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            If D_TBL.Rows.Count > 0 Then
                With D_TBL.Rows(0)
                    If Not Utl_COM.FNC_CNV_NUL(.Item("message"), "").Equals("") Then
                        '
                        'エラーが存在する場合
                        'Call SUB_MSG_DSP(Me.TXT_ORDER_NO, Utl_COM.FNC_CNV_NUL(.Item("message"), ""))　'20161118 A263
                        If Utl_COM.FNC_CNV_NUL(.Item("sts"), 0).Equals(1) Then
                            If System.Windows.Forms.MessageBox.Show(Me, Utl_COM.FNC_CNV_NUL(.Item("message"), ""), Me.LBL_ORDER_NO.Text, MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.No Then

                                D_RTN = False
                                '
                                GoTo END_CHK

                            End If
                        Else
                            System.Windows.Forms.MessageBox.Show(Me, Utl_COM.FNC_CNV_NUL(.Item("message"), ""), Me.LBL_ORDER_NO.Text)
                            D_RTN = False
                            '
                            GoTo END_CHK
                        End If

                    End If
                    '
                    '本年度のYYYYをセット
                    TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(.Item("NENDO"), "")

                    FNC_KEY_REF2()
                    D_RTN = True
                    'If D_CHK_NO = "1" OrElse D_CHK_NO = "6" Then
                    '    GoTo END_CHK
                End With
                '
            End If
            '
            '--------------------------------------------------------------------------------------
            '新規の時、指図番号の頭2桁目が　1又は6の時は指図番号を商品CDに自動セット
            '⇒　指図番号の頭2桁目が　1又は　6の時は必ず指示番号=商品CDか確認する。
            '--------------------------------------------------------------------------------------
            Dim D_CHK_NO As Char
            D_CHK_NO = TXT_ORDER_NO.Text(1)
            '
            If D_CHK_NO = "1" OrElse D_CHK_NO = "6" Then

                Call SUB_CTL_ENE_HIN(False)
                '
                Me.TXT_HINCD.Text = TXT_ORDER_NO.Text
                Me.TXT_SIZE.Text = ""
                Me.TXT_COLOR.Text = ""
                '------------------------------------------------
                ' 商品情報参照
                '------------------------------------------------
                Call SUB_REF_HINCD()
                '
            Else
                Call SUB_CTL_ENE_HIN(True)
            End If
            SUB_KEY_ADD()
            D_RTN = True
END_CHK:
            If D_RTN Then
                '
            Else
                ''画面初期化 ------------------------------------------------------------------------------
                ''
                ''KEYを保存
                'Call SUB_KEY_ADD()
                ''
                'Call FNC_SCR_INT()
                ''
                ''KEYを呼び出し
                'TXT_ORDER_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_ORDER_NO), "").ToString
                'TXT_NENDO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_NENDO), "").ToString
                ''-----------------------------------------------------------------------------------------
            End If
            '
        Catch ex As Exception
            D_RTN = False
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
    End Function


#End Region

#Region "商品項目制御"

    ''' <summary>
    ''' 商品項目使用可否
    ''' </summary>
    ''' <param name="P1">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_HIN(ByVal P1 As Boolean)
        Call SUB_CTL_ENE(TXT_HINCD, P1)
        Call SUB_CTL_ENE(TXT_SIZE, P1)
        Call SUB_CTL_ENE(TXT_COLOR, P1)
    End Sub

#End Region

#Region "商品参照"

    ''' <summary>
    ''' 商品参照
    ''' </summary>
    ''' <param name="OP1">金額初期化 T:する F:しない</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD(Optional ByVal OP1 As Boolean = True)
        'セット品番での手配は出来ないのでエラーにする
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text) OrElse _
               FNC_KEY_CHK(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text) Then
                If Not Utl_COM.FNC_CNV_NUL(TXT_HINCD, "").Equals("") Then
                    D_SQL = "SPC_CC_M101_INQ5 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_HINCD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SIZE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_COLOR) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_SYORI_DAY) & "," & _
                            IIf(OP1, 1, 0)
                    '
                    '----------------------------------------------
                    ' SQL発行
                    '----------------------------------------------
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    '
                    '---------------------------------------------
                    ' セット品番での手配は出来ないのでエラーにする
                    '---------------------------------------------
                    If Not IsNothing(D_TBL) Then
                        If D_TBL.Rows.Count > 0 Then
                            If (Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SET_KBN"), "") = "1") Then
                                '---------------------------------------------
                                'セット品の場合
                                '---------------------------------------------
                                'MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品のため入力できません。", _
                                '                "確認", MessageBoxButtons.OK)
                                Call SUB_MSG_DSP(TXT_HINCD, _
                                                 "商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "の商品はセット品のため入力できません。")
                            Else
                                DSP_HIN_MEI.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("NAME"), "")
                                DSP_SIZE_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SIZE_NAME"), "")
                                DSP_COLOR_NAME.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("COLOR_NAME"), "")
                                'DSP_GENKA_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("GENKA_UNIT_PRICE"), ""))
                                'DSP_HANBAI_UNIT_PRICE.Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("HANBAI_UNIT_PRICE"), ""))
                            End If
                        Else
                            'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                            If Not (TXT_HINCD.Text.Equals("")) AndAlso _
                               Not (TXT_SIZE.Text.Equals("")) AndAlso _
                               Not (TXT_COLOR.Text.Equals("")) Then
                                Call SUB_MSG_DSP(TXT_HINCD)
                                'MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "は存在しません。", _
                                '                "確認", MessageBoxButtons.OK)
                                '
                            End If
                            DSP_HIN_MEI.Text = ""
                            DSP_SIZE_NAME.Text = ""
                            DSP_COLOR_NAME.Text = ""
                            '
                        End If
                    Else
                        'すべて入力がある場合でデータがない場合はエラーメッセージ表示
                        If Not (TXT_HINCD.Text.Equals("")) AndAlso _
                           Not (TXT_SIZE.Text.Equals("")) AndAlso _
                           Not (TXT_COLOR.Text.Equals("")) Then
                            Call SUB_MSG_DSP(TXT_HINCD)
                            'MessageBox.Show("商品CD:" & TXT_HINCD.Text & "サイズ:" & TXT_SIZE.Text & "色:" & TXT_COLOR.Text & "は存在しません。", _
                            '                "確認", MessageBoxButtons.OK)
                            '
                        End If
                        '
                        DSP_HIN_MEI.Text = ""
                        DSP_SIZE_NAME.Text = ""
                        DSP_COLOR_NAME.Text = ""
                        '
                    End If
                End If
            End If
            '
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_HINCD, TXT_HINCD.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SIZE, TXT_SIZE.Text)
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_COLOR, TXT_COLOR.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "手配先参照"

    ''' <summary>
    ''' 手配先参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_TEHAI()
        If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_TEHAI_CD, TXT_TEHAI_CD.Text) Then
            UTL_MST.SUB_REF_M005(TXT_TEHAI_CD, DSP_TEHAI_NAME)
        End If
        '
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TEHAI_CD, TXT_TEHAI_CD.Text)
    End Sub

#End Region

#Region "明細制御"
    ''' <summary>
    ''' 明細項目使用可否
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_DTL(ByVal P1 As Integer, ByVal P2 As Boolean)
        Call SUB_CTL_ENE(D_TXT_DELIVERY_DAY(P1), P2)
        Call SUB_CTL_ENE(D_TXT_ORDER_SU(P1), P2)
    End Sub

    ''' <summary>
    ''' 入荷数消しこみ
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_DTL_CTL()
        Dim D_IDX As Integer = 0
        Dim D_CAL_NYUKA_SU As Decimal = 0
        Try
            D_CAL_NYUKA_SU = D_TOTAL_NYUKA_SU
            '
            '----------------------------------------------
            ' 入荷数計=0の場合、何もしない
            '----------------------------------------------
            If D_CAL_NYUKA_SU = 0 Then
                GoTo EXIT_SUB
            End If
            '
            '----------------------------------------------
            ' CK_F101:NYUKA_SUの合計値をⅠ行目の納期の手配数より消し込んで
            ' CK_F002:ORDER_SU が消し込まれたら変更不可の行とする
            '----------------------------------------------
            For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                '入荷数を消しこみ
                D_CAL_NYUKA_SU = D_CAL_NYUKA_SU - Utl_COM.FNC_CNV_NUL(D_TXT_ORDER_SU(D_IDX).Value, 0)
                '
                '--------------------------------
                '消し込みした結果、項目の制御
                '--------------------------------
                If D_CAL_NYUKA_SU > 0 Then
                    Call SUB_CTL_ENE_DTL(D_IDX, False)
                ElseIf D_CAL_NYUKA_SU = 0 Then
                    Call SUB_CTL_ENE_DTL(D_IDX, False)
                    GoTo EXIT_SUB
                Else
                    Call SUB_CTL_ENE_DTL(D_IDX, True)
                    GoTo EXIT_SUB
                End If
            Next
            '
        Catch ex As Exception
            Throw ex
        End Try
EXIT_SUB:
        Exit Sub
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
            '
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
#End Region

End Class