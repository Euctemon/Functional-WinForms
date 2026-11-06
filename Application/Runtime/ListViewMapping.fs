namespace KlesliApplication

module ListViewMapping =
    
    open KlesliEntities
    open KlesliProperties
    open System.Windows.Forms

    let private itemize property value =
        new ListViewItem([| property; value |])

    let private resize (view: ListView) =
        view.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
        let propertyWidth = max view.Columns.[0].Width 60
        view.Columns.[0].Width <- propertyWidth + 20
        view.Columns.[1].Width <- -2

    let elementViewFill (element: KlesliElement) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemize "name" element.Name
            itemize "status" (Status.toString element.Status)
            itemize "description" element.Description
        |]

        resize view


    let attributeViewFill (attribute: KlesliAttribute) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemize "name" attribute.Name
            itemize "multiplicity" (Multiplicity.toString attribute.Multiplicity)
            itemize "visibility" (Visibility.toString attribute.Visibility)
        |]

        resize view

    let operationViewFill (operation: KlesliOperation) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemize "name" operation.Name
            itemize "scope" (Scope.toString operation.Scope)
            itemize "visibility" (Visibility.toString operation.Visibility)
        |]

        resize view

    let archetypeViewFill (archetype: KlesliArchetype) (view: ListView) =
        view.Items.Clear ()
        view.Items.AddRange [|
            itemize "name" archetype.Name
            itemize "status" (ArchetypeKind.toString archetype.Kind)
        |]

        resize view
