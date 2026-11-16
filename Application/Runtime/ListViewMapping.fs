namespace KlesliApplication

module ListViewMapping =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open KlesliProperties
    open System.Windows.Forms
    open System.Linq

    let otherEndOf (maybeItem: ListViewItem | null) : NodeTag =
        match maybeItem with
        | null -> EmptyTag
        | item ->
            match item.Tag with
            | :? Id<KlesliElement> as elementId -> ElementTag elementId
            | _ -> EmptyTag

    let private itemizeProperty property value =
        new ListViewItem [| property; value |]

    let private itemizeConnector (connector: KlesliConnector) (pointee: KlesliElement) =
        let kind = ConnectorKind.toString connector.Kind
        let item = new ListViewItem [| connector.Name; kind; pointee.Name |]

        item.Tag <- Tree.elementId pointee
        item

    let private resizePropertyView (view: ListView) =
        view.BeginUpdate ()
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.HeaderSize)
        let headerWidth = view.Columns.[0].Width + 10
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
        let contentWidth = view.Columns.[0].Width + 10
        view.Columns.[0].Width <- (max headerWidth contentWidth)
        view.Columns.[1].Width <- -2
        view.EndUpdate ()

    let resizeConnectorView (view: ListView) =
        view.BeginUpdate ()

        for i in 0 .. 1 do
            view.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize)
            let headerWidth = view.Columns.[i].Width + 10
            view.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent)
            let contentWidth = view.Columns.[i].Width + 10
            view.Columns.[i].Width <- (max headerWidth contentWidth)

        view.Columns.[2].Width <- -2
        view.EndUpdate ()

    let elementPropertiesFill (id: Id<KlesliElement>) (context: Context) (view: ListView) =
        view.Items.Clear ()

        match context.Elements.TryFind id with
        | None -> ()
        | Some element ->
            view.Items.AddRange [|
                itemizeProperty "name" element.Name
                itemizeProperty "status" (Status.toString element.Status)
                itemizeProperty "description" element.Description
            |]

        resizePropertyView view

    let attributePropertiesFill (id: Id<KlesliAttribute>) (context: Context) (view: ListView) =
        view.Items.Clear ()
        
        match context.Attributes.TryFind id with
        | None -> ()
        | Some attribute ->
            view.Items.AddRange [|
                itemizeProperty "name" attribute.Name
                itemizeProperty "multiplicity" (Multiplicity.toString attribute.Multiplicity)
                itemizeProperty "visibility" (Visibility.toString attribute.Visibility)
            |]

        resizePropertyView view

    let operationPropertiesFill (id: Id<KlesliOperation>) (context: Context) (view: ListView) =
        view.Items.Clear ()

        match context.Operations.TryFind id with
        | None -> ()
        | Some operation ->
            view.Items.AddRange [|
                itemizeProperty "name" operation.Name
                itemizeProperty "scope" (Scope.toString operation.Scope)
                itemizeProperty "visibility" (Visibility.toString operation.Visibility)
            |]

        resizePropertyView view

    let archetypePropertiesFill (id: Id<KlesliArchetype>) (context: Context) (view: ListView) =
        view.Items.Clear ()

        match context.Archetypes.TryFind id with
        | None -> ()
        | Some archetype ->
            view.Items.AddRange [|
                itemizeProperty "name" archetype.Name
                itemizeProperty "status" (ArchetypeKind.toString archetype.Kind)
            |]

        resizePropertyView view

    let clearProperties (view: ListView) =
        view.Items.Clear ()
        resizePropertyView view

    let private tryBindSource (context: Context) (connector: KlesliConnector) =
        context.Elements.TryFind (Tree.sourceId connector)
        |> Option.map (fun element -> connector, element)

    let private tryBindTarget (context: Context) (connector: KlesliConnector) =
        context.Elements.TryFind (Tree.targetId connector)
        |> Option.map (fun element -> connector, element)

    let inwardConnectorsFill (element: KlesliElement) (context: Context) (view: ListView) =
        view.Items.Clear ()

        context.Connectors.Values.Where (fun c -> c.TargetId = element.Id)
        |> Seq.choose (tryBindSource context)
        |> Seq.map ( fun (a, b) -> itemizeConnector a b)
        |> Seq.toArray
        |> fun array -> view.Items.AddRange array

        resizeConnectorView view

    let outwardConnectorsFill (element: KlesliElement) (context: Context) (view: ListView) =
        view.Items.Clear ()

        context.Connectors.Values.Where (fun c -> c.SourceId = element.Id)
        |> Seq.choose (tryBindTarget context)
        |> Seq.map ( fun (a, b) -> itemizeConnector a b)
        |> Seq.toArray
        |> fun array -> view.Items.AddRange array

        resizeConnectorView view

    let clearConnectors (view: ListView) =
        view.Items.Clear ()
        resizeConnectorView view
        