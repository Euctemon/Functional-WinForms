namespace KlesliEntities



type KlesliNode =
    {
        Element: KlesliElement
        Attributes: KlesliAttribute list
        Operations: KlesliOperation list
        SubElements: KlesliNode list
    }

module NodeUtilities =
    
    let rec tryFindSubtree (id: int) (tree: KlesliNode) =
        if tree.Element.Id = id
        then Some tree
        else Seq.tryPick (tryFindSubtree id) tree.SubElements