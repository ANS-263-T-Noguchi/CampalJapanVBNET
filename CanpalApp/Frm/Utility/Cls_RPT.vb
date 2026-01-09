'****************************************************************************************************
'*
'* Summary         : 共通関数(プリント系)
'*
'* Create Date     : 
'* Author          : 
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports Common
'
Imports GrapeCity.ActiveReports
'
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
'****************************************************************************************************
Public Class Cls_RPT

#Region "出荷指示ファイル出力"

    ''' <summary>
    ''' 出荷指示ファイル出力(出荷指示画面から直接出力用)
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1">出力フォーム名</param>
    ''' <param name="P2">バッチNo（From）</param>
    ''' <param name="P3">バッチNo（To）</param>
    ''' <returns>出力結果</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_EXE_PRT_RPT_SY001_R01( _
           ByRef owner As System.Windows.Forms.Form, _
           ByVal P1 As String, _
           ByVal P2 As Integer, _
           ByVal P3 As Integer _
           ) As Boolean
        Dim D_RTN As Boolean = False
        Dim D_STS As Boolean = False
        '
        Dim D_SET As New DataSet
        Dim D_TBL As New DataTable
        Try
            Dim D_SQL As String = ""
            '
            '------------------------------------------------------------------
            ' SQL指定
            '------------------------------------------------------------------
            D_SQL = "SPC_CS_SY001_RPT1 " & _
                    Utl_COM.FNC_UPD_USR & "," & _
                    "'" & P1 & "',"
            ''
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(P2) & "," 'バッチNo(From)
            D_SQL = D_SQL & Utl_RDB.FNC_SQL_VAL(P3) & "," 'バッチNo(To)
            D_SQL = D_SQL & "NULL,"    '出荷日
            D_SQL = D_SQL & "0,"       '出荷倉庫(受注No指定)
            D_SQL = D_SQL & "'',"      '出荷指示No
            D_SQL = D_SQL & "'',"      '出荷指示No
            D_SQL = D_SQL & "0"        '出荷倉庫
            '
            '------------------------------------------------------------------
            ' データテーブル取得
            '------------------------------------------------------------------
            D_SET = Utl_RDB.FNC_GET_DAT(D_SQL)
            '
            D_TBL = D_SET.Tables(0)
            '------------------------------------------------------------------
            ' エラーが存在する場合、処理を終了
            '------------------------------------------------------------------
            If D_TBL.Rows.Count > 0 Then
                '
                '戻り値はf
                D_RTN = False
                '
                '処理を終了する
                GoTo EXIT_FNC
            End If
            '------------------------------------------------------------------
            ' 出力処理を実行
            '------------------------------------------------------------------
            D_STS = FNC_EXE_PRT_RPT_SY001_R01(owner, D_SET)
            '
            If D_STS Then
                D_RTN = True
            Else
                'エラーメッセージを表示
                'MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            '
        Catch ex As Exception
            D_RTN = False
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
    End Function

    ''' <summary>
    ''' 出荷指示ファイル作成(データセットから出力)
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1">データセット</param>
    ''' <returns>出力結果</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_EXE_PRT_RPT_SY001_R01(ByRef owner As System.Windows.Forms.Form, ByVal P1 As DataSet) As Boolean
        Dim D_RTN As Boolean = False  'エラーテーブル
        '
        Dim D_STS As Boolean = False
        '
        Dim D_SET As New DataSet
        Dim D_TBL As New DataTable
        '
        Dim D_RPT_TBL As New DataTable
        Try
            '--------------------------------------------------------
            ' 初期化
            '--------------------------------------------------------
            D_RTN = False
            '
            '--------------------------------------------------------
            ' 出力用データセットにパラメータのデータセットをセット
            '--------------------------------------------------------
            D_SET = P1
            '
            '------------------------------------------------------------------
            ' データのチェックをそれぞれ実施し、
            ' データが存在する場合、ファイルを出力
            '------------------------------------------------------------------
            '--------------------------------------------------------
            ' 出荷指示CSV
            '--------------------------------------------------------
            D_RPT_TBL = D_SET.Tables(1)
            If D_RPT_TBL.Rows.Count > 0 Then
                '
                Call SUB_SAV_RPT_SY001_R01_001(owner, "", D_RPT_TBL, "出荷指示送信ファイル")
                '
                D_STS = True
                '
            End If
            D_RPT_TBL.Clear()

            '--------------------------------------------------------
            ' ピッキングリスト
            '--------------------------------------------------------
            D_RPT_TBL = D_SET.Tables(2)
            If D_RPT_TBL.Rows.Count > 0 Then
                '
                Call SUB_SAV_RPT_SY001_R01_002(owner, D_RPT_TBL)
                '
                D_STS = True
                '
            End If
            D_RPT_TBL.Clear()
            '--------------------------------------------------------
            ' 荷揃リスト
            '--------------------------------------------------------
            If D_SET.Tables(3).Rows.Count > 0 Then
                D_RPT_TBL = D_SET.Tables(3)
                '
                Call SUB_SAV_RPT_SY001_R01_003(owner, D_RPT_TBL)
                '
                D_STS = True
                '
            End If
            D_RPT_TBL.Clear()

            '------------------------------------------------------------------
            ' どれかひとつでもデータが存在する場合、戻り値をTに
            '------------------------------------------------------------------
            If D_STS Then
                D_RTN = True
            End If
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FNC:
        Return D_RTN
    End Function

