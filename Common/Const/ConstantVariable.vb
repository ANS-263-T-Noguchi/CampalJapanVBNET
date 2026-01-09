Imports System.Drawing

'****************************************************************************************************
'*
'* Summary         : constant variables
'*
'* Create Date     : 
'* Author          : 
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************

''' <summary>
''' constant variables
''' </summary>
''' <remarks></remarks>
Public Class ConstantVariable

    ''' <summary>
    ''' back color for form
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly FormBackColor As Color = Color.FromArgb(CType(250, Byte), CType(250, Byte), CType(250, Byte))

    ''' <summary>
    ''' fore color for form
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly FormForeColor As Color = SystemColors.WindowText
    'Public Shared ReadOnly FormForeColor As Color = Color.FromArgb(CType(90, Byte), CType(90, Byte), CType(90, Byte))

    ''' <summary>
    ''' back color for Lable
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly LabelForeColor As Color = Color.FromArgb(CType(241, Byte), CType(212, Byte), CType(175, Byte))

    ''' <summary>
    ''' back color for headser
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly HeaderBackColor As Color = Color.FromArgb(CType(202, Byte), CType(227, Byte), CType(192, Byte)) ' 192 / 255 / 192 <-> 100 / 150 / 50
    'Public Shared ReadOnly HeaderBackColor As Color = Color.FromArgb(CType(156, Byte), CType(168, Byte), CType(210, Byte)) ' 192 / 255 / 192 <-> 100 / 150 / 50

    ''' <summary>
    ''' fore color for headser
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly HeaderForeColor As Color = Color.FromArgb(CType(0, Byte), CType(0, Byte), CType(0, Byte)) ' 0 / 0 / 0 <-> 250 / 250 / 250
    'Public Shared ReadOnly HeaderForeColor As Color = Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(255, Byte)) ' 0 / 0 / 0 <-> 250 / 250 / 250

    ''' <summary>
    ''' back color for function keys
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly FunctionBackColor As Color = Color.FromArgb(CType(39, Byte), CType(89, Byte), CType(59, Byte)) ' 192 / 255 / 192 <-> 100 / 150 / 50

    ''' <summary>
    ''' fore color for function keys
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly FunctionForeColor As Color = Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(255, Byte)) ' 0 / 0 / 0 <-> 250 / 250 / 250

    ''' <summary>
    ''' color for got focus
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ObjectGotFocus As Color = Color.FromArgb(CType(220, Byte), CType(250, Byte), CType(250, Byte))

    ''' <summary>
    ''' color for lost focus
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ObjectLostFocus As Color = Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(255, Byte))

    ''' <summary>
    ''' color for got focus (Button)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ButtonGotFocus As Color = Color.FromArgb(CType(192, Byte), CType(255, Byte), CType(255, Byte))
    'Public Shared ReadOnly ButtonGotFocus As Color = Color.FromArgb(CType(220, Byte), CType(250, Byte), CType(250, Byte))

    ''' <summary>
    ''' color for lost focus (Button)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ButtonLostFocus As Color = SystemColors.Control
    'Public Shared ReadOnly ButtonLostFocus As Color = Color.FromArgb(CType(240, Byte), CType(240, Byte), CType(240, Byte))

    ''' <summary>
    '''  color for got focus(textbox)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TextBoxGotFocus As Color = Color.FromArgb(CType(230, Byte), CType(213, Byte), CType(215, Byte))

    ''' <summary>
    '''  color for lost focus(textbox)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TextBoxLostFocus As Color = SystemColors.Window

    ''' <summary>
    ''' color for error
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ObjectError As Color = Color.FromArgb(CType(250, Byte), CType(220, Byte), CType(220, Byte))

    ''' <summary>
    ''' color for disable
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly ObjectDisabled As Color = SystemColors.Info
    'Public Shared ReadOnly ObjectDisabled As Color = Color.FromArgb(CType(180, Byte), CType(180, Byte), CType(180, Byte))

    ''' <summary>
    ''' color for got focus (Panel)
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly PanleGotFocus As Color = Color.FromArgb(CType(230, Byte), CType(230, Byte), CType(230, Byte))

    ''' <summary>
    ''' back color for table
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableBackColor As Color = Color.FromArgb(CType(230, Byte), CType(230, Byte), CType(230, Byte))

    ''' <summary>
    ''' back color for table MouseOver
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableMouseOverColor As Color = Color.FromArgb(CType(159, Byte), CType(214, Byte), CType(210, Byte))

    ''' <summary>
    ''' back color for table row
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableRowColor As Color = Color.FromArgb(CType(250, Byte), CType(250, Byte), CType(250, Byte))

    ''' <summary>
    ''' back color for table odd row
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableOddRowColor As Color = Color.FromArgb(CType(202, Byte), CType(227, Byte), CType(191, Byte))
    'Public Shared ReadOnly TableOddRowColor As Color = Color.FromArgb(CType(240, Byte), CType(250, Byte), CType(240, Byte))

    ''' <summary>
    ''' text font
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TextFont As Font = New Font("ＭＳ ゴシック", 9)

    ''' <summary>
    ''' back color for auto complete
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly AutoCompleteBackColor As Color = Color.FromArgb(CType(255, Byte), CType(255, Byte), CType(255, Byte))

    ''' <summary>
    ''' fore color for auto complete
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly AutoCompleteForeColor As Color = Color.FromArgb(CType(250, Byte), CType(0, Byte), CType(0, Byte))

    ''' <summary>
    ''' table odd color
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableOddColor As Color = Color.GhostWhite

    ''' <summary>
    ''' table even color
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ReadOnly TableEvenColor As Color = Color.LightCyan


End Class
