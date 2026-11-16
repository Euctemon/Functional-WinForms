namespace KlesliApplication

module TreeNodeMapping =

    open KlesliDatabase
    open KlesliEntities
    open System.Windows.Forms
    open System.Linq

    let tagOf (maybeNode: TreeNode | null) =
        match maybeNode with
        | null -> EmptyTag
        | node ->
            match node.Tag with
            | :? KlesliElement as element -> ElementTag (Tree.elementId element)
            | :? KlesliAttribute as attribute -> AttributeTag (Tree.attributeId attribute)
            | :? KlesliOperation as operation -> OperationTag (Tree.operationId operation)
            | :? KlesliArchetype as archetype -> ArchetypeTag (Tree.archetypeId archetype)
            | _ -> EmptyTag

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
        | Some element ->
            let root = elementNode element

            match context.Bindings.TryFind currentId with
            | None -> ()
            | Some bindings ->
                if show.HasFlag ShowFilter.ShowAttributes
                then bindings.Attributes
                     |> List.choose context.Attributes.TryFind
                     |> List.map attributeNode
                     |> List.toArray
                     |> fun array -> root.Nodes.AddRange array
                     
                if show.HasFlag ShowFilter.ShowOperations
                then bindings.Operations
                     |> List.choose context.Operations.TryFind
                     |> List.map operationNode
                     |> List.toArray
                     |> fun array -> root.Nodes.AddRange array

                if show.HasFlag ShowFilter.ShowArchetypes
                then bindings.Archetype
                     |> Option.bind context.Archetypes.TryFind
                     |> Option.map archetypeNode
                     |> Option.iter (root.Nodes.Add >> ignore)

                bindings.Children
                |> List.choose (entityNode show context)
                |> List.toArray
                |> fun array -> root.Nodes.AddRange array
       
            Some root