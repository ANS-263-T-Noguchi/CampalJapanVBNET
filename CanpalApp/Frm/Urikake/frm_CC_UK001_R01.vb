'****************************************************************************************************
'*
'* Summary         : 売上伝票発行
'*
'* Create Date     : 2016/08/22
'* Author          : ANS235
'*
'* Last Update     : 2016/09/09
'* Updater         : ANS235
'* Updated Contents: 1.条件項目ルート削除。出力対象項目追加
'*                   2.明細部のルート関連項目の非表示。売上項目追加（出荷指示を経由しない売上伝票の枚数）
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
''' 売上伝票発行
''' </summary>
''' <remarks></remarks>
Public Class frm_CC_UK001_R01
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

	' SHT01 セル定義
	Const SHT01_LBL_SELECT As String = "LBL_SELECT"
	Const SHT01_CHB_SELECT As String = "CHB_SELECT"
	Const SHT01_DSP_SYUKA_SOKO As String = "DSP_SYUKA_SOKO"
	Const SHT01_DSP_SYUKA_SOKO_NAME As String = "DSP_SYUKA_SOKO_NAME"

	' SHT02 セル定義
	'Const SHT02_DSP_NO As String = "DSP_NO"
	'Const SHT02_DSP_BATCH_NO As String = "DSP_BATCH_NO"
	Const SHT02_DSP_PRINT_DATE As String = "DSP_PRINT_DATE"
	Const SHT02_DSP_SYORI_DAY As String = "DSP_SYORI_DAY"
	Const SHT02_DSP_ROOT_NO As String = "DSP_ROOT_NO"
	Const SHT02_DSP_ROOT_NO_NAME As String = "DSP_ROOT_NO_NAME"
	Const SHT02_DSP_DEN_CNT_URIAGESYUKA As String = "DSP_DEN_CNT_URIAGESYUKA"
	Const SHT02_DSP_DEN_CNT_HIURIAGESYUKA As String = "DSP_DEN_CNT_HIURIAGESYUKA"
	Const SHT02_DSP_DEN_CNT_URIAGE As String = "DSP_DEN_CNT_URIAGE"
	Const SHT02_DSP_DEN_CNT_FURIKAE As String = "DSP_DEN_CNT_FURIKAE"
	Const SHT02_DSP_DEN_CNT_HENPIN As String = "DSP_DEN_CNT_HENPIN"
	Const SHT02_DSP_DEN_CNT_NEBIKINEMASI As String = "DSP_DEN_CNT_NEBIKINEMASI"
	Const SHT02_DSP_SAGYOSYA_CD As String = "DSP_SAGYOSYA_CD"
	Const SHT02_DSP_SAGYOSYA_NAME As String = "DSP_SAGYOSYA_NAME"

#End Region



#Region "Member Variable"

	Private Enum D_RCV_LST_IDX As Integer
		TXT_INPUT_TANCD
	End Enum

	Private Enum D_KEY_LST_IDX As Integer
		TXT_SYORI_DAY
		CMB_ROOT_NO
		TXT_JYUCYU_NO_FR
		TXT_JYUCYU_NO_TO
		TXT_IDO_SIJI_NO_FR
		TXT_IDO_SIJI_NO_TO
		SHT01
	End Enum
	'
	Private D_ERR As New Common.Utl_Err()
	Private D_SPC As String = ""
	Private D_SET As New DataSet
	Private D_RPT_TBL As New DataTable()

	''' <summary>
	''' プログラムID
	''' </summary>
	''' <remarks></remarks>
	Private D_PRG_ID As String = "frm_CC_UK001_R01"

	''' <summary>
	''' バージョン
	''' </summary>
	''' <remarks></remarks>
	Private D_PRG_VER As String = "Ver.2016.08.22"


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
	''' モード
	''' </summary>
	''' <remarks></remarks>
	Private D_MOD As String = ""

	''' <summary>
	''' キー保存
	''' </summary>
	''' <remarks></remarks>
	Private D_KEY As String() = Nothing

	''' <summary>
	''' 0:初回画面起動時 1:それ以外
	''' </summary>
	''' <remarks></remarks>
	Private S_FLG As Integer = 0


	' ''' <summary>
	' ''' data changed flag (if data registered or updated, return True)
	' ''' </summary>
	' ''' <remarks></remarks>
	'Private P_Changed As Boolean = False

	''' <summary>
	''' ラジオボタンvalue：出力対象
	''' </summary>
	''' <remarks></remarks>
	Private D_TGT_VAL_OUTPUT As Integer = 0

	''' <summary>
	''' 処理日
	''' </summary>
	''' <remarks></remarks>
	Dim D_S001_001 As Date?


	''' <summary>
	''' レポートプリンター情報
	''' </summary>
	''' <remarks></remarks>
	Private D_REP_PRT_INF As CLS_PRT_INF
#End Region

#Region "Constructor"

	''' <summary>
	''' Constructor
	''' </summary>
	''' <remarks></remarks>
	Public Sub New()
		Try
			'待機画面を表示
			Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_SCR_CAL)
			Utl_COM.P_FRM_WIT.show()
			InitializeComponent()
			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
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
			'
			Call FNC_PRG_INT()
			Call Utl_COM.AddCommonEvent(Me)
			'
			Me.ActiveControl = Me.TXT_SYORI_DAY
			'
			Call FNC_DAT_REF(0)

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
			TXT_SYORI_DAY.Focus()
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

	Private Sub FNC_KEY_FunctionKeyPress(ByVal sender As System.Object, ByVal e As GrapeCity.Win.Bars.FunctionKeyPressEventArgs) Handles FNC_KEY.FunctionKeyPress
		Dim D_CTL As System.Windows.Forms.Control = Nothing
		'
		Try
			'ファンクションキーに割り付けられた設定を無効化
			e.Handled = True
			'
			'キーチェンジイベント
			D_CTL = Me.ActiveControl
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

