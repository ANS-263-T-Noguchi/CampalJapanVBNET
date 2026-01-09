'****************************************************************************************************
'*
'* Summary         : login
'*
'* Create Date     : 2016/03/17
'* Author          : ANS M.Togashi
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
Imports System
Imports System.IO
Imports Common

''' <summary>
''' login
''' </summary>
''' <remarks></remarks>
Public Class frm_Login

#Region "Member Variable"

#End Region

#Region "Property"


#End Region

#Region "Constructor"

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        '
    End Sub

#End Region

#Region "Event Code"

    Private Sub Form_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Try
            ImeMode = ImeMode.Off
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

    Private Sub Frm_Login_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        Try
            Me.Activate()
            If TXT_UserId.Text().Equals("") Then
                TXT_UserId.Focus()
            Else
                TXT_PassWord.Focus()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Form_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            ' set location
            If Not Utl_COM.P_FRM_LCN.IsEmpty Then
                If Not Me.Location.Equals(Utl_COM.P_FRM_LCN) Then
                    Me.Location = Utl_COM.P_FRM_LCN
                End If
            Else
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

    Private Sub Form_LocationChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.LocationChanged
        Try
            ' get location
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

    Private Sub BTN_Login_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BTN_Login.Click
        Try
            Call FNC_LOG_CHK()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub BTN_Cancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BTN_Cancel.Click
        Try
            Utl_COM.C_USR_PMN = False
            Me.Close()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    Protected Overrides Function ProcessCmdKey(ByRef P1 As Message, ByVal P2 As Keys) As Boolean
    '        Dim D_RTN As Boolean = False
    '        '
    '        Try
    '            If P2 = Keys.F10 Then
    '                'F10キーの WINDOWS 既定のプロセスを無効化
    '                Return True
    '            Else
    '                Return MyBase.ProcessCmdKey(P1, P2)
    '            End If
    '            '
    '            D_RTN = True
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        ProcessCmdKey = D_RTN
    '        Exit Function
    '    End Function

#End Region

#Region "Processing Code"

    ''' <summary>
    ''' Program Initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_PRG_INT()
        Dim D_IDS As String
        '
        Try
            Call FNC_SCR_INT()
            '
            D_IDS = Utl_COM.FNC_LOD_IDS() '読み込んだログインIDを取得
            TXT_UserId.Text = D_IDS
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Screen Initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_SCR_INT()
        Try
            Call Utl_COM.FNC_SCR_CLR(Me)
            '
            LBL_TITLE.Text = Common.CNS_COM.P_PRG_TITLE
            LBL_Titile.ForeColor = Color.White
            LBL_TITLE.ForeColor = Color.White
            DSP_ErrorMessage.ForeColor = Color.Red
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' login check
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FNC_LOG_CHK()
        Dim D_Message As String = ""
        Dim D_SQL As String = ""
        Dim D_Data As DataTable = Nothing
        Dim D_Form As Form = Nothing
        '
        '----------------------------------------------------------
        'エラーチェック
        '----------------------------------------------------------
        DSP_ErrorMessage.Text = ""
        '
        If TXT_PassWord.Text.Equals("") Then
            D_Message = "パスワードが未入力です。"
            TXT_PassWord.Focus()
        End If
        If TXT_UserId.Text.Equals("") Then
            D_Message = "ユーザーIDが未入力です。" & vbCrLf & D_Message
            TXT_UserId.Focus()
        End If
        '
        DSP_ErrorMessage.Text = D_Message
        If Not D_Message.Equals("") Then
            GoTo EXIT_SUB
        End If
        '
        '----------------------------------------------------------
        'ユーザー情報チェック
        '----------------------------------------------------------
        D_SQL = "EXECUTE SPC_SYS_USR_CHK " & _
                Utl_RDB.FNC_SQL_VAL(TXT_UserId) & "," & _
                Utl_RDB.FNC_SQL_VAL(Utl_COM.FNC_GET_IPS()) & "," & _
                Utl_RDB.FNC_SQL_VAL(TXT_PassWord)
        '
        D_Data = Utl_RDB.FNC_GET_TBL(D_SQL)
        '
        If Not Utl_RDB.FNC_CHK_DAT(D_Data, True, 1) Then
            DSP_ErrorMessage.Text = "ログインに失敗しました。"
            TXT_UserId.Focus()
            Utl_COM.C_USR_PMN = False
            GoTo EXIT_SUB
        End If
        '
        '----------------------------------------------------------
        ' OK
        '----------------------------------------------------------
        'データが存在する場合、ユーザー情報を取得する
        '----------------------------------------------------------
        '認証情報
        Utl_COM.C_USR_PMN = True
        '
        'ユーザー情報
        Utl_COM.C_USR_IDS = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("USERCD"), "")
        Utl_COM.C_USR_CD = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("SHAINCD"), "")
        Utl_COM.C_USR_NAM = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("SHAINNA"), "")
        Utl_COM.C_USR_GYOKBN = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("GYOKBN"), "")
        Utl_COM.C_USR_PRG = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("PRG_NO"), "")
        '
        'ユーザーレベル情報
        Utl_COM.C_USR_LVL = Utl_COM.FNC_CNV_NUL(D_Data.Rows(0).Item("administrator"), "")
        '
        '端末関連
        Utl_COM.C_TMA_IPS = Utl_COM.FNC_GET_IPS
        Utl_COM.C_TMA_NAM = Utl_COM.FNC_GET_NAM
        '
        '----------------------------------------------------------
        '
        '----------------------------------------------------------
        'ﾒﾆｭｰ情報取得
        '----------------------------------------------------------
        Utl_COM.FNC_SAV_IDS(TXT_UserId.Text)
        '
        'ログイン画面をクローズする
        Me.Close()
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

End Class