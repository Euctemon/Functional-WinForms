namespace KlesliApplication

open KlesliEntities

type ModelMessage =
| AttributesChecked of bool
| OperationsChecked of bool
| ArchetypesChecked of bool
| FocusClicked of Id<KlesliElement>
| DefocusClicked

module Behaviour =
    
    let private setFlag (flag: Show) (check: bool) (current: Show) =
        if check
        then flag ||| current
        else ~~~flag &&& current

    let update (message: ModelMessage) (state: ModelState) : ModelState =
        match message with
        | AttributesChecked check -> { state with Show = setFlag Show.ShowAttributes check state.Show }
        | OperationsChecked check -> { state with Show = setFlag Show.ShowOperations check state.Show }
        | ArchetypesChecked check -> { state with Show = setFlag Show.ShowOperations check state.Show }
        | FocusClicked id -> { state with Focus = Some id }
        | DefocusClicked -> { state with Focus = None }

    let render (skeleton: ModelSkeleton) (state: ModelState) : unit =
        skeleton.TreeView.Nodes.Clear ()

        match state.Root with
        | None -> ()
        | Some context ->
            
            state.Focus
            |> Option.defaultValue context.RootId
            |> TreeNodeMapping.entityNode state.Show context.Context
            |> Option.map (skeleton.TreeView.Nodes.Add)
            |> ignore
        
            skeleton.TreeView.ExpandAll () |> ignore