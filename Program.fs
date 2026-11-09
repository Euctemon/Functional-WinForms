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

    let context = DbContextOptionsBuilder<KlesliDbContext>()
                    .UseSqlite(connection)
                    .Options
                    |> fun o -> new KlesliDbContext(o)
    
    context.Database.EnsureCreated() |> ignore
    Fill.seedDatabase context

    let root = Pull.Untracked.elementById context 1
               |> Option.map (Tree.Untracked.fetchRootedNode context)

    let state = {
        ShowFilter = KlesliApplication.ShowFilter.ShowAttributes ||| KlesliApplication.ShowFilter.ShowOperations ||| KlesliApplication.ShowFilter.ShowArchetypes
        LoadedNode = root
        SelectedNode = None
        FocusedNode = None
    }

    let skeleton = KlesliApplication.Skeleton.makeSkeleton ()
    let wiring = KlesliApplication.Wiring.wireMainForm skeleton state
    
    Application.Run skeleton.Form
    0