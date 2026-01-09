Imports System.Data.SqlClient
Imports System.Windows.Forms

'****************************************************************************************************
'*
'* Summary         : database processing
'*
'* Create Date     : 2015/07/28
'* Author          : S. Den
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
Public Class Utl_RDB

#Region "Member Variable"

    ''' <summary>
    ''' database connection object
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared Property D_CON As SqlConnection = Nothing

    ''' <summary>
    ''' timeout (milli second)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared D_TIM_OUT As Integer = 1 * 10 * 60 * 1000

    ''' <summary>
    ''' connection sting
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ConnectionSting As String = System.Configuration.ConfigurationManager.AppSettings("RDB_CON")
    'My.Settings("RDB_CON")

    ''' <summary>
    ''' connection Count
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared D_CNT As Integer = 0

#End Region


#Region "Constructor"

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '
    End Sub

#End Region


#Region "Method (Connection)"

    ''' <summary>
    ''' connect to database
    ''' </summary>
    ''' <returns>True:success / False:failure</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_RDB_CON() As Boolean
        Dim D_Return As Boolean = False
        '
        Try
            If IsNothing(D_CON) Then
                D_CON = New SqlConnection(ConnectionSting)
            End If
            '
            If D_CON.State.Equals(ConnectionState.Closed) OrElse D_CON.State.Equals(ConnectionState.Broken) Then
                D_CON.Open()
            End If
            '
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_RDB_CON = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' disonnect from database
    ''' </summary>
    ''' <returns>True:success / False:failure</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CLS_CON() As Boolean
        Dim D_Return As Boolean = False
        '
        Try
            If Not IsNothing(D_CON) AndAlso _
               Not (D_CON.State.Equals(ConnectionState.Closed) OrElse D_CON.State.Equals(ConnectionState.Broken)) Then
                D_CON.Close()
                D_CON.Dispose()
                D_CON = Nothing
            End If
            '
            D_Return = True
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_CLS_CON = D_Return
        Exit Function
    End Function

#End Region

