'****************************************************************************************************
'*
'* Summary         : 入庫待ち入力
'*
'* Create Date     : 2016/04/27
'* Author          : M.Togashi
'*
'* Last Update     : 2016/10/11
'* Updater         : A263
'* Updated Contents: 商品名等最大長、文字単位変更
'*
'* Last Update     : 2016/10/26
'* Updater         : A235
'* Updated Contents: 1.課題No33:得意先ＣＤを入れなおした際、営業担当を登録されている担当に変わるよう対応
'*
'* Last Update     : 2016/10/31
'* Updater         : A235
'* Updated Contents: 1.CU_F101:STATUS_KBN<30 AND CU_F103:SYUKA_SIJI_NO>0時は、出荷指示NOを保持する対応
'*
'* Last Update     : 20190826
'* Updater         : A263
'* Updated Contents: 消費税変更判定ロジック変更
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

''' <summary>
''' 入庫待ち入力
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_JU003_I01
    Implements Common.IntCmnFrm
    Implements Common.intKenKbn


#Region "Member Variable"

    ''' <summary>
    ''' キー項目
    ''' </summary>
    ''' <remarks></remarks>
    Private Enum D_RCV_LST_IDX As Integer
        TXT_JYUCYU_NO
        '
        TXT_TOKUI_CD
        TXT_TOKUI_CD_2
        '
        TXT_NONYU_CD
        TXT_NONYU_CD_2
        TXT_NONYU_ZIPCD
        TXT_TANCD
        TXT_SYUKA_SOKO
        TXT_SYUKA_DAY
        '
        TXT_HINCD_1
        TXT_HINCD_2
        TXT_HINCD_3
        TXT_HINCD_4
        TXT_HINCD_5
        TXT_HINCD_6
        '
        SHT_CHILD_1
        SHT_CHILD_2
        SHT_CHILD_3
        SHT_CHILD_4
        SHT_CHILD_5
        SHT_CHILD_6
    End Enum

    ''' <summary>
    ''' ストアド(表示用)
    ''' </summary>
    ''' <remarks></remarks>
    Private D_PRG_ID As String = "frm_CC_JU003_I01"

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
    Private D_PRG_VER As String = "Ver.2016.10.11"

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
    ''' 請求先端数区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TAX_HASUKBN As Integer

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
    ''' 受注数量
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_SURYO(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 受注単価
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_JYUCHU_UNIT_PRICE(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 原価
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_ORIGINAL_UNIT_PRICE(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' TAX率
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_TAX_RATE(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 備考１
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_BIKO1(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 備考２
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_BIKO2(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 発注NO
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TXT_ORDER_NO(5) As GrapeCity.Win.Editors.GcTextBox
    ''' <summary>
    ''' 金額
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_AMOUNT(5) As GrapeCity.Win.Editors.GcNumber
    ''' <summary>
    ''' 在庫数
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DSP_STOCK(5) As GrapeCity.Win.Editors.GcNumber
    Dim D_DSP_ORDER_SU(5) As GrapeCity.Win.Editors.GcNumber
    Dim D_DSP_TEHAI_SU(5) As GrapeCity.Win.Editors.GcNumber
    '
    ''' <summary>
    ''' 雑区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_ZATU_KBN(5) As Integer
    ''' <summary>
    ''' 在庫管理区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STOCK_KBN(5) As Integer
    ''' <summary>
    ''' 原価解除区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_COST_KBN(5) As Integer

    ''' <summary>
    ''' ステータス区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_STATUS_KBN As String = ""


    ''' <summary>
    ''' セット区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SET_KBN(5) As Integer

    ''' <summary>
    ''' 出荷指示済区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SYUKA_SIJI_KBN(5) As Integer

    ''' <summary>
    ''' 子商品タブコントロール
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TAB_CTL(5) As GrapeCity.Win.Containers.GcTabPage

    Dim D_SHT_CHILD(5) As GrapeCity.Win.MultiRow.GcMultiRow

    Const C_CEL_DSP_NO As String = "DSP_NO"
    Const C_CEL_DSP_HINCD As String = "DSP_HINCD"
    Const C_CEL_DSP_SIZE As String = "DSP_SIZE"
    Const C_CEL_DSP_COLOR As String = "DSP_COLOR"
    Const C_CEL_DSP_HIN_NAME As String = "DSP_HIN_NAME"
    Const C_CEL_DSP_HIN_SEQ As String = "DSP_HIN_SEQ"
    Const C_CEL_DSP_CHILD_HINCD As String = "DSP_CHILD_HINCD"
    Const C_CEL_DSP_CHILD_SIZE As String = "DSP_CHILD_SIZE"
    Const C_CEL_DSP_CHILD_COLOR As String = "DSP_CHILD_COLOR"
    Const C_CEL_DSP_CHILD_HIN_NAME As String = "DSP_CHILD_HIN_NAME"
    Const C_CEL_DSP_KOSEI_SU As String = "DSP_KOSEI_SU"
    Const C_CEL_DSP_ORDER_SU As String = "DSP_ORDER_SU"
    Const C_CEL_TXT_SYUKA_SOKO As String = "TXT_SYUKA_SOKO"
    Const C_CEL_DSP_SYUKA_SOKO_NAME As String = "DSP_SYUKA_SOKO_NAME"
    Const C_CEL_DSP_STOCK As String = "DSP_STOCK"
    Const C_CEL_TXT_SURYO As String = "TXT_SURYO"
    Const C_CEL_DSP_SURYO As String = "DSP_SURYO"
    Const C_CEL_TXT_SYUKA_DAY As String = "TXT_SYUKA_DAY"

    ''' <summary>
    ''' キー保存
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_SHT_KEY(5)() As String

    Private Enum D_SHT_CEL_IDX As Integer
        CEL_TXT_SYUKA_SOKO
    End Enum

    ''' <summary>
    ''' 消費税率１
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TAX_RATE1(5) As Decimal
    ''' <summary>
    ''' 消費税率２
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TAX_RATE2(5) As Decimal
    ''' <summary>
    ''' 消費税率開始日
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_TAX_RATE2_DAY(5) As Date

    ''' <summary>
    ''' 注文引当順
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_ORDER_HIKI_TURN(5) As Integer

    ''' <summary>
    ''' 伝票入力区分
    ''' </summary>
    ''' <remarks></remarks>
    Dim D_DENINP_KBN(5) As Integer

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
        TXT_JYUCHU_UNIT_PRICE
        TXT_ORIGINAL_UNIT_PRICE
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

#Region "Public Property"
    ''' <summary>
    ''' キー（受注NO）
    ''' </summary>
    ''' <remarks></remarks>
    Private P_JYUCYU_NO As String = ""
    ''' <summary>
    ''' キー(受注NO)セット
    ''' </summary>
    ''' <value></value>
    ''' <remarks></remarks>
    Public WriteOnly Property JYUCYU_NO As String
        Set(value As String)
            P_JYUCYU_NO = value
        End Set
    End Property

    ''' <summary>
    ''' データ更新フラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private P_DAT_UPD_FLG As Boolean = False
    ''' <summary>
    ''' データ更新フラグ(画面起動後、一度でも更新した場合Ｔ)
    ''' </summary>
    ''' <value></value>
    ''' <returns>更新（Ｔ：した　Ｆ：しない）</returns>
    ''' <remarks></remarks>
    Public ReadOnly Property DAT_UPD_FLG As Boolean
        Get
            Return P_DAT_UPD_FLG
        End Get
    End Property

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

#Region "Event Code "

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
                Case TXT_JYUCYU_NO.Name
                    Call FNC_KEY_REF()
                    '
                Case TXT_TOKUI_CD.Name, TXT_TOKUI_CD_2.Name
                    Call SUB_REF_TOKUI_CD()
                Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                    Call SUB_REF_NONYU_CD()
                Case TXT_NONYU_ZIPCD.Name
                    Call SUB_REF_ZIP()
                Case TXT_TANCD.Name
                    Call SUB_REF_TANCD()
                Case TXT_SYUKA_SOKO.Name
                    Call SUB_REF_SYUKA_SOKO()
                Case TXT_SYUKA_DAY.Name
                    If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_SYUKA_DAY, TXT_SYUKA_DAY.Text)) Then
                        '
                        If UTL_MST.FNC_CHK_EIG_DAY(TXT_SYUKA_DAY, LBL_SYUKA_DAY.Text) Then
                            '
                            Call SUB_REF_HINCD_ALL(3)
                            '
                            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_DAY, TXT_SYUKA_DAY.Text)
                        Else
                            'KEYを呼び出し
                            'TXT_SYUKA_DAY.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_SYUKA_DAY), "").ToString
                        End If
                        '
                    End If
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
                Case TXT_SURYO_1.Name, TXT_JYUCHU_UNIT_PRICE_1.Name, TXT_ORIGINAL_UNIT_PRICE_1.Name
                    Call SUB_PRI_CAL(0)
                Case TXT_SURYO_2.Name, TXT_JYUCHU_UNIT_PRICE_2.Name, TXT_ORIGINAL_UNIT_PRICE_2.Name
                    Call SUB_PRI_CAL(1)
                Case TXT_SURYO_3.Name, TXT_JYUCHU_UNIT_PRICE_3.Name, TXT_ORIGINAL_UNIT_PRICE_3.Name
                    Call SUB_PRI_CAL(2)
                Case TXT_SURYO_4.Name, TXT_JYUCHU_UNIT_PRICE_4.Name, TXT_ORIGINAL_UNIT_PRICE_4.Name
                    Call SUB_PRI_CAL(3)
                Case TXT_SURYO_5.Name, TXT_JYUCHU_UNIT_PRICE_5.Name, TXT_ORIGINAL_UNIT_PRICE_5.Name
                    Call SUB_PRI_CAL(4)
                Case TXT_SURYO_6.Name, TXT_JYUCHU_UNIT_PRICE_6.Name, TXT_ORIGINAL_UNIT_PRICE_6.Name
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
            '外部から受注NOがセットされているかチェック
            '----------------------------------------------
            If Utl_COM.FNC_CNV_NUL(P_JYUCYU_NO, "").Equals("") Then
                '----------------------------------------------
                ' セットされていない場合は通常通り呼出
                '----------------------------------------------
                '----------------------------------------------
                '伝票関係は全て初期モードは新規
                'ただし、追加権限がない場合は参照する
                '----------------------------------------------
                If ADD_FLG Then
                    Call FNC_SET_MOD("A")
                Else
                    Call FNC_SET_MOD("M")
                End If
            Else
                '----------------------------------------------
                ' セットされている場合は参照モード
                '----------------------------------------------
                Call FNC_SET_MOD("M")
                '----------------------------------------------
                ' セットされている売上NOで、
                ' データを参照する
                '----------------------------------------------
                Me.TXT_JYUCYU_NO.Text = P_JYUCYU_NO
                Call FNC_KEY_REF()
                '
                '----------------------------------------------
            End If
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
            TXT_SURYO_1, TXT_SURYO_2, TXT_SURYO_3, TXT_SURYO_4, TXT_SURYO_5, TXT_SURYO_6, _
            TXT_JYUCHU_UNIT_PRICE_1, TXT_JYUCHU_UNIT_PRICE_2, TXT_JYUCHU_UNIT_PRICE_3, _
            TXT_JYUCHU_UNIT_PRICE_4, TXT_JYUCHU_UNIT_PRICE_5, TXT_JYUCHU_UNIT_PRICE_6, _
            TXT_ORIGINAL_UNIT_PRICE_1, TXT_ORIGINAL_UNIT_PRICE_2, TXT_ORIGINAL_UNIT_PRICE_3, _
            TXT_ORIGINAL_UNIT_PRICE_4, TXT_ORIGINAL_UNIT_PRICE_5, TXT_ORIGINAL_UNIT_PRICE_6 _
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
        'RemoveHandler CMB_TORI_KBN.SelectedValueChanged, AddressOf CMB_TORI_KBN_SelectedValueChanged
        RemoveHandler CMB_TORI_KBN.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_ROOT_NO.GotFocus, AddressOf CMB_GotFocus
        RemoveHandler CMB_EIGYO_BUCD.GotFocus, AddressOf CMB_GotFocus

        For D_IDX = 0 To D_SHT_CHILD.Count - 1 Step 1
            RemoveHandler D_SHT_CHILD(D_IDX).CellValidating, AddressOf SHT_CellValidated
            RemoveHandler D_SHT_CHILD(D_IDX).CellEnter, AddressOf SHT_CellEnter
        Next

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
        'AddHandler CMB_TORI_KBN.SelectedValueChanged, AddressOf CMB_TORI_KBN_SelectedValueChanged
        AddHandler CMB_TORI_KBN.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_ROOT_NO.GotFocus, AddressOf CMB_GotFocus
        AddHandler CMB_EIGYO_BUCD.GotFocus, AddressOf CMB_GotFocus

        For D_IDX = 0 To D_SHT_CHILD.Count - 1 Step 1
            AddHandler D_SHT_CHILD(D_IDX).CellValidating, AddressOf SHT_CellValidated
            AddHandler D_SHT_CHILD(D_IDX).CellEnter, AddressOf SHT_CellEnter
        Next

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
            Me.CMB_TORI_KBN._SetData("13")


            D_S001_001 = UTL_MST.FNC_REF_S001_001()
            Me.TXT_JYUCYU_DAY.Value = D_S001_001

            '----------------------------------------------
            ' 内部変数の初期化と、画面の使用不可制御
            '----------------------------------------------
            Dim D_IDX As Integer = 0
            D_TOKUI_ZATU_KBN = 0
            D_TOKUI_TAX_KBN = 0
            D_TAX_HASUKBN = 0
            D_NONYU_ZATU_KBN = 0
            D_STATUS_KBN = ""

            '▼売上対応追加
            '全体初期化
            Call SUB_CTL_ENE_SALE(True)
            '▲売上対応追加

            Call SUB_CTL_ENE_TOKUI(False)
            Call SUB_CTL_ENE_NONYU(False)
            '
            For D_IDX = 0 To C_MAX_DTL - 1 Step 1
                D_ZATU_KBN(D_IDX) = 0
                D_STOCK_KBN(D_IDX) = 1
                D_COST_KBN(D_IDX) = 0
                D_DENINP_KBN(D_IDX) = 0
                D_SET_KBN(D_IDX) = 0
                D_SYUKA_SIJI_KBN(D_IDX) = 0
                '
                D_TAX_RATE1(D_IDX) = 0
                D_TAX_RATE2(D_IDX) = 0
                D_TAX_RATE2_DAY(D_IDX) = Nothing
                '
                D_ORDER_HIKI_TURN(D_IDX) = 0
                '
                Call SUB_CTL_ENE_DTL(D_IDX)
                '
            Next
            '
            'セット品明細すべて初期化
            Call FNC_MRS_INT()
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
    ''' コンボボックス設定
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_INT_CMB()
        Try
            'Call Utl_COM.FNC_CMB_SET(Me)

            Me.CMB_TORI_KBN.IsSystemLibrary = True
            Me.CMB_TORI_KBN._SetData("13")
            Call SUB_CTL_ENE(Me.CMB_TORI_KBN, False)
            '
            Me.CMB_EIGYO_BUCD.IsSystemLibrary = True
            Me.CMB_ROOT_NO.IsSystemLibrary = True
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
        D_TXT_HINCD = {TXT_HINCD_1, TXT_HINCD_2, TXT_HINCD_3, TXT_HINCD_4, TXT_HINCD_5, TXT_HINCD_6}
        D_TXT_SIZE = {TXT_SIZE_1, TXT_SIZE_2, TXT_SIZE_3, TXT_SIZE_4, TXT_SIZE_5, TXT_SIZE_6}
        D_TXT_COLOR = {TXT_COLOR_1, TXT_COLOR_2, TXT_COLOR_3, TXT_COLOR_4, TXT_COLOR_5, TXT_COLOR_6}
        D_TXT_NAME = {TXT_NAME_1, TXT_NAME_2, TXT_NAME_3, TXT_NAME_4, TXT_NAME_5, TXT_NAME_6}
        D_TXT_SIZE_NAME = {TXT_SIZE_NAME_1, TXT_SIZE_NAME_2, TXT_SIZE_NAME_3, TXT_SIZE_NAME_4, TXT_SIZE_NAME_5, TXT_SIZE_NAME_6}
        D_TXT_COLOR_NAME = {TXT_COLER_NAME_1, TXT_COLER_NAME_2, TXT_COLER_NAME_3, TXT_COLER_NAME_4, TXT_COLER_NAME_5, TXT_COLER_NAME_6}
        D_TXT_SURYO = {TXT_SURYO_1, TXT_SURYO_2, TXT_SURYO_3, TXT_SURYO_4, TXT_SURYO_5, TXT_SURYO_6}
        D_TXT_JYUCHU_UNIT_PRICE = {TXT_JYUCHU_UNIT_PRICE_1, TXT_JYUCHU_UNIT_PRICE_2, TXT_JYUCHU_UNIT_PRICE_3, _
                                   TXT_JYUCHU_UNIT_PRICE_4, TXT_JYUCHU_UNIT_PRICE_5, TXT_JYUCHU_UNIT_PRICE_6}
        D_TXT_ORIGINAL_UNIT_PRICE = {TXT_ORIGINAL_UNIT_PRICE_1, TXT_ORIGINAL_UNIT_PRICE_2, TXT_ORIGINAL_UNIT_PRICE_3, _
                                     TXT_ORIGINAL_UNIT_PRICE_4, TXT_ORIGINAL_UNIT_PRICE_5, TXT_ORIGINAL_UNIT_PRICE_6}
        D_DSP_TAX_RATE = {DSP_TAX_RATE_1, DSP_TAX_RATE_2, DSP_TAX_RATE_3, DSP_TAX_RATE_4, DSP_TAX_RATE_5, DSP_TAX_RATE_6}
        D_TXT_BIKO1 = {TXT_BIKO1_1, TXT_BIKO1_2, TXT_BIKO1_3, TXT_BIKO1_4, TXT_BIKO1_5, TXT_BIKO1_6}
        D_TXT_BIKO2 = {TXT_BIKO2_1, TXT_BIKO2_2, TXT_BIKO2_3, TXT_BIKO2_4, TXT_BIKO2_5, TXT_BIKO2_6}
        D_TXT_ORDER_NO = {TXT_ORDER_NO_1, TXT_ORDER_NO_2, TXT_ORDER_NO_3, TXT_ORDER_NO_4, TXT_ORDER_NO_5, TXT_ORDER_NO_6}
        D_DSP_AMOUNT = {DSP_AMOUNT_1, DSP_AMOUNT_2, DSP_AMOUNT_3, DSP_AMOUNT_4, DSP_AMOUNT_5, DSP_AMOUNT_6}
        D_DSP_STOCK = {DSP_STOCK_1, DSP_STOCK_2, DSP_STOCK_3, DSP_STOCK_4, DSP_STOCK_5, DSP_STOCK_6}
        D_DSP_ORDER_SU = {DSP_ORDER_SU_1, DSP_ORDER_SU_2, DSP_ORDER_SU_3, DSP_ORDER_SU_4, DSP_ORDER_SU_5, DSP_ORDER_SU_6}
        D_DSP_TEHAI_SU = {DSP_TEHAI_SU_1, DSP_TEHAI_SU_2, DSP_TEHAI_SU_3, DSP_TEHAI_SU_4, DSP_TEHAI_SU_5, DSP_TEHAI_SU_6}
        '
        D_TAB_CTL = {TAB_CHILD_1, TAB_CHILD_2, TAB_CHILD_3, TAB_CHILD_4, TAB_CHILD_5, TAB_CHILD_6}
        D_SHT_CHILD = {SHT_CHILD_1, SHT_CHILD_2, SHT_CHILD_3, SHT_CHILD_4, SHT_CHILD_5, SHT_CHILD_6}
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
                D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Clear()
                D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Clear()
                D_DSP_TAX_RATE(D_IDX).Clear()
                D_TXT_BIKO1(D_IDX).Clear()
                D_TXT_BIKO2(D_IDX).Clear()
                D_TXT_ORDER_NO(D_IDX).Clear()
                D_DSP_AMOUNT(D_IDX).Clear()
                D_DSP_STOCK(D_IDX).Clear()
                D_DSP_ORDER_SU(D_IDX).Clear()
                D_DSP_TEHAI_SU(D_IDX).Clear()
                '
                D_ZATU_KBN(D_IDX) = 0
                D_STOCK_KBN(D_IDX) = 1
                D_COST_KBN(D_IDX) = 0
                D_DENINP_KBN(D_IDX) = 0
                D_SET_KBN(D_IDX) = 0
                D_SYUKA_SIJI_KBN(D_IDX) = 0
                '
                D_TAX_RATE1(D_IDX) = 0
                D_TAX_RATE2(D_IDX) = 0
                D_TAX_RATE2_DAY(D_IDX) = Nothing
                '
                D_ORDER_HIKI_TURN(D_IDX) = 0
                '
                Call SUB_CTL_ENE_DTL(D_IDX)
                '
                'セット品部分の初期化
                Call SUB_SET_VIS(D_IDX)
                Call FNC_MRS_INT(D_IDX)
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

            Me.TXT_JYUCYU_NO.Enabled = True : Me.TXT_JYUCYU_NO.ReadOnly = False : Me.TXT_JYUCYU_NO.TabStop = True
            Call SUB_CTL_ENE(Me.CMB_EIGYO_BUCD, False)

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
                    'Me.TXT_JYUCYU_NO.Text = ""
                    'Me.TXT_JYUCYU_DAY.Value = D_S001_001
                    '------------------------------------------------------------------------------
                    '
                    Me.TXT_JYUCYU_NO.Enabled = False : Me.TXT_JYUCYU_NO.ReadOnly = True : Me.TXT_JYUCYU_NO.TabStop = False
                    Call SUB_CTL_ENE(Me.CMB_EIGYO_BUCD, True)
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
    ''' <param name="P1">チェック時ダイアログ</param>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK(ByRef P1 As DialogResult) As Boolean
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
            If Not D_MOD.Equals("A") Then
                '------------------------------------------
                ' 受注NO : 新規の場合はKEYは空白
                '------------------------------------------
                If TXT_JYUCYU_NO.Text.Equals("") Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_NO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If

                '------------------------------------------
                ' 更新/削除の場合、
                ' ステータスのチェックを実施
                '------------------------------------------
                If Not (Utl_COM.FNC_CNV_NUL(TXT_SALE_NO.Text, "").Equals("")) Then
                    '------------------------------------------------
                    ' 画面の受注番号で売上が存在する場合は
                    ' 変更・削除不可
                    '------------------------------------------------
                    ' ただし、ステータスが60以下だった場合、
                    ' 納品先CD・納品先情報・出荷日・納品日のみ変更可能
                    '------------------------------------------------
                    '
                    If Val(D_STATUS_KBN) < 60 Then
                        '
                    Else
                        Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_NO, "売上計上済です、変更や削除はできません。")
                        D_RTN = False
                        '
                        '以下、必須入力チェックは実行しない
                        GoTo EXIT_FUNCTION
                    End If
                Else
                    If Val(D_STATUS_KBN) < 30 Then
                        '------------------------------------------------
                        '　子品番のチェック
                        '------------------------------------------------
                        If Not FNC_SCR_CHK_EXE_SIJI() Then
                            'Dim strMsg As String = "子品番が既に出荷指示されてます。変更しますか?"
                            Dim strMsg As String = "子品番の出荷はキャンセルしません。変更しますか?"
                            P1 = MessageBox.Show(strMsg, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                            '
                            If P1.Equals(DialogResult.No) Then
                                'Noを押下した場合、
                                '以下、必須入力チェックは実行しない
                                GoTo EXIT_FUNCTION
                            End If
                        End If
                    ElseIf Val(D_STATUS_KBN) = 30 Then

                        '------------------------------------------------
                        ' ステータス区分＝30の場合は出荷指示済
                        ' 確認を実行
                        '------------------------------------------------
                        Dim strMsg As String = "出荷指示済です。変更しますか？" & vbNewLine & "(子品番の出荷もキャンセルします。)"
                        P1 = MessageBox.Show(strMsg, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                        '
                        If P1.Equals(DialogResult.No) Then
                            'Noを押下した場合、
                            '以下、必須入力チェックは実行しない
                            GoTo EXIT_FUNCTION
                        End If
                        '
                    ElseIf Val(D_STATUS_KBN) = 40 Then
                        '------------------------------------------------
                        ' ステータス区分＝40の場合は出荷帳票出力済のため、
                        ' 確認を実行
                        '------------------------------------------------
                        Dim strMsg As String = "荷揃リストまたは出荷指示CSV作成済です。変更しますか？" & vbNewLine & "(子品番の出荷もキャンセルします。)"
                        P1 = MessageBox.Show(strMsg, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                        '
                        If P1.Equals(DialogResult.No) Then
                            'Noを押下した場合、
                            '以下、必須入力チェックは実行しない
                            GoTo EXIT_FUNCTION
                        End If
                        '
                    ElseIf Val(D_STATUS_KBN) = 60 Then
                        '------------------------------------------------
                        ' ステータス区分＝60の場合は出荷済のため、
                        ' 確認を実行
                        ' OKした場合⇒
                        '   出荷を取り消して受注引当し直す
                        '   子品番に既に出荷がある場合も取消
                        '------------------------------------------------
                        Dim strMsg As String = "出荷済です。出荷を取りやめて受注を変更しますか？" & vbNewLine & "(子品番の出荷もキャンセルします。)"
                        P1 = MessageBox.Show(strMsg, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                        '
                        If P1.Equals(DialogResult.No) Then
                            'Noを押下した場合、
                            '以下、必須入力チェックは実行しない
                            GoTo EXIT_FUNCTION
                        End If
                    ElseIf Val(D_STATUS_KBN) > 60 Then
                        '------------------------------------------------
                        ' ステータス区分が60よりも大きい場合、
                        ' 変更・削除不可
                        '------------------------------------------------
                        Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_NO, "売上計上済です、変更や削除はできません。")
                        D_RTN = False
                        '
                        '以下、必須入力チェックは実行しない
                        GoTo EXIT_FUNCTION
                    End If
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
                ' 受注日
                '------------------------------------------
                If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY.Value, Nothing)) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_DAY, LBL_JYUCYU_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                    'Else
                    '    If TXT_JYUCYU_DAY.Value < D_S001_901 Then
                    '        Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_DAY, LBL_JYUCYU_DAY, "売掛が締まってます。その取引日に追加や変更はできません")
                    '        D_RTN = False
                    '    End If
                End If
                '
                '------------------------------------------
                ' 取引区分
                '------------------------------------------
                If CMB_TORI_KBN.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_TORI_KBN, LBL_TORI_KBN, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 得意先CD
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_TOKUI_CD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                If D_TOKUI_ZATU_KBN = 1 Then
                    '------------------------------------------
                    ' 得意先名
                    '------------------------------------------
                    If TXT_TOKUI_NAME.Text.Equals("") Then
                        Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_NAME, LBL_TOKUI_NAME, CNS_COM.C_MSG_MST_INP)
                        D_RTN = False
                    End If
                    '
                    '------------------------------------------
                    ' 得意先担当者名
                    '------------------------------------------
                    'If (TXT_TKTN_NAME.Text.Equals("")) Then
                    '    Call Utl_Err.FNC_ERR_ADD(TXT_TKTN_NAME, LBL_TKTN_NAME, CNS_COM.C_MSG_MST_INP)
                    '    D_RTN = False
                    'End If
                End If
                '
                '
                '------------------------------------------
                ' 送付先CD+送付先支店CD
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_NONYU_CD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_CD, LBL_NONYU_CD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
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
                ' 担当G
                '------------------------------------------
                If CMB_EIGYO_BUCD.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_EIGYO_BUCD, LBL_EIGYO_BUCD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 営業担当者CD
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_TANCD.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_TANCD, LBL_TANCD, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' ルートNO
                '------------------------------------------
                If CMB_ROOT_NO.SelectedIndex = -1 Then
                    Call Utl_Err.FNC_ERR_ADD(CMB_ROOT_NO, LBL_ROOT_NO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 出荷倉庫
                '------------------------------------------
                If (Utl_COM.FNC_CNV_NUL(TXT_SYUKA_SOKO.Text, 0) = 0) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                End If
                '
                '------------------------------------------
                ' 出荷日
                '------------------------------------------
                If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                    Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, CNS_COM.C_MSG_MST_INP)
                    D_RTN = False
                Else
                    '------------------------------------------
                    ' 営業日かチェック
                    '------------------------------------------
                    If Not UTL_MST.FNC_CHK_M904_EIGYO(TXT_SYUKA_DAY.Value) Then
                        Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, "入力された出荷日は、営業日ではありません。")
                        D_RTN = False
                    End If
                End If
                '
                '------------------------------------------
                ' 納入日
                '------------------------------------------
                If IsNothing(Utl_COM.FNC_CNV_NUL(TXT_NOHIN_DAY.Value, Nothing)) Then
                    '
                Else
                    '--------------------------------------
                    ' 出荷日より過去日付はエラーとする
                    '--------------------------------------
                    If Not IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing)) Then
                        If TXT_NOHIN_DAY.Value < TXT_SYUKA_DAY.Value Then
                            Call Utl_Err.FNC_ERR_ADD(TXT_NOHIN_DAY, LBL_NOHIN_DAY, CNS_COM.C_MSG_ERR_TTL)
                            D_RTN = False
                        End If
                    End If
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
                        ' 在庫数チェック(在庫区分=1:管理する)
                        '--------------------------------------
                        If D_STOCK_KBN(D_IDX) = 1 Then
                            If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) > Utl_COM.FNC_CNV_NUL(D_DSP_ORDER_SU(D_IDX).Value, 0) Then
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, "在庫数が不足しています")
                                D_RTN = False
                            End If
                        End If

                        '
                        '--------------------------------------
                        ' セット品の場合、在庫チェック
                        '--------------------------------------
                        If D_SET_KBN(D_IDX) = 1 Then
                            If Not FNC_SCR_CHK_HIN_SET(D_IDX) Then
                                'Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, "セット品の入力が正しくありません")
                                D_RTN = False
                            End If
                        End If
                        '
                        '--------------------------------------
                        ' 数量チェック(雑区分=1:雑　でない場合)
                        ' 在庫数＋発注数以上の場合エラー
                        '--------------------------------------
                        If Not (D_ZATU_KBN(D_IDX) = 1) Then
                            If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) = 0 Then
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, CNS_COM.C_MSG_MST_INP)
                                D_RTN = False
                            End If
                        End If
                        '
                        '--------------------------------------
                        ' 伝票入力区分チェック(伝票入力区分=1:値引 2:根増　の場合)
                        '--------------------------------------
                        If (D_DENINP_KBN(D_IDX) = 1) OrElse (D_DENINP_KBN(D_IDX) = 2) Then
                            Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(D_IDX), LBL_HINCD, "入力できない品目です")
                            D_RTN = False
                        End If
                        '
                        '--------------------------------------
                        ' 単価チェック
                        '--------------------------------------

                        'If CMB_TORI_KBN.Value = "31" Or CMB_TORI_KBN.Value = "32" Then  '20160908
                        '    If Utl_COM.FNC_CNV_NUL(D_TXT_HINCD(D_IDX), "") <> "" And Utl_COM.FNC_CNV_NUL(D_TXT_SIZE(D_IDX), "") <> "" And Utl_COM.FNC_CNV_NUL(D_TXT_COLOR(D_IDX), "") <> "" Then
                        '        If Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) = 0 Then
                        '            Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, "数量が設定されていません。")
                        '            D_RTN = False
                        '        End If
                        '    End If
                        '    If Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) <> 0 Then
                        '        Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(D_IDX), LBL_SURYO, "非売の場合、販売単価指定はできません。")
                        '        D_RTN = False
                        '    End If
                        'Else

                        Select Case D_COST_KBN(D_IDX)
                            Case 9
                                '--------------------------------------
                                ' 原価解除区分=9⇒単価チェックなし
                                '--------------------------------------
                                Exit Select
                                '
                            Case 1
                                '--------------------------------------
                                ' 原価解除区分=1⇒売単価＜原単価はエラー
                                '--------------------------------------
                                If Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) < Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) Then
                                    Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                                    D_RTN = False
                                End If
                                '
                            Case 0
                                '--------------------------------------
                                ' 原価解除区分=0⇒売単価＜原単価、
                                ' あるいは売単価＞原単価×５はエラー
                                '--------------------------------------
                                If Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) < Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) Then
                                    Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                                    D_RTN = False
                                ElseIf Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, 0) > Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0) * 5 Then
                                    Call Utl_Err.FNC_ERR_ADD(D_TXT_JYUCHU_UNIT_PRICE(D_IDX), LBL_JYUCHU_UNIT_PRICE, CNS_COM.C_MSG_ERR_TTL)
                                    D_RTN = False
                                End If
                                '
                        End Select
                        'End If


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

    ''' <summary>
    ''' セット品出荷指示チェック
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK_EXE_SIJI() As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            D_SQL = "SPC_CU_F103_INQ3 " & _
                                   Utl_COM.FNC_UPD_USR & "," & _
                                   Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            '一つでも出荷指示Noがある場合はF
            If D_TBL.Rows.Count > 0 Then
                D_RTN = False
            Else
                D_RTN = True
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Return D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 画面チェック（セット品の場合）
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
    ''' <remarks></remarks>
    Private Function FNC_SCR_CHK_HIN_SET(ByVal P1 As Integer) As Boolean
        Dim D_RTN As Boolean = True
        Dim D_STS As Boolean = True
        Dim D_IDX As Integer = 0
        '
        Dim D_HIN_SEQ As String = ""
        Dim D_REQ_SURYO As Decimal = 0.0
        Dim D_CAL_SURYO As Decimal = 0.0
        Dim D_PRE_HIN_SEQ_ROW As Integer = 0

        Dim D_CHK_CAL_SURYO As Boolean = False
        Dim D_CHK_CAL_ORDER_SU As Boolean = False

        Dim D_CHK_IMP_SOKO As Boolean = False
        '
        Dim i As Integer = 0
        '
        Try
            '----------------------------------------------------
            ' 子品番明細がない場合はエラー
            '----------------------------------------------------
            If D_SHT_CHILD(P1).RowCount = 0 Then
                Call Utl_Err.FNC_ERR_ADD(D_TXT_SURYO(P1), LBL_SURYO, "セット品の入力が正しくありません")
                D_RTN = False
                GoTo EXIT_FUNCTION
            End If
            '
            '----------------------------------------------------
            ' １行目の場合、
            ' 計算初期設定を実施
            '----------------------------------------------------
            D_REQ_SURYO = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, 0) * _
                       Val(Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(0).Cells(C_CEL_DSP_KOSEI_SU).Value, 0))
            D_HIN_SEQ = D_SHT_CHILD(P1).Rows(0).Cells(C_CEL_DSP_HIN_SEQ).Value.ToString
            D_CAL_SURYO = 0.0
            D_PRE_HIN_SEQ_ROW = 0
            D_CHK_IMP_SOKO = False
            D_CHK_CAL_SURYO = False
            D_CHK_CAL_ORDER_SU = False
            '
            For D_IDX = 0 To D_SHT_CHILD(P1).RowCount - 1 Step 1
                With D_SHT_CHILD(P1).Rows(D_IDX)
                    '----------------------------------------------------
                    ' HIN_SEQが変わった場合、
                    ' 必要数=子品目の数量計か確認
                    '----------------------------------------------------
                    If D_IDX > 0 Then
                        If Not (D_HIN_SEQ = D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HIN_SEQ).Value.ToString) Then
                            '
                            '----------------------------------------------------
                            ' 倉庫コードチェック
                            '----------------------------------------------------
                            '   子商品の倉庫コードが未入力の場合
                            '----------------------------------------------------
                            If Not D_CHK_IMP_SOKO Then
                                Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(D_PRE_HIN_SEQ_ROW).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_SYUKA_SOKO, CNS_COM.C_MSG_MST_INP)
                            End If
                            '
                            '----------------------------------------------------
                            ' 数量チェック 
                            '----------------------------------------------------
                            If Not (D_REQ_SURYO = D_CAL_SURYO) Then
                                D_CHK_CAL_SURYO = True
                                D_STS = False
                            End If
                            '----------------------------------------------------
                            ' 受注可能数のチェック
                            '----------------------------------------------------
                            If D_CAL_SURYO > Val(Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(D_PRE_HIN_SEQ_ROW).Cells(C_CEL_DSP_ORDER_SU).Value, 0)) Then
                                D_CHK_CAL_ORDER_SU = True
                                D_STS = False
                            End If
                            '----------------------------------------------------
                            ' エラーチェックの表示
                            '----------------------------------------------------
                            '   数量エラーに関しては、全ての子商品の数量入力項目にエラー表示する
                            '----------------------------------------------------
                            For i = D_PRE_HIN_SEQ_ROW To D_IDX - 1 Step 1
                                '
                                '----------------------------------------------------
                                ' 数量チェック のエラー表示
                                '----------------------------------------------------
                                If D_CHK_CAL_SURYO Then
                                    '倉庫コードが空欄の場合はセット品数量チェックエラーを表示しない
                                    If Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0.0) = 0.0 Then
                                        'ただし、倉庫コード空欄なのが子商品の明細1行目の場合で、
                                        '数量計 = 0の場合はエラー表示を実施
                                        If i = D_PRE_HIN_SEQ_ROW AndAlso D_CAL_SURYO = 0 Then
                                            Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
                                        End If
                                    Else
                                        Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
                                    End If
                                End If
                                '
                                '----------------------------------------------------
                                ' 受注可能数チェックのエラー表示
                                '----------------------------------------------------
                                If D_CHK_CAL_ORDER_SU Then
                                    '入力された数量が0以上の場合にエラー表示
                                    If Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO).Value, 0.0) > 0.0 Then
                                        Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "在庫数が不足しています")
                                    End If
                                End If
                            Next

                            '----------------------------------------------------
                            ' 計算変数の初期化
                            '----------------------------------------------------
                            D_REQ_SURYO = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, 0) * _
                                          Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_DSP_KOSEI_SU).Value, 0))
                            D_HIN_SEQ = .Cells(C_CEL_DSP_HIN_SEQ).Value.ToString
                            D_CAL_SURYO = 0.0
                            D_PRE_HIN_SEQ_ROW = D_IDX
                            D_CHK_IMP_SOKO = False
                            D_CHK_CAL_SURYO = False
                            D_CHK_CAL_ORDER_SU = False
                        End If
                        '
                    End If
                    '
                    '----------------------------------------------------
                    '倉庫コード未入力・未設定かチェックする
                    '----------------------------------------------------
                    If Not D_CHK_IMP_SOKO Then
                        '入力あるいは設定がある場合はチェックをTに
                        If Not Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0.0)) = 0.0 Then
                            D_CHK_IMP_SOKO = True
                        End If
                    End If
                    '
                    '----------------------------------------------------
                    '現在の数量を計算
                    '----------------------------------------------------
                    D_CAL_SURYO = D_CAL_SURYO + Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SURYO).Value, 0))
                    '
                    '----------------------------------------------------
                    ' 子品目出荷日の入力がある場合
                    ' 子品目出荷日>ヘッダ出荷日はエラー
                    '----------------------------------------------------
                    If Not (IsNothing(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SYUKA_DAY).Value, Nothing))) Then
                        '
                        '入力がある場合チェックを実施
                        If Not (IsNothing(Utl_COM.FNC_CNV_NUL(TXT_SYUKA_DAY.Value, Nothing))) Then

                            If .Cells(C_CEL_TXT_SYUKA_DAY).Value > TXT_SYUKA_DAY.Value Then
                                Call Utl_Err.FNC_ERR_ADD(.Cells(C_CEL_TXT_SYUKA_DAY), _
                                                         LBL_SYUKA_DAY, _
                                                         "セット品の出荷日は、全体の出荷日の当日以降には設定できません")
                                D_RTN = False

                            End If
                        End If
                        If Not (IsNothing(Utl_COM.FNC_CNV_NUL(TXT_JYUCYU_DAY.Value, Nothing))) Then
                            If .Cells(C_CEL_TXT_SYUKA_DAY).Value < TXT_JYUCYU_DAY.Value Then
                                Call Utl_Err.FNC_ERR_ADD(.Cells(C_CEL_TXT_SYUKA_DAY), _
                                                        LBL_SYUKA_DAY, _
                                                        "セット品の出荷日は、受注日より前には設定できません")
                                D_RTN = False
                                '
                            End If
                        End If
                        '
                        If Not UTL_MST.FNC_CHK_M904_EIGYO(.Cells(C_CEL_TXT_SYUKA_DAY).Value) Then
                            Call Utl_Err.FNC_ERR_ADD(.Cells(C_CEL_TXT_SYUKA_DAY), _
                                                     LBL_SYUKA_DAY, _
                                                     "入力された出荷日は、営業日ではありません。")
                            D_RTN = False
                        End If
                    End If
                    '
                End With
            Next
            '
            '----------------------------------------------------
            ' 明細最終行の場合
            '----------------------------------------------------
            '----------------------------------------------------
            ' 倉庫コードチェック
            '----------------------------------------------------
            '   子商品の倉庫コードが未入力の場合
            '----------------------------------------------------
            If Not D_CHK_IMP_SOKO Then
                Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(D_PRE_HIN_SEQ_ROW).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_SYUKA_SOKO, CNS_COM.C_MSG_MST_INP)
            End If
            ''----------------------------------------------------
            '' 数量エラーチェック
            ''----------------------------------------------------
            ''   数量エラーに関しては、全ての子商品の数量入力項目にエラー表示する
            ''----------------------------------------------------
            'If Not (D_REQ_SURYO = D_CAL_SURYO) Then
            '    For i = D_PRE_HIN_SEQ_ROW To D_SHT_CHILD(P1).RowCount - 1 Step 1
            '        '
            '        '倉庫コードが空欄の場合はセット品数量チェックエラーを表示しない
            '        If Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0.0) = 0.0 Then
            '            'ただし、倉庫コード空欄なのが子商品の明細1行目の場合で、
            '            '数量計=0の場合はエラー表示を実施
            '            If i = D_PRE_HIN_SEQ_ROW AndAlso D_CAL_SURYO = 0 Then
            '                Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
            '            End If
            '        Else
            '            Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
            '        End If
            '    Next
            '    '
            '    D_STS = False
            'End If
            '----------------------------------------------------
            ' 数量チェック 
            '----------------------------------------------------
            If Not (D_REQ_SURYO = D_CAL_SURYO) Then
                D_CHK_CAL_SURYO = True
                D_STS = False
            End If
            '----------------------------------------------------
            ' 受注可能数のチェック
            '----------------------------------------------------
            If D_CAL_SURYO > Val(Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(D_PRE_HIN_SEQ_ROW).Cells(C_CEL_DSP_ORDER_SU).Value, 0)) Then
                D_CHK_CAL_ORDER_SU = True
                D_STS = False
            End If
            '----------------------------------------------------
            ' エラーチェックの表示
            '----------------------------------------------------
            '   数量エラーに関しては、全ての子商品の数量入力項目にエラー表示する
            '----------------------------------------------------
            For i = D_PRE_HIN_SEQ_ROW To D_IDX - 1 Step 1
                '
                '----------------------------------------------------
                ' 数量チェック のエラー表示
                '----------------------------------------------------
                If D_CHK_CAL_SURYO Then
                    '倉庫コードが空欄の場合はセット品数量チェックエラーを表示しない
                    If Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0.0) = 0.0 Then
                        'ただし、倉庫コード空欄なのが子商品の明細1行目の場合で、
                        '数量計 = 0の場合はエラー表示を実施
                        If i = D_PRE_HIN_SEQ_ROW AndAlso D_CAL_SURYO = 0 Then
                            Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
                        End If
                    Else
                        Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "セット品の入力が正しくありません")
                    End If
                End If
                '
                '----------------------------------------------------
                ' 受注可能数チェックのエラー表示
                '----------------------------------------------------
                If D_CHK_CAL_ORDER_SU Then
                    '入力された数量が0以上の場合にエラー表示
                    If Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO).Value, 0.0) > 0.0 Then
                        Call Utl_Err.FNC_ERR_ADD(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_TXT_SURYO), LBL_SURYO, "在庫数が不足しています")
                    End If
                End If
            Next
            '
            If Not D_STS Then
                D_RTN = False
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Return D_RTN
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
        Dim D_DTL_JYUCHU_UNIT_PRICE As String = ""
        Dim D_DTL_ORIGINAL_UNIT_PRICE As String = ""
        Dim D_DTL_TAX_RATE As String = ""
        Dim D_DTL_BIKO1 As String = ""
        Dim D_DTL_BIKO2 As String = ""
        Dim D_DTL_ORDER_NO As String = ""
        Dim D_DTL_ORDER_HIKI_TURN As String = ""
        '
        'セット品明細用
        Dim i As Integer = 0
        Dim D_HIN_SEQ As String = ""
        Dim D_CLD_HINCD As String = ""
        Dim D_CLD_SIZE As String = ""
        Dim D_CLD_COLOR As String = ""
        '
        Dim D_DTL_CLD_SET_GYO_NO As String = ""
        Dim D_DTL_CLD_GYO_NO As String = ""
        Dim D_DTL_CLD_HINCD As String = ""
        Dim D_DTL_CLD_SIZE As String = ""
        Dim D_DTL_CLD_COLOR As String = ""
        Dim D_DTL_CLD_SYUKA_SOKO As String = ""
        Dim D_DTL_CLD_SURYO As String = ""
        Dim D_DTL_CLD_SYUKA_DAY As String = ""

        Dim D_PRE_JYUCYU_NO As String = ""

        '
        Try
            Me.FNC_KEY.Focus()
            '------------------------------------------------------------------
            ' エラーチェック
            '------------------------------------------------------------------
            If Not FNC_SCR_CHK(D_MSG_RTN) Then
                STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
                Call Utl_Err.FNC_SHW_ERR(Me)
                GoTo EXIT_FUNCTION
            End If
            '----------------------------------------------
            ' チェック時にも確認ダイアログを設置
            '----------------------------------------------
            '  チェック時のダイアログでNoが押された場合は、
            '  実行を中止する
            '----------------------------------------------
            If D_MSG_RTN.Equals(DialogResult.No) Then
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
                    D_SQL = "SPC_CU_F101_ACT3 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            "'" & D_MOD & "'," & _
                            "'" & D_PRG_ID & "',"
                    '
                    '-----------------------------------------------------------------------------------
                    '- ヘッダー：CU_F001
                    '-----------------------------------------------------------------------------------
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_TORI_KBN) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_CHUMON_NO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_DAY) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TKTN_NAME) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_CD_2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_NAME) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ZIPCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ADRS1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_ADRS2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_TEL) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_FAX) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_EIGYO_BUCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_TANCD) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(CMB_ROOT_NO) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NOHIN_DAY) & ","
                    '
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_COMPANY_COM) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO1) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_BIKO2) & ","
                    D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(TXT_NONYU_SHITEI_JIKO) & ","  '2016/08/22 指定事項追加
                    '
                    '-----------------------------------------------------------------------------------
                    '- 明細：CU_F002 
                    '----------------------------------------------------------------------------------
                    For D_IDX = 0 To D_TXT_HINCD.Count - 1 Step 1
                        '
                        If Not (D_TXT_HINCD(D_IDX).Text.Equals("")) Then
                            D_DTL_GYONO = D_DTL_GYONO + D_CNT_DTL.ToString & "|"
                            '
                            D_DTL_HINCD = D_DTL_HINCD + D_TXT_HINCD(D_IDX).Text & "|"
                            D_DTL_SIZE = D_DTL_SIZE + D_TXT_SIZE(D_IDX).Text & "|"
                            D_DTL_COLOR = D_DTL_COLOR + D_TXT_COLOR(D_IDX).Text & "|"
                            D_DTL_NAME = D_DTL_NAME + D_TXT_NAME(D_IDX).Text & "|"
                            D_DTL_SIZE_NAME = D_DTL_SIZE_NAME + D_TXT_SIZE_NAME(D_IDX).Text & "|"
                            D_DTL_COLOR_NAME = D_DTL_COLOR_NAME + D_TXT_COLOR_NAME(D_IDX).Text & "|"
                            D_DTL_SURYO = D_DTL_SURYO + Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, "").ToString & "|"
                            D_DTL_JYUCHU_UNIT_PRICE = D_DTL_JYUCHU_UNIT_PRICE + _
                                                      Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value, "").ToString & "|"
                            D_DTL_ORIGINAL_UNIT_PRICE = D_DTL_ORIGINAL_UNIT_PRICE + _
                                                        Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, "").ToString & "|"
                            D_DTL_TAX_RATE = D_DTL_TAX_RATE + _
                                             Utl_COM.FNC_CNV_NUL(D_DSP_TAX_RATE(D_IDX).Value, "").ToString & "|"
                            D_DTL_BIKO1 = D_DTL_BIKO1 + D_TXT_BIKO1(D_IDX).Text & "|"
                            D_DTL_BIKO2 = D_DTL_BIKO2 + D_TXT_BIKO2(D_IDX).Text & "|"
                            D_DTL_ORDER_NO = D_DTL_ORDER_NO + D_TXT_ORDER_NO(D_IDX).Text & "|"
                            D_DTL_ORDER_HIKI_TURN = D_DTL_ORDER_HIKI_TURN + D_ORDER_HIKI_TURN(D_IDX).ToString & "|"
                            '
                            '-----------------------------------------------------------------------------------
                            '- セット品明細：CU_F103
                            '----------------------------------------------------------------------------------
                            If D_SET_KBN(D_IDX) = 1 Then
                                D_HIN_SEQ = D_SHT_CHILD(D_IDX).Rows(0).Cells(C_CEL_DSP_HIN_SEQ).Value.ToString
                                D_CLD_HINCD = D_SHT_CHILD(D_IDX).Rows(0).Cells(C_CEL_DSP_CHILD_HINCD).Value.ToString
                                D_CLD_SIZE = D_SHT_CHILD(D_IDX).Rows(0).Cells(C_CEL_DSP_CHILD_SIZE).Value.ToString
                                D_CLD_COLOR = D_SHT_CHILD(D_IDX).Rows(0).Cells(C_CEL_DSP_CHILD_COLOR).Value.ToString
                                '
                                For i = 0 To D_SHT_CHILD(D_IDX).RowCount - 1 Step 1
                                    With D_SHT_CHILD(D_IDX).Rows(i)
                                        '------------------------------------------------
                                        ' 子品目が変わった場合の対応
                                        '------------------------------------------------
                                        If Not (D_HIN_SEQ = .Cells(C_CEL_DSP_HIN_SEQ).Value.ToString) Then
                                            D_HIN_SEQ = .Cells(C_CEL_DSP_HIN_SEQ).Value.ToString
                                            D_CLD_HINCD = .Cells(C_CEL_DSP_CHILD_HINCD).Value.ToString
                                            D_CLD_SIZE = .Cells(C_CEL_DSP_CHILD_SIZE).Value.ToString
                                            D_CLD_COLOR = .Cells(C_CEL_DSP_CHILD_COLOR).Value.ToString
                                        End If
                                        '                                       
                                        '------------------------------------------------
                                        ' 数量が０でない場合、
                                        ' かつ倉庫にデータが存在する場合登録文字列に追加
                                        '------------------------------------------------
                                        If Not (Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0)) = 0.0) AndAlso _
                                           Not (Val(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SURYO).Value, 0)) = 0.0) Then
                                            D_DTL_CLD_GYO_NO = D_DTL_CLD_GYO_NO & D_CNT_DTL.ToString & "|"                '受注行明細行NO
                                            D_DTL_CLD_SET_GYO_NO = D_DTL_CLD_GYO_NO & i.ToString & "|"             'セット品行NO
                                            '
                                            D_DTL_CLD_HINCD = D_DTL_CLD_HINCD & D_CLD_HINCD & "|"
                                            D_DTL_CLD_SIZE = D_DTL_CLD_SIZE & D_CLD_SIZE & "|"
                                            D_DTL_CLD_COLOR = D_DTL_CLD_COLOR & D_CLD_COLOR & "|"
                                            '
                                            D_DTL_CLD_SYUKA_SOKO = D_DTL_CLD_SYUKA_SOKO & Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SYUKA_SOKO).Value, "") & "|"
                                            D_DTL_CLD_SURYO = D_DTL_CLD_SURYO & Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SURYO).Value, 0) & "|"
                                            D_DTL_CLD_SYUKA_DAY = D_DTL_CLD_SYUKA_DAY & _
                                                                  Format(Utl_COM.FNC_CNV_NUL(.Cells(C_CEL_TXT_SYUKA_DAY).Value, Nothing), "yyyy/MM/dd") & "|"
                                            '
                                        End If
                                    End With
                                Next
                            End If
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
                            Utl_RDB.FNC_SQL_VAL(D_DTL_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SIZE_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_COLOR_NAME) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_SURYO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_JYUCHU_UNIT_PRICE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_ORIGINAL_UNIT_PRICE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_TAX_RATE) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_BIKO1) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_BIKO2) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_ORDER_NO) & "," & _
                            Utl_RDB.FNC_SQL_VAL(D_DTL_ORDER_HIKI_TURN)
                    '
                    D_SQL = D_SQL & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_GYO_NO) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_SET_GYO_NO) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_HINCD) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_SIZE) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_COLOR) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_SYUKA_SOKO) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_SURYO) & "," & _
                             Utl_RDB.FNC_SQL_VAL(D_DTL_CLD_SYUKA_DAY)
                    '
                    '-----------------------------------------------------------------------------------
                    '
                Case "D"
                    '-----------------------------------------------------------------------------------
                    '削除
                    '-----------------------------------------------------------------------------------
                    D_SQL = "SPC_CU_F101_ACT2 " & _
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
                            Case "1", "1001" '商品コード
                                Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_HINCD, .Item("message"))
                                TXT_JYUCYU_NO.Focus()
                                '
                            Case "2"
                                '受注日
                                Call Utl_Err.FNC_ERR_ADD(TXT_JYUCYU_NO, LBL_JYUCYU_DAY, .Item("message"))
                                TXT_JYUCYU_DAY.Focus()
                                '
                            Case "3"
                                '取引区分
                                Call Utl_Err.FNC_ERR_ADD(CMB_TORI_KBN, LBL_TORI_KBN, .Item("message"))
                                CMB_TORI_KBN.Focus()
                                '
                                'Case "4"
                                '    '得意先CD
                                '    Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_CD, LBL_TOKUI_CD, .Item("message"))
                                '    TXT_TOKUI_CD.Focus()

                            Case "5"
                                '得意先名
                                Call Utl_Err.FNC_ERR_ADD(TXT_TOKUI_NAME, LBL_TOKUI_NAME, .Item("message"))
                                TXT_TOKUI_NAME.Focus()

                            Case "6"
                                '送付先CD+送付先支店CD
                                Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_CD, LBL_NONYU_CD, .Item("message"))
                                TXT_NONYU_CD.Focus()

                            Case "7"
                                '納入先名
                                Call Utl_Err.FNC_ERR_ADD(TXT_NONYU_NAME, LBL_NONYU_NAME, .Item("message"))
                                TXT_NONYU_NAME.Focus()
                                '
                            Case "8"
                                '担当G
                                Call Utl_Err.FNC_ERR_ADD(CMB_EIGYO_BUCD, LBL_EIGYO_BUCD, .Item("message"))
                                CMB_EIGYO_BUCD.Focus()
                                '
                            Case "9"
                                '営業担当者CD
                                Call Utl_Err.FNC_ERR_ADD(TXT_TANCD, LBL_TANCD, .Item("message"))
                                TXT_TANCD.Focus()
                                '
                            Case "10"
                                'ルートNO
                                Call Utl_Err.FNC_ERR_ADD(CMB_ROOT_NO, LBL_ROOT_NO, .Item("message"))
                                CMB_ROOT_NO.Focus()
                                '
                            Case "11"
                                '出荷倉庫
                                Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_SOKO, LBL_SYUKA_SOKO, .Item("message"))
                                TXT_SYUKA_SOKO.Focus()
                                '
                            Case "12"
                                '出荷日
                                Call Utl_Err.FNC_ERR_ADD(TXT_SYUKA_DAY, LBL_SYUKA_DAY, .Item("message"))
                                TXT_SYUKA_DAY.Focus()
                                '
                            Case "13"
                                '納入日
                                Call Utl_Err.FNC_ERR_ADD(TXT_NOHIN_DAY, LBL_NOHIN_DAY, .Item("message"))
                                TXT_NOHIN_DAY.Focus()
                                '
                            Case "201"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(D_TXT_HINCD(.Item("row")), LBL_HINCD, .Item("message"))
                                D_TXT_HINCD(.Item("row")).Focus()

                            Case "301"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_1.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))
                            Case "302"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_2.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))
                            Case "303"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_3.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))
                            Case "304"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_4.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))
                            Case "305"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_5.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))
                            Case "306"
                                '明細
                                Call Utl_Err.FNC_ERR_ADD(SHT_CHILD_6.Rows(.Item("row")).Cells(C_CEL_TXT_SYUKA_SOKO), LBL_HINCD, .Item("message"))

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
            If D_MOD.Equals("A") Then
                Call FNC_SCR_INT()
                Call SUB_KEY_CLR()
                '
            ElseIf D_MOD.Equals("U") Then
                '----------------------
                '画面クリアしない場合
                '----------------------
                'Call SUB_KEY_CLR()
                'Call FNC_KEY_REF()
                ''
                '----------------------
                '画面クリアする
                '----------------------
                Call FNC_SCR_INT()
                Call SUB_KEY_CLR()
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

            '--------------------------
            ' データ更新フラグをTに
            '--------------------------
            P_DAT_UPD_FLG = True

            '
            'TXT_JYUCYU_NO.Focus() : TXT_JYUCYU_NO.SelectAll()
            If D_MOD.Equals("A") Then
                TXT_JYUCYU_DAY.Focus() : TXT_JYUCYU_DAY.SelectAll()
            Else
                TXT_JYUCYU_NO.Focus() : TXT_JYUCYU_NO.SelectAll()
            End If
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
                    If Not D_MOD = "A" Then
                        Call FNC_DSP_FND()
                        GoTo EXIT_SUB
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                    End If
                    '
                Case TXT_TOKUI_CD.Name, TXT_TOKUI_CD_2.Name
                    'M002
                    D_SQL = "EXECUTE SPC_CC_M002_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M002_F01(D_RCV_LST_IDX.TXT_TOKUI_CD, D_SQL, False, Me.Name)
                Case TXT_NONYU_CD.Name, TXT_NONYU_CD_2.Name
                    'M004
                    D_SQL = "EXECUTE SPC_CC_M004_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M004_F01(D_RCV_LST_IDX.TXT_NONYU_CD, D_SQL, False, Me.Name)
                Case TXT_TANCD.Name
                    'SYS_M202
                    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_TANCD, D_SQL, False, Me.Name)
                    '
                Case TXT_SYUKA_SOKO.Name
                    'CC_M010
                    D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.TXT_SYUKA_SOKO, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_1.Name, TXT_SIZE_1.Name, TXT_COLOR_1.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_1, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_2.Name, TXT_SIZE_2.Name, TXT_COLOR_2.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_2, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_3.Name, TXT_SIZE_3.Name, TXT_COLOR_3.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_3, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_4.Name, TXT_SIZE_4.Name, TXT_COLOR_4.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_4, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_5.Name, TXT_SIZE_5.Name, TXT_COLOR_5.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_5, D_SQL, False, Me.Name)
                    '
                Case TXT_HINCD_6.Name, TXT_SIZE_6.Name, TXT_COLOR_6.Name
                    D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                    D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_6, D_SQL, False, Me.Name)
                    '
                Case Else
                    'SHT
                    If TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcNumberEditingControl OrElse _
                       TypeOf (ActiveControl) Is GrapeCity.Win.MultiRow.InputMan.GcTextBoxEditingControl Then
                        'Select Case SHT_明細.CurrentCellPosition.CellName
                        '    Case C_CEL_HINCD, C_CEL_SIZE, C_CEL_COLOR
                        '        STT_MSG.Panels(1).Text = ""
                        '        D_SQL = "EXECUTE SPC_CC_M101_FND1 " & Utl_COM.FNC_UPD_USR & ","
                        '        D_FRM = New frm_CC_M101_F01(D_RCV_LST_IDX.TXT_HINCD_CHILD, D_SQL, False, Me.Name)
                        '        CType(D_FRM, frm_CC_M101_F01).SET_KBN = "0"
                        '    Case Else
                        '        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        '        GoTo EXIT_SUB
                        'End Select
                        Select Case TAB_DTL.SelectedTab.Name
                            Case TAB_CHILD_1.Name
                                Select Case SHT_CHILD_1.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_1, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case TAB_CHILD_2.Name
                                Select Case SHT_CHILD_2.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_2, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case TAB_CHILD_3.Name
                                Select Case SHT_CHILD_3.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_3, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case TAB_CHILD_4.Name
                                Select Case SHT_CHILD_4.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_4, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case TAB_CHILD_5.Name
                                Select Case SHT_CHILD_5.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_5, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case TAB_CHILD_6.Name
                                Select Case SHT_CHILD_6.CurrentCellPosition.CellName
                                    'CC_M010
                                    Case C_CEL_TXT_SYUKA_SOKO
                                        D_SQL = "EXECUTE SPC_CC_M010_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
                                        D_FRM = New frm_CC_M010_F01(D_RCV_LST_IDX.SHT_CHILD_6, D_SQL, False, Me.Name)
                                    Case Else
                                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                        GoTo EXIT_SUB
                                End Select
                                '
                            Case Else
                                STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                                GoTo EXIT_SUB
                                '
                        End Select
                    Else
                        STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
                        GoTo EXIT_SUB
                        '
                    End If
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
        Dim D_FRM As frm_CC_JU003_F01 = Nothing
        '
        Try
            D_FRM = New frm_CC_JU003_F01(D_RCV_LST_IDX.TXT_JYUCYU_NO, "", False, Me.Name)
            '
            If TypeOf D_FRM Is Common.IntCmnFrm Then
                With CType(D_FRM, Common.IntCmnFrm)
                    .PRG_ID = "frm_CC_JU003_F01"
                    .PRG_TITLE = "入庫待ち照会"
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
                    '
                Case D_RCV_LST_IDX.TXT_TOKUI_CD
                    TXT_TOKUI_CD.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先CD"), "")
                    TXT_TOKUI_CD_2.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("得意先支店CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_TOKUI_CD()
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
                Case D_RCV_LST_IDX.TXT_TANCD
                    TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), "")
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_TANCD()
                    '
                Case D_RCV_LST_IDX.TXT_SYUKA_SOKO
                    TXT_SYUKA_SOKO.Text = Common.Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                    '
                    Call SUB_KEY_CLR()
                    Call SUB_REF_SYUKA_SOKO()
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
                Case D_RCV_LST_IDX.SHT_CHILD_1 : Call FNC_RCV_LST_SHT(0, P2)
                Case D_RCV_LST_IDX.SHT_CHILD_2 : Call FNC_RCV_LST_SHT(1, P2)
                Case D_RCV_LST_IDX.SHT_CHILD_3 : Call FNC_RCV_LST_SHT(2, P2)
                Case D_RCV_LST_IDX.SHT_CHILD_4 : Call FNC_RCV_LST_SHT(3, P2)
                Case D_RCV_LST_IDX.SHT_CHILD_5 : Call FNC_RCV_LST_SHT(4, P2)
                Case D_RCV_LST_IDX.SHT_CHILD_6 : Call FNC_RCV_LST_SHT(5, P2)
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


    Private Sub FNC_RCV_LST_SHT(ByVal P1 As Integer, ByVal P2 As DataRow)
        With D_SHT_CHILD(P1)
            '
            .EndEdit()
            '
            Try
                .SuspendLayout()
                '
                With .Rows(.CurrentCellPosition.RowIndex)
                    .Cells(C_CEL_TXT_SYUKA_SOKO).Value = Utl_COM.FNC_CNV_NUL(P2.Item("倉庫CD"), Nothing)
                End With
                '
                Select Case .CurrentCellPosition.CellName
                    Case C_CEL_TXT_SYUKA_SOKO
                        .EditingControl.Text = .Rows(.CurrentCell.RowIndex).Item(C_CEL_TXT_SYUKA_SOKO).Value
                End Select
                '
                Call SUB_SHT_KEY_CLR()
                Call SUB_CLD_REF_SOKO(P1, .CurrentCellPosition.RowIndex)
                '
            Catch ex As Exception
                Throw ex
            Finally
                .ResumeLayout()
            End Try
        End With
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
                    '--------------------------------------------------------------
                    '受注番号で照会した取引区分がKBN2=1の時以外が対象。
                    '--------------------------------------------------------------
                    If Not (Utl_COM.FNC_CNV_NUL(.Item("TORI_KBN2"), "") = "1") Then

                        TXT_JYUCYU_DAY.Value = Utl_COM.FNC_CNV_NUL(.Item("JYUCYU_DAY"), Nothing)
                        CMB_TORI_KBN._SetData(Utl_COM.FNC_CNV_NUL(.Item("TORI_KBN"), ""))
                        TXT_CHUMON_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("CHUMON_NO"), "")
                        '
                        TXT_TOKUI_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD"), "")
                        TXT_TOKUI_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_CD_2"), "")
                        TXT_TOKUI_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_NAME"), "")
                        TXT_TKTN_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TKTN_NAME"), "")
                        D_TOKUI_ZATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("TOKUI_ZATU_KBN"), 0))
                        D_TOKUI_TAX_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("TOKUI_TAX_KBN"), 0))
                        D_TAX_HASUKBN = Val(Utl_COM.FNC_CNV_NUL(.Item("SEIKYU_TAX_HASUKBN"), 0))
                        '
                        TXT_NONYU_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD"), "")
                        TXT_NONYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_CD_2"), "")
                        TXT_NONYU_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_NAME"), "")
                        TXT_NONYU_ZIPCD.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ZIPCD"), "")
                        TXT_NONYU_ADRS1.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS1"), "")
                        TXT_NONYU_ADRS2.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_ADRS2"), "")
                        TXT_NONYU_TEL.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_TEL"), "")
                        TXT_NONYU_FAX.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_FAX"), "")
                        TXT_NONYU_SHITEI_JIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("NONYU_SHITEI_JIKO"), "") '2016/08/22追加
                        D_NONYU_ZATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("NONYU_ZATU_KBN"), 0))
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
                        '備考
                        TXT_BIKO1.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO1"), "")
                        TXT_BIKO2.Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO2"), "")
                        TXT_COMPANY_COM.Text = Utl_COM.FNC_CNV_NUL(.Item("COMPANY_COM"), "")
                        '
                        D_STATUS_KBN = Utl_COM.FNC_CNV_NUL(.Item("STATUS_KBN"), "")
                        TXT_SALE_NO.Text = Utl_COM.FNC_CNV_NUL(.Item("SALES_NO"), "")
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

                        D_RTN = True

                    Else
                        '--------------------------------------------------------------
                        '受注番号で照会した取引区分がKBN2=1の時は、
                        'その受注番号は取引区分が違うため表示不可
                        '--------------------------------------------------------------
                        If Not D_MOD.Equals("A") Then
                            MessageBox.Show("受注NO:" & Me.TXT_JYUCYU_NO.Text & "は取引区分が違います　", _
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
                        'Call FNC_SET_MOD(Me.D_MOD)
                        '
                        'KEYを呼び出し
                        TXT_JYUCYU_NO.Text = Utl_COM.FNC_CNV_NUL(D_KEY(D_RCV_LST_IDX.TXT_JYUCYU_NO), "").ToString
                        '-----------------------------------------------------------------------------------------
                    End If
                End With
            Else
                If Not D_MOD.Equals("A") Then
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
                'Call FNC_SET_MOD(Me.D_MOD)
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
                        D_TXT_HINCD(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("HINCD"), "")
                        D_TXT_SIZE(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE"), "")
                        D_TXT_COLOR(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR"), "")
                        '
                        D_TXT_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        D_TXT_SIZE_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                        D_TXT_COLOR_NAME(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                        '
                        D_TXT_SURYO(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("SURYO"), 0))
                        D_TXT_JYUCHU_UNIT_PRICE(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("JYUCHU_UNIT_PRICE"), 0))
                        D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORIGINAL_UNIT_PRICE"), 0))
                        '
                        D_DSP_STOCK(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK"), 0))

                        D_DSP_ORDER_SU(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORDER_SU"), 0))
                        D_DSP_TEHAI_SU(D_IDX).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("TEHAI_SU"), 0))
                        '
                        '区分
                        D_ZATU_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                        D_STOCK_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0))
                        D_COST_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("COST_KBN"), 0))
                        D_DENINP_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("DENINP_KBN"), 0))
                        D_SET_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), 0))
                        D_SYUKA_SIJI_KBN(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("SYUKA_SIJI_KBN"), 0))
                        '
                        'TAX表示
                        D_DSP_TAX_RATE(D_IDX).Value = Nothing
                        '
                        'TAX計算データ
                        D_TAX_RATE1(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE1"), 0))
                        D_TAX_RATE2(D_IDX) = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2"), 0))
                        D_TAX_RATE2_DAY(D_IDX) = Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2_DAY"), Nothing)
                        '
                        D_TXT_BIKO1(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO1"), "")
                        D_TXT_BIKO2(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("BIKO2"), "")
                        D_TXT_ORDER_NO(D_IDX).Text = Utl_COM.FNC_CNV_NUL(.Item("ORDER_NO"), "")
                        '
                        '注文引当順
                        D_ORDER_HIKI_TURN(D_IDX) = Utl_COM.FNC_CNV_NUL(.Item("ORDER_HIKI_TURN"), 0)
                        '------------------------------------
                        ' セット区分タブ表示制御
                        '------------------------------------
                        Call SUB_SET_VIS(D_IDX)
                        If D_SET_KBN(D_IDX) = 1 Then
                            Call SUB_REF_KEY_HIN_SET(D_IDX)
                        End If
                        '------------------------------------
                        ' 雑区分チェック
                        '------------------------------------
                        Call SUB_CTL_ENE_DTL(D_IDX)
                        '------------------------------------
                        ' TAX計算
                        '------------------------------------
                        Call SUB_CAL_TAX(D_IDX)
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
                    ' セット区分タブ表示制御
                    '------------------------------------
                    Call SUB_SET_VIS(D_IDX)
                    Call FNC_MRS_INT(D_IDX)
                    '------------------------------------
                    ' 雑区分チェック
                    '------------------------------------
                    Call SUB_CTL_ENE_DTL(D_IDX)
                    '------------------------------------
                    ' TAX計算
                    '------------------------------------
                    Call SUB_CAL_TAX(D_IDX)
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
        Dim D_STS As Boolean = True
        Try

            Call SUB_RMV_EVT()
            '
            If FNC_KEY_CHK(D_RCV_LST_IDX.TXT_JYUCYU_NO, TXT_JYUCYU_NO.Text) Then
                '
                '▼売上対応追加
                '------------------------------------
                ' 全体初期化
                '------------------------------------
                Call SUB_CTL_ENE_SALE(True)
                '▲売上対応追加
                '
                D_SQL = "SPC_CU_F101_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                D_STS = FNC_SET_DAT(D_TBL, 0)
                '
                '------------------------------------
                ' 使用可否制御
                '------------------------------------
                Call SUB_CTL_ENE_TOKUI()
                Call SUB_CTL_ENE_NONYU()
                '
                If D_STS Then
                    D_SQL = "SPC_CU_F102_INQ2 " & _
                                       Utl_COM.FNC_UPD_USR & "," & _
                                       Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO)
                    D_TBL_DTL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    Call FNC_SET_DAT_DTL(D_TBL_DTL)
                Else
                    '明細クリア
                    Call SUB_INI_DTL()
                End If
                '------------------------------------
                ' TAX計算
                '------------------------------------
                Call SUB_CAL_TAX_ALL()
                '------------------------------------
                ' 金額計算
                '------------------------------------
                Call SUB_CAL_TOTAL()

                '▼売上対応追加
                '------------------------------------
                ' 売上NOに入力があった場合
                '------------------------------------
                If Not (Utl_COM.FNC_CNV_NUL(Me.TXT_SALE_NO.Text, "").Equals("")) Then
                    Call SUB_CTL_ENE_SALE(False)
                End If
                '▲売上対応追加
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
    ''' 得意先項目制御
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_TOKUI()
        If D_TOKUI_ZATU_KBN = 1 Then
            Call SUB_CTL_ENE_TOKUI(True)
        Else
            Call SUB_CTL_ENE_TOKUI(False)
        End If
    End Sub

    ''' <summary>
    ''' 得意先項目制御
    ''' </summary>
    ''' <param name="P1">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_TOKUI(ByVal P1 As Boolean)
        Call SUB_CTL_ENE(TXT_TOKUI_NAME, P1)
        Call SUB_CTL_ENE(TXT_TKTN_NAME, P1)
    End Sub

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

    ''' <summary>
    ''' 明細制御
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_DTL(ByVal P1 As Integer)
        '
        '--------------------------------------------------
        ' 雑区分の場合入力可
        '--------------------------------------------------
        If D_ZATU_KBN(P1) = 1 Then
            Call SUB_CTL_ENE_DTL_ZAT(P1, True)
        Else
            Call SUB_CTL_ENE_DTL_ZAT(P1, False)
        End If
        '--------------------------------------------------
        ' 在庫管理対象外品(在庫管理区分=1)は入力不可
        '--------------------------------------------------
        If D_STOCK_KBN(P1) = 1 Then
            Call SUB_CTL_ENE_DTL_TAN(P1, False)
        Else
            Call SUB_CTL_ENE_DTL_TAN(P1, True)
        End If
        '--------------------------------------------------
        ' ステータス区分<30　且つ　出荷指示済区分=1は入力不可
        '--------------------------------------------------
        If Val(Me.D_STATUS_KBN) < 30 AndAlso Me.D_SYUKA_SIJI_KBN(P1) = 1 Then
            Call SUB_CTL_ENE_DTL_SYUKA_SIJI_KBN(P1, False)
        Else
            Call SUB_CTL_ENE_DTL_SYUKA_SIJI_KBN(P1, True)
        End If
        '
    End Sub
    ''' <summary>
    ''' 明細制御(雑区分)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_DTL_ZAT(ByVal P1 As Integer, ByVal P2 As Boolean)
        Call SUB_CTL_ENE(D_TXT_NAME(P1), P2)
        Call SUB_CTL_ENE(D_TXT_SIZE_NAME(P1), P2)
        Call SUB_CTL_ENE(D_TXT_COLOR_NAME(P1), P2)
    End Sub
    ''' <summary>
    ''' 明細制御(現単価)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_DTL_TAN(ByVal P1 As Integer, ByVal P2 As Boolean)
        Call SUB_CTL_ENE(D_TXT_ORIGINAL_UNIT_PRICE(P1), P2)
    End Sub
    ''' <summary>
    ''' 明細制御(SYUKA_SIJI_KBN)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_DTL_SYUKA_SIJI_KBN(ByVal P1 As Integer, ByVal P2 As Boolean)
        Call SUB_CTL_ENE(D_TXT_HINCD(P1), P2)
        Call SUB_CTL_ENE(D_TXT_SIZE(P1), P2)
        Call SUB_CTL_ENE(D_TXT_COLOR(P1), P2)
        Call SUB_CTL_ENE(D_TXT_SURYO(P1), P2)
    End Sub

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

    ''' <summary>
    ''' セット品タブ表示
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Sub SUB_SET_VIS(ByVal P1 As Integer)
        Dim D_VIS As Boolean = False
        If D_SET_KBN(P1) = 1.0 Then D_VIS = True
        Me.D_TAB_CTL(P1).Visible = D_VIS
    End Sub

    ''' <summary>
    ''' 明細制御（売上存在時）
    ''' </summary>
    ''' <param name="P1">使用可否</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_SALE(ByVal P1 As Boolean)
        '
        Call SUB_CTL_ENE(Me.TXT_JYUCYU_DAY, P1)
        'Call SUB_CTL_ENE(Me.CMB_TORI_KBN, P1)'取引区分は未制御
        Call SUB_CTL_ENE(Me.TXT_CHUMON_NO, P1)
        '
        Call SUB_CTL_ENE(Me.TXT_TOKUI_CD, P1)
        Call SUB_CTL_ENE(Me.TXT_TOKUI_CD_2, P1)
        Call SUB_CTL_ENE(Me.TXT_TOKUI_NAME, P1)
        Call SUB_CTL_ENE(Me.TXT_TKTN_NAME, P1)
        '
        Call SUB_CTL_ENE(Me.TXT_SYUKA_SOKO, P1)
        Call SUB_CTL_ENE(Me.CMB_EIGYO_BUCD, P1)
        Call SUB_CTL_ENE(Me.TXT_TANCD, P1)
        Call SUB_CTL_ENE(Me.CMB_ROOT_NO, P1)
        '
        Call SUB_CTL_ENE(Me.TXT_BIKO1, P1)
        Call SUB_CTL_ENE(Me.TXT_BIKO2, P1)
        Call SUB_CTL_ENE(Me.TXT_COMPANY_COM, P1)
        '
        Dim D_IDX As Integer = 0
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            Call SUB_CTL_ENE(Me.D_TXT_HINCD(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_SIZE(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_COLOR(D_IDX), P1)
            '
            Call SUB_CTL_ENE(Me.D_TXT_NAME(D_IDX), False)
            Call SUB_CTL_ENE(Me.D_TXT_SIZE_NAME(D_IDX), False)
            Call SUB_CTL_ENE(Me.D_TXT_COLOR_NAME(D_IDX), False)
            '
            Call SUB_CTL_ENE(Me.D_TXT_SURYO(D_IDX), P1)
            '
            Call SUB_CTL_ENE(Me.D_TXT_ORIGINAL_UNIT_PRICE(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_JYUCHU_UNIT_PRICE(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_BIKO1(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_BIKO2(D_IDX), P1)
            Call SUB_CTL_ENE(Me.D_TXT_ORDER_NO(D_IDX), P1)
            '
            Call SUB_CTL_ENE(Me.D_SHT_CHILD(D_IDX), P1)
        Next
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
        '
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TOKUI_CD, TXT_TOKUI_CD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TOKUI_CD_2, TXT_TOKUI_CD_2.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD, TXT_NONYU_CD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_NONYU_CD_2, TXT_NONYU_CD_2.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TANCD, TXT_TANCD.Text)
        Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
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
        '
        'セット品キーのクリア
        Call SUB_SHT_KEY_CLR()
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


    ''' <summary>
    ''' キーの追加(セット品)
    ''' </summary>
    ''' <param name="P1">明細ID</param>
    ''' <param name="P2">SHT_明細行</param>
    ''' <param name="P3">テキスト</param>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_ADD(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String)
        D_SHT_KEY(P1)(P2) = Utl_COM.FNC_CNV_NUL(P3, "")
    End Sub

    ''' <summary>
    ''' キー変更チェック(セット品)
    ''' </summary>
    ''' <param name="P1">明細ID</param>
    ''' <param name="P2">SHT_明細行</param>
    ''' <param name="P3">テキスト</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function FNC_SHT_KEY_CHK(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String) As Boolean
        If D_SHT_KEY(P1)(P2).Equals(Utl_COM.FNC_CNV_NUL(P3, "")) Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' キーのクリア
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_CLR()
        Dim i As Integer = 0
        Dim j As Integer = 0
        '
        '初期化
        For i = 0 To C_MAX_DTL - 1 Step 1
            ReDim D_SHT_KEY(i)(System.Enum.GetNames(GetType(D_SHT_CEL_IDX)).Length - 1)
            '
            For j = 0 To System.Enum.GetNames(GetType(D_SHT_CEL_IDX)).Length - 1 Step 1
                D_SHT_KEY(i)(j) = ""
            Next
        Next
    End Sub

    ''' <summary>
    ''' キーの追加(セット品)(主キー)
    ''' </summary>
    ''' <param name="P1">ID(明細行)</param>
    ''' <param name="P2">ID(セット品明細行)</param>
    ''' <remarks></remarks>
    Private Sub SUB_SHT_KEY_ADD(ByVal P1 As Integer, ByVal P2 As Integer)
        Call SUB_SHT_KEY_ADD(P1, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO, Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO).Value, ""))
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
        If FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_SURYO, D_TXT_SURYO(P1).Text) OrElse _
           FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_JYUCHU_UNIT_PRICE, D_TXT_JYUCHU_UNIT_PRICE(P1).Text) OrElse _
           FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_ORIGINAL_UNIT_PRICE, D_TXT_ORIGINAL_UNIT_PRICE(P1).Text) Then
            '------------------------------------
            ' 金額計算
            '------------------------------------
            Call SUB_CAL_TOTAL()
            '
            '------------------------------------------------------------------
            ' 子商品が存在する場合、
            ' 数量が変更されたら子商品の明細の数量も変更する
            '------------------------------------------------------------------
            If D_SET_KBN(P1) = 1 Then
                If FNC_KEY_DTL_CHK(P1, D_DTL_INDEX.TXT_SURYO, D_TXT_SURYO(P1).Text) Then
                    If D_SHT_CHILD(P1).RowCount > 0 Then
                        Me.D_SHT_CHILD(P1).Rows(0).Cells(C_CEL_DSP_SURYO).Value = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, Nothing)
                    End If
                End If
            End If

        End If
        '
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_SURYO, D_TXT_SURYO(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_JYUCHU_UNIT_PRICE, D_TXT_JYUCHU_UNIT_PRICE(P1).Text)
        Call SUB_KEY_DTL_ADD(P1, D_DTL_INDEX.TXT_ORIGINAL_UNIT_PRICE, D_TXT_ORIGINAL_UNIT_PRICE(P1).Text)
    End Sub

    ''' <summary>
    ''' 金額計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_PRI_CAL_AMT(ByVal P1 As Integer)
        Dim D_AMT As Decimal = 0.0
        '--------------------------------------------------
        ' 金額 = 数量 * 表示された単価
        '--------------------------------------------------
        D_AMT = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, 0) * Utl_COM.FNC_CNV_NUL(D_TXT_JYUCHU_UNIT_PRICE(P1).Value, 0)
        D_DSP_AMOUNT(P1).Value = Val(D_AMT)
EXIT_FNC:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 合計金額計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_TOTAL()
        Dim D_IDX As Integer = 0
        Dim D_TTL_AMT As Decimal = 0.0
        Dim D_TTL_UNT_PRI As Decimal = 0.0
        Dim D_TTL_AMT_TAX As Decimal = 0.0
        '--------------------------------------------------
        ' すべての金額を計算
        '--------------------------------------------------
        For D_IDX = 0 To D_DSP_AMOUNT.Count - 1 Step 1
            '----------------------------------------------
            ' 明細行金額計算
            '----------------------------------------------
            Call SUB_PRI_CAL_AMT(D_IDX)
            '
            '----------------------------------------------
            ' 原価計計算
            ' 原価計 =（明細行の 数量* 原価　で算出された金額の合計値）
            '----------------------------------------------
            D_TTL_UNT_PRI = D_TTL_UNT_PRI + _
                            Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(D_IDX).Value, 0) * _
                            Utl_COM.FNC_CNV_NUL(D_TXT_ORIGINAL_UNIT_PRICE(D_IDX).Value, 0)
            '----------------------------------------------
            ' 金額計計算
            ' 金額計 =（明細行金額の合計値で消費税額は含まない）
            '----------------------------------------------
            D_TTL_AMT = D_TTL_AMT + Utl_COM.FNC_CNV_NUL(D_DSP_AMOUNT(D_IDX).Value, 0)
            '----------------------------------------------
            ' 消費税額計算
            ' 明細の金額 * TAX率　の合計
            '----------------------------------------------
            'D_TTL_AMT_TAX = D_TTL_AMT_TAX + _
            '                (Utl_COM.FNC_CNV_NUL(D_DSP_AMOUNT(D_IDX).Value, 0) * _
            '                 Utl_COM.FNC_CNV_NUL(D_DSP_TAX_RATE(D_IDX).Value, 0)) / 100
            D_TTL_AMT_TAX = D_TTL_AMT_TAX + _
              Utl_COM.FNC_CAL_TAX(Utl_COM.FNC_CNV_NUL(D_DSP_AMOUNT(D_IDX).Value, 0), _
                                  Utl_COM.FNC_CNV_NUL(D_DSP_TAX_RATE(D_IDX).Value, 0), _
                                  D_TAX_HASUKBN, _
                                  1 _
                                  )
        Next
        '
        '--------------------------------------------------
        ' 明細計表示
        '--------------------------------------------------
        '原価計
        DSP_TOTAL_ORIGINAL_UNIT_PRICE.Value = D_TTL_UNT_PRI
        '
        '金額計
        DSP_TOTAL_AMOUNT.Value = D_TTL_AMT
        '--------------------------------------------------
        ' 合計表示
        '--------------------------------------------------
        '金額計
        ' 明細行の金額計 + 明細の金額 * TAX率　の合計
        DSP_TOTAL_AMOUNT_TAX.Value = D_TTL_AMT + D_TTL_AMT_TAX
        '
        '粗利計
        ' 明細消費税額の合計
        'DSP_TOTAL_GROSS_PROFIT.Value = D_TTL_AMT_TAX
        '
        ' (金額計 - 原価計)
        DSP_TOTAL_GROSS_PROFIT.Value = D_TTL_AMT - D_TTL_UNT_PRI
        '
        '粗利率
        ' (金額計 - 原価計) / 金額計 * 100
        If D_TTL_AMT = 0 Then
            DSP_GROSS_PROFIT_MARGIN.Value = 0.0
        Else
            DSP_GROSS_PROFIT_MARGIN.Value = (D_TTL_AMT - D_TTL_UNT_PRI) / D_TTL_AMT * 100
        End If
        '--------------------------------------------------
    End Sub

#End Region

#Region "消費税計算"

    ''' <summary>
    ''' TAX計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_TAX(ByVal P1 As Integer)
        '------------------------------------------------------------------------------------------
        ' 商品CDでCC_M101商品マスタを検索し、消費税率を取得して表示する
        ' 消費税2開始日　≧　出荷日　の時は　消費税率2をセットする
        ' 但し、得意先CD+支店CD　の得意先マスタの請求先CD+支店CDで請求先マスタを確認して
        ' 請求先マスタの消費税区分=1 課税の時のみ商品マスタより表示する。
        ' それ以外は、TAX率=0 でTAX率の表示はなし
        ' 消費税額の算出時の端数処理は、請求マスタの端数処理を使用
        '------------------------------------------------------------------------------------------
        Try
            Dim D_TAX As Decimal = 0.0
            '
            '----------------------------------------------
            '商品コードに入力がない場合、TAXを表示しない
            '----------------------------------------------
            If (D_TXT_HINCD(P1).Text.Equals("")) Then
                D_DSP_TAX_RATE(P1).Value = Nothing
                GoTo EXIT_SUB
            End If
            '
            '----------------------------------------------
            '得意先マスタから請求先マスタを確認
            '----------------------------------------------
            If D_TOKUI_TAX_KBN = 1 Then
                '----------------------------------------------
                '消費税区分=1の場合、課税する
                '----------------------------------------------
                D_TAX = D_TAX_RATE1(P1)
                '
                '----------------------------------------------
                ' 消費税２開始日
                ' あるいは、出荷日のデータがあるかチェック
                '----------------------------------------------
                If Not IsNothing(D_TAX_RATE2_DAY(P1)) AndAlso Not IsNothing(TXT_SYUKA_DAY.Value) Then
                    '---------------------------------------------------------
                    ' 消費税2開始日≧出荷日の時は、消費税率2をセットする
                    ' ⇒消費税率設定位置変更:20190821 消費税2開始日≦出荷日
                    '---------------------------------------------------------
                    If D_TAX_RATE2_DAY(P1) <= TXT_SYUKA_DAY.Value _
                        And D_TAX_RATE2_DAY(P1) > Date.Parse("1900/01/01") Then '20190821 A263
                        D_TAX = D_TAX_RATE2(P1)
                    End If
                End If
                '
                '----------------------------------------------
                '消費税をセット
                '----------------------------------------------
                D_DSP_TAX_RATE(P1).Value = D_TAX
                '
            Else
                '----------------------------------------------
                '消費税区分=1以外の場合はTAX率=0.0 表示なし。
                '----------------------------------------------
                D_DSP_TAX_RATE(P1).Value = Nothing
            End If
        Catch ex As Exception

        End Try
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' TAX再計算
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_CAL_TAX_ALL()
        Dim D_IDX As Integer = 0
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            Call SUB_CAL_TAX(D_IDX)
        Next
    End Sub

#End Region

#Region "取引区分変更"

    '    ''' <summary>
    '    ''' 取引区分変更
    '    ''' </summary>
    '    ''' <param name="sender"></param>
    '    ''' <param name="e"></param>
    '    ''' <remarks></remarks>
    '    Private Sub CMB_TORI_KBN_SelectedValueChanged(sender As Object, e As EventArgs)
    '        Try
    '            If CMB_TORI_KBN.Value = "11" OrElse CMB_TORI_KBN.Value = "31" Then
    '                '--------------------------------------------------------------
    '                ' 取引区分=11あるいは31のときは直納のため、
    '                ' CC_M904カレンダマスタから受注日の翌営業日を取得
    '                '--------------------------------------------------------------
    '                If Not IsNothing(TXT_JYUCYU_DAY.Value) AndAlso _
    '                       IsNothing(TXT_SYUKA_DAY.Value) Then
    '                    TXT_SYUKA_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(TXT_JYUCYU_DAY.Value, 1)
    '                End If
    '            ElseIf CMB_TORI_KBN.Value = "12" Then
    '                '--------------------------------------------------------------
    '                ' 取引区分=12: 売上出荷日指定の場合
    '                ' 常に出荷日は空欄
    '                '--------------------------------------------------------------
    '                TXT_SYUKA_DAY.Value = Nothing
    '            End If
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


#End Region

#Region "得意先マスタ参照"

    ''' <summary>
    ''' 得意先参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_TOKUI_CD()
        Dim D_TBL As New DataTable
        Dim D_IDX As Integer = 0
        Dim D_CHK_TAN As Boolean = False '担当者チェック

        Try
            If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_TOKUI_CD, TXT_TOKUI_CD.Text)) OrElse _
               (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_TOKUI_CD_2, TXT_TOKUI_CD_2.Text)) Then
                '
                '------------------------------------
                ' SQL発行
                '------------------------------------
                If Not Utl_COM.FNC_CNV_NUL(TXT_TOKUI_CD, "").Equals("") Then
                    D_SQL = "SPC_CC_M002_INQ3 " & _
                            Utl_COM.FNC_UPD_USR & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                            Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2)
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
                        D_TOKUI_ZATU_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                        D_TOKUI_TAX_KBN = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_KBN"), 0))
                        D_TAX_HASUKBN = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_HASUKBN"), 0))
                        '
                        TXT_TOKUI_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                        TXT_TKTN_NAME.Text = Utl_COM.FNC_CNV_NUL(.Item("TOKUI_TANNAME"), "")
                        '
                        '--------------------------------------------------------------------------
                        '新規の場合
                        '得意先の担当部署を自動セットする
                        '--------------------------------------------------------------------------
                        'If D_MOD.Equals("A") Then
                        CMB_EIGYO_BUCD._SetData(Utl_COM.FNC_CNV_NUL(.Item("EIGYO_BUCD"), ""))
                        'End If
                        '--------------------------------------------------------------------------
                        '担当者コードに入力がない場合、担当者を取得・検索する
                        '--------------------------------------------------------------------------
                        'If (Utl_COM.FNC_CNV_NUL(TXT_TANCD.Text, 0) = 0) Then
                        D_CHK_TAN = True
                        TXT_TANCD.Text = Utl_COM.FNC_CNV_NUL(.Item("TANCD"), "")
                        'End If
                        '
                        '--------------------------------------------------------------------------
                        ' 送付先が存在している場合、納入先に送付先CDを代入
                        '--------------------------------------------------------------------------
                        If Not (Utl_COM.FNC_CNV_NUL(.Item("SOFU_CD"), 0) = 0) OrElse _
                           Not (Utl_COM.FNC_CNV_NUL(.Item("SOFU_CD_2"), 0) = 0) Then
                            TXT_NONYU_CD.Text = Utl_COM.FNC_CNV_NUL(.Item("SOFU_CD"), "")
                            TXT_NONYU_CD_2.Text = Utl_COM.FNC_CNV_NUL(.Item("SOFU_CD_2"), "")
                        End If
                        '--------------------------------------------------------------------------
                    End With
                Else
                    If Not (TXT_TOKUI_CD.Text.Equals("")) AndAlso _
                       Not (TXT_TOKUI_CD_2.Text.Equals("")) Then
                        Call SUB_MSG_DSP(TXT_TOKUI_CD)
                    End If
                    D_TOKUI_ZATU_KBN = 0
                    D_TOKUI_TAX_KBN = 0
                    D_TAX_HASUKBN = 0
                    '
                    TXT_TOKUI_NAME.Text = ""
                    TXT_TKTN_NAME.Text = ""
                    '
                End If
                '
                '------------------------------------
                ' 使用可否制御
                '------------------------------------
                Call SUB_CTL_ENE_TOKUI()
                '------------------------------------
                ' コードの参照
                '------------------------------------
                Call SUB_REF_NONYU_CD()
                If D_CHK_TAN Then Call SUB_REF_TANCD()
                '------------------------------------
                ' 商品CDに入力がある場合、
                ' 原価等再計算させるため再読込
                '------------------------------------
                Call SUB_REF_HINCD_ALL(1)
                '------------------------------------
                ' TAX計算
                '------------------------------------
                Call SUB_CAL_TAX_ALL()
                '------------------------------------
                ' 金額計算
                '------------------------------------
                Call SUB_CAL_TOTAL()
                '------------------------------------
                ' キー追加
                '------------------------------------
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TOKUI_CD, TXT_TOKUI_CD.Text)
                Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TOKUI_CD_2, TXT_TOKUI_CD_2.Text)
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
                        TXT_NONYU_SHITEI_JIKO.Text = Utl_COM.FNC_CNV_NUL(.Item("SHITEI_JIKO"), "")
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

