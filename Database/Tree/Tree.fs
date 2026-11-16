namespace KlesliDatabase

open KlesliEntities
open System.Linq

type Bindings = {
    Children: Id<KlesliElement> list
    Attributes: Id<KlesliAttribute> list
    Operations: Id<KlesliOperation> list
    Archetype: Id<KlesliArchetype> option
}

type Context = {
    Elements: Map<Id<KlesliElement>, KlesliElement>
    Attributes: Map<Id<KlesliAttribute>, KlesliAttribute>
    Operations: Map<Id<KlesliOperation>, KlesliOperation>
    Archetypes: Map<Id<KlesliArchetype>, KlesliArchetype>
    Connectors: Map<Id<KlesliConnector>, KlesliConnector>
    Bindings: Map<Id<KlesliElement>, Bindings>
}

[<RequireQualifiedAccess>]
module Tree =

    let elementId (element: KlesliElement) : Id<KlesliElement> = Id element.Id

    let attributeId (attribute: KlesliAttribute) : Id<KlesliAttribute> = Id attribute.Id
    
    let operationId (operation: KlesliOperation) : Id<KlesliOperation> = Id operation.Id

    let archetypeId (archetype: KlesliArchetype) : Id<KlesliArchetype> = Id archetype.Id

    let connectorId (connector: KlesliConnector) : Id<KlesliConnector> = Id connector.Id

    let targetId (connector: KlesliConnector) : Id<KlesliElement> = Id connector.TargetId

    let sourceId (connector: KlesliConnector) : Id<KlesliElement> = Id connector.SourceId

    let addElements (map: Map<Id<KlesliElement>, KlesliElement>) (elements: KlesliElement list) =
        let inner (map : Map<Id<KlesliElement>, KlesliElement>) element =
            let id = elementId element
            in map.Add (id, element)
        
        List.fold inner map elements

    let addAttributes (map: Map<Id<KlesliAttribute>, KlesliAttribute>) (attributes: KlesliAttribute list) =
        let inner (map : Map<Id<KlesliAttribute>, KlesliAttribute>) attribute =
            let id = attributeId attribute
            in map.Add (id, attribute)
        
        List.fold inner map attributes

    let addOperations (map: Map<Id<KlesliOperation>, KlesliOperation>) (operations: KlesliOperation list) =
        let inner (map : Map<Id<KlesliOperation>, KlesliOperation>) operation =
            let id = operationId operation
            in map.Add (id, operation)
        
        List.fold inner map operations

    let addConnectors (map: Map<Id<KlesliConnector>, KlesliConnector>) (connectors: KlesliConnector list) =
        let inner (map : Map<Id<KlesliConnector>, KlesliConnector>) connector =
            let id = connectorId connector
            in map.Add (id, connector)
        
        List.fold inner map connectors

    let private bfs (db: KlesliDbContext) (context: Context) (pending: KlesliElement list)
                    (apply: KlesliDbContext -> Context -> KlesliElement -> (Context * KlesliElement list)) =
        let rec queueRun context front back =
            match front, back with
            | [], [] -> context
            | [], _ -> queueRun context (back |> List.rev |> List.concat) []
            | head :: rest, _ when context.Elements.ContainsKey (elementId head) -> queueRun context rest back
            | head :: rest, _ ->
                let context', children = apply db context head
                queueRun context' rest (children :: back)
        queueRun context pending []

    let emptyContext () : Context = {
        Elements = Map.empty
        Attributes = Map.empty
        Operations = Map.empty
        Archetypes = Map.empty
        Connectors = Map.empty
        Bindings = Map.empty
    }

    module Untracked =

        let private addElementContext (db: KlesliDbContext) (context: Context) (element: KlesliElement) =
            let children = Pull.Untracked.elements db element |> Seq.toList
            let attributes = Pull.Untracked.attributes db element |> Seq.toList
            let operations = Pull.Untracked.operations db element |> Seq.toList
            let connectors = Pull.Untracked.connectors db element |> Seq.toList
            let maybeArchetype = Pull.Untracked.archetype db element

            let bindings = {
                Children = List.map elementId children
                Attributes = List.map attributeId attributes
                Operations = List.map operationId operations
                Archetype = Option.map archetypeId maybeArchetype
            }

            let updatedContext = {
                Elements = context.Elements.Add (elementId element, element)
                Bindings = context.Bindings.Add (elementId element, bindings)
                Attributes = addAttributes context.Attributes attributes
                Operations = addOperations context.Operations operations
                Connectors = addConnectors context.Connectors connectors
                Archetypes = maybeArchetype
                            |> Option.map (fun a -> context.Archetypes.Add (archetypeId a, a))
                            |> Option.defaultValue context.Archetypes
            }

            updatedContext, children

        let addContext (db: KlesliDbContext) (context: Context) (element: KlesliElement) =
            bfs db context [element] addElementContext

    module Tracked =

        let private addElementContext (db: KlesliDbContext) (context: Context) (element: KlesliElement) =
            let children = Pull.Tracked.elements db element |> Seq.toList
            let attributes = Pull.Tracked.attributes db element |> Seq.toList
            let operations = Pull.Tracked.operations db element |> Seq.toList
            let connectors = Pull.Tracked.connectors db element |> Seq.toList
            let maybeArchetype = Pull.Tracked.archetype db element

            let bindings = {
                Children = List.map elementId children
                Attributes = List.map attributeId attributes
                Operations = List.map operationId operations
                Archetype = Option.map archetypeId maybeArchetype
            }

            let updatedContext = {
                Elements = context.Elements.Add (elementId element, element)
                Bindings = context.Bindings.Add (elementId element, bindings)
                Attributes = addAttributes context.Attributes attributes
                Operations = addOperations context.Operations operations
                Connectors = addConnectors context.Connectors connectors
                Archetypes = maybeArchetype
                            |> Option.map (fun a -> context.Archetypes.Add (archetypeId a, a))
                            |> Option.defaultValue context.Archetypes
            }

            updatedContext, children

        let addContext (db: KlesliDbContext) (context: Context) (element: KlesliElement) =
            bfs db context [element] addElementContext