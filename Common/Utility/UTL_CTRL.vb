''' <summary>
''' コントロール制御用クラス
''' </summary>
''' <remarks></remarks>
Public Class UTL_CTL
    ''' <summary>
    ''' ファンクションキーの設定
    ''' </summary>
    ''' <param name="fnckey">設定するファンクションキー</param>
    ''' <param name="FNCTEXTARR">設定する文字列</param>
    ''' <remarks></remarks>
    Public Shared Sub SUB_SET_FNC(fnckey As GrapeCity.Win.Bars.GcClassicFunctionKey, FNCTEXTARR As String())
        '
        Try
            Dim L_IDX As Integer = 0
            For Each L_ITM As String In FNCTEXTARR
                fnckey.KeySets(0).Item(L_IDX).Enabled = False
                fnckey.KeySets(0).Item(L_IDX).Text = ""
                If Not L_ITM Is Nothing Then
                    If L_ITM <> "" Then
                        fnckey.KeySets(0).Item(L_IDX).Enabled = True
                        fnckey.KeySets(0).Item(L_IDX).Text = L_ITM
                    End If
                End If
                L_IDX += 1
            Next

            '
        Catch ex As Exception
            '
        End Try
        '
    End Sub

    ''' <summary>
    ''' ファンクションキーの設定（個別）
    ''' </summary>
    ''' <param name="fnckey">設定するファンクションキー</param>
    ''' <param name="FNCNO">設定するファンクションナンバー</param>
    ''' <param name="FNCTEXTARR">設定する文字列</param>
    ''' <remarks>
    '''     2016.02.02 ADD
    ''' </remarks>
    Public Shared Sub SUB_SET_FNC(fnckey As GrapeCity.Win.Bars.GcClassicFunctionKey, FNCNO As Integer, FNCTEXTARR As String)
        '
        Try
            Dim D_KEY_IDX As Integer
            D_KEY_IDX = FNCNO - 1
            '
            fnckey.KeySets(0).Item(D_KEY_IDX).Enabled = False
            fnckey.KeySets(0).Item(D_KEY_IDX).Text = ""
            If Not FNCTEXTARR Is Nothing Then
                If FNCTEXTARR <> "" Then
                    fnckey.KeySets(0).Item(D_KEY_IDX).Enabled = True
                    fnckey.KeySets(0).Item(D_KEY_IDX).Text = FNCTEXTARR
                End If
            End If
            '
        Catch ex As Exception
            '
        End Try
        '
    End Sub


End Class
