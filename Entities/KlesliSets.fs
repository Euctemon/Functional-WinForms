namespace KlesliEntities

    module KlesliSets =

        open Microsoft.FSharp.Reflection
        open Microsoft.EntityFrameworkCore.Storage.ValueConversion

        let private unionCases<'T> () : 'T list =
            FSharpType.GetUnionCases(typeof<'T>)
            |> Array.map (fun c -> FSharpValue.MakeUnion(c, [||]) :?> 'T)
            |> List.ofArray

        [<RequireQualifiedAccess>]
        type Status =
        | Draft
        | Approved
        | Deprecated

        module Status =
            let toString = function
                | Status.Draft      -> "Draft"
                | Status.Approved   -> "Approved"
                | Status.Deprecated -> "Deprecated"
            
            let parse (s: string) =
                unionCases<Status> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue Status.Draft

        type StatusConverter () =
             inherit ValueConverter<Status, string>(Status.toString, Status.parse)

        [<RequireQualifiedAccess>]
        type Visibility =
        | Public
        | Protected
        | Private

        module Visibility =
            let toString = function
                | Visibility.Public    -> "Public"
                | Visibility.Protected -> "Protected"
                | Visibility.Private   -> "Private"

            let parse (s: string) =
                unionCases<Visibility> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue Visibility.Public

        type VisibilityConverter () =
             inherit ValueConverter<Visibility, string>(Visibility.toString, Visibility.parse)

        [<RequireQualifiedAccess>]
        type Multiplicity =
        | One
        | ZeroOrOne
        | ZeroOrMore
        | OneOrMore

        module Multiplicity =
            let toString = function
                | Multiplicity.One        -> "1"
                | Multiplicity.ZeroOrOne  -> "0..1"
                | Multiplicity.ZeroOrMore -> "0..*"
                | Multiplicity.OneOrMore  -> "1..*"

            let parse (s: string) =
                unionCases<Multiplicity> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue Multiplicity.One

        type MultiplicityConverter () =
             inherit ValueConverter<Multiplicity, string>(Multiplicity.toString, Multiplicity.parse)

        [<RequireQualifiedAccess>]
        type Scope =
        | Static
        | Instance
        
        module Scope =
            let toString = function
                | Scope.Static   -> "Static"
                | Scope.Instance -> "Instance"

            let parse (s: string) =
                unionCases<Scope> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue Scope.Static

        type ScopeConverter () =
             inherit ValueConverter<Scope, string>(Scope.toString, Scope.parse)

        [<RequireQualifiedAccess>]
        type ConnectorKind =
        | Association
        | Dependency
        | Flow
        | Reference

        module ConnectorKind =
            let toString = function
                | ConnectorKind.Association -> "Association"
                | ConnectorKind.Dependency  -> "Dependency"
                | ConnectorKind.Flow        -> "Flow"
                | ConnectorKind.Reference   -> "Reference"

            let parse (s: string) =
                unionCases<ConnectorKind> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue ConnectorKind.Association

        type ConnectorKindConverter () =
             inherit ValueConverter<ConnectorKind, string>(ConnectorKind.toString, ConnectorKind.parse)

        [<RequireQualifiedAccess>]
        type ArchetypeKind =
        | Basic
        | Principal
        | Mirroring

        module ArchetypeKind =
            let toString = function
                | ArchetypeKind.Basic -> "Basic"
                | ArchetypeKind.Principal -> "Principal"
                | ArchetypeKind.Mirroring -> "Mirroring"

            let parse (s: string) =
                unionCases<ArchetypeKind> ()
                |> List.tryFind (fun c -> toString c = s)
                |> Option.defaultValue ArchetypeKind.Basic

        type ArchetypeKindConverter () =
             inherit ValueConverter<ArchetypeKind, string>(ArchetypeKind.toString, ArchetypeKind.parse)