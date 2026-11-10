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

        let rec private findNode (tag: TreeTag) (nodes: TreeNodeCollection) =
            nodes
            |> Seq.cast<TreeNode>
            |> Seq.tryPick (fun node ->
                if TreeNodeMapping.tagOf node = tag
                then Some node
                else findNode tag node.Nodes)

        let private loadedNodeChanged (old: ModelState) (current: ModelState) =
            match old.LoadedNode, current.LoadedNode with
            | None, None -> false
            | None, Some _ -> true
            | Some _, None -> true
            | Some oldRoot, Some newRoot -> oldRoot.RootId <> newRoot.RootId

        let private treeChanged (old: ModelState) (current: ModelState) =
            old.ShowFilter <> current.ShowFilter ||
            old.FocusedNode <> current.FocusedNode ||
            loadedNodeChanged old current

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
            | TagEmpty -> ListViewMapping.clearProperties skeleton.PropertyView

        let private renderConnectors (skeleton: ModelSkeleton) (context: Context) (tag: TreeTag) =
            let maybeElement =
                match tag with
                | TagElement element -> Some element
                | _ -> None

            match maybeElement with
            | Some element ->
                ListViewMapping.inwardConnectorsFill element context skeleton.InConnectorView
                ListViewMapping.outwardConnectorsFill element context skeleton.OutConnectorView
            | None ->
                ListViewMapping.connectorsClear skeleton.InConnectorView
                ListViewMapping.connectorsClear skeleton.OutConnectorView

        let private renderPanels (skeleton: ModelSkeleton) (state: ModelState) =
            let selected = state.SelectedNode |> Option.defaultValue TagEmpty
            
            renderProperties skeleton selected

            match state.LoadedNode with
            | Some root -> renderConnectors skeleton root.Context selected
            | None ->
                ListViewMapping.connectorsClear skeleton.InConnectorView
                ListViewMapping.connectorsClear skeleton.OutConnectorView


        let private synchronizeSelectedNode (skeleton: ModelSkeleton) (state: ModelState) =
            let tree = skeleton.TreeView
            let wanted = state.SelectedNode
                         |> Option.bind (fun tag -> findNode tag tree.Nodes)
                         |> Option.toObj
 
            if tree.SelectedNode <> wanted
            then tree.SelectedNode <- wanted

        let render (skeleton: ModelSkeleton) (old: ModelState) (current: ModelState) : unit =
            let treeChanged = treeChanged old current

            // Vykreslím strom, pokud se načte či se klikne na operace / atributy / archetypy 
            if treeChanged
            then renderTree skeleton current
 
            // Sesynchronizuji vybraný uzel v UI, pokud uživatel klikl na nový či se sestavil strom
            if treeChanged || old.SelectedNode <> current.SelectedNode
            then synchronizeSelectedNode skeleton current
 
            // Zobrazím vlastnosti a případně vazby, pokud se načetl
            // nový strom či pokud uživatel klikl na nový uzel
            if old.SelectedNode <> current.SelectedNode || loadedNodeChanged old current
            then renderPanels skeleton current
 
