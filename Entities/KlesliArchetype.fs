namespace KlesliEntities

    open KlesliSets

    type KlesliArchetype () =
        member val Id = 0 with get, set
        member val Name = "" with get, set
        member val Type = ArchetypeKind.Basic with get, set
