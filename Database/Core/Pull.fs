namespace KlesliDatabase

[<RequireQualifiedAccess>]
module Pull =

    open KlesliDatabase
    open KlesliEntities
    open Microsoft.EntityFrameworkCore
    
    module Untracked =

        let elementById (db : KlesliDbContext) (elementId : int) =    
            query {
                for element in db.Elements do
                where (element.Id = elementId)
            } |> Seq.tryHead

        let attributeById (db: KlesliDbContext) (attributeId: int) =
            query {
                for attribute in db.Attributes do
                where (attribute.Id = attributeId)
            } |> Seq.tryHead

        let operationById (db: KlesliDbContext) (operationId: int) =
            query {
                for operation in db.Operations do
                where (operation.Id = operationId)
                } |> Seq.tryHead

        let connectorById (db: KlesliDbContext) (connectorId: int) =
            query {
                for conenctor in db.Connectors do
                where (conenctor.Id = connectorId)
            } |> Seq.tryHead

        let archetypeById (db: KlesliDbContext) (archetypeId: int) =
            query {
                for archetype in db.Archetypes do
                where (archetype.Id = archetypeId)
            } |> Seq.tryHead

        let elements (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for element in db.Elements do
                where (element.ParentId = System.Nullable parent.Id)
                sortBy element.Id
            }

        let attributes (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for attribute in db.Attributes do
                where (attribute.ElementId = parent.Id)
                sortBy attribute.Id
            }

        let operations (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for operation in db.Operations do
                where (operation.ElementId = parent.Id)
                sortBy operation.Id
            }

        let connectors (db: KlesliDbContext) (element: KlesliElement) =
            query {
                for connector in db.Connectors do
                where (connector.SourceId = element.Id || connector.TargetId = element.Id)
                sortBy connector.Id
            }

        let archetype (db: KlesliDbContext) (element: KlesliElement) =
            query {
                for archetype in db.Archetypes do
                where (System.Nullable archetype.Id = element.ArchetypeId)
            } |> Seq.tryHead

    module Tracked =

        let elementById (db : KlesliDbContext) (elementId : int) =    
            query {
                for element in db.Elements.AsTracking() do
                where (element.Id = elementId)
            } |> Seq.tryHead

        let attributeById (db: KlesliDbContext) (attributeId: int) =
            query {
                for attribute in db.Attributes.AsTracking() do
                where (attribute.Id = attributeId)
            } |> Seq.tryHead

        let operationById (db: KlesliDbContext) (operationId: int) =
            query {
                for operation in db.Operations.AsTracking() do
                where (operation.Id = operationId)
                } |> Seq.tryHead

        let connectorById (db: KlesliDbContext) (connectorId: int) =
            query {
                for conenctor in db.Connectors.AsTracking() do
                where (conenctor.Id = connectorId)
            } |> Seq.tryHead

        let archetypeById (db: KlesliDbContext) (archetypeId: int) =
            query {
                for archetype in db.Archetypes.AsTracking() do
                where (archetype.Id = archetypeId)
            } |> Seq.tryHead

        let elements (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for element in db.Elements.AsTracking() do
                where (element.ParentId = System.Nullable parent.Id)
                sortBy element.Id
            }

        let attributes (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for attribute in db.Attributes.AsTracking() do
                where (attribute.ElementId = parent.Id)
                sortBy attribute.Id
            }

        let operations (db: KlesliDbContext) (parent: KlesliElement) =
            query {
                for operation in db.Operations.AsTracking() do
                where (operation.ElementId = parent.Id)
                sortBy operation.Id
            }

        let connectors (db: KlesliDbContext) (element: KlesliElement) =
            query {
                for connector in db.Connectors.AsTracking() do
                where (connector.SourceId = element.Id || connector.TargetId = element.Id)
                sortBy connector.Id
            }

        let archetype (db: KlesliDbContext) (element: KlesliElement) =
            query {
                for archetype in db.Archetypes.AsTracking() do
                where (System.Nullable archetype.Id = element.ArchetypeId)
            } |> Seq.tryHead