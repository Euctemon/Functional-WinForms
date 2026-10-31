namespace KlesliEntities

open KlesliSets

type KlesliOperation () =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val ElementId = 0 with get, set
    member val Scope = Scope.Instance with get, set
    member val Visibility = Visibility.Public with get, set