#Region "Method (Execute)"

    ''' <summary>
    ''' get DataSet
    ''' </summary>
    ''' <param name="P1">SQL sentence</param>
    ''' <returns>DataSet</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_DAT(ByVal P1 As String) As DataSet
        Dim D_RTN As DataSet = Nothing
        Dim D_CMD As SqlCommand = Nothing
        Dim D_ADP As SqlDataAdapter = Nothing
        Dim D_STS As Integer = 0
        '
        Try
            Cursor.Current = Cursors.WaitCursor
            SqlClient.SqlConnection.ClearAllPools()  '開いた接続を表します。
            '
            If Not FNC_RDB_CON() Then '接続に成功していない場合
                GoTo EXIT_FUNCTION
            End If
            '
            Debug.WriteLine(P1) 'デバッグ出力を監視するリスナーのコレクションを取得し、SQLを書きこむ
            '
            D_RTN = New DataSet()
            D_CMD = New SqlCommand(P1, D_CON)
            D_CMD.CommandTimeout = D_TIM_OUT
            D_ADP = New SqlDataAdapter(D_CMD)
            D_STS = D_ADP.Fill(D_RTN)
            '
        Catch ex As SqlException
            If ex.Number.Equals(233) AndAlso D_CNT.Equals(0) Then
                'タイムアウトでコネクションが切れた場合 -> 接続し直して再実行 (1 回のみ)
                D_CNT = 1
                If Not FNC_CLS_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1)
                    GoTo EXIT_FUNCTION
                End If
                If Not FNC_RDB_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1)
                    GoTo EXIT_FUNCTION
                End If
                D_RTN = FNC_GET_DAT(P1)
            Else
                D_CNT = 0
                Call Utl_COM.FNC_ERR_RTN(ex, P1)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex, P1)
            '
        Finally
            If Not IsNothing(D_ADP) Then
                D_ADP.Dispose()
                D_ADP = Nothing
            End If
            If Not IsNothing(D_CMD) Then
                D_CMD.Dispose()
                D_CMD = Nothing
            End If
            '
            Cursor.Current = Cursors.Default
        End Try
        '
EXIT_FUNCTION:
        FNC_GET_DAT = D_RTN
        Exit Function
    End Function
    ''' <summary>
    ''' get DataSet
    ''' </summary>
    ''' <param name="P1">SQL sentence</param>
    ''' <returns>DataSet</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_EXC_CMD(ByVal P1 As SqlCommand) As DataSet
        Dim D_RTN As DataSet = Nothing
        Dim D_CMD As SqlCommand = Nothing
        Dim D_ADP As SqlDataAdapter = Nothing
        Dim D_STS As Integer = 0
        '
        Try
            Cursor.Current = Cursors.WaitCursor
            SqlClient.SqlConnection.ClearAllPools()  '開いた接続を表します。
            '
            If Not FNC_RDB_CON() Then '接続に成功していない場合
                GoTo EXIT_FUNCTION
            End If
            '
            Debug.WriteLine(P1) 'デバッグ出力を監視するリスナーのコレクションを取得し、SQLを書きこむ
            '
            D_RTN = New DataSet()

            P1.Connection = D_CON
            D_CMD = P1
            D_CMD.CommandTimeout = D_TIM_OUT
            D_ADP = New SqlDataAdapter(D_CMD)
            D_STS = D_ADP.Fill(D_RTN)
            '
        Catch ex As SqlException
            If ex.Number.Equals(233) AndAlso D_CNT.Equals(0) Then
                'タイムアウトでコネクションが切れた場合 -> 接続し直して再実行 (1 回のみ)
                D_CNT = 1
                If Not FNC_CLS_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
                    GoTo EXIT_FUNCTION
                End If
                If Not FNC_RDB_CON() Then
                    Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
                    GoTo EXIT_FUNCTION
                End If
                D_RTN = FNC_GET_DAT(P1.CommandText)
            Else
                D_CNT = 0
                Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex, P1.CommandText)
            '
        Finally
            If Not IsNothing(D_ADP) Then
                D_ADP.Dispose()
                D_ADP = Nothing
            End If
            If Not IsNothing(D_CMD) Then
                D_CMD.Dispose()
                D_CMD = Nothing
            End If
            '
            Cursor.Current = Cursors.Default
        End Try
        '
