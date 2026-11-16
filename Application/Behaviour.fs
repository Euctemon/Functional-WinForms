namespace KlesliApplication

module Behaviour =

    open KlesliEntities
    open KlesliDatabase
    open System.Drawing
    open System.Windows.Forms
    
    module Update =
        
        let private updateFlag (flag: ShowFilter) (check: bool) (current: ShowFilter) =
            if check
            then flag ||| current
            else ~~~flag &&& current

        let private normalizeModelState (state: ModelState) =
            let hidden =
                match state.SelectedNodeTag with
                | ElementTag _ -> false
                | AttributeTag _ -> not (state.ShowFilter.HasFlag ShowFilter.ShowAttributes)
                | OperationTag _ -> not (state.ShowFilter.HasFlag ShowFilter.ShowOperations)
                | ArchetypeTag _ -> not (state.ShowFilter.HasFlag ShowFilter.ShowArchetypes)
                | EmptyTag -> true
 
            if hidden
            then { state with SelectedNodeTag = EmptyTag }
            else state

        let updateModelState (message: ModelMessage) (state: ModelState) : ModelState =
            let updated =
                match message with
                | AttributesChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowAttributes check state.ShowFilter }
                | OperationsChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowOperations check state.ShowFilter }
                | ArchetypesChecked check -> { state with ShowFilter = updateFlag ShowFilter.ShowArchetypes check state.ShowFilter }
                | NodeClicked tag ->
                    if state.SelectedNodeTag <> tag
                    then { state with SelectedNodeTag = tag; ConnectorNodeTag = EmptyTag }
                    else state
                | FocusClicked ->
                    match state.SelectedNodeTag with
                    | ElementTag element -> { state with FocusedNodeTag = state.SelectedNodeTag }
                    | _ -> state
                | DefocusClicked -> { state with FocusedNodeTag = EmptyTag }
                | ConnectorClicked tag -> { state with ConnectorNodeTag = tag }
        
            normalizeModelState updated

    module Render =

        let rec private findNode (nodes: TreeNodeCollection) (tag: NodeTag) =
            nodes
            |> Seq.cast<TreeNode>
            |> Seq.tryPick (fun node ->
                if TreeNodeMapping.tagOf node = tag
                then Some node
                else findNode node.Nodes tag)

        let private treeChanged (old: ModelState) (current: ModelState) =
            old.ShowFilter <> current.ShowFilter ||
            old.FocusedNodeTag <> current.FocusedNodeTag ||
            old.Root <> current.Root

        let private renderTree (skeleton: ModelSkeleton) (state: ModelState) =
            skeleton.TreeView.BeginUpdate ()
            skeleton.TreeView.Nodes.Clear ()

            state.FocusedNodeTag
            |> function | ElementTag id -> Some id
                        | _ -> None
            |> Option.defaultValue state.Root
            |> TreeNodeMapping.entityNode state.ShowFilter state.Context
            |> Option.map (skeleton.TreeView.Nodes.Add)
            |> ignore

            skeleton.TreeView.ExpandAll ()
            skeleton.TreeView.EndUpdate ()

        let private renderProperties (skeleton: ModelSkeleton) (context: Context) (tag: NodeTag) =
            match tag with
            | ElementTag elementId -> ListViewMapping.elementPropertiesFill elementId context skeleton.PropertyView
            | AttributeTag attributeId -> ListViewMapping.attributePropertiesFill attributeId context skeleton.PropertyView
            | OperationTag operationId -> ListViewMapping.operationPropertiesFill operationId context skeleton.PropertyView
            | ArchetypeTag archetypeId -> ListViewMapping.archetypePropertiesFill archetypeId context skeleton.PropertyView
            | EmptyTag -> ListViewMapping.clearProperties skeleton.PropertyView

        let private renderConnectors (skeleton: ModelSkeleton) (context: Context) (tag: NodeTag) =
            match tag with
            | ElementTag elementId ->
                match context.Elements.TryFind elementId with
                | Some element -> 
                    ListViewMapping.inwardConnectorsFill element context skeleton.InConnectorView
                    ListViewMapping.outwardConnectorsFill element context skeleton.OutConnectorView
                | None ->
                    ListViewMapping.clearConnectors skeleton.InConnectorView
                    ListViewMapping.clearConnectors skeleton.OutConnectorView
            | _ ->
                ListViewMapping.clearConnectors skeleton.InConnectorView
                ListViewMapping.clearConnectors skeleton.OutConnectorView

        let private synchronizeSelectedNode (skeleton: ModelSkeleton) (state: ModelState) =
            let tree = skeleton.TreeView
            let wanted = state.SelectedNodeTag
                         |> findNode tree.Nodes
                         |> Option.toObj
 
            if tree.SelectedNode <> wanted
            then tree.SelectedNode <- wanted

        let private synchronizeConnectorNode (skeleton: ModelSkeleton) (old: ModelState) (current: ModelState) =
            let tree = skeleton.TreeView

            old.ConnectorNodeTag
            |> findNode tree.Nodes
            |> Option.iter (fun node -> node.BackColor <- Color.Empty)

            current.ConnectorNodeTag
            |> findNode tree.Nodes
            |> Option.iter (fun node ->
                node.BackColor <- Color.Coral
                node.EnsureVisible ())

        let render (skeleton: ModelSkeleton) (old: ModelState) (current: ModelState) : unit =
            let treeChanged = treeChanged old current

            // Vykreslím strom, pokud se načte či se klikne na operace / atributy / archetypy 
            if treeChanged
            then renderTree skeleton current
 
            // Sesynchronizuji vybraný uzel v UI, pokud uživatel klikl na nový či se sestavil strom
            if treeChanged || old.SelectedNodeTag <> current.SelectedNodeTag
            then synchronizeSelectedNode skeleton current
 
            //// Zobrazím druhý konec vazby ve stromě
            if treeChanged || old.SelectedNodeTag <> current.SelectedNodeTag
                           || old.ConnectorNodeTag <> current.ConnectorNodeTag
            then synchronizeConnectorNode skeleton old current

            // Zobrazím vlastnosti a případně vazby, pokud se načetl
            // nový strom či pokud uživatel klikl na nový uzel
            if old.SelectedNodeTag <> current.SelectedNodeTag || old.Root <> current.Root
            then
                renderProperties skeleton current.Context current.SelectedNodeTag
                renderConnectors skeleton current.Context current.SelectedNodeTag
 
