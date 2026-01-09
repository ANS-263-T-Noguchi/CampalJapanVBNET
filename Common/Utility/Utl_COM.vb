'****************************************************************************************************
'*
'* Summary         : 共通関数
'*
'* Create Date     : 2015/07/14
'* Author          : S. Den
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
Imports GrapeCity.Win.Containers
Imports GrapeCity.Win.MultiRow
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
'****************************************************************************************************
Public Class Utl_COM

#Region "Member Variable"

    ''' <summary>
    ''' 画面位置
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_FRM_LCN As System.Drawing.Point = Nothing

    ''' <summary>
    ''' 認証情報(認証許可FLAG)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_PMN As Boolean = False

    ''' <summary>
    ''' 認証情報(ログイン ID 保存ファイル名)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_FIL_NAM As String = "ID.ini"

    ''' <summary>
    ''' ユーザー情報(ユーザー ID)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_IDS As String = ""

    ''' <summary>
    ''' ユーザー情報(社員 ID)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_CD As String = ""

    ''' <summary>
    ''' ユーザー情報(ユーザー名)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_NAM As String = ""

    ''' <summary>
    ''' ユーザー情報(初期タブ区分)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_GYOKBN As String = ""

    ''' <summary>
    ''' ユーザー情報(初期プログラム)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_PRG As String = ""

    ''' <summary>
    ''' 端末情報(IPアドレス)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_TMA_IPS As String = ""

    ''' <summary>
    ''' 端末情報(端末名)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_TMA_NAM As String = ""

    ''' <summary>
    ''' 社員情報(権限レベル)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_USR_LVL As String = ""

    ''' <summary>
    ''' 倉庫情報(倉庫CD)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_SOKO_CD As String = ""

    ''' <summary>
    ''' 倉庫情報(倉庫名)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared C_SOKO_NAME As String = ""

    ''' <summary>
    ''' warning flag
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared Property _WarningFlag As Boolean = True

    ''' <summary>
    ''' True: debug mode
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared Property _DebugMode As Boolean = False

    ''' <summary>
    ''' initial multi row count
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared Property _InitialMultiRowCount As Integer = 1

    ''' <summary>
    ''' 事業所区分
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_KUBN As Integer = 0

    ''' <summary>
    ''' 待機表示
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared P_FRM_WIT As New Frm_Wait()

#End Region

#Region "Terminal Infomation"

    ''' <summary>
    ''' 端末 IP アドレス取得
    ''' </summary>
    ''' <returns>IP アドレス</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_IPS() As String
        Dim D_RTN As String = ""
        Dim D_HostName As String = ""
        Dim D_HostInfo As Net.IPHostEntry = Nothing
        Dim D_Temp As String = ""
        Dim D_Address As Net.IPAddress = Nothing
        Dim D_Ip As System.Net.IPHostEntry = Nothing
        Dim I As Integer = 0
        '
        Try
            D_HostName = System.Net.Dns.GetHostName
            D_HostInfo = System.Net.Dns.GetHostEntry(D_HostName)
            '
            For I = 0 To D_HostInfo.AddressList.GetUpperBound(0) Step 1
                D_Temp = I.ToString + vbCrLf
                D_Address = D_HostInfo.AddressList(I)
                '
                ' Distinguish with a AddressFamily
                Select Case D_Address.AddressFamily
                    Case Net.Sockets.AddressFamily.InterNetwork
                        D_Temp += D_Address.ToString
                        D_Temp = D_HostInfo.AddressList(I).ToString()
                        '
                        If D_RTN.Equals("") Then
                            D_RTN = D_Temp
                            Exit For
                        End If
                    Case Net.Sockets.AddressFamily.InterNetworkV6
                        'IP6
                        D_Temp += "ScopeId = " + D_Address.ScopeId.ToString
                        D_Temp += ", " + D_Address.ToString
                    Case Else
                        'その他
                        D_Temp += "AddressFamily = " + D_Address.AddressFamily.ToString
                        D_Temp += ", " + D_Address.ToString
                End Select
            Next I
            '
            If D_RTN.Equals("") Then
                D_Ip = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
                D_RTN = D_Ip.AddressList(0).ToString()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_GET_IPS = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' 端末名取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_NAM() As String
        Dim D_RTN As String = ""
        '
        Try
            D_RTN = System.Net.Dns.GetHostName()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_GET_NAM = D_RTN
        Exit Function
    End Function

#End Region

