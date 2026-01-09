Namespace Control.DataGrid
    <System.ComponentModel.ProvideProperty("StoredProcedureName", _
                GetType(System.Windows.Forms.Control)), _
        System.ComponentModel.ProvideProperty("GridTitle", _
                GetType(System.Windows.Forms.Control)), _
                System.ComponentModel.ProvideProperty("GridCmd", _
                GetType(System.Windows.Forms.Control)), _
                System.ComponentModel.ProvideProperty("GridCmd2", _
                GetType(System.Windows.Forms.Control)), _
                System.ComponentModel.ProvideProperty("SortDicendingTable", _
                GetType(System.Windows.Forms.Control))> _
    Public Class CodeAssistanceGrid
        Inherits System.Windows.Forms.UserControl
        Implements System.ComponentModel.IExtenderProvider

        Private preControl As System.Windows.Forms.Control
        Private preLeaveControl As System.Windows.Forms.Control
        Public savecontrol As System.Windows.Forms.Control = Nothing



        Private WithEvents _form As CodeAssistanceForm
        Private ReadOnly Property Form() As CodeAssistanceForm
            Get
                If _form Is Nothing Then
                    Me._form = New CodeAssistanceForm
                End If
                Return Me._form
            End Get
        End Property
        Public Sub showHelp(ByVal owner As System.Windows.Forms.Control, ByVal connection As String)
            Me.showHelp(connection)
        End Sub
        Public Sub HideHelp()
            Me.Form.Hide()
            Me.OwnerControl.Focus()
        End Sub
        Public Sub showHelp(ByVal connection As String)
            Dim stpname As String
            Dim titlename As String
            If (Me.preControl Is Nothing) Then
                If Me.preLeaveControl Is Nothing Then
                    If Me.savecontrol Is Nothing Then
                        Exit Sub

                    End If
                    preControl = Me.savecontrol
                Else
                    preControl = preLeaveControl
                End If
            End If
            Dim owner As System.Windows.Forms.Control = Me.preControl
            Me.OwnerControl = owner
            Select Case True
#If ELTABELLE1 Then
            Case TypeOf owner Is GrapeCity.Win.ElTabelle.Sheet   'エルタブレ
                    Dim elt As GrapeCity.Win.ElTabelle.Sheet
                    ' ストアド名称の取り出し

                    elt = DirectCast(owner, GrapeCity.Win.ElTabelle.Sheet)

                    stpname = GetStoredName(Me.StoredProcedureNameValues(owner), _
                            elt.ActivePosition.Column, elt.ActivePosition.Row)
                    If stpname = "" Then
                        Exit Sub
                    End If

                    stpname = stpname.Substring(2)
                    titlename = Me.GetTitleName(Me.GridTitles(owner), elt.ActivePosition.Column, elt.ActivePosition.Row)
