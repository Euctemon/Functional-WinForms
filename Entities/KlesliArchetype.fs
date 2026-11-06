namespace KlesliEntities

type KlesliArchetype () =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val Kind = ArchetypeKind.Basic with get, set
