namespace KlesliEntities

open KlesliSets

type KlesliAttribute () =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val ElementId = 0 with get, set
    member val Multiplicity = Multiplicity.One with get, set
    member val Visibility = Visibility.Public with get, set