#End If
                Case Else

                    stpname = Me.StoredProcedureNameValues(owner)
                    If stpname = "" Then
                        Exit Sub
                    End If
                    titlename = Me.GridTitles(owner)

            End Select
            If Me.DefaultHeight = 0 Then
                Me.Height = Me.OwnerControl.Height
            End If
            'Me.Form.SortDicending = Me.SortDicending
            Me.Form.SortDicending = Me.SortDicendingTable(owner)
            If stpname.Equals("@CMD") Then
                Me.Form.showAssistance(titlename, stpname, connection, Me.OwnerControl, Me.GetGridCmd(owner), Me.DefaultWidth, Me.DefaultHeight, Me.DefaultLeft, Me.DefaultTop, Me.DefaultCodeWidth, Me.DefaultCommentWidth)
            ElseIf stpname.Equals("@CMD2") Then
                Me.Form.showAssistance(titlename, stpname, connection, Me.OwnerControl, Me.GetGridCmd2(owner), Me.DefaultWidth, Me.DefaultHeight, Me.DefaultLeft, Me.DefaultTop, Me.DefaultCodeWidth, Me.DefaultCommentWidth)
            Else

                Me.Form.showAssistance(titlename, stpname, connection, Me.OwnerControl, Me.DefaultWidth, Me.DefaultHeight, Me.DefaultLeft, Me.DefaultTop, Me.DefaultCodeWidth, Me.DefaultCommentWidth)

            End If



        End Sub
        ' ************************************************************
        ' *** エルタブレのストアド名
        ' ************************************************************
        Function GetStoredName(ByVal buf As String, ByVal column As Integer, ByVal row As Integer) As String

            Dim stpos As Integer = buf.IndexOf(Convert.ToString(column) & ":" & (row Mod 3) + 1 & "3")
            If stpos < 0 Then
                Return ""
            End If


            Dim wlen As Integer = buf.IndexOf(";", stpos + Convert.ToString(column).Length + 1) - (stpos + Convert.ToString(column).Length + 1)

            If wlen > 0 Then
                Return buf.Substring(stpos + Convert.ToString(column).Length + 1, wlen)
            End If

            Return ""

        End Function

        ' ************************************************************
        ' *** エルタブレのタイトル名
        ' ************************************************************
        Function GetTitleName(ByVal buf As String, ByVal column As Integer, ByVal row As Integer) As String

            Dim stpos As Integer = buf.IndexOf(Convert.ToString(column) & ":" & (row Mod 3) + 1 & "3")
            If stpos < 0 Then
                Return ""
            End If

            Dim wlen As Integer = buf.IndexOf(";", stpos + Convert.ToString(column).Length + 1) - (stpos + Convert.ToString(column).Length + 1)

            If wlen > 0 Then
                Return buf.Substring(stpos + Convert.ToString(column).Length + 3, wlen - 2)
            End If

            Return ""

        End Function

        Public Event DataSelect(ByVal sender As System.Windows.Forms.Control, ByVal selectedRow As System.Data.DataRowView)

        Private Const RowHeight As Integer = 20
        Private Const Adjustment As Integer = 90

        ' ************************************************************
        ' *** ストアドプロシージャ名
        ' ************************************************************
        'Private _storedProcedureName As String
        '<System.ComponentModel.Browsable(True) _
        ' , System.ComponentModel.Category("カスタム") _
        ' , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
        'Public Property StoredProcedureName() As String
        '    Get
        '        Return Me._storedProcedureName
        '    End Get
        '    Set(ByVal Value As String)
        '        Me._storedProcedureName = Value
        '    End Set
        'End Property
        Dim StoredProcedureNameValues As New Hashtable
        ' Dim Values As New Hashtable
        'Private Sub ownerKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        '    e.Handled = True
        '    Select Case e.KeyCode
        '        Case System.Windows.Forms.Keys.Up

        '            Me.CursolUp()
        '        Case System.Windows.Forms.Keys.Down

        '            Me.CursolDown()
        '        Case Else
        '            e.Handled = False

        '    End Select
        'End Sub
        ' これらは追加されるプロパティに関連するGet/Setメソッドです。
        Function GetStoredProcedureName(ByVal ctrl As System.Windows.Forms.Control) As String
            ' プロパティがこのコントロールと関連付けられるかどうかを検査します。
            Dim value As Object = StoredProcedureNameValues(ctrl)
            ' 見つかった値かまたは空の文字列を返します。
            If value Is Nothing Then
                Return ""
            Else
                Return value.ToString
            End If
        End Function
        Sub SetStoredProcedureName(ByVal ctrl As System.Windows.Forms.Control, ByVal value As String)
            ' Nothingが渡された場合。
            If value Is Nothing Then value = ""

            If value.Length = 0 And StoredProcedureNameValues.Contains(ctrl) Then
                ' ハッシュテーブルからコントロールを削除します。
                StoredProcedureNameValues.Remove(ctrl)
                ' イベントハンドラがあれば、それを削除します
                ' コントロールのタイプ別
                Select Case True
