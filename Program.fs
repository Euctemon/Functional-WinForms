open Microsoft.Data.Sqlite
open Microsoft.EntityFrameworkCore
open KlesliDatabase
open System.Windows.Forms
open KlesliApplication

[<EntryPoint; System.STAThread>]
let main _ =
    Application.SetHighDpiMode HighDpiMode.PerMonitorV2 |> ignore
    Application.EnableVisualStyles()
    Application.SetDefaultFont(new System.Drawing.Font("Segoe UI", 9f))
    Application.SetDefaultVisualStylesMode(VisualStylesMode.Net11);
    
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
            SelectedNodeTag = EmptyTag
            FocusedNodeTag = EmptyTag
            ConnectorNodeTag = EmptyTag
        }

        let skeleton = Skeleton.makeSkeleton ()
        let _ = Wiring.wireMainForm skeleton state
    
        Application.Run skeleton.Form
        0