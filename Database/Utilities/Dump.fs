namespace KlesliDatabase

module Dump =
    
    open Microsoft.Data.Sqlite

    let private formatField (reader: SqliteDataReader) (i: int) =
        if reader.IsDBNull i
        then "NULL"
        else string (reader.GetValue i)

    let readTableNames (connection: SqliteConnection) =
        let command = connection.CreateCommand()
        command.CommandText <- "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'"
        let reader = command.ExecuteReader()
        
        seq {
            while reader.Read() do
                yield reader.GetString 0
        }

    let readTableRows (connection: SqliteConnection) (table: string) =
        let command = connection.CreateCommand()
        command.CommandText <- $"SELECT * FROM \"{table}\" ORDER BY 1"
        let reader = command.ExecuteReader()
        
        let cols = reader.GetName
                   |> Seq.init reader.FieldCount
                   |> String.concat " | "

        seq {
            yield $"{table} | ({cols})"

            while reader.Read() do
                yield formatField reader
                      |> List.init reader.FieldCount
                      |> String.concat " | "
        }