#If ELTABELLE1 Then
                Case TypeOf ctrl Is GrapeCity.Win.ElTabelle.Sheet   'エルタブレ
                        Dim sheet As GrapeCity.Win.ElTabelle.Sheet _
                         = DirectCast(ctrl, GrapeCity.Win.ElTabelle.Sheet)
                        RemoveHandler sheet.Enter, AddressOf Me.EnterControl
                        RemoveHandler sheet.Leave, AddressOf Me.LeaveControl
#End If
                    Case Else
                        RemoveHandler ctrl.Leave, AddressOf Me.LeaveControl
                        RemoveHandler ctrl.Enter, AddressOf Me.EnterControl

                End Select
                'ElseIf value.Length = 0 And Not StoredProcedureNameValues.Contains(ctrl) Then
                ' イベントハンドラを追加します。
                'Select Case True
                '    Case TypeOf ctrl Is GrapeCity.Win.ElTabelle.Sheet   'エルタブレ
                '    Case Else
                '        'AddHandler ctrl.Leave, AddressOf Me.HideAssistantGrid
                '        AddHandler ctrl.Enter, AddressOf Me.HideAssistantGrid
                'End Select

            ElseIf value.Length > 0 Then
                If Not StoredProcedureNameValues.Contains(ctrl) Then
                    '    ' ここでイベントハンドラを追加します。
                    '    ' コントロールのタイプ別
                    Select Case True
#If ELTABELLE1 Then

                    Case TypeOf ctrl Is GrapeCity.Win.ElTabelle.Sheet   'エルタブレ
                            Dim sheet As GrapeCity.Win.ElTabelle.Sheet _
                             = DirectCast(ctrl, GrapeCity.Win.ElTabelle.Sheet)
                            AddHandler sheet.Enter, AddressOf Me.EnterControl
                            AddHandler sheet.Leave, AddressOf Me.LeaveControl