EXIT_FUNCTION:
        FNC_EXC_CMD = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' get DataSet
    ''' </summary>
    ''' <param name="P1">SQL sentence</param>
    ''' <returns>DataSet</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_EXC_CMD_TRN(ByVal P1 As SqlCommand) As DataSet
        Dim D_RTN As DataSet = Nothing
        Dim D_CMD As SqlCommand = Nothing
        Dim D_ADP As SqlDataAdapter = Nothing
        Dim D_STS As Integer = 0
        '
        Try
            Cursor.Current = Cursors.WaitCursor
            SqlClient.SqlConnection.ClearAllPools()  '開いた接続を表します。
            '
            If Not FNC_RDB_CON() Then '接続に成功していない場合
                GoTo EXIT_FUNCTION
            End If
            '
            Debug.WriteLine(P1) 'デバッグ出力を監視するリスナーのコレクションを取得し、SQLを書きこむ
            '
            D_RTN = New DataSet()

            P1.Connection = D_CON
            D_CMD = P1
            D_CMD.CommandTimeout = D_TIM_OUT
            D_ADP = New SqlDataAdapter(D_CMD)
            D_STS = D_ADP.Fill(D_RTN)
            '

        Catch ex As Exception
            Throw ex
        Finally
            If Not IsNothing(D_ADP) Then
                D_ADP.Dispose()
                D_ADP = Nothing
            End If
            'If Not IsNothing(D_CMD) Then
            '    D_CMD.Dispose()
            '    D_CMD = Nothing
            'End If
            '
            Cursor.Current = Cursors.Default
        End Try
        '
EXIT_FUNCTION:
        FNC_EXC_CMD_TRN = D_RTN
        Exit Function
    End Function
    ''' <summary>
    ''' get DataTable
    ''' </summary>
    ''' <param name="P1">SQL sentence</param>
    ''' <param name="OP1">DateSet index</param>
    ''' <returns>DataTable</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_TBL(ByVal P1 As String, Optional ByVal OP1 As Integer = 0) As DataTable
        Dim D_DAD As DataSet = Nothing
        Dim D_RTN As DataTable = Nothing
        '
        Try
            D_DAD = FNC_GET_DAT(P1)
            If Not IsNothing(D_DAD) AndAlso D_DAD.Tables.Count > OP1 Then
                D_RTN = D_DAD.Tables(OP1)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex, P1)
        End Try
        '
EXIT_FUNCTION:
        FNC_GET_TBL = D_RTN
        Exit Function
    End Function

#End Region

#Region "Method"

    ''' <summary>
    ''' convet string for SQL (for SQL injection)
    ''' </summary>
    ''' <param name="Target">target object</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_SQL_VAL(ByVal Target As Object) As String
        Dim D_Return As String = ""
        Dim D_Format As String = ""
        '
        Select Case TypeName(Target)
            Case "CheckBox", "GcCheckBox", "GcRadioButton", "RadioButton"
                D_Return = IIf(Target.Checked, "1", "0")
                '
            Case "ComboBox", "ListBox"
                If Not IsNothing(Target.SelectedItem) Then
                    D_Return = "'" & Target.SelectedItem().Replace(vbTab, "").Replace("'", "''") & "'"
                Else
                    D_Return = "NULL"
                End If
                '
            Case "DateTimePicker"
                D_Format = "yyyy/MM/dd HH:mm:ss"
                '
                Select Case Target.Format
                    Case DateTimePickerFormat.Long, DateTimePickerFormat.Short
                        D_Format = "yyyy/MM/dd"
                    Case DateTimePickerFormat.Time
                        D_Format = "HH:mm:ss"
                End Select
                D_Return = "'" & Target.Value().ToString(D_Format) & "'"
                '
            Case "GcCharMask", "GcTextBox", "GcLabel", "Label", "LinkLabel", "MaskedTextBox", "TextBox"
                D_Return = "'" & Target.Text().Replace(vbTab, "").Replace("'", "''") & "'"
                '
            Case "GcMask"
                If IsNothing(Target.Value) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & Target.Text().Replace(vbTab, "").Replace("'", "''") & "'"
                End If
            Case "GcComboBox"
                If CType(Target, GrapeCity.Win.Editors.GcComboBox).SelectedIndex.Equals(-1) Then
                    D_Return = "NULL"
                Else
                    D_Return = Target.SelectedIndex.ToString()
                End If
                '
            Case "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox"
                If CType(Target, GrapeCity.Win.Editors.GcComboBox).SelectedIndex.Equals(-1) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & Target.Value().ToString().Replace("'", "''") & "'"
                End If
                '
            Case "GcNumber", "NumericTextBox", "NumericUpDown"
                If IsNothing(Target.Value()) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & Target.Value().ToString().Replace("'", "''") & "'"
                End If
                '
            Case "GcDate"
                If IsNothing(Target.Value()) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & CDate(Target.Value()).ToString("yyyy/MM/dd") & "'"
                End If
                '
            Case "GcDateTime"
                If IsNothing(Target.Value()) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & Target.Value().ToString("yyyy/MM/dd HH:mm:ss") & "'"
                End If
                '
            Case "CalenderDate", "CalendarYearMonth"
                If IsNothing(Target.Value()) Then
                    D_Return = "NULL"
                Else
                    D_Return = "'" & CDate(Target.Value()).ToString("yyyy/MM/dd").Replace("'", "''") & "'"
                End If
                '
            Case "Byte", "Decimal", "Double", "Integer", "Long", "SByte", "Short", "Single", "UInteger", "ULong", "UShort"
                D_Return = Target.ToString()
                '
            Case "Char", "Date", "String"
                D_Return = "'" & Target.ToString().Replace(vbTab, "").Replace("'", "''") & "'"
                '
            Case "Boolean"
                If Target Then
                    D_Return = "1"
                Else
                    D_Return = "0"
                End If
                '
            Case Else
                D_Return = "NULL"
        End Select
        '
EXIT_FUNCTION:
        FNC_SQL_VAL = D_Return
        Exit Function
    End Function

    '    ''' <summary>
    '    ''' SQL パラメータ値作成
    '    ''' </summary>
    '    ''' <param name="P1">対象コンポーネント</param>
    '    ''' <param name="OP1">GcComboBox True:文字列扱い / False:数値扱い</param>
    '    ''' <returns>SQL パラメータ値</returns>
    '    ''' <remarks></remarks>
    '    Public Shared Function FNC_SQL_VAL(ByVal P1 As Object, Optional ByVal OP1 As Boolean = False) As String
    '        Dim D_RTN As String = ""
    '        Dim D_FLG As Boolean = False
    '        '
    '        Try
    '            Select Case TypeName(P1)
    '                Case "GcTextBox", "GcCharMask", "GcLabel"
    '                    D_RTN = P1.Text()
    '                    '
    '                Case "GcNumber"
    '                    D_FLG = True
    '                    If IsNothing(P1.Value()) Then
    '                        D_RTN = "NULL"
    '                    Else
    '                        D_RTN = P1.Value().ToString()
    '                    End If
    '                    '
    '                Case "GcDateTime"
    '                    If IsNothing(P1.Value()) Then
    '                        D_RTN = "NULL"
    '                        D_FLG = True
    '                    Else
    '                        D_RTN = P1.Value().ToString("yyyy/MM/dd HH:mm:ss")
    '                    End If
    '                    '
    '                Case "GcDate"
    '                    If IsNothing(P1.Value()) Then
    '                        D_RTN = "NULL"
    '                        D_FLG = True
    '                    Else
    '                        D_RTN = CDate(P1.Value()).ToString("yyyy/MM/dd")
    '                    End If
    '                    '
    '                Case "GcCheckBox", "GcRadioButton"
    '                    D_FLG = True
    '                    If P1.Checked Then
    '                        D_RTN = "1"
    '                    Else
    '                        D_RTN = "0"
    '                    End If
    '                    '
    '                Case "Byte", "Decimal", "Double", "Integer", "Long", "SByte", "Short", "Single", "UInteger", "ULong", "UShort"
    '                    D_FLG = True
    '                    D_RTN = P1.ToString()
    '                    '
    '                Case "Char", "String"
    '                    D_RTN = P1.ToString()
    '                    '
    '                Case "Date"
    '                    D_RTN = CDate(P1).ToString("yyyy/MM/dd HH:mm:ss")
    '                    '
    '                Case "Boolean"
    '                    D_FLG = True
    '                    D_RTN = IIf(P1, "1", "0")
    '                    '
    '                Case "Nothing", "DBNull"
    '                    D_RTN = "NULL"
    '                    D_FLG = True
    '                    '
    '                Case Else
    '                    D_RTN = "NULL"
    '                    D_FLG = True
    '                    '
    '            End Select
    '            '
    '            If Not D_FLG Then
    '                'インジェクション対策
    '                D_RTN = "'" & D_RTN.Replace(vbTab, "").Replace("'", "''") & "'"
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call Utl_COM.FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_SQL_VAL = D_RTN
    '        Exit Function
    '    End Function

    ''' <summary>
    ''' dispose table
    ''' </summary>
    ''' <param name="Data">DataTable</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_DPS_TBL(ByRef Data As DataTable)
        Try
            If Not IsNothing(Data) Then
                Data.Clear()
                Data.Dispose()
                Data = Nothing
            End If
            '
        Catch ex As Exception
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' dispose dataSet
    ''' </summary>
    ''' <param name="Data">DataSet</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_DPS_DAT(ByRef Data As DataSet)
        Try
            If Not IsNothing(Data) Then
                Data.Clear()
                Data.Dispose()
                Data = Nothing
            End If
            '
        Catch ex As Exception
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' check data exists
    ''' </summary>
    ''' <param name="Data">DataSet</param>
    ''' <param name="Index">index of DataSet</param>
    ''' <param name="RowCheck">True:check number of datarow</param>
    ''' <param name="RowNumber">chack number of data row exists (if RowCheck = True)</param>
    ''' <returns>True:exists / False:not exists</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CHK_DAT(ByVal Data As DataSet, ByVal Index As Integer, Optional ByVal RowCheck As Boolean = False, Optional ByVal RowNumber As Integer = 1) As Boolean
        Dim D_Return As Boolean = False
        '
        Try
            If IsNothing(Data) Then
                ' DataSet is nothing
                GoTo EXIT_FUNCTION
            Else
                If Data.Tables.Count = 0 Then
                    ' there are no DataTable
                    GoTo EXIT_FUNCTION
                Else
                    If Data.Tables.Count < Index + 1 Then
                        ' number of DataTable is less than index
                        GoTo EXIT_FUNCTION
                    Else
                        If IsNothing(Data.Tables(Index)) Then
                            ' DataTabel is nothing
                            GoTo EXIT_FUNCTION
                        Else
                            If Data.Tables(Index).Columns.Count.Equals(0) Then
                                ' there are no columns
                                GoTo EXIT_FUNCTION
                            Else
                                If RowCheck Then
                                    If Data.Tables(Index).Rows.Count.Equals(0) Then
                                        ' there are no datarow
                                        GoTo EXIT_FUNCTION
                                    Else
                                        If Data.Tables(Index).Rows.Count < RowNumber Then
                                            ' number of data row not exists
                                            GoTo EXIT_FUNCTION
                                        Else
                                            D_Return = True
                                        End If
                                    End If
                                Else
                                    D_Return = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            '
        Catch ex As Exception
            D_Return = True
        End Try
        '