#Region "出荷指示ファイル出力"

    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Private Shared Sub SUB_SAV_RPT_SY001_R01_001(ByRef owner As System.Windows.Forms.Form, ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT As StreamWriter = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        Dim D_PRE_SYUKA_SOKO As String = ""
        Dim D_PRE_SYUKA_DAY As String = ""
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            I = 0

            For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                '
                '----------------------------------------------------
                ' １行目の場合は、比較用変数に倉庫コードを格納
                '----------------------------------------------------
                If I = 0 Then
                    D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString
                    D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
                End If
                '
                '書出用文字列の初期化
                D_DAT_DTL = ""
                '
                '--------------------------------------------------------------
                ' 一行目、あるいは倉庫コード・出荷日が違う場合
                ' 新しくファイルの設定を実行
                '--------------------------------------------------------------
                If I = 0 OrElse _
                   Not (D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString) OrElse _
                   Not (D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString) Then
                    '
                    D_PRE_SYUKA_SOKO = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString
                    D_PRE_SYUKA_DAY = Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
                    '
                    If I > 0 Then
                        D_STM_WIT.Close()
                        D_STM_WIT = Nothing
                    End If
                    '
                    D_SAV_DLG = New SaveFileDialog()
                    '
                    'ファイル名を指定
                    '初期値：パラメータ_(倉庫コード)_(倉庫名)_yyyyMMdd(出荷日).csv
                    D_SAV_DLG.FileName = OP1 & "_" & _
                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO"), 0).ToString & "_" & _
                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_SOKO_NAME"), 0).ToString & "_" & _
                        Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item("SYUKA_DAY"), 0).ToString
                    '
                    If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                        D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
                    End If
                    '
                    '初期値はデスクトップディレクトリ
                    D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                    '
                    '実際部分と照合して書く
                    D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
                    D_SAV_DLG.FilterIndex = 1
                    D_SAV_DLG.Title = "保存先のファイルを選択してください"
                    D_SAV_DLG.RestoreDirectory = True
                    D_SAV_DLG.OverwritePrompt = True
                    D_SAV_DLG.CheckPathExists = True
                    '
                    If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                        '
                        '新しいストリームの設定を実行
                        D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                        '
                    Else
                        'キャンセルした場合、保存を中断し、
                        '出力処理を中断する
                        MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        GoTo EXIT_FUNC
                        '
                    End If
                End If
                '
                '----------------------------------------------------
                ' 出力データの作成
                '----------------------------------------------------
                For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                    If D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_SOKO") OrElse _
                       D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_SOKO_NAME") OrElse _
                       D_RPT_TBL.Columns(J).ColumnName.Equals("SYUKA_DAY") Then
                        '
                        ' 出力対象でないカラム名の場合出力しない
                        ' この場合、ファイル名用の倉庫コード・倉庫名・出荷日
                        '
                    Else
                        Select Case D_RPT_TBL.Columns(J).DataType.Name
                            Case "Byte", "Int16", "Int32", "Int64", "SByte", "UInt16", "UInt32", "UInt64", "Decimal", "Double", "Single"
                                D_DAT_DTL &= Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J), "0") & ","
                            Case "DateTime", "TimeSpan"
                                If IsDBNull(D_RPT_TBL.Rows(I).Item(J)) OrElse IsNothing(D_RPT_TBL.Rows(I).Item(J)) Then
                                    D_DAT_DTL &= """"","
                                Else
                                    D_DAT_DTL &= """" & Format(D_RPT_TBL.Rows(I).Item(J), "yyyy/MM/dd") & ""","
                                End If
                            Case "Byte[]"
                                '空で出力
                                D_DAT_DTL &= """"","
                            Case Else
                                D_DAT_DTL &= """" & Utl_COM.FNC_CNV_NUL(D_RPT_TBL.Rows(I).Item(J).ToString(), "").Replace("""", """""") & ""","
                        End Select
                    End If
                Next J
                '
                '----------------------------------------------------
                ' ファイルに、明細を書き出しする
                '----------------------------------------------------
                D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
            Next I
            '
            MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '
EXIT_FUNC:
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            If Not IsNothing(D_STM_WIT) Then
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
            End If
            If Not IsNothing(D_RPT_TBL) Then
                D_RPT_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
#End Region