#Region "Login Infomation"

    ''' <summary>
    ''' ログイン ID 読込
    ''' </summary>
    ''' <returns>ユーザー ID</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_LOD_IDS() As String
        Dim D_RTN As String = ""
        Dim D_PTH As String = ""
        Dim D_STM_RDR As StreamReader = Nothing
        '
        Try
            D_PTH = Application.StartupPath '実行可能のファイルは変更できないので,ファイル名なしのPath名
            '設定したファイルがあるかどうかを判断 (ID保存ファイル名 ID.ini)
            If Not File.Exists(D_PTH & "\" & P_FIL_NAM) Then
                GoTo EXIT_FUNCTION
            End If
            '
            D_STM_RDR = New StreamReader(D_PTH & "\" & P_FIL_NAM, Encoding.Default)
            '読み込むデータが存在している場合
            If D_STM_RDR.Peek <> -1 Then
                D_RTN = D_STM_RDR.ReadLine()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            If Not IsNothing(D_STM_RDR) Then
                D_STM_RDR.Close()
            End If
        End Try
        '
EXIT_FUNCTION:
        FNC_LOD_IDS = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' ログイン ID 保存
    ''' </summary>
    ''' <param name="P1">ユーザーID</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_IDS(ByVal P1 As String)
        Dim D_PTH As String = ""
        Dim D_STM_WIT As StreamWriter = Nothing
        '
        Try
            D_PTH = Application.StartupPath
            D_STM_WIT = New StreamWriter(D_PTH & "\" & P_FIL_NAM, False, Encoding.Default)
            D_STM_WIT.WriteLine(P1)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        Finally
            If Not (D_STM_WIT Is Nothing) Then
                D_STM_WIT.Flush()
                D_STM_WIT.Close()
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

#Region "Method"

    ''' <summary>
    ''' タイトルフォーマット設定 
    ''' </summary>
    ''' <param name="P1">TITLE label</param>
    ''' <param name="P2">TITLE name</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_TITLE(ByVal P1 As GrapeCity.Win.Buttons.GcLabel, ByVal P2 As String)
        Try
            'P1.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
            'P1.Font = New System.Drawing.Font("ＭＳ ゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
            'P1.ForeColor = System.Drawing.SystemColors.Window
            'P1.Location = New System.Drawing.Point(2, 1)
            P1.Name = "DSP_TITLE"
            'P1.Size = New System.Drawing.Size(1125, 48)
            P1.TabIndex = 277
            P1.Text = P2
            'P1.TextHAlign = GrapeCity.Win.Common.TextHAlign.Left
            'P1.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

    ''' <summary>
    ''' 和暦変換
    ''' </summary>
    ''' <param name="P1">value</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_SET_WAREKI(ByVal P1 As Object) As String
        Dim D_DTT As String = ""
        Dim D_SQL As String = ""
        Dim D_WAREKI_TBL As DataTable = Nothing
        Try
            If IsNothing(P1) OrElse IsDBNull(P1) Then
                D_DTT = FNC_CNV_NUL(P1, Nothing)
            Else
                D_SQL = "EXECUTE SPC_SYS_WAREKIDATE " & "'" & P1.ToString & "'"
                D_WAREKI_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                If D_WAREKI_TBL.Rows.Count > 0 Then
                    D_DTT = D_WAREKI_TBL.Rows(0).Item("SYS_DATE")
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SET_WAREKI = D_DTT
        Exit Function
    End Function

    ''' <summary>
    ''' 西暦変換
    ''' </summary>
    ''' <param name="P1">control</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_SET_SEIREKI(ByVal P1 As Object) As String
        Dim D_DTT As String = ""
        Dim D_SQL As String = ""
        Dim D_SEIREKI_TBL As DataTable = Nothing
        Try
            If IsNothing(P1.Value) OrElse IsDBNull(P1.Value) Then
                D_DTT = FNC_CNV_NUL(P1.Value, Nothing)
            Else
                D_SQL = "EXECUTE SPC_SYS_SEIREKIDATE " & "'" & P1.Text & "'"
                D_SEIREKI_TBL = Utl_RDB.FNC_GET_TBL(D_SQL)
                If D_SEIREKI_TBL.Rows.Count > 0 Then
                    D_DTT = FNC_CNV_NUL((D_SEIREKI_TBL.Rows(0).Item("SYS_DATE")), "")
                End If
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_SET_SEIREKI = D_DTT
        Exit Function
    End Function

    ''' <summary>
    ''' set DateTime
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <param name="P2">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_DTT(ByVal P1 As Object, ByVal P2 As DateTime)
        Try
            Select Case TypeName(P1)
                Case "DateTimePicker"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P2 = Date.Now()
                        P1.Checked = False
                    Else
                        P1.Checked = True
                    End If
                    '
                    If P2 > P1.MaxDate Then
                        P1.Value = P1.MaxDate
                    ElseIf P2 < P1.MinDate Then
                        P1.Value = P1.MinDate
                    Else
                        P1.Value = P2
                    End If
                    '
                Case "GcDate"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P1.Value = Nothing
                    Else
                        If P2 > P1.MaxValue Then
                            P1.Value = P1.MaxValue
                        ElseIf P2 < P1.MinValue Then
                            P1.Value = P1.MinValue
                        Else
                            P1.Value = P2
                        End If
                    End If
                    '
                Case "GcDateTime"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P1.Value = Nothing
                    Else
                        If P2 > P1.MaxDate Then
                            P1.Value = P1.MaxDate
                        ElseIf P2 < P1.MinDate Then
                            P1.Value = P1.MinDate
                        Else
                            P1.Value = P2
                        End If
                    End If
                    '
                Case "GcTime"
                    Call FNC_SET_TIM(P1, TimeSpan.Parse(P2.ToString("HH:mm:ss.fffffff")))
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' set TimeSpan
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <param name="P2">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_TIM(ByVal P1 As Object, ByVal P2 As TimeSpan)
        Try
            Select Case TypeName(P1)
                Case "GcTime"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P1.Value = P2 = Nothing
                    Else
                        If P2 > P1.MaxValue Then
                            P1.Value = P1.MaxValue
                        ElseIf P2 < P1.MinValue Then
                            P1.Value = P1.MinValue
                        Else
                            P1.Value = P2
                        End If
                    End If
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' set Number
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <param name="P2">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_NUM(ByVal P1 As Object, ByVal P2 As Decimal)
        Try
            Select Case TypeName(P1)
                Case "NumericUpDown"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P1.value = 0
                    Else
                        If P2 > CType(P1, NumericUpDown).Maximum Then
                            P1.Value = P1.Maximum
                        ElseIf P2 < CType(P1, NumericUpDown).Minimum Then
                            P1.Value = P1.Minimum
                        Else
                            P1.Value = P2
                        End If
                    End If
                    '
                Case "GcNumber"
                    If IsNothing(P1) OrElse IsDBNull(P1) Then
                        P1.Maxvalue = Nothing
                    Else
                        If P2 > P1.Maxvalue Then
                            P1.Value = P1.Maxvalue
                        ElseIf P2 < P1.Minvalue Then
                            P1.Value = P1.Minvalue
                        Else
                            P1.Value = P2
                        End If
                    End If
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' set 
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <param name="P2">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_ITM(ByVal P1 As Object, ByVal P2 As Object)
        Try
            Select Case TypeName(P1)
                'Case "NumericUpDown"
                '    If IsNothing(P1) OrElse IsDBNull(P1) Then
                '        P1.value = 0
                '    Else
                '        If P2 > CType(P1, NumericUpDown).Maximum Then
                '            P1.Value = P1.Maximum
                '        ElseIf P2 < CType(P1, NumericUpDown).Minimum Then
                '            P1.Value = P1.Minimum
                '        Else
                '            P1.Value = P2
                '        End If
                '    End If
                '    '

                Case "GcText"
                    Try
                        CType(P1, GrapeCity.Win.Editors.GcTextBox).Text = P2.ToString
                    Catch ex As Exception
                        CType(P1, GrapeCity.Win.Editors.GcTextBox).Text = ""
                    End Try
                Case "GcNumber"
                    If P2 > P1.Maxvalue Then
                        P1.Value = P1.Maxvalue
                    ElseIf P2 < P1.Minvalue Then
                        P1.Value = P1.Minvalue
                    Else
                        Dim L_DEC As Decimal = 0
                        Decimal.TryParse(P2, L_DEC)
                        P1.Value = L_DEC
                    End If
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' シートの設定
    ''' </summary>
    ''' <param name="P2"></param>
    ''' <remarks></remarks>
    Public Shared Function FNC_PAD_LFT(P1 As String, ByVal P2 As Integer) As String
        FNC_PAD_LFT = ""
        Try
            '
            If IsNumeric(P1) Then
                Dim D_FMT As String = "{0:D" & P2.ToString() & "}"
                FNC_PAD_LFT = String.Format(D_FMT, P1)
            Else
                Dim D_FMT As String = "{0:D" & P2.ToString() & "}"
                FNC_PAD_LFT = String.Format(D_FMT, 0)
            End If

        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Function
    End Function
    ''' <summary>
    ''' set value to GcComboBox
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <param name="P2">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SET_COMB(ByVal P1 As Object, ByVal P2 As String)
        Dim I As Integer = 0
        '
        Try
            Select Case TypeName(P1)
                Case "GcComboBox", "CustomComboBox", "LibraryComboBox"
                    ' serch from P2
                    For I = 0 To P1.Items.Count - 1 Step 1
                        If P1.Items(I).SubItems.Count > 1 Then
                            If P2.Equals(P1.Items(I).SubItems.Item(1).P2.ToString()) Then
                                P1.SelectedIndex = I
                                GoTo EXIT_SUB
                            End If
                        End If
                    Next I
                    '
                    ' serch from text
                    For I = 0 To P1.Items.Count - 1 Step 1
                        If P2.Equals(P1.Items(I).SubItems.Item(0).P2.ToString()) Then
                            P1.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    P1.Text = ""
                    P1.SelectedIndex = -1
                    '
                Case "ComboBox"
                    ' search by P2
                    For I = 0 To P1.Items.Count - 1 Step 1
                        If P1.Items(I).Value = P2 Then
                            P1.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    ' search by text
                    For I = 0 To P1.Items.Count - 1 Step 1
                        If P1.Items(I).Text = P2 Then
                            P1.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    P1.Text = ""
                    P1.SelectedIndex = -1
                    '
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' fill in length 固定数文字列生成
    ''' </summary>
    ''' <param name="P1">target string</param>
    ''' <param name="P2">length</param>
    ''' <param name="OP1">fill string 詰文字</param>
    ''' <param name="OP2">type (add fill characters to True: back / False: before)</param>
    ''' <returns>fixed length string</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_LEN_DAT(ByVal P1 As String, ByVal P2 As Integer, Optional ByVal OP1 As Char = " ", Optional ByVal OP2 As Boolean = True) As String
        Dim D_Return As String = ""
        Dim D_Fill As String = ""
        '
        Try
            If OP1.Equals(CChar("")) Then
                OP1 = " "c
            End If
            '
            For I = 1 To P2 Step 1
                D_Fill &= OP1.ToString()
            Next I
            '
            If OP2 Then
                D_Return = Left(P1 & D_Fill, P2)
            Else
                D_Return = Right(D_Fill & P1, P2)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_LEN_DAT = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' left
    ''' </summary>
    ''' <param name="str">the leftmost characters are returned</param>
    ''' <param name="Length">how many characters to return</param>
    ''' <returns>number of characters from the left side of str</returns>
    ''' <remarks></remarks>
    Public Shared Function Left(ByVal str As String, ByVal Length As Integer) As String
        Dim D_Return As String = ""
        '
        Try
            If IsNothing(Length) OrElse Length < 0 Then
                Length = 0
            End If
            '
            D_Return = Microsoft.VisualBasic.Left(str, Length)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Left = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' right
    ''' </summary>
    ''' <param name="str">the rightmost characters are returned</param>
    ''' <param name="Length">how many characters to return</param>
    ''' <returns>number of characters from the right side of str</returns>
    ''' <remarks></remarks>
    Public Shared Function Right(ByVal str As String, ByVal Length As Integer) As String
        Dim D_Return As String = ""
        '
        Try
            If IsNothing(Length) OrElse Length < 0 Then
                Length = 0
            End If
            '
            D_Return = Microsoft.VisualBasic.Right(str, Length)
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        Right = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' fill in byte  固定バイト数文字列生成
    ''' </summary>
    ''' <param name="P1">target string</param>
    ''' <param name="P2">byte length</param>
    ''' <param name="OP1">fill string</param>
    ''' <param name="OP2">type (add fill characters to True: back / False: before)</param>
    ''' <returns>fixed byte string</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_BYT_DAT(ByVal P1 As String, ByVal P2 As Integer, Optional ByVal OP1 As Char = " ", Optional ByVal OP2 As Boolean = True) As String
        Dim D_Return As String = ""
        Dim D_Fill As String = ""
        '
        Try
            If OP1.Equals(CChar("")) Then
                OP1 = " "c
            End If
            '
            For I = 1 To P2 Step 1
                D_Fill &= OP1.ToString()
            Next I
            '
            If OP2 Then
                D_Return = LeftB(P1 & D_Fill, P2)
            Else
                D_Return = RightB(D_Fill & P1, P2)
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_BYT_DAT = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' left (byte count)
    ''' </summary>
    ''' <param name="str">the leftmost characters are returned</param>
    ''' <param name="Length">how many characters to return</param>
    ''' <returns>number of characters from the left side of str</returns>
    ''' <remarks></remarks>
    Public Shared Function LeftB(ByVal str As String, ByVal Length As Integer) As String
        Dim D_Return As String = ""
        Dim D_Character As String = ""
        Dim D_Byte As Integer = 0
        Dim D_Counter As Integer = 0
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        Try
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(str) < Length + 1 Then
                ' byte length is less than specified length
                D_Return = str
                GoTo EXIT_FUNCTION
            End If
            '
            For I = 0 To str.Length - 1 Step 1
                D_Character = str.Substring(I, 1)
                D_Byte = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(D_Character)
                '
                If D_Counter + D_Byte < Length + 1 Then
                    D_Return &= D_Character
                    D_Counter += D_Byte
                Else
                    For J = 1 To Length - D_Counter Step 1
                        ' fill space
                        D_Return &= " "
                        D_Counter += 1
                    Next J
                End If
                '
                If D_Character.Equals(Length) Then
                    Exit For
                End If
            Next I
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        LeftB = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' right (byte count)
    ''' </summary>
    ''' <param name="str">the rightmost characters are returned</param>
    ''' <param name="Length">how many characters to return</param>
    ''' <returns>number of characters from the right side of str</returns>
    ''' <remarks></remarks>
    Public Shared Function RightB(ByVal str As String, ByVal Length As Integer) As String
        Dim D_Return As String = ""
        Dim D_Character As String = ""
        Dim D_Byte As Integer = 0
        Dim D_Counter As Integer = 0
        Dim I As Integer = 0
        '
        Try
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(str) < Length + 1 Then
                ' byte length is less than specified length
                D_Return = str
                GoTo EXIT_FUNCTION
            End If
            '
            For I = str.Length - 1 To 0 Step -1
                D_Character = str.Substring(I, 1)
                D_Byte = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(D_Character)
                '
                If D_Counter + D_Byte < Length + 1 Then
                    D_Return = D_Character & D_Return
                    D_Counter += D_Byte
                Else
                    For J = 1 To Length - D_Counter Step 1
                        ' fill space
                        D_Return = " " & D_Return
                        D_Counter += 1
                    Next J
                End If
                '
                If D_Character.Equals(Length) Then
                    Exit For
                End If
            Next I
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        RightB = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' 端数処理
    ''' </summary>
    ''' <param name="P1">処理対象数値</param>
    ''' <param name="P2">処理桁数 [小数第○位を指定]</param>
    ''' <param name="OP1">モード (1:切り捨て/ 2:切り上げ / 3:四捨五入 )</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CNF_NUM(ByVal P1 As Decimal, ByVal P2 As Integer, Optional ByVal OP1 As Integer = 0) As Decimal
        Dim D_Return As Decimal = P1
        '
        Try
            Select Case OP1
                Case 2
                    '切り上げ
                    D_Return = IIf(P1 < 0, -1, 1) * Math.Ceiling(CDec(Math.Abs(P1) * Math.Pow(10, P2 - 1))) / Math.Pow(10, P2 - 1)
                Case 1
                    '切り捨て
                    D_Return = IIf(P1 < 0, -1, 1) * Math.Floor(CDec(Math.Abs(P1) * Math.Pow(10, P2 - 1))) / Math.Pow(10, P2 - 1)
                Case 3
                    '四捨五入
                    D_Return = IIf(P1 < 0, -1, 1) * Math.Round(CDec(Math.Abs(P1) * Math.Pow(10, P2 - 1))) / Math.Pow(10, P2 - 1)
                Case Else
                    '切り捨て
                    D_Return = IIf(P1 < 0, -1, 1) * Math.Floor(CDec(Math.Abs(P1) * Math.Pow(10, P2 - 1))) / Math.Pow(10, P2 - 1)
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_CNF_NUM = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' 消費税計算
    ''' </summary>
    ''' <param name="P1">基準金額</param>
    ''' <param name="P2">税率(% 値)</param>
    ''' <param name="OP1">端数処理 (1:切り捨て/ 2:切り上げ / 3:四捨五入 )</param>
    ''' <param name="OP2">計算方法 (1:税抜金額から計算 / 2:税込金額から計算)</param>
    ''' <returns>消費税額</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CAL_TAX(ByVal P1 As Decimal, ByVal P2 As Decimal, Optional ByVal OP1 As Integer = 2, Optional ByVal OP2 As Integer = 1) As Decimal
        Dim D_Return As Decimal = 0
        Dim D_TAX As Decimal = 0
        Dim D_TMP As Decimal = 0
        '
        Try
            Select Case OP2
                Case 1
                    '税抜金額から計算
                    D_Return = FNC_CNF_NUM(CDec(P1 * CDec(P2 / 100)), 1, OP1)
                Case Else
                    '税込金額から計算
                    D_TMP = FNC_CNF_NUM(CDec((P1 * 100) / CDec(100 + P2)), 1, 2)
                    D_TAX = P1 - D_TMP
                    D_TMP = FNC_CNF_NUM(D_TMP * (1 + P2 / 100), 1, OP1)
                    '
                    If D_TMP.Equals(CDec(P1)) Then
                        D_Return = D_TAX
                    Else
                        '調整
                        D_Return = D_TAX - (P1 - D_TMP)
                    End If
            End Select
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        FNC_CAL_TAX = D_Return
        Exit Function
    End Function

#End Region

#Region "Control"

    '    ''' <summary>
    '    '''　キーボードによるコントロールの移動 (Enter / Shft + Enter / Up/ Down)
    '    ''' </summary>
    '    ''' <param name="P1">Control</param>
    '    ''' <param name="P2">KeyEventArgs</param>
    '    ''' <returns>0:移動しない / 1:次 / 2:前</returns>
    '    ''' <remarks></remarks>
    '    Public Shared Function FNC_MOV(ByRef P1 As System.Windows.Forms.Control, ByRef P2 As KeyEventArgs) As Integer
    '        Dim D_Return As Integer = 0
    '        '
    '        Try
    '            Select Case TypeName(P1)
    '                Case "GcTextBox"
    '                    If CType(P1, GrapeCity.Win.Editors.GcTextBox).Multiline Then
    '                        '複数行
    '                        GoTo EXIT_FUNCTION
    '                    End If
    '                Case "GcComboBox"
    '                    If P2.KeyCode.Equals(Keys.Down) OrElse P2.KeyCode.Equals(Keys.Up) Then
    '                        '上下キー選択
    '                        GoTo EXIT_FUNCTION
    '                    End If
    '                Case "GcButton"
    '                    If P2.KeyCode.Equals(Keys.Enter) Then
    '                        'ボタン選択
    '                        GoTo EXIT_FUNCTION
    '                    End If
    '                    'Case "ListView"
    '                    '    If Not (IsNothing(Utl_RDB.D_RS) OrElse IsDBNull(Utl_RDB.D_RS)) AndAlso Utl_RDB.D_RS.Rows.Count > 0 Then
    '                    '        'ListViewの移動
    '                    '        GoTo EXIT_FUNCTION
    '                    '    End If
    '            End Select
    '            '
    '            If (P2.KeyCode.Equals(Keys.Enter) AndAlso Not P2.Shift) OrElse P2.KeyCode.Equals(Keys.Down) Then
    '                D_Return = 1
    '            ElseIf (P2.KeyCode.Equals(Keys.Enter) AndAlso P2.Shift) OrElse P2.KeyCode.Equals(Keys.Up) Then
    '                D_Return = 2
    '            Else
    '                GoTo EXIT_FUNCTION
    '            End If
    '            '
    '        Catch ex As Exception
    '            Call FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_FUNCTION:
    '        FNC_MOV = D_Return
    '        Exit Function
    '    End Function

    ''' <summary>
    ''' screen clear
    ''' </summary>
    ''' <param name="Target">Form object</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SCR_CLR(ByRef Target As Object)
        Dim D_Control As Object = Nothing
        Dim I As Integer = 0
        '
        Try
            For Each D_Control In Target.Controls
                Select Case TypeName(D_Control)
                    Case "Button", "GcButton"
                        D_Control.BackColor = ConstantVariable.ButtonLostFocus
                        D_Control.ForeColor = ConstantVariable.FormForeColor
                        D_Control.Cursor = Cursors.Hand
                        If TypeName(D_Control).Equals("GcButton") Then
                            D_Control.FlatStyle = GrapeCity.Win.Common.FlatStyleEx.Standard
                            D_Control.FlatAppearance.BorderColor = System.Drawing.Color.Black
                            D_Control.FlatAppearance.MouseOverBackColor = ConstantVariable.ButtonGotFocus
                        Else
                            D_Control.FlatStyle = FlatStyle.Standard
                        End If
                    Case "CheckBox", "RadioButton", "GcCheckBox", "GcRadioButton"
                        D_Control.BackColor = System.Drawing.Color.Transparent
                        D_Control.ForeColor = ConstantVariable.FormForeColor
                        If Not _DebugMode Then
                            D_Control.Checked = False
                        End If
                    Case "ComboBox"
                        D_Control.DropDownStyle = ComboBoxStyle.DropDown
                        D_Control.FlatStyle = FlatStyle.Flat
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Off
                        Call _BackColorClear(D_Control, False)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                            D_Control.SelectedIndex = -1
                            D_Control.Items.Clear()
                        End If
                    Case "GcComboBox", "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        D_Control.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
                        D_Control.DropDownStyle = ComboBoxStyle.DropDown
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Off
                        D_Control.AutoSelect = True
                        D_Control.DropDown.AutoWidth = True
                        D_Control.HighlightText = True
                        D_Control.ListHeaderPane.Visible = False
                        '
                        D_Control.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
                        D_Control.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
                        D_Control.AutoComplete.MatchingMode = GrapeCity.Win.Editors.AutoCompleteMatchingMode.AmbiguousMatchAll
                        D_Control.AutoComplete.HighlightMatchedText = True
                        D_Control.AutoComplete.HighlightStyle.Font = ConstantVariable.TextFont
                        D_Control.AutoComplete.HighlightStyle.ForeColor = ConstantVariable.AutoCompleteForeColor
                        D_Control.AutoComplete.CandidateListItemFont = ConstantVariable.TextFont
                        D_Control.AutoComplete.HighlightStyle.BackColor = ConstantVariable.AutoCompleteBackColor
                        '
                        For I = 0 To D_Control.SideButtons.Count - 1 Step 1
                            Select Case TypeName(D_Control.SideButtons(I))
                                Case "DropDownButton"
                                    D_Control.SideButtons(I).FlatAppearance.BorderColor = System.Drawing.Color.Black
                            End Select
                        Next I
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                            D_Control.SelectedIndex = -1
                            If TypeName(D_Control).Equals("GcComboBox") Then
                                D_Control.Text = ""
                                D_Control.SelectedIndex = -1
                                D_Control.Items.Clear()
                            ElseIf TypeName(D_Control).Equals("CustomComboBox") Then
                                D_Control.Text = ""
                                D_Control.SelectedIndex = -1
                                D_Control.Items.Clear()
                            ElseIf TypeName(D_Control).Equals("LibraryComboBox") Then
                                D_Control.Text = ""
                                D_Control.SelectedIndex = -1
                                D_Control.Items.Clear()
                                If D_Control.IsSystemLibrary Then
                                    D_Control.Reset()
                                End If
                            End If
                        End If
                    Case "DateTimePicker"
                        D_Control.ShowCheckBox = True
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Off
                        Call _BackColorClear(D_Control, False)
                        'Call SetDateTime(D_Control, Date.Now())
                    Case "GcDate", "GcDateTime", "GcTime"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        D_Control.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
                        D_Control.HighlightText = GrapeCity.Win.Editors.HighlightText.All
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Off
                        D_Control.Spin.AllowSpin = False
                        For I = 0 To D_Control.SideButtons.Count - 1 Step 1
                            Select Case TypeName(D_Control.SideButtons(I))
                                Case "DropDownButton"
                                    D_Control.SideButtons(I).FlatAppearance.BorderColor = System.Drawing.Color.Black
                            End Select
                        Next I
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = Nothing
                        End If
                    Case "Label", "LinkLabel", "GcLabel"
                        D_Control.ForeColor = ConstantVariable.FormForeColor
                        If Not _DebugMode Then
                            If Mid(D_Control.Name, 1, 4).Equals("DSP_") Then
                                D_Control.Text = ""
                            End If
                        End If
                    Case "ListView"
                        D_Control.Clear()
                    Case "GcListBox"
                        D_Control.Items.Clear()
                    Case "MaskedTextBox"
                        D_Control.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                        End If
                        '--▼　2016.02.06 修正:ここから　------------------------------------------------------
                        '      GcMaskコントロールの修正
                        '--------------------------------------------------------------------------------------
                        '
                        'Case "GcMask"
                        '    D_Control.BorderStyle = BorderStyle.FixedSingle
                        '    D_Control.HighlightText = True
                        '    Call _BackColorClear(D_Control, True)
                        '    If Not _DebugMode Then
                        '        D_Control.Value = ""
                        '    End If
                    Case "GcMask"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        D_Control.HighlightText = GrapeCity.Win.Editors.HighlightText.All
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = ""
                        End If
                        '--▲　2016.02.06 修正:ここまで　------------------------------------------------------
                    Case "NumericUpDown"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            If D_Control.Minimum > 0 Then
                                D_Control.Value = D_Control.Minimum
                            Else
                                D_Control.Value = 0
                            End If
                            D_Control.Text = ""
                        End If
                    Case "GcNumber"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        D_Control.AlternateText.DisplayZero.Text = "0"
                        D_Control.AlternateText.Zero.Text = "0"
                        D_Control.HighlightText = True
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Disable
                        D_Control.Spin.AllowSpin = False
                        D_Control.Spin.SpinOnKeys = False
                        D_Control.Spin.SpinOnWheel = False
                        D_Control.Spin.Wrap = False
                        D_Control.SideButtons.Clear()
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = Nothing
                        End If
                    Case "PictureBox"
                        Call FNC_SCR_CLR(D_Control)
                        If Not _DebugMode Then
                            If Not Mid(D_Control.Name, 1, 4).Equals("DSP_") Then
                                If Not IsNothing(D_Control.Image) Then
                                    D_Control.Image.Dispose()
                                    D_Control.Image = Nothing
                                End If
                            End If
                        End If
                    Case "TextBox", "GcTextBox"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        If TypeName(D_Control).Equals("GcTextBox") Then
                            D_Control.HighlightText = True
                        End If
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                        End If
                    Case "NumberReference", "TextReference"
                        Call FNC_SCR_CLR(D_Control)
                        If Not _DebugMode Then
                            D_Control.Clear()
                        End If
                        '
                    Case "ThumbnailBox"
                        Call FNC_SCR_CLR(D_Control)
                        If Not _DebugMode Then
                            D_Control.ClearImage()
                        End If
                        '
                    Case "CalenderDate", "CalendarYearMonth", "TimePicker"
                        If Not _DebugMode Then
                            D_Control.Clear()
                        End If
                        '
                    Case "FlowLayoutPanel", "GcFlowLayoutContainer", "GroupBox", "Panel", "GcContainer"

                        If D_Control.Name = "PNL_Header" Then
                            '
                        Else
                            '
                            If TypeName(D_Control.Parent).Equals("GcTabPage") OrElse TypeName(D_Control.Parent).Equals("TabPage") Then
                                D_Control.BackColor = D_Control.Parent.Parent.BackColor
                            Else
                                D_Control.BackColor = D_Control.Parent.BackColor
                                D_Control.ForeColor = ConstantVariable.FormForeColor
                            End If
                            Call FNC_SCR_CLR(D_Control)
                        End If
                    Case "TabControl", "GcTabControl"
                        Call _TabControlClear(D_Control)
                    Case "GcMultiRow"
                        Call _MultiRowClear(D_Control)
                    Case "GcFunctionKey"
                        '
                    Case "ShapeContainer"
                        '
                    Case "GcClassicFunctionKey"
                        '
                    Case "Ctl_USR_IFO"
                        '
                    Case "Ctl_MOD_IFO"
                        '
                    Case "StatusBar"
                    Case Else
                        If _WarningFlag Then
                            MessageBox.Show("意図しないコンポーネント " & TypeName(D_Control) & " が利用されました。" & vbCrLf & "Name : " & Target.GetType.FullName & "." & D_Control.Name & vbCrLf & "システムが正常に動作しない可能性があります。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            _WarningFlag = False
                        End If
                End Select
            Next D_Control
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' text clear
    ''' </summary>
    ''' <param name="Target"></param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_TXT_CLR(ByRef Target As Object)
        Dim D_Control As Object = Nothing
        Dim D_TabPage As Object = Nothing
        Dim I As Integer = 0
        '
        Try
            For Each D_Control In Target.Controls
                Select Case TypeName(D_Control)
                    Case "CheckBox", "RadioButton", "GcCheckBox", "GcRadioButton"
                        If Not _DebugMode Then
                            D_Control.Checked = False
                        End If
                    Case "ComboBox"
                        Call _BackColorClear(D_Control, False)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                            D_Control.SelectedIndex = -1
                        End If
                    Case "GcComboBox", "CustomComboBox"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                            D_Control.SelectedIndex = -1
                        End If
                    Case "LibraryComboBox"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                            D_Control.SelectedIndex = -1
                        End If
                        D_Control.SelectedIndex = D_Control.InitialIndex
                    Case "DateTimePicker"
                        Call _BackColorClear(D_Control, False)
                        If Not _DebugMode Then
                            Call FNC_SET_DTT(D_Control, Date.Now())
                        End If
                    Case "GcDate", "GcDateTime", "GcTime"
                        D_Control.BorderStyle = BorderStyle.FixedSingle
                        D_Control.HighlightText = GrapeCity.Win.Editors.HighlightText.All
                        D_Control.ImeMode = System.Windows.Forms.ImeMode.Off
                        D_Control.Spin.AllowSpin = False
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = Nothing
                        End If
                    Case "Label", "LinkLabel", "GcLabel"
                        If Not _DebugMode Then
                            If Mid(D_Control.Name, 1, 4).Equals("DSP_") Then
                                D_Control.Text = ""
                            End If
                        End If
                    Case "MaskedTextBox"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                        End If
                    Case "GcMask"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = ""
                        End If
                    Case "NumericUpDown"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            If D_Control.Minimum > 0 Then
                                D_Control.Value = D_Control.Minimum
                            Else
                                D_Control.Value = 0
                            End If
                            D_Control.Text = ""
                        End If
                    Case "GcNumber"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Value = Nothing
                        End If
                    Case "TextBox", "GcTextBox"
                        Call _BackColorClear(D_Control, True)
                        If Not _DebugMode Then
                            D_Control.Text = ""
                        End If
                    Case "NumberReference", "TextReference"
                        If Not _DebugMode Then
                            D_Control.Clear()
                        End If
                        '
                    Case "ThumbnailBox"
                        If Not _DebugMode Then
                            D_Control.ClearImage()
                        End If
                        '
                    Case "CalenderDate"
                        If Not _DebugMode Then
                            D_Control.Clear()
                        End If
                        '
                    Case "FlowLayoutPanel", "GcFlowLayoutContainer", "GroupBox", "Panel", "GcContainer"
                        Call FNC_TXT_CLR(D_Control)
                    Case "TabControl"
                        For Each D_TabPage In Target.TabPages
                            Call FNC_TXT_CLR(D_TabPage)
                        Next D_TabPage
                    Case "GcTabControl"
                        For Each D_TabPage In CType(D_Control, GrapeCity.Win.Containers.GcTabControl).TabPages
                            Call FNC_TXT_CLR(D_TabPage)
                        Next D_TabPage
                    Case "GcMultiRow"
                        D_Control.RowCount = _InitialMultiRowCount
                End Select
            Next D_Control
            '
        Catch ex As Exception
            Throw New Exception("Class Library:" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ComboBox IsSystemLibrary設定
    ''' </summary>
    ''' <param name="Target"></param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_CMB_SET(ByRef Target As Object)
        Dim D_Control As Object = Nothing
        Dim D_SQL As String = ""
        Dim D_TBL As DataTable = Nothing
        Try
            For Each D_Control In Target.Controls
                Select Case TypeName(D_Control)
                    'Case "GcComboBox", "CustomComboBox", "LibraryComboBox"
                    Case "LibraryComboBox"
                        If D_Control.IsSystemLibrary = False Then
                            D_Control.IsSystemLibrary = True
                        End If
                        'If Not _DebugMode Then
                        '    D_Control.Text = ""
                        '    D_Control.SelectedIndex = -1
                        'End If
                End Select
            Next
            '
        Catch ex As Exception
            Throw New Exception("Class Library:" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    ''' <summary>
    ''' BackColor clear
    ''' </summary>
    ''' <param name="Target">Object</param>
    ''' <param name="Flag">True: Target has readonly propaty / False: Target does not have readonly propaty</param>
    ''' <remarks></remarks>
    Private Shared Sub _BackColorClear(ByRef Target As Object, ByVal Flag As Boolean)
        If Flag Then
            If Not Target.ReadOnly AndAlso Target.Enabled Then
                Target.BackColor = ConstantVariable.ObjectLostFocus
            End If

            'If Not Target.ReadOnly AndAlso Target.Enabled Then
            '    Target.BackColor = ConstantVariable.ObjectLostFocus
            'Else
            '    Target.BackColor = ConstantVariable.ObjectDisabled
            'End If
        Else
            If Not Target.ReadOnly AndAlso Target.Enabled Then
                Target.BackColor = ConstantVariable.ObjectLostFocus
            End If

            'If Target.Enabled Then
            '    Target.BackColor = ConstantVariable.ObjectLostFocus
            'Else
            '    Target.BackColor = ConstantVariable.ObjectDisabled
            'End If
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' tab control clear
    ''' </summary>
    ''' <param name="Target">TabControl</param>
    ''' <remarks></remarks>
    Private Shared Sub _TabControlClear(ByRef Target As Object)
        Dim D_Object As Object = Nothing
        '
        If TypeName(Target).Equals("GcTabControl") Then
            Target.Appearance = GrapeCity.Win.Containers.TabAppearance.Standard
        Else
            Target.Appearance = System.Windows.Forms.TabAppearance.Normal
        End If
        Target.BackColor = Target.Parent.BackColor
        '
        For Each D_Object In Target.TabPages
            D_Object.BackColor = ConstantVariable.HeaderBackColor
            D_Object.ForeColor = ConstantVariable.HeaderForeColor
            '
            Call FNC_SCR_CLR(D_Object)
        Next D_Object
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcMultiRow clear
    ''' </summary>
    ''' <param name="Target">GcMultiRow</param>
    ''' <remarks></remarks>
    Private Shared Sub _MultiRowClear(ByRef Target As GcMultiRow)
        Dim D_Cell As Object = Nothing
        Dim D_Control As Object = Nothing
        Dim D_Template As Template = Nothing
        Dim I As Integer = 0
        '
        ' set style
        Target.BackColor = ConstantVariable.TableBackColor
        Target.SplitMode = SplitMode.None
        Target.EditMode = EditMode.EditOnEnter
        Target.MouseWheelCount = 1
        Target.MultiSelect = False
        'Target.AllowUserToAddRows = True
        'Target.AllowUserToDeleteRows = True
        Target.AllowUserToResize = False
        Target.AllowUserToAutoFitColumns = False
        '
        ' set row color
        Target.RowsDefaultCellStyle.BackColor = ConstantVariable.TableRowColor
        'Target.RowsDefaultCellStyle.DisabledBackColor = ConstantVariable.ObjectDisabled
        Target.RowsDefaultCellStyle.MouseOverBackColor = ConstantVariable.TableMouseOverColor
        Target.RowsDefaultCellStyle.EditingBackColor = ConstantVariable.ObjectGotFocus
        '
        ' set header color
        Target.RowsDefaultHeaderCellStyle.BackColor = ConstantVariable.TableRowColor
        'Target.RowsDefaultHeaderCellStyle.DisabledBackColor = ConstantVariable.ObjectDisabled
        Target.RowsDefaultHeaderCellStyle.MouseOverBackColor = ConstantVariable.TableMouseOverColor
        Target.RowsDefaultHeaderCellStyle.EditingBackColor = ConstantVariable.ObjectGotFocus
        '
        ' set odd row color
        Target.AlternatingRowsDefaultCellStyle.BackColor = ConstantVariable.TableOddRowColor
        'Target.AlternatingRowsDefaultCellStyle.DisabledBackColor = ConstantVariable.ObjectDisabled
        Target.AlternatingRowsDefaultCellStyle.MouseOverBackColor = ConstantVariable.TableMouseOverColor
        Target.AlternatingRowsDefaultCellStyle.EditingBackColor = ConstantVariable.ObjectGotFocus
        '
        ' set odd header color
        Target.AlternatingRowsDefaultHeaderCellStyle.BackColor = ConstantVariable.TableOddRowColor
        'Target.AlternatingRowsDefaultHeaderCellStyle.DisabledBackColor = ConstantVariable.ObjectDisabled
        Target.AlternatingRowsDefaultHeaderCellStyle.MouseOverBackColor = ConstantVariable.TableMouseOverColor
        Target.AlternatingRowsDefaultHeaderCellStyle.EditingBackColor = ConstantVariable.ObjectGotFocus

        ' set Shortcut key
        Target.ShortcutKeyManager.Clear()
        ' cell move
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToNextCellThenControl, Keys.Tab)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToPreviousCellThenControl, Keys.Shift Or Keys.Tab)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToNextCellThenControl, Keys.Enter)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToPreviousCellThenControl, Keys.Shift Or Keys.Enter)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToNextRow, Keys.Down)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToPreviousRow, Keys.Up)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToNextCellThenControl, Keys.Right)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToPreviousCellThenControl, Keys.Left)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToLastCellInRow, Keys.End)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToFirstCellInRow, Keys.Home)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToLastCell, Keys.Control Or Keys.End)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToFirstCell, Keys.Control Or Keys.Home)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToNextPage, Keys.PageDown)
        Target.ShortcutKeyManager.Register(SelectionActions.MoveToPreviousPage, Keys.PageUp)
        ' cell edit
        Target.ShortcutKeyManager.Register(SelectionActions.SelectAll, Keys.Control Or Keys.A)
        Target.ShortcutKeyManager.Register(EditingActions.Copy, Keys.Control Or Keys.C)
        Target.ShortcutKeyManager.Register(EditingActions.Cut, Keys.Control Or Keys.X)
        Target.ShortcutKeyManager.Register(EditingActions.Paste, Keys.Control Or Keys.V)
        Target.ShortcutKeyManager.Register(EditingActions.Paste, Keys.Insert)
        Target.ShortcutKeyManager.Register(EditingActions.Clear, Keys.Delete)
        Target.ShortcutKeyManager.Register(EditingActions.InputNullValue, Keys.Control Or Keys.D0)
        Target.ShortcutKeyManager.Register(EditingActions.InputNullValue, Keys.Control Or Keys.NumPad0)
        Target.ShortcutKeyManager.Register(EditingActions.ShowDropDown, Keys.Alt Or Keys.Down Or Keys.Space)
        '
        If IsNothing(Target.Template) Then
            Return
        End If
        If Not _DebugMode Then
            Target.RowCount = _InitialMultiRowCount
        End If
        '
        ' initialize template
        D_Template = Target.Template
        Call TemplateClear(D_Template)
        Target.Template = D_Template
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' clear template of MultiRow
    ''' </summary>
    ''' <param name="Target">template of MultiRow</param>
    ''' <remarks></remarks>
    Public Shared Sub TemplateClear(ByRef Target As GrapeCity.Win.MultiRow.Template)
        Dim D_Cell As Object = Nothing
        Dim D_Control As Object = Nothing
        Dim I As Integer = 0
        '
        Try
            For Each D_Cell In Target.ColumnHeaders
                D_Cell.BackColor = ConstantVariable.TableBackColor
                For Each D_Control In D_Cell.Cells
                    Select Case TypeName(D_Control)
                        Case "ColumnHeaderCell"
                            D_Control.FlatStyle = FlatStyle.Flat
                            D_Control.Style.ImeMode = ImeMode.Off
                            D_Control.Style.BackColor = ConstantVariable.HeaderBackColor
                            D_Control.Style.ForeColor = ConstantVariable.HeaderForeColor
                        Case "CheckBoxCell"
                            D_Control.FlatStyle = FlatStyle.Standard
                            D_Control.Style.BackColor = ConstantVariable.HeaderBackColor
                            D_Control.Style.ForeColor = ConstantVariable.HeaderForeColor
                    End Select
                Next D_Control
            Next D_Cell
            '
            Target.Row.BackColor = ConstantVariable.TableBackColor
            For Each D_Cell In Target.Row.Cells
                D_Cell.Style.ImeMode = ImeMode.Off
                '
                Select Case TypeName(D_Cell)
                    Case "RowHeaderCell"
                        D_Cell.FlatStyle = FlatStyle.Flat
                    Case "ButtonCell"
                        D_Cell.FlatStyle = FlatStyle.Standard
                    Case "CheckBoxCell"
                        D_Cell.FlatStyle = FlatStyle.Standard
                        D_Cell.Value = False
                    Case "ImageCell"
                        D_Cell.TabStop = False
                    Case "LabelCell"
                        D_Cell.TabStop = False
                        D_Cell.Selectable = False
                        If Not _DebugMode Then
                            If Mid(D_Cell.Name, 1, 4).Equals("DSP_") Then
                                D_Cell.Value = ""
                            End If
                        End If
                    Case "LinkLabelCell"
                        D_Cell.LinkColor = System.Drawing.Color.Blue
                        D_Cell.VisitedLinkColor = System.Drawing.Color.Blue
                        If Not _DebugMode Then
                            If Mid(D_Cell.Name, 1, 4).Equals("DSP_") Then
                                D_Cell.Value = ""
                            End If
                        End If
                    Case "PopupCell"
                        '
                    Case "RadioGroupCell"
                        '
                    Case "SummaryCell"
                        D_Cell.TabStop = False
                    Case "GcComboBoxCell"
                        D_Cell.ShortcutKeys.Clear()
                        D_Cell.HighlightText = True
                        D_Cell.Spin.AllowSpin = False
                        D_Cell.Spin.SpinOnKeys = False
                        D_Cell.Spin.SpinOnWheel = False
                        D_Cell.Spin.Wrap = False
                        D_Cell.DropDownStyle = GrapeCity.Win.MultiRow.MultiRowComboBoxStyle.DropDown
                        For I = 0 To D_Cell.SideButtons.Count - 1 Step 1
                            Select Case TypeName(D_Cell.SideButtons(I))
                                Case "DropDownButton"
                                    D_Cell.SideButtons(I).FlatAppearance.BorderColor = System.Drawing.Color.Black
                            End Select
                        Next I
                        If Not _DebugMode Then
                            D_Cell.Items.Clear()
                            D_Cell.Value = ""
                        End If
                    Case "GcDateTimeCell"
                        D_Cell.ShortcutKeys.Clear()
                        'D_Cell.SideButtons.Clear()
                        D_Cell.Spin.AllowSpin = False
                        D_Cell.Spin.SpinOnKeys = False
                        D_Cell.Spin.SpinOnWheel = False
                        D_Cell.Spin.Wrap = False
                        D_Cell.FlatStyle = FlatStyle.Flat
                        D_Cell.HighlightText = GrapeCity.Win.Editors.HighlightText.All
                        D_Cell.Style.ImeMode = ImeMode.Disable
                        If Not _DebugMode Then
                            D_Cell.Value = Nothing
                        End If
                    Case "GcMaskCell"
                        D_Cell.ShortcutKeys.Clear()
                        D_Cell.Spin.AllowSpin = False
                        D_Cell.Spin.SpinOnKeys = False
                        D_Cell.Spin.SpinOnWheel = False
                        D_Cell.Spin.Wrap = False
                        D_Cell.HighlightText = GrapeCity.Win.Editors.HighlightText.All
                        If Not _DebugMode Then
                            D_Cell.Value = Nothing
                        End If
                    Case "GcNumberCell"
                        D_Cell.ShortcutKeys.Clear()
                        D_Cell.SideButtons.Clear()
                        D_Cell.HighlightText = True
                        D_Cell.Spin.AllowSpin = False
                        D_Cell.Spin.SpinOnKeys = False
                        D_Cell.Spin.SpinOnWheel = False
                        D_Cell.Spin.Wrap = False
                        D_Cell.Style.ImeMode = ImeMode.Disable
                        If Not _DebugMode Then
                            D_Cell.Value = Nothing
                        End If
                    Case "GcProgressBarCell"
                        D_Cell.TabStop = False
                        D_Cell.Selectable = False
                        D_Cell.Value = 0
                    Case "GcTextBoxCell"
                        D_Cell.ShortcutKeys.Clear()
                        D_Cell.SideButtons.Clear()
                        D_Cell.HighlightText = True
                        If Not _DebugMode Then
                            D_Cell.Value = ""
                        End If
                    Case "GcBarCodeCell"
                        D_Cell.TabStop = False
                    Case Else
                        If _WarningFlag Then
                            MessageBox.Show("意図しないセルコンポーネント " & TypeName(D_Cell) & " が利用されました。" & vbCrLf & "Name : " & Target.GetType.FullName & "." & D_Cell.Name & vbCrLf & "システムが正常に動作しない可能性があります。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            _WarningFlag = False
                        End If
                End Select
            Next D_Cell
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' set value to GcComboBox
    ''' </summary>
    ''' <param name="Target">target component</param>
    ''' <param name="Value">value</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_CMB_SET(ByVal Target As Object, ByVal Value As String)
        Dim I As Integer = 0
        '
        Try
            Select Case TypeName(Target)
                Case "GcComboBox", "CustomComboBox", "LibraryComboBox"
                    ' serch from value
                    For I = 0 To Target.Items.Count - 1 Step 1
                        If Target.Items(I).SubItems.Count > 1 Then
                            If Value.Equals(Target.Items(I).SubItems.Item(1).Value.ToString()) Then
                                Target.SelectedIndex = I
                                GoTo EXIT_SUB
                            End If
                        End If
                    Next I
                    '
                    ' serch from text
                    For I = 0 To Target.Items.Count - 1 Step 1
                        If Value.Equals(Target.Items(I).SubItems.Item(0).Value.ToString()) Then
                            Target.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    Target.Text = ""
                    Target.SelectedIndex = -1
                    '
                Case "ComboBox"
                    ' search by value
                    For I = 0 To Target.Items.Count - 1 Step 1
                        If Target.Items(I).Value = Value Then
                            Target.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    ' search by text
                    For I = 0 To Target.Items.Count - 1 Step 1
                        If Target.Items(I).Text = Value Then
                            Target.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    Next I
                    '
                    Target.Text = ""
                    Target.SelectedIndex = -1
                    '
            End Select
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' リストビュー設定
    ''' </summary>
    ''' <param name="P1">データテーブル</param>
    ''' <param name="P2">ListView</param>
    ''' <param name="OP1">整数フォーマット</param>
    ''' <param name="OP2">実数フォーマット</param>
    ''' <param name="OP3">日時フォーマット</param>
    ''' <param name="OP4">日付フォーマット</param>
    ''' <param name="OP5">時刻フォーマット</param>
    ''' <param name="OPC">個別フォーマット [Key:列名 / Value:フォーマット]</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_CNF_LST( _
        ByVal P1 As DataTable, _
        ByRef P2 As ListView, _
        Optional ByVal OP1 As String = "0", _
        Optional ByVal OP2 As String = "#,##0.##", _
        Optional ByVal OP3 As String = "yyyy/MM/dd HH:mm:ss", _
        Optional ByVal OP4 As String = "yyyy/MM/dd", _
        Optional ByVal OP5 As String = "HH:mm:ss", _
        Optional ByVal OPC As Hashtable = Nothing _
    )
        Dim C_SCL_WDT As Integer = 17
        Dim C_HEAD_HIT As Integer = 23
        Dim C_ROW_HIT As Integer = 20
        '
        Dim I As Integer = 0
        Dim J As Integer = 0
        Dim D_COL_HED() As ColumnHeader = Nothing
        Dim D_ITM() As ListViewItem = Nothing
        Dim D_DAT() As String = Nothing
        Dim D_CLR As System.Drawing.Color() = {System.Drawing.Color.GhostWhite, System.Drawing.Color.LightCyan}
        Dim D_COL As Integer = 0
        Dim D_ROW_WDT As Integer = 0
        Dim D_LST_WDT As Integer = 0
        Dim D_ROW_HIT As Integer = 0
        Dim D_LST_HIT As Integer = 0

        Dim D_TAG_OBJ As Object() = Nothing
        '
        Try
            'SQL server data type -> VB.NET data type
            'bit                  -> Boolean
            'tinyint              -> Byte
            'smallint             -> Int16
            'int                  -> Int32
            'bigint               -> Int64
            'real                 -> Single
            'float                -> Double
            'decimal              -> Decimal
            'numeric              -> Decimal
            'smallmoney           -> Decimal
            'money                -> Decimal
            'smalldatetime        -> DateTime
            'datetime             -> DateTime
            'datetime2            -> DateTime
            'date                 -> DateTime
            'time                 -> TimeSpan
            'datetimeoffset       -> DateTimeOffset
            'char                 -> String
            'nchar                -> String
            'varchar              -> String
            'nvarchar             -> String
            'binary               -> Byte[]
            'varbinary            -> Byte[]
            '
            '初期化
            Cursor.Current = Cursors.WaitCursor
            P2.BeginUpdate()
            P2.Visible = False
            P2.Clear()
            '
            If IsNothing(P1) Then
                GoTo EXIT_SUB
            End If
            '
            'ソート用のイベント追加
            'P2.HeaderStyle = ColumnHeaderStyle.Clickable
            'RemoveHandler P2.ColumnClick, AddressOf FNC_SET_LST
            'AddHandler P2.ColumnClick, AddressOf FNC_SET_LST
            '
            'ソート用の情報 -> ListView のタグに保存
            ReDim D_TAG_OBJ(6)
            D_TAG_OBJ(0) = P1
            D_TAG_OBJ(1) = OP1
            D_TAG_OBJ(2) = OP2
            D_TAG_OBJ(3) = OP3
            D_TAG_OBJ(4) = OP4
            D_TAG_OBJ(5) = OP5
            D_TAG_OBJ(6) = OPC
            P2.Tag = D_TAG_OBJ
            '
            If Utl_RDB.FNC_CHK_DAT(P1, True) Then
                ReDim D_COL_HED(P1.Columns.Count)
                D_COL_HED(0) = New ColumnHeader()
                D_COL_HED(0).Text = ""
                '
                '最左端のカラムが正しく TextAlign 設定できないので、空列を入れて幅を 0 にする
                For J = 0 To P1.Columns.Count - 1 Step 1
                    D_COL_HED(J + 1) = New ColumnHeader()
                    D_COL_HED(J + 1).Text = P1.Columns(J).ColumnName
                    '
                    Select Case P1.Columns(J).DataType.Name
                        Case "Byte", "Int16", "Int32", "Int64", "Single", "Decimal", "Double", "Byte[]"
                            D_COL_HED(J + 1).TextAlign = HorizontalAlignment.Right
                        Case "Boolean", "DateTime", "TimeSpan"
                            D_COL_HED(J + 1).TextAlign = HorizontalAlignment.Center
                        Case Else
                            D_COL_HED(J + 1).TextAlign = HorizontalAlignment.Left
                    End Select
                Next J
                '
                ReDim D_DAT(P1.Columns.Count)
                ReDim D_ITM(P1.Rows.Count - 1)
                For I = 0 To P1.Rows.Count - 1 Step 1
                    D_DAT(0) = ""
                    For J = 0 To P1.Columns.Count - 1 Step 1
                        If Not IsNothing(OPC) AndAlso OPC.ContainsKey(P1.Columns(J).ColumnName) Then
                            'カスタムフォーマット有
                            If Not FNC_CNV_NUL(P1.Rows(I).Item(J), "").Equals("") Then
                                D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OPC(P1.Columns(J).ColumnName).ToString())
                            Else
                                D_DAT(J + 1) = ""
                            End If
                            '
                        Else
                            Select Case P1.Columns(J).DataType.Name
                                Case "Boolean"
                                    D_DAT(J + 1) = IIf(FNC_CNV_NUL(P1.Rows(I).Item(J), False), "True", "False")
                                Case "Byte", "Int16", "Int32", "Int64", "Single"
                                    If Not FNC_CNV_NUL(P1.Rows(I).Item(J), "").Equals("") Then
                                        D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OP1)
                                    Else
                                        D_DAT(J + 1) = ""
                                    End If
                                Case "Single", "Decimal", "Double"
                                    If Not FNC_CNV_NUL(P1.Rows(I).Item(J), "").Equals("") Then
                                        D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OP2)
                                    Else
                                        D_DAT(J + 1) = ""
                                    End If
                                Case "DateTime"
                                    If Not FNC_CNV_NUL(P1.Rows(I).Item(J), "").Equals("") Then
                                        If Not CType(P1.Rows(I).Item(J), DateTime).Hour.Equals(0) OrElse _
                                           Not CType(P1.Rows(I).Item(J), DateTime).Minute.Equals(0) OrElse _
                                           Not CType(P1.Rows(I).Item(J), DateTime).Second.Equals(0) OrElse _
                                           Not CType(P1.Rows(I).Item(J), DateTime).Millisecond.Equals(0) Then
                                            'Datetime
                                            D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OP3)
                                        Else
                                            'Date (?)
                                            D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OP4)
                                        End If
                                    Else
                                        D_DAT(J + 1) = ""
                                    End If
                                Case "TimeSpan"
                                    If Not FNC_CNV_NUL(P1.Rows(I).Item(J), "").Equals("") Then
                                        D_DAT(J + 1) = Format(P1.Rows(I).Item(J), OP5)
                                    Else
                                        D_DAT(J + 1) = ""
                                    End If
                                Case "Byte[]"
                                    D_DAT(J + 1) = "(Binary Data)"
                                Case Else
                                    D_DAT(J + 1) = FNC_CNV_NUL(P1.Rows(I).Item(J), "")
                            End Select
                        End If
                    Next J
                    '
                    D_ITM(I) = New ListViewItem(D_DAT)
                Next I
                '
                P2.Columns.AddRange(D_COL_HED)
                P2.Items.AddRange(D_ITM)
                '
                'Background color
                For I = 0 To P2.Items.Count - 1 Step 1
                    P2.Items(I).BackColor = D_CLR(I Mod 2)
                Next I
                '
                '空列の幅を 0 にする
                P2.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)
                For I = 0 To P2.Columns.Count - 1 Step 1
                    D_ROW_WDT += P2.Columns(I).Width
                Next I
                '
                D_LST_HIT = P2.Height
                D_LST_WDT = P2.Width
                D_COL = P2.Columns(0).Width
                D_ROW_HIT = C_ROW_HIT * (P1.Rows.Count) + C_HEAD_HIT
                '
                P2.Columns(0).Width = 0
                If D_ROW_WDT - D_LST_WDT < D_COL Then
                    P2.Columns(P2.Columns.Count - 1).Width += D_LST_WDT - D_ROW_WDT + D_COL
                    If D_ROW_HIT > D_LST_HIT Then
                        'スクロールバーが出る
                        P2.Columns(P2.Columns.Count - 1).Width -= C_SCL_WDT
                    End If
                End If
                '
                P2.Items(0).Selected = True
                P2.Items(0).Focused = True
                P2.Focus()
                '
            Else
                'データ無し
                GoTo EXIT_SUB
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
            '
        Finally
            Cursor.Current = Cursors.Default
            P2.EndUpdate()
            P2.Visible = True
            Erase D_COL_HED, D_ITM, D_DAT
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    '    ''' <summary>
    '    ''' ListView Column Click Event
    '    ''' </summary>
    '    ''' <param name="sender">sender</param>
    '    ''' <param name="e">event</param>
    '    ''' <remarks></remarks>
    '    Private Shared Sub FNC_SET_LST(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs)
    '        Dim D_TAG_OBJ As Object() = Nothing
    '        Dim D_TBL_ORG As DataTable = Nothing
    '        Dim D_SOT_KEY As String = ""
    '        Dim D_SOT_DIR As String = ""
    '        Dim D_DAT_CLN As DataTable = Nothing
    '        Dim D_DAT_VIW As DataView = Nothing
    '        Dim D_DAT As DataRowView = Nothing
    '        '
    '        Try
    '            'Tag 取得
    '            D_TAG_OBJ = CType(sender, ListView).Tag
    '            If D_TAG_OBJ.GetUpperBound(0).Equals(8) Then
    '                'Tag の内容が意図しないもの
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            D_TBL_ORG = D_TAG_OBJ(0)
    '            If IsNothing(D_TBL_ORG) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            D_SOT_KEY = CType(sender, ListView).Columns(e.Column).Text
    '            If Not e.Column.Equals(D_COL_IDX) Then
    '                '昇順
    '                D_SOT_DIR = "ASC"
    '                D_COL_IDX = e.Column
    '            Else
    '                '降順
    '                D_SOT_DIR = "DESC"
    '                D_COL_IDX = -1
    '            End If
    '            '
    '            'コピー
    '            D_DAT_CLN = D_TBL_ORG.Clone()
    '            '
    '            'ソートされたデータビューの作成
    '            D_DAT_VIW = New DataView(D_TBL_ORG)
    '            'SQLのORDER BY同様
    '            D_DAT_VIW.Sort = D_SOT_KEY & " " & D_SOT_DIR
    '            '
    '            'ソートされたレコードのコピー　データーROWをデーターテーブルにコピー
    '            For Each D_DAT In D_DAT_VIW
    '                D_DAT_CLN.ImportRow(D_DAT.Row)
    '            Next D_DAT
    '            '
    '            Call FNC_CNF_LST(D_DAT_CLN, CType(sender, ListView), D_TAG_OBJ(1), D_TAG_OBJ(2), D_TAG_OBJ(3), D_TAG_OBJ(4), D_TAG_OBJ(5), D_TAG_OBJ(6))
    '            '
    '            'ListView から行選択する際に UTL_RDB.D_RS から実際のデータを取得しているため
    '            UTL_RDB.D_RS = D_DAT_CLN
    '            '
    '        Catch ex As Exception
    '            Call FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

    ''' <summary>
    ''' パラメータ情報のセーブ
    ''' </summary>
    ''' <param name="P1">ﾌｫｰﾑ</param>
    ''' <param name="P2">ﾀｲﾌﾟ(1.検索、2.出力、3.入力)</param>
    ''' <param name="P3">ﾌｧｲﾙ名</param>
    ''' <param name="P4">バージョン名</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_PRM_SAV(ByVal P1 As Object, ByVal P2 As Integer, ByVal P3 As String, ByVal P4 As String)
        Dim D_DIR As String = ""
        Dim D_STM_WIT As StreamWriter = Nothing
        Dim D_CTL As Object = Nothing
        Try
            Select Case P2
                Case 1 : D_DIR = CNS_COM.C_DIR_FND
                Case 2 : D_DIR = CNS_COM.C_DIR_RPT
                Case 3 : D_DIR = CNS_COM.C_DIR_INP
                Case Else : GoTo EXIT_SUB
            End Select
            '
            If Not Directory.Exists(Application.StartupPath & "\" & D_DIR & "\" & C_SOKO_CD & "_" & C_USR_CD) Then
                Directory.CreateDirectory(Application.StartupPath & "\" & D_DIR & "\" & C_SOKO_CD & "_" & C_USR_CD)
            End If
            D_STM_WIT = New StreamWriter(Application.StartupPath & "\" & D_DIR & "\" & C_SOKO_CD & "_" & C_USR_CD & "\" & P3 & CNS_COM.C_FIL_PRM_EXN, False, System.Text.Encoding.Default)
            '1行目はバージョン情報
            'D_SRM_WRT.WriteLine(CNS_COM.D_VER)
            D_STM_WIT.WriteLine(P4)
            For Each D_CTL In P1.Controls
                Select Case TypeName(D_CTL)
                    Case "GcTextBox", "GcMask"
                        If Not D_CTL.Name.Equals("TXT_LOG") Then
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Text)
                        End If
                    Case "GcNumber"
                        If (D_CTL.MaxValue < D_CTL.Value) OrElse (D_CTL.MinValue > D_CTL.Value) Then
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.MinValue.ToString)
                        Else
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Text)
                        End If
                    Case "GcDate", "GcDateTime"
                        If Not D_CTL.Value Is Nothing Then
                            If CDate(D_CTL.Value.ToString()) < CDate(D_CTL.mindate.ToString()) Then D_CTL.value = D_CTL.mindate
                        Else
                            D_CTL.text = ""
                        End If
                        '
                        D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Text)
                    Case "GcLabel"
                        If Mid(D_CTL.Name, 1, 4).Equals("DSP_") Then
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Text)
                        End If
                    Case "GcComboBox", "LibraryComboBox", "CustomComboBox"
                        If D_CTL.DropDownStyle = ComboBoxStyle.DropDownList Then
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & CStr(D_CTL.SelectedIndex))
                        ElseIf D_CTL.DropDownStyle = ComboBoxStyle.DropDown Then
                            D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Text)
                        End If
                    Case "GcCheckBox"
                        D_STM_WIT.WriteLine(D_CTL.Name & "," & D_CTL.Checked)
                    Case "GcContainer"
                        For Each D_OBJ In P1.Controls
                            Select Case TypeName(D_OBJ)
                                Case "GcRadioButton"
                                    D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Checked)
                                Case Else
                            End Select
                        Next
                    Case "GcTabControl"
                        FNC_SAV_PRM_TAB(D_CTL, D_STM_WIT)
                    Case Else
                End Select
            Next
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not (D_STM_WIT Is Nothing) Then
                D_STM_WIT.Flush()
                D_STM_WIT.Close()
                '
                D_STM_WIT = Nothing
            End If
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' パラメータ情報のセーブ(TAB)
    ''' </summary>
    ''' <param name="P1">TabControl</param>
    ''' <param name="P2">StreamWriter</param>
    ''' <remarks></remarks>
    Private Shared Sub FNC_SAV_PRM_TAB(ByRef P1 As Object, ByRef P2 As StreamWriter)
        Dim D_STM_WIT As StreamWriter
        Try
            D_STM_WIT = P2
            For D_PAGE As Integer = 0 To P1.TabCount - 1
                For Each D_OBJ In P1.TabPages(D_PAGE).Controls
                    Select Case TypeName(D_OBJ)
                        Case "GcTextBox", "GcMask"
                            If Not D_OBJ.Name.Equals("TXT_LOG") Then
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Text)
                            End If
                        Case "GcNumber"
                            If (D_OBJ.MaxValue < D_OBJ.Value) OrElse (D_OBJ.MinValue > D_OBJ.Value) Then
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.MinValue.ToString)
                            Else
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Text)
                            End If
                        Case "GcDate", "GcDateTime"
                            If Not D_OBJ.VALUE Is Nothing Then
                                If CDate(D_OBJ.Value.ToString()) < CDate(D_OBJ.MINDATE.ToString()) Then D_OBJ.value = D_OBJ.mindate
                            Else
                                D_OBJ.Text = ""
                            End If
                            D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Text)
                        Case "GcLabel"
                            If Mid(D_OBJ.Name, 1, 4).Equals("DSP_") Then
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Text)
                            End If
                        Case "GcComboBox", "LibraryComboBox", "CustomComboBox"
                            If D_OBJ.DropDownStyle = ComboBoxStyle.DropDownList Then
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & CStr(D_OBJ.SelectedIndex))
                            ElseIf D_OBJ.DropDownStyle = ComboBoxStyle.DropDown Then
                                D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Text)
                            End If
                        Case "GcCheckBox"
                            D_STM_WIT.WriteLine(D_OBJ.Name & "," & D_OBJ.Checked)
                        Case "GcContainer"
                            For Each D_OBJ2 In D_OBJ.Controls
                                Select Case TypeName(D_OBJ2)
                                    Case "GcRadioButton"
                                        D_STM_WIT.WriteLine(D_OBJ2.Name & "," & D_OBJ2.Checked)
                                    Case Else
                                End Select
                            Next
                        Case Else
                    End Select
                Next
            Next
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' パラメータ情報のロード
    ''' </summary>
    ''' <param name="P1">ﾌｫｰﾑ</param>
    ''' <param name="P2">ﾀｲﾌﾟ(1.検索、2.出力、3.入力)</param>
    ''' <param name="P3">ﾌｧｲﾙ名</param>
    ''' <param name="P4">バージョン情報</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_PRM_LOD(ByRef P1 As Object, ByVal P2 As Integer, ByVal P3 As String, ByVal P4 As String)
        Dim I As Integer = 0
        Dim D_DAT As String = ""
        Dim D_NAM As String = ""
        Dim D_VAL As String = ""
        Dim D_POS As Integer = 0
        Dim D_DIR As String = ""
        Dim D_LIN As String = ""
        Dim D_CTL As Object = Nothing
        Dim D_STM_RDR As StreamReader = Nothing
        Try
            Select Case P2
                Case 1 : D_DIR = CNS_COM.C_DIR_FND
                Case 2 : D_DIR = CNS_COM.C_DIR_RPT
                Case 3 : D_DIR = CNS_COM.C_DIR_INP
                Case Else : GoTo EXIT_SUB
            End Select
            '
            If Not File.Exists(Application.StartupPath & "\" & D_DIR & "\" & C_SOKO_CD & "_" & C_USR_CD & "\" & P3 & ".ini") Then
                GoTo EXIT_SUB
            End If
            '
            D_STM_RDR = New StreamReader(Application.StartupPath & "\" & D_DIR & "\" & C_SOKO_CD & "_" & C_USR_CD & "\" & P3 & CNS_COM.C_FIL_PRM_EXN, System.Text.Encoding.Default)
            '1行目はバージョン情報
            If D_STM_RDR.Peek() < 0 Then
                GoTo EXIT_SUB
            End If
            D_LIN = D_STM_RDR.ReadLine()
            If P4 <> D_LIN Then
                GoTo EXIT_SUB
            End If
            For Each D_CTL In P1.Controls
                Select Case TypeName(D_CTL)
                    Case "GcTextBox", "GcMask", "GcNumber", "GcDate", "GcDateTime"
                        If Not D_CTL.Name.Equals("TXT_LOG") Then
                            If D_STM_RDR.Peek <> -1 Then
                                D_DAT = D_STM_RDR.ReadLine()
                                D_POS = D_DAT.IndexOf(",")
                                D_NAM = Mid(D_DAT, 1, D_POS)
                                D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                '
                                'If TypeName(D_CTL).Equals("GcDate") OrElse TypeName(D_CTL).Equals("GcDateTime") Then
                                '    If IsDate(D_VAL) Then
                                '        If D_CTL.Format.Pattern.Equals("yy/MM") Then
                                '            D_VAL = D_VAL + "/01"
                                '        End If
                                '        D_VAL = Format(CDate(D_VAL), D_CTL.Format.Pattern)
                                '    End If
                                'End If
                                '
                                If D_CTL.Name.Equals(D_NAM) Then
                                    D_CTL.Text = D_VAL
                                End If
                            End If
                        End If
                    Case "GcLabel"
                        If Mid(D_CTL.Name, 1, 4).Equals("DSP_") Then
                            If D_STM_RDR.Peek <> -1 Then
                                D_DAT = D_STM_RDR.ReadLine()
                                D_POS = D_DAT.IndexOf(",")
                                D_NAM = Mid(D_DAT, 1, D_POS)
                                D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                '
                                If D_CTL.Name.Equals(D_NAM) Then
                                    D_CTL.Text = D_VAL
                                End If
                            End If
                        End If
                    Case "GcComboBox", "LibraryComboBox", "CustomComboBox"
                        If D_STM_RDR.Peek <> -1 Then
                            D_DAT = D_STM_RDR.ReadLine()
                            D_POS = D_DAT.IndexOf(",")
                            D_NAM = Mid(D_DAT, 1, D_POS)
                            D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                            ''
                            'If P1.NAME.Equals(D_NAM) Then
                            '    If P1.DropDownStyle = ComboBoxStyle.DropDownList Then
                            '        P1.SelectedIndex = D_VAL
                            '    ElseIf P1.DropDownStyle = ComboBoxStyle.DropDown Then
                            '        'P1.TEXT = D_VAL
                            '        'P1.Value = D_VAL
                            '        Call Utl_COM.FNC_SET_COMB(P1, D_VAL)
                            '    End If
                            'End If
                            If D_CTL.Name.Equals(D_NAM) Then
                                D_CTL.Text = D_VAL
                            End If
                        End If
                    Case "GcCheckBox"
                        If D_STM_RDR.Peek <> -1 Then
                            D_DAT = D_STM_RDR.ReadLine()
                            D_POS = D_DAT.IndexOf(",")
                            D_NAM = Mid(D_DAT, 1, D_POS)
                            D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                            '
                            If D_CTL.Name.Equals(D_NAM) Then
                                D_CTL.Checked = D_VAL
                            End If
                        End If
                    Case "GcContainer"
                        For Each D_OBJ In P1.Controls
                            Select Case TypeName(D_OBJ)
                                Case "GcRadioButton"
                                    If D_STM_RDR.Peek <> -1 Then
                                        D_DAT = D_STM_RDR.ReadLine()
                                        D_POS = D_DAT.IndexOf(",")
                                        D_NAM = Mid(D_DAT, 1, D_POS)
                                        D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                        '
                                        If D_OBJ.NAME.Equals(D_NAM) Then
                                            D_OBJ.Checked = D_VAL
                                        End If
                                    End If
                                Case Else
                            End Select
                        Next
                    Case "GcTabControl"
                        FNC_LOD_PRM_TAB(D_CTL, D_STM_RDR)
                    Case Else
                End Select
            Next
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        Finally
            If Not (D_STM_RDR Is Nothing) Then
                D_STM_RDR.Close()
                '
                D_STM_RDR = Nothing
            End If
        End Try
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' パラメータ情報のロード(TAB)
    ''' </summary>
    ''' <param name="P1">TabControl</param>
    ''' <param name="P2">StreamReader</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_LOD_PRM_TAB(ByRef P1 As Object, ByRef P2 As StreamReader)
        Dim I As Integer = 0
        Dim D_DAT As String = ""
        Dim D_NAM As String = ""
        Dim D_VAL As String = ""
        Dim D_POS As Integer = 0
        Dim D_STM_RDR As StreamReader
        Try
            D_STM_RDR = P2
            For D_PAGE As Integer = 0 To P1.TabCount - 1
                For Each D_OBJ In P1.TabPages(D_PAGE).Controls
                    Select Case TypeName(D_OBJ)
                        Case "GcTextBox", "GcNumber", "GcDate", "GcDateTime"
                            If Not D_OBJ.Name.Equals("TXT_LOG") Then
                                If D_STM_RDR.Peek <> -1 Then
                                    D_DAT = D_STM_RDR.ReadLine()
                                    D_POS = D_DAT.IndexOf(",")
                                    D_NAM = Mid(D_DAT, 1, D_POS)
                                    D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                    '
                                    If TypeName(D_OBJ).Equals("GcDate") OrElse TypeName(P1).Equals("GcDateTime") Then
                                        If IsDate(D_VAL) Then
                                            If D_OBJ.FORMAT.PATTERN.Equals("yy/MM") Then
                                                D_VAL = D_VAL + "/01"
                                            End If
                                            D_VAL = Format(CDate(D_VAL), D_OBJ.Format.Pattern)
                                        End If
                                    End If
                                    '
                                    If D_OBJ.NAME.Equals(D_NAM) Then
                                        D_OBJ.TEXT = D_VAL
                                    End If
                                End If
                            End If
                        Case "GcLabel"
                            If Mid(D_OBJ.NAME, 1, 4).Equals("DSP_") Then
                                If D_STM_RDR.Peek <> -1 Then
                                    D_DAT = D_STM_RDR.ReadLine()
                                    D_POS = D_DAT.IndexOf(",")
                                    D_NAM = Mid(D_DAT, 1, D_POS)
                                    D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                    '
                                    If D_OBJ.NAME.Equals(D_NAM) Then
                                        D_OBJ.Text = D_VAL
                                    End If
                                End If
                            End If
                        Case "GcComboBox", "LibraryComboBox", "CustomComboBox"
                            If D_STM_RDR.Peek <> -1 Then
                                D_DAT = D_STM_RDR.ReadLine()
                                D_POS = D_DAT.IndexOf(",")
                                D_NAM = Mid(D_DAT, 1, D_POS)
                                D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                '
                                If D_OBJ.NAME.Equals(D_NAM) Then
                                    If D_OBJ.DropDownStyle = ComboBoxStyle.DropDownList Then
                                        D_OBJ.SelectedIndex = D_VAL
                                    ElseIf D_OBJ.DropDownStyle = ComboBoxStyle.DropDown Then
                                        D_OBJ.Text = D_VAL
                                        'D_OBJ.Value = D_VAL
                                    End If
                                End If
                            End If
                        Case "GcCheckBox"
                            If D_STM_RDR.Peek <> -1 Then
                                D_DAT = D_STM_RDR.ReadLine()
                                D_POS = D_DAT.IndexOf(",")
                                D_NAM = Mid(D_DAT, 1, D_POS)
                                D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                '
                                If D_OBJ.NAME.Equals(D_NAM) Then
                                    D_OBJ.Checked = D_VAL
                                End If
                            End If
                        Case "GcContainer"
                            For Each D_OBJ2 In D_OBJ.Controls
                                Select Case TypeName(D_OBJ2)
                                    Case "GcRadioButton"
                                        If D_STM_RDR.Peek <> -1 Then
                                            D_DAT = D_STM_RDR.ReadLine()
                                            D_POS = D_DAT.IndexOf(",")
                                            D_NAM = Mid(D_DAT, 1, D_POS)
                                            D_VAL = Mid(D_DAT, D_POS + 2, D_DAT.Length - 1)
                                            '
                                            If D_OBJ2.NAME.Equals(D_NAM) Then
                                                D_OBJ2.Checked = D_VAL
                                            End If
                                        End If
                                    Case Else
                                End Select
                            Next
                        Case Else
                    End Select
                Next
            Next
            '
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
EXIT_FUNCTION:
        Exit Sub
    End Sub

    ''' <summary>
    ''' get ListView item
    ''' </summary>
    ''' <param name="ListView">ListView</param>
    ''' <param name="Code">column name for code</param>
    ''' <param name="Value">column name for value</param>
    ''' <returns>array(0): code / array(1): value</returns>
    ''' <remarks></remarks>
    Public Shared Function GetListViewItem(ByRef ListView As ListView, ByVal Code As String, ByVal Value As String) As String()
        Dim D_Return As String() = Nothing
        Dim D_CodeIndex As Integer = -1
        Dim D_ValueIndex As Integer = -1
        Dim I As Integer = 0
        '
        Try
            If Not IsNothing(ListView.FocusedItem) Then
                Dim a As Integer = 0
            End If
            '
            For I = 0 To ListView.Columns.Count - 1 Step 1
                If ListView.Columns(I).Text.Equals(Code) Then
                    D_CodeIndex = I
                ElseIf ListView.Columns(I).Text.Equals(Value) Then
                    D_ValueIndex = I
                End If
                '
                If Not D_CodeIndex.Equals(-1) AndAlso Not D_ValueIndex.Equals(-1) Then
                    Exit For
                End If
            Next I
            '
            If D_CodeIndex.Equals(-1) OrElse D_ValueIndex.Equals(-1) Then
                GoTo EXIT_FUNCTION
            End If
            '
            ReDim D_Return(1)
            '
            D_Return(0) = ListView.Items(ListView.FocusedItem.Index).SubItems(D_CodeIndex).Text
            D_Return(1) = ListView.Items(ListView.FocusedItem.Index).SubItems(D_ValueIndex).Text
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        GetListViewItem = D_Return
        Exit Function
    End Function
    ''' <summary>
    ''' プリンター名の保存
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SAV_PRT(owner As System.Windows.Forms.Form)
        '
        Dim L_DIALOG As PrintDialog = New PrintDialog
        Dim L_PRT_NM As String = FNC_LOD_PRT(owner)
        Try
            If L_PRT_NM <> "" Then
                L_DIALOG.PrinterSettings.PrinterName = L_PRT_NM
            End If
            If L_DIALOG.ShowDialog(owner) = System.Windows.Forms.DialogResult.OK Then
                If Not Directory.Exists(Application.StartupPath & "\" & "PRT") Then
                    Directory.CreateDirectory(Application.StartupPath & "\" & "PRT")
                End If
                Dim SW As StreamWriter = New StreamWriter(Application.StartupPath & "\PRT\PRTSET_" & owner.Name & CNS_COM.C_FIL_PRM_EXN, _
                                                           False, System.Text.Encoding.Default)
                Try
                    SW.WriteLine(L_DIALOG.PrinterSettings.PrinterName)
                Catch ex As Exception
                    Throw ex
                Finally
                    SW.Close()
                    SW.Dispose()
                End Try

            End If
        Catch ex As Exception
            Throw ex
        Finally
            L_DIALOG.Dispose()

        End Try
    End Sub
    ''' <summary>
    ''' プリンター名の取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_LOD_PRT(owner As System.Windows.Forms.Form) As String
        '
        Dim L_PRT_NAM As String = ""
        Try
            If Not System.IO.File.Exists(Application.StartupPath & "\PRT\PRTSET_" & owner.Name & CNS_COM.C_FIL_PRM_EXN) Then
                Exit Try
            End If
            Dim SR As StreamReader = New StreamReader(Application.StartupPath & "\PRT\PRTSET_" & owner.Name & CNS_COM.C_FIL_PRM_EXN)
            Try
                L_PRT_NAM = SR.ReadLine()

            Catch ex As Exception
                Throw ex
            Finally
                SR.Close()
                SR.Dispose()
            End Try

        Catch ex As Exception
            Throw ex

        End Try
        FNC_LOD_PRT = L_PRT_NAM
    End Function
    '    ''' <summary>
    '    ''' ListView Column Click Event
    '    ''' </summary>
    '    ''' <param name="sender">sender</param>
    '    ''' <param name="e">event</param>
    '    ''' <remarks></remarks>
    '    Private Shared Sub FNC_SET_LST(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs)
    '        Dim D_TAG_OBJ As Object() = Nothing
    '        Dim D_TBL_ORG As DataTable = Nothing
    '        Dim D_SOT_KEY As String = ""
    '        Dim D_SOT_DIR As String = ""
    '        Dim D_DAT_CLN As DataTable = Nothing
    '        Dim D_DAT_VIW As DataView = Nothing
    '        Dim D_DAT As DataRowView = Nothing
    '        '
    '        Try
    '            'Tag 取得
    '            D_TAG_OBJ = CType(sender, ListView).Tag
    '            If D_TAG_OBJ.GetUpperBound(0).Equals(8) Then
    '                'Tag の内容が意図しないもの
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            D_TBL_ORG = D_TAG_OBJ(0)
    '            If IsNothing(D_TBL_ORG) Then
    '                GoTo EXIT_SUB
    '            End If
    '            '
    '            D_SOT_KEY = CType(sender, ListView).Columns(e.Column).Text
    '            If Not e.Column.Equals(D_COL_IDX) Then
    '                '昇順
    '                D_SOT_DIR = "ASC"
    '                D_COL_IDX = e.Column
    '            Else
    '                '降順
    '                D_SOT_DIR = "DESC"
    '                D_COL_IDX = -1
    '            End If
    '            '
    '            'コピー
    '            D_DAT_CLN = D_TBL_ORG.Clone()
    '            '
    '            'ソートされたデータビューの作成
    '            D_DAT_VIW = New DataView(D_TBL_ORG)
    '            'SQLのORDER BY同様
    '            D_DAT_VIW.Sort = D_SOT_KEY & " " & D_SOT_DIR
    '            '
    '            'ソートされたレコードのコピー　データーROWをデーターテーブルにコピー
    '            For Each D_DAT In D_DAT_VIW
    '                D_DAT_CLN.ImportRow(D_DAT.Row)
    '            Next D_DAT
    '            '
    '            Call FNC_CNF_LST(D_DAT_CLN, CType(sender, ListView), D_TAG_OBJ(1), D_TAG_OBJ(2), D_TAG_OBJ(3), D_TAG_OBJ(4), D_TAG_OBJ(5), D_TAG_OBJ(6), D_TAG_OBJ(7))
    '            '
    '            'ListView から行選択する際に UTL_RDB.D_RS から実際のデータを取得しているため
    '            UTL_RDB.D_RS = D_DAT_CLN
    '            '
    '        Catch ex As Exception
    '            Call FNC_ERR_RTN(ex)
    '        End Try
    '        '
    'EXIT_SUB:
    '        Exit Sub
    '    End Sub

#Region "Add Common Event"

    ''' <summary>
    ''' add common event
    ''' </summary>
    ''' <param name="Target">target object</param>
    ''' <remarks></remarks>
    Public Shared Sub AddCommonEvent(ByRef Target As Object)

        AddCommonEvent(Target, True)
        '
    End Sub


    ''' <summary>
    ''' add common event
    ''' </summary>
    ''' <param name="Target">target object</param>
    ''' <remarks></remarks>
    Public Shared Sub AddCommonEvent(ByRef Target As Object, titleflg As Boolean)
        Dim D_Control As Object = Nothing
        If titleflg Then
            If TypeOf Target Is System.Windows.Forms.Form Then
                Target.text = Target.text & " [" & Utl_RDB.D_CON.DataSource & ":" & Utl_RDB.D_CON.Database & "]"
            End If

        End If

        '
        Try
            For Each D_Control In Target.Controls
                Select Case TypeName(D_Control)
                    Case "Button"
                        AddHandler CType(D_Control, Button).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, Button).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, Button).KeyDown, AddressOf _ControlKeyDown
                    Case "GcButton"
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).KeyDown, AddressOf _ControlKeyDown
                    Case "CheckBox"
                        AddHandler CType(D_Control, CheckBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, CheckBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, CheckBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcCheckBox"
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).KeyDown, AddressOf _ControlKeyDown
                    Case "ComboBox"
                        AddHandler CType(D_Control, ComboBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, ComboBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, ComboBox).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, ComboBox).Leave, AddressOf _ComboBoxLeave
                    Case "GcComboBox"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).Leave, AddressOf _GcComboBoxLeave
                    Case "DateTimePicker"
                        AddHandler CType(D_Control, DateTimePicker).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, DateTimePicker).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, DateTimePicker).KeyDown, AddressOf _ControlKeyDown
                    Case "GcDate"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).Leave, AddressOf _GcDateTimeLeave
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "GcDateTime"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).Leave, AddressOf _GcDateTimeLeave
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "GcTime"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).Leave, AddressOf _GcDateTimeLeave
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "LinkLabel"
                        AddHandler CType(D_Control, LinkLabel).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, LinkLabel).LostFocus, AddressOf _ControlLostFocus
                        ' there is no KeyDown event for LinkLabel
                    Case "MaskedTextBox"
                        AddHandler CType(D_Control, MaskedTextBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, MaskedTextBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, MaskedTextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcMask"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).KeyDown, AddressOf _ControlKeyDown
                    Case "NumericUpDown"
                        AddHandler CType(D_Control, NumericUpDown).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, NumericUpDown).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, NumericUpDown).KeyDown, AddressOf _ControlKeyDown
                    Case "GcNumber"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).KeyDown, AddressOf _ControlKeyDown
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).TextChanging, AddressOf _GcNumberTextChanging
                    Case "LibraryComboBox"
                        AddHandler CType(D_Control, LibraryComboBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, LibraryComboBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, LibraryComboBox).KeyDown, AddressOf _ControlKeyDown
                    Case "CustomComboBox"
                        AddHandler CType(D_Control, CustomComboBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, CustomComboBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, CustomComboBox).KeyDown, AddressOf _ControlKeyDown
                    Case "RadioButton"
                        AddHandler CType(D_Control, RadioButton).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, RadioButton).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, RadioButton).KeyDown, AddressOf _ControlKeyDown
                    Case "GcRadioButton"
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).KeyDown, AddressOf _ControlKeyDown
                    Case "TextBox"
                        AddHandler CType(D_Control, TextBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, TextBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, TextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcTextBox"
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).GotFocus, AddressOf _ControlGotFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).LostFocus, AddressOf _ControlLostFocus
                        AddHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcMultiRow"
                        AddHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).CellLeave, AddressOf _GcMultiRowCellLeave
                        AddHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).EditingControlShowing, AddressOf _GcMultiRowEditingControlShowing
                        AddHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).PreviewKeyDown, AddressOf _GcMultiRowPreviewKeyDown
                    Case "FlowLayoutPanel", "GcFlowLayoutContainer", "GroupBox", "Panel", "GcContainer", "TabPage", "GcTabPage"
                        Call AddCommonEvent(D_Control)
                    Case "TabControl"
                        AddHandler CType(D_Control, TabControl).KeyDown, AddressOf _TabControlKeyDown
                        Call _TabControlAddCommonEvent(D_Control)
                    Case "GcTabControl"
                        AddHandler CType(D_Control, GrapeCity.Win.Containers.GcTabControl).KeyDown, AddressOf _GcTabControlKeyDown
                        Call _TabControlAddCommonEvent(D_Control)
                    Case "CalendarYearMonth", "CalenderDate", "NumberReference", "TextReference", "ThumbnailBox", "TimePicker"
                        ' custom control
                        Call AddCommonEvent(D_Control)
                End Select
            Next D_Control
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' Remove common event
    ''' </summary>
    ''' <param name="Target">target object</param>
    ''' <remarks></remarks>
    Public Shared Sub RemoveCommonEvent(ByRef Target As Object)
        Dim D_Control As Object = Nothing

        '
        Try
            For Each D_Control In Target.Controls
                Select Case TypeName(D_Control)
                    Case "Button"
                        RemoveHandler CType(D_Control, Button).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, Button).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, Button).KeyDown, AddressOf _ControlKeyDown
                    Case "GcButton"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcButton).KeyDown, AddressOf _ControlKeyDown
                    Case "CheckBox"
                        RemoveHandler CType(D_Control, CheckBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, CheckBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, CheckBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcCheckBox"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcCheckBox).KeyDown, AddressOf _ControlKeyDown
                    Case "ComboBox"
                        RemoveHandler CType(D_Control, ComboBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, ComboBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, ComboBox).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, ComboBox).Leave, AddressOf _ComboBoxLeave
                    Case "GcComboBox"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcComboBox).Leave, AddressOf _GcComboBoxLeave
                    Case "DateTimePicker"
                        RemoveHandler CType(D_Control, DateTimePicker).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, DateTimePicker).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, DateTimePicker).KeyDown, AddressOf _ControlKeyDown
                    Case "GcDate"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).Leave, AddressOf _GcDateTimeLeave
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDate).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "GcDateTime"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).Leave, AddressOf _GcDateTimeLeave
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcDateTime).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "GcTime"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).Leave, AddressOf _GcDateTimeLeave
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTime).DoubleClick, AddressOf _GcDateTimeDoubleClick
                    Case "LinkLabel"
                        RemoveHandler CType(D_Control, LinkLabel).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, LinkLabel).LostFocus, AddressOf _ControlLostFocus
                        ' there is no KeyDown event for LinkLabel
                    Case "MaskedTextBox"
                        RemoveHandler CType(D_Control, MaskedTextBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, MaskedTextBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, MaskedTextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcMask"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcMask).KeyDown, AddressOf _ControlKeyDown
                    Case "NumericUpDown"
                        RemoveHandler CType(D_Control, NumericUpDown).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, NumericUpDown).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, NumericUpDown).KeyDown, AddressOf _ControlKeyDown
                    Case "GcNumber"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).KeyDown, AddressOf _ControlKeyDown
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcNumber).TextChanging, AddressOf _GcNumberTextChanging
                    Case "LibraryComboBox"
                        RemoveHandler CType(D_Control, LibraryComboBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, LibraryComboBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, LibraryComboBox).KeyDown, AddressOf _ControlKeyDown
                    Case "CustomComboBox"
                        RemoveHandler CType(D_Control, CustomComboBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, CustomComboBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, CustomComboBox).KeyDown, AddressOf _ControlKeyDown
                    Case "RadioButton"
                        RemoveHandler CType(D_Control, RadioButton).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, RadioButton).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, RadioButton).KeyDown, AddressOf _ControlKeyDown
                    Case "GcRadioButton"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Buttons.GcRadioButton).KeyDown, AddressOf _ControlKeyDown
                    Case "TextBox"
                        RemoveHandler CType(D_Control, TextBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, TextBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, TextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcTextBox"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).GotFocus, AddressOf _ControlGotFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).LostFocus, AddressOf _ControlLostFocus
                        RemoveHandler CType(D_Control, GrapeCity.Win.Editors.GcTextBox).KeyDown, AddressOf _ControlKeyDown
                    Case "GcMultiRow"
                        RemoveHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).CellLeave, AddressOf _GcMultiRowCellLeave
                        RemoveHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).EditingControlShowing, AddressOf _GcMultiRowEditingControlShowing
                        RemoveHandler CType(D_Control, GrapeCity.Win.MultiRow.GcMultiRow).PreviewKeyDown, AddressOf _GcMultiRowPreviewKeyDown
                    Case "FlowLayoutPanel", "GcFlowLayoutContainer", "GroupBox", "Panel", "GcContainer", "TabPage", "GcTabPage"
                        Call RemoveCommonEvent(D_Control)
                    Case "TabControl"
                        RemoveHandler CType(D_Control, TabControl).KeyDown, AddressOf _TabControlKeyDown
                        Call _TabControlRemoveCommonEvent(D_Control)
                    Case "GcTabControl"
                        RemoveHandler CType(D_Control, GrapeCity.Win.Containers.GcTabControl).KeyDown, AddressOf _GcTabControlKeyDown
                        Call _TabControlRemoveCommonEvent(D_Control)
                    Case "CalendarYearMonth", "CalenderDate", "NumberReference", "TextReference", "ThumbnailBox", "TimePicker"
                        ' custom control
                        Call RemoveCommonEvent(D_Control)
                End Select
            Next D_Control
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' tab control add common event
    ''' </summary>
    ''' <param name="Target">TabControl</param>
    ''' <remarks></remarks>
    Private Shared Sub _TabControlAddCommonEvent(ByRef Target As Object)
        Dim D_Object As Object = Nothing
        '
        For Each D_Object In Target.TabPages
            Call AddCommonEvent(D_Object)
        Next D_Object
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' tab control add common event
    ''' </summary>
    ''' <param name="Target">TabControl</param>
    ''' <remarks></remarks>
    Private Shared Sub _TabControlRemoveCommonEvent(ByRef Target As Object)
        Dim D_Object As Object = Nothing
        '
        For Each D_Object In Target.TabPages
            Call RemoveCommonEvent(D_Object)
        Next D_Object
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' control KeyDown event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _ControlKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If Not e.KeyCode.Equals(Keys.Enter) AndAlso Not e.KeyCode.Equals(Keys.Up) AndAlso Not e.KeyCode.Equals(Keys.Down) Then
                ' dont't care except Enter, Up and Down key
                GoTo EXIT_SUB
            End If
            '
            'Select Case TypeName(sender)
            '    Case "ComboBox", "GcComboBox", "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox", "DateTimePicker", "GcDate", "GcDateTime", "GcTime", "NumericUpDown"
            '        If e.KeyCode.Equals(Keys.Down) OrElse e.KeyCode.Equals(Keys.Up) Then
            '            GoTo EXIT_SUB
            '        End If
            '    Case "TextBox", "GcTextBox"
            '        If sender.Multiline Then
            '            GoTo EXIT_SUB
            '        End If
            'End Select
            Select Case TypeName(sender)
                Case "ComboBox", "GcComboBox", "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox", "DateTimePicker", "GcDateTime", "GcTime", "NumericUpDown"
                    If e.KeyCode.Equals(Keys.Down) OrElse e.KeyCode.Equals(Keys.Up) Then
                        GoTo EXIT_SUB
                    End If
                Case "TextBox", "GcTextBox"
                    If sender.Multiline Then
                        GoTo EXIT_SUB
                    End If
            End Select
            '
            e.Handled = True
            If e.KeyCode.Equals(Keys.Down) OrElse (Not e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                ' next control
                Select Case TypeName(sender)
                    Case "GcTextBox"
                        If Not (CType(sender, GrapeCity.Win.Editors.GcTextBox).MaxLength = CType(sender, GrapeCity.Win.Editors.GcTextBox).Text.Length _
                          And CType(sender, GrapeCity.Win.Editors.GcTextBox).ExitOnLastChar) Then
                            SendKeys.Send("{TAB}")
                        End If
                    Case Else

                        SendKeys.Send("{TAB}")
                End Select
                '

            ElseIf e.KeyCode.Equals(Keys.Up) OrElse (e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                ' previous control
                Select Case TypeName(sender)
                    Case "GcTextBox"
                        If Not (CType(sender, GrapeCity.Win.Editors.GcTextBox).MaxLength = CType(sender, GrapeCity.Win.Editors.GcTextBox).Text.Length _
                          And CType(sender, GrapeCity.Win.Editors.GcTextBox).ExitOnLastChar) Then
                            SendKeys.Send("+{TAB}")
                        End If


                    Case Else
                        SendKeys.Send("+{TAB}")
                End Select
            End If
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' TabControl KeyDown event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _TabControlKeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        Dim D_Control As Form = Nothing
        '
        Try
            If Not e.KeyCode.Equals(Keys.Enter) AndAlso _
                   Not e.KeyCode.Equals(Keys.Up) AndAlso _
                   Not e.KeyCode.Equals(Keys.Down) AndAlso _
                   Not e.KeyCode.Equals(Keys.Left) AndAlso _
                   Not e.KeyCode.Equals(Keys.Right) Then
                ' dont't care except Enter, Up, Down, Left and Right key
                GoTo EXIT_SUB
            End If
            '
            e.Handled = True
            e.SuppressKeyPress = True
            D_Control = _SearchParent(sender)
            If sender.Alignment.Equals(TabAlignment.Top) OrElse sender.Alignment.Equals(TabAlignment.Bottom) Then
                ' TabAlignment is Top or Bottom
                If e.KeyCode.Equals(Keys.Down) OrElse (Not e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' next control
                    D_Control.SelectNextControl(D_Control.ActiveControl, True, True, True, True)
                ElseIf e.KeyCode.Equals(Keys.Up) OrElse (e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' previous control
                    D_Control.SelectNextControl(D_Control.ActiveControl, False, True, True, True)
                Else
                    If sender.TabPages.Count.Equals(0) Then
                        GoTo EXIT_SUB
                    End If
                    '
                    If e.KeyCode.Equals(Keys.Left) Then
                        ' Ctrl + PageUp
                        SendKeys.Send("^{PGUP}")
                    ElseIf e.KeyCode.Equals(Keys.Right) Then
                        ' Ctrl + PageDown
                        SendKeys.Send("^{PGDN}")
                    End If
                End If
            Else
                ' TabAlignment is Left or Right
                If e.KeyCode.Equals(Keys.Right) OrElse (Not e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' next control
                    D_Control.SelectNextControl(D_Control.ActiveControl, True, True, True, True)
                ElseIf e.KeyCode.Equals(Keys.Left) OrElse (e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' previous control
                    D_Control.SelectNextControl(D_Control.ActiveControl, False, True, True, True)
                Else
                    If sender.TabPages.Count.Equals(0) Then
                        GoTo EXIT_SUB
                    End If
                    '
                    If e.KeyCode.Equals(Keys.Up) Then
                        ' Ctrl + PageUp
                        SendKeys.Send("^{PGUP}")
                    ElseIf e.KeyCode.Equals(Keys.Down) Then
                        ' Ctrl + PageDown
                        SendKeys.Send("^{PGDN}")
                    End If
                End If
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcTabControl KeyDown event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcTabControlKeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        Dim D_Control As Form = Nothing
        '
        Try
            If Not e.KeyCode.Equals(Keys.Enter) AndAlso _
               Not e.KeyCode.Equals(Keys.Up) AndAlso _
               Not e.KeyCode.Equals(Keys.Down) AndAlso _
               Not e.KeyCode.Equals(Keys.Left) AndAlso _
               Not e.KeyCode.Equals(Keys.Right) Then
                ' dont't care except Enter, Up, Down, Left and Right key
                GoTo EXIT_SUB
            End If
            '
            e.Handled = True
            e.SuppressKeyPress = True
            D_Control = _SearchParent(sender)
            If sender.Alignment.Equals(TabAlignment.Top) OrElse sender.Alignment.Equals(TabAlignment.Bottom) Then
                ' TabAlignment is Top or Bottom
                If e.KeyCode.Equals(Keys.Down) OrElse (Not e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' next control
                    D_Control.SelectNextControl(D_Control.ActiveControl, True, True, True, True)
                ElseIf e.KeyCode.Equals(Keys.Up) OrElse (e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' previous control
                    D_Control.SelectNextControl(D_Control.ActiveControl, False, True, True, True)
                Else
                    If sender.TabPages.Count.Equals(0) Then
                        GoTo EXIT_SUB
                    End If
                    '
                    If e.KeyCode.Equals(Keys.Left) AndAlso sender.SelectedIndex.Equals(0) Then
                        ' Ctrl + PageUp
                        SendKeys.Send("^{PGUP}")
                    ElseIf e.KeyCode.Equals(Keys.Right) AndAlso sender.SelectedIndex.Equals(sender.TabPages.Count - 1) Then
                        ' Ctrl + PageDown
                        SendKeys.Send("^{PGDN}")
                    End If
                End If
            Else
                ' TabAlignment is Left or Right
                If e.KeyCode.Equals(Keys.Right) OrElse (Not e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' next control
                    D_Control.SelectNextControl(D_Control.ActiveControl, True, True, True, True)
                ElseIf e.KeyCode.Equals(Keys.Left) OrElse (e.Shift AndAlso e.KeyCode.Equals(Keys.Enter)) Then
                    ' previous control
                    D_Control.SelectNextControl(D_Control.ActiveControl, False, True, True, True)
                Else
                    If sender.TabPages.Count.Equals(0) Then
                        GoTo EXIT_SUB
                    End If
                    '
                    If e.KeyCode.Equals(Keys.Up) AndAlso sender.SelectedIndex.Equals(0) Then
                        ' Ctrl + PageUp
                        SendKeys.Send("^{PGUP}")
                    ElseIf e.KeyCode.Equals(Keys.Down) AndAlso sender.SelectedIndex.Equals(sender.TabPages.Count - 1) Then
                        ' Ctrl + PageDown
                        SendKeys.Send("^{PGDN}")
                    End If
                End If
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GotFocus event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _ControlGotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim D_Panel As Object = Nothing
        '
        Try
            If Not CType(sender, System.Windows.Forms.Control).BackColor.Equals(ConstantVariable.ObjectError) Then
                Select Case TypeName(sender)
                    Case "Button"
                        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ButtonGotFocus
                    Case "RadioButton", "GcRadioButton"
                        D_Panel = _SearchParentPanel(sender)
                        '▼2015/12/08変更
                        '背景色を統一するために変更を無効にする
                        'If Not IsNothing(D_Panel) Then
                        '    CType(D_Panel, System.Windows.Forms.Control).BackColor = ConstantVariable.PanleGotFocus
                        'End If
                        '▲
                        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectGotFocus
                    Case Else
                        Select Case TypeName(sender)
                            Case "TextBox", "ComboBox", "MaskedTextBox"
                                sender.SelectAll()
                        End Select
                        '
                        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectGotFocus
                End Select
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' LostFocus event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _ControlLostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim D_Panel As Object = Nothing
        '
        Try
            If Not CType(sender, System.Windows.Forms.Control).BackColor.Equals(ConstantVariable.ObjectError) Then
                Select Case TypeName(sender)
                    Case "Button", "GcButton"
                        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ButtonLostFocus
                    Case "CheckBox", "GcCheckBox", "LinkLabel"
                        CType(sender, System.Windows.Forms.Control).BackColor = System.Drawing.Color.Transparent

                        '▼▼　2016.02.02　WindowsコントロールとGcコントロールを分離　▼▼
                        'Case "GcComboBox", "GcDate", "GcDateTime", "GcTime", "MaskedTextBox", "GcMask", "NumericUpDown", "GcNumber", "TextBox", "GcTextBox"
                        '    If Not sender.ReadOnly AndAlso sender.Enabled Then
                        '        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectLostFocus
                        '    Else
                        '        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectDisabled
                        '    End If

                    Case "NumericUpDown", "TextBox"
                        If Not sender.ReadOnly AndAlso sender.Enabled Then
                            CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectLostFocus
                        Else
                            CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectDisabled
                        End If
                    Case "GcComboBox", "GcDate", "GcDateTime", "GcTime", "MaskedTextBox", "GcMask", "GcNumber"
                        CType(sender, GrapeCity.Win.Editors.EditBase).BackColor = ConstantVariable.ObjectLostFocus
                    Case "GcTextBox"
                        If Not (Mid(sender.Name, 1, 4).Equals("DSP_")) AndAlso Not (Mid(sender.Name, 1, 4).Equals("dsp_")) Then
                            CType(sender, GrapeCity.Win.Editors.EditBase).BackColor = ConstantVariable.ObjectLostFocus
                        Else
                            CType(sender, GrapeCity.Win.Editors.EditBase).BackColor = ConstantVariable.ObjectDisabled
                        End If
                        '▲▲　2016.02.01　WindowsコントロールとGcコントロールを分離　▲▲
                    Case "ComboBox", "DateTimePicker"
                        If sender.Enabled Then
                            CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectLostFocus
                        Else
                            CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectDisabled
                        End If
                    Case "RadioButton", "GcRadioButton"
                        D_Panel = _SearchParentPanel(sender)
                        If Not IsNothing(D_Panel) Then
                            CType(D_Panel, System.Windows.Forms.Control).BackColor = System.Drawing.Color.Transparent
                        End If
                        '
                        CType(sender, System.Windows.Forms.Control).BackColor = System.Drawing.Color.Transparent
                    Case Else
                        CType(sender, System.Windows.Forms.Control).BackColor = ConstantVariable.ObjectLostFocus
                End Select
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcNumber TextChanging event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcNumberTextChanging(ByVal sender As Object, ByVal e As GrapeCity.Win.Editors.TextChangingEventArgs)
        Try
            If sender.Text.Equals("") Then
                sender.Value = Nothing
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcDate / GcDateTime / GcTime DoubleClick event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcDateTimeDoubleClick(ByVal sender As Object, ByVal e As EventArgs)
        Dim D_DateTime As DateTime = Nothing
        Dim D_TimeSpan As TimeSpan = Nothing
        '
        Try
            D_DateTime = Date.Now()
            '
            Select Case TypeName(sender)
                Case "GcDate"
                    If D_DateTime > sender.MaxValue Then
                        sender.Value = sender.MaxValue
                    ElseIf D_DateTime < sender.MinValue Then
                        sender.Value = sender.MinValue
                    Else
                        sender.Value = D_DateTime
                    End If
                Case "GcDateTime"
                    If D_DateTime > sender.MaxDate Then
                        sender.Value = sender.MaxDate
                    ElseIf D_DateTime < sender.MinDate Then
                        sender.Value = sender.MinDate
                    Else
                        sender.Value = D_DateTime
                    End If
                Case "GcTime"
                    D_TimeSpan = TimeSpan.Parse(D_DateTime.ToString("HH:mm:ss"))
                    If D_TimeSpan > sender.MaxValue Then
                        sender.Value = sender.MaxValue
                    ElseIf D_TimeSpan < sender.MinValue Then
                        sender.Value = sender.MinValue
                    Else
                        sender.Value = D_TimeSpan
                    End If
            End Select
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcDate / GcDateTime / GcTime Leave event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcDateTimeLeave(ByVal sender As Object, ByVal e As EventArgs)
        Try
            If IsNothing(sender.Value) Then
                sender.Value = Nothing
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' ComboBox Leave event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _ComboBoxLeave(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If Not sender.SelectedIndex.Equals(-1) Then
                ' already selected
                GoTo EXIT_SUB
            End If
            '
            Call FNC_SET_COMB(sender, sender.Text())
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcComboBox Leave event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcComboBoxLeave(ByVal sender As Object, ByVal e As EventArgs)
        Try
            If sender.Items.Count > 0 AndAlso TypeName(sender.Items(0)) <> "CustomList" Then
                ' Item of ComboBox is not CustomList
                GoTo EXIT_SUB
            End If
            If sender.SelectedIndex <> -1 Then
                ' ComboBox already selected
                GoTo EXIT_SUB
            End If
            '
            Call FNC_SET_COMB(sender, sender.Text())
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcMultiRow CellLeave event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcMultiRowCellLeave(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.CellEventArgs)
        Dim D_Cell As GrapeCity.Win.MultiRow.Cell = Nothing
        '
        Try
            sender.EndEdit()
            '
            If Not e.Scope.Equals(GrapeCity.Win.MultiRow.CellScope.Row) Then
                GoTo EXIT_SUB
            End If
            '
            D_Cell = sender.Rows(e.RowIndex).Cells(e.CellIndex)
            If Not D_Cell.Enabled Then
                GoTo EXIT_SUB
            End If
            '
            '*********************************************************************************
            '
            '*********************************************************************************
            '
        Catch ex As Exception
            Throw New Exception("Class Library:" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' GcMultiRow EditingControlShowing event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _GcMultiRowEditingControlShowing(ByVal sender As Object, ByVal e As GrapeCity.Win.MultiRow.EditingControlShowingEventArgs)
        Try
            Select Case TypeName(e.Control)
                Case "GcDateTimeEditingControl", "GcMaskEditingControl", "GcNumberEditingControl", "GcTextBoxEditingControl"
                    RemoveHandler e.Control.KeyDown, AddressOf _EditingControlKeyDown
                    AddHandler e.Control.KeyDown, AddressOf _EditingControlKeyDown
            End Select
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' EditingControl KeyDown event
    ''' </summary>
    ''' <param name="sender">sender</param>
    ''' <param name="e">event</param>
    ''' <remarks></remarks>
    Private Shared Sub _EditingControlKeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        Dim D_RowIndex As Integer = 0
        Dim D_CellName As String = ""
        Dim D_MoveIndex As Integer = -1
        Dim D_GcMul As GrapeCity.Win.MultiRow.GcMultiRow = Nothing
        '
        Try
            D_GcMul = sender.GcMultiRow
            '
            If IsNothing(D_GcMul) Then
                GoTo EXIT_SUB
            End If
            '
            D_RowIndex = D_GcMul.CurrentCellPosition.RowIndex
            D_CellName = D_GcMul.CurrentCellPosition.CellName.ToString()
            '
            If e.KeyCode.Equals(Keys.Up) AndAlso Not D_RowIndex.Equals(0) Then
                D_MoveIndex = D_RowIndex - 1
            ElseIf e.KeyCode.Equals(Keys.Down) AndAlso Not (D_RowIndex + 1).Equals(D_GcMul.RowCount) Then
                D_MoveIndex = D_RowIndex + 1
            End If
            '
            If D_MoveIndex > -1 Then
                e.Handled = True
                D_GcMul.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(D_MoveIndex, D_CellName)
                SendKeys.Send("^a")
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Shared Sub _GcMultiRowPreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs)
        Try
            If e.KeyCode.Equals(Keys.Enter) Then
                Select Case TypeName(sender.CurrentCell)
                    Case "ButtonCell", "CheckBoxCell", "LinkLabelCell"
                        ' Enter -> Space = Click
                        e.IsInputKey = True
                        SendKeys.Send(" ")
                End Select
            End If
            '
        Catch ex As Exception
            Call FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' search parent
    ''' </summary>
    ''' <param name="Control">Control</param>
    ''' <returns>parent</returns>
    ''' <remarks></remarks>
    Private Shared Function _SearchParent(ByVal Control As Object) As Form
        Dim D_Return As Form = Nothing
        '
        Try
            If IsNothing(Control.Parent) Then
                If TypeOf Control Is Form Then
                    D_Return = Control
                End If
            Else
                D_Return = _SearchParent(Control.Parent)
            End If
            '
        Catch ex As Exception
            '
        End Try
        '
EXIT_FUNCTION:
        _SearchParent = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' search parent panel
    ''' </summary>
    ''' <param name="Control">RadioButton</param>
    ''' <returns>parent panel</returns>
    ''' <remarks></remarks>
    Private Shared Function _SearchParentPanel(ByVal Control As System.Windows.Forms.Control) As Object
        Dim D_Return As Object = Nothing
        '
        If Not IsNothing(Control.Parent) Then
            If TypeName(Control.Parent).Equals("FlowLayoutPanel") OrElse _
               TypeName(Control.Parent).Equals("GcFlowLayoutContainer") OrElse _
               TypeName(Control.Parent).Equals("GroupBox") OrElse _
               TypeName(Control.Parent).Equals("Panel") OrElse _
               TypeName(Control.Parent).Equals("GcContainer") Then
                D_Return = Control.Parent
            Else
                D_Return = _SearchParentPanel(Control.Parent)
            End If
        End If
        '
EXIT_FUNCTION:
        _SearchParentPanel = D_Return
        Exit Function
    End Function

#End Region

#End Region

#Region "SQL"

    ''' <summary>
    ''' 更新ユーザー情報生成
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_UPD_USR() As String
        Dim D_RTN As String = ""
        '
        Try
            D_RTN = "'" & C_USR_CD.Replace("'", "''") & "','" & C_TMA_IPS.Replace("'", "''") & "'" '文字列として扱う為
            'D_RTN = "'" & C_USR_IDS.Replace("'", "''") & "'" '文字列として扱う為
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        FNC_UPD_USR = D_RTN
        Exit Function
    End Function
   
    ''' <summary>
    ''' NULL 値置換
    ''' </summary>
    ''' <param name="P1">対象値</param>
    ''' <param name="P2">変換値</param>
    ''' <returns>値置換</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CNV_NUL(ByVal P1 As Object, ByVal P2 As Object) As Object
        Dim D_RTN As Object = Nothing
        '
        Try
            If IsDBNull(P1) OrElse IsNothing(P1) OrElse P1.Equals("") Then
                D_RTN = P2
            Else
                D_RTN = P1
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
        '
EXIT_FUNCTION:
        FNC_CNV_NUL = D_RTN
        Exit Function
    End Function

    ''' <summary>
    ''' ファイル名編集
    ''' </summary>
    ''' <param name="P1">ファイル名</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_CNV_FIL_NAM(ByVal P1 As String) As String
        Dim D_RTN As String = ""
        Try
            D_RTN = P1 & "_" & Format(Now(), "yyMMddHHmmss")
            '
        Catch ex As Exception
            FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        FNC_CNV_FIL_NAM = D_RTN
        Exit Function
    End Function
    ''' <summary>
    ''' 日付項目設定
    ''' </summary>
    ''' <param name="P1">対象値</param>
    ''' <returns>値置換</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_CNV_DTE(ByVal P1 As Object) As Object
        Dim D_RTN As Object = Nothing
        '
        Try
            If IsDate(P1) Then
                Return DateTime.Parse(P1)
            Else
                Return Nothing
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
            '
        End Try
        '
