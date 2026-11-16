namespace KlesliApplication

open KlesliEntities
open System.Windows.Forms
open KlesliDatabase

[<System.Flags>]
type ShowFilter =
    | ShowAttributes = 1
    | ShowOperations = 2
    | ShowArchetypes = 4

type NodeTag =
    | ElementTag of Id<KlesliElement>
    | AttributeTag of Id<KlesliAttribute>
    | OperationTag of Id<KlesliOperation>
    | ArchetypeTag of Id<KlesliArchetype>
    | EmptyTag

type ModelMessage =
    | AttributesChecked of bool
    | OperationsChecked of bool
    | ArchetypesChecked of bool
    | NodeClicked of NodeTag
    | ConnectorClicked of NodeTag
    | FocusClicked
    | DefocusClicked

type ModelState = {
    ShowFilter: ShowFilter
    Root: Id<KlesliElement>
    Context: Context
    SelectedNodeTag: NodeTag
    FocusedNodeTag: NodeTag
    ConnectorNodeTag: NodeTag
}

type ModelSkeleton = {
    AttributeCheckbox: CheckBox
    OperationCheckBox: CheckBox
    ArchetypeCheckBox: CheckBox
    PropertyView: ListView
    InConnectorView: ListView
    OutConnectorView: ListView
    FocusButton: Button
    DefocusButton: Button
    TreeView: TreeView
    Form: Form
}