#Region "ピッキングリスト出力"

    ''' <summary>
    ''' ピッキングリスト出力
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1"></param>
    ''' <remarks></remarks>
    Private Shared Sub SUB_SAV_RPT_SY001_R01_002(ByRef owner As System.Windows.Forms.Form, ByRef P1 As DataTable)
        'ここにピッキングリスト出力処理追加
    End Sub

#End Region

#Region "荷揃リスト出力"

    ''' <summary>
    ''' 荷揃リスト出力
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1">データテーブル</param>
    ''' <remarks></remarks>
    Private Shared Sub SUB_SAV_RPT_SY001_R01_003(ByRef owner As System.Windows.Forms.Form, ByRef P1 As DataTable)
        Dim D_RPT_TBL As DataTable
        '
        Dim D_PRE_SOKO As String = ""
        Dim D_SOKO As String = ""
        Dim D_SYUKA_DAY As String = ""  ' 20161005
        Dim D_PRE_SYUKA_DAY As String = "" ' 20161005
        '
        Dim D_FIL_NAM As String = ""
        '
        Dim dt As DataTable
        Dim r As DataRow
        'データセットの初期設定
        dt = P1.Clone
        '
        'ファイル名を取得
        'ファイル名(倉庫コード_倉庫名_現在時刻)
        D_FIL_NAM = "出荷指示送信ファイル" & _
                      Utl_COM.FNC_CNV_NUL(P1.Rows(0).Item("SYUKA_SOKO"), "") & "_" & _
                      Utl_COM.FNC_CNV_NUL(P1.Rows(0).Item("SYUKA_SOKO_NAME"), "") & "_" & _
                      CType(Utl_COM.FNC_CNV_NUL(P1.Rows(0).Item("SYUKA_DAY"), ""), String).Replace("/", "")
        'Format(Now, "yyyyMMddHHmmss")
        For Each rowSource As DataRow In P1.Select()
            '
            '現行の出庫倉庫コードを取得
            D_SOKO = rowSource.Item("SYUKA_SOKO").ToString
            D_SYUKA_DAY = rowSource.Item("SYUKA_DAY").ToString

            '
            '--------------------------------------------------------
            ' 1行目でない場合、
            ' あるいは、前行の出庫倉庫コードと、
            ' 現在の行の出庫倉庫コードに相違がある場合
            '--------------------------------------------------------
            If Not (D_PRE_SOKO.Equals("")) AndAlso (Not (D_SOKO.Equals(D_PRE_SOKO)) _
                Or Not (D_SYUKA_DAY.Equals(D_PRE_SYUKA_DAY))) Then
                '
                'プリントテーブルに、コピーした行を追加
                D_RPT_TBL = dt

                '
                'リストを出力する
                Call FNC_RPT_LST(owner, D_RPT_TBL, D_FIL_NAM)
                '
                'テーブルのクリア
                D_RPT_TBL.Clear()
                '
            End If
            '
            '現在の行の出庫倉庫コードを格納
            D_PRE_SOKO = D_SOKO
            D_PRE_SYUKA_DAY = D_SYUKA_DAY ' 20161005
            'ファイル名を取得
            'ファイル名(倉庫コード_倉庫名_現在時刻)
            D_FIL_NAM = "出荷指示送信ファイル" & _
                          Utl_COM.FNC_CNV_NUL(rowSource.Item("SYUKA_SOKO"), "") & "_" & _
                          Utl_COM.FNC_CNV_NUL(rowSource.Item("SYUKA_SOKO_NAME"), "") & "_" & _
                      CType(Utl_COM.FNC_CNV_NUL(rowSource.Item("SYUKA_DAY"), ""), String).Replace("/", "")

            '
            '--------------------------------------------------------
            ' データテーブルのコピー
            '--------------------------------------------------------
            r = dt.NewRow
            For n As Integer = 0 To rowSource.ItemArray.Length - 1
                r(n) = rowSource(n)
            Next
            dt.Rows.Add(r)
            '--------------------------------------------------------
        Next
        'プリントテーブルに、コピーした行を追加
        D_RPT_TBL = dt
        '
        'リストを出力する
        Call FNC_RPT_LST(owner, D_RPT_TBL, D_FIL_NAM)

        D_RPT_TBL.Clear()
        '
    End Sub

    ''' <summary>
    ''' 荷揃えリスト出力（プリントファイル）
    ''' </summary>
    ''' <param name="owner">親フォーム</param>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">出力ファイル名</param>
    ''' <remarks></remarks>
    Private Shared Sub FNC_RPT_LST(ByRef owner As System.Windows.Forms.Form, ByRef P1 As DataTable, ByVal P2 As String)
        Dim D_RPT As rpt_CS_SY002_R01
        Dim D_PRT_TTL As String = ""
        '
        If IsNothing(P1) Then
            Exit Sub
        End If
        '
        D_RPT = New rpt_CS_SY002_R01

        '
        Dim D_PRT As String = Utl_COM.FNC_LOD_PRT(owner)
        If D_PRT <> "" Then
            D_RPT.Document.Printer.PrinterName = D_PRT
        End If

        D_PRT_TTL = P2
        '
        Call UTL_RPT.FNC_SET_RPT(D_RPT, P1, D_PRT_TTL)
EXIT_SUB:
    End Sub

#End Region

#End Region

End Class
