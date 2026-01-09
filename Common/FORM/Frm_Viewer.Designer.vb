<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Viewer
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.VIW_Report = New GrapeCity.ActiveReports.Viewer.Win.Viewer()
        Me.SuspendLayout()
        '
        'VIW_Report
        '
        Me.VIW_Report.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.VIW_Report.CurrentPage = 0
        Me.VIW_Report.Location = New System.Drawing.Point(0, 0)
        Me.VIW_Report.Name = "VIW_Report"
        Me.VIW_Report.PreviewPages = 0
        '
        '
        '
        '
        '
        '
        Me.VIW_Report.Sidebar.ParametersPanel.ContextMenu = Nothing
        Me.VIW_Report.Sidebar.ParametersPanel.Width = 200
        '
        '
        '
        Me.VIW_Report.Sidebar.SearchPanel.ContextMenu = Nothing
        Me.VIW_Report.Sidebar.SearchPanel.Width = 200
        '
        '
        '
        Me.VIW_Report.Sidebar.ThumbnailsPanel.ContextMenu = Nothing
        Me.VIW_Report.Sidebar.ThumbnailsPanel.Width = 200
        '
        '
        '
        Me.VIW_Report.Sidebar.TocPanel.ContextMenu = Nothing
        Me.VIW_Report.Sidebar.TocPanel.Width = 200
        Me.VIW_Report.Sidebar.Width = 200
        Me.VIW_Report.Size = New System.Drawing.Size(1004, 722)
        Me.VIW_Report.TabIndex = 0
        '
        'Frm_Viewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1004, 722)
        Me.Controls.Add(Me.VIW_Report)
        Me.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.KeyPreview = True
        Me.Name = "Frm_Viewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Viewer"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents VIW_Report As GrapeCity.ActiveReports.Viewer.Win.Viewer
End Class