#Region "担当者マスタ参照"

    ''' <summary>
    ''' 担当者参照
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SUB_REF_TANCD()
        If (FNC_KEY_CHK(D_RCV_LST_IDX.TXT_TANCD, TXT_TANCD.Text)) Then
            '------------------------------------
            ' データ参照
            '------------------------------------
            If Not UTL_MST.FNC_REF_SYS_M202(TXT_TANCD, DSP_TANCD_NAME) Then
                Call SUB_MSG_DSP(TXT_TANCD) '"存在しない担当者CDです"
            End If
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_TANCD, TXT_TANCD.Text)
        End If
    End Sub

#End Region

#Region "倉庫マスタ参照"

    ''' <summary>
    ''' 出荷倉庫参照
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
            If Not UTL_MST.FNC_REF_M010(TXT_SYUKA_SOKO, DSP_SYUKA_SOKO, D_SQL) Then
                Call SUB_MSG_DSP(TXT_SYUKA_SOKO)
            End If
            Call SUB_REF_HINCD_ALL(2)
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_ADD(D_RCV_LST_IDX.TXT_SYUKA_SOKO, TXT_SYUKA_SOKO.Text)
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
        Try
            '------------------------------------
            'すでに売上がある場合、参照しない
            '------------------------------------
            If Not (Utl_COM.FNC_CNV_NUL(Me.TXT_SALE_NO.Text, "").Equals("")) Then
                GoTo EXIT_REF
            End If
            '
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
                        If Not (Val(Utl_COM.FNC_CNV_NUL(.Item("DENINP_KBN"), 0)) = 1 OrElse (Val(Utl_COM.FNC_CNV_NUL(.Item("DENINP_KBN"), 0)) = 2)) Then
                            '
                            D_TXT_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("NAME"), "")
                            D_TXT_SIZE_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("SIZE_NAME"), "")
                            D_TXT_COLOR_NAME(P1).Text = Utl_COM.FNC_CNV_NUL(.Item("COLOR_NAME"), "")
                            '
                            D_ZATU_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("ZATU_KBN"), 0))
                            D_STOCK_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK_KBN"), 0))
                            D_COST_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("COST_KBN"), 0))
                            D_DENINP_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("DENINP_KBN"), 0))
                            D_SET_KBN(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("SET_KBN"), 0))
                            D_SYUKA_SIJI_KBN(P1) = 0
                            '
                            D_DSP_TAX_RATE(P1).Value = Nothing
                            '
                            D_TAX_RATE1(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE1"), 0))
                            D_TAX_RATE2(P1) = Val(Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2"), 0))
                            D_TAX_RATE2_DAY(P1) = Utl_COM.FNC_CNV_NUL(.Item("TAX_RATE2_DAY"), Nothing)
                            '
                            '在庫数
                            D_DSP_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK"), 0))
                            D_DSP_ORDER_SU(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORDER_SU"), 0))
                            D_DSP_TEHAI_SU(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("TEHAI_SU"), 0))
                            '販売単価・原単価
                            D_TXT_JYUCHU_UNIT_PRICE(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("HANBAI_UNIT_PRICE"), 0))
                            D_TXT_ORIGINAL_UNIT_PRICE(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("GENKA_UNIT_PRICE"), 0))
                            '
                            '------------------------------------
                            ' セット区分タブ表示制御
                            '------------------------------------
                            Call SUB_SET_VIS(P1)
                            Call SUB_REF_HIN_SET(P1)
                            '
                        Else
                            '--------------------------------------------------
                            ' CC_M101:HIN_KBN で商品区分マスタを検索して、
                            ' CC_M110:DENINP_KBN = 1 OR 2 ならエラー
                            '--------------------------------------------------
                            Call SUB_MSG_DSP(D_TXT_HINCD(P1), "受注入力では指定できない商品CDです。")
                            '
                            D_TXT_NAME(P1).Text = ""
                            D_TXT_SIZE_NAME(P1).Text = ""
                            D_TXT_COLOR_NAME(P1).Text = ""
                            D_TXT_JYUCHU_UNIT_PRICE(P1).Text = ""
                            D_TXT_ORIGINAL_UNIT_PRICE(P1).Text = ""
                            '
                            D_DSP_STOCK(P1).Text = ""
                            D_DSP_ORDER_SU(P1).Text = ""
                            D_DSP_TEHAI_SU(P1).Text = ""
                            '
                            D_ZATU_KBN(P1) = 0
                            D_STOCK_KBN(P1) = 1
                            D_COST_KBN(P1) = 0
                            D_DENINP_KBN(P1) = 0
                            D_SET_KBN(P1) = 0
                            D_SYUKA_SIJI_KBN(P1) = 0
                            '
                            D_DSP_TAX_RATE(P1).Value = Nothing
                            D_TAX_RATE1(P1) = 0
                            D_TAX_RATE2(P1) = 0
                            D_TAX_RATE2_DAY(P1) = Nothing

                            '------------------------------------
                            ' セット区分タブ表示制御
                            '------------------------------------
                            Call SUB_SET_VIS(P1)
                            Call FNC_MRS_INT(P1)
                            '
                        End If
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
                    D_TXT_JYUCHU_UNIT_PRICE(P1).Text = ""
                    D_TXT_ORIGINAL_UNIT_PRICE(P1).Text = ""
                    '
                    D_DSP_STOCK(P1).Text = ""
                    D_DSP_ORDER_SU(P1).Text = ""
                    D_DSP_TEHAI_SU(P1).Text = ""
                    '
                    D_ZATU_KBN(P1) = 0
                    D_STOCK_KBN(P1) = 1
                    D_COST_KBN(P1) = 0
                    D_DENINP_KBN(P1) = 0
                    D_SET_KBN(P1) = 0
                    D_SYUKA_SIJI_KBN(P1) = 0
                    '
                    D_DSP_TAX_RATE(P1).Value = Nothing
                    D_TAX_RATE1(P1) = 0
                    D_TAX_RATE2(P1) = 0
                    D_TAX_RATE2_DAY(P1) = Nothing

                    '------------------------------------
                    ' セット区分タブ表示制御
                    '------------------------------------
                    Call SUB_SET_VIS(P1)
                    Call FNC_MRS_INT(P1)
                    '
                End If
                '
                '------------------------------------
                ' 雑区分制御
                '------------------------------------
                Call SUB_CTL_ENE_DTL(P1)
                If D_ZATU_KBN(P1) = 1 Then
                    D_TXT_NAME(P1).Focus() : D_TXT_NAME(P1).SelectAll()
                End If
                '
                '------------------------------------
                ' TAX計算
                '------------------------------------
                Call SUB_CAL_TAX(P1)
                '------------------------------------
                ' 金額計算
                '------------------------------------
                Call SUB_PRI_CAL(P1)
                '------------------------------------
                ' キー追加
                '------------------------------------
                Call SUB_KEY_DTL_ADD(P1)
            End If
            '
