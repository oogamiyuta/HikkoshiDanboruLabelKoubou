Imports System.Collections.Generic

' 製品固有の表示名・項目名・デモデータ(ダミーのみ)。
Public Module ProductInfo
    Public Const AppTitle As String = "引っ越し段ボールラベル工房"
    Public Const Tagline As String = "段ボールにQRラベルを貼るだけ。スマホで読めば中身と運び先がすぐ分かります"
    Public Const CodePrefix As String = "BOX"
    Public Const TitleLabel As String = "箱の名前"
    Public Const CategoryLabel As String = "運び先の部屋"
    Public Const DetailLabel As String = "中身"
    Public Const NoteLabel As String = "メモ"
    Public Const FlagLabel As String = "割れ物・取扱注意"

    Public ReadOnly CategorySuggestions As List(Of String) = New List(Of String) From {"リビング", "キッチン", "寝室", "洗面所", "玄関", "書斎", "子供部屋"}

    Public Function DemoItems() As List(Of LabelItem)
        Return New List(Of LabelItem) From {
            New LabelItem With {.Code = "BOX-001", .Title = "キッチン用品1", .Category = "キッチン", .Detail = "食器・鍋・調理器具", .Note = "重いので下に置く", .Flag = True},
            New LabelItem With {.Code = "BOX-002", .Title = "本・書類", .Category = "書斎", .Detail = "文庫本・ファイル", .Note = "", .Flag = False},
            New LabelItem With {.Code = "BOX-003", .Title = "寝具", .Category = "寝室", .Detail = "布団カバー・枕", .Note = "", .Flag = False},
            New LabelItem With {.Code = "BOX-004", .Title = "洗面用品", .Category = "洗面所", .Detail = "タオル・洗剤(未開封)", .Note = "液漏れ注意", .Flag = True}
        }
    End Function
End Module
