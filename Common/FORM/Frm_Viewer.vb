'****************************************************************************************************
'*
'* Summary         : プレビュー
'*
'* Create Date     : 2014/10/30
'* Author          : Y. Kaneko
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
Imports System.Windows.Forms

''' <summary>
''' プレビュー
''' </summary>
''' <remarks></remarks>
Public Class Frm_Viewer


#Region "Member Variable"

    ''' <summary>
    ''' PDF タイトル
    ''' </summary>
    ''' <remarks></remarks>
    Public P_PDF_TTL As String = "帳票.pdf"
    '
    Private P_FST As ToolStripButton = Nothing
    Private P_LST As ToolStripButton = Nothing
    Private P_SRCH As ToolStripButton = Nothing

#End Region


#Region "Constructor"

    ''' <summary>
    ''' コンストラクタ
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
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
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' コンストラクタ
    ''' </summary>
    ''' <param name="P1">フォームタイトル</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal P1 As String)
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            Me.Text = P1
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


#Region "Event Code (Common)"

    Private Sub Frm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Try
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

#End Region


#Region "Event Code (individual)"

    'Private tsbPrint As New System.Windows.Forms.ToolStripButton

    Private Sub Frm_Viewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim D_TOL_SRP As ToolStrip = Nothing
        Dim D_BTN As ToolStripButton = Nothing
        Dim I As Integer = 0

        Try
            D_TOL_SRP = Me.VIW_Report.Toolbar.ToolStrip
            '
            '全アイコン非表示
            For I = 0 To D_TOL_SRP.Items.Count - 1 Step 1
                D_TOL_SRP.Items(I).Visible = False
            Next I
            '必要アイコン表示
            D_TOL_SRP.Items(0).Visible = True
            D_TOL_SRP.Items(1).Visible = True
            D_TOL_SRP.Items(2).Visible = True
            D_TOL_SRP.Items(7).Visible = True
            D_TOL_SRP.Items(8).Visible = True
            D_TOL_SRP.Items(9).Visible = True
            D_TOL_SRP.Items(10).Visible = True
            D_TOL_SRP.Items(18).Visible = True
            D_TOL_SRP.Items(19).Visible = True
            D_TOL_SRP.Items(20).Visible = True
            D_TOL_SRP.Items(21).Visible = True
            D_TOL_SRP.Items(22).Visible = True
            D_TOL_SRP.Items(23).Visible = True
            D_TOL_SRP.Items(24).Visible = True
            D_TOL_SRP.Items(25).Visible = True
            D_TOL_SRP.Items(26).Visible = True
            D_TOL_SRP.Items(29).Visible = True
            '
            'カスタム PDF ボタン
            D_BTN = New ToolStripButton()
            D_BTN.Text = "PDF"
            D_BTN.Enabled = True
            D_BTN.ToolTipText = "PDF 出力"
            D_BTN.Visible = True
            D_TOL_SRP.Items.Add(D_BTN)
            '
            'PDF ボタンにイベント追加
            AddHandler D_BTN.Click, AddressOf PDFClick
            '
            '先頭 / 末尾ボタン取得
            P_FST = D_TOL_SRP.Items(19)
            P_LST = D_TOL_SRP.Items(23)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
SUB_EXIT:
        Exit Sub
    End Sub

    Private Sub Frm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            Select Case e.KeyCode
                Case Keys.Escape
                    e.Handled = True
                    Me.Close()
                Case Keys.Home
                    If Not IsNothing(P_FST) Then
                        P_FST.PerformClick()
                        e.Handled = True
                    End If
                Case Keys.End
                    If Not IsNothing(P_LST) Then
                        P_LST.PerformClick()
                        e.Handled = True
                    End If
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
SUB_EXIT:
        Exit Sub
    End Sub

    Private Sub PDFClick(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Call FNC_OUT_PDF()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
SUB_EXIT:
        Exit Sub
    End Sub

#End Region


#Region "Processing Code"

    Private Sub FNC_OUT_PDF()
        Dim D_PDF As Export.Pdf.Section.PdfExport = Nothing
        Dim D_SAV_DLG As New SaveFileDialog()
        '
        Try
            D_SAV_DLG = New SaveFileDialog()
            '
            D_SAV_DLG.FileName = P_PDF_TTL
            If Not System.IO.Path.GetExtension(D_SAV_DLG.FileName).ToLower().Equals(".pdf") Then
                D_SAV_DLG.FileName &= ".pdf"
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
                D_PDF.Export(VIW_Report.Document, D_SAV_DLG.FileName)
            Else
                GoTo SUB_EXIT
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
SUB_EXIT:
        Exit Sub
    End Sub

#End Region


End Class