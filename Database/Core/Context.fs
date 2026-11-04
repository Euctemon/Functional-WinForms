namespace KlesliDatabase

open System
open System.Collections.Generic
open Microsoft.EntityFrameworkCore
open Microsoft.Data.Sqlite
open KlesliEntities
open KlesliProperties

type KlesliDbContext(options: DbContextOptions<KlesliDbContext>) =
    inherit DbContext(options)

    member this.Elements = this.Set<KlesliElement>()
    member this.Attributes = this.Set<KlesliAttribute>()
    member this.Operations = this.Set<KlesliOperation>()
    member this.Archetypes = this.Set<KlesliArchetype>()
    member this.Connectors = this.Set<KlesliConnector>()

    // Sledování entity je defaultně vypnuté. To znamená, že vrácená entitu nelze
    // změnit a uložit, což je výhodné pro pouhé zobrazení ve vizuální části.
    override this.OnConfiguring (optionsBuilder: DbContextOptionsBuilder): unit = 
        optionsBuilder
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            |> ignore

    override this.OnModelCreating(modelBuilder: ModelBuilder) =
        modelBuilder
            .Entity<KlesliElement>()
            .HasOne<KlesliElement>()
            .WithMany()
            .HasForeignKey("ParentId")
            .OnDelete(DeleteBehavior.Restrict) // refuse to delete a parent that has children
            |> ignore

        modelBuilder
            .Entity<KlesliAttribute>()
            .HasOne<KlesliElement>()
            .WithMany()
            .HasForeignKey("ElementId")
            |> ignore

        modelBuilder
            .Entity<KlesliOperation>()
            .HasOne<KlesliElement>()
            .WithMany()
            .HasForeignKey("ElementId")
            |> ignore

        modelBuilder
            .Entity<KlesliElement>()
            .HasOne<KlesliArchetype>()
            .WithMany()
            .HasForeignKey("ArchetypeId")
            .OnDelete(DeleteBehavior.Restrict) // can't delete an archetype that is still in use
            |> ignore

        modelBuilder
            .Entity<KlesliArchetype>()
            .HasIndex("Name")
            .IsUnique() // no two archetypes with the same name
            |> ignore

        modelBuilder
            .Entity<KlesliConnector>()
            .HasOne<KlesliElement>()
            .WithMany()
            .HasForeignKey("SourceId")
            .OnDelete(DeleteBehavior.Restrict) // refuse to delete an element that has connectors
            |> ignore

        modelBuilder
            .Entity<KlesliConnector>()
            .HasOne<KlesliElement>()
            .WithMany()
            .HasForeignKey("TargetId")
            .OnDelete(DeleteBehavior.Restrict) // refuse to delete an element that has connectors
            |> ignore

    override this.ConfigureConventions(configurationBuilder: ModelConfigurationBuilder) =
        configurationBuilder
            .Properties<Status>()
            .HaveConversion<StatusConverter>()
            |> ignore

        configurationBuilder
            .Properties<Visibility>()
            .HaveConversion<VisibilityConverter>()
            |> ignore

        configurationBuilder
            .Properties<Multiplicity>()
            .HaveConversion<MultiplicityConverter>()
            |> ignore

        configurationBuilder
            .Properties<Scope>()
            .HaveConversion<ScopeConverter>()
            |> ignore

        configurationBuilder
            .Properties<ConnectorKind>()
            .HaveConversion<ConnectorKindConverter>()
            |> ignore

        configurationBuilder
            .Properties<ArchetypeKind>()
            .HaveConversion<ArchetypeKindConverter>()
            |> ignore