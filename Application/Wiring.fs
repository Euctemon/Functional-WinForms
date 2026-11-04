namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliDatabase
    open KlesliApplication
    open System.Windows.Forms
    
    type private FocuseError =
    | FocusAttribute
    | FocusOperation
    | FocusArchetype
    | EmptyTag

    let private focusAttemptMessage = function
    | FocusAttribute -> "Cannot focus on attribute"
    | FocusOperation -> "cannot focus on operation"
    | FocusArchetype -> "cannot focus on archetype"
    | EmptyTag -> "Could not resolve the focus"

    let private retreiveTag (node: TreeNode) =
        match node.Tag with
        | :? KlesliElement as e -> Ok (Tree.elementId e)
        | :? KlesliAttribute -> Error FocusAttribute
        | :? KlesliOperation -> Error FocusOperation
        | :? KlesliArchetype -> Error FocusArchetype
        | _ -> Error EmptyTag

    let private selectedNode (treeView: TreeView) =
        treeView.SelectedNode
        |> Option.ofObj
        |> Option.map retreiveTag
        |> Option.defaultValue (Error EmptyTag)

    let private dispatchFocus (skeleton: ModelSkeleton) (dispatch: ModelMessage -> unit) =
        match selectedNode skeleton.TreeView with
        | Ok id -> dispatch (FocusClicked id)
        | Error attempt ->
            MessageBox.Show(
                focusAttemptMessage attempt,
                "Focus",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
            |> ignore

    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state_ref = ref initial

        let dispatch (message: ModelMessage) =
            state_ref.Value <- Behaviour.update message state_ref.Value
            Behaviour.render skeleton state_ref.Value

        skeleton.AttributeCheckbox.CheckedChanged.Add(fun _ -> dispatch (AttributesChecked skeleton.AttributeCheckbox.Checked))
        skeleton.OperationCheckBox.CheckedChanged.Add(fun _ -> dispatch (OperationsChecked skeleton.OperationCheckBox.Checked))
        skeleton.ArchetypeCheckBox.CheckedChanged.Add(fun _ -> dispatch (ArchetypesChecked skeleton.ArchetypeCheckBox.Checked))

        skeleton.DefocusButton.Click.Add(fun _ -> dispatch DefocusClicked)
        skeleton.FocusButton.Click.Add(fun _ -> dispatchFocus skeleton dispatch)
        
        Behaviour.render skeleton state_ref.Value