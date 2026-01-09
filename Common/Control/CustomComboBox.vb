Imports System
'****************************************************************************************************
'*
'* Summary         : CustomComboBox <inherit GcComboBox>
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
''' CustomComboBox
''' </summary>
''' <remarks></remarks>
Public Class CustomComboBox

    Inherits GrapeCity.Win.Editors.GcComboBox


#Region "Member Variable"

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
    ''' SQL sentence to get data for ComboBox
    ''' </summary>
    ''' <remarks></remarks>
    Private Property _SQL As String = ""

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

#End Region


#Region "Property"

    ''' <summary>
    ''' SQL sentence to get data for ComboBox
    ''' </summary>
    ''' <value>Division</value>
    ''' <returns>Division</returns>
    ''' <remarks></remarks>
    Public Shadows Property SQL() As String
        Get
            Return _SQL
        End Get
        Set(ByVal value As String)
            _SQL = value
            Call _GetDataFromDatabase()
        End Set
    End Property

    ''' <summary>
    ''' set data to GcComboBox
    ''' </summary>
    ''' <value>DataSource</value>
    ''' <remarks></remarks>
    Public Shadows WriteOnly Property DataSource() As DataTable
        Set(ByVal value As DataTable)
            _SetData(value)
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
        Try
            MyBase.Text = ""
            MyBase.SelectedIndex = -1
            MyBase.Items.Clear()
            '
            If Not IsNothing(_SQL) AndAlso Not _SQL.Equals("") Then
                Call _SetData(Utl_RDB.FNC_GET_TBL(_SQL, 0))
            End If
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
        Dim I As Integer = 0
        '
        If DesignMode = True Then Exit Sub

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
            'Call Utility.ShowError(ex)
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
        Dim I As Integer = 0
        Dim J As Integer = 0
        '
        If DesignMode = True Then Exit Sub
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
            'Call Utility.ShowError(ex)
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

#End Region


End Class