EXIT_REF:
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
    End Sub
    ''' <summary>
    ''' 商品コード参照(得意先・倉庫変更時)
    ''' </summary>
    ''' <param name="P1">参照対象 1:得意先 2:倉庫</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD_ALL(ByVal P1 As Integer)
        Dim D_IDX As Integer
        '
        '------------------------------------
        'すでに売上がある場合、参照しない
        '------------------------------------
        If Not (Utl_COM.FNC_CNV_NUL(Me.TXT_SALE_NO.Text, "").Equals("")) Then
            GoTo EXIT_REF
        End If
        '------------------------------------
        ' 商品CDに入力がある場合、
        ' 原価等再計算させるため再読込
        '------------------------------------
        For D_IDX = 0 To C_MAX_DTL - 1 Step 1
            If Not D_TXT_HINCD(D_IDX).Text = "" Then
                Call SUB_KEY_DTL_ADD(D_IDX, D_DTL_INDEX.TXT_HINCD, "") 'キーをクリア
                Call SUB_REF_HINCD_ALL(D_IDX, P1)
            End If
        Next
EXIT_REF:
    End Sub

    ''' <summary>
    ''' 商品コード参照(得意先・倉庫変更時)
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <param name="P2">参照対象 1:得意先 2:倉庫</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HINCD_ALL(ByVal P1 As Integer, ByVal P2 As Integer)
        Dim D_TBL As New DataTable
        Try
            '------------------------------------
            'すでに売上がある場合、参照しない
            '------------------------------------
            If Not (Utl_COM.FNC_CNV_NUL(Me.TXT_SALE_NO.Text, "").Equals("")) Then
                GoTo EXIT_REF
            End If
            '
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
                    D_DSP_STOCK(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("STOCK"), 0))
                    D_DSP_ORDER_SU(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("ORDER_SU"), 0))
                    D_DSP_TEHAI_SU(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("TEHAI_SU"), 0))
                    If Not (P2 = 2) Then
                        '販売単価・原単価
                        D_TXT_JYUCHU_UNIT_PRICE(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("HANBAI_UNIT_PRICE"), 0))
                        D_TXT_ORIGINAL_UNIT_PRICE(P1).Value = Val(Utl_COM.FNC_CNV_NUL(.Item("GENKA_UNIT_PRICE"), 0))
                    End If
                End With
            Else
                D_DSP_STOCK(P1).Text = ""
                D_DSP_ORDER_SU(P1).Text = ""
                D_DSP_TEHAI_SU(P1).Text = ""
                If Not (P2 = 2) Then
                    D_TXT_JYUCHU_UNIT_PRICE(P1).Text = ""
                    D_TXT_ORIGINAL_UNIT_PRICE(P1).Text = ""
                End If
                '
            End If
            '
            Call SUB_CTL_ENE_DTL(P1)
            '
            '------------------------------------
            ' キー追加
            '------------------------------------
            Call SUB_KEY_DTL_ADD(P1)
            '
