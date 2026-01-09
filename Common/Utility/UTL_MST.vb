Imports System.Windows.Forms
Imports GrapeCity.Win.Editors
Imports GrapeCity.Win.MultiRow

''' <summary>
''' マスター参照
''' </summary>
''' <remarks></remarks>
Public Class UTL_MST


#Region " Member Variable "



#End Region

#Region "public Function"

#Region " M005 : 仕入先マスタ"
    ''' <summary>
    ''' 項目参照(対象項目名：仕入先マスタ(M005))
    ''' </summary>
    ''' <param name="P1">コントロール（仕入先CD）</param>
    ''' <param name="P2">コントロール（仕入先名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_REF_M005( _
        ByRef P1 As EditBase, _
        ByRef P2 As EditBase, _
        Optional ByVal OP1 As String = "", _
        Optional ByVal OP2 As Boolean = False _
       )
        Call FNC_REF_M005(P1, P2, OP1)

    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：仕入先マスタ(M005))
    ''' </summary>
    ''' <param name="P1">コントロール（仕入先CD）</param>
    ''' <param name="P2">コントロール（仕入先名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M005( _
            ByRef P1 As EditBase, _
            ByRef P2 As EditBase, _
            Optional ByVal OP1 As String = "", _
            Optional ByVal OP2 As Boolean = False _
           ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M005_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        IIf(OP2, 1, 0)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_TBL = FNC_REF_MST(P1, P2, D_SQL)
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " M010 : 倉庫マスタ"
    ''' <summary>
    ''' 項目参照(対象項目名：倉庫マスタ(M010))
    ''' </summary>
    ''' <param name="P1">コントロール（倉庫場所CD）</param>
    ''' <param name="P2">コントロール（倉庫名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_REF_M010( _
            ByRef P1 As EditBase, _
            ByRef P2 As EditBase, _
            Optional ByVal OP1 As String = "", _
            Optional ByVal OP2 As Boolean = False)
        Call FNC_REF_M010(P1, P2, OP1)
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：倉庫マスタ(M010))
    ''' </summary>
    ''' <param name="P1">コントロール（倉庫場所CD）</param>
    ''' <param name="P2">コントロール（倉庫名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M010( _
            ByRef P1 As EditBase, _
            ByRef P2 As EditBase, _
            Optional ByVal OP1 As String = "", _
            Optional ByVal OP2 As Boolean = False) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M010_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        IIf(OP2, 1, 0)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_TBL = FNC_REF_MST(P1, P2, D_SQL)
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " M101 : 商品マスタ"

    ''' <summary>
    ''' 項目参照(対象項目名：商品マスタ)
    ''' </summary>
    ''' <param name="P1">コントロール（商品CD）</param>
    ''' <param name="P2">コントロール（サイズ）</param>
    ''' <param name="P3">コントロール（色）</param>
    ''' <param name="P4">コントロール（商品名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_REF_M101( _
        ByRef P1 As EditBase, _
        ByRef P2 As EditBase, _
        ByRef P3 As EditBase, _
        ByRef P4 As EditBase, _
        Optional ByVal OP1 As String = "", _
        Optional ByVal OP2 As Boolean = False _
        )
        Call FNC_REF_M101(P1, P2, P3, P4, OP1, OP2)
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：商品マスタ)
    ''' </summary>
    ''' <param name="P1">コントロール（商品CD）</param>
    ''' <param name="P2">コントロール（サイズ）</param>
    ''' <param name="P3">コントロール（色）</param>
    ''' <param name="P4">コントロール（商品名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M101( _
        ByRef P1 As EditBase, _
        ByRef P2 As EditBase, _
        ByRef P3 As EditBase, _
        ByRef P4 As EditBase, _
        Optional ByVal OP1 As String = "", _
        Optional ByVal OP2 As Boolean = False _
        ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M101_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P2) & "," & _
                        Utl_RDB.FNC_SQL_VAL(P3) & "," & _
                        IIf(OP2, 1, 0)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_TBL = FNC_REF_MST(P1, P4, D_SQL)
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region


#Region " M110 : 商品区分マスタ"
    ''' <summary>
    ''' 項目参照(対象項目名：商品区分マスタ(M110))
    ''' </summary>
    ''' <param name="P1">コントロール（商品区分CD）</param>
    ''' <param name="P2">コントロール（商品区分名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_REF_M110( _
            ByRef P1 As EditBase, _
            ByRef P2 As EditBase, _
            Optional ByVal OP1 As String = "", _
            Optional ByVal OP2 As Boolean = False)
        Call FNC_REF_M110(P1, P2, OP1)
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：商品区分マスタ(M110))
    ''' </summary>
    ''' <param name="P1">コントロール（商品区分CD）</param>
    ''' <param name="P2">コントロール（商品区分名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <param name="OP2">T:削除データを含む / F:削除データを含まない</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M110( _
            ByRef P1 As EditBase, _
            ByRef P2 As EditBase, _
            Optional ByVal OP1 As String = "", _
            Optional ByVal OP2 As Boolean = False) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M110_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        IIf(OP2, 1, 0)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_TBL = FNC_REF_MST(P1, P2, D_SQL)
            If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then D_RTN = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " SYS_M202 : 社員マスタ"

    ''' <summary>
    ''' 項目参照(対象項目名：社員マスタ(SYS_M202))
    ''' </summary>
    ''' <param name="P1">コントロール（仕入先CD）</param>
    ''' <param name="P2">コントロール（仕入先名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_REF_SYS_M202( _
            ByRef P1 As GrapeCity.Win.Editors.EditBase, _
            ByRef P2 As GrapeCity.Win.Editors.EditBase, _
            Optional ByVal OP1 As String = "" _
           )
        Call FNC_REF_SYS_M202(P1, P2, OP1)
    End Sub

    ''' <summary>
    ''' 項目参照(対象項目名：社員マスタ(SYS_M202))
    ''' </summary>
    ''' <param name="P1">コントロール（仕入先CD）</param>
    ''' <param name="P2">コントロール（仕入先名）</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_SYS_M202( _
            ByRef P1 As GrapeCity.Win.Editors.EditBase, _
            ByRef P2 As GrapeCity.Win.Editors.EditBase, _
            Optional ByVal OP1 As String = "" _
           ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_SYS_M202_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            If P1.Text.Trim() = "" OrElse Val(P1.Text.Trim()) = 0 Then
                If Not IsNothing(P2) Then P2.Text = ""
                D_RTN = True
            Else
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                '----------------------------------------------
                ' 名称表示
                '----------------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    If Not IsNothing(P2) Then P2.Text = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("SHAINNA"), "")
                    D_RTN = True
                Else
                    '存在しない場合
                    If Not IsNothing(P2) Then P2.Text = ""
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " CC_M903 : 郵便番号マスタ参照"

    ''' <summary>
    ''' 郵便番号(対象項目名：住所(CC_M903))
    ''' </summary>
    ''' <param name="P1">郵便番号</param>
    ''' <param name="P2">住所</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <returns>存在可否</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M903_ADRS( _
            ByRef P1 As String, _
            ByRef P2 As String, _
            Optional ByVal OP1 As String = "" _
            ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M903_INQ1 " & Utl_RDB.FNC_SQL_VAL(P1)
                '
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            If P1.Trim = "" Then
                P2 = ""
                D_RTN = True
            Else
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                '----------------------------------------------
                ' 住所を取得
                '----------------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    P1 = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ZIP_CD"), "")
                    P2 = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("ADRS"), "")
                    '
                    D_RTN = True
                Else
                    P2 = ""
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " CC_M904 : カレンダマスタ参照"

#Region "営業日参照"

    ''' <summary>
    ''' 営業日(対象項目名：カレンダマスタ(CC_M904))
    ''' </summary>
    ''' <param name="P1">基準日</param>
    ''' <param name="P2">加算日数</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <returns>営業日</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_M904_EIGYOBI( _
            ByRef P1 As Date?, _
            ByRef P2 As Integer?, _
            Optional ByVal OP1 As String = "" _
            ) As Date?
        Dim D_RTN As Date = Nothing
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M904_INQ2 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1) & "," & _
                        Utl_RDB.FNC_SQL_VAL(Val(Utl_COM.FNC_CNV_NUL(P2, 0)))
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            If IsNothing(P1) Then
                D_RTN = Nothing
            Else
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                '----------------------------------------------
                ' 戻り値（営業日）を取得
                '----------------------------------------------
                If Utl_RDB.FNC_CHK_DAT(D_TBL, True) Then
                    D_RTN = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("EIGYOBI"), Nothing)
                Else
                    D_RTN = Nothing
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region "営業日のチェック"

    ''' <summary>
    ''' 営業日のチェック
    ''' </summary>
    ''' <param name="P1">日付コントロール(GcDate)</param>
    ''' <param name="OP1">対象コントロール名(未入力の場合、「値」)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CHK_EIG_DAY( _
           ByRef P1 As GcDate, _
           Optional ByVal OP1 As String = "" _
           )
        Dim D_RTN As Boolean = False
        Dim D_MSG As String = ""
        Try
            '----------------------------------------------
            ' 未入力の場合はチェックしない
            '----------------------------------------------
            If IsNothing(P1) Then
                D_RTN = True
                GoTo EXIT_FNC
            End If
            If IsNothing(Utl_COM.FNC_CNV_NUL(P1.Value, Nothing)) Then
                D_RTN = True
                GoTo EXIT_FNC
            End If
            '
            '----------------------------------------------
            ' メッセージの設定 
            '----------------------------------------------
            If OP1 = "" Then OP1 = "値"
            D_MSG = "入力された" & OP1 & "は、営業日ではありません。"
            '
            '----------------------------------------------
            ' 営業日チェックを実施
            '----------------------------------------------
            If FNC_CHK_M904_EIGYO(P1.Value) Then
                '----------------------------------------------
                ' 営業日の場合
                '----------------------------------------------
                D_RTN = True
            Else
                '----------------------------------------------
                ' 営業日でない場合はエラー表示
                '----------------------------------------------
                '
                'メッセージボックスを表示
                MessageBox.Show(D_MSG, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                '
                'オブジェクトがある場合、フォーカスする
                If Not IsNothing(P1) Then
                    P1.Focus() : P1.SelectAll()
                End If
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 営業日のチェック
    ''' </summary>
    ''' <param name="P1"></param>
    ''' <param name="P2"></param>
    ''' <param name="P3"></param>
    ''' <param name="OP1">対象コントロール名(未入力の場合、「値」)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CHK_EIG_DAY( _
           ByRef P1 As GcMultiRow, _
           ByVal P2 As Integer, _
           ByVal P3 As String, _
           Optional ByVal OP1 As String = "" _
           )
        Dim D_RTN As Boolean = False
        Dim D_MSG As String = ""
        Dim D_DTE As Date?
        Try
            'コントロール存在チェック
            If IsNothing(P1) Then
                D_RTN = True
                GoTo EXIT_FNC
            End If

            '日付項目を取得
            D_DTE = Utl_COM.FNC_CNV_NUL(P1.Rows(P2).Cells(P3).Value, Nothing)

            '----------------------------------------------
            ' 未入力の場合はチェックしない
            '----------------------------------------------
            If IsNothing(D_DTE) Then
                D_RTN = True
                GoTo EXIT_FNC
            End If
            '
            '----------------------------------------------
            ' メッセージの設定 
            '----------------------------------------------
            If OP1 = "" Then OP1 = "値"
            D_MSG = "入力された" & OP1 & "は、営業日ではありません。"
            '
            '----------------------------------------------
            ' 営業日チェックを実施
            '----------------------------------------------
            If FNC_CHK_M904_EIGYO(D_DTE) Then
                '----------------------------------------------
                ' 営業日の場合
                '----------------------------------------------
                D_RTN = True
            Else
                '----------------------------------------------
                ' 営業日でない場合はエラー表示
                '----------------------------------------------
                'メッセージボックスを表示
                MessageBox.Show(D_MSG, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                '
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 営業日チェック(対象項目名：カレンダマスタ(CC_M904))
    ''' </summary>
    ''' <param name="P1">基準日</param>
    ''' <param name="OP1">SQL(未入力の場合デフォルト)</param>
    ''' <returns>営業日</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CHK_M904_EIGYO( _
            ByRef P1 As Date?, _
            Optional ByVal OP1 As String = "" _
            ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_SQL As String = ""
        Dim D_TBL As New DataTable
        Try
            '----------------------------------------------
            ' SQLの設定
            '----------------------------------------------
            If Not OP1.Equals("") Then
                D_SQL = OP1
            Else
                D_SQL = "SPC_CC_M904_INQ3 " & _
                        Utl_COM.FNC_UPD_USR & "," & _
                        Utl_RDB.FNC_SQL_VAL(P1)
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            End If
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            If IsNothing(P1) Then
                D_RTN = Nothing
            Else
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                '
                '----------------------------------------------
                ' 休日でない場合、1行存在する
                '----------------------------------------------
                If D_TBL.Rows.Count > 0 Then
                    D_RTN = True
                End If
                '
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

#End Region

#End Region

#Region " 項目参照 "

    ''' <summary>
    ''' 項目参照
    ''' </summary>
    ''' <param name="P1">コントロール(参照用)</param>
    ''' <param name="P2">コントロール(表示用)</param>
    ''' <param name="P3">SQL</param>
    ''' <returns>データテーブル(検索結果)</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_MST( _
            ByRef P1 As GrapeCity.Win.Editors.EditBase, _
            ByRef P2 As GrapeCity.Win.Editors.EditBase, _
            ByVal P3 As String
        ) As DataTable
        Dim D_RTN As New DataTable
        Try
            '----------------------------------------------
            'CDが未入力の場合は、名称をクリアする
            '----------------------------------------------
            If P1.Text.Trim() = "" Then
                If Not IsNothing(P2) Then P2.Text = ""
            Else
                '----------------------------------------------
                ' SQL発行
                '----------------------------------------------
                D_RTN = Utl_RDB.FNC_GET_TBL(P3)
                '
                '----------------------------------------------
                ' 名称表示
                '----------------------------------------------
                If Not IsNothing(P2) Then
                    If D_RTN.Rows.Count > 0 Then
                        P2.Text = Utl_COM.FNC_CNV_NUL(D_RTN.Rows(0).Item("NAME"), "")
                    Else
                        '存在しない場合
                        P2.Text = ""
                    End If
                End If
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            D_RTN = Nothing
        Finally
            '
        End Try
EXIT_SUB:
        Return D_RTN
        Exit Function
    End Function

#End Region

#Region " S001 : コントロールマスタ"

#Region " 001 : 処理日参照"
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
            D_STS = FNC_REF_S001("001")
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

#Region " 002 : 期首月参照"
    ''' <summary>
    ''' コントロールマスタ（期首月）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_002() As Integer?
        Dim D_RTN As Integer?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("002")
            '
            If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
                D_RTN = Nothing
            Else
                D_RTN = CInt(D_STS)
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

#Region " 003 : 本年度参照"
    ''' <summary>
    ''' コントロールマスタ（本年度）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_003() As Integer?
        Dim D_RTN As Integer?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("003")
            '
            If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
                D_RTN = Nothing
            Else
                If IsDate(D_STS) Then
                    D_RTN = CDate(D_STS).Year
                Else
                    D_RTN = False
                End If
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

#Region " 006 : 棚卸エクセル空白行参照"
    ''' <summary>
    ''' コントロールマスタ（006 : 棚卸エクセル空白行）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_006() As Integer?
        Dim D_RTN As Integer?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("006")
            '
            If Utl_COM.FNC_CNV_NUL(D_STS, "").ToString.Trim().Equals("") Then
                D_RTN = Nothing
            Else
                D_RTN = CInt(D_STS)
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

#Region " 901 : 売掛処理年月参照"
    ''' <summary>
    ''' コントロールマスタ（901 : 売掛処理年月）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_901() As Date?
        Dim D_RTN As Date?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("901")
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

#Region " 902 : 買掛処理年月参照"

    ''' <summary>
    ''' コントロールマスタ（902 : 買掛処理年月）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_902() As Date?
        Dim D_RTN As Date?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("902")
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

#Region " 903 : 棚卸処理年月参照"

    ''' <summary>
    ''' コントロールマスタ（903 : 棚卸処理年月 ）参照
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001_903() As Date?
        Dim D_RTN As Date?
        '
        Try
            Dim D_STS As String = ""
            '
            '----------------------------------------------
            'コントロールマスタから取得
            '----------------------------------------------
            D_STS = FNC_REF_S001("903")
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

#Region "コントロールマスタ参照"

    ''' <summary>
    ''' コントロールマスタ参照
    ''' </summary>
    ''' <param name="P1">コントロールID</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_REF_S001(ByVal P1 As String) As String
        Dim D_RTN As String = ""
        Dim D_SQL = ""
        Dim D_TBL As New DataTable
        '
        Try
            '----------------------------------------------
            ' SQL発行
            '----------------------------------------------
            D_SQL = "SPC_CC_S101_INQ1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    Utl_RDB.FNC_SQL_VAL(P1)
            '
            D_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
            '
            '----------------------------------------------
            ' コントロール
            '----------------------------------------------
            If D_TBL.Rows.Count > 0 Then
                D_RTN = Utl_COM.FNC_CNV_NUL(D_TBL.Rows(0).Item("CNT_VALUE"), "")
            Else
                '存在しない場合
                D_RTN = ""
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_TBL) Then
                D_TBL = Nothing
            End If
        End Try
EXIT_FNC:
        Return D_RTN
        Exit Function
    End Function

#End Region

#End Region

#End Region


End Class


