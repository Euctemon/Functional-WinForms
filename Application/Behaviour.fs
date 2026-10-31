namespace KlesliApplication

type ModelMessage =
| AttributesChecked of bool
| OperationsChecked of bool
| NodeFocused of int
| NodeRestored

module Behaviour =
    
    let private setFlag (flag: ShowEnum) (check: bool) (current: ShowEnum) =
        if check
        then flag ||| current
        else ~~~flag &&& current

    let update (message: ModelMessage) (state: ModelState) : ModelState =
        match message with
        | AttributesChecked check -> { state with ShowState = setFlag ShowEnum.ShowAttributes check state.ShowState }
        | OperationsChecked check -> { state with ShowState = setFlag ShowEnum.ShowOperations check state.ShowState }
        | NodeFocused id -> { state with Subtree = KlesliEntities.NodeUtilities.tryFindSubtree id state.Tree }
        | NodeRestored -> { state with Subtree = None }

    let render (skeleton: ModelSkeleton) (state: ModelState) : unit =
        let currentTree =
            match state.Subtree with
            | Some subtree -> subtree
            | None -> state.Tree

        skeleton.TreeView.Nodes.Clear ()
        skeleton.TreeView.Nodes.Add(Nodes.entityTreeNode state.ShowState currentTree) |> ignore
        skeleton.TreeView.ExpandAll () |> ignore