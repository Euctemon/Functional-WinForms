namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open System.Windows.Forms

    let private checkFocusState (state: ModelState) =
        match state.SelectedNodeTag with
        | ElementTag _ -> None
        | AttributeTag _ -> Some "Cannot focus on attribute"
        | OperationTag _ -> Some "Cannot focus on operation"
        | ArchetypeTag _ -> Some "Cannot focus on archetype"
        | EmptyTag -> Some "Select an element to focus"

    let private showFocusRefusal (text: string) =
        MessageBox.Show(text, "Focus", MessageBoxButtons.OK, MessageBoxIcon.Information)
        |> ignore

    let private emptyState = {
        ShowFilter = ShowFilter.ShowAttributes ||| ShowFilter.ShowOperations ||| ShowFilter.ShowArchetypes
        Root = Id -1
        Context = Tree.emptyContext ()
        SelectedNodeTag = EmptyTag
        FocusedNodeTag = EmptyTag
        ConnectorNodeTag = EmptyTag
    }
 
    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state = ref initial
        let rendering = ref false

        let dispatch (message: ModelMessage) =
            if not rendering.Value then
                let currentState = state.Value
                state.Value <- Behaviour.Update.updateModelState message currentState
                rendering.Value <- true
                Behaviour.Render.render skeleton currentState state.Value
                rendering.Value <- false
 
        skeleton.AttributeCheckbox.CheckedChanged.Add(fun _ ->
            dispatch (AttributesChecked skeleton.AttributeCheckbox.Checked)
        )

        skeleton.OperationCheckBox.CheckedChanged.Add(fun _ ->
            dispatch (OperationsChecked skeleton.OperationCheckBox.Checked)
        )

        skeleton.ArchetypeCheckBox.CheckedChanged.Add(fun _ ->
            dispatch (ArchetypesChecked skeleton.ArchetypeCheckBox.Checked)
        )

        skeleton.TreeView.AfterSelect.Add(fun e ->
            dispatch (NodeClicked (TreeNodeMapping.tagOf e.Node))
        )

        skeleton.DefocusButton.Click.Add(fun _ ->
            dispatch DefocusClicked
        )
 
        skeleton.FocusButton.Click.Add(fun _ ->
            match checkFocusState state.Value with
            | Some problem -> showFocusRefusal problem
            | None -> dispatch FocusClicked
        )

        skeleton.OutConnectorView.SizeChanged.Add(fun _ ->
            ListViewMapping.resizeConnectorView skeleton.OutConnectorView
        )

        skeleton.OutConnectorView.ItemSelectionChanged.Add(fun e ->
            match e.IsSelected, e.Item with
            | true, item -> dispatch (ConnectorClicked (ListViewMapping.otherEndOf item))
            | _ -> ()
        )

        skeleton.InConnectorView.ItemSelectionChanged.Add(fun e ->
            match e.IsSelected, e.Item with
            | true, item -> dispatch (ConnectorClicked (ListViewMapping.otherEndOf item))
            | _ -> ()
        )
 
        rendering.Value <- true
        Behaviour.Render.render skeleton emptyState state.Value
        rendering.Value <- false