EXIT_FUNCTION:
        FNC_CHK_DAT = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' check data exists
    ''' </summary>
    ''' <param name="Data">DataTable</param>
    ''' <param name="RowCheck">True:check number of datarow</param>
    ''' <param name="RowNumber">chack number of data row exists (if RowCheck = True)</param>
    ''' <returns>True:exists / False:not exists</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CHK_DAT(ByVal Data As DataTable, Optional ByVal RowCheck As Boolean = False, Optional ByVal RowNumber As Integer = 1) As Boolean
        Dim D_Return As Boolean = False
        '
        Try
            If IsNothing(Data) Then
                ' DataTabel is nothing
                GoTo EXIT_FUNCTION
            Else
                If Data.Columns.Count.Equals(0) Then
                    ' there are no columns
                    GoTo EXIT_FUNCTION
                Else
                    If RowCheck Then
                        If Data.Rows.Count.Equals(0) Then
                            ' there are no datarow
                            GoTo EXIT_FUNCTION
                        Else
                            If Data.Rows.Count < RowNumber Then
                                ' number of data row not exists
                                GoTo EXIT_FUNCTION
                            Else
                                D_Return = True
                            End If
                        End If
                    Else
                        D_Return = True
                    End If
                End If
            End If
            '
        Catch ex As Exception
            D_Return = True
        End Try
        '
EXIT_FUNCTION:
        FNC_CHK_DAT = D_Return
        Exit Function
    End Function
    ''' <summary>
    ''' 更新ユーザー情報設定
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_SET_USR(P_MOD As String, P_PRGID As String, CMD As SqlClient.SqlCommand) As String
        Dim D_RTN As String = ""
        '
        Try
            '
            Select Case P_MOD
                Case "U"
                    With CMD
                        .Parameters("@UPDOPENO").Value = Utl_COM.C_USR_CD
                        .Parameters("@STATIONID").Value = Utl_COM.C_USR_IDS
                        .Parameters("@UPDPRG").Value = P_PRGID

                    End With
                Case "A"
                    With CMD
                        .Parameters("@ENTOPENO").Value = Utl_COM.C_USR_CD
                        .Parameters("@UPDOPENO").Value = Utl_COM.C_USR_CD
                        .Parameters("@STATIONID").Value = Utl_COM.C_USR_IDS
                        .Parameters("@UPDPRG").Value = P_PRGID

                    End With

            End Select

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SET_USR = D_RTN
        Exit Function
    End Function
#End Region

End Class