EXIT_REF:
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
                D_SQL = "SPC_CC_M101_INQ4 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P3) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_SOKO) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & "," & _
                        Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & "," & _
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


#Region "セット品参照"
    ''' <summary>
    ''' セット品参照
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HIN_SET(ByVal P1 As Integer)
        Dim D_TBL_SET As New DataTable
        Dim D_IDX As Integer = 0
        Dim i As Integer = 0
        '
        Try
            D_SHT_CHILD(P1).SuspendLayout()
            '
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_SQL = "SPC_CC_M103_INQ4 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_HINCD(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_SIZE(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_COLOR(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & "," & _
                    (P1 + 1) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY)
            '
            D_TBL_SET = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            Call FNC_MRS_INT(P1)
            '
            If D_TBL_SET.Rows.Count > 0 Then
                D_SHT_CHILD(P1).RowCount = D_TBL_SET.Rows.Count
                '
                For D_IDX = 0 To D_TBL_SET.Rows.Count - 1 Step 1
                    '
                    'Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_NO).Value = (D_IDX + 1).ToString
                    '
                    '----------------------------------------------
                    '１行目だった場合は、親品目情報をセット
                    '----------------------------------------------
                    If D_IDX = 0 Then
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR"), "")
                        '
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SURYO).Value = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, Nothing)
                        '
                        '----------------------------------------------
                        '子品目情報のセット
                        '----------------------------------------------
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))

                    Else
                        '----------------------------------------------
                        '２行目以降で、HIN_SEQが違っていた場合
                        '----------------------------------------------
                        If Not (Me.D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString) Then
                            '----------------------------------------------
                            'ひとつまえの行のセルの下線を引く
                            '----------------------------------------------
                            For i = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                                If (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_NO) OrElse _
                                  (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HINCD) OrElse _
                                  (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SIZE) OrElse _
                                  (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_COLOR) OrElse _
                                  (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HIN_NAME) OrElse _
                                  (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SURYO) Then
                                Else
                                    Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                                    D_Border = D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border
                                    D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                                    D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border = D_Border
                                End If
                            Next
                            '----------------------------------------------
                            '子品目情報をセット
                            '----------------------------------------------
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))
                        End If
                    End If
                    '
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString
                    '
                    '----------------------------------------------
                    '倉庫情報をセットする
                    '----------------------------------------------
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SYUKA_SOKO).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO"), Nothing))
                    Call SUB_CTL_ENE_SET_ROW_SOKO(P1, D_IDX)
                    '
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO_NAME"), "")
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_STOCK).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("STOCK_YUKOSU"), 0))
                    '
                    'Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    If Val(Me.D_STATUS_KBN) < 30 AndAlso Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SIJI_NO"), "") <> "" Then
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, "0")
                    Else
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    End If
                    '
                Next
                '----------------------------------------------
                '最終行の下線をセットする
                '----------------------------------------------
                If D_SHT_CHILD(P1).RowCount > 0 Then
                    For D_IDX = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                        Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                        D_Border = D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border
                        D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                        D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border = D_Border
                    Next
                End If
            Else
                '
            End If
        Catch ex As Exception
            Throw ex
        Finally
            D_SHT_CHILD(P1).ResumeLayout()
        End Try
