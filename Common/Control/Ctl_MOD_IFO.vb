Imports System.Drawing

'****************************************************************************************************
'*
'* Summary         : 処理情報 / ログインユーザー情報表示
'*
'* Create Date     : 2015/07/31
'* Author          : S. Den
'*
'* Last Update     : 2016/08/11
'* Updater         : m.Togashi
'* Updated Contents: 現在のシステム処理日表示の追加/赤伝対応
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************

Public Class Ctl_MOD_IFO

#Region "Processing Code"
    ''' <summary>
    ''' ログインユーザー情報設定
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FNC_SET_IFO()
        Try
            LBL_User.Text = Utl_COM.C_USR_CD & ":" & Utl_COM.C_USR_NAM 'Utl_APPでユーザ名とIDを取得
            '
            'システムマスタからシステム処理日を表示
            LBL_DAY.Text = Format(UTL_MST.FNC_REF_S001_001, "yyyy/MM/dd")
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' モードラベル設定
    ''' </summary>
    ''' <param name="P1">モード (A:新規追加 / U:更新 / D:削除 / F:検索 / R:帳票 / M:メニュー / B:バッチ処理 / I:参照 )</param>
    ''' <remarks></remarks>
    Public Sub FNC_SET_MOD(ByVal P1 As String) 'モードの表示及び背景カラー
        Try
            Select Case P1
                Case "A" 'ADD
                    LBL_MODE.Text = CNS_COM.C_MOD_ADD_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_ADD_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_ADD_TXT_CLR
                Case "U" 'UPDATE
                    LBL_MODE.Text = CNS_COM.C_MOD_UPD_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_UPD_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_UPD_TXT_CLR
                Case "D" 'DELETE
                    LBL_MODE.Text = CNS_COM.C_MOD_DEL_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_DEL_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_DEL_TXT_CLR
                Case "F" 'FIND
                    LBL_MODE.Text = CNS_COM.C_MOD_FND_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_FND_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_FND_TXT_CLR
                Case "R" 'REPORT
                    LBL_MODE.Text = CNS_COM.C_MOD_RPT_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_RPT_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_RPT_TXT_CLR
                Case "M" 'MENU
                    LBL_MODE.Text = CNS_COM.C_MOD_MNU_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_FND_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_FND_TXT_CLR
                Case "B" 'BACH
                    LBL_MODE.Text = CNS_COM.C_MOD_BAC_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_BAC_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_BAC_TXT_CLR
                Case "I" 'INQUIRY
                    LBL_MODE.Text = CNS_COM.C_MOD_INQ_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_INQ_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_INQ_TXT_CLR

                    '2016/08/11追加 赤伝対応
                Case "UR" 'UPDATE(赤伝)
                    LBL_MODE.Text = CNS_COM.C_MOD_UPD_RED_MSG
                    LBL_MODE.BackColor = CNS_COM.C_MOD_UPD_CLR
                    LBL_MODE.ForeColor = CNS_COM.C_MOD_UPD_TXT_CLR

                Case Else
                    LBL_MODE.Text = ""
                    LBL_MODE.BackColor = Color.White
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

End Class
