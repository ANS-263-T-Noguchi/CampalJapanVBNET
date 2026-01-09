'****************************************************************************************************
'*
'* Summary         : 待機メッセージ表示
'*
'* Create Date     : 2015/08/05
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
Imports System.Windows.Forms
''' <summary>
''' 待機メッセージ表示
''' </summary>
''' <remarks></remarks>
Public Class Frm_Wait

#Region "Member Variable"

#End Region

#Region "Constructor"

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        ' この呼び出しは Windows フォーム デザイナで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後に初期化を追加します。
        '
        Try
            LBL_MSG.Text = ""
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
            Me.Activate() 'アクティブ⇒フォームが選択されている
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

    Public Overloads Sub show()
        Try
            MyBase.Show()
            System.Windows.Forms.Application.DoEvents() 'イベントの処理が終わるまで別のイベントはキュー(一時的ためる場所)の中で待機
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Public Overloads Sub Dispose() '同名のメソッドを宣言している 複数定義
        Try
            Me.Hide()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    Private Sub Frm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    '        Dim D_PNT As System.Drawing.Point
    '        '
    '        Try
    '            '中央の位置を取得
    '            D_PNT = Utl_COM.P_FRM_LCN
    '            D_PNT.X = (D_PNT.X + (512 - (Width / 2)))
    '            D_PNT.Y = (D_PNT.Y + (368 - (Height / 2)))
    '            Location = D_PNT
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

#End Region

#Region "Processing Code"

    ''' <summary>
    ''' メッセージ設定
    ''' </summary>
    ''' <param name="P1">メッセージ</param>
    ''' <remarks></remarks>
    Public Sub FNC_SET_MSG(ByVal P1 As String)
        Try
            LBL_MSG.Text = P1 '呼び出し時に取りだすメッセージ内容
            Application.DoEvents() 'イベントの処理が終わるまで別のイベントはキュー(一時的ためる場所)の中で待機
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