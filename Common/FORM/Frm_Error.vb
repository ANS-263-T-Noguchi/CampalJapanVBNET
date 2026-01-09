Imports System.Windows.Forms
Imports System.Drawing

'****************************************************************************************************
'*
'* Summary         : error detail
'*
'* Create Date     : 2015/08/10
'* Author          : D. Sou
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************

''' <summary>
''' error detail
''' </summary>
''' <remarks></remarks>
Public Class Frm_Error


#Region "Member Variable"

    ''' <summary>
    ''' error content
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_ErrorContent As Object() = Nothing

    ''' <summary>
    ''' error message
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_ErrorMessage As String() = Nothing

    ''' <summary>
    ''' location of parent form
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_Location As Point = Nothing

    ''' <summary>
    ''' size of parent form
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_Size As Size = Nothing

#End Region


#Region "Property"



#End Region


#Region "Constructor"

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        '
    End Sub

    ''' <summary>
    ''' constructor
    ''' </summary>
    ''' <param name="ErrorContent">error content</param>
    ''' <param name="ErrorMessage">error message</param>
    ''' <param name="Location">location of parent form</param>
    ''' <param name="Size">size of parent form</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal ErrorContent As Object(), ByVal ErrorMessage As String(), ByVal Location As Point, ByVal Size As Size)
        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        '
        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        '
        P_ErrorContent = ErrorContent
        P_ErrorMessage = ErrorMessage
        P_Location = Location
        P_Size = Size
    End Sub

#End Region


#Region "Event Code"

    Private Sub Form_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Call Initialize()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    Private Sub Form_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            If e.KeyCode.Equals(Keys.Escape) OrElse e.KeyCode.Equals(Keys.F12) Then
                Me.Dispose()
            End If
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


#Region "Processing Code"

    ''' <summary>
    ''' initialize
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Initialize()
        Me.Location = New Point(P_Location.X + (P_Size.Width - Me.Width()), P_Location.Y + SystemInformation.CaptionHeight)
        '
        Call CreateListView()
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' create ListView
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CreateListView()
        Dim D_BackgroundColor As Color() = Nothing
        Dim D_ColumnHeader As ColumnHeader() = Nothing
        Dim D_Detail As ListViewItem() = Nothing
        Dim I As Integer = 0
        '
        Try
            LST_ErrorList.BeginUpdate()
            LST_ErrorList.Visible = False
            LST_ErrorList.Clear()
            '
            If IsNothing(P_ErrorContent) OrElse IsNothing(P_ErrorMessage) Then
                Me.Close()
            End If
            '
            ReDim D_BackgroundColor(1)
            D_BackgroundColor(0) = ConstantVariable.TableOddColor
            D_BackgroundColor(1) = ConstantVariable.TableEvenColor
            '
            ReDim D_ColumnHeader(1)
            D_ColumnHeader(0) = New ColumnHeader()
            D_ColumnHeader(0).Text = "項目"
            D_ColumnHeader(0).TextAlign = HorizontalAlignment.Left
            D_ColumnHeader(0).Width = 150
            D_ColumnHeader(1) = New ColumnHeader()
            D_ColumnHeader(1).Text = "エラー内容"
            D_ColumnHeader(1).Width = 329
            D_ColumnHeader(1).TextAlign = HorizontalAlignment.Left
            '
            ReDim D_Detail(P_ErrorContent.GetUpperBound(0))
            For I = 0 To P_ErrorContent.GetUpperBound(0) Step 1
                If P_ErrorMessage(I).Equals("") Then
                    Continue For
                End If
                '
                D_Detail(I) = New ListViewItem(New String() {P_ErrorContent(I), P_ErrorMessage(I)})
            Next I
            '
            LST_ErrorList.Columns.AddRange(D_ColumnHeader)
            LST_ErrorList.Items.AddRange(D_Detail)
            '
            ' background color
            For I = 0 To LST_ErrorList.Items.Count - 1 Step 1
                LST_ErrorList.Items(I).BackColor = D_BackgroundColor(I Mod 2)
            Next I
            '
            LST_ErrorList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)
            '
        Catch ex As Exception
            '
        Finally
            LST_ErrorList.EndUpdate()
            LST_ErrorList.Visible = True
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region


End Class