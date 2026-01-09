''' <summary>
''' ユーザ権限区分インターフェース
''' </summary>
''' <remarks></remarks>
Public Interface intKenKbn
    ''' <summary>
    ''' 使用権限
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Property USE_FLG As Boolean
    ''' <summary>
    ''' 追加権限
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Property ADD_FLG As Boolean
    ''' <summary>
    ''' 削除権限
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Property DEL_FLG As Boolean
    ''' <summary>
    ''' 参照権限
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Property INQ_FLG As Boolean

End Interface