EXIT_FUNCTION:
        FNC_CNV_DTE = D_RTN
        Exit Function
    End Function

#End Region

#Region "GcMultiRow"

    ''' <summary>
    ''' data bind to GcMultiRow
    ''' </summary>
    ''' <param name="GcMultiRow">target GcMultiRow</param>
    ''' <param name="DataSource">data source</param>
    ''' <remarks></remarks>
    Public Shared Sub GcMultiRowDataBind(ByRef GcMultiRow As GrapeCity.Win.MultiRow.GcMultiRow, ByVal DataSource As DataTable)
        Dim D_Cell As Object = Nothing
        Dim D_DataField As Hashtable = Nothing
        Dim I As Integer = 0
        Dim J As Integer = 0
        Dim K As Integer = 0
        '
        Try
            GcMultiRow.DataBindings.Clear()
            GcMultiRow.DataSource = Nothing
            GcMultiRow.RowCount = 0
            '
            If DataSource Is Nothing Then
                GoTo EXIT_SUB
            End If
            '
            D_DataField = New Hashtable()
            For Each D_Cell In GcMultiRow.Template.Row.Cells
                If D_Cell.DataField.Equals("") Then
                    Continue For
                End If
                '
                ' set DataField property to Hashtable
                If Not D_DataField.ContainsKey(D_Cell.DataField) Then
                    D_DataField(D_Cell.DataField) = New String() {D_Cell.Name}
                Else
                    ReDim Preserve D_DataField(D_Cell.DataField)(D_DataField(D_Cell.DataField).GetUpperBound(0) + 1)
                    D_DataField(D_Cell.DataField)(D_DataField(D_Cell.DataField).GetUpperBound(0)) = D_Cell.Name
                End If
            Next D_Cell
            '
            GcMultiRow.RowCount = DataSource.Rows.Count
            For I = 0 To DataSource.Rows.Count - 1 Step 1
                For J = 0 To DataSource.Columns.Count - 1 Step 1
                    If D_DataField.ContainsKey(DataSource.Columns(J).ColumnName) Then
                        ' exist DataField property
                        For K = 0 To D_DataField(DataSource.Columns(J).ColumnName).GetUpperBound(0) Step 1
                            GcMultiRow.Rows(I).Item(D_DataField(DataSource.Columns(J).ColumnName)(K)).Value = FNC_CNV_NUL(DataSource.Rows(I).Item(DataSource.Columns(J).ColumnName), Nothing)
                        Next K
                    End If
                Next J
            Next I
            '
        Catch ex As Exception
            Throw New Exception("Class Library:" & System.Reflection.MethodBase.GetCurrentMethod.Name)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' SelectedIndex of GcComboBoxCell
    ''' </summary>
    ''' <param name="GcComboBoxCell">GcComboBoxCell</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GcComboBoxCellSelectedIndex(ByVal GcComboBoxCell As GrapeCity.Win.MultiRow.InputMan.GcComboBoxCell) As Integer
        Dim D_Return As Integer = -1
        Dim D_Value As String = ""
        Dim I As Integer = 0
        '
        If GcComboBoxCell.Value Is Nothing Then
            GoTo EXIT_FUNCTION
        End If
        '
        D_Value = GcComboBoxCell.Value.ToString()
        If Not String.IsNullOrEmpty(D_Value) Then
            For I = 0 To GcComboBoxCell.Items.Count - 1 Step 1
                If GcComboBoxCell.Items(I).Text.Equals(D_Value) Then
                    D_Return = I + 1
                    Exit For
                End If
            Next
        End If
        '
