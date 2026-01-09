Imports System.Windows.Forms

''' <summary>
''' 権限制御
''' </summary>
''' <remarks></remarks>
Public Class UTL_KEN

    ''' <summary>
    ''' 権限区分のセット
    ''' </summary>
    ''' <param name="P1">対象フォーム</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_USE_LVL(ByRef P1 As System.Windows.Forms.Form) As Boolean
        Dim D_RTN(3) As Boolean
        Dim D_PRG_NAME As String = String.Empty
        Dim D_FORM_NAME As String = String.Empty
        Dim D_FORM As Boolean = False
        '
        Dim D_SQL As String = ""
        Dim D_MNU_TBL As New DataTable
        Try
            '------------------------------------
            '対象プログラムID取得
            '------------------------------------
            D_PRG_NAME = P1.Name
            '
            '------------------------------------
            ' 権限データテーブル呼出
            '------------------------------------
            'SQLセット
            D_SQL = "EXECUTE SPC_SYS_USR_KENKBN " & Utl_COM.C_USR_LVL & "," & Utl_RDB.FNC_SQL_VAL(D_PRG_NAME)
            '
            'SQL発行
            D_MNU_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            '使用権限テーブルが存在しない場合はフォームを閉じる
            If D_MNU_TBL.Rows.Count = 0 Then
                D_FORM = True
                MessageBox.Show(String.Format("権限により{0}画面を非表示とします。", D_FORM_NAME), _
                                String.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information)
                P1.Hide()
                GoTo EXIT_FNC
            End If
            '
            '------------------------------------
            ' 各種データ設定
            '------------------------------------
            With D_MNU_TBL.Rows(0)
                D_RTN(0) = Utl_COM.FNC_CNV_NUL(.Item("USE_FLG"), False)
                D_RTN(1) = Utl_COM.FNC_CNV_NUL(.Item("ADD_FLG"), False)
                D_RTN(2) = Utl_COM.FNC_CNV_NUL(.Item("DELETE_FLG"), False)
                D_RTN(3) = Utl_COM.FNC_CNV_NUL(.Item("INQ_FLG"), False)
                '
                D_FORM_NAME = Utl_COM.FNC_CNV_NUL(.Item("PRG_NAME"), String.Empty)
            End With
            '
            '------------------------------------
            ' 使用権限の確認
            '------------------------------------
            If Not D_RTN(0) Then
                '使用権限がない場合は、フォームを閉じる
                D_FORM = True
                MessageBox.Show(String.Format("権限により{0}画面を非表示とします。", D_FORM_NAME), _
                                String.Empty, MessageBoxButtons.OK, MessageBoxIcon.Information)
                P1.Hide()
            End If
            '
            '------------------------------------
            ' 権限フラグにデータを格納
            '------------------------------------
            If TypeOf P1 Is Common.intKenKbn Then
                With CType(P1, Common.intKenKbn)
                    .USE_FLG = D_RTN(0)
                    .ADD_FLG = D_RTN(1)
                    .DEL_FLG = D_RTN(2)
                    .INQ_FLG = D_RTN(3)
                End With
            End If
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_FORM
    End Function

    ''' <summary>
    ''' ファンクションキーの設定
    ''' </summary>
    ''' <param name="P1">対象フォーム</param>
    ''' <param name="P2">対象フォームのファンクションキー</param>
    ''' <param name="P3">対象モード</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_SET_FNC_KEY(ByRef P1 As System.Windows.Forms.Form, _
                                           ByRef P2 As GrapeCity.Win.Bars.GcClassicFunctionKey,
                                           ByVal P3 As String) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_PRG_NAME As String = String.Empty
        Dim D_PRG_NAM_ID As String = String.Empty
        Dim D_FORM_NAME As String = String.Empty
        Try
            '------------------------------------
            ' 対象プログラムID/画面の種類の取得
            '------------------------------------
            ' プログラムIDの取得
            D_PRG_NAME = P1.Name
            '
            ' 画面種類の抽出(ID右から3番目の文字抽出を行う)
            D_PRG_NAM_ID = D_PRG_NAME.Substring(D_PRG_NAME.Length - 3, 1)
            '
            '------------------------------------
            ' ファンクションキーのセット
            '------------------------------------
            Call SUB_SET_FNC_KEY(P1, P2, P3, D_PRG_NAM_ID)
            '
            '------------------------------------
            ' 特殊なフォームの場合個別にセット
            '------------------------------------
            Select Case D_PRG_NAME
                '
                'Case "frm_CC_XXX_XXX"
                '
                Case Else
                    '
            End Select
            '
            D_RTN = True
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
    End Function

    ''' <summary>
    ''' ファンクションキーの基本設定
    ''' </summary>
    ''' <param name="P1">対象フォーム</param>
    ''' <param name="P2">対象フォームのファンクションキー</param>
    ''' <param name="P3">対象モード</param>
    ''' <param name="P4">対象フォームの画面種類ID</param>
    ''' <remarks></remarks>
    Private Shared Sub SUB_SET_FNC_KEY(ByRef P1 As System.Windows.Forms.Form, _
                                       ByRef P2 As GrapeCity.Win.Bars.GcClassicFunctionKey, _
                                       ByVal P3 As String, _
                                       ByVal P4 As String)
        Dim D_USE_FLG As Boolean
        Dim D_ADD_FLG As Boolean
        Dim D_DEL_FLG As Boolean
        Dim D_INQ_FLG As Boolean
        Try
            '------------------------------------
            ' 権限フラグにデータを格納
            '------------------------------------
            If TypeOf P1 Is Common.intKenKbn Then
                With CType(P1, Common.intKenKbn)
                    D_USE_FLG = .USE_FLG
                    D_ADD_FLG = .ADD_FLG
                    D_DEL_FLG = .DEL_FLG
                    D_INQ_FLG = .INQ_FLG
                End With
            End If
            '
            With P2.KeySets(0)
                '------------------------------------
                '画面の種類によって変更する
                '------------------------------------
                Select Case P4
                    Case "I"    '入力画面
                        If P3.Equals("A") Then
                            '------------------------------------
                            ' A:追加モードの場合
                            '------------------------------------
                            If .Item(1).Enabled Then .Item(1).Enabled = D_ADD_FLG '更新
                            If .Item(2).Enabled Then .Item(2).Enabled = D_DEL_FLG '削除
                            '
                            If .Item(8).Enabled Then .Item(8).Enabled = D_ADD_FLG '実行キー
                            '
                        ElseIf P3.Equals("U") Then
                            '------------------------------------
                            ' U:更新モードの場合
                            '------------------------------------
                            If .Item(0).Enabled Then .Item(0).Enabled = D_ADD_FLG '新規
                            If .Item(2).Enabled Then .Item(2).Enabled = D_DEL_FLG '削除
                            '
                            If .Item(8).Enabled Then .Item(8).Enabled = D_ADD_FLG '実行キー
                            '
                        ElseIf P3.Equals("D") Then
                            '------------------------------------
                            ' D:削除モードの場合
                            '------------------------------------
                            If .Item(0).Enabled Then .Item(0).Enabled = D_ADD_FLG '新規
                            If .Item(1).Enabled Then .Item(1).Enabled = D_ADD_FLG '更新
                            '
                            If .Item(8).Enabled Then .Item(8).Enabled = D_DEL_FLG '実行キー
                            '
                        ElseIf P3.Equals("M") Then
                            '------------------------------------
                            ' M:参照モードの場合
                            '------------------------------------
                            If .Item(0).Enabled Then .Item(0).Enabled = D_ADD_FLG '新規
                            If .Item(1).Enabled Then .Item(1).Enabled = D_ADD_FLG '更新
                            If .Item(2).Enabled Then .Item(2).Enabled = D_DEL_FLG '削除
                            '
                        End If
                    Case "F"    '参照画面
                        '
                    Case "R"    '更新画面
                        '
                End Select
            End With
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


End Class



