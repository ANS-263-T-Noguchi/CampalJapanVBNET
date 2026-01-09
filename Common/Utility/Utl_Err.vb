Imports System.Windows.Forms

'****************************************************************************************************
'*
'* Summary         : 画面エラー処理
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
Public Class Utl_Err


#Region "Member Variable"

    ''' <summary>
    ''' error control
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_ErrorControl As Object() = Nothing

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
    ''' error detail form
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared P_Form As Frm_Error = Nothing

#End Region


#Region "Method"

    ''' <summary>
    ''' error color initialize
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared Sub FNC_FID_INT()
        Try
            Erase P_ErrorControl, P_ErrorContent, P_ErrorMessage
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error control add
    ''' </summary>
    ''' <param name="Control">error control</param>
    ''' <param name="Label">GcLabel of error content name</param>
    ''' <param name="Message">error message</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_ERR_ADD(ByVal Control As Object, ByVal Label As GrapeCity.Win.Buttons.GcLabel, ByVal Message As String)
        Dim D_Content As String = ""
        '
        If Not IsNothing(Label) Then
            D_Content = Label.Text()
        End If
        '
        Call ErrorControlAdd(Control, D_Content, Message)
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error control add
    ''' </summary>
    ''' <param name="Control">error control</param>
    ''' <param name="Content">error contents name</param>
    ''' <param name="Message">error message</param>
    ''' <remarks></remarks>
    Public Shared Sub ErrorControlAdd(ByVal Control As Object, ByVal Content As String, ByVal Message As String)
        Try
            If Message.Equals("") Then
                GoTo EXIT_SUB
            End If
            '
            If IsNothing(P_ErrorControl) Then
                ReDim P_ErrorControl(0)
                ReDim P_ErrorContent(0)
                ReDim P_ErrorMessage(0)
            Else
                ReDim Preserve P_ErrorControl(P_ErrorControl.GetUpperBound(0) + 1)
                ReDim Preserve P_ErrorContent(P_ErrorContent.GetUpperBound(0) + 1)
                ReDim Preserve P_ErrorMessage(P_ErrorMessage.GetUpperBound(0) + 1)
            End If
            '
            P_ErrorControl(P_ErrorControl.GetUpperBound(0)) = Control
            Select Case TypeName(Control)
                Case "CheckBoxCell", "SummaryCell", "GcComboBoxCell", "GcDateTimeCell", "GcMaskCell", "GcNumberCell", "GcProgressBarCell", "GcTextBoxCell", "GcBarCodeCell"
                    Content &= "(" & (Control.RowIndex + 1).ToString() & "行目)"
            End Select
            P_ErrorContent(P_ErrorContent.GetUpperBound(0)) = Content
            P_ErrorMessage(P_ErrorMessage.GetUpperBound(0)) = Message
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' show error
    ''' </summary>
    ''' <param name="Parent">parent form</param>
    ''' <remarks></remarks>
    Public Shared Sub FNC_SHW_ERR(ByVal Parent As Form)
        Dim D_Focus As Object = Nothing
        Dim I As Integer = 0
        '
        Try
            If Not IsNothing(P_Form) Then
                P_Form.Hide()
                P_Form.Dispose()
                P_Form = Nothing
            End If
            '
            If IsNothing(P_ErrorControl) OrElse P_ErrorControl.Count.Equals(0) Then
                GoTo EXIT_SUB
            End If
            '
            For I = 0 To P_ErrorControl.GetUpperBound(0) Step 1
                Call _ErrorColorSet(P_ErrorControl(I))
            Next I
            '
            For I = 0 To P_ErrorControl.GetUpperBound(0) Step 1
                Select Case TypeName(P_ErrorControl(I))
                    Case "CheckBoxCell", "SummaryCell", "GcComboBoxCell", "GcDateTimeCell", "GcMaskCell", "GcNumberCell", "GcProgressBarCell", "GcTextBoxCell", "GcBarCodeCell"
						'
						If IsNothing(D_Focus) AndAlso Not IsNothing(P_ErrorControl(I)) Then
							With DirectCast(P_ErrorControl(I), GrapeCity.Win.MultiRow.Cell)
								.GcMultiRow.CurrentCellPosition = New GrapeCity.Win.MultiRow.CellPosition(.RowIndex, .CellIndex)
								.GcMultiRow.Focus()
							End With
							Exit For
						End If
                    Case Else
                        If IsNothing(D_Focus) AndAlso Not IsNothing(P_ErrorControl(I)) Then
                            P_ErrorControl(I).Focus()
                            Exit For
                        End If
                End Select
            Next I
            '
            P_Form = New Frm_Error(P_ErrorContent, P_ErrorMessage, Parent.Location, Parent.Size)
            P_Form.ShowDialog()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error color set
    ''' </summary>
    ''' <param name="Target">target Control</param>
    ''' <remarks></remarks>
    Private Shared Sub _ErrorColorSet(ByRef Target As Object)
        Try
            Select Case TypeName(Target)
                Case "CheckBox", "RadioButton", "GcCheckBox", "GcRadioButton"
                    Target.BackColor = ConstantVariable.ObjectError
                Case "ComboBox", "NumberReference", "TextReference", "ThumbnailBox", "CalenderDate", "CalendarYearMonth", "TimePicker"
                    Call _ErrorBackColorSet(Target, False)
                Case "GcComboBox", "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox", "GcDate", "GcDateTime", "GcTime", "MaskedTextBox", "GcMask", "NumericUpDown", "GcNumber", "TextBox", "GcTextBox"
                    Call _ErrorBackColorSet(Target, True)
                Case "CheckBoxCell", "SummaryCell", "GcComboBoxCell", "GcDateTimeCell", "GcMaskCell", "GcNumberCell", "GcProgressBarCell", "GcTextBoxCell", "GcBarCodeCell"
                    If Target.Enabled AndAlso Not Target.ReadOnly Then
                        Target.Style.BackColor = ConstantVariable.ObjectError
                    Else
                        Target.Style.DisabledBackColor = ConstantVariable.ObjectError
                    End If
            End Select
            '
        Catch ex As Exception
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error BackColor set
    ''' </summary>
    ''' <param name="Target">Object</param>
    ''' <param name="Flag">True: Target has readonly propaty / False: Target does not have readonly propaty</param>
    ''' <remarks></remarks>
    Private Shared Sub _ErrorBackColorSet(ByRef Target As Object, ByVal Flag As Boolean)
        If Flag Then
            If Not Target.ReadOnly AndAlso Target.Enabled Then
                Target.BackColor = ConstantVariable.ObjectError
            Else
                Target.DisabledBackColor = ConstantVariable.ObjectError
            End If
        Else
            Target.BackColor = ConstantVariable.ObjectError
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error control clear
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared Sub FNC_ERR_INT()
        Dim I As Integer = 0
        '
        Try
            If IsNothing(P_ErrorControl) OrElse P_ErrorControl.Count.Equals(0) Then
                GoTo EXIT_SUB
            End If
            '
            For I = 0 To P_ErrorControl.GetUpperBound(0) Step 1
                Call _ErrorColorClear(P_ErrorControl(I))
            Next I
            '
            Call FNC_FID_INT()
            '
        Catch ex As Exception
            Call Utl_COM.FNC_ERR_RTN(ex)
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error color clear
    ''' </summary>
    ''' <param name="Target">target Control</param>
    ''' <remarks></remarks>
    Private Shared Sub _ErrorColorClear(ByRef Target As Object)
        Try
            Select Case TypeName(Target)
                Case "CheckBox", "RadioButton", "GcCheckBox", "GcRadioButton"
                    Target.BackColor = System.Drawing.Color.Transparent
                Case "ComboBox", "NumberReference", "TextReference", "ThumbnailBox", "CalenderDate", "CalendarYearMonth", "TimePicker"
                    Call _ErrorBackColorClear(Target, False)
                Case "GcComboBox", "CustomComboBox", "LibraryComboBox", "MultiColumnComboBox", "GcDate", "GcDateTime", "GcTime", "MaskedTextBox", "GcMask", "NumericUpDown", "GcNumber", "TextBox", "GcTextBox"
                    Call _ErrorBackColorClear(Target, True)
                Case "CheckBoxCell", "SummaryCell", "GcComboBoxCell", "GcDateTimeCell", "GcMaskCell", "GcNumberCell", "GcProgressBarCell", "GcTextBoxCell", "GcBarCodeCell"
                    If Target.Enabled AndAlso Not Target.ReadOnly Then
                        Target.Style.BackColor = Nothing
                    Else
                        Target.Style.DisabledBackColor = Nothing
                    End If
            End Select
            '
        Catch ex As Exception
            '
        End Try
        '
EXIT_SUB:
        Exit Sub
    End Sub

    ''' <summary>
    ''' error BackColor clear
    ''' </summary>
    ''' <param name="Target">Object</param>
    ''' <param name="Flag">True: Target has readonly propaty / False: Target does not have readonly propaty</param>
    ''' <remarks></remarks>
    Private Shared Sub _ErrorBackColorClear(ByRef Target As Object, ByVal Flag As Boolean)
        If Flag Then
            If Not Target.ReadOnly AndAlso Target.Enabled Then
                Target.BackColor = ConstantVariable.ObjectLostFocus
            Else
                Target.BackColor = ConstantVariable.ObjectDisabled
            End If
        Else
            If Target.Enabled Then
                Target.BackColor = ConstantVariable.ObjectLostFocus
            Else
                Target.BackColor = ConstantVariable.ObjectDisabled
            End If
        End If
        '
EXIT_SUB:
        Exit Sub
    End Sub

#End Region

End Class
