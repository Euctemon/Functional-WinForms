namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open System.Windows.Forms

    let private checkFocusState (state: ModelState) =
        match state.SelectedNode with
        | Some (TagElement _) -> None
        | Some (TagAttribute _) -> Some "Cannot focus on attribute"
        | Some (TagOperation _) -> Some "Cannot focus on operation"
        | Some (TagArchetype _) -> Some "Cannot focus on archetype"
        | Some TagEmpty -> Some "Select an element to focus"
        | None -> Some "Select an element to focus"

    let private showFocusRefusal (text: string) =
        MessageBox.Show(text, "Focus", MessageBoxButtons.OK, MessageBoxIcon.Information)
        |> ignore

    let private emptyState = {
        ShowFilter = ShowFilter.ShowAttributes ||| ShowFilter.ShowOperations ||| ShowFilter.ShowArchetypes
        LoadedNode = None
        SelectedNode = None
        FocusedNode = None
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

        skeleton.InConnectorView.SizeChanged.Add(fun _ ->
            ListViewMapping.resizeConnectorView skeleton.InConnectorView
        )
 
        rendering.Value <- true
        Behaviour.Render.render skeleton emptyState state.Value
        rendering.Value <- false