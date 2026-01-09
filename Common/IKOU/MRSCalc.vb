Imports GrapeCity.Win.MultiRow

Public Class SumCR ' 貸方
    Implements ICalculation

    Public Function Calculate(ByVal context As GrapeCity.Win.MultiRow.CalculationContext) As Object Implements GrapeCity.Win.MultiRow.ICalculation.Calculate
        ' 表示されている行の合計の算出 
        Dim sumValue As Decimal = 0
        Dim count As Integer = context.GcMultiRow.RowCount
        For i As Integer = 0 To count - 1
            If context.GcMultiRow.Rows(i).Visible Then
                Dim temp As Decimal = 0
                Dim val As Decimal = 0

                Decimal.TryParse(String.Concat(context.GcMultiRow(i, "TXT_CRKBN").Value), temp)
                If temp = Common.SystemResources.Constant.CRKBN_KASI Then
                    Decimal.TryParse(String.Concat(context.GcMultiRow(i, "Col_KINGAKU").Value), val)
                    sumValue += val
                End If

            End If
        Next

        ' 戻り値の設定 
        Return sumValue
    End Function

    Public Function Clone() As Object Implements System.ICloneable.Clone
        Return New SumCR()
    End Function
End Class
Public Class SumDR ' 借方
    Implements ICalculation

    Public Function Calculate(ByVal context As GrapeCity.Win.MultiRow.CalculationContext) As Object Implements GrapeCity.Win.MultiRow.ICalculation.Calculate
        ' 表示されている行の合計の算出 
        Dim sumValue As Decimal = 0
        Dim count As Integer = context.GcMultiRow.RowCount
        For i As Integer = 0 To count - 1
            If context.GcMultiRow.Rows(i).Visible Then
                Dim temp As Decimal = 0
                Dim val As Decimal = 0

                Decimal.TryParse(String.Concat(context.GcMultiRow(i, "TXT_CRKBN").Value), temp)
                If temp = Common.SystemResources.Constant.CRKBN_KARI Then
                    Decimal.TryParse(String.Concat(context.GcMultiRow(i, "Col_KINGAKU").Value), val)
                    sumValue += val
                End If

            End If
        Next

        ' 戻り値の設定 
        Return sumValue
    End Function

    Public Function Clone() As Object Implements System.ICloneable.Clone
        Return New SumDR()
    End Function
End Class
