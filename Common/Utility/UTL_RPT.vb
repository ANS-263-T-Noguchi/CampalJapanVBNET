'****************************************************************************************************
'*
'* Summary         : 出力処理
'*
'* Create Date     : 2015/08/30
'* Author          : S. Den
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports GrapeCity.ActiveReports
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms

''' <summary>
''' 出力処理
''' </summary>
''' <remarks></remarks>
Public Class UTL_RPT


#Region "Member Variable"

    Private Shared D_TTL As String = "  Home:先頭頁 PageUp:前頁 PageDown:次頁 End:最終頁 (※画面の終了は右上の×ボタンをクリックして下さい)"

#End Region


#Region "Constructor"

    ''' <summary>
    ''' コンストラクタ
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        Try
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
    ''' プレビュー表示
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_RPT(ByRef P1 As SectionReport, ByVal P2 As String, Optional ByVal OP1 As String = "帳票.pdf")
        Dim D_RPT_TBL As DataTable = Nothing
        '
        Try
            'データ取得
            D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P2, 0)

            FNC_SET_RPT(P1, D_RPT_TBL, OP1)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' プレビュー表示
    '    ''' </summary>
    '    ''' <param name="P1">帳票 (ActiveReports)</param>
    '    ''' <param name="P2">データ</param>
    '    ''' <param name="OP1">帳票タイトル</param>
    '    ''' <remarks></remarks>
    '    Public Shared Sub FNC_SET_RPT(ByRef P1 As SectionReport, ByVal P2 As DataTable, Optional ByVal OP1 As String = "帳票.pdf")
    '        Dim D_RPT_TBL As DataTable = P2
    '        Dim D_VIW As Frm_Viewer = Nothing
    '        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
    '        Dim D_SAV_DLG As New SaveFileDialog()
    '        Dim P_PDF_TTL As String = "帳票.pdf"
    '        Dim D_DAT_DTL As String = ""
    '        Dim D_DAT_HED As String = ""
    '        Dim I As Integer = 0
    '        '
    '        Try
    '            'データ取得
    '            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
    '                ' there are no data for print out
    '                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                GoTo EXIT_SUB
    '            End If

    '            ''データ設定
    '            P1.DataSource = D_RPT_TBL
    '            P1.Run(False)
    '            '
    '            If OP1.Equals(1) Then
    '                'プリンター
    '                P1.Document.Print()
    '                MessageBox.Show("印刷を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Else
    '                'ビューアー
    '                D_VIW = New Frm_Viewer(D_TTL)
    '                D_VIW.P_PDF_TTL = OP1 & ".pdf"
    '                D_VIW.VIW_Report.ReportViewer.Zoom = 1
    '                D_VIW.VIW_Report.Document = P1.Document
    '                '
    '                D_VIW.ShowDialog()
    '                D_VIW.Dispose()
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub


    ''' <summary>
    ''' プレビュー表示
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">帳票_SUB (ActiveReports)</param>
    ''' <param name="D_RPT_TBL">データ</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_RPT(ByRef P1 As SectionReport, ByRef P2 As SectionReport, D_RPT_TBL As DataTable, Optional ByVal OP1 As String = "帳票.pdf")
        'Dim D_RPT_TBL As DataTable = Nothing
        Dim D_VIW As Frm_Viewer = Nothing
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim P_PDF_TTL As String = "帳票.pdf"
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim I As Integer = 0
        '
        Try
            'データ取得
            'D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P3, 0)
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                ' there are no data for print out
                MessageBox.Show(CNS_COM.C_MSG_NOT_OUT_DAT, "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If

            ''データ設定
            P1.DataSource = D_RPT_TBL
            P1.Run(False)

            P2.Run(False)
            For D_CNT As Integer = 0 To P1.Document.Pages.Count - 1
                P1.Document.Pages(D_CNT).Overlay(P2.Document.Pages(0))
            Next

            '
            If OP1.Equals(1) Then
                'プリンター
                P1.Document.Print()
                MessageBox.Show("印刷を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                'ビューアー
                D_VIW = New Frm_Viewer(D_TTL)
                D_VIW.P_PDF_TTL = OP1 & ".pdf"
                D_VIW.VIW_Report.ReportViewer.Zoom = 1
                D_VIW.VIW_Report.Document = P1.Document
                '
                D_VIW.ShowDialog()
                D_VIW.Dispose()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not IsNothing(D_RPT_TBL) Then
                D_RPT_TBL.Clear()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' プレビュー表示
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_RPT2(ByRef P1 As SectionReport, ByVal P2 As DataTable, Optional ByVal OP1 As String = "帳票.pdf")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_VIW As Frm_Viewer = Nothing
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim P_PDF_TTL As String = "帳票.pdf"
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim I As Integer = 0
        '
        Try
            'データ取得
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                ' there are no data for print out
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If

            If OP1.Equals(1) Then
                'プリンター
                P1.Document.Print()
                MessageBox.Show("印刷を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                'ビューアー
                D_VIW = New Frm_Viewer(D_TTL)
                D_VIW.P_PDF_TTL = OP1 & ".pdf"
                D_VIW.VIW_Report.ReportViewer.Zoom = 1
                D_VIW.VIW_Report.Document = P1.Document
                '
                D_VIW.ShowDialog()
                D_VIW.Dispose()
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
    ''' PDF保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_PDF(ByRef P1 As SectionReport, ByVal P2 As String, Optional ByVal OP1 As String = "帳票.pdf")
       Dim D_RPT_TBL As DataTable = Nothing
        '
        Try
            'データ取得
            D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P2, 0)

            FNC_SAV_PDF(P1, D_RPT_TBL, OP1)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' PDF保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_PDF(ByRef P1 As SectionReport, ByVal P2 As DataTable, Optional ByVal OP1 As String = "帳票.pdf")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        '
        Try
            '
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            ''
            ''データ設定
            P1.DataSource = D_RPT_TBL
            P1.Run(False)
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".pdf") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_PDF_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            D_SAV_DLG.Filter = "PDF(*.pdf)|*.pdf|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            '
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                D_PDF = New Export.Pdf.Section.PdfExport()
                D_PDF.Export(P1.Document, D_SAV_DLG.FileName)
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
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
    ''' PDF保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_PDF2(ByRef P1 As SectionReport, ByVal P2 As DataTable)
        Dim D_RPT_TBL As DataTable = P2
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        '
        Try
            '
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            'D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".pdf") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_PDF_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            D_SAV_DLG.Filter = "PDF(*.pdf)|*.pdf|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            '
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                D_PDF = New Export.Pdf.Section.PdfExport()
                D_PDF.Export(P1.Document, D_SAV_DLG.FileName)
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            ' ''データ設定
            'P1.DataSource = D_RPT_TBL
            'P1.Run(False)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' EXCEL保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_XLS(ByRef P1 As SectionReport, ByVal P2 As String, Optional ByVal OP1 As String = "帳票.XLS")
        Dim D_RPT_TBL As DataTable = Nothing
        '
        Try
            'データ取得
            D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P2, 0)

            FNC_SAV_XLS(P1, D_RPT_TBL, OP1)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' PDF保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_XLS(ByRef P1 As SectionReport, ByVal P2 As DataTable, Optional ByVal OP1 As String = "帳票.XLS")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_XLS As Export.Excel.Section.XlsExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        '
        Try
            '
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            ''
            ''データ設定
            P1.DataSource = D_RPT_TBL
            P1.Run(False)
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".xls") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_PDF_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            D_SAV_DLG.Filter = "XLS(*.xls)|*.xls|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            '
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                D_XLS = New Export.Excel.Section.XlsExport()
                D_XLS.Export(P1.Document, D_SAV_DLG.FileName)
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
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
    ''' EXCEL保存
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ用 SQL</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_XLS2(ByRef P1 As SectionReport, ByVal P2 As DataTable)
        Dim D_RPT_TBL As DataTable = P2
        Dim D_XLS As Export.Excel.Section.XlsExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        '
        Try
            '
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            'D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".xls") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_XLS_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            D_SAV_DLG.Filter = "XLS(*.xls)|*.xls|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            '
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                D_XLS = New Export.Excel.Section.XlsExport()
                D_XLS.Export(P1.Document, D_SAV_DLG.FileName)
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            ' ''データ設定
            'P1.DataSource = D_RPT_TBL
            'P1.Run(False)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_CSV(ByVal P1 As String, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = Nothing
        '
        Try
            'データ取得
            D_RPT_TBL = Utl_RDB.FNC_GET_TBL(P1, 0)

            FNC_SAV_CSV(P1, D_RPT_TBL, OP1)

            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_CSV(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv")
        Dim D_RPT_TBL As DataTable = p2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                'MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MessageBox.Show("対象データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            '実際部分と照合して書く
            D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                '
                D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                D_DAT_HED = ""
                For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                    D_DAT_HED &= """" & D_RPT_TBL.Columns(I).Caption & ""","
                Next
                ',を除く
                D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '
                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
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
                    Next J
                    '
                    D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
                Next I
                '
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
                '
                OP1 = D_SAV_DLG.FileName.Trim
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                'MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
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
    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_SAV_CSV2(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv") As Boolean
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        FNC_SAV_CSV2 = False
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                'MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MessageBox.Show("対象データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            '実際部分と照合して書く
            D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                '
                D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                D_DAT_HED = ""
                For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                    D_DAT_HED &= """" & D_RPT_TBL.Columns(I).Caption & ""","
                Next
                ',を除く
                D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '
                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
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
                    Next J
                    '
                    D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
                Next I
                '
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
                '
                OP1 = D_SAV_DLG.FileName.Trim
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FNC_SAV_CSV2 = True
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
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
        Exit Function
    End Function
    ''' <summary>
    ''' CSV保存
    ''' </summary>
    ''' <param name="P1">データ用 SQL</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_SAV_CSV3(ByVal P1 As String, P2 As DataTable, Optional ByVal OP1 As String = "帳票.csv") As Boolean
        Dim D_RPT_TBL As DataTable = P2
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim D_STM_WIT = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        FNC_SAV_CSV3 = False
        '
        Try
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                'データ無し
                'MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MessageBox.Show("対象データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
            '
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = OP1
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".csv") Then
                D_SAV_DLG.FileName &= CNS_COM.C_FIL_CSV_EXN
            End If
            D_SAV_DLG.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            '実際部分と照合して書く
            D_SAV_DLG.Filter = "CSV(カンマ区切り)(*.csv)|*.csv|すべてのファイル(*.*)|*.*"
            D_SAV_DLG.FilterIndex = 1
            D_SAV_DLG.Title = "保存先のファイルを選択してください"
            D_SAV_DLG.RestoreDirectory = True
            D_SAV_DLG.OverwritePrompt = True
            D_SAV_DLG.CheckPathExists = True
            If D_SAV_DLG.ShowDialog() = DialogResult.OK Then
                '
                D_STM_WIT = New StreamWriter(D_SAV_DLG.FileName, False, System.Text.Encoding.GetEncoding("shift_jis"))
                'D_DAT_HED = ""
                'For I = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
                '    D_DAT_HED &= """" & D_RPT_TBL.Columns(I).Caption & ""","
                'Next
                ',を除く
                'D_STM_WIT.WriteLine(Mid(D_DAT_HED, 1, D_DAT_HED.Length - 1))
                '
                I = 0
                For I = 0 To D_RPT_TBL.Rows.Count - 1 Step 1
                    D_DAT_DTL = ""
                    '
                    For J = 0 To D_RPT_TBL.Columns.Count - 1 Step 1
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
                    Next J
                    '
                    D_STM_WIT.WriteLine(Mid(D_DAT_DTL, 1, D_DAT_DTL.Length - 1))
                Next I
                '
                D_STM_WIT.Close()
                D_STM_WIT = Nothing
                '
                OP1 = D_SAV_DLG.FileName.Trim
                MessageBox.Show("保存しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FNC_SAV_CSV3 = True
            Else
                MessageBox.Show("保存を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If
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
        Exit Function
    End Function

    ''' <summary>
    ''' プレビュー表示
    ''' </summary>
    ''' <param name="P1">帳票 (ActiveReports)</param>
    ''' <param name="P2">データ</param>
    ''' <param name="OP1">帳票タイトル</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_RPT(ByRef P1 As SectionReport, ByVal P2 As DataTable, Optional ByVal OP1 As String = "帳票.pdf")
        Dim D_RPT_TBL As DataTable = P2
        Dim D_VIW As Frm_Viewer = Nothing
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        Dim P_PDF_TTL As String = "帳票.pdf"
        Dim D_DAT_DTL As String = ""
        Dim D_DAT_HED As String = ""
        Dim I As Integer = 0
        '
        Try
            'データ取得
            If Not Utl_RDB.FNC_CHK_DAT(D_RPT_TBL, True) Then
                ' there are no data for print out
                MessageBox.Show("印刷データはありませんでした", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
                GoTo EXIT_SUB
            End If

            ''データ設定
            P1.DataSource = D_RPT_TBL
            P1.Run(False)
            '
            If OP1.Equals("1") Then
                'プリンター
                P1.Document.Print()
                MessageBox.Show("印刷を終了しました", "確認", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                'ビューアー
                D_VIW = New Frm_Viewer(D_TTL)
                D_VIW.P_PDF_TTL = OP1 & ".pdf"
                D_VIW.VIW_Report.ReportViewer.Zoom = 1
                D_VIW.VIW_Report.Document = P1.Document
                '
                D_VIW.ShowDialog()
                D_VIW.Dispose()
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


End Class
