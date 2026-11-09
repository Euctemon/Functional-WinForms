namespace KlesliApplication

module TreeNodeMapping =

    open KlesliDatabase
    open KlesliEntities
    open System.Windows.Forms

    let tagOf (maybeNode: TreeNode | null) =
        match maybeNode with
        | null -> TagEmpty
        | node ->
            match node.Tag with
            | :? KlesliElement as element -> TagElement element
            | :? KlesliAttribute as attribute -> TagAttribute attribute
            | :? KlesliOperation as operation -> TagOperation operation
            | :? KlesliArchetype as archetype -> TagArchetype archetype
            | _ -> TagEmpty

    let elementNode (element: KlesliElement) =
        TreeNode (Text = element.Name, Tag = element)

    let attributeNode (atribute: KlesliAttribute) =
        TreeNode (Text = atribute.Name, Tag = atribute)

    let operationNode (operation: KlesliOperation) =
        TreeNode (Text = operation.Name, Tag = operation)

    let archetypeNode (archetype: KlesliArchetype) =
        TreeNode (Text = archetype.Name, Tag = archetype)

    let rec entityNode (show: ShowFilter) (context: Context) (currentId: Id<KlesliElement>) =
        match context.Elements.TryFind currentId with
        | None -> None
        | Some data ->
            let root = elementNode data.Element

            if show.HasFlag ShowFilter.ShowAttributes
            then data.Attributes
                |> List.map attributeNode
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array
            
            if show.HasFlag ShowFilter.ShowOperations
            then data.Operations
                |> List.map operationNode
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array

            if show.HasFlag ShowFilter.ShowArchetypes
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