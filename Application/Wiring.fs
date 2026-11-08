namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open System.Windows.Forms

    let private matchTag (maybeNode: TreeNode | null) =
        match maybeNode with
        | null -> TagEmpty
        | node ->
            match node.Tag with
            | :? KlesliElement as element -> TagElement element
            | :? KlesliAttribute as attribute -> TagAttribute attribute
            | :? KlesliOperation as operation -> TagOperation operation
            | :? KlesliArchetype as archetype -> TagArchetype archetype
            | _ -> TagEmpty

    let private selectedTag (treeView: TreeView) =
        treeView.SelectedNode
        |> Option.ofObj
        |> Option.map matchTag
        |> Option.defaultValue TagEmpty

    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state_ref = ref initial

        let dispatch (message: ModelMessage) =
            state_ref.Value <- Behaviour.update message state_ref.Value
            Behaviour.render skeleton state_ref.Value

        skeleton.AttributeCheckbox.CheckedChanged.Add(fun _ -> dispatch (AttributesChecked skeleton.AttributeCheckbox.Checked))
        skeleton.OperationCheckBox.CheckedChanged.Add(fun _ -> dispatch (OperationsChecked skeleton.OperationCheckBox.Checked))
        skeleton.ArchetypeCheckBox.CheckedChanged.Add(fun _ -> dispatch (ArchetypesChecked skeleton.ArchetypeCheckBox.Checked))
        skeleton.TreeView.AfterSelect.Add(fun e -> dispatch (NodeClicked (matchTag e.Node)))
        skeleton.FocusButton.Click.Add(fun _ -> dispatch (FocusClicked (selectedTag skeleton.TreeView)))
        skeleton.DefocusButton.Click.Add(fun _ -> dispatch DefocusClicked)       
        
        Behaviour.render skeleton state_ref.Value