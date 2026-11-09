namespace KlesliApplication

module Behaviour =

    open KlesliEntities
    open KlesliDatabase
    open System.Windows.Forms
    
    module Update =
        
        let private updateFlag (flag: ShowFilter) (check: bool) (current: ShowFilter) =
            if check
            then flag ||| current
            else ~~~flag &&& current

        let private normalizeModelState (state: ModelState) =
            let hidden =
                match state.SelectedNode with
                | Some (TagAttribute _) -> not (state.ShowFilter.HasFlag ShowFilter.ShowAttributes)
                | Some (TagOperation _) -> not (state.ShowFilter.HasFlag ShowFilter.ShowOperations)
                | Some (TagArchetype _) -> not (state.ShowFilter.HasFlag ShowFilter.ShowArchetypes)
                | Some TagEmpty -> true
                | Some (TagElement _)
                | None -> false
 
            if hidden
            then { state with SelectedNode = None }
            else state

        let updateModelState (message: ModelMessage) (state: ModelState) : ModelState =
            let updated =
                match message with
                | AttributesChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowAttributes check state.ShowFilter }
                | OperationsChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowOperations check state.ShowFilter }
                | ArchetypesChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowArchetypes check state.ShowFilter }
                | NodeClicked tag -> { state with SelectedNode = Some tag }
                | FocusClicked ->
                    match state.SelectedNode with
                    | Some (TagElement element) -> { state with FocusedNode = Some (Tree.elementId element) }
                    | _ -> state
                | DefocusClicked -> { state with FocusedNode = None }
        
            normalizeModelState updated

    module Render =

        let private loadedNodeChanged (old: ModelState) (next: ModelState) =
            match old.LoadedNode, next.LoadedNode with
            | None, None -> false
            | None, Some _ -> true
            | Some _, None -> true
            | Some oldRoot, Some newRoot -> oldRoot.RootId = newRoot.RootId

        let private treeChanged (old: ModelState) (next: ModelState) =
            old.ShowFilter <> next.ShowFilter ||
            old.FocusedNode <> next.FocusedNode ||
            loadedNodeChanged old next

        let private renderTree (skeleton: ModelSkeleton) (state: ModelState) =
            skeleton.TreeView.BeginUpdate ()
            skeleton.TreeView.Nodes.Clear ()

            match state.LoadedNode with
            | None -> ()
            | Some root ->
                state.FocusedNode
                |> Option.defaultValue root.RootId
                |> TreeNodeMapping.entityNode state.ShowFilter root.Context
                |> Option.map (skeleton.TreeView.Nodes.Add)
                |> ignore

            skeleton.TreeView.ExpandAll ()
            skeleton.TreeView.EndUpdate ()

        let private renderProperties (skeleton: ModelSkeleton) (tag: TreeTag) =
            match tag with
            | TagElement element -> ListViewMapping.elementPropertiesFill element skeleton.PropertyView
            | TagAttribute attribute -> ListViewMapping.attributePropertiesFill attribute skeleton.PropertyView
            | TagOperation operation -> ListViewMapping.operationPropertiesFill operation skeleton.PropertyView
            | TagArchetype archetype -> ListViewMapping.archetypePropertiesFill archetype skeleton.PropertyView
            | TagEmpty -> ListViewMapping.emptyPropertiesClear skeleton.PropertyView

        let private renderConnectors (skeleton: ModelSkeleton) (context: Context) (tag: TreeTag) =
            match tag with
            | TagElement element ->
                    ListViewMapping.inConnectorViewFill element context skeleton.InConnectorView
                    ListViewMapping.outConnectorViewFill element context skeleton.OutConnectorView
            | TagAttribute attribute -> ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
            | TagOperation operation -> ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
            | TagArchetype archetype -> ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
            | TagEmpty -> ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView

        let private renderPanels (skeleton: ModelSkeleton) (state: ModelState) =
            let tag = state.SelectedNode
                      |> Option.defaultValue TagEmpty
        
            renderProperties skeleton tag

            match state.LoadedNode with
            | Some root -> renderConnectors skeleton root.Context tag
            | None -> ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView

        let rec private findNode (tag: TreeTag) (nodes: TreeNodeCollection) =
            nodes
            |> Seq.cast<TreeNode>
            |> Seq.tryPick (fun node ->
                if TreeNodeMapping.tagOf node = tag
                then Some node
                else findNode tag node.Nodes)

        let private syncSelection (skeleton: ModelSkeleton) (state: ModelState) =
            let tree = skeleton.TreeView
            let wanted = state.SelectedNode |> Option.bind (fun tag -> findNode tag tree.Nodes)
 
            if Option.ofObj tree.SelectedNode <> wanted then
                tree.SelectedNode <- Option.toObj wanted

        let render (skeleton: ModelSkeleton) (state: ModelState) : unit =
            renderTree skeleton state
            syncSelection skeleton state
            renderPanels skeleton state
 
        /// Re-renders only what changed between two states.
        ///
        /// Dependencies (keep in sync when ModelState gets a new field):
        ///   tree nodes      <- ShowFilter, FocusedNode, LoadedNode
        ///   tree selection  <- SelectedNode, and any tree rebuild (it wipes the selection)
        ///   side panels     <- SelectedNode, LoadedNode
        let patch (skeleton: ModelSkeleton) (old: ModelState) (next: ModelState) : unit =
            let rebuilt = treeChanged old next
 
            if rebuilt then
                renderTree skeleton next
 
            if rebuilt || old.SelectedNode <> next.SelectedNode then
                syncSelection skeleton next
 
            if old.SelectedNode <> next.SelectedNode || loadedNodeChanged old next then
                renderPanels skeleton next
 
