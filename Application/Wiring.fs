namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open System.Windows.Forms
    
    type private Tag =
    | TagElement of KlesliElement
    | TagAttribute of KlesliAttribute
    | TagOperation of KlesliOperation
    | TagArchetype of KlesliArchetype
    | TagEmpty

    let private retreiveTag (node: TreeNode) =
        match node.Tag with
        | :? KlesliElement as element -> TagElement element
        | :? KlesliAttribute as attribute -> TagAttribute attribute
        | :? KlesliOperation as operation -> TagOperation operation
        | :? KlesliArchetype as archetype -> TagArchetype archetype
        | _ -> TagEmpty

    let private selectedNode (treeView: TreeView) =
        treeView.SelectedNode
        |> Option.ofObj
        |> Option.map retreiveTag
        |> Option.defaultValue TagEmpty

    let private dispatchFocusButton (skeleton: ModelSkeleton) (dispatch: ModelMessage -> unit) =
        let message text = MessageBox.Show(text, "Focus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                           |> ignore

        match selectedNode skeleton.TreeView with
        | TagElement element -> dispatch (FocusClicked (Tree.elementId element))
        | TagAttribute _ -> message "Cannot focus on attribute"
        | TagOperation _ -> message "Cannot focus on operation"
        | TagArchetype _ -> message "Cannot focus on archetype"
        | TagEmpty -> message "Focus failed"

    let private dispatchTreeViewClick (skeleton: ModelSkeleton) (state: ModelState) (dispatch: ModelMessage -> unit) =
        match selectedNode skeleton.TreeView with
        | TagElement element ->
            ListViewMapping.elementViewFill element skeleton.PropertyView

            match state.Root with
            | None -> ()
            | Some rootedNode -> 
                let foo = rootedNode.Context
                in ListViewMapping.connectorViewFill element foo skeleton.ConnectorView
                // dodělat mazání pro atributy a jiné, které pak zvětšují šířku sloupečků
        | TagAttribute attribute -> ListViewMapping.attributeViewFill attribute skeleton.PropertyView
        | TagOperation operation -> ListViewMapping.operationViewFill operation skeleton.PropertyView
        | TagArchetype archetype -> ListViewMapping.archetypeViewFill archetype skeleton.PropertyView
        | TagEmpty -> ()



    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state_ref = ref initial

        let dispatch (message: ModelMessage) =
            state_ref.Value <- Behaviour.update message state_ref.Value
            Behaviour.render skeleton state_ref.Value

        skeleton.AttributeCheckbox.CheckedChanged.Add(fun _ -> dispatch (AttributesChecked skeleton.AttributeCheckbox.Checked))
        skeleton.OperationCheckBox.CheckedChanged.Add(fun _ -> dispatch (OperationsChecked skeleton.OperationCheckBox.Checked))
        skeleton.ArchetypeCheckBox.CheckedChanged.Add(fun _ -> dispatch (ArchetypesChecked skeleton.ArchetypeCheckBox.Checked))
        
        skeleton.DefocusButton.Click.Add(fun _ -> dispatch DefocusClicked)
        skeleton.FocusButton.Click.Add(fun _ -> dispatchFocusButton skeleton dispatch)
        skeleton.TreeView.NodeMouseClick.Add(fun _ -> dispatchTreeViewClick skeleton state_ref.Value dispatch)
        
        Behaviour.render skeleton state_ref.Value