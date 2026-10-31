namespace KlesliEntities

open KlesliSets

type KlesliConnector () =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val SourceId = 0 with get, set
    member val TargetId = 0 with get, set
    member val Kind = ConnectorKind.Association with get, set
    member val Notes = "" with get, set