#End If

                        Case Else
                            AddHandler ctrl.Leave, AddressOf Me.LeaveControl
                            AddHandler ctrl.Enter, AddressOf Me.EnterControl
                    End Select
                    'Else
                    '    Select Case True
                    '        Case TypeOf ctrl Is GrapeCity.Win.ElTabelle.Sheet   'エルタブレ
                    '        Case Else
                    '            RemoveHandler ctrl.Enter, AddressOf Me.HideAssistantGrid
                    '    End Select

                End If
                ' 新しい値を割り当てます。
                StoredProcedureNameValues.Item(ctrl) = value
            End If
        End Sub



        Dim GridTitles As New Hashtable
        ' これらは追加されるプロパティに関連するGet/Setメソッドです。
        Function GetGridTitle(ByVal ctrl As System.Windows.Forms.Control) As String
            ' プロパティがこのコントロールと関連付けられるかどうかを検査します。
            Dim value As Object = GridTitles(ctrl)
            ' 見つかった値かまたは空の文字列を返します。
            If value Is Nothing Then
                Return ""
            Else
                Return value.ToString
            End If
        End Function
        Sub SetGridTitle(ByVal ctrl As System.Windows.Forms.Control, ByVal value As String)
            ' Nothingが渡された場合。
            If value Is Nothing Then value = ""

            If value.Length = 0 And StoredProcedureNameValues.Contains(ctrl) Then
                ' ハッシュテーブルからコントロールを削除します。
                GridTitles.Remove(ctrl)
                ' イベントハンドラがあれば、それを削除します
                ' コントロールのタイプ別
            ElseIf value.Length > 0 Then
                If Not StoredProcedureNameValues.Contains(ctrl) Then
                    ' ここでイベントハンドラを追加します。
                End If
                ' 新しい値を割り当てます。
                GridTitles.Item(ctrl) = value
                ' コントロールのタイプ別
            End If
        End Sub


        Dim GridCmds As New Hashtable

        ' これらは追加されるプロパティに関連するGet/Setメソッドです。
        Function GetGridCmd(ByVal ctrl As System.Windows.Forms.Control) As SqlClient.SqlCommand
            ' プロパティがこのコントロールと関連付けられるかどうかを検査します。
            Dim value As Object = GridCmds(ctrl)
            ' 見つかった値かまたは空の文字列を返します。
            If value Is Nothing Then
                Return Nothing
            Else
                Return value
            End If
        End Function
        Sub SetGridCmd(ByVal ctrl As System.Windows.Forms.Control, ByVal value As SqlClient.SqlCommand)
            ' Nothingが渡された場合。
            If value Is Nothing Then value = Nothing

            If value Is Nothing And GridCmds.Contains(ctrl) Then
                ' ハッシュテーブルからコントロールを削除します。
                GridCmds.Remove(ctrl)
                ' イベントハンドラがあれば、それを削除します
                ' コントロールのタイプ別
            ElseIf Not (value Is Nothing) Then
                If Not GridCmds(ctrl) Then
                    ' ここでイベントハンドラを追加します。
                End If
                ' 新しい値を割り当てます。
                GridCmds.Item(ctrl) = value
                ' コントロールのタイプ別
            End If
        End Sub

        Dim GridCmds2 As New Hashtable

        ' これらは追加されるプロパティに関連するGet/Setメソッドです。
        Function GetGridCmd2(ByVal ctrl As System.Windows.Forms.Control) As SqlClient.SqlCommand
            ' プロパティがこのコントロールと関連付けられるかどうかを検査します。
            Dim value As Object = GridCmds2(ctrl)
            ' 見つかった値かまたは空の文字列を返します。
            If value Is Nothing Then
                Return Nothing
            Else
                Return value
            End If
        End Function
        Sub SetGridCmd2(ByVal ctrl As System.Windows.Forms.Control, ByVal value As SqlClient.SqlCommand)
            ' Nothingが渡された場合。
            If value Is Nothing Then value = Nothing

            If value Is Nothing And GridCmds2.Contains(ctrl) Then
                ' ハッシュテーブルからコントロールを削除します。
                GridCmds2.Remove(ctrl)
                ' イベントハンドラがあれば、それを削除します
                ' コントロールのタイプ別
            ElseIf Not (value Is Nothing) Then
                If Not GridCmds2.Contains(ctrl) Then
                    ' ここでイベントハンドラを追加します。
                End If
                ' 新しい値を割り当てます。
                GridCmds2.Item(ctrl) = value
                ' コントロールのタイプ別
            End If
        End Sub

        Dim SortDicendingTable As New Hashtable

        ' これらは追加されるプロパティに関連するGet/Setメソッドです。
        Function GetSortDicendingTable(ByVal ctrl As System.Windows.Forms.Control) As Boolean
            ' プロパティがこのコントロールと関連付けられるかどうかを検査します。
            Dim value As Object = SortDicendingTable(ctrl)
            If value Is Nothing Then
                Return False
            Else
                Return CType(value, Boolean)
            End If
        End Function
        Sub SetSortDicendingTable(ByVal ctrl As System.Windows.Forms.Control, ByVal value As Boolean)

            If SortDicendingTable.Contains(ctrl) Then
                ' ハッシュテーブルからコントロールを削除します。
                SortDicendingTable.Remove(ctrl)
            End If
            SortDicendingTable.Item(ctrl) = value
            ' コントロールのタイプ別
        End Sub

        Public Sub HideAssistantGrid(ByVal sender As Object, ByVal e As System.EventArgs)
            If Not Me.Form Is Nothing Then

            End If

        End Sub
