namespace KlesliApplication
    
[<System.Flags>]
type ShowEnum =
    | ShowAttributes = 1
    | ShowOperations = 2

module Nodes =

    open KlesliEntities
    open System.Windows.Forms

    let elementTreeNode (klesliElement: KlesliElement) =
        TreeNode (Text = klesliElement.Name, Tag = klesliElement)

    let attributeTreeNode (klesliAtribute: KlesliAttribute) =
        TreeNode (Text = klesliAtribute.Name, Tag = klesliAtribute)

    let operationTreeNode (klesliOperation: KlesliOperation) =
        TreeNode (Text = klesliOperation.Name, Tag = klesliOperation)

    let rec entityTreeNode (show: ShowEnum) ({Element = elem ; Attributes = ats; Operations = ops; SubElements = subs}: KlesliNode) =
        let root = elementTreeNode elem

        if show.HasFlag ShowEnum.ShowAttributes
        then ats
            |> List.map attributeTreeNode
            |> List.toArray
            |> fun x -> root.Nodes.AddRange x

        if show.HasFlag ShowEnum.ShowOperations
        then ops
            |> List.map operationTreeNode
            |> List.toArray
            |> fun x -> root.Nodes.AddRange x

        subs
        |> List.map (entityTreeNode show)
        |> List.toArray
        |> fun x -> root.Nodes.AddRange x

        root
