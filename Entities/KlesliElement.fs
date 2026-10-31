namespace KlesliEntities

open KlesliSets

type KlesliElement () =
    member val Id = 0 with get, set
    member val Name = "" with get, set
    member val ParentId : System.Nullable<int> = System.Nullable() with get, set
    member val ArchetypeId : System.Nullable<int> = System.Nullable() with get, set
    member val Status = Status.Draft with get, set
    member val Description : string = "" with get, set