EXIT_FUNCTION:
        GcComboBoxCellSelectedIndex = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' set GcComboBoxCell
    ''' </summary>
    ''' <param name="GcMultiRow">GcMultiRow</param>
    ''' <param name="CellName">cell name of GcComboBoxCell that is set in template of GcMultiRow</param>
    ''' <param name="Data">data</param>
    ''' <param name="TextPart">column name of text part</param>
    ''' <param name="ValuePart">column name of value part</param>
    ''' <remarks></remarks>
    Public Shared Sub SetGcComboBoxCell(ByRef GcMultiRow As GrapeCity.Win.MultiRow.GcMultiRow, ByVal CellName As String, ByVal Data As DataTable, ByVal TextPart As String, ByVal ValuePart As String)
        Dim D_Template As GrapeCity.Win.MultiRow.Template = Nothing
        Dim D_GcComboBoxCell As InputMan.GcComboBoxCell = Nothing
        Dim I As Integer = 0
        '
        If GcMultiRow Is Nothing OrElse Data Is Nothing Then
            GoTo EXIT_SUB
        End If
        '
        D_Template = GcMultiRow.Template
        If Not TypeName(D_Template.Row.Cells(CellName)).Equals("GcComboBoxCell") Then
            GoTo EXIT_SUB
        End If
        '
        D_GcComboBoxCell = D_Template.Row.Cells(CellName)
        D_GcComboBoxCell.DataSource = Data
        D_GcComboBoxCell.ListColumns.Clear()
        D_GcComboBoxCell.ListColumns.Add(TextPart)
        D_GcComboBoxCell.ListColumns.Add(ValuePart)
        D_GcComboBoxCell.ListColumns(0).DataPropertyName = TextPart
        D_GcComboBoxCell.ListColumns(1).DataPropertyName = ValuePart
        D_GcComboBoxCell.ListColumns(0).Width = D_GcComboBoxCell.Width
        D_GcComboBoxCell.ListColumns(1).Width = 0
        D_GcComboBoxCell.DropDown.Width = D_GcComboBoxCell.Width
        D_GcComboBoxCell.ListHeaderPane.Visible = False
        D_GcComboBoxCell.TextSubItemIndex = 0
        D_GcComboBoxCell.ValueSubItemIndex = 1
        '
        GcMultiRow.Template = D_Template
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' add new row
    ''' </summary>
    ''' <param name="GcMultiRow">GcMultiRow</param>
    ''' <remarks></remarks>
    Public Shared Sub AddNewRow(ByRef GcMultiRow As GrapeCity.Win.MultiRow.GcMultiRow)
        Dim D_Data As DataTable = Nothing
        If GcMultiRow.DataSource Is Nothing Then
            Call GcMultiRow.Rows.Add()
        Else
            D_Data = GcMultiRow.DataSource
            Call D_Data.Rows.Add()
            GcMultiRow.DataSource = D_Data
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' remover row 
    ''' </summary>
    ''' <param name="GcMultiRow">GcMultiRow</param>
    ''' <param name="RowIndex">Row Index</param>
    ''' <remarks></remarks>
    Public Shared Sub RemoveRow(ByRef GcMultiRow As GrapeCity.Win.MultiRow.GcMultiRow, ByVal RowIndex As Integer)
        Dim D_Data As DataTable = Nothing
        If GcMultiRow.DataSource Is Nothing Then
            Call GcMultiRow.Rows.RemoveAt(RowIndex)
        Else
            D_Data = GcMultiRow.DataSource
            Call D_Data.Rows.RemoveAt(RowIndex)
            GcMultiRow.DataSource = D_Data
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub


    ''' <summary>
    ''' multirow open search form
    ''' </summary>
    ''' <param name="ParentForm">parent form</param>
    ''' <param name="SearchForm">seach form</param>
    ''' <param name="SelectedCell">selected cell</param>
    ''' <remarks></remarks>
    Public Shared Sub OpenSearchForm(ByRef ParentForm As Form, ByVal SearchForm As Form, ByRef SelectedCell As Object, ByVal SellBuyType As String)
        Dim D_Form As Form = Nothing
        Dim D_Assembly As System.Reflection.Assembly = Nothing
        Dim D_AssemblyName As String = ""
        Dim D_ClassName As String = ""
        Dim D_Parent As Form = Nothing
        '        
        D_Assembly = SearchForm.GetType.Assembly
        D_AssemblyName = D_Assembly.GetName.Name
        D_ClassName = SearchForm.GetType.Name
        D_Form = D_Assembly.CreateInstance(D_AssemblyName & "." & D_ClassName _
                                           , False _
                                           , System.Reflection.BindingFlags.CreateInstance _
                                           , Nothing _
                                           , New Object() {SelectedCell, SellBuyType} _
                                           , Nothing _
                                           , Nothing)
        '
        Call ParentForm.Hide()
        D_Form.ShowDialog(ParentForm)
        ParentForm.Show()
        ParentForm.Activate()
        D_Form.Dispose()
        D_Form = Nothing
        '
EXIT_SUB:
        Exit Sub
    End Sub
#End Region

#Region "Error"

    ''' <summary>
    ''' エラー詳細表示
    ''' </summary>
    ''' <param name="P1">Error Exception</param>
    ''' <param name="OP1">SQLコマンド</param>
    ''' <param name="OP2">メッセージ表示有無</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_ERR_RTN(ByRef P1 As Exception, Optional ByVal OP1 As String = "", Optional ByVal OP2 As Boolean = False) 'ByRef 値を処理し処理後のものを返す
        Dim D_TXT As String = ""
        Dim D_AddMessage As String = ""
        '
        Try
            Select Case P1.GetType.Name '例外時のメンバー名の型を取得
                Case "ThreadAbortException" ' Abort メソッドが呼び出されるときにスローされる例外
                    Throw P1 '呼び出し元の処理が実行する (Exception アプリケーション実行時の例外)
                Case Else
                    If Not OP2 Then
                        D_TXT = "[エラー内容]" & vbCrLf
                        D_TXT &= P1.Message & vbCrLf & vbCrLf
                        If Not OP1.Equals("") Then
                            D_TXT &= "[SQL コマンド]" & vbCrLf & OP1 & vbCrLf & vbCrLf
                        End If
                        D_TXT &= "[発生場所]]" & vbCrLf
                        D_TXT &= P1.StackTrace & vbCrLf & vbCrLf 'コールスタックにあったフレームの文字列形式を取得　スタック：最後に入力したデータが一番最初にとりだす
                        D_TXT &= "[発生日時]]" & vbCrLf
                        D_TXT &= DateTime.Now().ToString("yyyy/MM/dd HH:mm:ss") '現在の日付をyyyy/MM/dd HH:mm:ss形式で表示
                        '
                        D_AddMessage = <Text><![CDATA[
ご迷惑をお掛けして申し訳御座いません。
担当のシステム管理者にご連絡ください。
その際、下記のエラー内容をお伝え頂けますと、
スムーズに解決する場合がございます。
]]></Text>.Value.Trim()
                        MessageBox.Show(D_AddMessage & vbCrLf & vbCrLf & D_TXT, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
            End Select
            '
        Catch ex As Threading.ThreadAbortException
            Throw ex ' Abort メソッドが呼び出されるときにスローされる例外
            '
        Catch ex As Exception
            MessageBox.Show("エラーダイログの表示に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub
    ''' <summary>
    ''' get Number
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_DEC(ByVal P1 As Object) As Decimal
        Dim L_DUM As Decimal = 0
        Try
            Decimal.TryParse(P1, L_DUM)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        FNC_GET_DEC = L_DUM

    End Function
    ''' <summary>
    ''' set Number
    ''' </summary>
    ''' <param name="P1">target component</param>
    ''' <remarks></remarks>
    Public Shared Function FNC_GET_INT(ByVal P1 As Object) As Integer
        Dim L_DUM As Integer = 0
        Try
            Decimal.TryParse(P1, L_DUM)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        FNC_GET_INT = L_DUM

    End Function