#End Region

#Region "Event Code (individual)"

	Private Sub TXT_Key_Leave(ByVal sender As Object, ByVal e As System.EventArgs)

		Try
			Select Case sender.name
				'Case TXT_INPUT_TANCD.Name
				'    Call SUB_REF_INPUT_TANCD()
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


	Private Sub Frm_LocationChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.LocationChanged
		Try
			If Not IsNothing(Me.ActiveControl) Then
				Utl_COM.P_FRM_LCN = Me.Location()
			End If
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

	Private Sub RBN_OUTPUT_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
		'
		Try
			'If RBN_OUTPUT_1.Checked Then
			'    D_TGT_VAL_OUTPUT = 1
			'ElseIf RBN_OUTPUT_2.Checked Then
			'    D_TGT_VAL_OUTPUT = 2
			'Else
			'    D_TGT_VAL_OUTPUT = 9
			'End If
			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

	''' <summary>
	''' 参照キーのコントロール:MultiRow以外
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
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
	''' <summary>
	''' 数値が変更されたら
	''' </summary>
	''' <param name="sender"></param>
	''' <param name="e"></param>
	''' <remarks></remarks>
	Private Sub Number_TextChanging(ByVal sender As Object, ByVal e As GrapeCity.Win.Editors.TextChangingEventArgs)
		Try
			If e.Result = "" Then
				sender.Clear()
				sender.Value = Nothing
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
					If Not TypeOf .Template.Row.Cells(D_CEL_IDX) Is GrapeCity.Win.MultiRow.HeaderCell Then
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
			If SHT01.CurrentCellPosition.IsEmpty Then
				Exit Sub
			End If
			Select Case e.CellName
				'Case C_CEL_TXT_ORDER_HIKI_TURN
				'    Call SUB_SHT_KEY_ADD(D_SHT_CEL_IDX.C_CEL_TXT_ORDER_HIKI_TURN, _
				'                         SHT01.Rows(e.RowIndex).Cells(C_CEL_TXT_ORDER_HIKI_TURN).Value)
				Case Else
					GoTo EXIT_SUB
					'----------------------------------------------------------------------------
			End Select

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
						'Case C_CEL_TXT_NYUKA_SOKO

						Case Else
							GoTo EXIT_SUB
					End Select
			End Select
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

	'    ''' <summary>
	'    ''' CellContent Click
	'    ''' </summary>
	'    ''' <remarks></remarks>
	'    Private Sub SHT01_CellContentDoubleClick(sender As Object, e As CellEventArgs) Handles SHT01.CellContentDoubleClick
	'        Dim D_Code As String = ""
	'        '
	'        Try
	'            'Call FNC_LST_RTN()
	'            Select Case e.CellName
	'                Case SHT01_LBL_SELECT
	'                    Dim L_SET_VAL As Integer = 0
	'                    If (SHT01.ColumnHeaders(0).Cells(e.CellName).Value = 1) Then
	'                        L_SET_VAL = 0
	'                    Else
	'                        L_SET_VAL = 1
	'                    End If
	'                    SHT01.ColumnHeaders(0).Cells(e.CellName).Value = L_SET_VAL
	'                    For D_ROW As Integer = 0 To SHT01.Rows.Count - 1
	'                        SHT01.Rows(D_ROW).Cells(SHT01_CHB_SELECT).Value = L_SET_VAL
	'                    Next
	'                Case Else

	'            End Select
	'            '
	'        Catch ex As Exception
	'            Call Common.Utl_COM.FNC_ERR_RTN(ex)
	'        End Try
	'        '
	'EXIT_SUB:
	'        Exit Sub
	'    End Sub

	Private Sub SHT01_CellClick(sender As Object, e As GrapeCity.Win.MultiRow.CellEventArgs) Handles SHT01.CellClick
		Dim D_Code As String = ""
		'
		Try
			'Call FNC_LST_RTN()
			Select Case e.CellName
				Case SHT01_LBL_SELECT
					Dim L_SET_VAL As Integer = 0
					If (SHT01.ColumnHeaders(0).Cells(e.CellName).Value = 1) Then
						L_SET_VAL = 0
					Else
						L_SET_VAL = 1
					End If
					SHT01.ColumnHeaders(0).Cells(e.CellName).Value = L_SET_VAL
					For D_ROW As Integer = 0 To SHT01.Rows.Count - 1
						SHT01.Rows(D_ROW).Cells(SHT01_CHB_SELECT).Value = L_SET_VAL
					Next
				Case Else

			End Select
			'
		Catch ex As Exception
			Call Common.Utl_COM.FNC_ERR_RTN(ex)
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub
	'Private Sub SHT01_CellEditedFormattedValueChanged(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEditedFormattedValueChangedEventArgs)
	'    Dim currntcell As Cell = SHT01.Rows(e.RowIndex).Cells(e.CellIndex)

	'    If e.Scope = CellScope.Row Then
	'        If TypeOf currntcell Is TextBoxCell Then
	'            Console.WriteLine("RowIndex:{0}, CellIndex:{1}, EditedFormattedValue: {2}", e.RowIndex, e.CellIndex, currntcell.EditedFormattedValue)
	'        End If
	'    End If
	'End Sub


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
	''' 検索ボタン制御
	''' </summary>
	''' <remarks></remarks>
	Private Sub SUB_BTN_CTL()
		Try
			'    '対象コントロール(SUB_DSP_LST参照)
			'    Select Case ActiveControl.Name
			'        Case Me.TXT_OPENO開始.Name, TXT_OPENO終了.Name, TXT_管理NO開始.Name, TXT_管理NO終了.Name
			'            FNC_KEY.KeySets(0).Item(3).Enabled = True
			'            '
			'        Case Else
			'            FNC_KEY.KeySets(0).Item(3).Enabled = False
			'    End Select
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' F1 処理
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_F01()
		Try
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
			'
			Call FNC_SCR_INT()
			'
			Call FNC_DAT_REF(0)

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
			'Utl_COM.FNC_SAV_PRT(Me)
			Call FNC_PRT_SEL()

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
			'出力
			Call FNC_CMD_RPT(4, 0)
			'
			Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
			'
            Call Common.UTL_PRT.SavePrintParameter(Me.D_REP_PRT_INF, Me.Name)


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
			'出力
			Call FNC_CMD_RPT(1, 1)
			'
			Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
			'
            Call UTL_PRT.SavePrintParameter(Me.D_REP_PRT_INF, Me.Name)
			'
			Call FNC_DAT_REF(0)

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
			''PDF保存
			'Call FNC_SAV_PDF()
			'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)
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
			''CSV保存
			'Call FNC_SAV_CSV()
			'Utl_COM.FNC_PRM_SAV(Me, 2, Me.Name, Me.D_PRG_VER)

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
			'終了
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
	''' プログラム初期化
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_PRG_INT()
		Try
			'
			Call Utl_Err.FNC_FID_INT()
			'
			ImeMode = System.Windows.Forms.ImeMode.Off
			'
			Call Ctl_MOD_IFO1.FNC_SET_IFO()
			'
			Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)

			'--------------------------------------------------------
			' 初期化設定
			'--------------------------------------------------------
			'Call Utl_COM.FNC_SCR_CLR(Me)
			'
			'--------------------------------------------------------
			'コンボボックス初期値設定
			'--------------------------------------------------------
			Call SUB_INT_CMB()
			'
			'--------------------------------------------------------
			'出荷倉庫一覧取得
			'--------------------------------------------------------
			Call SUB_SET_SOKO()
			'
			'--------------------------------------------------------
			'- 検索条件部クリア
			'--------------------------------------------------------
			Call FNC_SCR_INT()
			Call FNC_MRS_INT()
			'
			'--------------------------------------------------------
			'モードセット
			'--------------------------------------------------------
			Call FNC_SET_MOD("P")

			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)

		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

	''' <summary>
	''' イベントの削除
	''' </summary>
	''' <remarks></remarks>
	Private Sub SUB_RMV_EVT()
		'
		'RemoveHandler Me.TXT_INPUT_TANCD.Leave, AddressOf Me.TXT_Key_Leave
		'
		'RemoveHandler Me.RBN_OUTPUT_1.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
		'RemoveHandler Me.RBN_OUTPUT_2.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
		'RemoveHandler Me.RBN_OUTPUT_9.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
		'
	End Sub

	''' <summary>
	''' イベントの追加
	''' </summary>
	''' <remarks></remarks>
	Private Sub SUB_ADD_EVT()
		'
		SUB_RMV_EVT()
		'
		'AddHandler Me.TXT_INPUT_TANCD.Leave, AddressOf Me.TXT_Key_Leave
		'
		'AddHandler Me.RBN_OUTPUT_1.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
		'AddHandler Me.RBN_OUTPUT_2.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
		'AddHandler Me.RBN_OUTPUT_9.CheckedChanged, AddressOf Me.RBN_OUTPUT_CheckedChanged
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
			'--------------------------------------------------------
			' エラークリア
			'--------------------------------------------------------
			Call Utl_Err.FNC_FID_INT()
			STT_MSG.Panels(0).Width = 0
			STT_MSG.Panels(1).Text = ""
			'
			'--------------------------------------------------------
			'- 検索条件部クリア
			'--------------------------------------------------------
			Call FNC_LST_CLR()
			Call Utl_COM.FNC_TXT_CLR(Me)
			Call Utl_COM.FNC_TITLE(DSP_TITLE, Me.PRG_TITLE)
			'
			'CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
			'DSP_総件数.Text = Format(Nothing, "#,#")
			'DSP_PAGES.Text = ""
			''
			'If Val("" & CMB_表示件数.Text) = 0 Then
			'    CMB_表示件数.Text = Common.CNS_COM.C_FND_CNT
			'End If
			'
			'-------------------------------------------
			' 初期値セット
			'-------------------------------------------
			'
			''パラメータ前回値読込
			'Utl_COM.FNC_PRM_LOD(Me, 2, Me.Name, D_PRG_VER)
			'
			D_S001_001 = UTL_MST.FNC_REF_S001_001()
			'Me.TXT_SYORI_DAY.Value = UTL_MST.FNC_REF_M904_EIGYOBI(D_S001_001, 1)
			Me.TXT_SYORI_DAY.Value = D_S001_001
			Me.RBN_OUTPUT_1.Checked = True
			'プリンター情報
			'Me.TXT_PRINTER_NAME.Text = Utl_COM.FNC_LOD_PRT(Me)
			UTL_PRT.SetReportPrinterInfo(Me.D_REP_PRT_INF, New rpt_CC_UK001_R01)
			If UTL_PRT.LoadPrintParameter(Me.D_REP_PRT_INF, Me.Name) Then
				Me.TXT_PRINTER_NAME.Text = Me.D_REP_PRT_INF.PrinterName
			End If
			'
			'出荷倉庫一覧取得
			Call SUB_SET_SOKO()

			'
			''-------------------------------------------
			'' ラジオボタン初期化
			''-------------------------------------------
			''RBN_OUTPUT_1.Checked = True
			'D_TGT_VAL_OUTPUT = 1
			''
			'-------------------------------------------
			'
			'--------------------------------------------------------
			'キー変数の初期化
			'--------------------------------------------------------
			Call SUB_KEY_CLR()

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
	''' 画面初期化(MRS)
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_MRS_INT()
		Try
			'Call SUB_SHT_CLR(SHT01)
			'SHT01.RowCount = 0
			Call SUB_SHT_CLR(SHT02)
			SHT02.RowCount = 0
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
			'Me.CMB_ROOT_NO.IsSystemLibrary = True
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
	''' 処理モードセット
	''' </summary>
	''' <param name="P1">モード</param>
	''' <remarks></remarks>
	Private Sub FNC_SET_MOD(ByVal P1 As String)
		Try
			'
			Call Ctl_MOD_IFO1.FNC_SET_MOD("R")

			'----------------------------------------------
			'ファンクションキーの権限チェック
			'----------------------------------------------
			Call UTL_KEN.FNC_SET_FNC_KEY(Me, Me.FNC_KEY, Me.D_MOD)
			'----------------------------------------------
			'
			'フォーカス位置の初期化
			If P1 = "P" Then
				TXT_SYORI_DAY.Focus()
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
	''' プログラム終了
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_PRG_END()
		Try
			Call Utl_Err.FNC_ERR_INT()
			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
		'
