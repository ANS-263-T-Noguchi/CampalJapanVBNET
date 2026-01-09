Namespace Control.DataGrid

    Public Class CodeAssistanceForm
        Inherits System.Windows.Forms.Form
        Private codewidth As Long = 80
        Private commentwidth As Long = 200
        Public Property PREKEY() As String
            Get
                Return Me.lblSelectNo.Text
            End Get
            Set(ByVal Value As String)
                Me.lblSelectNo.Text = Value
            End Set
        End Property

        Public ReadOnly Property selectDataRowView() As System.Data.DataRowView

            Get
                'Dim wds As System.Data.DataSet = DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)
                'Dim table As DataTable = wds.Tables(Me.DataGrid.DataMember)

                'Dim cm As System.Windows.Forms.CurrencyManager _
                ' = Me.BindingContext(wds.Tables(Me.DataGrid.DataMember))
                Dim cm As System.Windows.Forms.CurrencyManager _
                 = Me.BindingContext(Me.DataGrid.DataSource)
                Dim drv As DataRowView = DirectCast(cm.List(Me.DataGrid.CurrentCell.RowNumber), System.Data.DataRowView)

                Return (drv)

            End Get

        End Property
#Region " Windows フォーム デザイナで生成されたコード "

        Public Sub New()
            MyBase.New()

            ' この呼び出しは Windows フォーム デザイナで必要です。
            InitializeComponent()

            ' InitializeComponent() 呼び出しの後に初期化を追加します。

        End Sub

        ' Form は、コンポーネント一覧に後処理を実行するために dispose をオーバーライドします。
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
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents PnlComment As System.Windows.Forms.Panel
        Friend WithEvents CommentLabel As Common.Label.LargeText
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents btnClear As System.Windows.Forms.Button
        Friend WithEvents DataGrid As Common.Control.DataGrid.ExGrid
        Friend WithEvents Panel3 As System.Windows.Forms.Panel
        Friend WithEvents lblSelectNo As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.SuspendLayout()
            '
            'CodeAssistanceForm
            '
            Me.ClientSize = New System.Drawing.Size(275, 312)
            Me.Name = "CodeAssistanceForm"
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private _sortDecending As Boolean
        <System.ComponentModel.Browsable(True) _
        , System.ComponentModel.Category("カスタム") _
        , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
        Public Property SortDicending() As Boolean

            Get
                Return Me._sortDecending
            End Get

            Set(ByVal Value As Boolean)
                Me._sortDecending = Value
            End Set

        End Property


        Private storedName As String
        Public Sub showAssistance(ByVal title As String, ByVal stdName As String, ByVal connection As String, ByVal owner As System.Windows.Forms.Control)
            Me.storedName = stdName

            Try
                If stdName.Length > 0 Then

                    Dim SqlConnection As System.Data.SqlClient.SqlConnection _
                    = New System.Data.SqlClient.SqlConnection(connection)

                    SqlConnection.Open()

                    Try

                        Dim cmd As System.Data.SqlClient.SqlCommand

                        cmd = New System.Data.SqlClient.SqlCommand( _
                                stdName, SqlConnection)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@RETURN_VALUE", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.ReturnValue, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
                        cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@STATUS", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
                        cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ERROR", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
                        cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ROWCOUNT", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
                        cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@MESSAGE", System.Data.SqlDbType.VarChar, 80, System.Data.ParameterDirection.Output, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))

                        Dim sda As System.Data.SqlClient.SqlDataAdapter _
                            = New System.Data.SqlClient.SqlDataAdapter(cmd)

                        Dim ds As System.Data.DataSet = New System.Data.DataSet

                        sda.Fill(ds, "TABLE")

                        If ds.Tables.Count = 0 Then
                            Throw New System.Exception( _
                                        "データがありません。")
                        ElseIf ds.Tables("TABLE").Rows.Count = 0 Then
                            Throw New System.Exception(
                                        "データがありません。")
                        Else

                            If stdName.Equals("SPC_TEKIYOU_REF") Then
                                setTableStyle2("TABLE", title, stdName)        ' データグリッドのスタイル設定
                            Else
                                setTableStyle("TABLE", title, stdName)        ' データグリッドのスタイル設定
                            End If
                            Me.SuspendLayout()

                            Me.DataGrid.DataSource = Nothing
                            Me.DataGrid.DataMember = Nothing

                            Me.DataGrid.DataSource = ds.Tables("TABLE")
                            'Me.DataGrid.DataMember = "TABLE"

                            Dim view As DataView = ds.Tables("TABLE").DefaultView
                            view.AllowNew = False
                            view.AllowDelete = False
                            view.AllowEdit = False

                            Me.ResumeLayout()

                            Me.lblSelectNo.Text = ""
                            Me.DataGrid.Select(0)                               ' 選択
                            Me.SetSearchRow(Me.DataGrid.DataSource)


                        End If
                        Me.ShowDialog(owner)

                        'Catch pex As Common.applicationControl.processbase.processException
                        '    Common.Message.ShowMessage(Message.MessageType.AppErr, Common.Message.ApplicationError(2) + pex.msg, Me.Name)

                    Catch ex As Exception
                        'Common.Message.ShowMessage(Message.MessageType.AppErr, Common.Message.ApplicationError(2) + ex.Message, Me.Name)
                        System.Windows.Forms.MessageBox.Show(ex.Message, "エラー", Windows.Forms.MessageBoxButtons.OK, Windows.Forms.MessageBoxIcon.Error)

                    Finally
                        SqlConnection.Close()
                    End Try


                End If

            Catch ex As Exception

            End Try

        End Sub
        Public Sub showAssistance(ByVal title As String, ByVal stdName As String, ByVal connection As String, ByVal owner As System.Windows.Forms.Control, _
        ByVal Width As Integer, ByVal Height As Integer, ByVal left As Integer, ByVal top As Integer, ByVal codewidth As Integer, ByVal commenctwidth As Integer)



            If top > 0 Then
                Me.Top = top
            End If

            If Height > 0 Then
                Me.Height = Height
            End If
            If Width > 0 Then
                Me.Width = Width
            End If

            If left + Me.Width > owner.Parent.Left + owner.Parent.Width Then
                Me.Left = owner.Parent.Left + owner.Parent.Width - (Me.Width + 10)
            Else
                Me.Left = left

            End If

            If codewidth > 0 Then

                Me.codewidth = codewidth
            End If
            If commentwidth > 0 Then
                Me.commentwidth = commentwidth
            End If

            Me.showAssistance(title, stdName, connection, owner)

        End Sub
        Public Sub showAssistance(ByVal title As String, ByVal stdName As String, ByVal connection As String, ByVal owner As System.Windows.Forms.Control, ByVal cmd As SqlClient.SqlCommand, _
                                ByVal Width As Integer, ByVal Height As Integer, ByVal left As Integer, ByVal top As Integer, ByVal codewidth As Integer, ByVal commenctwidth As Integer)

            '    Me.Left = left
            If top > 0 Then
                Me.Top = top
            End If

            If Height > 0 Then
                Me.Height = Height
            End If
            If Width > 0 Then
                Me.Width = Width
            End If

            If left + Me.Width > owner.Parent.Left + owner.Parent.Width Then
                Me.Left = owner.Parent.Left + owner.Parent.Width - (Me.Width + 10)
            Else
                Me.Left = left

            End If

            If codewidth > 0 Then

                Me.codewidth = codewidth
            End If
            If commentwidth > 0 Then
                Me.commentwidth = commentwidth
            End If

            Me.showAssistance(title, stdName, connection, owner, cmd)

        End Sub
        Public Sub showAssistance(ByVal title As String, ByVal stdName As String, ByVal connection As String, ByVal owner As System.Windows.Forms.Control, ByVal cmd As SqlClient.SqlCommand)

            Try
                If stdName.Length > 0 Then

                    Dim SqlConnection As System.Data.SqlClient.SqlConnection _
                    = New System.Data.SqlClient.SqlConnection(connection)

                    SqlConnection.Open()

                    Try
                        cmd.Connection = SqlConnection

                        Dim sda As System.Data.SqlClient.SqlDataAdapter _
                            = New System.Data.SqlClient.SqlDataAdapter(cmd)

                        Dim ds As System.Data.DataSet = New System.Data.DataSet

                        sda.Fill(ds, "TABLE")

                        If ds.Tables.Count = 0 Then
                            Throw New System.Exception("データがありません。")
                        ElseIf ds.Tables("TABLE").Rows.Count = 0 Then
                            Throw New System.Exception("データがありません。")
                        Else
                            If stdName.Equals("SPC_TEKIYOU_REF") Then
                                setTableStyle2("TABLE", title, stdName)        ' データグリッドのスタイル設定
                            Else
                                setTableStyle("TABLE", title, stdName)        ' データグリッドのスタイル設定
                            End If
                            Me.SuspendLayout()

                            Me.DataGrid.DataSource = Nothing
                            Me.DataGrid.DataMember = Nothing

                            Me.DataGrid.DataSource = ds.Tables("TABLE")
                            'Me.DataGrid.DataMember = "TABLE"

                            Dim view As DataView = ds.Tables("TABLE").DefaultView
                            view.AllowNew = False
                            view.AllowDelete = False
                            view.AllowEdit = False

                            Me.ResumeLayout()
                            Me.lblSelectNo.Text = ""
                            Me.DataGrid.Select(0)                               ' 選択
                            Me.SetSearchRow(Me.DataGrid.DataSource)


                        End If
                        Me.ShowDialog(owner)

                        'Catch pex As Common.applicationControl.processbase.processException
                        '    Common.Message.ShowMessage(Message.MessageType.AppErr, Common.Message.ApplicationError(2) + pex.msg, Me.Name)

                    Catch ex As Exception
                        System.Windows.Forms.MessageBox.Show(ex.Message, "エラー", Windows.Forms.MessageBoxButtons.OK, Windows.Forms.MessageBoxIcon.Error)



                    Finally
                        SqlConnection.Close()
                    End Try


                End If
            Catch ex As Exception

            End Try

        End Sub

        Public Event DataSelect(ByVal selectedRow As System.Data.DataRowView)
        Private _ownerControl As System.Windows.Forms.Control
        Private Sub setTableStyle(ByVal dataMember As String, ByVal titlename As String, ByVal storedName As String)

            Dim spc As String = _
                DirectCast(storedName, System.String)

            Dim tableStyle As System.Windows.Forms.DataGridTableStyle _
                    = New System.Windows.Forms.DataGridTableStyle
            Me.Text = titlename
            'Me.DataGrid.CaptionText = titlename

            tableStyle.AllowSorting = True
            'tableStyle.AlternatingBackColor = System.Drawing.Color.FromArgb(200, 230, 230)
            tableStyle.MappingName = dataMember
            tableStyle.RowHeadersVisible = False
            'tableStyle.RowHeaderWidth = 50
            tableStyle.PreferredRowHeight = 30
            tableStyle.ReadOnly = True

            Dim columnStyle01 As System.Windows.Forms.DataGridTextBoxColumn = New Common.DataGrid.TableStyle.NotEditTextBox
            columnStyle01.MappingName = "CODE"
            columnStyle01.HeaderText = "コード"
            columnStyle01.Width = Me.codewidth

            columnStyle01.NullText = ""
            columnStyle01.ReadOnly = True

            tableStyle.GridColumnStyles.Add(columnStyle01)

            Dim columnStyle03 As System.Windows.Forms.DataGridTextBoxColumn = New Common.DataGrid.TableStyle.NotEditTextBox
            columnStyle03.MappingName = "BIKOU"
            columnStyle03.HeaderText = "科目"
            columnStyle03.Width = Me.commentwidth - 100

            columnStyle03.NullText = ""
            columnStyle03.ReadOnly = True

            tableStyle.GridColumnStyles.Add(columnStyle03)

            Dim columnStyle02 As System.Windows.Forms.DataGridTextBoxColumn = New Common.DataGrid.TableStyle.NotEditTextBox
            columnStyle02.MappingName = "COMMENT"
            columnStyle02.HeaderText = "名称"
            columnStyle02.Width = Me.commentwidth

            columnStyle02.NullText = ""
            columnStyle02.ReadOnly = True

            tableStyle.GridColumnStyles.Add(columnStyle02)




            Me.DataGrid.TableStyles.Clear()
            Me.DataGrid.TableStyles.Add(tableStyle)

        End Sub

        Private Sub setTableStyle2(ByVal dataMember As String, ByVal titlename As String, ByVal storedName As String)

            Dim spc As String = _
                DirectCast(storedName, System.String)

            Dim tableStyle As System.Windows.Forms.DataGridTableStyle _
                    = New System.Windows.Forms.DataGridTableStyle
            Me.Text = titlename
            'Me.DataGrid.CaptionText = titlename

            tableStyle.AllowSorting = True
            'tableStyle.AlternatingBackColor = System.Drawing.Color.FromArgb(200, 230, 230)
            tableStyle.MappingName = dataMember
            tableStyle.RowHeadersVisible = False
            'tableStyle.RowHeaderWidth = 50
            tableStyle.PreferredRowHeight = 30
            tableStyle.ReadOnly = True

            Dim columnStyle01 As System.Windows.Forms.DataGridTextBoxColumn = New Common.DataGrid.TableStyle.NotEditTextBox
            columnStyle01.MappingName = "COMMENT"
            columnStyle01.HeaderText = "名称"
            columnStyle01.Width = Me.codewidth

            columnStyle01.NullText = ""
            columnStyle01.ReadOnly = True

            tableStyle.GridColumnStyles.Add(columnStyle01)

            'Dim columnStyle02 As System.Windows.Forms.DataGridTextBoxColumn = New Common.DataGrid.TableStyle.NotEditTextBox
            'columnStyle02.MappingName = "COMMENT"
            'columnStyle02.HeaderText = "名称"
            'columnStyle02.Width = Me.commentwidth

            'columnStyle02.NullText = ""
            'columnStyle02.ReadOnly = True

            'tableStyle.GridColumnStyles.Add(columnStyle02)



            Me.DataGrid.TableStyles.Clear()
            Me.DataGrid.TableStyles.Add(tableStyle)

        End Sub


        Private Sub CodeAssistanceForm_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed

            Me.DataGrid.DataSource = Nothing
            Me.DataGrid.TableStyles.Clear()
            Me.Visible = False

            'Me.Dispose()
        End Sub

        'Private Sub CodeAssistanceForm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        '    Select Case e.KeyCode
        '        Case Windows.Forms.Keys.Up
        '            If Me.DataGrid.CurrentRowIndex > 0 Then

        '                Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '                Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex - 1)
        '                'Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex - 1
        '            End If
        '        Case Windows.Forms.Keys.Down
        '            Dim wds As System.Data.DataSet = DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)
        '            If Me.DataGrid.CurrentRowIndex < wds.Tables(Me.DataGrid.DataMember).Rows.Count - 1 Then

        '                Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '                Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex + 1)
        '                'Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex + 1

        '            End If
        '        Case Windows.Forms.Keys.Escape
        '            Me.Close()
        '        Case Windows.Forms.Keys.Enter
        '            RaiseEvent DataSelect(selectDataRowView())
        '    End Select
        '    e.Handled = True

        'End Sub
        'Public Sub SelectNext()
        '    Me.DataGrid.SelectNext()
        'End Sub
        'Public Sub SelectPrev()
        '    Me.DataGrid.SelectPrev()
        'End Sub
        Public Sub SelecRow()

            '    Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)

        End Sub


        'Private Sub DataGrid_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DataGrid.KeyDown
        '    Select Case e.KeyCode
        '        Case Windows.Forms.Keys.Up
        '            If Me.DataGrid.CurrentRowIndex > 0 Then

        '                Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '                Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex - 1)
        '                Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex - 1
        '            End If
        '        Case Windows.Forms.Keys.Down
        '            Dim wds As System.Data.DataSet = DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)
        '            If Me.DataGrid.CurrentRowIndex < wds.Tables(Me.DataGrid.DataMember).Rows.Count - 1 Then

        '                Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '                Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex + 1)
        '                Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex + 1

        '            End If
        '        Case Windows.Forms.Keys.Escape
        '            Me.Close()
        '        Case Windows.Forms.Keys.Enter
        '            RaiseEvent DataSelect(selectDataRowView())
        '        Case Windows.Forms.Keys.PageDown
        '            'Dim RowCnt As Long
        '            'RowCnt = DataGrid.BindingContext(DataGrid.DataSource, DataGrid.DataMember).Count


        '            '' *** 位置の変換
        '            'Dim hitTestInfo As System.Windows.Forms.DataGrid.HitTestInfo = DataGrid.HitTest(0, 0)

        '            '' *** データセットの取得
        '            'Dim ds As System.Data.DataSet = _
        '            '        DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)

        '            '' *** テーブルの取得
        '            'Dim table As System.Data.DataTable = ds.Tables(Me.DataGrid.DataMember)

        '            '' **********************************************************************
        '            ''' *** データと表示の管理オブジェクト取得
        '            ''Dim cm As System.Windows.Forms.CurrencyManager = _
        '            ''        DirectCast(Me.BindingContext(table), _
        '            ''                    System.Windows.Forms.CurrencyManager)
        '            ''' *** データのデータセット上の位置の取得
        '            ''Dim drv As System.Data.DataRowView = _
        '            ''        DirectCast(cm.List(hitTestInfo.Row), System.Data.DataRowView)
        '            '' **********************************************************************
        '            'DataGrid.SetTopRow(hitTestInfo.Row + RowCnt)

        '    End Select
        'End Sub

        Protected Overrides Function IsInputKey(ByVal keyData As System.Windows.Forms.Keys) As Boolean
            Return True
        End Function

        'Private Sub DataGrid_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles DataGrid.Paint
        '    DataGrid.TopMost = True

        'End Sub

        'Private Sub CodeAssistanceForm_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
        '    'Me.TopMost = True
        'End Sub

        'Private Sub DataGrid_DataSelect() Handles DataGrid.DataSelect
        '    RaiseEvent DataSelect(selectDataRowView())

        'End Sub

        'Private Sub DataGrid_WindowClose() Handles DataGrid.WindowClose
        '    Me.Close()
        'End Sub

        Private Sub CodeAssistanceForm_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
            Me.InvokePaint(Me.DataGrid, e)

        End Sub

        'Private Sub CodeAssistanceForm_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles MyBase.KeyPress
        '    'Me.Update()
        'End Sub
        Public Event HideForm()


        Private Sub DataGrid_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DataGrid.KeyUp

        End Sub

        Private Sub DataGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DataGrid.Click

            Try
                ' *** クリックされた位置の取得
                Dim p As System.Drawing.Point = _
                            Me.DataGrid.PointToClient(System.Windows.Forms.Cursor.Position)

                ' *** 位置の変換
                Dim hitTestInfo As System.Windows.Forms.DataGrid.HitTestInfo = DataGrid.HitTest(p)

                ' *** データセットの取得
                'Dim ds As System.Data.DataSet = _
                '        DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)

                ' *** テーブルの取得
                'Dim table As System.Data.DataTable = ds.Tables(Me.DataGrid.DataMember)

                ' **********************************************************************
                '' *** データと表示の管理オブジェクト取得
                'Dim cm As System.Windows.Forms.CurrencyManager = _
                '        DirectCast(Me.BindingContext(table), _
                '                    System.Windows.Forms.CurrencyManager)
                '' *** データのデータセット上の位置の取得
                'Dim drv As System.Data.DataRowView = _
                '        DirectCast(cm.List(hitTestInfo.Row), System.Data.DataRowView)
                ' **********************************************************************
                If hitTestInfo.Type = Windows.Forms.DataGrid.HitTestType.Cell Then
                    If hitTestInfo.Row >= 0 Then
                        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)

                        Me.DataGrid.Select(hitTestInfo.Row)

                        RaiseEvent DataSelect(selectDataRowView())

                        RaiseEvent HideForm()

                    End If
                End If
            Catch ex As Exception


            End Try

        End Sub

        Private Sub CodeAssistanceForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.CommentLabel.Text = "検索結果：" & _
                                "Ｅｎｔｅｒ／クリック ⇒ 選択 Ｆ１２／Ｅｓｃ" _
                                & " ⇒ 閉じる"

        End Sub

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            RaiseEvent HideForm()

        End Sub


        'Private Sub DataGrid_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DataGrid.KeyDown
        '    If e.KeyCode = Windows.Forms.Keys.Up Then
        '        If Me.DataGrid.CurrentRowIndex = 0 Then
        '            If TypeOf Me.DataGrid.DataSource Is DataTable Then
        '                Me.DataGrid.SetTopRow(CType(Me.DataGrid.DataSource, DataTable).Rows.Count - 1)
        '            ElseIf TypeOf Me.DataGrid.DataSource Is DataSet Then
        '                Me.DataGrid.SetTopRow(CType(Me.DataGrid.DataSource, DataSet).Tables(0).Rows.Count - 1)
        '            End If
        '        Else
        '            Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
        '        End If
        '        e.Handled = True

        '    ElseIf e.KeyCode = Windows.Forms.Keys.Down Then
        '        If Me.DataGrid.CurrentRowIndex = CType(Me.DataGrid.DataSource, DataTable).Rows.Count - 1 Then
        '            Me.DataGrid.SetTopRow(0)
        '        Else
        '            Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
        '        End If

        '        e.Handled = True
        '    End If

        'End Sub

        Private Sub CodeAssistanceForm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

            Dim flg As Boolean = False
            Select Case e.KeyCode
                Case Windows.Forms.Keys.D0, Windows.Forms.Keys.NumPad0
                    Me.lblSelectNo.Text += "0"
                    flg = True
                Case Windows.Forms.Keys.D1, Windows.Forms.Keys.NumPad1
                    Me.lblSelectNo.Text += "1"
                    flg = True

                Case Windows.Forms.Keys.D2, Windows.Forms.Keys.NumPad2
                    Me.lblSelectNo.Text += "2"
                    flg = True
                Case Windows.Forms.Keys.D3, Windows.Forms.Keys.NumPad3
                    Me.lblSelectNo.Text += "3"
                    flg = True
                Case Windows.Forms.Keys.D4, Windows.Forms.Keys.NumPad4
                    Me.lblSelectNo.Text += "4"
                    flg = True
                Case Windows.Forms.Keys.D5, Windows.Forms.Keys.NumPad5
                    Me.lblSelectNo.Text += "5"
                    flg = True
                Case Windows.Forms.Keys.D6, Windows.Forms.Keys.NumPad6
                    Me.lblSelectNo.Text += "6"
                    flg = True
                Case Windows.Forms.Keys.D7, Windows.Forms.Keys.NumPad7
                    Me.lblSelectNo.Text += "7"
                    flg = True
                Case Windows.Forms.Keys.D8, Windows.Forms.Keys.NumPad8
                    Me.lblSelectNo.Text += "8"
                    flg = True
                Case Windows.Forms.Keys.D9, Windows.Forms.Keys.NumPad9
                    Me.lblSelectNo.Text += "9"

                    flg = True
                Case Windows.Forms.Keys.Back
                    If Me.lblSelectNo.Text.Length > 0 Then
                        Me.lblSelectNo.Text = Me.lblSelectNo.Text.Substring(0, Me.lblSelectNo.Text.Length - 1)
                        flg = True
                    End If
                Case Windows.Forms.Keys.Up
                    If Not e.Control Then
                        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
                        If Me.DataGrid.CurrentRowIndex = 0 Then
                            If TypeOf Me.DataGrid.DataSource Is DataTable Then
                                Me.DataGrid.SetTopRow(CType(Me.DataGrid.DataSource, DataTable).Rows.Count - 1)
                            ElseIf TypeOf Me.DataGrid.DataSource Is DataSet Then
                                Me.DataGrid.SetTopRow(CType(Me.DataGrid.DataSource, DataSet).Tables(0).Rows.Count - 1)
                            End If
                        Else
                            Me.DataGrid.CurrentRowIndex -= 1
                            Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
                        End If
                        e.Handled = True

                    End If
                Case Windows.Forms.Keys.Down
                    If Not e.Control Then
                        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
                        If Me.DataGrid.CurrentRowIndex = CType(Me.DataGrid.DataSource, DataTable).Rows.Count - 1 Then
                            Me.DataGrid.SetTopRow(0)
                        Else
                            Me.DataGrid.CurrentRowIndex += 1
                            Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
                        End If
                        e.Handled = True
                    End If


            End Select
            If flg Then

                If Me.lblSelectNo.Text.Length >= 0 Then
                    Me.SetSearchRow(Me.DataGrid.DataSource)
                End If

            End If

        End Sub
        Public Sub SetSearchRow(ByVal dt As DataTable)

            Try
                Dim aRows As DataRow() = dt.Select("CODE Like '" & Me.lblSelectNo.Text & "%'")
                If Not (aRows Is Nothing) Then
                    If aRows.Length > 0 Then
                        Dim key As String = aRows(0)(0)
                        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
                        Me.DataGrid.SetTopRow(Me.DataGridBinarySearch(CType(Me.DataGrid.DataSource, DataTable), key, 0, CType(Me.DataGrid.DataSource, DataTable).Rows.Count - 1, Me.SortDicending))

                    End If
                End If

            Catch ex As Exception

            End Try

        End Sub

        Public Sub SetSearchRow(ByVal ds As DataSet)
            Me.SetSearchRow(CType(Me.DataGrid.DataSource, DataSet).Tables(0))
        End Sub
        Private Function DataGridBinarySearch(ByVal dt As DataTable, ByVal key As String, ByVal startindex As Integer, ByVal endindex As Integer, ByVal decending As Boolean) As Integer
            Dim index As Integer
            Try

                Dim flg As Integer = 0
                If decending Then
                    index = Fix(endindex - ((endindex - startindex) / 2))
                    flg = -1
                Else
                    index = endindex - ((endindex - startindex) / 2)

                    flg = 1
                End If

                If TypeOf dt.Rows(index)("CODE") Is Decimal Then
                    If endindex <= startindex _
                    Or CType(dt.Rows(index)("CODE"), Decimal) = Decimal.Parse(key) Then
                    Else
                        Select Case CType(dt.Rows(index)("CODE"), Decimal).CompareTo(Decimal.Parse(key)) * flg
                            Case -1
                                index = Me.DataGridBinarySearch(dt, key, index + 1, endindex, Me.SortDicending)
                            Case 1
                                index = Me.DataGridBinarySearch(dt, key, index - 1, endindex, Me.SortDicending)
                        End Select
                    End If
                ElseIf TypeOf dt.Rows(index)("CODE") Is String Then
                    If endindex <= startindex _
                    Or String.Compare(CType(dt.Rows(index)("CODE"), String), key) = 0 Then
                    Else
                        Select Case String.Compare(CType(dt.Rows(index)("CODE"), String), key) * flg
                            Case -1
                                index = Me.DataGridBinarySearch(dt, key, index + 1, endindex, Me.SortDicending)
                            Case 1
                                index = Me.DataGridBinarySearch(dt, key, startindex, index - 1, Me.SortDicending)
                        End Select
                    End If
                End If

            Catch ex As Exception

            End Try
            Return index

        End Function

        Private Function DataGridBinarySearch(ByVal dt As DataTable, ByVal key As String, ByVal startindex As Integer, ByVal endindex As Integer) As Integer
            Return Me.DataGridBinarySearch(dt, key, startindex, endindex, False)
        End Function


        Private Sub CodeAssistanceForm_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyUp
            If Me.ActiveControl Is Nothing Then
                Me.DataGrid.Focus()
            Else
                If Not Me.ActiveControl.Name = Me.DataGrid.Name Then
                    Me.DataGrid.Focus()
                End If
            End If
            Select Case e.KeyCode

                Case Windows.Forms.Keys.Up

                Case Windows.Forms.Keys.End
                    'If e.Control Then
                    '    Me.DataGrid.Select(Me.DataGrid.)

                    'Else
                    '    Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)

                    'End If
                    'e.Handled = True
                Case Windows.Forms.Keys.Home
                    'If e.Control Then
                    '    Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)

                    'Else
                    '    Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)

                    'End If
                    'e.Handled = True
                Case Windows.Forms.Keys.Escape
                    If Not e.Control Then

                        RaiseEvent HideForm()
                        e.Handled = True
                    End If

                Case Windows.Forms.Keys.Enter
                    If Not e.Control Then

                        Me.SuspendLayout()

                        RaiseEvent DataSelect(selectDataRowView())

                        Me.DataGrid.DataSource = Nothing

                        RaiseEvent HideForm()

                        Me.ResumeLayout()
                        e.Handled = True
                    End If

                Case Windows.Forms.Keys.PageDown
                    ' *** 位置の変換
                    'Dim hitTestInfo As System.Windows.Forms.DataGrid.HitTestInfo _
                    '        = DataGrid.HitTest(0, DataGrid.he)


                    'Dim RowCnt As Long = DataGrid.BindingContext(DataGrid.DataSource, DataGrid.DataMember).Count
                    'Dim wds As System.Data.DataSet = DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)
                    'rowcnt = Me.DataGrid.CurrentRowIndex + RowCnt
                    'If wds.Tables(0).Rows.Count < rowcnt Then

                    '    rowcnt = wds.Tables(0).Rows.Count - 1

                    'End If
                    If Not e.Control Then

                        Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
                        e.Handled = True
                    End If

                Case Windows.Forms.Keys.PageUp

                    'Dim RowCnt As Long = DataGrid.BindingContext(DataGrid.DataSource, DataGrid.DataMember).Count
                    'rowcnt = Me.DataGrid.CurrentRowIndex - RowCnt
                    'If rowcnt < 0 Then

                    '    rowcnt = 0
                    'End If
                    If Not e.Control Then
                        Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex)
                        e.Handled = True
                    End If

            End Select

        End Sub

        Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
            Me.lblSelectNo.Text = ""
            Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
            Me.DataGrid.SetTopRow(0)
        End Sub
        Dim FIRST As Boolean = True
        Private Sub CodeAssistanceForm_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
            If FIRST Then
                Me.DataGrid.Focus()
            End If
        End Sub
    End Class
End Namespace
