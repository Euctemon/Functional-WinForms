open Microsoft.Data.Sqlite
open Microsoft.EntityFrameworkCore
open KlesliEntities
open KlesliDatabase
open System
open System.IO
open System.Drawing
open System.Windows.Forms
open KlesliApplication

[<EntryPoint; System.STAThread>]
let main _ =
    Application.SetHighDpiMode HighDpiMode.PerMonitorV2 |> ignore
    Application.EnableVisualStyles()
    Application.SetDefaultFont(new System.Drawing.Font("Segoe UI", 9f))
    
    let connection = new SqliteConnection("Data Source=:memory:;Foreign Keys= true")
    connection.Open()

    let dbContext = DbContextOptionsBuilder<KlesliDbContext>()
                     .UseSqlite(connection)
                     .Options
                     |> fun o -> new KlesliDbContext(o)
    
    dbContext.Database.EnsureCreated() |> ignore
    Fill.seedDatabase dbContext

    match Pull.Untracked.elementById dbContext 1 with
    | None -> 0
    | Some element ->
        let context = Tree.Untracked.addContext dbContext (Tree.emptyContext ()) element

        let state = {
            ShowFilter = ShowFilter.ShowAttributes ||| ShowFilter.ShowOperations ||| ShowFilter.ShowArchetypes
            Root = Tree.elementId element
            Context = context
            SelectedNodeTag = NodeTag.EmptyTag
            FocusedNodeTag = NodeTag.EmptyTag
            ConnectorNodeTag = NodeTag.EmptyTag
        }

        let skeleton = KlesliApplication.Skeleton.makeSkeleton ()
        let wiring = KlesliApplication.Wiring.wireMainForm skeleton state
    
        Application.Run skeleton.Form
        0