namespace KlesliApplication

open KlesliEntities
open KlesliDatabase
open System
open System.Windows.Forms
open System.Runtime.InteropServices

module private SkeletonConfiguration =

    let configureMainSplit (split: SplitContainer) =
        split.Panel1MinSize <- 300
        split.Panel2MinSize <- 200
        split.SplitterDistance <- 280

    let configureSideSplit (split: SplitContainer) =
        split.Panel1MinSize <- 200
        split.Panel2MinSize <- 200
        split.SplitterDistance <- split.Height / 2

module private SkeletonUnits =

    let makeTreeView () =
        new TreeView(Dock = DockStyle.Fill,
                     BorderStyle = BorderStyle.None,
                     ShowLines = false,
                     HideSelection = false,
                     ItemHeight = 26,
                     Indent = 22)

    let makeWrapPanel () =
        new Panel(Dock = DockStyle.Fill,
                  BackColor = Drawing.Color.White,
                  Padding = Padding(10,10,10,10),
                  Margin = Padding(10,10,10,10))

    let makeCheckbox (text: string) (check: bool) =
        new CheckBox(Text = text,
                     Checked = check,
                     AutoSize = true,
                     Margin = Padding(0,0,24,0))

    let makeButton (text: string) =
        new Button(Text = text,
                   AutoSize = true,
                   Margin = Padding(0,0,24,0))

    let makeUpperPanel () =
        new FlowLayoutPanel(Dock = DockStyle.Top,
                            Height = 70,
                            Padding = Padding(16, 14, 16, 8),
                            BackColor = Drawing.Color.WhiteSmoke)

    // levý panel si drží svoji velikost
    let makeMainSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                           Orientation = Orientation.Vertical,
                           FixedPanel = FixedPanel.Panel1,
                           SplitterWidth = 6)

    // oba panely se mění proporcionálně
    let makeSideSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                           Orientation = Orientation.Horizontal,
                           FixedPanel = FixedPanel.None,
                           SplitterWidth = 6)

    let makePropertyView () =
        new ListView(Dock = DockStyle.Fill,
                     CheckBoxes = false,
                     LabelEdit = false,
                     Sorting = SortOrder.None,
                     View = View.Details,
                     BorderStyle = BorderStyle.None)

    let makeTabControl () =
        new TabControl(Dock = DockStyle.Fill)

    let makeTabPage (name: string) =
        new TabPage(Name = name,
                    Text = name)

    let makeConnectorView () =
        new ListView(Dock = DockStyle.Fill,
                     CheckBoxes = false,
                     LabelEdit = false,
                     FullRowSelect = true,
                     Sorting = SortOrder.None,
                     View = View.Details,
                     BorderStyle = BorderStyle.None)

    let makeForm () =
        new Form(Text = "Klesli tree viewer",
                 ClientSize = Drawing.Size(800, 800),
                 StartPosition = FormStartPosition.CenterScreen)

module Skeleton =

    open SkeletonUnits

    let makeSkeleton () : ModelSkeleton =
        // options panel
        let attributeCheckbox = makeCheckbox "Attributes" true
        let operationCheckbox = makeCheckbox "Operations" true
        let archetypeCheckbox = makeCheckbox "Archetypes" true
        let focusButton = makeButton "Focus"
        let defocusButton = makeButton "Defocus"
        let optionsPanel = makeUpperPanel ()
        
        optionsPanel.Controls.AddRange [|
            attributeCheckbox :> Control
            operationCheckbox :> Control
            archetypeCheckbox :> Control
            focusButton :> Control
            defocusButton :> Control
        |]

        // connectors
        let tabControl = makeTabControl ()
        let inwardTab = makeTabPage "Inward"
        let inwardView = makeConnectorView ()
        let outwardTab = makeTabPage "Outward"
        let outwardView = makeConnectorView ()

        inwardView.Columns.AddRange [|
            new ColumnHeader(Text = "Name", Width = 50)
            new ColumnHeader(Text = "Kind", Width = 50)
            new ColumnHeader(Text = "Source", Width = 50)
        |]

        outwardView.Columns.AddRange [|
            new ColumnHeader(Text = "Name", Width = 50)
            new ColumnHeader(Text = "Kind", Width = 50)
            new ColumnHeader(Text = "Target", Width = 50)
        |]

        outwardTab.Controls.Add outwardView
        inwardTab.Controls.Add inwardView
        tabControl.TabPages.Add inwardTab
        tabControl.TabPages.Add outwardTab
        
        // properties
        let propertyView = makePropertyView ()

        propertyView.Columns.AddRange [|
            new ColumnHeader(Text = "Property", Width = 50)
            new ColumnHeader(Text = "Value", Width = 50)
        |]

        // tree view
        let wrapPanel = makeWrapPanel ()
        let treeView = makeTreeView ()

        wrapPanel.Controls.Add treeView

        // splits
        let mainSplit = makeMainSplit ()
        let sideSplit = makeSideSplit ()       
        
        mainSplit.Panel1.Controls.Add wrapPanel
        mainSplit.Panel2.Controls.Add sideSplit
        sideSplit.Panel1.Controls.Add propertyView
        sideSplit.Panel2.Controls.Add tabControl

        // main form
        let form = makeForm ()

        form.Controls.Add mainSplit
        form.Controls.Add optionsPanel
        
        form.Load.Add(fun _ ->
            SkeletonConfiguration.configureMainSplit mainSplit
            SkeletonConfiguration.configureSideSplit sideSplit
        )

        // model skeleton
        {
            AttributeCheckbox = attributeCheckbox
            OperationCheckBox = operationCheckbox
            ArchetypeCheckBox = archetypeCheckbox
            PropertyView = propertyView
            InConnectorView = inwardView
            OutConnectorView = outwardView
            FocusButton = focusButton
            DefocusButton = defocusButton
            TreeView = treeView
            Form = form
        }