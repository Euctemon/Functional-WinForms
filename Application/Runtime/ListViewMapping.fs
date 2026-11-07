namespace KlesliApplication

module ListViewMapping =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliProperties
    open System.Windows.Forms
    open System.Linq

    let private itemizeProperty property value =
        new ListViewItem([| property; value |])

    let private itemizeConnector name kind targetName =
        new ListViewItem([| name; kind; targetName |])

    let private resizePropertyView (view: ListView) =
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
        let propertyWidth = max view.Columns.[0].Width 60
        view.Columns.[0].Width <- propertyWidth + 20
        view.Columns.[1].Width <- -2

    let private resizeConnectorView (view: ListView) =
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
        let nameWidth = max view.Columns.[0].Width 60
        let kindWidth = max view.Columns.[1].Width 60
        view.Columns.[0].Width <- nameWidth + 20
        view.Columns.[1].Width <- kindWidth + 20
        view.Columns.[2].Width <- -2

    let elementViewFill (element: KlesliElement) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" element.Name
            itemizeProperty "status" (Status.toString element.Status)
            itemizeProperty "description" element.Description
        |]

        resizePropertyView view


    let attributeViewFill (attribute: KlesliAttribute) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" attribute.Name
            itemizeProperty "multiplicity" (Multiplicity.toString attribute.Multiplicity)
            itemizeProperty "visibility" (Visibility.toString attribute.Visibility)
        |]

        resizePropertyView view

    let operationViewFill (operation: KlesliOperation) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" operation.Name
            itemizeProperty "scope" (Scope.toString operation.Scope)
            itemizeProperty "visibility" (Visibility.toString operation.Visibility)
        |]

        resizePropertyView view

    let archetypeViewFill (archetype: KlesliArchetype) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemizeProperty "name" archetype.Name
            itemizeProperty "status" (ArchetypeKind.toString archetype.Kind)
        |]

        resizePropertyView view

    


    let connectorViewFill (element: KlesliElement) (context: Context) (view: ListView) =
        view.Items.Clear ()

        let m = context.Connectors.Values.Where (fun c -> c.SourceId = element.Id)
                |> Seq.map (fun c -> 
                    let target = context.Elements.TryFind (Id(c.TargetId))
                                 |> Option.map (fun node -> node.Element.Name)
                                 |> Option.defaultValue ""

                    itemizeConnector c.Name (ConnectorKind.toString c.Kind) target)
                |> Seq.toArray

        view.Items.AddRange m

        resizeConnectorView view
