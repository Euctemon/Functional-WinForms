namespace KlesliApplication

open KlesliEntities
open System.Windows.Forms
open KlesliDatabase

[<System.Flags>]
type ShowFilter =
    | ShowAttributes = 1
    | ShowOperations = 2
    | ShowArchetypes = 4

type TreeTag =
    | TagElement of KlesliElement
    | TagAttribute of KlesliAttribute
    | TagOperation of KlesliOperation
    | TagArchetype of KlesliArchetype
    | TagEmpty

type ModelMessage =
    | AttributesChecked of bool
    | OperationsChecked of bool
    | ArchetypesChecked of bool
    | NodeClicked of TreeTag
    | FocusClicked
    | DefocusClicked

type ModelState = {
    ShowFilter: ShowFilter
    LoadedNode: RootedNode option
    SelectedNode: TreeTag option
    FocusedNode: Id<KlesliElement> option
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