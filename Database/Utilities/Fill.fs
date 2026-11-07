namespace KlesliDatabase

module Fill =
    
    open KlesliEntities
    open KlesliProperties

    type private tree =
        | TElem of KlesliElement * tree list
        | TAttr of KlesliAttribute
        | TOper of KlesliOperation
    
    let private elem name status description children =
        TElem <| (KlesliElement(Name = name, Status = status, Description = description), children)
        
    let private attr name multiplicity visibility =
        TAttr <| KlesliAttribute(Name = name, Multiplicity = multiplicity, Visibility = visibility)

    let private oper name scope visibility =
        TOper <| KlesliOperation(Name = name, Scope = scope, Visibility = visibility)
        
    let private shopTree () =
        elem "Shop" Status.Approved "Domain model of the online shop" [
            elem "Catalog" Status.Approved "Products and their categorisation" [
                elem "Product" Status.Approved "A sellable item" [
                    attr "sku" Multiplicity.One Visibility.Public
                    attr "title" Multiplicity.One Visibility.Public
                    attr "price" Multiplicity.One Visibility.Public
                    attr "tags" Multiplicity.ZeroOrMore Visibility.Public
                    attr "costPrice" Multiplicity.One Visibility.Private
                    oper "applyDiscount" Scope.Instance Visibility.Public
                    oper "fromSku" Scope.Static Visibility.Public
                ]
                elem "Category" Status.Approved "Groups products into a hierarchy" [
                    attr "name" Multiplicity.One Visibility.Public
                    attr "parentCategory" Multiplicity.ZeroOrOne Visibility.Public
                    oper "listProducts" Scope.Instance Visibility.Public
                ]
            ]
            elem "Ordering" Status.Draft "Placing and managing orders" [
                elem "Order" Status.Draft "A customer's purchase" [
                    attr "orderNumber" Multiplicity.One Visibility.Public
                    attr "lines" Multiplicity.OneOrMore Visibility.Public
                    attr "createdAt" Multiplicity.One Visibility.Public
                    attr "discountCode" Multiplicity.ZeroOrOne Visibility.Private
                    oper "total" Scope.Instance Visibility.Public
                    oper "cancel" Scope.Instance Visibility.Public
                    oper "validate" Scope.Instance Visibility.Private
                ]
                elem "OrderLine" Status.Draft "One product and quantity within an order" [
                    attr "quantity" Multiplicity.One Visibility.Public
                    attr "unitPrice" Multiplicity.One Visibility.Public
                    oper "subtotal" Scope.Instance Visibility.Public
                ]
            ]
            elem "Customers" Status.Draft "Customer accounts" [
                elem "Customer" Status.Draft "A registered shopper" [
                    attr "email" Multiplicity.One Visibility.Public
                    attr "passwordHash" Multiplicity.One Visibility.Private
                    attr "addresses" Multiplicity.ZeroOrMore Visibility.Public
                    oper "register" Scope.Static Visibility.Public
                    oper "changeEmail" Scope.Instance Visibility.Public
                ]
            ]
            elem "LegacyCart" Status.Deprecated "Old basket model, replaced by Ordering" []
        ]

    let private libraryTree () =
        elem "Library" Status.Approved "Lending library domain model" [
            elem "Collection" Status.Approved "What the library owns" [
                elem "Book" Status.Approved "A title in the catalogue" [
                    attr "isbn" Multiplicity.One Visibility.Public
                    attr "title" Multiplicity.One Visibility.Public
                    attr "authors" Multiplicity.OneOrMore Visibility.Public
                    attr "edition" Multiplicity.ZeroOrOne Visibility.Public
                    oper "findByIsbn" Scope.Static Visibility.Public
                ]
                elem "Copy" Status.Approved "A physical copy of a book" [
                    attr "barcode" Multiplicity.One Visibility.Public
                    attr "condition" Multiplicity.One Visibility.Public
                    attr "shelfLocation" Multiplicity.ZeroOrOne Visibility.Public
                    oper "isAvailable" Scope.Instance Visibility.Public
                    oper "markDamaged" Scope.Instance Visibility.Public
                ]
            ]
            elem "Membership" Status.Approved "People allowed to borrow" [
                elem "Member" Status.Approved "A library card holder" [
                    attr "cardNumber" Multiplicity.One Visibility.Public
                    attr "name" Multiplicity.One Visibility.Public
                    attr "outstandingFines" Multiplicity.One Visibility.Private
                    oper "canBorrow" Scope.Instance Visibility.Public
                    oper "payFine" Scope.Instance Visibility.Public
                ]
            ]
            elem "Circulation" Status.Draft "Lending and returning" [
                elem "Loan" Status.Draft "A copy lent to a member" [
                    attr "loanDate" Multiplicity.One Visibility.Public
                    attr "dueDate" Multiplicity.One Visibility.Public
                    attr "returnDate" Multiplicity.ZeroOrOne Visibility.Public
                    oper "extend" Scope.Instance Visibility.Public
                    oper "calculateFine" Scope.Instance Visibility.Private
                    oper "defaultLoanPeriod" Scope.Static Visibility.Public
                ]
                elem "Reservation" Status.Draft "A hold on a book that is out" [
                    attr "reservedAt" Multiplicity.One Visibility.Public
                    attr "expiresAt" Multiplicity.ZeroOrOne Visibility.Public
                    oper "notifyMember" Scope.Instance Visibility.Private
                ]
            ]
            elem "CardCatalog" Status.Deprecated "Paper index, superseded by Collection" []
        ]

    let private smartHomeTree () =
        elem "SmartHome" Status.Draft "Home automation model" [
            elem "Devices" Status.Draft "Connected hardware" [
                elem "Device" Status.Approved "Common base for all devices" [
                    attr "deviceId" Multiplicity.One Visibility.Public
                    attr "room" Multiplicity.ZeroOrOne Visibility.Public
                    attr "firmwareVersion" Multiplicity.One Visibility.Protected
                    oper "ping" Scope.Instance Visibility.Public
                    oper "sendCommand" Scope.Instance Visibility.Protected
                    oper "discover" Scope.Static Visibility.Public
                ]
                elem "Thermostat" Status.Approved "Controls heating" [
                    attr "targetTemperature" Multiplicity.One Visibility.Public
                    attr "schedule" Multiplicity.ZeroOrMore Visibility.Public
                    oper "setTarget" Scope.Instance Visibility.Public
                ]
                elem "Light" Status.Approved "Dimmable light" [
                    attr "brightness" Multiplicity.One Visibility.Public
                    attr "colour" Multiplicity.ZeroOrOne Visibility.Public
                    oper "toggle" Scope.Instance Visibility.Public
                ]
                elem "MotionSensor" Status.Draft "Detects presence" [
                    attr "sensitivity" Multiplicity.One Visibility.Public
                    attr "lastTriggered" Multiplicity.ZeroOrOne Visibility.Public
                    oper "calibrate" Scope.Instance Visibility.Private
                ]
            ]
            elem "Automation" Status.Draft "Rules that react to events" [
                elem "Rule" Status.Draft "When a trigger fires, run actions" [
                    attr "name" Multiplicity.One Visibility.Public
                    attr "triggers" Multiplicity.OneOrMore Visibility.Public
                    attr "actions" Multiplicity.OneOrMore Visibility.Public
                    attr "enabled" Multiplicity.One Visibility.Public
                    oper "evaluate" Scope.Instance Visibility.Public
                    oper "logExecution" Scope.Instance Visibility.Private
                ]
                elem "Scene" Status.Draft "A named set of device states" [
                    attr "deviceStates" Multiplicity.ZeroOrMore Visibility.Public
                    oper "activate" Scope.Instance Visibility.Public
                ]
            ]
            elem "X10Bridge" Status.Deprecated "Legacy protocol adapter" []
        ]
    
    let private insertArchetypes (db: KlesliDbContext) =
        db.Archetypes.AddRange
            [ KlesliArchetype(Name = "Heading", Kind = ArchetypeKind.Principal)
              KlesliArchetype(Name = "Technology", Kind = ArchetypeKind.Basic)
              KlesliArchetype(Name = "Coupling", Kind = ArchetypeKind.Mirroring)]

        db.SaveChanges() |> ignore

    let rec private insertTree (db: KlesliDbContext) (parentId: int option) (tree: tree) =
        match tree with
        | TElem (kElem, children) ->
            Option.iter (fun i -> kElem.ParentId <- System.Nullable i) parentId
            Push.element db kElem |> ignore
            children |> List.iter (insertTree db (Some kElem.Id))

        | TAttr kAttr ->
            Option.iter (fun i -> kAttr.ElementId <- i) parentId
            Push.attribute db kAttr |> ignore

        | TOper kOper ->
            Option.iter (fun i -> kOper.ElementId <- i) parentId
            Push.operation db kOper |> ignore

    let private wireArchetypes (db: KlesliDbContext) =
        let archetypeBy (name: string) =
            query {
                for archetype in db.Archetypes do
                where (archetype.Name = name)
            } |> Seq.tryHead

        let elementBy (name: string) =
            query {
                for element in db.Elements do
                where (element.Name = name)
            } |> Seq.tryHead

        match archetypeBy "Heading" with
        | None -> ()
        | Some archetype -> 
            ["Catalog"; "CardCatalog"]
            |> List.choose elementBy
            |> List.iter (fun e -> Connect.elementToArchetype db e archetype |> ignore)

        match archetypeBy "Technology" with
        | None -> ()
        | Some archetype -> 
            ["Device"; "Thermostat"; "MotionSensor"]
            |> List.choose elementBy
            |> List.iter (fun e -> Connect.elementToArchetype db e archetype |> ignore)

        match archetypeBy "Coupling" with
        | None -> ()
        | Some archetype -> 
            ["Membership"; "OrderLine"]
            |> List.choose elementBy
            |> List.iter (fun e -> Connect.elementToArchetype db e archetype |> ignore)

    let wireConnectors (db: KlesliDbContext) =
        let elementBy (name: string) =
            query {
                for element in db.Elements do
                where (element.Name = name)
            } |> Seq.tryHead

        let connect (sourceName: string) (targetName: string) =
            let maybeSource = elementBy sourceName
            let maybeTarget = elementBy targetName

            match maybeSource, maybeTarget with
            | Some source, Some target -> 
                let connector = KlesliConnector(Name = $"{source.Name}-{target.Name}", SourceId = source.Id, TargetId = target.Id)
                Push.connector db connector |> ignore
            | _ -> ()

        // shop tree
        connect "Catalog" "Ordering"
        connect "Catalog" "Customers"

        // library tree
        connect "CardCatalog" "Reservation"

        // smart home tree
        connect "Device" "Automation"
        connect "X10Bridge" "Device"
        connect "MotionSensor" "Light"

    let seedDatabase (db: KlesliDbContext) =
        insertTree db None (shopTree ())
        insertTree db None (libraryTree ())
        insertTree db None (smartHomeTree ())

        insertArchetypes db
        wireArchetypes db
        wireConnectors db