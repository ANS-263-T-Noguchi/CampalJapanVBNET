Namespace DataGrid.TableStyle

    Public Class NotEditTextBox
        Inherits System.Windows.Forms.DataGridTextBoxColumn

        Public Sub New()
            MyBase.New()
        End Sub

        Protected Overloads Overrides Sub Edit( _
        ByVal source As System.Windows.Forms.CurrencyManager, _
        ByVal rowNum As Integer, _
        ByVal bounds As System.Drawing.Rectangle, _
        ByVal readOnlyFlg As Boolean, _
        ByVal instantText As String, _
        ByVal cellIsVisible As Boolean)


            Me.TextBox.Visible = False

        End Sub

    End Class
End Namespace
