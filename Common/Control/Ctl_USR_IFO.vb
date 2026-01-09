Imports System
Imports System.Drawing

'****************************************************************************************************
'*
'* Summary         : 処理情報 / ログインユーザー情報表示
'*
'* Create Date     : 2014/04/01
'* Author          : Y. Kaneko
'*
'* Last Update     : 2016/02/22
'* Updater         : M.Oba
'* Updated Contents: 横幅を1366pxに修正
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************


''' <summary>
''' 処理情報 / ログインユーザー情報表示
''' </summary>
''' <remarks></remarks>
Public Class Ctl_USR_IFO

#Region "Processing Code"

    ''' <summary>
    ''' 登録更新情報設定
    ''' </summary>
    ''' <param name="P1">DataTable (registry_user, registry_time, update_user, update_time)</param>
    ''' <param name="OP1">行インデックス</param>
    ''' <remarks></remarks>
    Public Sub FNC_SET_IFO(ByVal P1 As DataTable, Optional ByVal OP1 As Integer = 0)
        Try
            'データテーブルの0行目のItem名が**の所をNULL判断し、文字型で表示
            LBL_登録ユーザー情報.Text = CStr(Utl_COM.FNC_CNV_NUL(P1.Rows(OP1).Item("ENTOPEMEI"), ""))
            LBL_登録日時.Text = Format(Utl_COM.FNC_CNV_NUL(P1.Rows(OP1).Item("ENTDATE"), Nothing), "yyyy/MM/dd HH:mm:ss")
            '
            LBL_更新ユーザー情報.Text = CStr(Utl_COM.FNC_CNV_NUL(P1.Rows(OP1).Item("UPDOPEMEI"), "")) 
            LBL_更新日時.Text = Format(Utl_COM.FNC_CNV_NUL(P1.Rows(OP1).Item("UPDDATE"), Nothing), "yyyy/MM/dd HH:mm:ss")
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' クリア
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_CLR_IFO() '画面の初期化する際にクリアする
        Try
            LBL_User.Text = Utl_COM.C_USR_CD & ":" & Utl_COM.C_USR_NAM
            LBL_登録ユーザー情報.Text = ""
            LBL_登録日時.Text = ""

            LBL_更新ユーザー情報.Text = ""
            LBL_更新日時.Text = ""
            '
            LBL_更新ユーザー情報.BackColor = CNS_COM.C_BAK_ACT_CLR
            LBL_更新日時.BackColor = CNS_COM.C_BAK_ACT_CLR
            LBL_更新ユーザー情報.ForeColor = CNS_COM.C_FNT_ACT_CLR
            LBL_更新日時.ForeColor = CNS_COM.C_FNT_ACT_CLR
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 削除データ画面表記
    ''' </summary>
    ''' <param name="P1">削除区分(1:有効 / 2:削除)</param>
    ''' <param name="P2">ステータスバー</param>
    ''' <remarks></remarks>
    Public Sub FNC_DSP_DEL(ByVal P1 As Integer, ByRef P2 As System.Windows.Forms.StatusBar)
        Dim D_BAK_CLR As Color = Nothing
        Dim D_FNT_CLR As Color = Nothing
        Dim D_TTL As String = ""
        Dim C_MSG As String = "×削除データです"
        '
        Try
            Select Case P1
                Case 1
                    '(背景:Color.White)
                    '(文字:Color.Black)
                    D_BAK_CLR = CNS_COM.C_BAK_ACT_CLR
                    D_FNT_CLR = CNS_COM.C_FNT_ACT_CLR
                    D_TTL = "更新情報"
                    If P2.Panels(1).Text.Equals(C_MSG) Then
                        P2.Panels(1).Text = ""
                    End If
                Case 2
                    '(背景:Color.Red)
                    '(文字:Color.White)
                    D_BAK_CLR = CNS_COM.C_BAK_DEL_CLR
                    D_FNT_CLR = CNS_COM.C_FNT_DEL_CLR
                    D_TTL = "削除情報"
                    P2.Panels(1).Text = C_MSG
            End Select
            '
            '以外の場合は初期値
            LBL_更新情報.Text = D_TTL
            LBL_更新ユーザー情報.BackColor = D_BAK_CLR
            LBL_更新日時.BackColor = D_BAK_CLR
            LBL_更新ユーザー情報.ForeColor = D_FNT_CLR
            LBL_更新日時.ForeColor = D_FNT_CLR
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' 削除ステータス設定
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_DEL_IFO() '削除した時に呼びだす
        Try
            '現在の日付
            LBL_更新ユーザー情報.Text = Utl_COM.C_USR_CD & Space(2) & Utl_COM.C_USR_NAM
            LBL_更新日時.Text = Format(Now, "yyyy/MM/dd HH:mm:ss")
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
