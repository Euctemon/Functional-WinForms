namespace KlesliApplication

module ListViewMapping =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliProperties
    open System.Windows.Forms
    open System.Linq

    let private itemizeProperty property value =
        new ListViewItem [| property; value |]

    let private itemizeConnector connectorName kind elementName =
        new ListViewItem [| connectorName; kind; elementName |]

    let private resizePropertyView (view: ListView) =
        view.BeginUpdate ()
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.HeaderSize)
        let headerWidth = view.Columns.[0].Width + 10
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
        let contentWidth = view.Columns.[0].Width + 10
        view.Columns.[0].Width <- (max headerWidth contentWidth)
        view.Columns.[1].Width <- -2
        view.EndUpdate ()

    let private resizeConnectorView (view: ListView) =
        view.BeginUpdate ()

        for i in 0 .. 1 do
            view.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize)
            let headerWidth = view.Columns.[i].Width + 10
            view.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent)
            let contentWidth = view.Columns.[i].Width + 10
            view.Columns.[i].Width <- (max headerWidth contentWidth)

        view.Columns.[2].Width <- -2
        view.EndUpdate ()

    let elementPropertiesFill (element: KlesliElement) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" element.Name
            itemizeProperty "status" (Status.toString element.Status)
            itemizeProperty "description" element.Description
        |]

        resizePropertyView view

    let attributePropertiesFill (attribute: KlesliAttribute) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" attribute.Name
            itemizeProperty "multiplicity" (Multiplicity.toString attribute.Multiplicity)
            itemizeProperty "visibility" (Visibility.toString attribute.Visibility)
        |]

        resizePropertyView view

    let operationPropertiesFill (operation: KlesliOperation) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" operation.Name
            itemizeProperty "scope" (Scope.toString operation.Scope)
            itemizeProperty "visibility" (Visibility.toString operation.Visibility)
        |]

        resizePropertyView view

    let archetypePropertiesFill (archetype: KlesliArchetype) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" archetype.Name
            itemizeProperty "status" (ArchetypeKind.toString archetype.Kind)
        |]

        resizePropertyView view

    let emptyPropertiesClear (view: ListView) =
        view.Items.Clear ()
        resizePropertyView view

    let private tryBindSource (context: Context) (connector: KlesliConnector) =
        context.Elements.TryFind (Tree.sourceId connector)
        |> Option.map (fun node -> connector.Name, ConnectorKind.toString connector.Kind, node.Element.Name)

    let private tryBindTarget (context: Context) (connector: KlesliConnector) =
        context.Elements.TryFind (Tree.targetId connector)
        |> Option.map (fun node -> connector.Name, ConnectorKind.toString connector.Kind, node.Element.Name)

    let inConnectorViewFill (element: KlesliElement) (context: Context) (view: ListView) =
        view.Items.Clear ()

        context.Connectors.Values.Where (fun c -> c.TargetId = element.Id)
        |> Seq.choose (tryBindSource context)
        |> Seq.map ( fun (a, b, c) -> itemizeConnector a b c)
        |> Seq.toArray
        |> fun array -> view.Items.AddRange array

        resizeConnectorView view

    let outConnectorViewFill (element: KlesliElement) (context: Context) (view: ListView) =
        view.Items.Clear ()

        context.Connectors.Values.Where (fun c -> c.SourceId = element.Id)
        |> Seq.choose (tryBindTarget context)
        |> Seq.map ( fun (a, b, c) -> itemizeConnector a b c)
        |> Seq.toArray
        |> fun array -> view.Items.AddRange array

        resizeConnectorView view

    let connectorViewsClear (inView: ListView) (outView: ListView) =
        inView.Items.Clear ()
        outView.Items.Clear ()

        resizeConnectorView inView
        resizeConnectorView outView