EXIT_SUB:
		Exit Sub
	End Sub

	''' <summary>
	''' 画面入力値検査
	''' </summary>
	''' <param name="P1">モード</param>
	''' <returns>True:入力エラーなし / False:入力エラーあり</returns>
	''' <remarks></remarks>
	Private Function FNC_SCR_CHK(ByVal P1 As String) As Boolean
		Dim D_RTN As Boolean = True
		Dim D_CTL As System.Windows.Forms.Control = Nothing
		'Dim D_STS As Boolean = False
		'
		Try
			D_CTL = Me.ActiveControl
			Me.FNC_KEY.Focus()
			D_CTL.Focus()
			'------------------------------------------------------------------
			' エラー初期化
			'------------------------------------------------------------------
			STT_MSG.Panels(0).Width = 0
			STT_MSG.Panels(1).Text = ""
			Call Utl_Err.FNC_ERR_INT()
			'
			'------------------------------------------------------------------
			'入力チェック
			'------------------------------------------------------------------
			'
			If TXT_SYORI_DAY.Value Is Nothing Then
				Call Utl_Err.FNC_ERR_ADD(TXT_SYORI_DAY, LBL_SYORI_DAY, LBL_SYORI_DAY.Text & "を入力して下さい。")
				D_RTN = False
			End If
			'
			If P1 = "REF" Then
				Exit Try
			End If
			'
			If TXT_JYUCYU_NO_FR.Text.Replace("　", " ").Trim.Length > 0 AndAlso TXT_JYUCYU_NO_TO.Text.Replace("　", " ").Trim.Length = 0 Then
				TXT_JYUCYU_NO_TO.Text = TXT_JYUCYU_NO_FR.Text
			ElseIf TXT_JYUCYU_NO_FR.Text.Replace("　", " ").Trim.Length = 0 AndAlso TXT_JYUCYU_NO_TO.Text.Replace("　", " ").Trim.Length > 0 Then
				TXT_JYUCYU_NO_FR.Text = TXT_JYUCYU_NO_TO.Text
			End If
			'
			If TXT_IDO_SIJI_NO_FR.Text.Replace("　", " ").Trim.Length > 0 AndAlso TXT_IDO_SIJI_NO_TO.Text.Replace("　", " ").Trim.Length = 0 Then
				TXT_IDO_SIJI_NO_TO.Text = TXT_IDO_SIJI_NO_FR.Text
			ElseIf TXT_IDO_SIJI_NO_FR.Text.Replace("　", " ").Trim.Length = 0 AndAlso TXT_IDO_SIJI_NO_TO.Text.Replace("　", " ").Trim.Length > 0 Then
				TXT_IDO_SIJI_NO_FR.Text = TXT_IDO_SIJI_NO_TO.Text
			End If
			'
			'------------------------------------------------------------------
			'明細入力チェック
			'------------------------------------------------------------------
			'
			If SHT01.RowCount = 0 Then
				'------------------------------------------
				'明細がない場合
				'------------------------------------------
				Call Utl_Err.FNC_ERR_ADD(Nothing, Nothing, CNS_COM.C_MSG_SRC_NOT)
				D_RTN = False
			Else
				'------------------------------------------
				'明細がある場合
				'------------------------------------------
				D_RTN = False
				For D_IDX = 0 To SHT01.RowCount - 1 Step 1
					With SHT01.Rows(D_IDX)
						'一行でも明細の変更があったらチェック終了する。
						If Utl_COM.FNC_CNV_NUL(.Cells(SHT01_CHB_SELECT).Value, "0") = "1" Then
							D_RTN = True
							Exit For
						End If
					End With
				Next
				'
				'--------------------------------------
				'明細に入力ナシの場合
				'--------------------------------------
				If D_RTN = False Then
					Call Utl_Err.FNC_ERR_ADD(SHT01, Nothing, "出荷場所が選択されていません")
					D_RTN = False
				End If
			End If
			'
			If Me.TXT_PRINTER_NAME.Text = "" _
			OrElse UTL_PRT.CheckPrinter(Me.D_REP_PRT_INF.PrinterName) = False _
			Then
				Call Utl_Err.FNC_ERR_ADD(TXT_PRINTER_NAME, LBL_PRINTER_NAME, "有効なプリンターを設定して下さい")
				D_RTN = False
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
	''' データの取得
	''' </summary>
	''' <param name="P1">出力対象 0:テストデータ 1:通常データ</param>
	''' <remarks></remarks>
	Private Function FNC_GET_DAT(ByVal P1 As Integer) As DataSet
		Dim RTN_TBL As DataSet = Nothing
		Dim RNT_倉庫_CNT As Integer = 0
		Dim RNT_倉庫_SQL As String = ""
		'
        FNC_GET_DAT = Nothing
        Try
            '
            '
            '------------------------------------------------------------------
            ' SQL指定
            '------------------------------------------------------------------
            D_SQL = "SPC_CC_UK001_R01_RPT1" _
                    & "  " & Utl_COM.FNC_UPD_USR _
                    & "," & "'" & D_PRG_ID & "'"
            '
            Select Case P1
                Case 4
                    D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(0)
                Case Else
                    D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(P1)
            End Select
            D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(TXT_SYORI_DAY)
            'D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(CMB_ROOT_NO)
            D_SQL = D_SQL & ",NULL"
            If RBN_OUTPUT_1.Checked Then
                D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(1)
            Else
                D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(0)
            End If
            D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO_FR)
            D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(TXT_JYUCYU_NO_TO)
            D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO_FR)
            D_SQL = D_SQL & "," & Utl_RDB.FNC_SQL_VAL(TXT_IDO_SIJI_NO_TO)
            '
            '-----------------------------------------------------------------------------------
            '倉庫一覧
            '-----------------------------------------------------------------------------------
            For D_IDX = 0 To SHT01.RowCount - 1 Step 1
                With SHT01.Rows(D_IDX)
                    If Utl_COM.FNC_CNV_NUL(.Item(SHT01_CHB_SELECT).Value, False) Then
                        RNT_倉庫_SQL = RNT_倉庫_SQL & Utl_COM.FNC_CNV_NUL(.Cells(SHT01_DSP_SYUKA_SOKO).DisplayText, "").ToString & "|"
                        '
                        RNT_倉庫_CNT = RNT_倉庫_CNT + 1
                    End If
                    '
                End With
            Next
            '
            D_SQL &= "," & Utl_RDB.FNC_SQL_VAL(RNT_倉庫_CNT)
            D_SQL &= "," & Utl_RDB.FNC_SQL_VAL(RNT_倉庫_SQL)
            '
            '------------------------------------------------------------------
            ' データテーブル取得
            '------------------------------------------------------------------
            RTN_TBL = Utl_RDB.FNC_GET_DAT(D_SQL)
            If RTN_TBL.Tables.Count > 1 Then
                FNC_GET_DAT = RTN_TBL.Copy
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally

        End Try
