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

    Dump.readTableNames connection
    |> Seq.collect (Dump.readTableRows connection)
    |> String.concat "\n"
    |> MessageBox.Show
    |> ignore

    let tree = Pull. context 1
               |> Option.defaultValue (new KlesliElement(Name = "failed root"))
               |> fun e -> {Element = e; Attributes = []; Operations = []; SubElements = []}

    let state = {
        ShowState = KlesliApplication.ShowEnum.ShowAttributes ||| KlesliApplication.ShowEnum.ShowOperations
        Tree = tree
        Subtree = None
    }

    let skeleton = KlesliApplication.Skeleton.makeSkeleton ()
    let wiring = KlesliApplication.Wiring.wireMainForm skeleton state
    
    Application.Run skeleton.Form
    0