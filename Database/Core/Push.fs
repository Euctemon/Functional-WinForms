namespace KlesliDatabase

[<RequireQualifiedAccess>]
module Push =

    open KlesliDatabase
    open KlesliEntities

    let element (db: KlesliDbContext) (raw: KlesliElement) =
        let element = db.Elements
                        .Add(raw)
                        .Entity

        match db.SaveChanges() with
        | 1 -> Ok element
        | n -> Error n

    let attribute (db: KlesliDbContext) (raw: KlesliAttribute) =
        let attribute = db.Attributes
                          .Add(raw)
                          .Entity

        match db.SaveChanges() with
        | 1 -> Ok attribute
        | n -> Error n

    let operation (db: KlesliDbContext) (raw: KlesliOperation) =
        let operation = db.Operations
                          .Add(raw)
                          .Entity

        match db.SaveChanges() with
        | 1 -> Ok operation
        | n -> Error n

    let archetype (db: KlesliDbContext) (raw: KlesliArchetype) =
        let archetype = db.Archetypes
                          .Add(raw)
                          .Entity

        match db.SaveChanges() with
        | 1 -> Ok archetype
        | n -> Error n

    let connector (db: KlesliDbContext) (raw: KlesliConnector) =
        let connector = db.Connectors
                          .Add(raw)
                          .Entity

        match db.SaveChanges() with
        | 1 -> Ok connector
        | n -> Error n

[<RequireQualifiedAccess>]
module Connect =
    
    open KlesliDatabase
    open KlesliEntities

    let elementToElement (db: KlesliDbContext) (child: KlesliElement) (parent: KlesliElement) =
        child.ParentId <- parent.Id

        match db.SaveChanges() with
        | 1 -> Ok child
        | n -> Error n

    let elementToArchetype (db: KlesliDbContext) (element: KlesliElement) (archetype: KlesliArchetype) =
        element.ArchetypeId <- archetype.Id

        match db.SaveChanges() with
        | 1 -> Ok element
        | n -> Error n

    let attributeToElement (db: KlesliDbContext) (attribute: KlesliAttribute) (element: KlesliElement) =
        attribute.ElementId <- element.Id

        match db.SaveChanges() with
        | 1 -> Ok attribute
        | n -> Error n

    let operationToElement (db: KlesliDbContext) (operation: KlesliOperation) (element: KlesliElement) =
        operation.ElementId <- element.Id

        match db.SaveChanges() with
        | 1 -> Ok operation
        | n -> Error n

    let connectorToElements (db: KlesliDbContext) (connector: KlesliConnector) (source: KlesliElement) (target: KlesliElement) =
        connector.SourceId <- source.Id
        connector.TargetId <- target.Id

        match db.SaveChanges() with
        | 1 -> Ok connector
        | n -> Error n