Namespace Label
    Public Class LargeText
        Inherits System.Windows.Forms.UserControl
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Bindable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Overrides Property [Text]() As String

            Get
                Return Me.Label.Text
            End Get

            Set(ByVal Value As String)
                Me.Label.Text = Value
            End Set

        End Property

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
        Friend WithEvents Label As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label = New System.Windows.Forms.Label
            Me.SuspendLayout()
            '
            'Label
            '
            Me.Label.BackColor = System.Drawing.Color.SteelBlue
            Me.Label.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Label.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
            Me.Label.Location = New System.Drawing.Point(0, 0)
            Me.Label.Name = "Label"
            Me.Label.Size = New System.Drawing.Size(160, 32)
            Me.Label.TabIndex = 0
            Me.Label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'LargeText
            '
            Me.Controls.Add(Me.Label)
            Me.Name = "LargeText"
            Me.Size = New System.Drawing.Size(160, 32)
            Me.ResumeLayout(False)

        End Sub

#End Region

    End Class

End Namespace