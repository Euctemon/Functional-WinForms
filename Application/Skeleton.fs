namespace KlesliApplication

open KlesliEntities
open KlesliDatabase
open System.Windows.Forms

type ModelState = {
    Show: Show
    Root: RootedNode option
    Focus: Id<KlesliElement> option
}

type ModelSkeleton = {
    AttributeCheckbox: CheckBox
    OperationCheckBox: CheckBox
    ArchetypeCheckBox: CheckBox
    FocusButton: Button
    DefocusButton: Button
    TreeView: TreeView
    Form: Form
}

module Skeleton =

    open System

    let private makeCheckbox (text: string) (check: bool) =
        new CheckBox(Text = text,
                     Checked = check,
                     AutoSize = true,
                     Margin = Padding(0,0,24,0))

    let private makeButton (text: string) =
        new Button(Text = text,
                   AutoSize = true,
                   Margin = Padding(0,0,24,0))

    let private makeTreeView () =
        new TreeView(Dock = DockStyle.Fill,
                     BorderStyle = BorderStyle.None,
                     ShowLines = false,
                     HideSelection = false,
                     ItemHeight = 26,
                     Indent = 22)

    let private makeUpperPanel () =
        new FlowLayoutPanel(Dock = DockStyle.Fill,
                            Padding = Padding(16, 14, 16, 8),
                            BackColor = Drawing.Color.WhiteSmoke)

    let private makeHorizontalSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                            Orientation = Orientation.Horizontal,
                            FixedPanel = FixedPanel.Panel1,
                            IsSplitterFixed = true,
                            SplitterDistance = 56)

    let private makeForm () =
        new Form(Text = "Klesli tree viewer",
                 ClientSize = Drawing.Size(800, 800),
                 StartPosition = FormStartPosition.CenterScreen)

    let makeSkeleton () : ModelSkeleton =
        let form = makeForm ()

        let attributeCheckbox = makeCheckbox "Attributes" true
        let operationCheckbox = makeCheckbox "Operations" true
        let archetypeCheckbox = makeCheckbox "Archetypes" true
        let focusButton = makeButton "Focus"
        let defocusButton = makeButton "Defocus"

        let options = makeUpperPanel ()
        let treeView = makeTreeView ()
        let split = makeHorizontalSplit ()

        options.Controls.AddRange [|
            attributeCheckbox :> Control;
            operationCheckbox :> Control;
            archetypeCheckbox :> Control;
            focusButton :> Control;
            defocusButton :> Control
            |]

        split.Panel1.Controls.Add options
        split.Panel2.Controls.Add treeView
        form.Controls.Add split

        {
            AttributeCheckbox = attributeCheckbox
            OperationCheckBox = operationCheckbox
            ArchetypeCheckBox = archetypeCheckbox
            FocusButton = focusButton
            DefocusButton = defocusButton
            TreeView = treeView
            Form = form
        }