EXIT_FUNCTION:
	End Function

	''' <summary>
	''' 項目参照
	''' </summary>
	''' <remarks></remarks>
	Private Sub SUB_DSP_LST()
		Dim D_FRM As Form = Nothing
		'
		Try
			STT_MSG.Panels(1).Text = ""
			Select Case ActiveControl.Name
				'Case TXT_INPUT_TANCD.Name
				'    'SYS_M202
				'    D_SQL = "EXECUTE SPC_SYS_M202_FND1 " & Common.Utl_COM.FNC_UPD_USR & ","
				'    D_FRM = New frm_SYS_M202_F01(D_RCV_LST_IDX.TXT_INPUT_TANCD, D_SQL, False, Me.Name)
				'    '
				Case Else
					STT_MSG.Panels(1).Text = CNS_COM.C_MSG_NOT_LST
					GoTo EXIT_SUB
			End Select
			'
			If Not IsNothing(D_FRM) Then
				'Me.Hide()
				D_FRM.ShowDialog(Me)
				D_FRM.Dispose()
				D_FRM = Nothing
				'Me.Show()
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
				Case D_RCV_LST_IDX.TXT_INPUT_TANCD
					'TXT_INPUT_TANCD.Text = Utl_COM.FNC_CNV_NUL(P2.Item("社員CD"), "")
					''
					'Call SUB_KEY_CLR()
					'Call SUB_REF_INPUT_TANCD()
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
	''' 実行
	''' </summary>
	''' <param name="P1">出力先 1:RPT 2:PDF 3:CSV 4:PRT</param>
	''' <param name="P2">出力対象 0:テストデータ 1:通常データ</param>
	''' <returns>True:成功 / False:失敗</returns>
	''' <remarks></remarks>
	Private Function FNC_CMD_EXE(ByVal P1 As Integer, ByVal P2 As Integer) As Boolean
		Dim D_RTN As Boolean = False
		Dim D_RTN_DS As New DataSet
		Dim D_MSG_RTN As DialogResult = DialogResult.No
		'
		Try
			'エラーチェック
			If Not FNC_SCR_CHK("RPT") Then
				STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
				Call Utl_Err.FNC_SHW_ERR(Me)
				GoTo EXIT_SUB
			End If
			'
			Dim D_JNL As UTL_RPT = Nothing
			'Dim D_RPT As GrapeCity.ActiveReports.SectionReport = Nothing
			Dim D_RPT(1) As GrapeCity.ActiveReports.SectionReport
			'
			'確認
			Select Case P1
				Case 1, 4
					D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_PRT_APT, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
				Case 2, 3
					D_MSG_RTN = MessageBox.Show(CNS_COM.C_MSG_SAV_PDF, "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
			End Select
			'
			If D_MSG_RTN.Equals(DialogResult.No) Then
				GoTo EXIT_SUB
			End If
			'
			'出力時のボタン制御
			FNC_KEY.Enabled = False
			'カーソル待機状態
			Cursor.Current = Cursors.WaitCursor
			'
			Call Utl_COM.P_FRM_WIT.FNC_SET_MSG(CNS_COM.C_MSG_OUT_DAT)
			Call Utl_COM.P_FRM_WIT.show()
			'
			D_RTN_DS = FNC_GET_DAT(P2)
			'
			'If D_RTN_DS.Tables(0).Rows.Count > 0 Then
			'	D_RPT = New rpt_CC_UK001_R01()
			'	'
			'	'Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(Me)
			'	'If D_PRT <> "" Then
			'	'	D_RPT.Document.Printer.PrinterName = D_PRT
			'	'End If
			'	Call UTL_PRT.SetReport(D_RPT, D_REP_PRT_INF)
			'	'
			'	Select Case P1
			'		Case 1
			'			Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RTN_DS.Tables(0), Me.DSP_TITLE.Text & " プレビュー")
			'		Case 4
			'			Call UTL_RPT.FNC_SET_RPT(D_RPT, D_RTN_DS.Tables(0), 1)
			'		'Case 2
			'		'	Call UTL_RPT.FNC_SAV_PDF(D_RPT, D_RPT_TBL, Me.DSP_TITLE.Text)
			'		'Case 3
			'		'    Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text)
			'	End Select
			'	'
			'	D_RTN = True
			'	'
			'Else
			'	Call Utl_COM.P_FRM_WIT.Hide()
			'	MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
			'End If
			'
			If D_RTN_DS.Tables.Count >= 2 _
			AndAlso ( _
				D_RTN_DS.Tables(0).Rows.Count > 0 _
				OrElse D_RTN_DS.Tables(1).Rows.Count > 0 _
			) _
			Then
				For intCnt As Integer = 0 To 1 Step 1
					If D_RTN_DS.Tables(intCnt).Rows.Count > 0 Then
						'
						Dim strMsg As String = ""
						Select Case intCnt
							Case 0
								strMsg = "伝票(黒)を設定してください。"
							Case 1
								strMsg = "伝票(赤)を設定してください。"
							Case Else
								strMsg = "用紙を設定してください。"
						End Select
						MessageBox.Show(strMsg, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
						'
						D_RPT(intCnt) = New rpt_CC_UK001_R01()
						'
						If UTL_PRT.LoadPrintParameter(Me.D_REP_PRT_INF, Me.Name) Then
							Me.TXT_PRINTER_NAME.Text = Me.D_REP_PRT_INF.PrinterName
						End If
						Call UTL_PRT.SetReport(D_RPT(intCnt), D_REP_PRT_INF)
						'
						Select Case P1
							Case 1
								'Call UTL_RPT.FNC_SET_RPT(D_RPT(intCnt), D_RTN_DS.Tables(intCnt), Me.DSP_TITLE.Text & " プレビュー")
								Dim strTitle As String = ""
								'
								If Val(TXT_JYUCYU_NO_FR.Text) > 0 AndAlso Val(TXT_JYUCYU_NO_TO.Text) > 0 Then
									If Val(TXT_JYUCYU_NO_FR.Text) <> Val(TXT_JYUCYU_NO_TO.Text) Then
										strTitle = "_受注番号_" & TXT_JYUCYU_NO_FR.Text & "-" & TXT_JYUCYU_NO_TO.Text
									Else
										strTitle = "_受注番号_" & TXT_JYUCYU_NO_FR.Text
									End If
								End If
								'
								If Val(TXT_IDO_SIJI_NO_FR.Text) > 0 AndAlso Val(TXT_IDO_SIJI_NO_TO.Text) > 0 Then
									If Val(TXT_IDO_SIJI_NO_FR.Text) <> Val(TXT_IDO_SIJI_NO_TO.Text) Then
										strTitle = strTitle & "_移動指示番号_" & TXT_IDO_SIJI_NO_FR.Text & "-" & TXT_IDO_SIJI_NO_TO.Text
									Else
										strTitle = strTitle & "_移動指示番号_" & TXT_IDO_SIJI_NO_FR.Text
									End If
								End If
								'
								If strTitle = "" AndAlso TXT_SYORI_DAY.Value IsNot Nothing Then
									strTitle = "_処理日_" & Me.TXT_SYORI_DAY.Value.Value.ToString("yyyyMMdd")
								End If
								'
								strTitle = Me.DSP_TITLE.Text & strTitle
								Select Case intCnt
									Case 0
										strTitle = strTitle & "_黒"
									Case 1
										strTitle = strTitle & "_赤"
									Case Else
								End Select
								'
								Call UTL_RPT.FNC_SET_RPT(D_RPT(intCnt), D_RTN_DS.Tables(intCnt), strTitle)
							Case 4
								Call UTL_RPT.FNC_SET_RPT(D_RPT(intCnt), D_RTN_DS.Tables(intCnt), 1)
							'Case 2
							'	Call UTL_RPT.FNC_SAV_PDF(D_RPT(intCnt), D_RPT_TBL, Me.DSP_TITLE.Text)
							'Case 3
							'    Call UTL_RPT.FNC_SAV_CSV(D_SQL, D_RPT_TBL, Me.DSP_TITLE.Text)
						End Select
						'
						D_RTN = True
						'
					'Else
					'	Call Utl_COM.P_FRM_WIT.Hide()
					'	MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
					End If
				Next
			Else
				Call Utl_COM.P_FRM_WIT.Hide()
				MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
			End If
			'
		Catch ex As Exception
			D_RTN = False
			Call Utl_COM.FNC_ERR_RTN(ex)
			'
		Finally
			'出力時のボタン制御とカーソルをデフォルトに
			Me.Cursor = Cursors.Default
			Me.FNC_KEY.Enabled = True
			'
			Call Utl_COM.P_FRM_WIT.Hide()
			'

			'
			D_RTN_DS.Clear()
			D_RTN_DS.Dispose()
			D_RTN_DS = Nothing
		End Try
		'
EXIT_SUB:
		Return D_RTN
		Exit Function
	End Function

	''' <summary>
	''' レポート出力
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_CMD_RPT(ByVal P1 As Integer, ByVal P2 As Integer)
		Call FNC_CMD_EXE(P1, P2)
EXIT_SUB:
		Exit Sub
	End Sub

	''' <summary>
	''' PDF保存
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_SAV_PDF()
		Call FNC_CMD_EXE(2, 1)
EXIT_SUB:
		Exit Sub
	End Sub

	''' <summary>
	''' CSV保存
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_SAV_CSV()
		Call FNC_CMD_EXE(3, 1)
EXIT_SUB:
		Exit Sub
	End Sub

#End Region



#Region "DataSet"

	''' <summary>
	''' DATA 参照
	''' </summary>
	''' <remarks></remarks>
	Private Sub FNC_DAT_REF(ByVal P1 As Integer)
		Dim D_DAT_CNT As Integer = 0 'データ件数
		Dim RTN_DS As New DataSet
		Try

			Call SUB_RMV_EVT()

			'------------------------------------------------------------------
			' エラーチェック
			'------------------------------------------------------------------
			If Not FNC_SCR_CHK("REF") Then
				STT_MSG.Panels(0).Width = CNS_COM.C_ERR_WID
				Call Utl_Err.FNC_SHW_ERR(Me)
				GoTo EXIT_SUB
			End If
			'
			Call Common.Utl_COM.P_FRM_WIT.FNC_SET_MSG(Common.CNS_COM.C_MSG_FND_DAT)
			Call Common.Utl_COM.P_FRM_WIT.show()
			'
			D_SQL = FNC_CMD_SQL(P1)
			'
			RTN_DS = Utl_RDB.FNC_GET_DAT(D_SQL)
			D_DAT_CNT = RTN_DS.Tables.Count
			''
			'If RTN_DS.Tables(0).Rows.Count > 0 Then
			'	'
			'	'If P1 = 0 Then 'F9:実行
			'	'    TXT_PAGE.Text = 1
			'	'    TXT_mPAGE.Text = Int((D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数") / D_CNT) + 0.9999)
			'	'    '
			'	'ElseIf P1 = 1 Then 'F6:前ページ 
			'	'    TXT_PAGE.Text = TXT_PAGE.Text - 1
			'	'    '
			'	'ElseIf P1 = 2 Then 'F7:次ページ
			'	'    TXT_PAGE.Text = TXT_PAGE.Text + 1
			'	'    '
			'	'ElseIf P1 = 3 Then 'F5:先頭ページ
			'	'    TXT_PAGE.Text = 1
			'	'    '
			'	'ElseIf P1 = 4 Then 'F8:最終ページ
			'	'    TXT_PAGE.Text = TXT_mPAGE.Text
			'	'    '
			'	'End If
			'	''
			'	'DSP_PAGES.Text = TXT_PAGE.Text & "/" & TXT_mPAGE.Text
			'	'DSP_総件数.Text = Format(D_DAT_TBL.Tables(1).Rows(0).Item("_sys_件数"), "#,#")
			'	'
			'Else '該当データなし
			'	'TXT_PAGE.Text = 0
			'	'TXT_mPAGE.Text = 0
			'	'DSP_PAGES.Text = ""
			'	'DSP_総件数.Text = ""
			'	''
			'End If
			'
			If D_DAT_CNT <> 0 Then
				Call FNC_LST_SET(RTN_DS)
				'
			Else
				Call FNC_LST_NOT()
			End If
			'
			'KEYを保存
			Call SUB_KEY_ADD(0, Me.TXT_SYORI_DAY.Text)
			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
			If Not D_TBL Is Nothing Then
				D_TBL.Clear()
			End If
		Finally
			SHT01.ResumeLayout()
			Call Common.Utl_COM.P_FRM_WIT.Hide()
			'
			Call SUB_ADD_EVT()
			'
			RTN_DS.Clear()
			RTN_DS.Dispose()
			RTN_DS = Nothing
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
			'If P1 = 0 Then 'F9:実行
			'    D_NUM = 0
			'    D_CNT = Val("" & CMB_表示件数.Text)
			'    '
			'ElseIf P1 = 1 Then 'F6:前ページ
			'    '
			'    If TXT_PAGE.Text - 1 = 0 Then
			'        D_NUM = 1
			'        '
			'    Else
			'        D_NUM = D_CNT * (TXT_PAGE.Text - 1) - (D_CNT - 1)
			'        '
			'    End If
			'    '
			'ElseIf P1 = 2 Then 'F7:次ページ
			'    '
			'    If TXT_PAGE.Text + 1 > TXT_mPAGE.Text Then
			'        D_NUM = TXT_mPAGE.Text
			'        '
			'    Else
			'        D_NUM = D_CNT * TXT_PAGE.Text + 1
			'        '
			'    End If
			'    '
			'ElseIf P1 = 3 Then 'F5:先頭ページ
			'    D_NUM = 1
			'    '
			'ElseIf P1 = 4 Then 'F8:最終ページ
			'    D_NUM = D_CNT * TXT_mPAGE.Text - D_CNT + 1
			'    '
			'ElseIf P1 = 9 Then 'F11:CSV出力
			'    D_NUM = 0
			'    '
			'End If
			'
			'--------------------------------------------------------
			' SQL設定
			'--------------------------------------------------------
			'
			D_SQL = "SPC_CC_UK001_R01_FND01" _
					& "  " & Utl_COM.FNC_UPD_USR _
					& "," & "'" & D_PRG_ID & "'"
			'D_SQL = D_SQL & Common.Utl_RDB.FNC_SQL_VAL(TXT_SYORI_DAY)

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
	''' <param name="P1"></param>
	''' <remarks></remarks>
	Private Sub FNC_LST_SET(ByRef P1 As DataSet)
		Try
			Dim D_IDX As Integer = 0

			'LBL_LST_MSG.ForeColor = Common.CNS_COM.C_LST_GET_CLR
			'
			'Call Common.Utl_COM.FNC_CNF_LST(D_DAT_TBL.Tables(0), LST_VIW) 'リスト設定
			'
			'LBL_LST_MSG.Text = Common.CNS_COM.C_MSG_SRC_RST & CStr(D_DAT_TBL.Tables(0).Rows.Count) & " 件"
			'
			'
			SHT02.SuspendLayout()
			'
			Call FNC_MRS_INT()
			SHT02.RowCount = P1.Tables(0).Rows.Count
			For D_IDX = 0 To P1.Tables(0).Rows.Count - 1 Step 1
				With P1.Tables(0).Rows(D_IDX)
					'SHT02.Rows(D_IDX).Cells("DSP_NO").Value = D_IDX + 1
					'SHT02.Rows(D_IDX).Cells("DSP_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("NO"), "")
					'SHT02.Rows(D_IDX).Cells("DSP_BATCHNO").Value = Utl_COM.FNC_CNV_NUL(.Item("BATCH_NO"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_PRINT_DATE").Value = Utl_COM.FNC_CNV_NUL(.Item("PRINT_DATE"), "")
					SHT02.Rows(D_IDX).Cells("DSP_SYORI_DAY").Value = Utl_COM.FNC_CNV_NUL(.Item("SYORI_DAY"), "")
					'SHT02.Rows(D_IDX).Cells("DSP_ROOT_NO").Value = Utl_COM.FNC_CNV_NUL(.Item("ROOT_NO"), 0)
					'SHT02.Rows(D_IDX).Cells("DSP_ROOT_NO_NAME").Value = Utl_COM.FNC_CNV_NUL(.Item("ROOT_NO_NAME"), "")
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_URIAGESYUKA").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_URIAGESYUKA"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_HIURIAGESYUKA").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_HIURIAGESYUKA"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_URIAGE").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_URIAGE"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_FURIKAE").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_FURIKAE"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_HENPIN").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_HENPIN"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_DEN_CNT_NEBIKINEMASI").Value = Utl_COM.FNC_CNV_NUL(.Item("DEN_CNT_NEBIKINEMASI"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_SAGYOSYA_CD").Value = Utl_COM.FNC_CNV_NUL(.Item("SAGYOSYA_CD"), 0)
					SHT02.Rows(D_IDX).Cells("DSP_SAGYOSYA_NAME").Value = Utl_COM.FNC_CNV_NUL(.Item("SAGYOSYA_NAME"), "")
				End With
			Next
			'
			Common.Utl_COM.FNC_PRM_SAV(Me, 1, Name & "_" & Name, D_PRG_VER)
			'
		Catch ex As Exception
			Call Common.Utl_COM.FNC_ERR_RTN(ex)
		Finally
			SHT02.ResumeLayout()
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
			SHT02.SuspendLayout()

			Call FNC_MRS_INT()

			Me.TXT_SYORI_DAY.Focus()
			'
		Catch ex As Exception
			Call Common.Utl_COM.FNC_ERR_RTN(ex)
			'
		Finally
			SHT02.ResumeLayout()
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
			SHT02.SuspendLayout()

			Call FNC_MRS_INT()
			'D_DAT_TBL.Clear()
			'
		Catch ex As Exception
			Call Common.Utl_COM.FNC_ERR_RTN(ex)
			'
		Finally
			SHT02.ResumeLayout()
		End Try
		'
EXIT_SUB:
		Exit Sub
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
		ReDim D_KEY(System.Enum.GetNames(GetType(D_KEY_LST_IDX)).Length - 1)
		For D_IDX = 0 To System.Enum.GetNames(GetType(D_KEY_LST_IDX)).Length - 1 Step 1
			D_KEY(D_IDX) = ""
		Next
		'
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

#Region "処理日参照"
	''' <summary>
	''' コントロールマスタ（本日処理日）参照
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function FNC_REF_S001_001() As Date?
		Dim D_RTN As Date?
		'
		Try
			Dim D_STS As String = ""
			'
			'----------------------------------------------
			'コントロールマスタから取得
			'----------------------------------------------
			D_STS = UTL_MST.FNC_REF_S001("001")
			'
			If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
				D_RTN = Nothing
			Else
				D_RTN = CDate(D_STS)
			End If
			'
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
EXIT_FNC:
		Return D_RTN
		Exit Function
	End Function

#End Region


#Region "倉庫一覧取得"
	Private Sub SUB_SET_SOKO()
		Dim RTN_DS As New DataSet
		Dim RTN_TBL As New DataTable
		Dim RTN_SQL As String = ""

		Try
			SHT01.SuspendLayout()
			'-----------------------------------------------------------------------------------
			'
			RTN_SQL = "[SPC_CC_F101_I01] "
			RTN_DS = Utl_RDB.FNC_GET_DAT(RTN_SQL)
			RTN_TBL = RTN_DS.Tables(0)

			SHT01.RowCount = RTN_TBL.Rows.Count
			SHT01.ColumnHeaders(0).Cells("LBL_SELECT").Value = 1
			'-----------------------------------------------------------------------------------
			'- 明細：
			'-----------------------------------------------------------------------------------
			For D_IDX = 0 To RTN_TBL.Rows.Count - 1 Step 1
				With SHT01.Rows(D_IDX)
					.Cells(SHT01_CHB_SELECT).Value = 1
					.Cells(SHT01_DSP_SYUKA_SOKO).Value = RTN_TBL.Rows(D_IDX)("STOCK_BACD")
					.Cells(SHT01_DSP_SYUKA_SOKO_NAME).Value = RTN_TBL.Rows(D_IDX)("NAME")
				End With
			Next
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		Finally
			SHT01.ResumeLayout()
			'
			RTN_TBL.Clear()
			RTN_TBL.Dispose()
			RTN_TBL = Nothing
			'
			RTN_DS.Clear()
			RTN_DS.Dispose()
			RTN_DS = Nothing
		End Try

		'
	End Sub

#End Region

#Region "プリンター"
	''' <summary>
	''' プリンター選択
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function FNC_PRT_SEL() As Boolean
		Dim D_RTN As Boolean = False
		'
		Try
			'
			If UTL_PRT.DisplayPrinter(Me.D_REP_PRT_INF) Then
				Me.TXT_PRINTER_NAME.Text = Me.D_REP_PRT_INF.PrinterName
				'
				Call UTL_PRT.SavePrintParameter(Me.D_REP_PRT_INF, Me.Name)
			End If
			'
			D_RTN = True
		Catch ex As Exception
			Call Utl_COM.FNC_ERR_RTN(ex)
		End Try
EXIT_FNC:
		Return D_RTN
		Exit Function
	End Function

#End Region

End Class