namespace KlesliApplication

module Wiring =
    
    open KlesliEntities
    open KlesliApplication
    
    let wireMainForm (skeleton: ModelSkeleton) (initial: ModelState) : unit =
        let state_ref = ref initial

        let dispatch (message: ModelMessage) =
            state_ref.Value <- Behaviour.update message state_ref.Value
            Behaviour.render skeleton state_ref.Value

        skeleton.AttributeCheckbox.CheckedChanged.Add(fun _ -> dispatch (AttributesChecked skeleton.AttributeCheckbox.Checked))
        skeleton.OperationCheckBox.CheckedChanged.Add(fun _ -> dispatch (OperationsChecked skeleton.OperationCheckBox.Checked))

        Behaviour.render skeleton state_ref.Value