#If ELTABELLE1 Then

        Public Sub HideAssistantGrid(ByVal sender As Object, ByVal e As GrapeCity.Views.ElTabelle.LeaveCellEventArgs)
            Select Case e.MoveStatus
                Case GrapeCity.Views.ElTabelle.MoveStatus.NoAction
                Case GrapeCity.Views.ElTabelle.MoveStatus.NoMovement
                Case Else
                    'Me.DataGrid.DataSource = Nothing
                    'Me.DataGrid.TableStyles.Clear()
                    'Me.Visible = False
            End Select
        End Sub
#End If

        'Private _showAllways As Boolean
        '<System.ComponentModel.Browsable(True) _
        ' , System.ComponentModel.Category("カスタム") _
        ' , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
        ' Public Property ShowAllways() As Boolean

        '    Get
        '        Return Me._showAllways
        '    End Get

        '    Set(ByVal Value As Boolean)
        '        Me._showAllways = Value
        '    End Set

        'End Property
        Private _ownerControl As System.Windows.Forms.Control
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)> _
         Public Property OwnerControl() As System.Windows.Forms.Control

            Get
                Return Me._ownerControl
            End Get

            Set(ByVal Value As System.Windows.Forms.Control)
                Me._ownerControl = Value
            End Set

        End Property

        'Public Sub ShowAssistantGrid(ByVal sender As Object, ByVal e As GrapeCity.Views.ElTabelle.EnterEditEventArgs)

        '    Dim owner As System.Windows.Forms.Control _
        '     = DirectCast(sender, System.Windows.Forms.Control)
        '    Me.OwnerControl = owner

        '    Dim wc As System.Windows.Forms.Control
        '    Dim spc As String

        '    If Not (Me.StoredProcedureNameValues(owner) Is Nothing) Then
        '        spc = _
        '        DirectCast(Me.StoredProcedureNameValues(owner), System.String)
        '        If spc.Length > 0 Then
        '            wc = Me.Parent
        '            Do
        '                If wc Is Nothing Then
        '                    Exit Do
        '                End If
        '                Try
        '                    ab = DirectCast(wc, Common.applicationControl.ApplicationBase)
        '                    Exit Do
        '                Catch ex As Exception

        '                End Try
        '                wc = wc.Parent
        '            Loop

        '            If Not (wc Is Nothing) Then
        '                Dim elt As GrapeCity.Win.ElTabelle.Sheet
        '                    Dim stp As String
        '                    ' ストアド名称の取り出し

        '                    elt = DirectCast(sender, GrapeCity.Win.ElTabelle.Sheet)

        '                    stp = GetStoredName(Me.StoredProcedureNameValues(owner), _
        '                            elt.ActivePosition.Column)
        '                    '            e.NewPosition.Column)

        '                    If stp = "" Then
        '                        Exit Sub
        '                    End If
        '                    ' ########################################################
        '                    ' ### 位置判定
        '                    ' ########################################################

        '                    Dim wrow As Integer
        '                    Dim wmaxrow As Integer
        '                    Try
        '                        wrow = Integer.Parse(stp.Substring(0, 1))
        '                        wmaxrow = Integer.Parse(stp.Substring(1, 1))
        '                    Catch ex As Exception
        '                        Throw New Common.applicationControl.processbase.processException( _
        '                                        Me, "ストアドプロシージャを表示すべき行の指定がおかしいです。", Me.ProductName, "ShowGrid")
        '                    End Try
        '                    ' ###########
        '                    ' ## 判定
        '                    ' ###########
        '                    If ((elt.ActivePosition.Row + 1) Mod wmaxrow) = wrow Then
        '                        '    If ((e.NewPosition.Row + 1) Mod wmaxrow) = wrow Then
        '                        stp = stp.Substring(2)
        '                    Else
        '                        stp = ""
        '                        Exit Sub
        '                    End If

        '            End If


        '        End If
        '    End If


        'End Sub
        Private Function GetTop(ByVal ctrl As System.Windows.Forms.Control) As Integer
            Dim wTop As Integer
            Dim pctrl As System.Windows.Forms.Control

            wTop = ctrl.Top
            pctrl = ctrl.Parent

            Do
                If pctrl Is Nothing Then
                    Exit Do
                End If
                'If TypeOf pctrl Is Common.applicationControl.ApplicationBase Then
                '    Exit Do
                'End If
                wTop = pctrl.Top
                pctrl = pctrl.Parent

            Loop
            Return wTop
        End Function
        Private Sub EnterControl(ByVal sender As Object, ByVal e As System.EventArgs)
            preControl = sender
            Me.OwnerControl = sender
        End Sub
        'Public Sub ShowAssistantGrid(ByVal sender As Object, ByVal e As System.EventArgs)

        '    Dim owner As System.Windows.Forms.Control _
        '     = DirectCast(sender, System.Windows.Forms.Control)
        '    Me.OwnerControl = owner

        '    Dim wc As System.Windows.Forms.Control
        '    Dim spc As String

        '    If Not (Me.StoredProcedureNameValues(owner) Is Nothing) Then
        '        spc = _
        '        DirectCast(Me.StoredProcedureNameValues(owner), System.String)
        '        If spc.Length > 0 Then
        '            Dim ab As Common.applicationControl.ApplicationBase
        '            wc = Me.Parent
        '            Do
        '                If wc Is Nothing Then
        '                    Exit Do
        '                End If
        '                Try
        '                    ab = DirectCast(wc, Common.applicationControl.ApplicationBase)
        '                    Exit Do
        '                Catch ex As Exception

        '                End Try
        '                wc = wc.Parent
        '            Loop

        '            If Not (wc Is Nothing) Then
        '                Try

        '                    Dim SqlConnection As System.Data.SqlClient.SqlConnection _
        '                    = New System.Data.SqlClient.SqlConnection(ab.ConnectionString)

        '                    SqlConnection.Open()
        '                    Dim cmd As System.Data.SqlClient.SqlCommand
        '                    Dim elt As GrapeCity.Win.ElTabelle.Sheet
        '                    Dim stp As String
        '                    ' ストアド名称の取り出し
        '                    stp = Me.StoredProcedureNameValues(owner)

        '                    cmd = New System.Data.SqlClient.SqlCommand( _
        '                             stp, SqlConnection)
        '                    cmd.CommandType = CommandType.StoredProcedure
        '                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@RETURN_VALUE", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.ReturnValue, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        '                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@STATUS", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        '                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ERROR", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        '                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@ROWCOUNT", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Output, False, CType(6, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))
        '                    cmd.Parameters.Add(New System.Data.SqlClient.SqlParameter("@MESSAGE", System.Data.SqlDbType.VarChar, 80, System.Data.ParameterDirection.Output, False, CType(0, Byte), CType(0, Byte), "", System.Data.DataRowVersion.Current, Nothing))

        '                    Dim sda As System.Data.SqlClient.SqlDataAdapter _
        '                        = New System.Data.SqlClient.SqlDataAdapter(cmd)


        '                    Dim ds As System.Data.DataSet = New System.Data.DataSet

        '                    sda.Fill(ds)

        '                    If ds.Tables.Count = 0 Then
        '                        Throw New Common.applicationControl.processbase.processException( _
        '                                      Me, Common.Message.SystemError(0), Me.ProductName, "ShowGrid")
        '                    ElseIf ds.Tables(0).Rows.Count = 0 Then
        '                        Throw New Common.applicationControl.processbase.processException( _
        '                                      Me, Common.Message.SystemError(0), Me.ProductName, "ShowGrid")
        '                    Else

        '                        setTableStyle(ds.Tables(0).TableName)                           ' データグリッドのスタイル設定

        '                        Me.DataGrid.DataSource = ds
        '                        Me.DataGrid.DataMember = ds.Tables(0).TableName
        '                        Me.DataGrid.Select(0)                               ' 選択

        '                        Dim wHeight As Integer
        '                        If ds.Tables(0).Rows.Count < 20 Then
        '                            wHeight = Me.RowHeight * ds.Tables(0).Rows.Count + Adjustment
        '                        Else
        '                            wHeight = Me.RowHeight * 20 + Adjustment
        '                        End If

        '                        Me.Height = wHeight

        '                        If owner.Parent.Top + wHeight > ab.Height Then
        '                            Me.Top = owner.Parent.Top - ((owner.Parent.Top + wHeight) _
        '                                                    - (ab.Height))
        '                        Else
        '                            Me.Top = owner.Parent.Top + owner.Height

        '                        End If
        '                        If owner.Left + owner.Width + Me.Width > owner.Parent.Width Then
        '                            Me.Left = owner.Left
        '                            Me.Top = owner.Top + owner.Height
        '                        Else
        '                            Me.Left = owner.Left + owner.Width

        '                        End If

        '                        Me.Visible = True
        '                        Me.BringToFront()

        '                    End If

        '                Catch ex As Exception
        '                    Common.Message.ShowMessage(Message.MessageType.AppErr, Common.Message.ApplicationError(2) + ex.Message, Me.Name)
        '                    'Throw New Common.applicationControl.processbase.processException( _
        '                    '             Me, Common.Message.SystemError(1), Me.ProductName, "ShowGrid")

        '                End Try

        '            End If


        '        End If
        '    End If


        'End Sub

        'Public Function ShowGrid(ByVal owner As System.Windows.Forms.Control, ByVal dataSet As System.Data.DataSet, ByVal dataMember As String)

        '    If dataSet.Tables.Contains(dataMember) Then
        '        If dataSet.Tables(dataMember).Rows.Count = 0 Then

        '            Throw New Common.applicationControl.processbase.processException( _
        '                         Me, Common.Message.SystemError(0), Me.ProductName, "ShowGrid")
        '        Else
        '            Me.Left = owner.Left + owner.Width
        '            Me.Top = owner.Parent.Top
        '            Me.OwnerControl = owner
        '            Me.BringToFront()
        '            setTableStyle(dataMember)                           ' データグリッドのスタイル設定
        '            Me.DataGrid.DataSource = dataSet   ' データソースの設定
        '            Me.DataGrid.DataMember = dataMember '  データソースの設定
        '            Me.DataGrid.Select(0)                               ' 選択
        '            Dim wHeight As Integer
        '            If dataSet.Tables(dataMember).Rows.Count < 20 Then
        '                wHeight = Me.RowHeight * dataSet.Tables(dataMember).Rows.Count + Adjustment
        '            Else
        '                wHeight = Me.RowHeight * 20 + Adjustment
        '            End If
        '            Me.Height = wHeight
        '            Me.Visible = True

        '        End If
        '    Else
        '        Throw New Common.applicationControl.processbase.processException( _
        '                     Me, Common.Message.SystemError(1), Me.ProductName, "ShowGrid")
        '    End If


        'End Function

        'Public Function ShowGrid(ByVal owner As System.Windows.Forms.Control, ByVal dataSet As System.Data.DataSet)

        '    Return Me.ShowGrid(owner, dataSet, dataSet.Tables(0).TableName)

        'End Function

        'Public Sub CursolUp()
        '    If Me.DataGrid.CurrentRowIndex > 0 Then

        '        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '        Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex - 1)
        '        Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex - 1
        '    End If

        'End Sub

        'Public Sub CursolDown()
        '    Dim wds As System.Data.DataSet = DirectCast(Me.DataGrid.DataSource, System.Data.DataSet)
        '    If Me.DataGrid.CurrentRowIndex < wds.Tables(Me.DataGrid.DataMember).Rows.Count - 1 Then

        '        Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '        Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex + 1)
        '        Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex + 1

        '    End If

        'End Sub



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


        'Public Sub Entry()
        '    RaiseEvent DataSelect(Me.OwnerControl, selectDataRowView())
        'End Sub
        Private _titleText As String
        <System.ComponentModel.Browsable(True) _
        , System.ComponentModel.Category("カスタム") _
        , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
        Public Property TitleText() As String

            Get
                Return Me._titleText
            End Get

            Set(ByVal Value As String)
                Me._titleText = Value
            End Set

        End Property

        Private _defaultHeight As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultHeight() As Integer

            Get
                Return Me._defaultHeight
            End Get

            Set(ByVal Value As Integer)
                Me._defaultHeight = Value
            End Set

        End Property

        Private _defaultWidth As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultWidth() As Integer

            Get
                Return Me._defaultWidth
            End Get

            Set(ByVal Value As Integer)
                Me._defaultWidth = Value
            End Set

        End Property

        Private _defaultLeft As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultLeft() As Integer

            Get
                Return Me._defaultLeft
            End Get

            Set(ByVal Value As Integer)
                Me._defaultLeft = Value
            End Set

        End Property


        Private _defaultTop As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultTop() As Integer

            Get
                Return Me._defaultTop
            End Get

            Set(ByVal Value As Integer)
                Me._defaultTop = Value
            End Set

        End Property

        Private _defaultCodeWidth As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultCodeWidth() As Integer

            Get
                Return Me._defaultCodeWidth

            End Get

            Set(ByVal Value As Integer)
                Me._defaultCodeWidth = Value
            End Set

        End Property


        Private _defaultCommentWidth As Integer = 0
        <System.ComponentModel.Browsable(True) _
         , System.ComponentModel.Category("カスタム") _
         , System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)> _
         Public Property DefaultCommentWidth() As Integer

            Get
                Return Me._defaultCommentWidth
            End Get

            Set(ByVal Value As Integer)
                Me._defaultCommentWidth = Value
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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            '
            'CodeAssistanceGrid
            '
            Me.Name = "CodeAssistanceGrid"
            Me.Size = New System.Drawing.Size(105, 98)

        End Sub

