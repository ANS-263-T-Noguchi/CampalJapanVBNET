'****************************************************************************************************
'*
'* Summary         : LibraryComboBox <inherit GcComboBox>
'*
'* Create Date     : 2015/01/01
'* Author          : Y. Kaneko
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************

''' <summary>
''' LibraryComboBox
''' </summary>
''' <remarks></remarks>
Public Class LibraryComboBox

    Inherits GrapeCity.Win.Editors.GcComboBox


#Region "Member Variable"

    ''' <summary>
    ''' stored procedure name
    ''' </summary>
    ''' <remarks></remarks>
    Private _Procedure As String = "SPC_M902_LST1"

    ''' <summary>
    ''' column name of text part (display)
    ''' </summary>
    ''' <remarks></remarks>
    Private _TextPart As String = "name"

    ''' <summary>
    ''' column name of value part (not display)
    ''' </summary>
    ''' <remarks></remarks>
    Private _ValuePart As String = "code"

    ''' <summary>
    ''' True: System Library / False: Normal Library
    ''' </summary>
    ''' <remarks></remarks>
    Private _SystemLibrary As Boolean = False

    ''' <summary>
    ''' library division code
    ''' </summary>
    ''' <remarks></remarks>
    Private _Division As String = ""

    ''' <summary>
    ''' column name of text part index (display)
    ''' </summary>
    ''' <remarks></remarks>
    Private _TextPartIndex As Integer = 0

    ''' <summary>
    ''' column name of value part index (not display)
    ''' </summary>
    ''' <remarks></remarks>
    Private _ValuePartIndex As Integer = 1


    ''' <summary>
    ''' initial index
    ''' </summary>
    ''' <remarks></remarks>
    Private _InitialIndex As Integer = -1

#End Region


#Region "Property"

    ''' <summary>
    ''' True: System Library / False: Normal Library
    ''' </summary>
    ''' <value>True: System Library / False: Normal Library</value>
    ''' <returns>True: System Library / False: Normal Library</returns>
    ''' <remarks></remarks>
    Public Shadows Property IsSystemLibrary() As Boolean
        Get
            Return _SystemLibrary
        End Get
        '
        Set(ByVal value As Boolean)
            _SystemLibrary = value
            Call _GetDataFromDatabase()
        End Set
    End Property

    ''' <summary>
    ''' library division code
    ''' </summary>
    ''' <value>Division</value>
    ''' <returns>Division</returns>
    ''' <remarks></remarks>
    Public Shadows Property Division() As String
        Get
            Return _Division
        End Get
        '
        Set(ByVal value As String)
            _Division = value
            Call _GetDataFromDatabase()
        End Set
    End Property

    ''' <summary>
    ''' column value
    ''' </summary>
    ''' <value>Value</value>
    ''' <returns>Value</returns>
    ''' <remarks></remarks>
    Public Shadows Property Value() As String
        Get
            Return _GetValue()
        End Get
        Set(ByVal value As String)
            'Call _SetData(value)
        End Set
    End Property

    ''' <summary>
    ''' initial index
    ''' </summary>
    ''' <value>initial index</value>
    ''' <returns>initial index</returns>
    ''' <remarks></remarks>
    Public ReadOnly Property InitialIndex() As Integer
        Get
            Return _InitialIndex
        End Get
    End Property

#End Region


#Region "Constructor"

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        MyBase.New()
        '
        MyBase.SideButtons.Clear()
        '
        MyBase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        MyBase.FlatStyle = GrapeCity.Win.Editors.FlatStyleEx.Flat
        MyBase.ContentAlignment = Drawing.ContentAlignment.MiddleLeft
        MyBase.DropDown.AutoWidth = True
        MyBase.ImeMode = System.Windows.Forms.ImeMode.Off
        MyBase.ListHeaderPane.Visible = False
        '
        MyBase.Text = ""
        MyBase.SelectedIndex = -1
        MyBase.Items.Clear()
    End Sub

#End Region


#Region "Event"

    Private Sub MyBase_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Leave
        Dim I As Integer = 0
        '
        Try
            If Not sender.SelectedIndex.Equals(-1) Then
                ' already selected
                GoTo EXIT_SUB
            End If
            '
            Call _SetData(sender.Text)
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


