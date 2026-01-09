
Public Class Message
    Public Enum MessageType As Integer
        SysErr
        AppErr
        Info
        Check
    End Enum
    Public Shared Function ShowMessage( _
    ByVal Owner As System.Windows.Forms.Form, _
    ByVal MsgType As MessageType, _
    ByVal Msg As String, _
    ByVal PrgNm As String) As System.Windows.Forms.DialogResult
        ' *********
        Dim rc As System.Windows.Forms.DialogResult = System.Windows.Forms.DialogResult.OK


        Select Case MsgType
            Case MessageType.Check
                rc = System.Windows.Forms.MessageBox.Show(Owner, _
                      Msg, PrgNm, System.Windows.Forms.MessageBoxButtons.YesNo, _
                            System.Windows.Forms.MessageBoxIcon.Question, _
                            System.Windows.Forms.MessageBoxDefaultButton.Button1)

            Case MessageType.Info
                System.Windows.Forms.MessageBox.Show(Owner, _
                      Msg, PrgNm, System.Windows.Forms.MessageBoxButtons.OK, _
                            System.Windows.Forms.MessageBoxIcon.Information, _
                            System.Windows.Forms.MessageBoxDefaultButton.Button1)
            Case MessageType.SysErr
                System.Windows.Forms.MessageBox.Show(Owner, _
                      Msg, PrgNm, System.Windows.Forms.MessageBoxButtons.OK, _
                            System.Windows.Forms.MessageBoxIcon.Error)
            Case MessageType.AppErr
                System.Windows.Forms.MessageBox.Show(Owner, _
                      Msg, PrgNm, System.Windows.Forms.MessageBoxButtons.OK, _
                            System.Windows.Forms.MessageBoxIcon.Error, _
                            System.Windows.Forms.MessageBoxDefaultButton.Button1)
        End Select

        Return rc

    End Function
    Public Shared Function ShowMessage( _
     ByVal Owner As System.Windows.Forms.Form, _
    ByVal MsgType As MessageType, _
    ByVal Msg As String, _
    ByVal PrgNm As String, _
    ByVal ErrProvider As System.Windows.Forms.ErrorProvider, _
    ByVal ctrl As System.Windows.Forms.Control) As System.Windows.Forms.DialogResult
        ' *********
        Dim rc As System.Windows.Forms.DialogResult = System.Windows.Forms.DialogResult.OK
        rc = ShowMessage(Owner, MsgType, Msg, PrgNm)
        ErrProvider.SetError(ctrl, Msg)
        ShowMessage = rc
    End Function

    Public Shared SystemError() As String = _
    { _
        "テーブル内にレコードが存在しません。", _
        "データセット内にテーブルが存在しません。", _
        "ストアドプロシージャが実行できません。", _
        ""}    ' end
    Public Shared ApplicationError() As String = _
    { _
        "コード０は入力できません。", _
        "未入力です。", _
        ""}    ' end

End Class
