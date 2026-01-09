Namespace Control.DataGrid
    Public Class ExGrid
        Inherits System.Windows.Forms.DataGrid

#Region " Windows フォーム デザイナで生成されたコード "

        Public Sub New()
            MyBase.New()

            ' この呼び出しは Windows フォーム デザイナで必要です。
            InitializeComponent()

            ' InitializeComponent() 呼び出しの後に初期化を追加します。

        End Sub

        'UserControl はコンポーネント一覧を消去するために dispose をオーバーライドします。
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        ' Windows フォーム デザイナで必要です。
        Private components As System.ComponentModel.IContainer

        ' メモ : 以下のプロシージャは、Windows フォーム デザイナで必要です。
        'Windows フォーム デザイナを使って変更してください。  
        ' コード エディタを使って変更しないでください。
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        'Public Sub SetTopRow(ByVal rowNum As Integer)
        '    Dim args As New System.Windows.Forms.ScrollEventArgs( _
        '        System.Windows.Forms.ScrollEventType.LargeIncrement, rowNum)
        '    GridVScrolled(Me, args)
        'End Sub
        Public Event DataSelect()
        Public Event WindowClose()


        Protected Overrides Function IsInputKey(ByVal keyData As System.Windows.Forms.Keys) As Boolean
            Return True
        End Function
        Public Shadows Sub [Select](ByVal row As Integer)
            MyBase.Select(row)

        End Sub
        Public Sub SelectNext()
            If MyBase.CurrentRowIndex < MyBase.VisibleRowCount - 1 Then
                MyBase.Select(True, True)
                'MyBase.CurrentRowIndex = MyBase.CurrentRowIndex + 1
            End If
        End Sub
        Public Sub SelectPrev()
            If MyBase.CurrentRowIndex > 0 Then
                MyBase.Select(True, False)
                'MyBase.CurrentRowIndex = MyBase.CurrentRowIndex - 1
            End If
        End Sub

        'Private Sub ExGrid_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        '    Select Case e.KeyCode
        '        Case Windows.Forms.Keys.Up
        '            If Me.CurrentRowIndex > 0 Then
        '                'Me.SelectPrev()

        '                Me.UnSelect(Me.CurrentRowIndex)
        '                Me.Select(Me.CurrentRowIndex - 1)
        '                Me.CurrentRowIndex = Me.CurrentRowIndex - 1
        '            End If
        '        Case Windows.Forms.Keys.Down
        '            Dim wds As System.Data.DataSet = DirectCast(Me.DataSource, System.Data.DataSet)
        '            If Me.CurrentRowIndex < wds.Tables(Me.DataMember).Rows.Count - 1 Then
        '                'Me.SelectNext()

        '                Me.UnSelect(Me.CurrentRowIndex)
        '                Me.Select(Me.CurrentRowIndex + 1)
        '                Me.CurrentRowIndex = Me.CurrentRowIndex + 1

        '            End If
        '        Case Windows.Forms.Keys.Escape
        '        Case Windows.Forms.Keys.Enter
        '            RaiseEvent DataSelect()

        '    End Select
        '    e.Handled = True
        'End Sub


        Public Sub SetTopRow(ByVal rowNum As Integer)
            Dim args As New System.Windows.Forms.ScrollEventArgs( _
                System.Windows.Forms.ScrollEventType.LargeIncrement, rowNum)
            GridVScrolled(Me, args)
            Me.Select(rowNum)
            Me.CurrentRowIndex = rowNum
        End Sub


    End Class
End Namespace