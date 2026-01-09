Imports GrapeCity.ActiveReports 
Imports GrapeCity.ActiveReports.Document 

Public Class PR_DL010 

    Private Sub ActiveReport1_DataInitialize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.DataInitialize
        ' データバインディングで使用するフィールドを準備します。
        Fields.Add("KRKIN")
        Fields.Add("KSKIN")
        Fields("KRKIN").Value = 0
        Fields("KSKIN").Value = 0
        lbl作成日時.Text = "作成日時" & Space(1) & Now.ToString("yy/MM/dd HH:mm:ss")
    End Sub


    'Private Sub ActiveReport1_FetchData(ByVal sender As Object, ByVal eArgs As DataDynamics.ActiveReports.ActiveReport.FetchEventArgs) Handles MyBase.FetchData
    '    If Me.Fields("CRKBN").Value = 1 Then
    '        Fields("KRKIN").Value = Fields("KRKIN").Value + Me.Fields("KINGAKU").Value
    '    Else
    '        Fields("KSKIN").Value = Fields("KSKIN").Value + Me.Fields("KINGAKU").Value
    '    End If
    'End Sub
    Private Sub PR_DL010_FetchData(sender As Object, eArgs As SectionReport.FetchEventArgs) Handles Me.FetchData
        If Me.Fields("CRKBN").Value = 1 Then
            Fields("KRKIN").Value = Fields("KRKIN").Value + Me.Fields("KINGAKU").Value
        Else
            Fields("KSKIN").Value = Fields("KSKIN").Value + Me.Fields("KINGAKU").Value
        End If
    End Sub
    Private Sub GH_OPERATOR_AfterPrint(ByVal sender As Object, ByVal e As System.EventArgs) Handles GH_OPERATOR.AfterPrint
        'Fields("KRKIN").Value = 0
        'Fields("KSKIN").Value = 0
    End Sub


    Private Sub GF_OPERETOR_AfterPrint(ByVal sender As Object, ByVal e As System.EventArgs) Handles GF_OPERETOR.AfterPrint
        Fields("KRKIN").Value = 0
        Fields("KSKIN").Value = 0
    End Sub


End Class
