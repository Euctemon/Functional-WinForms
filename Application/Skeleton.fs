namespace KlesliApplication

type ModelState = {
    ShowState: ShowEnum
    Tree: KlesliEntities.KlesliNode
    Subtree: KlesliEntities.KlesliNode option
}

type ModelSkeleton = {
    AttributeCheckbox: System.Windows.Forms.CheckBox
    OperationCheckBox: System.Windows.Forms.CheckBox
    TreeView: System.Windows.Forms.TreeView
    Form: System.Windows.Forms.Form
}

module Skeleton =

    open System
    open System.Windows.Forms
    open KlesliEntities

    let private makeCheckbox (text: string) (check: bool) =
        new CheckBox(Text = text,
                        Checked = check,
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

    let private makeSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                            Orientation = Orientation.Horizontal,
                            FixedPanel = FixedPanel.Panel1,
                            IsSplitterFixed = true,
                            SplitterDistance = 56)

    let private makeForm () =
        new Form(Text = "Klesli tree viewer",
                 ClientSize = Drawing.Size(460, 520),
                 StartPosition = FormStartPosition.CenterScreen)

    let makeSkeleton () : ModelSkeleton =
        let form = makeForm ()

        let attributeCheckbox = makeCheckbox "Attributes" true
        let operationCheckbox = makeCheckbox "Operations" true

        let options = makeUpperPanel ()
        let treeView = makeTreeView ()
        let split = makeSplit ()

        options.Controls.AddRange [| attributeCheckbox :> Control ; operationCheckbox :> Control |]
        split.Panel1.Controls.Add options
        split.Panel2.Controls.Add treeView
        form.Controls.Add split

        {
            AttributeCheckbox = attributeCheckbox
            OperationCheckBox = operationCheckbox
            TreeView = treeView
            Form = form
        }