#Region "Private Procedure"

    ''' <summary>
    ''' get data from database
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub _GetDataFromDatabase()
        Dim D_SQL As String = ""
        If DesignMode = True Then Exit Sub
        '
        Try
            MyBase.Text = ""
            MyBase.SelectedIndex = -1
            MyBase.Items.Clear()
            '
            If _Procedure Is Nothing OrElse _Procedure.Equals("") Then
                GoTo EXIT_SUB
            End If
            If _Division Is Nothing OrElse _Division.Equals("") Then
                GoTo EXIT_SUB
            End If
            '
            If Not _SystemLibrary Then
                GoTo EXIT_SUB
            End If
            '
            D_SQL = "EXECUTE " & _Procedure & " " & IIf(_SystemLibrary, "1", "0") & ",'" & _Division.Replace("'", "''") & "'"
            Call _SetData(Utl_RDB.FNC_GET_TBL(D_SQL, 0))
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' set data
    ''' </summary>
    ''' <param name="Data">data</param>
    ''' <remarks></remarks>
    Private Sub _SetData(ByVal Data As DataTable)
        If DesignMode = True Then Exit Sub

        Dim I As Integer = 0
        '
        Try
            If IsNothing(Data) Then
                GoTo EXIT_SUB
            End If
            '
            For I = 0 To Data.Rows.Count - 1 Step 1
                MyBase.Items.Add( _
                    New GrapeCity.Win.Editors.ListItem( _
                        New GrapeCity.Win.Editors.SubItem() { _
                            New GrapeCity.Win.Editors.SubItem(Utl_COM.FNC_CNV_NUL(Data.Rows(I).Item(_TextPart), "")), _
                            New GrapeCity.Win.Editors.SubItem(Utl_COM.FNC_CNV_NUL(Data.Rows(I).Item(_ValuePart), "")) _
                         } _
                    ) _
                )
                If Data.Rows(I).Item("F_FLG") = 1 Then
                    _InitialIndex = I
                End If
            Next I
            '


        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' get value of GcComboBox
    ''' </summary>
    ''' <returns>value of GcComboBox</returns>
    ''' <remarks></remarks>
    Private Function _GetValue() As String
        Dim D_Return As String = ""
        '
        Try
            If _ValuePartIndex.Equals(-1) OrElse IsNothing(_ValuePartIndex) OrElse MyBase.SelectedIndex.Equals(-1) Then
                GoTo EXIT_FUNCTION
            End If
            '
            If MyBase.Items(MyBase.SelectedIndex).SubItems.Count > _ValuePartIndex Then
                D_Return = MyBase.Items(MyBase.SelectedIndex).SubItems.Item(_ValuePartIndex).Value()
            End If
            '
        Catch ex As Exception
            'Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_FUNCTION:
        _GetValue = D_Return
        Exit Function
    End Function

    ''' <summary>
    ''' set value to GcComboBox
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub _SetData(ByVal Value As String)
        If DesignMode = True Then Exit Sub
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        Try
            ' serch from value
            If Not _ValuePartIndex.Equals(-1) Then
                For I = 0 To MyBase.Items.Count - 1 Step 1
                    If MyBase.Items(I).SubItems.Count > _ValuePartIndex Then
                        If Value.Equals(MyBase.Items(I).SubItems.Item(_ValuePartIndex).Value.ToString()) Then
                            MyBase.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    End If
                Next I
            End If
            '
            ' serch from text
            For I = 0 To MyBase.Items.Count - 1 Step 1
                For J = 0 To MyBase.Items(I).SubItems.Count - 1 Step 1
                    If Not J.Equals(_ValuePartIndex) Then
                        If Value.Equals(MyBase.Items(I).SubItems.Item(J).Value.ToString()) Then
                            MyBase.SelectedIndex = I
                            GoTo EXIT_SUB
                        End If
                    End If
                Next J
            Next I
            '
            MyBase.Text = ""
            MyBase.SelectedIndex = -1
            '
        Catch ex As Exception
            'Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


#Region "Override Method"



#End Region


#Region "Method"

    Public Shadows Sub Clear()
        Try
            'MyBase.Text = ""
            'MyBase.SelectedIndex = -1
            'If Not IsNothing(MyBase.DataSource) Then
            '    MyBase.DataSource = Nothing
            'End If
            'MyBase.Items.Clear()
            '
        Catch ex As Exception
            'Call Utility.ShowError(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Public Sub Reset()
        Try
            Call _GetDataFromDatabase()
            '
        Catch ex As Exception
            'Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


End Class