#End Region

        Private Sub CodeAssistanceGrid_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

            'Me.Visible = Me._showAllways

        End Sub

        'Private Sub DataGrid_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    If Not (Me.OwnerControl Is Nothing) Then
        '        Me.OwnerControl.Focus()
        '    End If
        'End Sub


        Public Function CanExtend(ByVal extendee As Object) As Boolean Implements System.ComponentModel.IExtenderProvider.CanExtend
            If Not (TypeOf extendee Is Common.Control.DataGrid.CodeAssistanceGrid) Then
                Return True
            End If

        End Function

        Private Sub Form_DataSelect(ByVal selectedRow As System.Data.DataRowView) Handles _form.DataSelect
            RaiseEvent DataSelect(Me.OwnerControl, selectedRow)
        End Sub
        Private Sub LeaveControl(ByVal sender As Object, ByVal e As System.EventArgs)
            preLeaveControl = preControl
            preControl = Nothing
        End Sub

        'Private Sub Form_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Form.KeyDown
        '    Select Case e.KeyCode
        '        Case Windows.Forms.Keys.Up
        '            Form.SelectPrev()

        '            'Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '            'Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex - 1)
        '            'Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex - 1
        '        Case Windows.Forms.Keys.Down
        '            Form.SelectNext()

        '                'Me.DataGrid.UnSelect(Me.DataGrid.CurrentRowIndex)
        '                'Me.DataGrid.Select(Me.DataGrid.CurrentRowIndex + 1)
        '                'Me.DataGrid.CurrentRowIndex = Me.DataGrid.CurrentRowIndex + 1

        '        Case Windows.Forms.Keys.Escape
        '        Case Windows.Forms.Keys.Enter

        '    End Select
        '    Form.SelecRow()
        'End Sub

        Private Sub _form_HideForm() Handles _form.HideForm
            Me.Form.Hide()
        End Sub
    End Class

End Namespace