EXIT_FNC:
    End Sub

    ''' <summary>
    ''' セット品在庫再計算
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_HIN_SET_ZIK(ByVal P1 As Integer)
        Dim D_TBL_SET As New DataTable
        Dim D_IDX As Integer = 0
        Dim i As Integer = 0
        Dim D_DTL_HIN_SEQ As String = ""
        Dim D_DTL_STOCK_BACD As String = ""
        Dim D_DTL_SURYO As String = ""
        '
        Try
            D_SHT_CHILD(P1).SuspendLayout()
            '
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_SQL = "SPC_CC_M103_INQ4 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_HINCD(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_SIZE(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(D_TXT_COLOR(P1)) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & "," & _
                    (P1 + 1) & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY)
            '
            If D_SHT_CHILD(P1).RowCount > 0 Then
                For D_IDX = 0 To D_SHT_CHILD(P1).RowCount - 1 Step 1
                    D_DTL_HIN_SEQ = D_DTL_HIN_SEQ & Utl_COM.FNC_CNV_NUL(Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HIN_SEQ).Value, 0) & "|"
                    D_DTL_STOCK_BACD = D_DTL_STOCK_BACD & Utl_COM.FNC_CNV_NUL(Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SYUKA_SOKO).Value, "") & "|"
                    D_DTL_SURYO = D_DTL_SURYO & Utl_COM.FNC_CNV_NUL(Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SURYO).Value, 0) & "|"
                Next
                '
                D_SQL = D_SQL & "," & _
                        Utl_RDB.FNC_SQL_VAL(D_DTL_HIN_SEQ) & "," & _
                        Utl_RDB.FNC_SQL_VAL(D_DTL_STOCK_BACD) & "," & _
                        Utl_RDB.FNC_SQL_VAL(D_DTL_SURYO)
                '
            End If
            '
            D_TBL_SET = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            Call FNC_MRS_INT(P1)
            '
            If D_TBL_SET.Rows.Count > 0 Then
                D_SHT_CHILD(P1).RowCount = D_TBL_SET.Rows.Count
                '
                For D_IDX = 0 To D_TBL_SET.Rows.Count - 1 Step 1
                    '
                    'Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_NO).Value = (D_IDX + 1).ToString
                    '
                    '----------------------------------------------
                    '１行目だった場合は、親品目情報をセット
                    '----------------------------------------------
                    If D_IDX = 0 Then
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SURYO).Value = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, Nothing)

                        '
                        '----------------------------------------------
                        '子品目情報のセット
                        '----------------------------------------------
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))
                    Else
                        '----------------------------------------------
                        '２行目以降で、HIN_SEQが違っていた場合
                        '----------------------------------------------
                        If Not (Me.D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString) Then
                            '----------------------------------------------
                            'ひとつまえの行のセルの下線を引く
                            '----------------------------------------------
                            For i = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                                If (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_NO) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HINCD) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SIZE) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_COLOR) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HIN_NAME) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SURYO) Then
                                    '
                                Else
                                    Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                                    D_Border = D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border
                                    D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                                    D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border = D_Border
                                End If
                            Next
                            '----------------------------------------------
                            '子品目情報をセット
                            '----------------------------------------------
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))
                        End If
                    End If
                    '
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString
                    '
                    '----------------------------------------------
                    '倉庫情報をセットする
                    '----------------------------------------------
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SYUKA_SOKO).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO"), Nothing))
                    Call SUB_CTL_ENE_SET_ROW_SOKO(P1, D_IDX)
                    '
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO_NAME"), "")
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_STOCK).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("STOCK_YUKOSU"), 0))
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SURYO).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SURYO"), 0))
                    '
                    'Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    If Val(Me.D_STATUS_KBN) < 30 AndAlso Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SIJI_NO"), "") <> "" Then
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, "0")
                    Else
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    End If

                    '
                Next
                '----------------------------------------------
                '最終行の下線をセットする
                '----------------------------------------------
                If D_SHT_CHILD(P1).RowCount > 0 Then
                    For D_IDX = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                        Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                        D_Border = D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border
                        D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                        D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border = D_Border
                    Next
                End If
            Else
                '
            End If
        Catch ex As Exception
            Throw ex
        Finally
            D_SHT_CHILD(P1).ResumeLayout()
        End Try