#End Region

#Region "File"
    ''' <summary>
    ''' 有効ファイル名生成
    ''' </summary>
    ''' <param name="P_FileName">拡張子無しの対象ファイル名</param>
    ''' <param name="P_ReplaceString">無効文字列を置換する文字列</param>
    ''' <returns>有効ファイル名</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_MakeValidFileName _
    ( _
     ByVal P_FileName As String _
     , ByVal P_ReplaceString As String _
    ) _
    As String

        '戻り値
        Dim D_Return As String = String.Empty
        '作業文字列
        Dim D_WorkString As String
        'ファイル名に使用出来ない文字
        Dim D_InvalidFileNameChars() As Char

        Try

            '作業文字列を設定
            D_WorkString = P_FileName

            'ファイル名に使用出来ない文字を設定
            D_InvalidFileNameChars = System.IO.Path.GetInvalidFileNameChars()

            For Each D_Char As Char In D_InvalidFileNameChars
                '無効文字列を置換
                D_WorkString = D_WorkString.Replace(D_Char, P_ReplaceString)
            Next

            If FNC_IsReservedWindowsFileName(D_WorkString) Then
                'Windowsで予約されたファイル名の場合

                '無効文字列を置換
                D_WorkString = D_WorkString.Replace(D_WorkString, P_ReplaceString)
            End If

            '戻り値を設定
            D_Return = D_WorkString

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)

        End Try

        '戻り値を返す
        Return D_Return

    End Function

    ''' <summary>
    ''' Windowsで予約されたファイル名かを判定
    ''' </summary>
    ''' <param name="P_FileName">拡張子無しの対象ファイル名</param>
    ''' <returns>有効 OR 無効</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_IsReservedWindowsFileName _
    ( _
     ByVal P_FileName As String _
    ) _
    As Boolean

        '戻り値
        Dim D_Return As Boolean = False
        'Windowsで予約されたファイル名
        Dim D_ReservedWindowsFileNames() As String

        Try

            'Windowsで予約されたファイル名を設定
            D_ReservedWindowsFileNames = Utl_COM.FNC_GetReservedWindowsFileNames

            If Array.IndexOf(D_ReservedWindowsFileNames, P_FileName.ToUpper()).CompareTo(-1) > 0 Then
                '該当する場合

                '戻り値を設定
                D_Return = True
            End If

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)

        End Try

        '戻り値を返す
        Return D_Return

    End Function

    ''' <summary>
    ''' Windowsで予約されたファイル名を取得
    ''' </summary>
    ''' <returns>Windowsで予約されたファイル名</returns>
    ''' <remarks></remarks>
    Public Shared Function FNC_GetReservedWindowsFileNames() _
    As String()

        '戻り値
        Dim D_Returns() As String = Nothing
        'Windowsで予約されたファイル名
        Dim D_ReservedWindowsFileNames() As String
        'ループカウンタ
        Dim D_Loop As Integer
        'インデックス
        Dim D_Index As Integer
        '調整インデックス
        Dim D_AdjustIndex As Integer
        'ナンバー
        Dim D_Number As Integer

        Try

            'Windowsで予約されたファイル名を設定
            ReDim D_ReservedWindowsFileNames(21)
            D_ReservedWindowsFileNames(0) = "CON"
            D_ReservedWindowsFileNames(1) = "PRN"
            D_ReservedWindowsFileNames(2) = "AUX"
            D_ReservedWindowsFileNames(3) = "NUL"
            'COM1～9
            D_AdjustIndex = 4
            For D_Loop = 1 To 9
                D_Number = D_Loop
                D_Index = D_AdjustIndex + (D_Number - 1)
                D_ReservedWindowsFileNames(D_Index) = String.Format("COM{0}", D_Number)
            Next
            'LPT1～9
            D_AdjustIndex = 13
            For D_Loop = 1 To 9
                D_Number = D_Loop
                D_Index = D_AdjustIndex + (D_Number - 1)
                D_ReservedWindowsFileNames(D_Index) = String.Format("LPT{0}", D_Number)
            Next

            '戻り値を設定
            D_Returns = D_ReservedWindowsFileNames

        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)

        End Try

        '戻り値を返す
        Return D_Returns

    End Function

#End Region

End Class
