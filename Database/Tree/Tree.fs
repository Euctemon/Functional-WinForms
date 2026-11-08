namespace KlesliDatabase

open KlesliEntities

type Node = {
    Element: KlesliElement
    Attributes: KlesliAttribute list
    Operations: KlesliOperation list
    Archetype: KlesliArchetype option
}

type Context = {
    Elements: Map<Id<KlesliElement>, Node>
    Children: Map<Id<KlesliElement>, Id<KlesliElement> list>
    Connectors: Map<Id<KlesliConnector>, KlesliConnector>
}

type RootedNode = {
    RootId : Id<KlesliElement>
    Context: Context
}

[<RequireQualifiedAccess>]
module Tree =

    let elementId (element: KlesliElement) : Id<KlesliElement> = Id element.Id

    let connectorId (connector: KlesliConnector) : Id<KlesliConnector> = Id connector.Id

    let targetId (connector: KlesliConnector) : Id<KlesliElement> = Id connector.TargetId

    let sourceId (connector: KlesliConnector) : Id<KlesliElement> = Id connector.SourceId

    let initContext () : Context = {
        Elements = Map.empty
        Children = Map.empty
        Connectors = Map.empty
    }

    let private addNode (node: Node) (children: KlesliElement list) (context: Context) =
        { context with
            Elements = context.Elements.Add (elementId node.Element, node)
            Children = context.Children.Add (elementId node.Element, children |> List.map elementId)
        }

    let private addConnectors (connectors: KlesliConnector list) (context: Context) =
        { context with
            Connectors = connectors
                         |> Seq.filter (connectorId >> context.Connectors.ContainsKey >> not)
                         |> Seq.fold (fun map connector -> map.Add (connectorId connector, connector)) context.Connectors
        }

    type private LoopResult = Result<Id<KlesliElement> list, Id<KlesliElement>>

    let private checkStep (visited: LoopResult) (current: Id<KlesliElement>) : LoopResult =
        match visited with
        | Error i -> Error i
        | Ok list ->
            if List.contains current list
            then Error current
            else Ok (current :: list)

    let rec private checkFold (context: Context) (visited: LoopResult) (pending: Id<KlesliElement> list) =
        let verified = List.fold (fun vis curr -> checkStep vis curr) visited pending

        match verified with
        | Error id -> Error id
        | Ok list ->
            let updated = pending
                          |> List.choose (fun i -> context.Children.TryFind i)
                          |> List.concat

            match updated with
            | [] -> Ok list
            | nonempty -> checkFold context verified nonempty

    let treeIntegrity (node: RootedNode) =
        match checkFold node.Context (Ok []) [node.RootId] with
        | Error id -> Some id
        | Ok list -> None

    module Untracked =

        let private fetchNode (db: KlesliDbContext) (element: KlesliElement) =
            let children = Pull.Untracked.elements db element |> Seq.toList
        
            let node = {
                Element = element
                Attributes = Pull.Untracked.attributes db element |> Seq.toList
                Operations = Pull.Untracked.operations db element |> Seq.toList
                Archetype = Pull.Untracked.archetype db element
            }

            node, children

        let rec private fetchList (db: KlesliDbContext) (context: Context) (pending: KlesliElement list) =
            match pending with
            | [] -> context
            | head :: other when context.Elements.ContainsKey (elementId head) -> fetchList db context other
            | head :: other ->
                    let node, children = fetchNode db head

                    let updated =
                        context
                        |> addNode node children
                        |> addConnectors (Pull.Untracked.connectors db head |> Seq.toList)

                    fetchList db updated (other @ children)

        let fetchContext (db: KlesliDbContext) (element: KlesliElement) =
            fetchList db (initContext ()) [element]

        let fetchRootedNode (db: KlesliDbContext) (element: KlesliElement) =
            {
                RootId = elementId element;
                Context = fetchContext db element;
            }

    module Tracked =

        let private fetchNode (db: KlesliDbContext) (element: KlesliElement) =
            let children = Pull.Tracked.elements db element |> Seq.toList
        
            let node = {
                Element = element
                Attributes = Pull.Tracked.attributes db element |> Seq.toList
                Operations = Pull.Tracked.operations db element |> Seq.toList
                Archetype = Pull.Tracked.archetype db element
            }

            node, children

        let rec private fetchList (db: KlesliDbContext) (context: Context) (pending: KlesliElement list) =
            match pending with
            | [] -> context
            | head :: other when context.Elements.ContainsKey (elementId head) -> fetchList db context other
            | head :: other ->
                    let node, children = fetchNode db head

                    let updated =
                        context
                        |> addNode node children
                        |> addConnectors (Pull.Tracked.connectors db head |> Seq.toList)

                    fetchList db updated (other @ children)

        let fetchContext (db: KlesliDbContext) (element: KlesliElement) =
            fetchList db (initContext ()) [element]

        let fetchRootedNode (db: KlesliDbContext) (element: KlesliElement) =
            {
                RootId = elementId element;
                Context = fetchContext db element;
            }