EXIT_FNC:
    End Sub


    ''' <summary>
    ''' セット品参照
    ''' </summary>
    ''' <param name="P1">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_REF_KEY_HIN_SET(ByVal P1 As Integer)
        Dim D_TBL_SET As New DataTable
        Dim D_IDX As Integer = 0
        Dim i As Integer = 0
        Dim D_DTL_HIN_SEQ As String = ""
        Dim D_DTL_STOCK_BACD As String = ""
        Dim D_DTL_SURYO As String = ""
        '
        Try
            D_SHT_CHILD(P1).SuspendLayout()
            '
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_SQL = "SPC_CU_F103_INQ2 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & "," & _
                    (P1 + 1)
            '
            D_TBL_SET = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            Call FNC_MRS_INT(P1)
            '
            If D_TBL_SET.Rows.Count > 0 Then
                D_SHT_CHILD(P1).RowCount = D_TBL_SET.Rows.Count
                '
                For D_IDX = 0 To D_TBL_SET.Rows.Count - 1 Step 1
                    '
                    'Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_NO).Value = (D_IDX + 1).ToString
                    '
                    '----------------------------------------------
                    '１行目だった場合は、親品目情報をセット
                    '----------------------------------------------
                    If D_IDX = 0 Then
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR"), "")
                        '
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SURYO).Value = Utl_COM.FNC_CNV_NUL(D_TXT_SURYO(P1).Value, Nothing)
                        '
                        '----------------------------------------------
                        '子品目情報のセット
                        '----------------------------------------------
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                        Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))
                    Else
                        '----------------------------------------------
                        '２行目以降で、HIN_SEQが違っていた場合
                        '----------------------------------------------
                        If Not (Me.D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString) Then
                            '----------------------------------------------
                            'ひとつまえの行のセルの下線を引く
                            '----------------------------------------------
                            For i = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                                If (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_NO) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HINCD) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SIZE) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_COLOR) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_HIN_NAME) OrElse _
                                   (D_SHT_CHILD(P1).Columns(i).Name = C_CEL_DSP_SURYO) Then
                                    '
                                Else
                                    Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                                    D_Border = D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border
                                    D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                                    D_SHT_CHILD(P1).Rows(D_IDX - 1).Cells(i).Style.Border = D_Border
                                End If
                            Next
                            '----------------------------------------------
                            '子品目情報をセット
                            '----------------------------------------------
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HINCD).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HINCD_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_SIZE).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SIZE_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_COLOR).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("COLOR_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_CHILD_HIN_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("NAME_CHILD"), "")
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_KOSEI_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("KOSEI_SU"), 0))
                            Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_ORDER_SU).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("ORDER_SU"), 0))
                        End If
                    End If
                    '
                    '----------------------------------------------
                    ' HIN_SEQをセットする
                    '----------------------------------------------
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_HIN_SEQ).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("HIN_SEQ"), "").ToString
                    '
                    '----------------------------------------------
                    '倉庫情報をセットする
                    '----------------------------------------------
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SYUKA_SOKO).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO"), Nothing))
                    Call SUB_CTL_ENE_SET_ROW_SOKO(P1, D_IDX)
                    '
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SOKO_NAME"), "")
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_DSP_STOCK).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("STOCK_YUKOSU"), 0))
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SURYO).Value = Val(Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SURYO"), 0))
                    Me.D_SHT_CHILD(P1).Rows(D_IDX).Cells(C_CEL_TXT_SYUKA_DAY).Value = Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_DAY"), Nothing)
                    '
                    'Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    If Val(Me.D_STATUS_KBN) < 30 AndAlso Utl_COM.FNC_CNV_NUL(D_TBL_SET.Rows(D_IDX).Item("SYUKA_SIJI_NO"), "") <> "" Then
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, "0")
                    Else
                        Call SUB_CTL_ENE_SET_ROW_SOKO_KBN(P1, D_IDX, D_TBL_SET.Rows(D_IDX).Item("SYUKA_KBN"))
                    End If
                    '
                Next
                '----------------------------------------------
                '最終行の下線をセットする
                '----------------------------------------------
                If D_SHT_CHILD(P1).RowCount > 0 Then
                    For D_IDX = 0 To D_SHT_CHILD(P1).Columns.Count - 1 Step 1
                        Dim D_Border As GrapeCity.Win.MultiRow.Border = New GrapeCity.Win.MultiRow.Border()
                        D_Border = D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border
                        D_Border.Bottom = New GrapeCity.Win.MultiRow.Line(GrapeCity.Win.MultiRow.LineStyle.Thin, System.Drawing.Color.Black)
                        D_SHT_CHILD(P1).Rows(D_SHT_CHILD(P1).RowCount - 1).Cells(D_IDX).Style.Border = D_Border
                    Next
                End If
            Else
                '
            End If
        Catch ex As Exception
            Throw ex
        Finally
            D_SHT_CHILD(P1).ResumeLayout()
        End Try
