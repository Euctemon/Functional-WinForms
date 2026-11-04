namespace KlesliApplication

[<System.Flags>]
type Show =
    | ShowAttributes = 1
    | ShowOperations = 2
    | ShowArchetypes = 4

module Nodes =

    open KlesliDatabase
    open KlesliEntities
    open System.Windows.Forms

    let elementNode (klesliElement: KlesliElement) =
        TreeNode (Text = klesliElement.Name, Tag = klesliElement)

    let attributeNode (klesliAtribute: KlesliAttribute) =
        TreeNode (Text = klesliAtribute.Name, Tag = klesliAtribute)

    let operationNode (klesliOperation: KlesliOperation) =
        TreeNode (Text = klesliOperation.Name, Tag = klesliOperation)

    let archetypeNode (klesliArchetype: KlesliArchetype) =
        TreeNode (Text = klesliArchetype.Name, Tag = klesliArchetype)

    let rec entityNode (show: Show) (context: Context) (currentId: Id<KlesliElement>) =
        match context.Elements.TryFind currentId with
        | None -> None
        | Some data ->
            let root = elementNode data.Element

            if show.HasFlag Show.ShowAttributes
            then data.Attributes
                |> List.map attributeNode
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array
            
            if show.HasFlag Show.ShowOperations
            then data.Operations
                |> List.map operationNode
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array

            if show.HasFlag Show.ShowArchetypes
            then data.Archetype
                |> Option.map archetypeNode
                |> Option.iter (root.Nodes.Add >> ignore)

            match context.Children.TryFind currentId with
            | None -> ()
            | Some children ->
                children
                |> List.choose (entityNode show context)
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array
       
            Some root