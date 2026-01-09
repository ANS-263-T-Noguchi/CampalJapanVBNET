''' <summary>
''' Excel関連向け共通処理群
''' </summary>
''' <remarks></remarks>
Public Class xlCommon

	''' <summary>
	''' 演算子
	''' </summary>
	''' <remarks></remarks>
	Public Enum ENM_Operator
		等値 = 0
		以外 = 1
		超過 = 2
		未満 = 3
		以上 = 4
		以下 = 5
	End Enum

	''' <summary>
	''' 全角半角判定
	''' </summary>
	''' <param name="P_String">対象文字列</param>
	''' <param name="P_IsTwoByteCharacter">
	''' True：全角で判定
	''' False：半角で判定
	''' </param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsZenkakuHankaku _
	( _
	 ByVal P_String As String _
	 , ByVal P_IsTwoByteCharacter As Boolean _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'エンコーディング
		Dim D_Encoding As System.Text.Encoding
		'バイト数
		Dim D_ByteCount As Integer
		'長さ
		Dim D_Length As Integer

		Try

			'エンコーディングを設定
			D_Encoding = System.Text.Encoding.GetEncoding("Shift_JIS")

			'バイト数を設定
			D_ByteCount = D_Encoding.GetByteCount(P_String)

			'長さを設定
			Select Case P_IsTwoByteCharacter

				Case True
					'全角で判定する場合

					D_Length = P_String.Length * 2

				Case False
					'半角で判定する場合

					D_Length = P_String.Length

			End Select

			If D_ByteCount.Equals(D_Length) Then
				'バイト数と長さが同じ場合

				'戻り値を設定
				D_Return = True
			End If

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

	''' <summary>
	''' 文字列長さ判定
	''' </summary>
	''' <param name="P_String">対象文字列</param>
	''' <param name="P_Length">長さ</param>
	''' <param name="P_IsByteCount">
	''' True：バイト数で判定
	''' False：桁数で判定
	''' </param>
	''' <param name="P_Operator">演算子</param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsStringLength _
	( _
	 ByVal P_String As String _
	 , ByVal P_Length As Integer _
	 , ByVal P_IsByteCount As Boolean _
	 , ByVal P_Operator As ENM_Operator _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'エンコーディング
		Dim D_Encoding As System.Text.Encoding
		'長さ
		Dim D_Length As Integer

		Try

			Select Case P_IsByteCount

				Case True
					'バイト数で判定する場合

					'エンコーディングを設定
					D_Encoding = System.Text.Encoding.GetEncoding("Shift_JIS")

					'長さを設定（バイト数を設定）
					D_Length = D_Encoding.GetByteCount(P_String)

				Case False
					'桁数で判定する場合

					'長さを設定
					D_Length = P_String.Length

			End Select

			Select Case P_Operator

				Case ENM_Operator.等値

					If D_Length.Equals(P_Length) Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以外

					If Not D_Length.Equals(P_Length) Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.超過

					If D_Length.CompareTo(P_Length) > 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.未満

					If D_Length.CompareTo(P_Length) < 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以上

					If D_Length.CompareTo(P_Length) >= 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以下

					If D_Length.CompareTo(P_Length) <= 0 Then

						'戻り値を設定
						D_Return = True
					End If

			End Select

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

	''' <summary>
	''' スペース存在判定
	''' </summary>
	''' <param name="P_String">対象文字列</param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsInSpace _
	( _
	 ByVal P_String As String _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False

		Try

			If P_String.IndexOf(" ").CompareTo(0) >= 0 _
			OrElse P_String.IndexOf("　").CompareTo(0) >= 0 Then
				'空白が存在する場合

				'戻り値を設定
				D_Return = True
			End If

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

	''' <summary>
	''' 改行存在判定
	''' </summary>
	''' <param name="P_String">対象文字列</param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsInLineFeed _
	( _
	 ByVal P_String As String _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'対象文字列
		Dim D_String As String

		Try

			'Excelのセル内の改行コードは「vbLf = chr(10)」となる為、
			'Windowsの改行コード「vbCrLf = chr(13)」に置き換える。
			D_String = P_String.Replace(vbLf, vbCrLf)

			If D_String.IndexOf(System.Environment.NewLine).CompareTo(0) >= 0 Then
				'改行が存在する場合

				'戻り値を設定
				D_Return = True
			End If

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

	''' <summary>
	''' 小数点桁数判定
	''' </summary>
	''' <param name="P_Value">対象値</param>
	''' <param name="P_Length">小数点桁数</param>
	''' <param name="P_Operator">演算子</param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsDecimalPointLength _
	( _
	 ByVal P_Value As String _
	 , ByVal P_Length As Integer _
	 , ByVal P_Operator As ENM_Operator _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'小数点位置
		Dim D_Point As Integer
		'小数点桁数
		Dim D_Length As Integer

		Try

			'小数点位置を設定
			D_Point = P_Value.IndexOf(".")

			'小数点桁数を設定
			If D_Point.CompareTo(0) >= 0 Then
				'小数点が存在する場合

				D_Length = P_Value.Remove(0, D_Point + 1).Length
			Else
				'小数点が存在しない場合

				D_Length = 0
			End If

			Select Case P_Operator

				Case ENM_Operator.等値

					If D_Length.Equals(P_Length) Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以外

					If Not D_Length.Equals(P_Length) Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.超過

					If D_Length.CompareTo(P_Length) > 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.未満

					If D_Length.CompareTo(P_Length) < 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以上

					If D_Length.CompareTo(P_Length) >= 0 Then

						'戻り値を設定
						D_Return = True
					End If

				Case ENM_Operator.以下

					If D_Length.CompareTo(P_Length) <= 0 Then

						'戻り値を設定
						D_Return = True
					End If

			End Select

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

	''' <summary>
	''' 数値範囲内判定
	''' </summary>
	''' <param name="P_Value">対象値</param>
	''' <param name="P_ValueFrom">開始値</param>
	''' <param name="P_ValueTo">終了値</param>
	''' <param name="P_IsReverse">
	''' 開始値と終了値が逆の場合、開始値と終了値を逆にするかのフラグ。
	''' </param>
	''' <returns>成否</returns>
	''' <remarks></remarks>
	Public Shared Function FNC_IsNumericRange _
	( _
	 ByVal P_Value As Decimal _
	 , ByVal P_ValueFrom As Decimal _
	 , ByVal P_ValueTo As Decimal _
	 , ByVal P_IsReverse As Boolean _
	) _
	As Boolean

		'戻り値
		Dim D_Return As Boolean = False
		'開始値
		Dim D_ValueFrom As Decimal
		'終了値
		Dim D_ValueTo As Decimal

		Try

			'開始値を設定
			D_ValueFrom = P_ValueFrom
			'終了値を設定
			D_ValueTo = P_ValueTo

			If P_IsReverse Then
				'開始値と終了値のチェックが有効の場合

				If P_ValueFrom.CompareTo(P_ValueTo) > 0 Then
					'開始値 > 終了値の場合

					'開始値を設定
					D_ValueFrom = P_ValueTo
					'終了値を設定
					D_ValueTo = P_ValueFrom
				End If
			End If

			If P_Value.CompareTo(D_ValueFrom) >= 0 _
			AndAlso P_Value.CompareTo(D_ValueTo) <= 0 Then

				'戻り値を設定
				D_Return = True
			End If

		Catch ex As Exception
			Throw ex

		Finally

		End Try

		'戻り値を返す
		Return D_Return

	End Function

End Class