EXIT_FNC:
    End Sub

    ''' <summary>
    ''' セット品倉庫入力欄制御
    ''' </summary>
    ''' <param name="P1">対象シートインデックス</param>
    ''' <param name="P2">行インデックス</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_SET_ROW_SOKO(ByVal P1 As Integer, ByVal P2 As Integer)

        With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO)
            '------------------------------------------------------------------------------------
            ' 倉庫コードは在庫がある場所については表示、のち数行空欄で追加
            ' 空欄行の行数を変更する場合、ストアド側で空欄行を制御しているので、
            ' ストアド側の変更を行う。
            '------------------------------------------------------------------------------------
            If Val(Utl_COM.FNC_CNV_NUL(.Value, 0.0)) = 0.0 Then
                '--------------------------------------------------
                '空欄の場合は、倉庫コード入力可
                '--------------------------------------------------
                .Enabled = True
                .ReadOnly = False
                .Selectable = True
            Else
                '--------------------------------------------------
                '倉庫コードが参照できた行の場合は、入力不可
                '--------------------------------------------------
                .Enabled = False
                .ReadOnly = True
                .Selectable = False
            End If
        End With
    End Sub

    ''' <summary>
    ''' セット品倉庫入力欄制御
    ''' </summary>
    ''' <param name="P1">対象シートインデックス</param>
    ''' <param name="P2">行インデックス</param>
    ''' <param name="P3">出荷可能区分</param>
    ''' <remarks></remarks>
    Private Sub SUB_CTL_ENE_SET_ROW_SOKO_KBN(ByVal P1 As Integer, ByVal P2 As Integer, ByVal P3 As String)
        '--------------------------------------------------
        ' 倉庫コード空欄の場合は、制御なし
        '--------------------------------------------------
        If Val(Utl_COM.FNC_CNV_NUL(Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0.0)) = 0.0 Then
            With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SURYO)
                .Enabled = True
                .ReadOnly = False
                .Selectable = True
            End With
            With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_DAY)
                .Enabled = True
                .ReadOnly = False
                .Selectable = True
            End With
        Else
            '------------------------------------------------------------------------------------
            ' 倉庫マスタの出荷可能区分=1：可能　の倉庫以外の場合、
            ' 数量と出荷日は指定できないようにする
            '------------------------------------------------------------------------------------
            If Utl_COM.FNC_CNV_NUL(P3, "").Equals("1") Then
                With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SURYO)
                    .Enabled = True
                    .ReadOnly = False
                    .Selectable = True
                End With
                With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_DAY)
                    .Enabled = True
                    .ReadOnly = False
                    .Selectable = True
                End With
            Else
                With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SURYO)
                    .Enabled = False
                    .ReadOnly = True
                    .Selectable = False
                End With
                With Me.D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_DAY)
                    .Enabled = False
                    .ReadOnly = True
                    .Selectable = False
                End With
            End If
        End If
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


