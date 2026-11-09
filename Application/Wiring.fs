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
 
    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state = ref initial
 
        // True while render/patch writes to the controls. Any event raised then
        // (AfterSelect from Nodes.Clear or from setting SelectedNode, ...) is an echo
        // of our own write, not user input, so it is dropped.
        let rendering = ref false
 
        let dispatch (message: ModelMessage) =
            if not rendering.Value then
                let old = state.Value
                state.Value <- Behaviour.Update.updateModelState message old
                rendering.Value <- true
                try Behaviour.Render.patch skeleton old state.Value
                finally rendering.Value <- false
 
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
 
        rendering.Value <- true
        try Behaviour.Render.render skeleton state.Value
        finally rendering.Value <- false