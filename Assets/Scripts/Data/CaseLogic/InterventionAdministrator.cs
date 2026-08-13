using UnityEngine;

public static class InterventionAdministrator
{
    public struct AdministrationResult
    {
        public bool succeeded;
        public string message;
        public AdverseEffect triggeredAdverseEffect;
    }

    public static AdministrationResult TryAdminister(
        PatientController patient,
        InterventionData intervention,
        PlayerInventory inventory,
        DrugInteractionRuleDatabase interactionDb)
    {
        // --- 1. Kit/item check — only meaningful if this intervention actually needs one ---
        var kitCheck = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing required item for this intervention.");
            return Fail("Missing kit items.");
        }

        InventorySlot primarySlot = null;
        if (intervention.requiresPrimaryItem)
        {
            primarySlot = inventory.items.Find(s => s.data == intervention.primaryItem);
            if (primarySlot == null)
            {
                WarningUI.Instance?.ShowWarning($"You need {intervention.primaryItem?.itemName ?? "the required item"} for this.");
                return Fail("Missing primary item.");
            }
        }

        var vitalsController = patient.GetComponent<PatientVitalsController>();
        if (vitalsController == null)
            return Fail("Patient vitals not initialized.");

        // --- 2. Allergy check (only applies if the intervention carries allergens at all) ---
        bool isAllergic = patient.profile != null &&
            intervention.containsAllergens.Exists(a => patient.profile.knownAllergies.Contains(a));

        // --- 3. Drug interaction check (only meaningful for pharmacological interventions,
        //         but harmless to run for others since activeDrugs will simply never match) ---
        DrugInteractionRule interactionHit = null;
        var activeDrugs = PlayerInterventionHistory.Instance.GetActiveDrugs(patient);
        foreach (var active in activeDrugs)
        {
            var rule = interactionDb.FindRule(active, intervention);
            if (rule != null) { interactionHit = rule; break; }
        }

        // --- 4. Where does this intervention belong in THIS patient's disease? ---
        var stageLookup = FindStageIntervention(patient, intervention);

        // --- 5. Resolve adverse effect ---
        AdverseEffect fired = null;
        if (isAllergic)
            fired = intervention.allergicReactionEffect;
        else if (interactionHit != null)
            fired = interactionHit.interactionEffect;
        else if (stageLookup.foundInCurrentStage && stageLookup.rule.adverseTrigger == AdverseTrigger.Always)
            fired = stageLookup.rule.specificEffectToTrigger;
        else if (stageLookup.foundInOtherStage &&
                 (stageLookup.rule.adverseTrigger == AdverseTrigger.IfWrongStage || stageLookup.rule.adverseTrigger == AdverseTrigger.Always))
            fired = stageLookup.rule.specificEffectToTrigger;
        else if (!stageLookup.foundInCurrentStage && !stageLookup.foundInOtherStage)
            fired = intervention.inappropriateUseEffect;

        if (fired != null)
        {
            var stats = inventory.GetComponent<PlayerStats>();
            stats?.ApplyPenalty(fired.reputationPenalty, fired.burnoutIncrease);
        }

        // --- 6. Log administration (even for non-item interventions — counselling given still counts as "given") ---
        PlayerInterventionHistory.Instance.LogAdministration(patient, intervention, patient.currentStageIndex);

        // --- 7. Apply physiological effects (many Counselling/Admin entries will simply have an empty list) ---
        foreach (var modifier in intervention.vitalModifiers)
            vitalsController.ApplyVitalModifier(modifier);

        // --- 8. Fatal adverse effect overrides everything ---
        if (fired != null && fired.isFatal)
        {
            int fatalIndex = patient.condition.stages.FindIndex(s => s.template.isFatalEndState);
            if (fatalIndex >= 0) vitalsController.AdvanceToStage(fatalIndex);
            WarningUI.Instance?.ShowWarning($"Adverse reaction: {fired.effectName}");
            return new AdministrationResult { succeeded = true, message = fired.clinicalDescription, triggeredAdverseEffect = fired };
        }

        // --- 9. Apply intended clinical outcome ---
        if (stageLookup.foundInCurrentStage)
            ApplyOutcome(patient, vitalsController, stageLookup.rule);

        // --- 10. Consume kit items / primary item ONLY if this intervention actually used one ---
        MarkKitItemsUsed(intervention, inventory, primarySlot);

        WarningUI.Instance?.ShowWarning(fired != null
            ? $"Adverse reaction: {fired.effectName}"
            : $"{intervention.interventionName} completed.");

        return new AdministrationResult { succeeded = true, message = "OK", triggeredAdverseEffect = fired };
    }

    private struct StageInterventionLookup
    {
        public bool foundInCurrentStage;
        public bool foundInOtherStage;
        public StageIntervention rule;
    }

    private static StageInterventionLookup FindStageIntervention(PatientController patient, InterventionData intervention)
    {
        var currentStage = patient.CurrentStage;
        var current = currentStage?.template != null
            ? currentStage.template.availableInterventions.Find(si => si.intervention == intervention)
            : null;
        if (current != null) return new StageInterventionLookup { foundInCurrentStage = true, rule = current };

        if (patient.condition != null)
        {
            for (int i = 0; i < patient.condition.stages.Count; i++)
            {
                if (i == patient.currentStageIndex) continue;
                var stage = patient.condition.stages[i];
                if (stage?.template == null) continue; // guard here too
                var match = stage.template.availableInterventions.Find(si => si.intervention == intervention);
                if (match != null) return new StageInterventionLookup { foundInOtherStage = true, rule = match };
            }
        }
        return new StageInterventionLookup();
    }

    private static void ApplyOutcome(PatientController patient, PatientVitalsController vitals, StageIntervention rule)
    {
        switch (rule.outcome)
        {
            case InterventionOutcome.CuresPatient:
                int healedIndex = patient.condition.stages.FindIndex(s => s.template != null && s.template.isHealedEndState);
                if (healedIndex >= 0) vitals.AdvanceToStage(healedIndex);
                break;
            case InterventionOutcome.HaltsProgression:
                break;
            case InterventionOutcome.WorsensCondition:
                int target = rule.targetStageIndex >= 0 ? rule.targetStageIndex : patient.currentStageIndex + 1;
                vitals.AdvanceToStage(target);
                break;
            case InterventionOutcome.NoEffect:
                break;
        }
    }

    private static void MarkKitItemsUsed(InterventionData intervention, PlayerInventory inventory, InventorySlot primarySlot)
    {
        foreach (var req in intervention.proceduralKitRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot != null) slot.currentState = ItemState.Used;
        }

        if (intervention.requiresPrimaryItem && primarySlot != null)
            inventory.RetrieveSpecificItem(primarySlot);

        inventory.NotifyInventoryChanged();
    }

    private static AdministrationResult Fail(string msg) => new AdministrationResult { succeeded = false, message = msg };
}