#Region "Event Code (MultiRow)"

    ''' <summary>
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT()
        Try
            Dim D_IDX As Integer = 0
            For D_IDX = 0 To D_SHT_CHILD.Count - 1 Step 1
                Try
                    Call SUB_SET_VIS(D_IDX)
                    D_SHT_CHILD(D_IDX).SuspendLayout()
                    '
                    Call FNC_MRS_INT(D_IDX)
                Catch ex As Exception
                    '
                Finally
                    D_SHT_CHILD(D_IDX).ResumeLayout()
                End Try
            Next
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
    ''' 画面初期化(MRS)
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_MRS_INT(ByVal P1 As Integer)
        Try
            Call SUB_SHT_CLR(D_SHT_CHILD(P1))
            D_SHT_CHILD(P1).RowCount = 0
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

    ''' <summary>
    ''' 参照ボタンのコントロール：MultiRow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_CellEnter(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)
        Try
            sender(e.RowIndex, e.CellName).Tag = sender(e.RowIndex, e.CellName).Value
            If sender.CurrentCellPosition.IsEmpty Then
                Exit Sub
            End If


            Select Case e.CellName
                Case C_CEL_TXT_SYUKA_SOKO
                    '
                    Select Case sender.Name
                        Case Me.SHT_CHILD_1.Name
                            Call SUB_SHT_KEY_ADD(0, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                        Case Me.SHT_CHILD_2.Name
                            Call SUB_SHT_KEY_ADD(1, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                        Case Me.SHT_CHILD_3.Name
                            Call SUB_SHT_KEY_ADD(2, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                        Case Me.SHT_CHILD_4.Name
                            Call SUB_SHT_KEY_ADD(3, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                        Case Me.SHT_CHILD_5.Name
                            Call SUB_SHT_KEY_ADD(4, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                        Case Me.SHT_CHILD_6.Name
                            Call SUB_SHT_KEY_ADD(5, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
                    End Select
                Case Else
                    '----------------------------------------------------------------------------
            End Select
            'SUB_BTN_CTL()
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        ''
EXIT_SUB:

        Exit Sub

    End Sub


    ''' <summary>
    ''' エラーチェック:MultiRow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SHT_CellValidated(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellValidatingEventArgs)
        Dim D_RTN As Boolean = True
        Try
            Select Case e.Scope
                Case GrapeCity.Win.MultiRow.CellScope.Row
                    Select Case e.CellName
                        Case C_CEL_TXT_SYUKA_SOKO
                            Select Case sender.Name
                                Case Me.SHT_CHILD_1.Name
                                    Call SUB_CLD_REF_SOKO(0, e.RowIndex)
                                Case Me.SHT_CHILD_2.Name
                                    Call SUB_CLD_REF_SOKO(1, e.RowIndex)
                                Case Me.SHT_CHILD_3.Name
                                    Call SUB_CLD_REF_SOKO(2, e.RowIndex)
                                Case Me.SHT_CHILD_4.Name
                                    Call SUB_CLD_REF_SOKO(3, e.RowIndex)
                                Case Me.SHT_CHILD_5.Name
                                    Call SUB_CLD_REF_SOKO(4, e.RowIndex)
                                Case Me.SHT_CHILD_6.Name
                                    Call SUB_CLD_REF_SOKO(5, e.RowIndex)
                            End Select
                        Case C_CEL_TXT_SYUKA_DAY
                            '
                            If UTL_MST.FNC_CHK_EIG_DAY(sender, e.RowIndex, C_CEL_TXT_SYUKA_DAY, LBL_SYUKA_DAY.Text) Then
                                '
                            Else
                                e.Cancel = True
                            End If
                    End Select
            End Select
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <param name="P2"></param>
    ''' <remarks></remarks>
    Private Sub SUB_CLD_REF_SOKO(ByVal P1 As Integer, ByVal P2 As Integer)
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        '
        Dim i As Integer = 0
        '
        Try
            If FNC_SHT_KEY_CHK(P1, _
                               D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO, _
                               Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO).Value, "")) Then
                '
                If Not Val(Utl_COM.FNC_CNV_NUL(D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO).Value, 0)).Equals(0) Then
                    D_SQL = "SPC_CC_M010_INQ4 " & _
                            Utl_COM.FNC_UPD_USR & ","
                    '
                    '----------------------------------------------------
                    '子商品のデータを取得するまで
                    '前の行に戻る
                    '----------------------------------------------------
                    For i = P2 To 0 Step -1
                        If Not (D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_DSP_CHILD_HINCD).Value) = "" Then
                            D_SQL = D_SQL &
                                    Utl_RDB.FNC_SQL_VAL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_DSP_CHILD_HINCD).Value) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_DSP_CHILD_SIZE).Value) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SHT_CHILD(P1).Rows(i).Cells(C_CEL_DSP_CHILD_COLOR).Value) & ","
                            '
                            D_SQL = D_SQL & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_TOKUI_CD_2) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(D_SHT_CHILD(P1).Rows(P2).Cells(C_CEL_TXT_SYUKA_SOKO).Value) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_SYUKA_DAY) & "," & _
                                    Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO) & "," & _
                                    "0"
                            Exit For
                        End If
                    Next
                    ''
                    D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                    ''
                    With D_SHT_CHILD(P1).Rows(P2)
                        If D_TBL.Rows.Count > 0 Then
                            .Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SYUKA_SOKO_NAME"), "")
                            .Cells(C_CEL_DSP_STOCK).Value = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("STOCK"), Nothing)
                        Else
                            .Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = ""
                            .Cells(C_CEL_DSP_STOCK).Value = Nothing
                        End If
                    End With
                Else
                    '倉庫に入力がない場合はクリアーする
                    With D_SHT_CHILD(P1).Rows(P2)
                        .Cells(C_CEL_DSP_SYUKA_SOKO_NAME).Value = ""
                        .Cells(C_CEL_DSP_STOCK).Value = Nothing
                    End With
                End If
                '
            End If
            'Call SUB_SHT_KEY_ADD(P1, D_SHT_CEL_IDX.CEL_TXT_SYUKA_SOKO)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub


#End Region

#End Region


End Class