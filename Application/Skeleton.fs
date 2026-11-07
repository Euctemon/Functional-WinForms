namespace KlesliApplication

open KlesliEntities
open KlesliDatabase
open System
open System.Windows.Forms
open System.Runtime.InteropServices

type ModelState = {
    Show: Show
    Root: RootedNode option
    Focus: Id<KlesliElement> option
}

type ModelSkeleton = {
    AttributeCheckbox: CheckBox
    OperationCheckBox: CheckBox
    ArchetypeCheckBox: CheckBox
    PropertyView: ListView
    ConnectorView: ListView
    FocusButton: Button
    DefocusButton: Button
    TreeView: TreeView
    Form: Form
}

module private NativeConfiguration =
    [<DllImport("uxtheme.dll", CharSet = CharSet.Unicode)>]
    extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList)

    [<DllImport("user32.dll")>]
    extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow)

module private SkeletonConfiguration =

    let configureMainSplit (split: SplitContainer) =
        split.Panel1MinSize <- 300
        split.Panel2MinSize <- 200
        split.SplitterDistance <- 280

    let configureSideSplit (split: SplitContainer) =
        split.Panel1MinSize <- 200
        split.Panel2MinSize <- 200
        split.SplitterDistance <- split.Height / 2

    let configurePropertyListView (view: ListView) =
        view.Columns.Add("Property", -1) |> ignore
        view.Columns.Add("Value", -2) |> ignore

    let configureConnectorListView (view: ListView) =
        view.Columns.Add("Name", -1) |> ignore
        view.Columns.Add("Kind", -1) |> ignore
        view.Columns.Add("Target", -2) |> ignore

module Skeleton =

    let private makeBareTreeView () =
        new TreeView(Dock = DockStyle.Fill,
                     BorderStyle = BorderStyle.None,
                     ShowLines = false,
                     HideSelection = false,
                     ItemHeight = 26,
                     Indent = 22)

    let private makeTreeView () =
        let treeView = makeBareTreeView ()

        treeView.HandleCreated.Add(fun _ ->
            NativeConfiguration.SetWindowTheme(treeView.Handle, "explorer", null)
            |> ignore
        )

        treeView

    let private makeWrapPanel () =
        new Panel(Dock = DockStyle.Fill,
                  BackColor = Drawing.Color.White,
                  Padding = Padding(10,10,10,10),
                  Margin = Padding(10,10,10,10))

    let private makeCheckbox (text: string) (check: bool) =
        new CheckBox(Text = text,
                     Checked = check,
                     AutoSize = true,
                     Margin = Padding(0,0,24,0))

    let private makeButton (text: string) =
        new Button(Text = text,
                   AutoSize = true,
                   Margin = Padding(0,0,24,0))

    let private makeUpperPanel () =
        new FlowLayoutPanel(Dock = DockStyle.Top,
                            Height = 70,
                            Padding = Padding(16, 14, 16, 8),
                            BackColor = Drawing.Color.WhiteSmoke)

    // levý panel si drží svoji velikost
    let private makeMainSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                        Orientation = Orientation.Vertical,
                        FixedPanel = FixedPanel.Panel1,
                        SplitterWidth = 6)


    // oba panely se mění proporcionálně
    let private makeSideSplit () =
        new SplitContainer(Dock = DockStyle.Fill,
                           Orientation = Orientation.Horizontal,
                           FixedPanel = FixedPanel.None,
                           SplitterWidth = 6)

    let private makeConnectorPanel () =
        new Panel(Dock = DockStyle.Fill,
                  BackColor = Drawing.Color.White)

    let private makePropertyView () =
        new ListView(Dock = DockStyle.Fill,
                     CheckBoxes = false,
                     LabelEdit = false,
                     Sorting = SortOrder.None,
                     View = View.Details,
                     BorderStyle = BorderStyle.None
        )

    let private makeConnectorView () =
        new ListView(Dock = DockStyle.Fill,
                     CheckBoxes = false,
                     LabelEdit = false,
                     FullRowSelect = true,
                     Sorting = SortOrder.None,
                     View = View.Details,
                     BorderStyle = BorderStyle.None
        )

    let private makeForm () =
        new Form(Text = "Klesli tree viewer",
                 ClientSize = Drawing.Size(800, 800),
                 StartPosition = FormStartPosition.CenterScreen)

    let makeSkeleton () : ModelSkeleton =
        // options panel
        let attributeCheckbox = makeCheckbox "Attributes" true
        let operationCheckbox = makeCheckbox "Operations" true
        let archetypeCheckbox = makeCheckbox "Archetypes" true
        let focusButton = makeButton "Focus"
        let defocusButton = makeButton "Defocus"

        let options = makeUpperPanel ()
        
        options.Controls.AddRange [|
            attributeCheckbox :> Control
            operationCheckbox :> Control
            archetypeCheckbox :> Control
            focusButton :> Control
            defocusButton :> Control
            |]

        // tree view, properties a connectors
        let wrapPanel = makeWrapPanel ()
        let treeView = makeTreeView ()

        let propertyView = makePropertyView ()
        let connectorView = makeConnectorView ()

        let mainSplit = makeMainSplit ()
        let sideSplit = makeSideSplit ()
                
        wrapPanel.Controls.Add treeView
        mainSplit.Panel1.Controls.Add wrapPanel
        mainSplit.Panel2.Controls.Add sideSplit

        sideSplit.Panel1.Controls.Add propertyView
        sideSplit.Panel2.Controls.Add connectorView

        // main form
        let form = makeForm ()

        form.Controls.Add mainSplit
        form.Controls.Add options
        
        form.Load.Add(fun _ ->
            SkeletonConfiguration.configureMainSplit mainSplit
            SkeletonConfiguration.configureSideSplit sideSplit
            SkeletonConfiguration.configurePropertyListView propertyView
            SkeletonConfiguration.configureConnectorListView connectorView
        )

        // model skeleton
        {
            AttributeCheckbox = attributeCheckbox
            OperationCheckBox = operationCheckbox
            ArchetypeCheckBox = archetypeCheckbox
            PropertyView = propertyView
            ConnectorView = connectorView
            FocusButton = focusButton
            DefocusButton = defocusButton
            TreeView = treeView
            Form = form
        }