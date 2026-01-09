Namespace SystemResources

    Public Structure Constant
        ' ########################################################################
        ' ###   データ処理用定数
        ' ########################################################################

        ' ###   問い合わせの結果を格納するデータセット内のテーブル
        Public Const ResultTable As String = "ResultTable"

        ' ###   プログラムで表示するシステム情報を格納するデータセット内のテーブル
        Public Const SystemInfo As String = "SystemInfo"
        Public Const SectionName As String = "SectionName"    ' * 部課名
        Public Const UserName As String = "UserName"          ' * ユーザー名称
        Public Const Today As String = "Today"                ' * システム日付"
        Public Const ProgramTitle As String = "ProgramTitle"  ' * プログラムタイトル

        ' ### 固定値
        Public Const CRKBN_KARI As Integer = 1  ' 借方
        Public Const CRKBN_KASI As Integer = 2  ' 貸方
        '勘定区分
        Public Const KANKBN_SIKIN As Integer = 1 '資金 
        Public Const KANKBN_BANK As Integer = 2 '銀行 
        Public Const KANKBN_SOKAN As Integer = 3 '総勘 
        '共済加入区分
        Public Const KYOSAICD_Y As Integer = 1 '加入
        Public Const KYOSAICD_N As Integer = 2 '未加入
        '繰越区分
        Public Const KRKS_Y As Integer = 1 'する
        Public Const KRKS_N As Integer = 2  'しない
        '計上区分
        Public Const KEIJYO_KEIJYO As Integer = 1  '経常
        Public Const KEIJYO_SINKI As Integer = 2  '新規
        Public Const KEIJYO_RINJI As Integer = 3  '経常
        '現金・振込区分
        Public Const GFKBN_FRKM As Integer = 1  '振込み
        Public Const GFKBN_GNKN As Integer = 2   '現金
        '入力区分
        Public Const INKBN_Y As Integer = 1  '入力可
        Public Const INKBN_N As Integer = 2  '入力不可
        '大中小区分 
        Public Const LMKBN_DAI As Integer = 1   '大科目
        Public Const LMKBN_CYU As Integer = 2   '中科目
        Public Const LMKBN_SYO As Integer = 3   '小科目
        Public Const LMKBN_S As Integer = 4   '細科目
        Public Const LMKBN_SS As Integer = 5   '細細科目
        '預金種別
        Public Const SYUBETU_FUTSU As Integer = 1   '普通預金
        Public Const SYUBETU_TOZA As Integer = 2   '当座預金
        Public Const SYUBETU_SONOTA As Integer = 3   '当座預金
        '収支区分
        Public Const SYUSIKBN_SYU As Integer = 1  '収入
        Public Const SYUSIKBN_SHR As Integer = 2  '支払
        '確定フラグ
        Public Const KAKFLG_N As Integer = 0  '未確定
        Public Const KAKFLG_Y As Integer = 1  '確定
        'レコード区分
        Public Const RECKBN_SYU As Integer = 10  '収入
        Public Const RECKBN_SHR As Integer = 11  '支払
        Public Const RECKBN_KMFR As Integer = 15  '科目振替
        Public Const RECKBN_YKFR As Integer = 16  '預金振替
        Public Const RECKBN_SHSS As Integer = 17  '消費収支
        Public Const RECKBN_HJSS As Integer = 18  '補助修正
        Public Const RECKBN_YOSAN As Integer = 20  '予算
        Public Const RECKBN_KYUYO As Integer = 24  '給与
        '更新フラグ
        Public Const UPDFLG_N As Integer = 0  '未更新
        Public Const UPDFLG_Y As Integer = 1  '更新
        '共済区分
        Public Const KYOSAIKBN_SHI As Integer = 1  '私共済
        Public Const KYOSAIKBN_KSHEN As Integer = 2  '共済返済
        Public Const KYOSAIKBN_DCS As Integer = 3  'ＤＣＳ
        Public Const KYOSAIKBN_JINKENHI As Integer = 4  '共済返済
        '明細作成
        Public Const HAKKO_Y As Integer = 0  '発行する
        Public Const HAKKO_N As Integer = 1  '発行しない

        Public version As Integer
    End Structure
End Namespace
