namespace KlesliApplication

open KlesliEntities
open KlesliDatabase
open System.Windows.Forms

module Behaviour =
    
    let private setFlag (flag: Show) (check: bool) (current: Show) =
        if check
        then flag ||| current
        else ~~~flag &&& current

    let private focusClicked (tag: TreeTag) (state: ModelState) =
        let message text = MessageBox.Show(text, "Focus", MessageBoxButtons.OK, MessageBoxIcon.Information)
                           |> ignore

        match tag with
        | TagElement element -> { state with Focus = Some (Tree.elementId element) }
        | TagAttribute _ -> message "Cannot focus on attribute"; state
        | TagOperation _ -> message "Cannot focus on operation"; state
        | TagArchetype _ -> message "Cannot focus on archetype"; state
        | TagEmpty -> message "Focus failed"; state

    let update (message: ModelMessage) (state: ModelState) : ModelState =
        match message with
        | AttributesChecked check -> { state with Show = setFlag Show.ShowAttributes check state.Show }
        | OperationsChecked check -> { state with Show = setFlag Show.ShowOperations check state.Show }
        | ArchetypesChecked check -> { state with Show = setFlag Show.ShowArchetypes check state.Show }
        | NodeClicked tag -> { state with ClickedNode = Some tag }
        | FocusClicked tag -> focusClicked tag state
        | DefocusClicked -> { state with Focus = None }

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
        | TagAttribute attribute ->
                ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
        | TagOperation operation ->
                ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
        | TagArchetype archetype ->
                ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView
        | TagEmpty ->
                ListViewMapping.connectorViewsClear skeleton.InConnectorView skeleton.OutConnectorView

    let render (skeleton: ModelSkeleton) (state: ModelState) : unit =
        skeleton.TreeView.Nodes.Clear ()

        match state.Root with
        | None -> ()
        | Some root ->
            
            state.Focus
            |> Option.defaultValue root.RootId
            |> TreeNodeMapping.entityNode state.Show root.Context
            |> Option.map (skeleton.TreeView.Nodes.Add)
            |> ignore
        
            match state.ClickedNode with
            | None -> ()
            | Some node ->
                renderProperties skeleton node
                renderConnectors skeleton root.Context node

            skeleton.TreeView.ExpandAll () |> ignore