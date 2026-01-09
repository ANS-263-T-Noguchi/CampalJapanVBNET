'****************************************************************************************************
'*
'* Summary         : 在庫棚卸表
'*
'* Create Date     : 2016/07/29
'* Author          : M.Togashi
'*
'* Last Update     :
'* Updater         :
'* Updated Contents:
'*
'****************************************************************************************************
'****************************************************************************************************
'* Imports
'****************************************************************************************************
Imports DataDynamics.ActiveReports
Imports GrapeCity.ActiveReports.Document.Section.Document
Imports GrapeCity.ActiveReports
Imports GrapeCity.ActiveReports.Document
Imports Common
'****************************************************************************************************
''' <summary>
''' 在庫棚卸表
''' </summary>
''' <remarks></remarks>
Public Class rpt_CS_TN001_R02

#Region "Member Const"


#End Region

#Region "Member Variable"

    
#End Region

#Region "Constructor"

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Private Sub rpt_CC_JU001_R01_DataInitialize(sender As Object, e As EventArgs) Handles Me.DataInitialize
        Try
            TXT_output_date.Value = Now.ToString("yyyy/MM/dd HH:mm:ss")
            TXT_outputUser.Value = Utl_COM.C_USR_NAM
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub

#End Region

#Region "Event Code (Common)"

#End Region

#Region "Format"

    Private Sub Detail_Format(sender As Object, e As EventArgs) Handles Detail.Format
        Try
            '--------------------------------------------------------------------------------------------------------------------
            ' ブックマークの追加
            '--------------------------------------------------------------------------------------------------------------------
            Me.Detail.AddBookmark(Me.TXT_page_title.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & Me.LBL_H_INVENTORY_NO.Text & Space(1) & _
                                  Me.TXT_H_STOCK_BACD.Text & Space(1) & Me.TXT_H_STOCK_BACD_NAME.Text)
            Me.Detail.AddBookmark(Me.TXT_page_title.Text & "\" & Me.LBL_H_INVENTORY_NO.Text & Space(1) & _
                                  Me.TXT_H_STOCK_BACD.Text & Space(1) & Me.TXT_H_STOCK_BACD_NAME.Text & "\" & _
                                  Me.TXT_HINCD.Text & Me.TXT_SIZE.Text & Me.TXT_COLOR.Text & Space(1) & _
                                  Me.TXT_HIN_NAME.Text & Space(1) & Me.TXT_SIZE_NAME.Text & Space(1) & Me.TXT_COLOR_NAME.Text)
            ''--------------------------------------------------------------------------------------------------------------------
        Catch ex As Exception
            Utl_COM.FNC_ERR_RTN(ex)
        End Try
    End Sub
  
#End Region
End Class
