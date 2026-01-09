Public Class ProcessException
        Inherits System.Exception


        Public msg As String
        Public errNo As Integer
        Public programName As String
        Public functionName As String
        Public sender As System.Windows.Forms.Control
        Sub New(ByVal sender As System.Windows.Forms.Control, ByVal msg As String, ByVal errno As Integer, ByVal programName As String, ByVal functionName As String)
            Me.sender = sender
            Me.msg = msg
            Me.errNo = errno
            Me.programName = programName
            Me.functionName = functionName

        End Sub
        Sub New(ByVal sender As System.Windows.Forms.Control, ByVal msg As String, ByVal programName As String, ByVal functionName As String)
            Me.sender = sender
            Me.msg = msg
            Me.errNo = 0
            Me.programName = programName
            Me.functionName = functionName

        End Sub
End Class

Public Class processSuccess
    Inherits System.Exception


    Public msg As String
    Public functionName As String
    Public programName As String
    Public sender As System.Windows.Forms.Control
    Sub New(ByVal sender As System.Windows.Forms.Control, ByVal msg As String, ByVal programName As String, ByVal functionName As String)
        Me.sender = sender
        Me.msg = msg
        Me.functionName = functionName
        Me.programName = programName

    End Sub


End Class


