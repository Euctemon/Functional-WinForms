namespace KlesliEntities

/// Takzvaný phantom type, který využívá typovou proměnnou jako označení.
/// Tento typ se hodí k rozlišení identifikátorů mající stejný typ jako například
/// klíče založené na id v kontextu.
[<Struct>]
type Id<'T> = Id of int